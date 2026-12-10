<template>
  <v-frame title="Consump UnSchedule By Date" icon="dumpster-fire">
    <template #frame-content>
      <div class="filter-wrapper">
        <!-- 1 -->
        <div class="filter-item">
          <label class="form-label">Period</label>
         <div>
            <input-date v-model="filter.PeriodFrom" />
          </div>
          <label
            class="form-label col-form-label col-xl-1 col-lg-1 col-md-2 col-sm-2 col-xs-1"
            >To</label
          >
          <div>
            <input-date v-model="filter.PeriodUntil" />
          </div>
        </div>
      </div>
      <div class="button-section">
        <div class="d-flex mt-3">
          <div class="d-flex flex-fill">
            <v-button-add
              :add="add"
              label="Consump UnSchedule"
              cClass="mr-1"
              :disabled="!menuPrivAllowUpdate"
            />

            <v-button-search-reset
              class="mr-1"
              :search="search"
              :reset="reset"
            />
         
          </div>
        </div>
      </div>
      <hr />
      <v-table
        :filter="filter"
        :keyword-keys="keywordKeys"
        :export-excel="false"
        :export-excel-action="exportExcel"
        :ds="ds"
        :top-content-height="250"
      >
        <template #table-content>
          <table
            class="table table-striped table-bordered mb-0 align-middle v-fixed-table"
            style="min-width: 100%; width: max-content; max-height: 10%"
            v-if="!ds.isLoading && !ds.isNetworkError && !ds.isServerError"
          >
            <thead>
              <tr>
                <th class="text-center">Action</th>
                <th class="text-center">Warehouse Code</th>
                <th class="text-center">Warehouse Name</th>
                <th class="text-center">Barcode No</th>
                <th class="text-center">Item Code</th>
                <th class="text-center">Item Name</th>
                <th class="text-center">Qty Consump</th>
                <th class="text-center">Consump Date</th>
                <th class="text-center">Consump User</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="(item, idx) in ds.data.Items">
                 <td class="text-center">
                  <font-awesome-icon
                    class="mr-2 text-success"
                    icon="pencil"
                    @click="menuPrivAllowUpdate && edit(item)"
                  />
                  <font-awesome-icon
                    class="ml-2 text-danger"
                    icon="trash"
                    @click="menuPrivAllowUpdate && remove(item)"
                  />
                </td>
                <td>{{ item.WarehouseCode }}</td>
                <td>{{ item.WarehouseName }}</td>
                <td>{{ item.BarcodeNo }}</td>
                <td>{{ item.ItemCode }}</td>
                <td>{{ item.ItemName }}</td>
                <td class="text-right">{{ $func.formatMoney(item.QtyConsump) }}</td>
                <td>{{ $func.formatDateTime(item.ConsumpDate) }}</td>
                <td>{{ item.ConsumpUser }}</td>
              </tr>
            </tbody>
          </table>
        </template>
      </v-table>
    </template>
  </v-frame>

  <v-modal
    ref="modalConsumpunschedule"
    id="modal-form-consumpunschedule"
    :title="title"
    size="lg"
    @hidden="
      () => {
        this.$refs.formConsumpunschedule.resetForm();
        modalMode = '';
      }
    "
  >
    <modal-form-consumpunschedule
      ref="formConsumpunschedule"
      :id="idSelected"
      :mode="modalMode"
      @submitted="close"
    />
  </v-modal>
</template>

<script>
export default {
    
  data: () => ({
     
    keywordKeys: [
      {
        Id: "WarehouseCode",
        Name: "Warehouse Code",
      },
      {
        Id: "WarehouseName",
        Name: "Warehouse Name",
      },
      {
        Id: "BarcodeNo",
        Name: "Barcode No",
      },
      {
        Id: "ItemCode",
        Name: "Item Code",
      },
      {
        Id: "ItemName",
        Name: "Item Name",
      },
    ],
     
    filter: {

      keyword: null,
      keywordKey: "BarcodeNo",
      PeriodFrom: null,
      PeriodUntil: null,
      sorts: {
        ConsumpDate: "asc",
      },
      sortItems: [
        {
          label: "Warehouse Name",
          value: "WarehouseName",
          selected: false,
          direction: "asc",
        },
        {
          label: "Warehouse Code",
          value: "WarehouseCode",
          selected: true,
          direction: "asc",
        },
        {
          label: "Item Name",
          value: "ItemName",
          selected: false,
          direction: "asc",
        },
        {
          label: "Item Code",
          value: "ItemCode",
          selected: false,
          direction: "asc",
        },
         
      ],
    },
    idSelected: "",
    title: "",
    modalMode: "",
    debounce: null,
    menuPrivAllowUpdate: false,
    isLoadingPrint: false,
  }),
  computed: {
    ds: function () {
      return useConsumpUnschedule();
    },
    dsMenu: function () {
      return useMenu();
    },
  },
  watch: {
     "filter.PeriodFrom": function () {
     this.ds.data.Items = [];
    },
    "filter.PeriodUntil": function () {
      this.ds.data.Items = [];
    },

    "filter.keyword": function () {
      this.search();
    },
    "filter.sorts": function () {
      this.search();
    },
  },
  mounted: function () {
    this.dsMenu.privileges().then((dt) => {
      this.menuPrivAllowUpdate = dt.Data.filter(
        (a) => a.MenuID == "E17",
      )[0].AllowUpdate;
    });
    this.search();
  },
  methods: {
    search: function () {
      if (!this.filter.PeriodFrom) {
        toastWarning("Please select Period From!");
        return;
      }
       if (!this.filter.PeriodUntil) {
        toastWarning("Please select PeriodTo!");
        return;
      }

      this.ds.setSort(this.filter.sorts);
      let filters = [
        {
          Keyword: this.filter.keyword || "",
          PeriodFrom: this.$func.asUtcStringDateOnly(
            new Date(this.filter.PeriodFrom)),
          PeriodUntil: this.$func.asUtcStringDateOnly(
            new Date(this.filter.PeriodUntil)),
        },
      ];

      this.ds.setFilter(filters);
      this.ds.load();
    },
    reset: function () {
      let today = new Date();
      this.filter.PeriodFrom = new Date(
        today.getFullYear(),
        today.getMonth(),
        1,
      );
      this.filter.PeriodUntil = today;
      this.search();
    },
    add: function () {
      
        this.title = "Input Consump Unschedule";
        this.modalMode = "add";
        this.idSelected = null; // Reset ID for Add mode
        this.$bvModal.show("modal-form-consumpunschedule");
      
    },
    edit: function (dt) {
      this.title = "Edit Consump Unschedule";
      this.modalMode = "edit";
      this.idSelected = dt.ConsumptionID;
      this.$bvModal.show("modal-form-consumpunschedule");
    },
    remove: function (item) {
      confirmRemove(
        () =>
          new Promise((resolve, reject) => {
            this.ds
              .remove(item.ConsumptionID)
              .then((_) => {
                this.ds.load();
                toastSuccess("Data Deleted successfully!");
                resolve();
              })
              .catch((err) => {
                toastDanger(err?.Message);
                resolve();
              });
          }),
        null,
        item.BarcodeNo,
      );
    },
 
    close: function () {
      this.$bvModal.hide("modal-form-consumpunschedule");
      this.ds.load();
    },
    exportExcel: function () {
      // if (!this.filter.factory) {
      //   toastWarning("Please choose factory!");
      //   return;
      // }

      let filters = [{PeriodFrom: this.$func.asUtcStringDateOnly(
            new Date(this.filter.PeriodFrom)),
          PeriodUntil: this.$func.asUtcStringDateOnly(
            new Date(this.filter.PeriodUntil)) }];
      return new Promise((resolve, reject) => {
        this.ds
          .exportExcel(filters)
          .then((_) => {
            resolve();
          })
          .catch((err) => {
            toastDanger(err?.Message);
            resolve();
          });
      });
    },
 
 
 
  },
};
</script>

<style scoped>
thead {
  white-space: nowrap;
}

.filter-wrapper {
  display: grid;
  grid-template-columns: repeat(2, minmax(320px, 1fr));
  grid-auto-flow: column; /* isi atas ke bawah dulu */
  gap: 4px 20px;
  width: 100%;
  align-items: center;
}

/* jumlah baris otomatis sesuai jumlah item */
.filter-wrapper:has(.filter-item:nth-child(8)) {
  grid-template-rows: repeat(4, auto);
}

.filter-wrapper:has(.filter-item:nth-child(7)):not(
    :has(.filter-item:nth-child(8))
  ) {
  grid-template-rows: repeat(4, auto);
}

.filter-wrapper:has(.filter-item:nth-child(6)):not(
    :has(.filter-item:nth-child(7))
  ) {
  grid-template-rows: repeat(3, auto);
}

.filter-wrapper:has(.filter-item:nth-child(5)):not(
    :has(.filter-item:nth-child(6))
  ) {
  grid-template-rows: repeat(3, auto);
}

.filter-wrapper:has(.filter-item:nth-child(4)):not(
    :has(.filter-item:nth-child(5))
  ) {
  grid-template-rows: repeat(2, auto);
}

.filter-wrapper:has(.filter-item:nth-child(3)):not(
    :has(.filter-item:nth-child(4))
  ) {
  grid-template-rows: repeat(2, auto);
}

.filter-wrapper:has(.filter-item:nth-child(2)):not(
    :has(.filter-item:nth-child(3))
  ) {
  grid-template-rows: repeat(1, auto);
}

.filter-item {
  display: flex;
  align-items: center;
  gap: 8px;
  min-height: 32px;
  width: 100%;
}

.filter-item label {
  width: 70px;
  min-width: 70px;
  white-space: nowrap;
}

/* MOBILE = turun kebawah normal */
@media (max-width: 768px) {
  .filter-wrapper {
    grid-template-columns: 1fr !important;
    grid-template-rows: auto !important;
    grid-auto-flow: row !important;
    gap: 6px;
  }

  .filter-item {
    width: 100%;
  }
}

.button-section {
  width: 100%;
}
</style>
