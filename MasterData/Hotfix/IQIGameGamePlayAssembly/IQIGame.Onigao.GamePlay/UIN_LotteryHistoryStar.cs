using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_LotteryHistoryStar : UIBaseNode
{
	protected class UIB_UIN_LotteryHistoryStar
	{
		public GameObject image_Dark { get; protected set; }

		public GameObject image_Light { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("image_Dark", out var value);
			image_Dark = value;
			__binding.TryGetVariableValue<GameObject>("image_Light", out var value2);
			image_Light = value2;
		}
	}

	protected UIB_UIN_LotteryHistoryStar ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_LotteryHistoryStar();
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
