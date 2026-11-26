using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellHomeOrderConditionItem : UIModule
{
	private const string ON_CLICK = "onClick";

	private const string IMG_ICON = "imgIcon";

	private const string TXT_NUM = "txtNum";

	private LButtonBinderWrap<UnityAction> m_onClick;

	private LImageBinderWrap<string> m_imgIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtNum;

	private const string IMG_PROGRESS = "img_progress";

	private LImage m_imgProgress;

	private RewardData m_cacheData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgProgress = bind.GetComponent<LImage>("img_progress");
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_imgIcon = new LImageBinderWrap<string>("imgIcon", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txtNum", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClickImg;
	}

	public void Refresh(RewardData conditionItem)
	{
		m_cacheData = conditionItem;
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(conditionItem.itemType, conditionItem.itemId);
		m_imgIcon.Value = itemConfig.icon;
		int itemNum = conditionItem.itemNum;
		int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(conditionItem.itemId);
		float num = ((itemNum != 0) ? ((float)itemNumByItemId / (float)itemNum) : 0f);
		num = ((num > 1f) ? 1f : num);
		num = ((num < 0f) ? 0f : num);
		m_imgProgress.fillAmount = num * 0.785f + 0.103f;
		m_txtNum.Value = $"{Mathf.Min(itemNumByItemId, itemNum)}/{itemNum}";
	}

	public void OnClickImg()
	{
		if (m_cacheData.itemType != 0 && m_cacheData.itemId != 0)
		{
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", m_cacheData.itemType, m_cacheData.itemId);
		}
	}
}
