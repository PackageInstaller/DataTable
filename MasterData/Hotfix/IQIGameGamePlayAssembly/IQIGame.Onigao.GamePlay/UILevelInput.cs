using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UILevelInput : UIEntityWindow
{
	protected class UIB_UILevelInput
	{
		public Joystick joystick { get; protected set; }

		public ExButton btnInteract { get; protected set; }

		public ExImage imgInteract { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<Joystick>("joystick", out var value);
			joystick = value;
			__binding.TryGetVariableValue<ExButton>("btnInteract", out var value2);
			btnInteract = value2;
			__binding.TryGetVariableValue<ExImage>("imgInteract", out var value3);
			imgInteract = value3;
		}

		public virtual void StartBinding(GameObject __go)
		{
			ObjectBinding component = __go.GetComponent<ObjectBinding>();
			if (component != null)
			{
				InitBinding(component);
			}
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UILevelInput",
		layer = EUILayer.LowerNormal,
		businessType = 1
	};

	private int _curInteractId;

	private Dictionary<int, Sprite> _inteactImgMapping = new Dictionary<int, Sprite>();

	private Action<JoystickData> _onTouchMoveCallback;

	private Action _onTouchUpCallback;

	private bool _isPressingJoystick;

	private UIEffectEntityView _interactRefreshEffect;

	private int _interactRefreshEffectId;

	private uint _interactRefreshTimerId;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UILevelInput ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public event Action onClickInteract;

	protected override void BeforeInit()
	{
		ui = new UIB_UILevelInput();
		ui.StartBinding(gameObject);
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
		ReleaseInteractRefreshEffect();
		ui.joystick.onTouchUp -= OnTouchUp;
		ui.joystick.onTouchMove -= OnTouchMove;
		if (_isPressingJoystick)
		{
			OnTouchUp();
		}
		_inteactImgMapping.Clear();
		onClickInteract = null;
		SetJoystickListener(null, null);
	}

	protected override void AddUGUIListener()
	{
		ui.btnInteract.AddClickEvent(OnBtnInteractClick);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.Level_OccupationControlDefaultUI, OnOccupationChanged);
	}

	public void SetJoystickListener(Action<JoystickData> onTouchMove, Action onTouchUp)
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
	}

	public void SetInteractState(int interactId)
	{
		if (_curInteractId == interactId)
		{
			return;
		}
		if (interactId <= 0)
		{
			LogGame.LogError($"设置交互按钮失败，EntityInteractType.Id非法：{interactId}");
			return;
		}
		CfgEntityInteractType cfgEntityInteractType = TableCenter.entityInteractType.Get(interactId);
		ReleaseInteractRefreshEffect();
		bool num = _curInteractId != 0 && cfgEntityInteractType.Name != ui.btnInteract.text;
		_curInteractId = interactId;
		if (_inteactImgMapping.TryGetValue(interactId, out var value))
		{
			ui.imgInteract.sprite = value;
		}
		else
		{
			value = resLoader.LoadABAsset<Sprite>(cfgEntityInteractType.Icon_fullPath);
			_inteactImgMapping.set_Item(interactId, value);
			ui.imgInteract.sprite = value;
		}
		ui.btnInteract.text = cfgEntityInteractType.Name;
		if (num)
		{
			ShowInteractRefreshEffect().Forget();
		}
	}

	private async UniTask ShowInteractRefreshEffect()
	{
		ReleaseInteractRefreshEffect();
		if (!isActive)
		{
			return;
		}
		UIEffectEntityView effect = Singleton<UIEffectManager>.Instance.CreateEntity(100038);
		int effectId = effect.Id;
		_interactRefreshEffect = effect;
		_interactRefreshEffectId = effectId;
		try
		{
			if (await Singleton<UIEffectManager>.Instance.LoadEntity(effect, ui.btnInteract.transform) != EntityLoadState.Error && isActive && _interactRefreshEffect == effect && _interactRefreshEffectId == effectId && effect.Id == effectId)
			{
				effect.ChangeSortingOrder(SortingLayer.NameToID(sortLayerName), sortOrder + 1);
				float effectDurationSecond = EffectUtil.GetEffectDurationSecond(effect);
				if (effect.isLoop || effectDurationSecond < 0f)
				{
					LogGame.LogError("交互按钮刷新提示必须配置可计时的非循环粒子特效。");
					return;
				}
				_interactRefreshTimerId = Singleton<TimerManager>.Instance.StartOneTimer(effectDurationSecond);
				await _interactRefreshTimerId.AwaitTimer();
			}
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			if (_interactRefreshEffect == effect && _interactRefreshEffectId == effectId)
			{
				ReleaseInteractRefreshEffect();
			}
		}
	}

	private void ReleaseInteractRefreshEffect()
	{
		UIEffectEntityView interactRefreshEffect = _interactRefreshEffect;
		int interactRefreshEffectId = _interactRefreshEffectId;
		uint interactRefreshTimerId = _interactRefreshTimerId;
		_interactRefreshEffect = null;
		_interactRefreshEffectId = 0;
		_interactRefreshTimerId = 0u;
		if (interactRefreshTimerId != 0)
		{
			Singleton<TimerManager>.Instance.StopTimer(interactRefreshTimerId);
		}
		if (interactRefreshEffect != null && interactRefreshEffect.Id == interactRefreshEffectId)
		{
			Singleton<UIEffectManager>.Instance.HideEntity(interactRefreshEffect);
		}
	}

	private void OnOccupationChanged()
	{
		if (Singleton<GameplayAreaManager>.Instance.curAreaType == GameplayAreaType.Level)
		{
			HideCanvas(Singleton<LevelPlayModule>.Instance.levelPlay.occupationAffectUI == LevelOccupationAffectUI.ForbiddenInteractAndHide, 1);
		}
	}

	protected override void OnDispose()
	{
		ReleaseInteractRefreshEffect();
	}
}
