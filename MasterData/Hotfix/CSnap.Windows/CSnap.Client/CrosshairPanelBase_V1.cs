#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using DG.Tweening;
using Entitas;
using UnityEngine;
using UnityEngine.UI;
using com.csnap.framework.asset;

namespace CSnap.Client;

[Obsolete]
public class CrosshairPanelBase_V1 : ABattlePanelController, IUIAnimationController
{
	private bool IsInit;

	[Header("当前武器准星UI散发值")]
	protected float? CurrentSpreadValue;

	[Header("策划配置 | 准星当前武器最终散发值->UI扩散位移距离 的系数")]
	public float SpreadCoeff = 5f;

	[Header("策划配置 | 准星中心的外扩动画时间")]
	public float SpreadAnimTime = 0.15f;

	[Header("策划配置 | 准星UI十字瞄准敌人等时的颜色")]
	public Color Color_HitEnemyEtc = Color.red;

	[Header("策划配置 | 准星UI十字未瞄准敌人等时的颜色")]
	public Color Color_NotHitEnemyEtc = Color.white;

	protected Entity role;

	protected Entity weapon;

	protected World world;

	protected BaseFireLogicComponent fireLogic;

	protected bool CenterPointOffset;

	protected Animation _animation;

	protected ESpreadState SpreadState;

	protected float curSpreadTime;

	protected EAutoFireType AutoFireType;

	protected int curAmmoCount;

	protected float? Distance;

	protected bool isLowAmmo;

	protected bool isHasAdditionOverheat;

	private EComplete bAnimActive;

	private ClipDataComponent.OnAmmoCountChangedDelegate _OnAmmoCountChange;

	protected Image[] _HitFeedbackImages;

	protected bool hasAdditionOverheat;

	protected bool bIsRaisingGun_LastFrame;

	protected bool bIsRaisingGun;

	protected bool bIsReloading;

	protected bool bLastIsReloading;

	private readonly string s_CircleMaskProgress = "_CircleMaskProgress";

	private readonly string s_MainTexFade = "_MainTexFade";

	private Tween AmmoCountMatTween;

	private Tween AmmoCountMatTween2;

	private Tween AmmoCountMatTween3;

	[SerializeField]
	private Vector3 ScreenPosition;

	[SerializeField]
	protected bool crosshairHitEnemyEtc;

	[SerializeField]
	private Camera currentMainCamera;

	[SerializeField]
	private RectTransform panel;

	[SerializeField]
	private Vector2 uiPosition;

	private HudState _hudState = HudState.TimelineHideUI;

	public Animator animator;

	public readonly string s_BulletKill = "BulletKill";

	public readonly string s_BulletHit = "BulletHit";

	[Space(10f)]
	[Header("策划配置 | 开关：true表示-击杀动效不会被其他命中动效打断")]
	public bool bKillAnimationWontBeInterruptedByHitAnimation;

	[Header("策划配置 | 每一次命中时，命中反馈会在±x°内随机一个值进行旋转。")]
	[Range(0f, 180f)]
	public float hitFeedbackRotateAngle = 45f;

	[Header("策划配置 | 每一次命中时，命中反馈会根据在x~y倍率下进行一次缩放。")]
	public Vector2 hitFeedbackScaleRange = new Vector2(0.7f, 1.5f);

	[Header("策划配置 | 每一次命中时，命中反馈的image会变色 |【注意】会被下一次命中或击杀的反馈表现打断！！！！！")]
	public Color hitFeedbackWeaknessColor = Color.red;

	[Header("策划配置 | 命中反馈的image原本的颜色")]
	public Color hitFeedbackNormalColor = Color.white;

	[Header("策划配置 | 每一次命中后过x秒，命中反馈的image会变回原本的颜色")]
	public float hitFeedbackDelay = 1f;

	[Header("策划配置 | 命中反馈的image变回原本的颜色的渐变过程耗时x秒")]
	public float hitFeedbackDuration = 0.5f;

	private Dictionary<Image, string> _imageTweenIds = new Dictionary<Image, string>();

	private PlayerHudItem2D playerHudItem;

	public RectTransform Panel
	{
		get
		{
			if (panel == null)
			{
				panel = GetComponent<RectTransform>();
			}
			return panel;
		}
	}

	private Animator Animator
	{
		get
		{
			if (this != null)
			{
				if (animator == null)
				{
					animator = GetComponent<Animator>();
				}
				return animator;
			}
			return null;
		}
	}

	public Animation Animation => _animation;

	private void SetCurrentWeapon(Entity newWeapon)
	{
		Entity oldWeapon = weapon;
		weapon = newWeapon;
		if (weapon != null)
		{
			fireLogic = ExportUtil.GetWeaponCurrentFireLogic(weapon);
		}
		OnWeaponChanged(oldWeapon, newWeapon);
	}

	protected virtual Image GetCenterPoint()
	{
		return null;
	}

	protected virtual RectTransform GetHitFeedback()
	{
		return null;
	}

	protected virtual Image[] GetHitFeedbackImages()
	{
		return null;
	}

	protected bool HasAdditionOverheat()
	{
		if (weapon == null)
		{
			return false;
		}
		return WeaponUtil.HasAddition(weapon, EWeaponAdditionFireLogicType.Overheat);
	}

	protected virtual Material GetAmmoCountMat()
	{
		return null;
	}

	protected virtual void Initialize()
	{
		world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		_ = world;
		role = PawnUtil.LocalRoleEntity(world);
		if (role == null)
		{
			Log.Error("[Crosshair] player == null");
			return;
		}
		_OnAmmoCountChange = OnAmmoCountChange;
		weapon = XSingleton<HudDataManager>.Instance.GetCurrentWeaponEntity();
		SetCurrentWeapon(weapon);
		IsInit = true;
		_animation = GetComponentInChildren<Animation>();
		InitCenterPointAlpha();
		InitImageTweenIds();
	}

	protected void OnWeaponChanged(Entity oldWeapon, Entity newWeapon)
	{
		if (oldWeapon != null)
		{
			UnRegisterAmmoCountModifyEvent(oldWeapon);
		}
		if (newWeapon != null)
		{
			RegisterAmmoCountModifyEvent(newWeapon);
		}
		RefreshCurWeaponData();
		RefreshCurWeaponUI();
		hasAdditionOverheat = HasAdditionOverheat();
		if (!hasAdditionOverheat)
		{
			ShowAmmoCountUI();
		}
		else
		{
			HideAmmoCountUI();
		}
	}

	protected void RefreshCurWeaponData()
	{
		RefreshCurAmmoCountData();
	}

	protected void RefreshCurWeaponUI()
	{
		if (weapon != null)
		{
			RefreshCurAmmoCountUI();
		}
	}

	private void UnRegisterAmmoCountModifyEvent(Entity weaponEntity)
	{
		ClipDataComponent component = weaponEntity.GetComponent<ClipDataComponent, Game>();
		if (component != null)
		{
			component.OnAmmoCountChanged = (ClipDataComponent.OnAmmoCountChangedDelegate)Delegate.Remove(component.OnAmmoCountChanged, _OnAmmoCountChange);
		}
	}

	private void RegisterAmmoCountModifyEvent(Entity weaponEntity)
	{
		ClipDataComponent component = weaponEntity.GetComponent<ClipDataComponent, Game>();
		if (component != null)
		{
			component.OnAmmoCountChanged = (ClipDataComponent.OnAmmoCountChangedDelegate)Delegate.Combine(component.OnAmmoCountChanged, _OnAmmoCountChange);
		}
	}

	private void UnRegisterAllWeaponEvent()
	{
		if (weapon != null)
		{
			UnRegisterAmmoCountModifyEvent(weapon);
		}
	}

	protected virtual void OnAmmoCountChange(ushort oldAmmoCount, ushort newAmmoCount)
	{
		if (oldAmmoCount != newAmmoCount)
		{
			RefreshCurAmmoCountData();
			RefreshCurAmmoCountUI();
		}
	}

	protected void RefreshCurAmmoCountData()
	{
		if (weapon != null)
		{
			ClipDataComponent weaponClipComponent = ExportUtil.GetWeaponClipComponent(world, weapon);
			if (weaponClipComponent != null)
			{
				curAmmoCount = weaponClipComponent.GetAmmoCount(FireMode.First);
			}
		}
	}

	protected virtual void RefreshCurAmmoCountUI()
	{
	}

	protected override void OnBattleUpdate()
	{
		if (!IsInit)
		{
			return;
		}
		base.OnBattleUpdate();
		role = XSingleton<HudDataManager>.Instance.GetCurrentRoleEntity();
		if (role != null)
		{
			Entity currentWeaponEntity = XSingleton<HudDataManager>.Instance.GetCurrentWeaponEntity();
			if (currentWeaponEntity != null && currentWeaponEntity != weapon)
			{
				SetCurrentWeapon(currentWeaponEntity);
			}
			if (weapon != null)
			{
				UpdateCurrentWeaponParam();
				UpdateShowAndHideCondition();
				UpdateCrosshairUI();
			}
		}
	}

	private void UpdateCurrentWeaponParam()
	{
		AimHelperDataComponent aimHelperDataComponent = world?.GetSingletonComponent<AimHelperDataComponent>();
		if (aimHelperDataComponent != null)
		{
			AutoFireType = aimHelperDataComponent.GetAutoFireTypeFinal();
			Distance = aimHelperDataComponent.CrosshairHitImpactInfo.Distance;
		}
		SetCrossHairParamShow();
	}

	protected virtual void SetCrossHairParamShow()
	{
		SetDistanceShow();
	}

	protected virtual void SetDistanceShow()
	{
	}

	private void UpdateShowAndHideCondition()
	{
		bIsReloading = WeaponStateUtil.GetWeaponIsReloadState(weapon);
		NotifyFireConsume();
		if (bAnimActive == EComplete.Start)
		{
			ActiveSpreadAnim();
		}
	}

	public void NotifyFireConsume()
	{
		if (weapon != null && WeaponStateUtil.GetWeaponBaseState(weapon) == EWeaponMainStateType.WS_Fire)
		{
			uint weaponId = WeaponUtil.GetWeaponId(weapon);
			uint fireIndex = WeaponUtil.GetFireIndex(weapon);
			Signals.Get<FlowGuideWeaponAmmoConsumeListenSignal>().Dispatch(weaponId, fireIndex);
		}
	}

	private void OnExitRaisingGunState()
	{
	}

	private void OnEnterRaisingGunState()
	{
	}

	private void ActiveSpreadAnim()
	{
		DoAnimAction(ESpreadState.None, ESpreadState.Spreading, ESpreadState.Holding, DoSpreadAnim, EComplete.Start);
		DoAnimAction(ESpreadState.Holding, ESpreadState.Shrinking, ESpreadState.None, DoShrinkAnim, EComplete.None);
	}

	private void DoAnimAction(ESpreadState startState, ESpreadState endState, ESpreadState transState, Action action, EComplete activeAnim)
	{
		if (SpreadState == startState || SpreadState == endState)
		{
			if (SpreadState == startState)
			{
				SpreadState = endState;
			}
			curSpreadTime += Time.deltaTime;
			action();
			if (curSpreadTime >= SpreadAnimTime)
			{
				SpreadState = transState;
				curSpreadTime = 0f;
				bAnimActive = activeAnim;
			}
		}
	}

	protected virtual void DoSpreadAnim()
	{
	}

	protected virtual void DoShrinkAnim()
	{
	}

	private void SetImageAlpha(Image img, float alpha)
	{
		if (!(img == null))
		{
			Color color = img.color;
			color.a = alpha;
			img.color = color;
		}
	}

	private void InitCenterPointAlpha()
	{
	}

	private void UpdateCurrentSpreadValue()
	{
		if (!CurrentSpreadValue.HasValue)
		{
			CurrentSpreadValue = fireLogic.m_CrosshairSpread * SpreadCoeff;
		}
	}

	protected void ResetCrosshair()
	{
	}

	protected virtual void UpdateCrosshairUI()
	{
		UpdateUIShowAndHide();
		UpdateUISpread();
		UpdateCrosshairHitEnemyEtc();
	}

	protected virtual void UpdateUIShowAndHide()
	{
		if (bIsReloading && !bLastIsReloading)
		{
			ShowReloadUIOnly();
		}
		else if (!bIsReloading)
		{
			ShowCompleteCrosshair();
		}
		bLastIsReloading = bIsReloading;
	}

	protected virtual void ShowCompleteCrosshair()
	{
	}

	protected virtual void ShowReloadUIOnly()
	{
	}

	protected virtual void ShowAmmoCountUI()
	{
	}

	protected virtual void HideAmmoCountUI()
	{
	}

	protected virtual void UpdateUISpread()
	{
	}

	private void SetCenterPointPositionOnce(uint ownerEntityId)
	{
		if (role != null && world != null && weapon != null && fireLogic != null)
		{
			SetScreenPosition(GetMainCamera(), fireLogic.m_BulletHitLocation);
			if (CenterPointOffset)
			{
				SetCenterPointPosition(GetUICamera(), ScreenPosition);
			}
			if (bAnimActive == EComplete.None)
			{
				bAnimActive = EComplete.Start;
			}
		}
	}

	private void ResetCenterPointPosition()
	{
		if (!(GetCenterPoint() == null))
		{
			GetCenterPoint().rectTransform.localPosition = Vector3.zero;
		}
	}

	private bool CheckUpdateCenterPointPositionCondition()
	{
		if (WeaponStateUtil.GetWeaponBaseState(weapon) == EWeaponMainStateType.WS_Fire)
		{
			return true;
		}
		return false;
	}

	private void SetScreenPosition(Camera mainCamera, float3 worldPos)
	{
		if (mainCamera != null)
		{
			ScreenPosition = mainCamera.WorldToScreenPoint(worldPos.ToVector3());
		}
	}

	protected virtual void SetCenterPointPosition(Camera uiCamera, Vector3 screenPosition)
	{
		if (!(GetCenterPoint() == null) && !(uiCamera == null))
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(Panel, screenPosition, uiCamera, out uiPosition);
			GetCenterPoint().rectTransform.localPosition = uiPosition;
		}
	}

	protected void UpdateCrosshairHitEnemyEtc()
	{
		if (crosshairHitEnemyEtc != (crosshairHitEnemyEtc = fireLogic.m_CrosshairHitEnemyEtc))
		{
			UpdateCrosshairHitEnemyEtc_Impl();
		}
	}

	protected virtual void UpdateCrosshairHitEnemyEtc_Impl()
	{
	}

	protected Camera GetMainCamera()
	{
		if (currentMainCamera != null)
		{
			return currentMainCamera;
		}
		Entity cameraEntity = GetCameraEntity();
		if (cameraEntity == null)
		{
			return null;
		}
		Camera camera = cameraEntity.GetEntityActor<CameraEntityActor4Client>()?.Camera;
		currentMainCamera = camera;
		return currentMainCamera;
	}

	private Entity GetCameraEntity()
	{
		if (world == null)
		{
			return null;
		}
		return world.GetEntity(world.GetSingletonComponent<FastToolComponent>().CameraEntityId);
	}

	protected Camera GetUICamera()
	{
		return MonoSingleton<UIViewManager>.Instance.GetUICamera();
	}

	protected void OnHit(FBattleOnHitMD battleOnHit)
	{
		if (role != null)
		{
			bool bHitWeakness = HitTypeMask.HitMaskHasEnum(battleOnHit.HitTypeMask, EFireColliderHardness.Weak);
			PlayAnimation_OnBulletHit(bHitWeakness);
		}
	}

	public void PlayAnimation_OnBulletHit(bool bHitWeakness)
	{
		if (Animator == null)
		{
			return;
		}
		if (bHitWeakness)
		{
			OnBulletHit_Weakness_DoTween();
		}
		if (bKillAnimationWontBeInterruptedByHitAnimation)
		{
			if (!Animator.GetCurrentAnimatorStateInfo(0).IsName(s_BulletKill))
			{
				PlayAnimation_OnBulletHit_DoTween();
				Animator.SetTrigger(s_BulletHit);
			}
		}
		else
		{
			PlayAnimation_OnBulletHit_DoTween();
			Animator.SetTrigger(s_BulletHit);
		}
	}

	private void PlayAnimation_OnBulletHit_DoTween()
	{
		RectTransform hitFeedback = GetHitFeedback();
		if ((bool)hitFeedback)
		{
			hitFeedback.localRotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0f - hitFeedbackRotateAngle, hitFeedbackRotateAngle));
			float num = UnityEngine.Random.Range(hitFeedbackScaleRange.x, hitFeedbackScaleRange.y);
			hitFeedback.localScale = new Vector3(num, num, 1f);
		}
	}

	private void InitImageTweenIds()
	{
		Image[] hitFeedbackImages = GetHitFeedbackImages();
		foreach (Image image in hitFeedbackImages)
		{
			_imageTweenIds.set_Item(image, IntToStringCache.ToStringCached(image.GetInstanceID()));
		}
	}

	private void OnBulletHit_Weakness_DoTween()
	{
		Image[] hitFeedbackImages = GetHitFeedbackImages();
		KillImagesTween();
		foreach (Image image in hitFeedbackImages)
		{
			if (image == null)
			{
				continue;
			}
			image.DOColor(hitFeedbackWeaknessColor, 0f).SetId(_imageTweenIds.get_Item(image)).OnComplete(() =>
			{
				DOVirtual.DelayedCall(hitFeedbackDelay, () =>
				{
					image.DOColor(hitFeedbackNormalColor, hitFeedbackDuration).SetId(_imageTweenIds.get_Item(image));
				});
			});
		}
	}

	protected void OnDeath(FBattleOnDeath battleOnDeath)
	{
		if (role != null && battleOnDeath.CasterID == role.ID)
		{
			PlayAnimation_OnBulletKill();
		}
	}

	public void PlayAnimation_OnBulletKill()
	{
		if (!(Animator == null))
		{
			KillImagesTween();
			Animator.ResetTrigger(s_BulletHit);
			Animator.SetTrigger(s_BulletKill);
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		Initialize();
		AddUpdate();
		IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
		role = PawnUtil.LocalRoleEntity(world);
		if (role != null)
		{
			service.AddListenerCB<FBattleOnHitMD>(9000u, role.ID, OnHit);
		}
		service.AddListenerCB<FBattleOnDeath>(9002u, OnDeath);
		service.AddListenerCB<uint, uint>(5001u, OnChangeCharacter);
		service.AddListenerCB<uint>(4001u, SetCenterPointPositionOnce);
		service.AddListenerCB(4002u, ResetCenterPointPosition);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		curSpreadTime = 0f;
		CenterPointOffset = false;
		Signals.Get<WeaponAimStateChangeSignal>().Dispatch();
	}

	private void OnChangeCharacter(uint oldEntityID, uint newEntityID)
	{
		world.GetService<IMessageSystem>("MessageService").RemoveListenerCB<FBattleOnHitMD>(9000u, oldEntityID, OnHit);
	}

	protected override void OnClose()
	{
		base.OnClose();
		UnRegisterAllWeaponEvent();
		GetHitFeedbackImages();
		KillImagesTween();
		KillTween(AmmoCountMatTween);
		KillTween(AmmoCountMatTween2);
		KillTween(AmmoCountMatTween3);
		RemoveUpdate();
		IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
		service.RemoveListenerCB<uint>(4001u, SetCenterPointPositionOnce);
		service.RemoveListenerCB(4002u, ResetCenterPointPosition);
		service.RemoveListenerCB<uint, uint>(5001u, OnChangeCharacter);
		service.RemoveListenerCB<FBattleOnDeath>(9002u, OnDeath);
		role = PawnUtil.LocalRoleEntity(world);
		if (role != null)
		{
			service.RemoveListenerCB<FBattleOnHitMD>(9000u, role.ID, OnHit);
		}
		else
		{
			Log.Error("[Crosshair] OnClose role = null");
		}
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		IsInit = false;
		SpreadState = ESpreadState.None;
		curSpreadTime = 0f;
		AutoFireType = EAutoFireType.Disable;
		curAmmoCount = 0;
		Distance = null;
		bAnimActive = EComplete.None;
		RevertCrossHair();
		_animation = null;
		Signals.Get<WeaponAimStateChangeSignal>().Dispatch();
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	protected virtual void RevertCrossHair()
	{
	}

	private void KillTween(Tween tween)
	{
		if (tween != null && tween.IsActive())
		{
			DOTween.Kill(tween);
		}
	}

	private void KillImagesTween()
	{
		Image[] hitFeedbackImages = GetHitFeedbackImages();
		foreach (Image image in hitFeedbackImages)
		{
			if (image != null && _imageTweenIds.ContainsKey(image))
			{
				DOTween.Kill(_imageTweenIds.get_Item(image));
			}
		}
	}

	public bool PlayerAnimation(string animationClipName)
	{
		if (Animation != null && Animation.GetClip(animationClipName) != null)
		{
			Animation.Play(animationClipName);
			return true;
		}
		return false;
	}

	public float GetAnimationClipLength(string animationClipName)
	{
		if (Animation != null && Animation.GetClip(animationClipName) != null)
		{
			return Animation.GetClip(animationClipName).length;
		}
		return 0f;
	}

	public void StopAnimation(string animationName)
	{
		if (AnimIsPlaying(animationName))
		{
			Animation.Stop(animationName);
		}
	}

	public void StopAllAnimation()
	{
	}

	public bool AnimIsPlaying(string animationName)
	{
		if (Animation != null)
		{
			return Animation.IsPlaying(animationName);
		}
		return false;
	}

	protected void ShowPlayerHud(Transform parent)
	{
		if (playerHudItem == null)
		{
			CreatePlayerHud(parent);
		}
	}

	protected void CreatePlayerHud(Transform parent)
	{
		AssetFacade4Battle.LoadAssetAsync<GameObject>("PlayerHudItem2D", (IUserAsset asset, object ob) =>
		{
			if (asset.IsDone())
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(asset.GetAssetObject<GameObject>(), parent);
				gameObject.SetActive(value: true);
				playerHudItem = gameObject.GetComponent<PlayerHudItem2D>();
				if (gameObject == null)
				{
					Debug.LogError("[CrosshairPanelBase_V1] 资源异常,找不到PlayerHudItem2D");
				}
				else
				{
					playerHudItem.Open();
				}
			}
		}, null);
	}

	protected void ReleasePlayerHud()
	{
		if (playerHudItem != null)
		{
			playerHudItem.Clear();
			playerHudItem = null;
		}
	}
}
