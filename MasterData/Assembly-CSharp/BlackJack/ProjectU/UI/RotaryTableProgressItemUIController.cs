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
		m_itemCtrl = UIUtility.AttachCommonItemIconCtrl(m_itemDummy, p2: true, p3: false, OnItemClick);
		if (m_itemCtrl != null)
		{
			m_itemCtrl.transform.SetAsFirstSibling();
		}
	}

	public void Refresh(int p1, RotaryTableProgressItemData p2)
	{
		Index = p1;
		m_data = p2;
		if (p2 != null)
		{
			if ((bool)m_cycleTxt)
			{
				m_cycleTxt.text = p2.value.ToString();
			}
			if (p2.rewardState == RotaryTableProgressItemData.RewardState.Got)
			{
				m_rootStateCtrl.SetToUIStateExtra((p1 % 2 == 0) ? "Got1" : "Got2", p2: true, p3: false);
			}
			else if (p2.rewardState == RotaryTableProgressItemData.RewardState.CanGet)
			{
				m_rootStateCtrl.SetToUIStateExtra("CanGet", p2: true, p3: false);
			}
			else
			{
				m_rootStateCtrl.SetToUIStateExtra("CanNotGet", p2: true, p3: false);
			}
			m_redPointObj.SetActiveSafely(p2.rewardState == RotaryTableProgressItemData.RewardState.CanGet);
			string p3 = ((p2.rewardState == RotaryTableProgressItemData.RewardState.CanGet) ? "Show" : "Close");
			m_effectStateCtrl.SetToUIStateExtra(p3, p2: true, p3: false);
			UIUtility.RefreshItemCtrlByDropGroup(m_itemCtrl, p2.dropId, p3: true);
		}
	}

	private void OnItemClick(UIControllerBase p1)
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
