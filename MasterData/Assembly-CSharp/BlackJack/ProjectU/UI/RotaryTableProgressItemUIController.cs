using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RotaryTableProgressItemUIController : UIControllerBase
{
	public Text m_cycleTxt;

	public Action<int> EventOnReqGetReward;

	private RotaryTableProgressItemData m_data;

	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy;

	[AutoBind("./EffectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_effectStateCtrl;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redPointObj;

	public int Index { get; private set; }

	public RotaryTableProgressItemData Data => m_data;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = UIUtility.AttachCommonItemIconCtrl(m_itemDummy, _1: true, _1: false, OnItemClick);
		if (m_itemCtrl != null)
		{
			m_itemCtrl.transform.SetAsFirstSibling();
		}
	}

	public void Refresh(int _1, RotaryTableProgressItemData _1)
	{
		Index = _1;
		m_data = _1;
		if (_1 != null)
		{
			if ((bool)m_cycleTxt)
			{
				m_cycleTxt.text = _1.value.ToString();
			}
			if (_1.rewardState == RotaryTableProgressItemData.RewardState.Got)
			{
				m_rootStateCtrl.SetToUIStateExtra((_1 % 2 == 0) ? "Got1" : "Got2", true, false);
			}
			else if (_1.rewardState == RotaryTableProgressItemData.RewardState.CanGet)
			{
				m_rootStateCtrl.SetToUIStateExtra("CanGet", true, false);
			}
			else
			{
				m_rootStateCtrl.SetToUIStateExtra("CanNotGet", true, false);
			}
			m_redPointObj.SetActiveSafely(_1.rewardState == RotaryTableProgressItemData.RewardState.CanGet);
			string text = ((_1.rewardState == RotaryTableProgressItemData.RewardState.CanGet) ? "Show" : "Close");
			m_effectStateCtrl.SetToUIStateExtra(text, true, false);
			UIUtility.RefreshItemCtrlByDropGroup(m_itemCtrl, _1.dropId, true);
		}
	}

	private void OnItemClick(UIControllerBase _1)
	{
		if (m_data != null && m_data.rewardState == RotaryTableProgressItemData.RewardState.CanGet)
		{
			if (EventOnReqGetReward != null)
			{
				EventOnReqGetReward(m_data.value);
			}
		}
		else
		{
			m_itemCtrl.OnDefaultItemIconClickEvent(m_itemCtrl);
		}
	}
}
