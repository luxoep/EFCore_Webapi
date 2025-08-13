$(() => {
    const btn = $("#btn1")

    btn.click(() => {

        const orderdata = {
            "taskCode": "202507012152XUANHUA",
            "taskTypeID": 1,
            "groupID": 2,
            "productTypeID": 7,
            "orderByNumber": "253 -KF38341SL item 6-10"
        }
        $.ajax({
            type: "POST",
            url: "http://localhost:5083/api/CompareOrderList/AddNewOrder",
            data: JSON.stringify(orderdata),
            dataType: "text",
            contentType: "application/json",
            success: function (response) {
                console.log(response);
            }
        });
    });

    $.ajax({
        type: "GET",
        url: "http://localhost:5083/api/CompareOrderList/GetCompareOrderList",
        dataType: "json",
        contentType: "application/json",
        success: function (response) {
            let trs = "";
            response.forEach(item => {
                trs += `
                    <tr>
                        <td>${item.taskCode}</td>
                        <td>${item.taskTypeID}</td>
                        <td>${item.groupID}</td>
                        <td>${item.productTypeID}</td>
                        <td>${item.orderByNumber}</td>
                        <td>
                            <a href='javascript:del("${item.taskeCode}")'>删除</a>
                            <a href='javascript:editorder("${item.taskeCode}")'>编辑</a>
                        </td>
                    </tr>
                `
            });

            $("#ordertable tbody").html(trs);
        }
    })
})