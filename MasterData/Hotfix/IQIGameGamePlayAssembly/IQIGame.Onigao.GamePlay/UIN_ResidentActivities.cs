using System.Collections.Generic;
using System.Linq;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ResidentActivities : UIBaseNode
{
	protected class UIB_UIN_ResidentActivities
	{
		public ExLoopHorizontalScrollRect ResidentActivityChallenges { get; protected set; }

		public ExText challengeName { get; protected set; }

		public ExText challengeInfo { get; protected set; }

		public ExButton enterBtn { get; protected set; }

		public ExText textRewardDesc { get; protected set; }

		public ExRawImage rawImage_BG02 { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("ResidentActivityChallenges", out var value);
			ResidentActivityChallenges = value;
			__binding.TryGetVariableValue<ExText>("challengeName", out var value2);
			challengeName = value2;
			__binding.TryGetVariableValue<ExText>("challengeInfo", out var value3);
			challengeInfo = value3;
			__binding.TryGetVariableValue<ExButton>("enterBtn", out var value4);
			enterBtn = value4;
			__binding.TryGetVariableValue<ExText>("textRewardDesc", out var value5);
			textRewardDesc = value5;
			__binding.TryGetVariableValue<ExRawImage>("rawImage_BG02", out var value6);
			rawImage_BG02 = value6;
		}
	}

	private int _indexSelected;

	private List<TrialResidentActivityData> _trialActivityDatas;

	private LoopScrollAdapter<UIN_ResidentActivityCell> _trialActivitiesAdapter;

	public int selectActivityID;

	protected UIB_UIN_ResidentActivities ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ResidentActivities();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_trialActivitiesAdapter = InitLoopScroll<UIN_ResidentActivityCell>(ui.ResidentActivityChallenges, OnResidentActivityChallenge);
		_trialActivitiesAdapter.InitSelector(UnitSelectType.ByExToggle, OnResidentActivitySelected);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.enterBtn.onClick.AddListener(OnClickEnterBtn);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(int residentActivityID)
	{
		Show();
		_indexSelected = 0;
		_trialActivityDatas = Singleton<TrialResidentActivityModule>.Instance.trialActivities.Values.ToList();
		if (residentActivityID > 0)
		{
			int num = _trialActivityDatas.FindIndex((TrialResidentActivityData data) => data.activityID == residentActivityID);
			if (num != -1)
			{
				_indexSelected = num;
			}
		}
		_trialActivitiesAdapter.RefillCells(_trialActivityDatas.Count, _indexSelected);
	}

	private void OnResidentActivitySelected(int index, UIN_ResidentActivityCell node, bool isOn)
	{
		if (!isOn)
		{
			node.SetSelect(isSelect: false);
			return;
		}
		_indexSelected = index;
		node?.SetSelect(isSelect: true);
		ShowChallengeInfo();
	}

	private void OnResidentActivityChallenge(UIN_ResidentActivityCell cell, int index)
	{
		TrialResidentActivityData residentActivityData = _trialActivityDatas.get_Item(index);
		cell.Show(residentActivityData);
		cell.RefreshChoose(_indexSelected == index);
	}

	private void ShowChallengeInfo()
	{
		TrialResidentActivityData trialResidentActivityData = _trialActivityDatas.get_Item(_indexSelected);
		ui.challengeName.text = trialResidentActivityData.activityName;
		ui.challengeInfo.text = trialResidentActivityData.activityDescription;
		selectActivityID = trialResidentActivityData.activityID;
		if (!string.IsNullOrEmpty(trialResidentActivityData.bigBg_fullPath))
		{
			SetRawImageTexture(ui.rawImage_BG02, trialResidentActivityData.bigBg_fullPath);
		}
	}

	private void OnClickEnterBtn()
	{
		TrialResidentActivityData trialResidentActivityData = _trialActivityDatas.get_Item(_indexSelected);
		if (trialResidentActivityData.activityType == TrialResidentActivitiesType.WorldBoss)
		{
			OpenUI<UIWorldBossMain>(UD_WorldBossMain.Create(trialResidentActivityData.activityID));
		}
	}
}
