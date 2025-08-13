using EF.AppDbContext;
using EF.CompareOrderList;
using EF.ToggleGroupList;
using EFService;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace ReviewApi
{
    public class CompareOrderListApiFun : ICompareOrderListService
    {
        private readonly AppDbContext _context;
        public CompareOrderListApiFun(AppDbContext context)
        {
            _context = context;
        }

        public List<CompareOrderListData> AddNewOrder(CompareOrderListData compareOrderListData)
        {
            _context.CompareOrderList.Add(compareOrderListData);

            _context.SaveChanges();

            return _context.CompareOrderList.ToList();
        }

        public async Task<List<CompareOrderListData>> AddNewOrderAsync(CompareOrderListData compareOrderListData)
        {
            _context.CompareOrderList.Add(compareOrderListData);

            await _context.SaveChangesAsync();

            return _context.CompareOrderList.ToList();
        }

        public List<CompareOrderListData> DeleteOrder(string taskcode)
        {
            if (taskcode == null) return new List<CompareOrderListData>();

            CompareOrderListData? delOrder = _context.CompareOrderList
                                            .FirstOrDefault(c => c.TaskCode == taskcode);

            if (delOrder == null) return new List<CompareOrderListData>();

            _context.CompareOrderList.Remove(delOrder);

            _context.SaveChanges();

            return _context.CompareOrderList.ToList();
        }

        public CompareOrderListData UpdateOrder(CompareOrderListData compareOrderListData)
        {
            if (compareOrderListData == null) return new CompareOrderListData();
            // 更新操作
            _context.Entry(compareOrderListData).State = EntityState.Modified;
            // 执行操作
            _context.SaveChanges();

            return compareOrderListData;
        }
        public async Task<CompareOrderListData> UpdateOrderAsync(CompareOrderListData compareOrderListData)
        {
            if (compareOrderListData == null) return new CompareOrderListData();
            // 更新操作
            _context.Entry(compareOrderListData).State = EntityState.Modified;
            // 执行操作
            await _context.SaveChangesAsync();

            return compareOrderListData;
        }
        public async Task<CompareOrderListData> UpdateOrderAsyncTwo(CompareOrderListData compareOrderListData)
        {
            if (compareOrderListData == null) return new CompareOrderListData();

            CompareOrderListData? OldOrder = await _context.CompareOrderList
                                            .FirstOrDefaultAsync(c => c.TaskCode == compareOrderListData.TaskCode);

            if (OldOrder == null) return new CompareOrderListData();

            OldOrder.ProductTypeID = compareOrderListData.ProductTypeID;

            // 执行操作
            await _context.SaveChangesAsync();

            return compareOrderListData;
        }


        public CompareOrderListData? GetOnly(string taskcode)
        {
            // if (taskcode == "") return new CompareOrderListData() { };

            // foreach (CompareOrderListData item in _context.CompareOrderList)
            // {
            //     if (item.TaskCode == taskcode) return item;
            // }

            // return new CompareOrderListData() { };

            if (string.IsNullOrWhiteSpace(taskcode)) return new CompareOrderListData();

            // 无追踪查询，查询时提升性能
            CompareOrderListData? order = _context.CompareOrderList.AsNoTracking()
                                        .FirstOrDefault(c => c.TaskCode == taskcode);
            return order;
        }

        public List<CompareOrderListData> GetCompareOrderListDatas()
        {
            return _context.CompareOrderList.ToList();
        }

        public async Task<List<CompareOrderListData>> GetCompareOrderListDatasAsync()
        {
            return await _context.CompareOrderList.ToListAsync();
        }


    }
    public class ToggleGroupListApiFun : IToggleGroupListService
    {
        private readonly AppDbContext _context;
        public ToggleGroupListApiFun(AppDbContext context)
        {
            _context = context;
        }

        public ToggleGroupData? GetOnlyToggleGroupData(int Id)
        {
            throw new NotImplementedException();
        }

        public List<ToggleGroupData> GetToggleGroupDatas()
        {
            return _context.ToggleGroup.ToList();
        }
    }
}