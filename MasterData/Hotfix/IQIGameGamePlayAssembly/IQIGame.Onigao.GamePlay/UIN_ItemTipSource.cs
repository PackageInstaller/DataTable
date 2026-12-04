using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ItemTipSource : UIBaseNode
{
	protected class UIB_UIN_ItemTipSource
	{
		public GameObject state_Lock { get; protected set; }

		public GameObject state_Unlock { get; protected set; }

		public ExText text_Source { get; protected set; }

		public ExButton button_Jump { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("state_Lock", out var value);
			state_Lock = value;
			__binding.TryGetVariableValue<GameObject>("state_Unlock", out var value2);
			state_Unlock = value2;
			__binding.TryGetVariableValue<ExText>("text_Source", out var value3);
			text_Source = value3;
			__binding.TryGetVariableValue<ExButton>("button_Jump", out var value4);
			button_Jump = value4;
		}
	}

	protected UIB_UIN_ItemTipSource ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ItemTipSource();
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
