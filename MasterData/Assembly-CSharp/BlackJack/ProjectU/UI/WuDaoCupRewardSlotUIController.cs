using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupRewardSlotUIController : UIControllerBase
{
	private CommonItemIconUIController m_itemIconCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy;

	[AutoBind("./Lock/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockText;

	public void UpdateSlot(WuDaoCupRewardSlotData p1)
	{
		if (p1 == null)
		{
			gameObject.SetActiveSafely(p2: false);
			return;
		}
		UpdateState(p1);
		UpdateLockText(p1.Difficulty);
		UpdateItemIcon(p1);
	}

	private void UpdateState(WuDaoCupRewardSlotData p1)
	{
		if (!(m_stateCtrl == null))
		{
			switch (p1.State)
			{
			case WuDaoCupRewardState.Received:
				m_stateCtrl.SetToUIStateExtra("Got", p2: true);
				break;
			case WuDaoCupRewardState.Locked:
				m_stateCtrl.SetToUIStateExtra("Lock", p2: true);
				break;
			default:
				m_stateCtrl.SetToUIStateExtra("Normal", p2: true);
				break;
			}
		}
	}

	private void UpdateLockText(int p1)
	{
		ConfigDataWuDaoCupDifficultyInfo configDataWuDaoCupDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupDifficultyInfo(p1);
		m_lockText.SetTextSafely((configDataWuDaoCupDifficultyInfo != null) ? configDataWuDaoCupDifficultyInfo.Name : p1.ToString());
	}

	private void UpdateItemIcon(WuDaoCupRewardSlotData p1)
	{
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1.DropId, out var p2);
		BagItem bagItem = ((p2 != null && p2.Count > 0) ? p2.get_Item(0) : null);
		if (bagItem == null)
		{
			if (m_itemIconCtrl != null)
			{
				m_itemIconCtrl.SetActiveSafely(p2: false);
			}
			return;
		}
		if (m_itemIconCtrl == null)
		{
			m_itemIconCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummy, bagItem, p3: true, p4: true);
		}
		else
		{
			m_itemIconCtrl.SetActiveSafely(p2: true);
			m_itemIconCtrl.SetItemInfo(bagItem);
		}
		if (p1.State == WuDaoCupRewardState.Locked)
		{
			m_itemIconCtrl.ShowGreyState();
		}
		else
		{
			m_itemIconCtrl.ShowNorState();
		}
	}
}
