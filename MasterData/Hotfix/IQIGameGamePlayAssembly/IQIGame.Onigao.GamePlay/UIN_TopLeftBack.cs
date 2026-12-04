using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_TopLeftBack : UIBaseNode
{
	protected class UIB_UIN_TopLeftBack
	{
		public ExButtonBack btn_Back { get; protected set; }

		public ExButton btn_Info { get; protected set; }

		public ExButton btn_Home { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("btn_Back", out var value);
			btn_Back = value;
			__binding.TryGetVariableValue<ExButton>("btn_Info", out var value2);
			btn_Info = value2;
			__binding.TryGetVariableValue<ExButton>("btn_Home", out var value3);
			btn_Home = value3;
		}
	}

	public Action customCloseAction;

	public Action customHomeAction;

	protected UIB_UIN_TopLeftBack ui { get; set; }

	public ExButton btnBack => ui.btn_Back;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_TopLeftBack();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.btn_Back.onClick.AddListener(OnClickBack);
		ui.btn_Info.onClick.AddListener(OnClickInfo);
		ui.btn_Home.onClick.AddListener(OnClickHome);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnClickBack()
	{
		if (customCloseAction != null)
		{
			customCloseAction();
		}
		else
		{
			CloseUI();
		}
	}

	public void CloseUI()
	{
		MsgDispatcher.Broadcast(MsgEventType.UILeftBack, belongWindow.GetType(), belongWindow.createConfig.prefabName);
		belongWindow.Close();
	}

	public void Home()
	{
		CloseUI();
		GameScenePlayUtil.UIHome();
	}

	private void OnClickHome()
	{
		if (customHomeAction != null)
		{
			customHomeAction();
		}
		else
		{
			Home();
		}
	}

	private void OnClickInfo()
	{
	}
}
