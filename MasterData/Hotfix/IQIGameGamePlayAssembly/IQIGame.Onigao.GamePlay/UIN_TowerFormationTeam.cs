using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_TowerFormationTeam : UIBaseNode
{
	protected class UIB_UIN_TowerFormationTeam
	{
		public ExText textRecommended { get; protected set; }

		public ExText textPower { get; protected set; }

		public GameObject formationPos { get; protected set; }

		public ExButton buttonChangeTeam { get; protected set; }

		public ExButton buttonTeamFormation { get; protected set; }

		public ExText textTeamName { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textRecommended", out var value);
			textRecommended = value;
			__binding.TryGetVariableValue<ExText>("textPower", out var value2);
			textPower = value2;
			__binding.TryGetVariableValue<GameObject>("formationPos", out var value3);
			formationPos = value3;
			__binding.TryGetVariableValue<ExButton>("buttonChangeTeam", out var value4);
			buttonChangeTeam = value4;
			__binding.TryGetVariableValue<ExButton>("buttonTeamFormation", out var value5);
			buttonTeamFormation = value5;
			__binding.TryGetVariableValue<ExText>("textTeamName", out var value6);
			textTeamName = value6;
		}
	}

	private int _recommendedPower;

	public FormationData formationData;

	private ListScrollAdapter<UIN_CommonFormationPos> _formationPosAdapter;

	private int _formationID;

	protected UIB_UIN_TowerFormationTeam ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_TowerFormationTeam();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_formationPosAdapter = InitListScroll<UIN_CommonFormationPos>(ui.formationPos, OnFormationPosChanged);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.buttonChangeTeam.onClick.AddListener(OnClickChangeTeam);
		ui.buttonTeamFormation.onClick.AddListener(OnClickTeamFormation);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<FormationData>(MsgEventType.FormationChanged, RefreshFormation);
		uiMsgDispatcher.AddListener(MsgEventType.FormationDefaultFomrIdChanged, RefreshDefaultFomrldEvent);
		uiMsgDispatcher.AddListener<int>(MsgEventType.ChooseQuickFormationEvent, OnChooseQuickFormationEvent);
		uiMsgDispatcher.AddListener<int>(MsgEventType.OneHeroChanged, OnHeroChanged);
	}

	protected override void OnDispose()
	{
	}

	public void Show(int recommendedPower, int formId)
	{
		_recommendedPower = recommendedPower;
		_formationID = formId;
		RefreshView();
		Show();
	}

	private void OnChooseQuickFormationEvent(int selectFormationID)
	{
		_formationID = selectFormationID;
		RefreshView();
	}

	private void OnHeroChanged(int heroCid)
	{
		foreach (KeyValuePair<int, FormationHeroData> hero in formationData.heroes)
		{
			hero.Deconstruct(out var _, out var value);
			if (value.cid == heroCid)
			{
				RefreshView();
				break;
			}
		}
	}

	private void RefreshFormation(FormationData data)
	{
		if (formationData != null && formationData.formId == data.formId)
		{
			formationData = data;
			RefreshView();
		}
	}

	private void RefreshDefaultFomrldEvent()
	{
		RefreshView();
	}

	private void RefreshView()
	{
		formationData = Singleton<FormationModule>.Instance.GetFormation(_formationID);
		ui.textRecommended.text = _recommendedPower.ToString();
		if (formationData == null)
		{
			_formationPosAdapter.RefillCells(4);
			ui.textTeamName.text = "";
			ui.textPower.text = "";
		}
		else
		{
			_formationPosAdapter.RefillCells(formationData.heroes.Count);
			string formNameText = APIUIFormation.GetFormNameText(formationData.formName, formationData.formId);
			ui.textTeamName.text = formNameText;
			ui.textPower.text = APICommon.GetCommonForamtionPower(formationData.fightPower, _recommendedPower);
		}
	}

	private void OnFormationPosChanged(UIN_CommonFormationPos cell, int index)
	{
		FormationHeroData formationHeroData = formationData?.GetFormationHeroData(index + 1);
		cell.Show(formationHeroData);
	}

	private void OnClickTeamFormation()
	{
		if (formationData != null && formationData.heroCountInForm > 0)
		{
			OpenUI<UIFormation>(UD_Formation.Create(formationData.formId));
		}
		else
		{
			OnClickChangeTeam();
		}
	}

	private void OnClickChangeTeam()
	{
		if (formationData != null)
		{
			OpenUI<UIChooseFormation>(UD_ChooseFormation.Create(formationData.formId));
		}
		else
		{
			OpenUI<UIChooseFormation>();
		}
	}
}
