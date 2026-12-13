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

	public void UpdateSlot(WuDaoCupRewardSlotData _1)
	{
		if (_1 == null)
		{
			gameObject.SetActiveSafely(_1: false);
			return;
		}
		UpdateState(_1);
		UpdateLockText(_1.Difficulty);
		UpdateItemIcon(_1);
	}

	private void UpdateState(WuDaoCupRewardSlotData _1)
	{
		if (!(m_stateCtrl == null))
		{
			switch (_1.State)
			{
			case WuDaoCupRewardState.Received:
				m_stateCtrl.SetToUIStateExtra("Got", true);
				break;
			case WuDaoCupRewardState.Locked:
				m_stateCtrl.SetToUIStateExtra("Lock", true);
				break;
			default:
				m_stateCtrl.SetToUIStateExtra("Normal", true);
				break;
			}
		}
	}

	private void UpdateLockText(int _1)
	{
		ConfigDataWuDaoCupDifficultyInfo configDataWuDaoCupDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupDifficultyInfo(_1);
		m_lockText.SetTextSafely((configDataWuDaoCupDifficultyInfo != null) ? configDataWuDaoCupDifficultyInfo.Name : _1.ToString());
	}

	private void UpdateItemIcon(WuDaoCupRewardSlotData _1)
	{
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1.DropId, out var _2);
		BagItem bagItem = ((_2 != null && _2.Count > 0) ? _2.get_Item(0) : null);
		if (bagItem == null)
		{
			if (m_itemIconCtrl != null)
			{
				m_itemIconCtrl.SetActiveSafely(_1: false);
			}
			return;
		}
		if (m_itemIconCtrl == null)
		{
			m_itemIconCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummy, bagItem, true, true);
		}
		else
		{
			m_itemIconCtrl.SetActiveSafely(_1: true);
			m_itemIconCtrl.SetItemInfo(bagItem);
		}
		if (_1.State == WuDaoCupRewardState.Locked)
		{
			m_itemIconCtrl.ShowGreyState();
		}
		else
		{
			m_itemIconCtrl.ShowNorState();
		}
	}
}
