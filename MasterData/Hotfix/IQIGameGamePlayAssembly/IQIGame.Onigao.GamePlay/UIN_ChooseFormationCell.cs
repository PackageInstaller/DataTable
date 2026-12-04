using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ChooseFormationCell : UIBaseNode
{
	protected class UIB_UIN_ChooseFormationCell
	{
		public ExText text_Name { get; protected set; }

		public GameObject currentTeam { get; protected set; }

		public ExButton button { get; protected set; }

		public GameObject formationPos { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_Name", out var value);
			text_Name = value;
			__binding.TryGetVariableValue<GameObject>("currentTeam", out var value2);
			currentTeam = value2;
			__binding.TryGetVariableValue<ExButton>("button", out var value3);
			button = value3;
			__binding.TryGetVariableValue<GameObject>("formationPos", out var value4);
			formationPos = value4;
		}
	}

	private ListScrollAdapter<UIN_CommonFormationPos> _formationPosAdapter;

	private FormationData _formationData;

	private Action<int> _chooseFormationCallBack;

	private int _currentSelectForamtionId;

	protected UIB_UIN_ChooseFormationCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ChooseFormationCell();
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
		_chooseFormationCallBack = null;
	}

	protected override void AddUGUIListener()
	{
		ui.button.onClick.AddListener(OnClickButton);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(FormationData formationData, int currentSelectForamtionId, Action<int> chooseFormationCallBack)
	{
		Show();
		_formationData = formationData;
		_currentSelectForamtionId = currentSelectForamtionId;
		_chooseFormationCallBack = chooseFormationCallBack;
		RefreshView();
	}

	private void RefreshView()
	{
		if (_formationData == null)
		{
			_formationPosAdapter.RefillCells(4);
			return;
		}
		_formationPosAdapter.RefillCells(_formationData.heroes.Count);
		ui.text_Name.text = APIUIFormation.GetFormNameText(_formationData.formName, _formationData.formId);
		bool flag = _currentSelectForamtionId == _formationData.formId;
		ui.currentTeam.SetActive(flag);
		ui.button.SetActive(!flag);
	}

	private void OnBattleHeroCellChanged(UIN_CommonFormationPos cell, int index)
	{
		FormationHeroData formationHeroData = _formationData?.GetFormationHeroData(index + 1);
		cell.Show(formationHeroData);
	}

	private void OnClickButton()
	{
		if (_currentSelectForamtionId != _formationData.formId)
		{
			_chooseFormationCallBack?.Invoke(_formationData.formId);
		}
	}
}
