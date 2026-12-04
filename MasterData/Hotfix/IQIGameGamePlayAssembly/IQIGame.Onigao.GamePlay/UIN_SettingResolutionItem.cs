using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SettingResolutionItem : UIBaseNode
{
	protected class UIB_UIN_SettingResolutionItem
	{
		public ExText text_Resolution { get; protected set; }

		public ExButton button { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_Resolution", out var value);
			text_Resolution = value;
			__binding.TryGetVariableValue<ExButton>("button", out var value2);
			button = value2;
		}
	}

	private Action<Resolution> _selectCallBack;

	private Resolution _resolution;

	protected UIB_UIN_SettingResolutionItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SettingResolutionItem();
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
		_selectCallBack = null;
	}

	protected override void AddUGUIListener()
	{
		ui.button.onClick.AddListener(OnBtnClick);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(Resolution resolution, Action<Resolution> selectCallBack)
	{
		Show();
		_selectCallBack = selectCallBack;
		_resolution = resolution;
		ui.text_Resolution.text = string.Format($" {resolution.width}x{resolution.height}");
	}

	private void OnBtnClick()
	{
		_selectCallBack?.Invoke(_resolution);
	}
}
