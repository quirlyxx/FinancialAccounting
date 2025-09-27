
using FinancialAccounting.DAL;
using FinancialAccounting.Models;

namespace FinancialAccounting.BLL
{
    public class Report
    {
        public readonly SaveLoadData saveLoadData;
        public Report(SaveLoadData saveLoadData)
        {
            this.saveLoadData = saveLoadData;
        }
        public decimal Amount(bool Type)
        {
            List<Finance> finances = saveLoadData.LoadData(Type);
            decimal totalAmount = finances.Sum(x => x.Amount);
            return totalAmount;
        }

        public decimal Amount(bool Type, DateTime startDate, DateTime endDate)
        {
            List<Finance> finances = saveLoadData.LoadData(Type);
            finances = finances.Where(x => x.Date >= startDate && x.Date <= endDate).ToList();
            decimal Amount = finances.Sum(x => x.Amount);
            return Amount;
            return 0;
        }
    }
}
