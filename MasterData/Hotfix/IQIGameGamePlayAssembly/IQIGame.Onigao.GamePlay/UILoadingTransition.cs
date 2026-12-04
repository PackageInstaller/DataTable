using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UILoadingTransition : UIEntityWindow
{
	protected class UIB_UILoadingTransition
	{
		public GameObject uITransition { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("uITransition", out var value);
			uITransition = value;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UILoadingTransition",
		layer = EUILayer.Loading,
		businessType = 2,
		permanent = true
	};

	private UITransition _uiTransition;

	private bool _playing;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UILoadingTransition ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public UITransition.Phase Phase => (UITransition.Phase)_uiTransition.phase;

	protected override void BeforeInit()
	{
		ui = new UIB_UILoadingTransition();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_uiTransition = new UITransition(ui.uITransition);
		_uiTransition.onChangeVisible += OnUITransitionChangeVisible;
	}

	protected override void OnShow(UIBaseData data)
	{
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_uiTransition.onChangeVisible -= OnUITransitionChangeVisible;
	}

	public void ShowFadeInEfx(bool skipStartPhase)
	{
		_playing = true;
		int phase = _uiTransition.phase;
		if ((phase != 1) & skipStartPhase)
		{
			_uiTransition.Loop();
		}
		else if (phase != 0 && phase != 1 && !skipStartPhase)
		{
			_uiTransition.Start();
		}
	}

	public void TryHideFadeInEfx()
	{
		_playing = false;
		if (_uiTransition.phase != -1)
		{
			_uiTransition.End();
		}
	}

	private void OnUITransitionChangeVisible(bool visible)
	{
		if (!visible && !_playing)
		{
			ManagerCenter.UI.CloseWindow(this);
		}
	}
}
