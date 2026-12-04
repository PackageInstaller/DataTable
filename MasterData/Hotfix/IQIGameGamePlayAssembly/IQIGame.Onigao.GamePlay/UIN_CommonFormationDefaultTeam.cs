using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonFormationDefaultTeam : UIBaseNode
{
	protected class UIB_UIN_CommonFormationDefaultTeam
	{
		public ExText textRecommended { get; protected set; }

		public ExText textPower { get; protected set; }

		public GameObject formationPos { get; protected set; }

		public ExButton button_Role { get; protected set; }

		public ExButton buttonChangeTeam { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textRecommended", out var value);
			textRecommended = value;
			__binding.TryGetVariableValue<ExText>("textPower", out var value2);
			textPower = value2;
			__binding.TryGetVariableValue<GameObject>("formationPos", out var value3);
			formationPos = value3;
			__binding.TryGetVariableValue<ExButton>("button_Role", out var value4);
			button_Role = value4;
			__binding.TryGetVariableValue<ExButton>("buttonChangeTeam", out var value5);
			buttonChangeTeam = value5;
		}
	}

	private ListScrollAdapter<UIN_CommonFormationPos> _formationPosAdapter;

	private int _recommendedPower;

	public FormationData formationData;

	private int _formationID;

	protected UIB_UIN_CommonFormationDefaultTeam ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonFormationDefaultTeam();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_formationPosAdapter = InitListScroll<UIN_CommonFormationPos>(ui.formationPos, OnBattleHeroCellChanged);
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
		ui.button_Role.onClick.AddListener(OnClickTeamFormation);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<FormationData>(MsgEventType.FormationChanged, RefreshFormationEvent);
		uiMsgDispatcher.AddListener(MsgEventType.FormationDefaultFomrIdChanged, RefreshDefaultFormldEvent);
		uiMsgDispatcher.AddListener<int>(MsgEventType.ChooseQuickFormationEvent, OnChooseQuickFormationEvent);
		uiMsgDispatcher.AddListener<int>(MsgEventType.OneHeroChanged, OnHeroChanged);
	}

	protected override void OnDispose()
	{
	}

	public void Show(int recommendedPower, int formId)
	{
		Show();
		_recommendedPower = recommendedPower;
		_formationID = formId;
		ReFreshView();
	}

	private void OnChooseQuickFormationEvent(int selectFormationID)
	{
		_formationID = selectFormationID;
		ReFreshView();
	}

	private void ReFreshView()
	{
		formationData = Singleton<FormationModule>.Instance.GetFormation(_formationID);
		ShowFormation();
	}

	private void OnHeroChanged(int heroCid)
	{
		foreach (KeyValuePair<int, FormationHeroData> hero in formationData.heroes)
		{
			hero.Deconstruct(out var _, out var value);
			if (value.cid == heroCid)
			{
				ShowFormation();
				break;
			}
		}
	}

	private void RefreshFormationEvent(FormationData data)
	{
		if (formationData != null && data.formId == formationData.formId)
		{
			formationData = data;
			ShowFormation();
		}
	}

	private void RefreshDefaultFormldEvent()
	{
		ReFreshView();
	}

	private void ShowFormation()
	{
		ui.textRecommended.text = _recommendedPower.ToString();
		if (formationData == null)
		{
			_formationPosAdapter.RefillCells(4);
			ui.textPower.text = "";
		}
		else
		{
			ui.textPower.text = APICommon.GetCommonForamtionPower(formationData.fightPower, _recommendedPower);
			_formationPosAdapter.RefillCells(formationData.heroes.Count);
		}
	}

	private void OnBattleHeroCellChanged(UIN_CommonFormationPos cell, int index)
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
