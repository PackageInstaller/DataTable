using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BattleBuffItem : UIBaseNode
{
	protected class UIB_UIN_BattleBuffItem
	{
		public ExImage Image { get; protected set; }

		public ExButton button { get; protected set; }

		public ExText stack { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("Image", out var value);
			Image = value;
			__binding.TryGetVariableValue<ExButton>("button", out var value2);
			button = value2;
			__binding.TryGetVariableValue<ExText>("stack", out var value3);
			stack = value3;
		}
	}

	private string _icon;

	private int _buffId;

	private bool _refreshingIcon;

	private Action<int> _onclick;

	protected UIB_UIN_BattleBuffItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BattleBuffItem();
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
		ui.button.onClick.AddListener(OnClick);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void SetBuff(BuffView buff, Action<int> onclick)
	{
		_buffId = buff.buffID;
		_onclick = onclick;
		CfgBuff cfgBuff = TableCenter.buff.Get(_buffId);
		_icon = cfgBuff.Icon_fullPath;
		if (!_refreshingIcon)
		{
			RefreshImage().Forget();
		}
		ui.stack.text = ((buff.stack > 1) ? buff.stack.ToString() : "");
	}

	private void OnClick()
	{
		_onclick?.Invoke(_buffId);
	}

	private async UniTask RefreshImage()
	{
		_refreshingIcon = true;
		string icon = _icon;
		await SetImageSpriteAsync(ui.Image, icon);
		if (icon != _icon)
		{
			RefreshImage().Forget();
		}
		else
		{
			_refreshingIcon = false;
		}
	}
}
