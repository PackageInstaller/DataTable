using System;
using System.Collections.Generic;
using App.GameLogic.Controller;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_RogueTalent : UIBase
{
	public Transform trans_talentParent;

	public UIController uictrl_tip;

	public UILabel label_count;

	public UILabel label_name;

	public UILabel label_des;

	public UILabel label_costItemTopCount;

	public UI2DSprite sprite_costItemIcon;

	public UILabel label_costItemCount;

	public NewCommonLoopScrollList scroll;

	private Ctrl_RogueTalent _ctrlRogueTalent;

	private GameData_RogueTalent _curSelectData;

	public List<List<int>> _groupList;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueEvent_TalentSelectChanged>(OnSelectChanged);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueEvent_TalentStatusChanged>(OnTalentStatusChanged);
		_ctrlRogueTalent = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_RogueTalent>();
		_ctrlRogueTalent.RefreshTalentInfo();
		scroll.refreshFunc = (int index, Transform trans) =>
		{
			Group_RogueTalent component = trans.GetComponent<Group_RogueTalent>();
			component.name = "RogueTalentGroup" + index;
			component.Refresh(_groupList.get_Item(index), _curSelectData.ID);
			component.ShowLine(index != _groupList.Count - 1);
		};
		_groupList = _ctrlRogueTalent.GetGroupList();
		int id = 0;
		int num = 0;
		bool flag = false;
		for (int num2 = 0; num2 < _groupList.Count; num2++)
		{
			List<int> list = _groupList.get_Item(num2);
			num = num2;
			for (int num3 = 0; num3 < list.Count; num3++)
			{
				id = list.get_Item(num3);
				int talentStatus = _ctrlRogueTalent.GetTalentStatus(id);
				if (talentStatus > 0 && talentStatus < 3)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		_curSelectData = _ctrlRogueTalent.GetTalentData(id);
		if (_curSelectData != null)
		{
			scroll.RefreshList(_groupList.Count);
			if (num < _groupList.Count - 1)
			{
				SpringPanel.Begin(scroll.gameObject, new Vector3(0f, (float)num * scroll.RowSpace, 0f), 8f);
			}
			else
			{
				SpringPanel.Begin(scroll.gameObject, new Vector3(0f, (float)Math.Max(num - 1, 0) * scroll.RowSpace, 0f), 8f);
			}
			RefreshSelecteData();
		}
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueEvent_TalentSelectChanged>(OnSelectChanged);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueEvent_TalentStatusChanged>(OnTalentStatusChanged);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_RogueTalent", PrefabName);
	}

	private void OnSelectChanged(int selectId)
	{
		_curSelectData = _ctrlRogueTalent.GetTalentData(selectId);
		RefreshSelecteData();
		Buttom_RogueTalent[] componentsInChildren = scroll.GetComponentsInChildren<Buttom_RogueTalent>(includeInactive: false);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].RefreshSelect(_curSelectData.ID);
		}
	}

	private void OnTalentStatusChanged()
	{
		Buttom_RogueTalent[] componentsInChildren = scroll.GetComponentsInChildren<Buttom_RogueTalent>(includeInactive: false);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].RefreshStatus();
		}
		RefreshSelecteData();
	}

	private void RefreshSelecteData()
	{
		uictrl_tip.Switch(_ctrlRogueTalent.GetTalentStatus(_curSelectData.ID));
		int leftTalentPoint = _ctrlRogueTalent.GetLeftTalentPoint();
		label_costItemTopCount.text = leftTalentPoint.ToString();
		label_name.text = _curSelectData.name;
		label_des.text = _curSelectData.desc;
		label_count.text = _ctrlRogueTalent.ActivedCount.ToString();
		int cost = _curSelectData.cost;
		GLMisc.SetText(label_costItemCount, cost.ToString());
	}

	public void CB_OnClickActiveBtn()
	{
		int cost = _curSelectData.cost;
		int leftTalentPoint = _ctrlRogueTalent.GetLeftTalentPoint();
		if (cost > leftTalentPoint)
		{
			CommonUI.ShowFloatText(Localization.Get("UI_RogueTalentNotEnough"));
		}
		else
		{
			_ctrlRogueTalent.ActiveTalent(_curSelectData.ID);
		}
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
