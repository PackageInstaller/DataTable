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

namespace CSnap.Client;

[Obsolete]
public class CrosshairPanelBase : ABattlePanelController, IUIAnimationController
{
	private bool IsInit;

	[Header("当前武器准星UI散发值")]
	public float CurrentSpreadValue;

	[Header("准星UI中心点是否跟随子弹命中落点移动")]
	public bool CrossHairCenterPointFollowHitLocation;

	[Header("策划配置 | 准星当前武器准星UI散发值的最小下限")]
	public float MinCurrentSpreadValue;

	[Header("策划配置 | 准星当前武器准星UI散发值的最大上限")]
	public float MaxCurrentSpreadValue = 5f;

	[Header("策划配置 | 准星当前武器最终散发值->UI扩散位移距离 的系数")]
	public float SpreadCoeff = 5f;

	[Space(10f)]
	[Header("策划配置 | 准星圆点不透明度是否会随举枪状态改变")]
	public bool CenterPointAlphaWillChange;

	[Header("策划配置 | 准星圆点最小不透明度（更接近透明）")]
	[Range(0f, 1f)]
	public float CenterPointMinAlpha = 0.4f;

	[Header("策划配置 | 准星圆点最大不透明度（更接近不透明，一般填1，表示完全不透明）")]
	[Range(0f, 1f)]
	public float CenterPointMaxAlpha = 1f;

	[Header("策划配置 | 准星圆点不透明度变化的延迟时间")]
	public float CenterPointFadeDelayTime = 2.5f;

	[Header("策划配置 | 准星圆点不透明度变化的过渡时间")]
	public float CenterPointFadeDuration = 2f;

	protected Entity role;

	protected Entity weapon;

	protected World world;

	protected BaseFireLogicComponent fireLogic;

	protected int ShotFired = -1;

	protected Animation _animation;

	protected Image[] _HitFeedbackImages;

	protected bool bIsRaisingGun_LastFrame;

	protected bool bIsRaisingGun;

	protected bool bIsReloading;

	protected bool bLastIsReloading;

	private Tween fadeTween;

	private Tween fadeTween2;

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
		IsInit = true;
		_animation = GetComponent<Animation>();
		InitCenterPointAlpha();
		InitImageTweenIds();
	}

	protected override void OnBattleUpdate()
	{
		if (!IsInit)
		{
			return;
		}
		base.OnBattleUpdate();
		role = PawnUtil.LocalRoleEntity(world);
		if (role != null)
		{
			weapon = PawnUtil.GetCurrentWeaponEntity(role, world);
			if (weapon != null)
			{
				fireLogic = ExportUtil.GetWeaponCurrentFireLogic(weapon);
				UpdateShowAndHideCondition();
				UpdateCurrentSpreadValue();
				UpdateCrossHairCenterPointFollowHitLocation();
				UpdateCrosshairUI();
			}
		}
	}

	private void UpdateShowAndHideCondition()
	{
		if (WeaponStateUtil.WeaponStateIsRaisingGun(weapon))
		{
			if (!bIsRaisingGun_LastFrame)
			{
				OnEnterRaisingGunState();
			}
			bIsRaisingGun = true;
		}
		else
		{
			bIsRaisingGun = false;
			if (bIsRaisingGun_LastFrame)
			{
				OnExitRaisingGunState();
			}
		}
		bIsReloading = WeaponStateUtil.GetWeaponBaseState(weapon) == EWeaponMainStateType.WS_Reload;
		bIsRaisingGun_LastFrame = bIsRaisingGun;
		NotifyFireConsume();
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
		if (CenterPointAlphaWillChange && !(GetCenterPoint() == null))
		{
			if (fadeTween != null)
			{
				fadeTween.Kill();
			}
			fadeTween = DOVirtual.DelayedCall(CenterPointFadeDelayTime, () =>
			{
				fadeTween2 = GetCenterPoint().DOFade(CenterPointMinAlpha, CenterPointFadeDuration);
			});
		}
	}

	private void OnEnterRaisingGunState()
	{
		if (CenterPointAlphaWillChange && !(GetCenterPoint() == null))
		{
			if (fadeTween != null)
			{
				fadeTween.Kill();
			}
			SetImageAlpha(GetCenterPoint(), CenterPointMaxAlpha);
		}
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
		if (!CenterPointAlphaWillChange)
		{
			SetImageAlpha(GetCenterPoint(), 1f);
		}
		else if (!(GetCenterPoint() == null))
		{
			SetImageAlpha(GetCenterPoint(), CenterPointMinAlpha);
		}
	}

	private void UpdateCurrentSpreadValue()
	{
		CurrentSpreadValue = fireLogic.m_CrosshairSpread * SpreadCoeff;
		CurrentSpreadValue = math.clamp(CurrentSpreadValue, MinCurrentSpreadValue, MaxCurrentSpreadValue);
	}

	private void UpdateCrossHairCenterPointFollowHitLocation()
	{
		CrossHairCenterPointFollowHitLocation = fireLogic.m_CrossHairCenterPointFollowHitLocation;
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
		bool flag = HasAdditionOverheat();
		if (!flag)
		{
			ShowAmmoCountUI();
		}
		else
		{
			HideAmmoCountUI();
		}
		if (bIsReloading && !bLastIsReloading)
		{
			if (!flag && GetAmmoCountMat() != null)
			{
				bool bEmptyReload = ExportUtil.GetWeaponClipComponent(world, weapon).GetAmmoCount(FireMode.First) == 0;
				FireMode currentFireMode = weapon.GetComponent<WeaponFireStateComponent, Game>().m_CurrentFireMode;
				uint weaponId = weapon.GetComponent<WeaponTagComponent, Game>().WeaponId;
				WeaponFireLogicData weaponFireLogicData = WeaponConfigManager.Manager.GetWeaponFireLogicData(world, weaponId, currentFireMode);
				float reloadExecuteTime = WeaponUtil.GetReloadExecuteTime(world, weaponFireLogicData, role, bEmptyReload);
				AmmoCountMatTween = GetAmmoCountMat().DOFloat(1f, s_MainTexFade, 0.2f);
				GetAmmoCountMat().SetFloat(s_CircleMaskProgress, 0f);
				AmmoCountMatTween2 = GetAmmoCountMat().DOFloat(1f, s_CircleMaskProgress, reloadExecuteTime);
				Tween ammoCountMatTween = AmmoCountMatTween2;
				ammoCountMatTween.onComplete = (TweenCallback)Delegate.Combine(ammoCountMatTween.onComplete, (TweenCallback)(() =>
				{
					AmmoCountMatTween3 = GetAmmoCountMat().DOFloat(0f, s_MainTexFade, 0.1f);
				}));
			}
		}
		else if (!bIsReloading && !flag && GetAmmoCountMat() != null)
		{
			ushort ammoCount = ExportUtil.GetWeaponClipComponent(world, weapon).GetAmmoCount(FireMode.First);
			ushort num = WeaponUtil.GetFinalMaxClipAmmo(baseValue: WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, weapon, FireMode.First).ClipAmmoCount, world: world, wpEntity: weapon, ownerEntity: role);
			float num2 = (float)(int)ammoCount / (float)(int)num;
			GetAmmoCountMat().SetFloat(s_CircleMaskProgress, num2);
			if (num2 <= 0.2f)
			{
				MonoSingleton<UIViewManager>.Instance.ShowBroadCast(400);
			}
			else
			{
				MonoSingleton<UIViewManager>.Instance.CloseBroadCast(400);
			}
		}
		bLastIsReloading = bIsReloading;
	}

	protected virtual void ShowCenterPointOnly()
	{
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
		if (!CrossHairCenterPointFollowHitLocation || role == null || world == null)
		{
			return;
		}
		if (weapon == null)
		{
			weapon = PawnUtil.GetCurrentWeaponEntity(role, world);
		}
		if (weapon != null)
		{
			if (fireLogic == null)
			{
				fireLogic = ExportUtil.GetWeaponCurrentFireLogic(weapon);
			}
			if (fireLogic != null)
			{
				SetScreenPosition(GetMainCamera(), fireLogic.m_BulletHitLocation);
				SetCenterPointPosition(GetUICamera(), ScreenPosition);
			}
		}
	}

	private void ResetCenterPointPosition()
	{
		if (CrossHairCenterPointFollowHitLocation && !(GetCenterPoint() == null))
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
		crosshairHitEnemyEtc = fireLogic.m_CrosshairHitEnemyEtc;
		UpdateCrosshairHitEnemyEtc_Impl();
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
			Log.Error("[UI] [Crosshair] Animator missing, please check!");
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
			hitFeedback.rotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0f - hitFeedbackRotateAngle, hitFeedbackRotateAngle));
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
		if (Animator == null)
		{
			Log.Error("[UI] [Crosshair] Animator missing, please check!");
			return;
		}
		KillImagesTween();
		Animator.ResetTrigger(s_BulletHit);
		Animator.SetTrigger(s_BulletKill);
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		Initialize();
		AddUpdate();
		IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
		service.AddListenerCB<FBattleOnDeath>(9002u, OnDeath);
		service.AddListenerCB<uint, uint>(5001u, OnChangeCharacter);
		service.AddListenerCB<uint>(4001u, SetCenterPointPositionOnce);
		service.AddListenerCB(4002u, ResetCenterPointPosition);
	}

	private void OnChangeCharacter(uint oldEntityID, uint newEntityID)
	{
		world.GetService<IMessageSystem>("MessageService").RemoveListenerCB<FBattleOnHitMD>(9000u, oldEntityID, OnHit);
	}

	protected override void OnClose()
	{
		base.OnClose();
		GetHitFeedbackImages();
		KillImagesTween();
		KillTween(fadeTween);
		KillTween(fadeTween2);
		KillTween(AmmoCountMatTween);
		KillTween(AmmoCountMatTween2);
		KillTween(AmmoCountMatTween3);
		RemoveUpdate();
		IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
		service.RemoveListenerCB<uint>(4001u, SetCenterPointPositionOnce);
		service.RemoveListenerCB(4002u, ResetCenterPointPosition);
		service.RemoveListenerCB<uint, uint>(5001u, OnChangeCharacter);
		role = PawnUtil.LocalRoleEntity(world);
		if (role != null)
		{
			service.RemoveListenerCB<FBattleOnHitMD>(9000u, role.ID, OnHit);
		}
		else
		{
			Log.Error("[Crosshair] OnClose role = null");
		}
		service.RemoveListenerCB<FBattleOnDeath>(9002u, OnDeath);
		IsInit = false;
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
}
