using EF.CompareOrderList;
using EFService;
using Microsoft.AspNetCore.Mvc;

namespace WebApiEF.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompareOrderListController : ControllerBase
{
    private readonly ICompareOrderListService _serviceCompareOrderList;
    private readonly IToggleGroupListService _serviceToggleGroupList;
    public CompareOrderListController(ICompareOrderListService compareOrderListService, IToggleGroupListService toggleGroupListService)
    {
        _serviceCompareOrderList = compareOrderListService;
        _serviceToggleGroupList = toggleGroupListService;
    }
    [HttpGet("GetCompareOrderList")]
    public IActionResult GetCompareOrderList()
    {
        return Ok(_serviceCompareOrderList.GetCompareOrderListDatas());
    }
    [HttpPost("AddNewOrder")]
    public IActionResult AddNewOrder([FromBody] CompareOrderListData compareOrderListData)
    {
        if (compareOrderListData.TaskCode == null) return BadRequest(new { error = "Invalid input" });

        return Ok(_serviceCompareOrderList.AddNewOrder(compareOrderListData));
    }
    [HttpPost("AddNewOrderAsync")]
    public async Task<IActionResult> AddNewOrderAsync([FromBody] CompareOrderListData compareOrderListData)
    {
        if (compareOrderListData.TaskCode == null) return BadRequest(new { error = "Invalid input" });

        return Ok(await _serviceCompareOrderList.AddNewOrderAsync(compareOrderListData));
    }
    [HttpGet("GetCompareOrderListOnly/{taskcode}")]
    public IActionResult GetCompareOrderListOnly(string taskcode)
    {
        if (taskcode == null) return BadRequest(new { error = "taskcode is null" });

        return Ok(_serviceCompareOrderList.GetOnly(taskcode));
    }
    [HttpPut("UpdateCompareOrder")]
    public IActionResult UpdateCompareOrder(CompareOrderListData compareOrderListData)
    {
        return Ok(_serviceCompareOrderList.UpdateOrder(compareOrderListData));
    }
    [HttpPut("UpdateCompareOrderAsync")]
    public IActionResult UpdateCompareOrderAsync(CompareOrderListData compareOrderListData)
    {
        return Ok(_serviceCompareOrderList.UpdateOrderAsync(compareOrderListData));
    }
    [HttpPut("UpdateCompareOrderAsyncTwo")]
    public async Task<IActionResult> UpdateCompareOrderAsyncTwo(CompareOrderListData compareOrderListData)
    {
        return Ok(await _serviceCompareOrderList.UpdateOrderAsyncTwo(compareOrderListData));
    }
    [HttpDelete("DeleteCompareOrder/{taskcode}")]
    public IActionResult DeleteCompareOrder(string taskcode)
    {
        return Ok(_serviceCompareOrderList.DeleteOrder(taskcode));
    }

    [HttpGet("GetToggleGroupList")]
    public IActionResult GetToggleGroupList()
    {
        return Ok(_serviceToggleGroupList.GetToggleGroupDatas());
    }
}
