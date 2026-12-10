<template>
    <table>
       <tr>
      <td style="padding-top: 5px">
        <label class="form-label">Consump Date</label>
      </td>
      <td style="padding-top: 5px; padding-left: 15px">
         <input-text
          v-model="model.ConsumptionID"
          :disabled="mode === 'edit'"
          :errors="errors?.ConsumptionID"
          style="width: 200px; display: none;" 
        />
        <input-date
              v-model="model.ConsumpDate"
              :errors="errors?.ConsumpDate"
            />
      </td>
    </tr>
    <tr>
      <td style="padding-top: 5px">
        <label class="form-label">BarcodeNo</label>
      </td>
      <td style="padding-top: 5px; padding-left: 15px">
        <input-text
           v-model="model.BarcodeNo"
            :disabled="mode === 'edit'"
           :errors="errors?.BarcodeNo"
            style="width: 150px;"
        />
      </td>
    </tr>
    <tr>
       <td style="padding-top: 5px">
        <label class="form-label">Qty Consump</label>
      </td>
      <td style="padding-top: 5px; padding-left: 15px">
         <input-money
              v-model="model.QtyConsump"
              :errors="errors?.QtyConsump"
               style="width: 100px;"
            />
      </td>
    </tr>
    <tr>
      <td style="padding-top: 5px">
        <label class="form-label">Remarks</label>
      </td>
      <td style="padding-top: 5px; padding-left: 15px">
        <input-text
          v-model="model.Remarks"
          :errors="errors?.Remarks"
          style="width: 350px;"
          maxlength="200"
        />
      </td>
    </tr>
  </table>
  <div style="float: right" class="mt-4 mb-3">
    <v-button-submit
      :submit="submit"
      :disabled="btnDisabled !== undefined && btnDisabled !== false"
      :is-loading="isLoading"
    />
  </div>

  
</template>
<script>
export default {
  props: ["id", "btnDisabled", "mode"],
  data: () => ({
    isLoading: false,
    model: {
      ConsumptionID: null,
      ConsumpDate: null,
      BarcodeNo:"",
      QtyConsump:null,
      Remarks:""

    },
    errorResponse: {},
    errors: {},
  }),
  computed: {
    ds: function () {
      return useConsumpUnschedule();
    },
  },
  mounted: function () {
    if (this.mode === "edit" && this.id) {
      this.loadDetail(this.id);
    } else if (this.mode === "add") {
      this.resetForm();
    }
  },
  watch: {
    mode: function (val) {
      if (val === "edit") {
        this.loadDetail(this.id);
      } else {
        this.resetForm();
      }
    },
  },
  methods: {
    loadDetail: function () {
      this.ds.loadDetail(this.id).then((dt) => (this.model = dt.Data));
    },
    resetForm: function () {
      // Kosongkan form untuk mode Add
      this.model = {
        ConsumptionID: null,
        ConsumpDate: null,
        BarcodeNo:"",
        QtyConsump:null,
        Remarks:""
      };
      this.errors = {}; // Reset errors
    },
    submit: function () {
      if (this.mode === "add") this.create();
      else this.update();
    },
    create: function () {
      this.ds
        .create(this.model)
        .then((datas) => {
          toastSuccess("success");
          this.$emit("submitted");
        })
        .catch((err) => {
          this.errors = err?.Errors;
          toastDanger(err?.Message);
        });
    },
    update: function () {
      this.ds
        .update(this.model)
        .then((datas) => {
          toastSuccess("success");
          this.$emit("submitted");
        })
        .catch((err) => {
          this.errors = err?.Errors;
          toastDanger(err?.Message);
        });
    },
  },
};
</script>
