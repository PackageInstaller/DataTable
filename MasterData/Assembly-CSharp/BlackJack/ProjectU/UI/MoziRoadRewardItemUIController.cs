using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MoziRoadRewardItemUIController : UIControllerBase
{
	public Action<MoziRoadRewardItemUIController> EventOnUIItemUpdate;

	public Action<MoziRoadRewardItemUIController> EventOnGetBtnClick;

	private int m_itemIndex;

	private MoziRoadRewardItemData m_data;

	private List<CommonItemIconUIController> m_itemCtrlList = new List<CommonItemIconUIController>();

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_getBtn;

	[AutoBind("./GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_gotStateCtrl;

	[AutoBind("./ScoreValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreValueText;

	[AutoBind("./ItemDummyGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./ItemDummyGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./ItemDummyGroup/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	public int ItemIndex => m_itemIndex;

	public MoziRoadRewardItemData Data => m_data;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GetComponent<PoolObject>().EventOnScrollCellIndex += ScrollCellIndex;
		SetButtonClickListener("m_getBtn", OnGetBtnClick);
		m_getBtn.transition = Selectable.Transition.None;
		m_itemCtrlList.Clear();
		InitItemCtrl(m_itemDummy1);
		InitItemCtrl(m_itemDummy2);
		InitItemCtrl(m_itemDummy3);
	}

	public void UpdateView(MoziRoadRewardItemData p1, int p2)
	{
		m_data = p1;
		if (p1 != null && p1.RewardConfig != null)
		{
			m_stateCtrl.SetToUIStateExtra((m_itemIndex % 2 == 0) ? "White" : "Normal");
			CommonUIStateController gotStateCtrl = m_gotStateCtrl;
			string p3;
			if (p1.IsGot)
			{
				p3 = "Got";
			}
			else
			{
				p3 = ((p2 >= p1.RewardConfig.Score) ? "Normal" : "Grey");
			}
			gotStateCtrl.SetToUIStateExtra(p3);
			m_getBtn.interactable = !p1.IsGot && p2 >= p1.RewardConfig.Score;
			m_scoreValueText.text = p1.RewardConfig.Score.ToString();
			UIUtility.RefreshItemCtrlListByDropGroup(m_itemCtrlList, p1.RewardConfig.Reward, p3: true);
		}
	}

	private void ScrollCellIndex(int p1)
	{
		m_itemIndex = p1;
		if (EventOnUIItemUpdate != null)
		{
			EventOnUIItemUpdate(this);
		}
	}

	private void OnGetBtnClick(UIControllerBase p1)
	{
		if (UIControllerBase.CheckAndUpdateCurrFrameButtonClickStateInfo() && EventOnGetBtnClick != null)
		{
			EventOnGetBtnClick(this);
		}
	}

	private void InitItemCtrl(GameObject p1)
	{
		m_itemCtrlList.Add(UIUtility.AttachCommonItemIconCtrl(p1.transform, p2: true, p3: false));
	}
}
