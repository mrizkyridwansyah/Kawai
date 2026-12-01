<template>
  <v-frame title="Inventory Closing" icon="boxes-stacked">
    <template #frame-content>
      <div class="page-center">
        <div class="content-box">
          <!-- Filter -->
          <div class="card p-3 mb-4">
            <div class="row align-items-center justify-content-center">
              <div class="col-auto">
                <label class="fw-bold mb-0">Period</label>
              </div>

              <div class="col-auto">
                <input
                  type="month"
                  class="form-control"
                  v-model="period"
                  disabled
                />
              </div>

              <div class="col-auto">
                <button
                  class="btn btn-primary"
                  :disabled="isProcessing || !menuPrivAllowUpdate"
                  @click="process"
                >
                  Process
                </button>
              </div>
            </div>
          </div>

          <!-- Progress Bar -->
          <div class="d-flex justify-content-center">
            <div class="progress progress-custom">
              <div
                class="progress-bar bg-success"
                :style="{ width: progress + '%' }"
              >
                {{ progress }}%
              </div>
            </div>
          </div>
        </div>
      </div>
    </template>
  </v-frame>
</template>
<script>
export default {
  data() {
    return {
      progress: 0,
      isProcessing: false,
      menuPrivAllowUpdate: false,
    };
  },

  computed: {
    // inject store (Nuxt auto-import)
    ds: function () {
      return useInventoryClosing();
    },
    dsMenu: function () {
      return useMenu();
    },

    // period dari fungsi store
    period: {
      get() {
        return this.ds.getPeriod();
      },
      set(val) {
        // guard WAJIB
        if (!this.ds.data) return;
        this.ds.data.Period = val;
      },
    },
  },

  mounted() {
    this.dsMenu.privileges().then((dt) => {
      this.menuPrivAllowUpdate =
        dt.Data.filter((a) => a.MenuID == "E09")[0]?.AllowUpdate || false;
    });

    // load sekali saja
    if (!this.ds.isLoaded) {
      this.ds.load();
    }
  },
  methods: {
    async process() {
      if (!this.period) return;

      this.isProcessing = true;
      this.progress = 0;

      let timer = null; // ⬅️ penting

      try {
        // UX progress
        timer = setInterval(() => {
          if (this.progress < 90) this.progress += 10;
        }, 300);

        await this.ds.processClosing();

         // Hentikan timer progress
        clearInterval(timer);
        timer = null;

        // SUCCESS
        this.progress = 100;
         // Tampilkan toast success
        toastSuccess("Inventory closing has been completed");

        // Tunggu sebentar agar progress 100% terlihat
        await new Promise(resolve => setTimeout(resolve, 1000));

        // Reset progress
        this.progress = 0;

        // Reload period dan data terbaru
        await this.ds.load();

      } catch (e) {
        // ❌ ERROR → stop progress
        this.progress = 0;

        const msg =
          e?.response?.data?.Message ||
          e?.response?.data?.error ||
          e?.message ||
          "Inventory Closing Failed";

        toastDanger(msg);
      } finally {
        // 🔥 PASTIKAN TIMER MATI
        if (timer) {
          clearInterval(timer);
          timer = null;
        }
        this.isProcessing = false;
      }
    },
  },
};
</script>

<style scoped>
/* CENTER OF SCREEN */
.page-center {
  min-height: calc(100vh - 165px);
  display: flex;
  justify-content: center; /* horizontal */
  align-items: center; /* vertical */
}

/* CONTENT */
.content-box {
  width: 100%;
  max-width: 70%;
}

/* PROGRESS */
.progress-custom {
  width: 100%;
  height: 24px;
  background-color: #dcdcdc;
  border-radius: 20px;
}
.progress-bar {
  font-weight: bold;
}
</style>
