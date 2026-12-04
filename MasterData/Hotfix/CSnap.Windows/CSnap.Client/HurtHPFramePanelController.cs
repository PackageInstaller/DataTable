#define LOG_PUBLISH
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class HurtHPFramePanelController : APanelController, IUIAnimationController
{
	private MonoHurtHPFramePanelController monoData;

	private GetHitVFX _getHitVFX;

	private Animation _animation;

	private bool _isShowUIAnim;

	private bool _isShowVolumeAnim;

	private bool _isDeath;

	private float? _nearDeathPer;

	private float? _warmHPPer;

	public const string Ani_VolumePlay = "Ani_P_NearDeathVolume_Loop";

	public const string Ani_UIAniPlay = "Ani_HurtHPFramePanelController_Loop";

	public Animation Animation => _animation;

	protected override void OnOpen()
	{
		_animation = GetComponent<Animation>();
		_getHitVFX = AssetFacade4Battle.InstantiateGameObject("P_NearDeathVolume", Camera.main?.transform)?.GetComponent<GetHitVFX>();
		_getHitVFX?.GetComponent();
		SetHPProperty();
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		world.GetService<IMessageSystem>("MessageService")?.AddListenerCB<uint, uint>(8100u, OnCharacterChangeNotify);
		Signals.Get<ReconnectBattleSignal>().AddListener(onConnectionSuccess);
		Entity currentObservedEntity = GetCurrentObservedEntity(world);
		if (currentObservedEntity != null)
		{
			AddEntityListeners(currentObservedEntity.ID);
		}
	}

	protected override void OnClose()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		world.GetService<IMessageSystem>("MessageService")?.RemoveListenerCB<uint, uint>(8100u, OnCharacterChangeNotify);
		Signals.Get<ReconnectBattleSignal>().RemoveListener(onConnectionSuccess);
		Entity currentObservedEntity = GetCurrentObservedEntity(world);
		if (currentObservedEntity != null)
		{
			RemoveEntityListeners(currentObservedEntity.ID);
		}
		_animation = null;
		_getHitVFX?.Clear();
		AssetFacade4Battle.DestroyGameObject(_getHitVFX?.gameObject);
		_isShowVolumeAnim = false;
		_isDeath = false;
	}

	protected override void OnShow()
	{
		base.OnShow();
		_isShowUIAnim = true;
	}

	protected override void OnHide()
	{
		base.OnHide();
		_isShowUIAnim = false;
	}

	protected override void OnReset()
	{
		base.OnReset();
		Hide();
	}

	private void OnCharacterChangeNotify(uint oldEntityId, uint newEntityId)
	{
		RemoveEntityListeners(oldEntityId);
		AddEntityListeners(newEntityId);
	}

	private void AddEntityListeners(uint entityId)
	{
		if (entityId == 0)
		{
			return;
		}
		Entity entity = MonoSingleton<UIViewManager>.Instance.GetWorld().GetEntity(entityId);
		if (entity != null)
		{
			PropertyComponent component = entity.GetComponent<PropertyComponent, Game>();
			if (component != null)
			{
				component.RegisterOnValueChangeEvent(EPropertyEnum.Health, OnHealthChange);
				component.RegisterOnValueChangeEvent(EPropertyEnum.MaxHealth, OnHealthChange);
			}
			OnHealthChange(default);
		}
	}

	private void RemoveEntityListeners(uint entityId)
	{
		if (entityId == 0)
		{
			return;
		}
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null || world.WorldState != EWorldState.Running)
		{
			Log.Error("[HurtHPFramePanelController]:RemoveEntityListeners world == null || world.WorldState != EWorldState.Running  ");
			return;
		}
		Entity entity = world.GetEntity(entityId);
		if (entity != null)
		{
			PropertyComponent component = entity.GetComponent<PropertyComponent, Game>();
			if (component != null)
			{
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.Health, OnHealthChange);
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.MaxHealth, OnHealthChange);
			}
		}
	}

	private void OnHealthChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity currentObservedEntity = GetCurrentObservedEntity(world);
		if (currentObservedEntity != null && (currentObservedEntity.HasTag(17) || (oldValue > 0f && newValue <= 0f)))
		{
			if (!_isDeath)
			{
				StopAllAnimation();
				_isDeath = true;
			}
		}
		else if (currentObservedEntity != null)
		{
			_isDeath = false;
			float healthPer = GetHealthPer(world, currentObservedEntity);
			if (_warmHPPer.HasValue)
			{
				OperatorUIAnimation(healthPer <= _warmHPPer.Value);
			}
			if (_nearDeathPer.HasValue)
			{
				OperatorVolumeAnimation(healthPer <= _nearDeathPer.Value);
			}
		}
	}

	private void OperatorVolumeAnimation(bool toPlay)
	{
		if (toPlay)
		{
			StartVolumeAnimation();
		}
		else
		{
			StopVolumeAnimation();
		}
	}

	private void OperatorUIAnimation(bool toPlay)
	{
		if (toPlay)
		{
			StartUIAnimation();
		}
		else
		{
			StopUIAnimation();
		}
	}

	private void StartVolumeAnimation()
	{
		if (!_isShowVolumeAnim)
		{
			_getHitVFX?.PlayerAnimation("Ani_P_NearDeathVolume_Loop");
			_isShowVolumeAnim = true;
		}
	}

	private void StopVolumeAnimation()
	{
		_getHitVFX?.StopAnimation("Ani_P_NearDeathVolume_Loop");
		_isShowVolumeAnim = false;
	}

	private void StartUIAnimation()
	{
		if (!_isShowUIAnim)
		{
			Show();
			PlayerAnimation("Ani_HurtHPFramePanelController_Loop");
		}
	}

	private void StopUIAnimation()
	{
		StopAnimation("Ani_HurtHPFramePanelController_Loop");
		Hide();
	}

	private float GetHealthPer(World world, Entity role)
	{
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, role.ID, EPropertyEnum.MaxHealth);
		return GamePlayStaticUtils.GetFinalPropertyValue(world, role.ID, EPropertyEnum.Health) / finalPropertyValue;
	}

	private void SetHPProperty()
	{
		Tables tables = MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetService<IPbConfigService>(EServiceType.PbConfig)?.GetTables();
		if (tables != null)
		{
			_nearDeathPer = tables.TbGameConst.Get(50002)?.FloatData;
			_warmHPPer = tables.TbGameConst.Get(50003)?.FloatData;
		}
	}

	private Entity GetCurrentObservedEntity(World world)
	{
		uint cameraOwnerEntityID = CameraUtil.GetCameraOwnerEntityID(world);
		return world.GetEntity(cameraOwnerEntityID);
	}

	private void onConnectionSuccess(bool obj)
	{
		OnHealthChange(default);
	}

	public bool PlayerAnimation(string animationClipName)
	{
		if (GetAnimationClip(animationClipName))
		{
			_animation.Play(animationClipName);
			return true;
		}
		return false;
	}

	public float GetAnimationClipLength(string animationClipName)
	{
		if (GetAnimationClip(animationClipName))
		{
			return _animation.get_Item(animationClipName).length;
		}
		return 0f;
	}

	public void StopAnimation(string animationName)
	{
		if (GetAnimationClip(animationName))
		{
			Animation.Stop(animationName);
			Animation.get_Item(animationName).time = 0f;
			Animation.Sample();
		}
	}

	public void StopAllAnimation()
	{
		OperatorVolumeAnimation(toPlay: false);
		OperatorUIAnimation(toPlay: false);
	}

	public bool AnimIsPlaying(string animationName)
	{
		if (Animation != null)
		{
			return Animation.IsPlaying(animationName);
		}
		return false;
	}

	private bool GetAnimationClip(string animationClipName)
	{
		if (_animation != null && (bool)_animation.GetClip(animationClipName))
		{
			return true;
		}
		return false;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoHurtHPFramePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
