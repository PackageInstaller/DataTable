using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIChooseFormation : UIBaseWindow
{
	protected class UIB_UIChooseFormation
	{
		public ExButton button_Close { get; protected set; }

		public GameObject formationTeam { get; protected set; }

		public GameObject emptyNode { get; protected set; }

		public ExLoopVerticalScrollRect loopVerticalScroll { get; protected set; }

		public GameObject teamsNode { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("button_Close", out var value);
			button_Close = value;
			__binding.TryGetVariableValue<GameObject>("formationTeam", out var value2);
			formationTeam = value2;
			__binding.TryGetVariableValue<GameObject>("emptyNode", out var value3);
			emptyNode = value3;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVerticalScroll", out var value4);
			loopVerticalScroll = value4;
			__binding.TryGetVariableValue<GameObject>("teamsNode", out var value5);
			teamsNode = value5;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIChooseFormation",
		layer = EUILayer.Normal
	};

	private LoopScrollAdapter<UIN_ChooseFormationCell> _chooseFormationCellsAdapter;

	private List<FormationData> _formationDatas = new List<FormationData>();

	private int _chooseFormationID;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIChooseFormation ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIChooseFormation();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_chooseFormationCellsAdapter = InitLoopScroll<UIN_ChooseFormationCell>(ui.loopVerticalScroll, OnFormationCellChallenge);
	}

	protected override void OnShow(UIBaseData data)
	{
		_chooseFormationID = (data as UD_ChooseFormation)?.chooseFormId ?? 0;
		RefreshView();
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.button_Close.onClick.AddListener(OnCloseBtnClick);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<FormationData>(MsgEventType.FormationChanged, RefreshFormationEvent);
		uiMsgDispatcher.AddListener(MsgEventType.FormationDefaultFomrIdChanged, RefreshDefaultFomrIdEvent);
	}

	protected override void OnDispose()
	{
	}

	private void OnCloseBtnClick()
	{
		Close();
	}

	private void RefreshView()
	{
		GameDataCenter.PlayerData.formation.GetNotEmptyFormations(_formationDatas);
		bool flag = _formationDatas.Count == 0;
		ui.formationTeam.SetActive(!flag);
		ui.emptyNode.SetActive(flag);
		if (!flag)
		{
			_chooseFormationCellsAdapter.RefillCells(_formationDatas.Count);
		}
	}

	private void OnFormationCellChallenge(UIN_ChooseFormationCell cell, int index)
	{
		cell.Show(_formationDatas.get_Item(index), _chooseFormationID, ChooseFormationCallBack);
	}

	private void ChooseFormationCallBack(int selectFormationID)
	{
		_chooseFormationID = selectFormationID;
		MsgDispatcher.Broadcast(MsgEventType.ChooseQuickFormationEvent, _chooseFormationID);
		RefreshView();
	}

	private void RefreshFormationEvent(FormationData data)
	{
		RefreshView();
	}

	private void RefreshDefaultFomrIdEvent()
	{
		RefreshView();
	}
}
