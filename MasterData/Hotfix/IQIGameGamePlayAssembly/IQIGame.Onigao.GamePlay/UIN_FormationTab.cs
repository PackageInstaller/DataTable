using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_FormationTab : UIBaseNode
{
	protected class UIB_UIN_FormationTab
	{
		public GameObject usedRoot { get; protected set; }

		public ExText title { get; protected set; }

		public ExText titleOn { get; protected set; }

		public ExText txtOrderOff { get; protected set; }

		public ExText txtOrderOn { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("usedRoot", out var value);
			usedRoot = value;
			__binding.TryGetVariableValue<ExText>("title", out var value2);
			title = value2;
			__binding.TryGetVariableValue<ExText>("titleOn", out var value3);
			titleOn = value3;
			__binding.TryGetVariableValue<ExText>("txtOrderOff", out var value4);
			txtOrderOff = value4;
			__binding.TryGetVariableValue<ExText>("txtOrderOn", out var value5);
			txtOrderOn = value5;
		}
	}

	private int _tabIndex;

	protected UIB_UIN_FormationTab ui { get; set; }

	private UIMsgDispatcher curMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_FormationTab();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddMsgListeners()
	{
		curMsgDispatcher.AddListener<FormationData>(MsgEventType.FormationChanged, OnFormationChanged);
	}

	public void Show(FormationData data)
	{
		_tabIndex = -1;
		if (data != null)
		{
			Show();
			_tabIndex = data.formId - 1;
			string formNameText = APIUIFormation.GetFormNameText(data.formName, data.formId);
			ui.title.text = formNameText;
			ui.titleOn.text = formNameText;
			string formOrderText = APIUIFormation.GetFormOrderText(data.formId);
			ui.txtOrderOff.text = formOrderText;
			ui.txtOrderOn.text = formOrderText;
			ui.usedRoot.SetActive(data.formId == Singleton<FormationModule>.Instance.defaultFormId);
		}
	}

	private void OnFormationChanged(FormationData formationData)
	{
		if (_tabIndex == formationData.formId - 1)
		{
			string formNameText = APIUIFormation.GetFormNameText(formationData.formName, formationData.formId);
			ui.title.text = formNameText;
			ui.titleOn.text = formNameText;
		}
	}

	protected override void OnDispose()
	{
	}
}
