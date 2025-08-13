using EF.CompareOrderList;
using EF.ToggleGroupList;

namespace EFService
{
    public interface ICompareOrderListService
    {
        List<CompareOrderListData> GetCompareOrderListDatas();
        Task<List<CompareOrderListData>> GetCompareOrderListDatasAsync();
        CompareOrderListData? GetOnly(string taskcode);
        List<CompareOrderListData> AddNewOrder(CompareOrderListData compareOrderListData);
        Task<List<CompareOrderListData>> AddNewOrderAsync(CompareOrderListData compareOrderListData);
        CompareOrderListData UpdateOrder(CompareOrderListData compareOrderListData);
        Task<CompareOrderListData> UpdateOrderAsync(CompareOrderListData compareOrderListData);
        Task<CompareOrderListData> UpdateOrderAsyncTwo(CompareOrderListData compareOrderListData);
        List<CompareOrderListData> DeleteOrder(string taskcode);
    }
    public interface IToggleGroupListService
    {
        List<ToggleGroupData> GetToggleGroupDatas();
        ToggleGroupData? GetOnlyToggleGroupData(int Id);
    }
}