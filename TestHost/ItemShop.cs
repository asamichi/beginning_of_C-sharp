using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace cli
{
    public class ItemShop
        {
            private readonly ILogger<ItemShop> _logger;

            public ItemShop(ILogger<ItemShop> logger)
            {
                _logger = logger;
            }

            public void BuyItem(string userId, string itemName)
            {
            //$@ は使わないこと！テキスト形式だとわからないが、json 形式の時に userId,itemName がそれぞれどのような値だったかが合わせて記録されるため、分析時に有用。
            _logger.LogInformation("ユーザー {userId} が、アイテム：{itemName} を購入しました。", userId, itemName);
            }
        }

}
