using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_OpEventDailySignIn : UIBaseNode
{
	protected class UIB_UIN_OpEventDailySignIn
	{
		public ExText textTime { get; protected set; }

		public ExButton button_Info { get; protected set; }

		public GameObject mould { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textTime", out var value);
			textTime = value;
			__binding.TryGetVariableValue<ExButton>("button_Info", out var value2);
			button_Info = value2;
			__binding.TryGetVariableValue<GameObject>("mould", out var value3);
			mould = value3;
		}
	}

	private int _operationEventId;

	private List<OpDailySignInDayData> _opEventDailySignInQuests = new List<OpDailySignInDayData>();

	private ListScrollAdapter<UIN_OpEventDailySignInDay> _opEventDailySignInDays;

	private CfgDailySignInEvent _cfgDailySignInEvent;

	protected UIB_UIN_OpEventDailySignIn ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_OpEventDailySignIn();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_opEventDailySignInDays = InitListScroll<UIN_OpEventDailySignInDay>(ui.mould, OnSignInDayChange);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.button_Info.onClick.AddListener(OnClickInfoBtn);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		foreach (OpDailySignInDayData opEventDailySignInQuest in _opEventDailySignInQuests)
		{
			ClassPool<OpDailySignInDayData>.Put(opEventDailySignInQuest);
		}
		_opEventDailySignInQuests.Clear();
	}

	public void Show(int operationId)
	{
		_operationEventId = operationId;
		Refresh();
		Show();
	}

	private void Refresh()
	{
		if (Singleton<OperationsEventModule>.Instance.TryGetOperationEventInfo(_operationEventId, out var opInfo))
		{
			ui.textTime.text = APIUIActivity.GetOpEventDailySignInTime(opInfo.startTime, opInfo.endTime, opInfo.closeTime);
			_cfgDailySignInEvent = TableCenter.dailySignInEvent.Get(opInfo.dataCfgId);
			Singleton<OpEventDailySignInModule>.Instance.GetOpDailySignInQuests(opInfo.dataCfgId, _opEventDailySignInQuests);
			_opEventDailySignInDays.RefillCells(_opEventDailySignInQuests.Count);
		}
	}

	private void OnSignInDayChange(UIN_OpEventDailySignInDay cell, int index)
	{
		cell.Show(_opEventDailySignInQuests.get_Item(index));
	}

	private void OnClickInfoBtn()
	{
		if (_cfgDailySignInEvent != null)
		{
			OpenUI<UIDailyActivityTips>(UD_UIDailyActivityTips.Create(_cfgDailySignInEvent.Desc));
		}
	}
}
