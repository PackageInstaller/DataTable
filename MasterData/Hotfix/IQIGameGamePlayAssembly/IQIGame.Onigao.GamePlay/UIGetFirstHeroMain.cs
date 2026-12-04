using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIGetFirstHeroMain : UIEntityWindow
{
	protected class UIB_UIGetFirstHeroMain
	{
		public Joystick joystick { get; protected set; }

		public ExButton btnInteract { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<Joystick>("joystick", out var value);
			joystick = value;
			__binding.TryGetVariableValue<ExButton>("btnInteract", out var value2);
			btnInteract = value2;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIGetFirstHeroMain",
		layer = EUILayer.Normal
	};

	private Action<JoystickData> _onTouchMoveCallback;

	private Action _onTouchUpCallback;

	private bool _isPressingJoystick;

	private int _curInteractId;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIGetFirstHeroMain ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public event Action onClickInteract;

	protected override void BeforeInit()
	{
		ui = new UIB_UIGetFirstHeroMain();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		ui.joystick.onTouchMove += OnTouchMove;
		ui.joystick.onTouchUp += OnTouchUp;
	}

	protected override void OnHide()
	{
		ui.joystick.onTouchUp -= OnTouchUp;
		ui.joystick.onTouchMove -= OnTouchMove;
		if (_isPressingJoystick)
		{
			OnTouchUp();
		}
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.btnInteract.onClick.AddListener(OnBtnInteractClick);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		onClickInteract = null;
		_onTouchMoveCallback = null;
		_onTouchUpCallback = null;
	}

	public void AddJoystickListener(Action<JoystickData> onTouchMove, Action onTouchUp)
	{
		_onTouchMoveCallback = onTouchMove;
		_onTouchUpCallback = onTouchUp;
	}

	private void OnTouchMove(JoystickData data)
	{
		_isPressingJoystick = true;
		_onTouchMoveCallback?.Invoke(data);
	}

	private void OnTouchUp()
	{
		_isPressingJoystick = false;
		_onTouchUpCallback?.Invoke();
	}

	public void OnBtnInteractClick()
	{
		onClickInteract?.Invoke();
		ui.btnInteract.gameObject.SetActive(value: false);
	}

	public void ShowInteractBtn()
	{
		ui.btnInteract.gameObject.SetActive(value: true);
	}
}
