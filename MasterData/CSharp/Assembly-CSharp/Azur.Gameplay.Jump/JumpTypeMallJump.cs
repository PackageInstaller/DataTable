using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Shop;

namespace Azur.Gameplay.Jump;

public class JumpTypeMallJump : JumpTypeBase
{
	public override DataConst.CommonJumpType jumpType => DataConst.CommonJumpType.MallJump;

	public override bool Jump(TDCommonJump jumpCfg, JumpParamBase extraParam, bool ignoreProxyType)
	{
		List<string> param = jumpCfg.param;
		List<LangString> lockTips = jumpCfg.lockTips;
		if (param == null || param.Count == 0)
		{
			return false;
		}
		if (!int.TryParse(param.get_Item(0), out var result))
		{
			return false;
		}
		int result2 = 0;
		if (param.Count > 1)
		{
			int.TryParse(param.get_Item(1), out result2);
		}
		int result3 = 0;
		if (param.Count > 2)
		{
			int.TryParse(param.get_Item(2), out result3);
		}
		bool flag = false;
		ShopStore store = StoreManager.GetStore<ShopStore>();
		if (store.m_enterMall)
		{
			flag = store.JumpToMallByCheckUIStatus(result2);
		}
		else
		{
			UIManager.Close<PageMallBuyTip>();
			flag = result switch
			{
				1 => store.OpenMallStoreByGoodsId(result2), 
				2 => store.OpenMallStoreByGoodsIdThenBuy(result2), 
				3 => store.OpenMallStore(result2), 
				4 => store.OpenNoneMallStore(result2, result3), 
				_ => true, 
			};
		}
		if (!flag && lockTips != null && lockTips.Count > 0)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(lockTips.get_Item(0).value);
		}
		return true;
	}
}
