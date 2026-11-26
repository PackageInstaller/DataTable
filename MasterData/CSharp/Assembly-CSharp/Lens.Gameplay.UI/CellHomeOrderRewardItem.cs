using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellHomeOrderRewardItem : UIModule
{
	private const string IMG_ICON = "imgIcon";

	private const string TXT_NUM = "txtNum";

	private const string GO_UP = "go_up";

	private const string ON_CLICK_ICON = "onClickIcon";

	private LImageBinderWrap<string> m_imgIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtNum;

	private GameObjectBinderWrapBool m_goUp;

	private LButtonBinderWrap<UnityAction> m_onClickIcon;

	private RewardData m_cacheRewardData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("imgIcon", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txtNum", bind);
		m_goUp = new GameObjectBinderWrapBool("go_up", bind);
		m_onClickIcon = new LButtonBinderWrap<UnityAction>("onClickIcon", bind);
	}

	public override void Created()
	{
		m_onClickIcon.Add = OnClickIcon;
	}

	public void Refresh(RewardData reward, bool hasMonthCard)
	{
		m_cacheRewardData = reward;
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(reward.itemType, reward.itemId);
		m_imgIcon.Value = itemConfig.icon;
		m_txtNum.Value = $"X{reward.itemNum}";
		IReadOnlyList<IReadOnlyList<int>> readOnlyList = TDGameExtend.listListVal(TDGameTable.GetData("MONTHLY_CADR_HOME_BUFF_ITEM"));
		if (readOnlyList.Count != 0)
		{
			m_goUp.Value = (readOnlyList.get_Item(0).get_Item(0) == reward.itemType && readOnlyList.get_Item(0).get_Item(1) == reward.itemId) & hasMonthCard;
		}
	}

	private void OnClickIcon()
	{
		if (m_cacheRewardData.itemId != 0 && m_cacheRewardData.itemType != 0)
		{
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", m_cacheRewardData.itemType, m_cacheRewardData.itemId);
		}
	}
}
