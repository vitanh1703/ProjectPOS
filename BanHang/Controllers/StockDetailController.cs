using BanHang.Models.DTOs;
using BanHang.Servies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanHang.Controllers
{
    public class StockDetailController
    {
        public List<PurDetailDTO> GetListPurchase(int receipt)
        {
            return IStockDetailService.GetListPurchaseDetail(receipt);
        }
    }
}
