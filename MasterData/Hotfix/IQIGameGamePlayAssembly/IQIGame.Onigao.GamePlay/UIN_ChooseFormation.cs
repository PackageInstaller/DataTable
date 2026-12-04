using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ChooseFormation : UIBaseNode
{
	protected class UIB_UIN_ChooseFormation
	{
		public ExText text_Name { get; protected set; }

		public GameObject currentTeam { get; protected set; }

		public ExButton button { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_Name", out var value);
			text_Name = value;
			__binding.TryGetVariableValue<GameObject>("currentTeam", out var value2);
			currentTeam = value2;
			__binding.TryGetVariableValue<ExButton>("button", out var value3);
			button = value3;
		}
	}

	protected UIB_UIN_ChooseFormation ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ChooseFormation();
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

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}
}
