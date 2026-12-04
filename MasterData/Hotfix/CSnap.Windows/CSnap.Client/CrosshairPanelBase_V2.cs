using System;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class CrosshairPanelBase_V2 : ABattlePanelController, IUIAnimationController
{
	public float TotalReloadTime;

	public float CurReloadTime;

	private bool IsInit;

	private float DelayTime;

	private Action delayAction;

	[Header("腰射准星CanvasGroup")]
	public CanvasGroup NormalCrosshairCg;

	[Header("开镜准星CanvasGroup")]
	public CanvasGroup SecondCrosshairCg;

	[Header("腰射准星动画")]
	public string NormalCrosshairAnimName;

	[Header("开镜准星动画")]
	public string SecondCrosshairAnimName;

	[SerializeField]
	[Header("生命值单元对应血量")]
	protected int HealthUnitValue = 150;

	[SerializeField]
	[Header("生命值最小单元数")]
	[Range(1f, 100f)]
	protected int HealthMinUnitNum = 4;

	[SerializeField]
	[Header("生命值最大单元数")]
	[Range(1f, 100f)]
	protected int HealthMaxUnitNum = 30;

	[SerializeField]
	[Header("生命值单元阴影偏移")]
	protected int HealthShadowOffset = 2;

	[SerializeField]
	[Header("护盾值单元对应护盾量")]
	protected int ArmorUnitValue = 100;

	[SerializeField]
	[Header("护盾值最小单元数")]
	[Range(1f, 100f)]
	protected int ArmorMinUnitNum = 6;

	[SerializeField]
	[Header("护盾值最大单元数")]
	[Range(1f, 100f)]
	protected int ArmorMaxUnitNum = 30;

	[SerializeField]
	[Header("护盾值单元阴影偏移")]
	protected int ArmorShadowOffset = 2;

	[SerializeField]
	[Header("过渡时间")]
	protected float ColorDurationTime = 1f;

	[SerializeField]
	[Header("健康色值")]
	protected Color32 Color_Normal = new Color32(115, byte.MaxValue, 220, byte.MaxValue);

	[SerializeField]
	[Header("黄血警告阈值")]
	[Range(0f, 1f)]
	protected float WarnThreshold = 0.7f;

	[SerializeField]
	[Header("黄血色值")]
	protected Color32 Color_Warn = new Color32(byte.MaxValue, 164, 115, byte.MaxValue);

	[SerializeField]
	[Header("红血警告阈值")]
	[Range(0f, 1f)]
	protected float ErrorThreshold = 0.35f;

	[SerializeField]
	[Header("红血色值")]
	protected Color32 Color_Error = new Color32(byte.MaxValue, 115, 115, byte.MaxValue);

	[Header("低弹药百分比区间")]
	[Range(0f, 1f)]
	public float LowAmmoPercentRange = 0.1f;

	[Header("低弹药颜色")]
	public Color LowAmmoPercentColor = Color.red;

	[Header("低弹药闪烁触发百分比")]
	[Range(0f, 1f)]
	public float LowAmmoPercent = 0.1f;

	[Header("低弹药闪烁触发延迟秒数")]
	public float LowAmmoDelayTime = 1f;

	[Header("低弹药单次熄/亮所需秒数")]
	public float LowAmmoAlphaTime = 1f;

	[Header("满滑条对应最大距离")]
	public float MaxDistanceSlider = 50f;

	[Header("滑条变色区间1")]
	[Range(0f, 1f)]
	public float DistanceSliderRange1 = 0.67f;

	[Header("滑条变色区间2")]
	[Range(0f, 1f)]
	public float DistanceSliderRange2 = 0.33f;

	[Header("伤害降低最严重颜色")]
	public Color DistanceColorMax = new Color32(byte.MaxValue, 115, 115, byte.MaxValue);

	[Header("滑条颜色1")]
	public Color DistanceColor1 = new Color32(byte.MaxValue, 164, 115, byte.MaxValue);

	[Header("滑条颜色2")]
	public Color DistanceColor2 = new Color32(115, byte.MaxValue, 220, byte.MaxValue);

	[Header("策划配置 | 准星当前武器最终散发值->UI扩散位移距离 的系数")]
	public float SpreadCoeff = 30f;

	[Header("策划配置 | 准星散发最大偏移量")]
	public float SpreadOffsetMax = 100f;

	[Header("策划配置 | 准星散发值出现透明效果的区间")]
	public Vector2 SpreadAlphaActiveRange = new Vector2(0.06f, 0.4f);

	[Header("策划配置 | 准星散发值透明度区间")]
	public Vector2 SpreadAlphaValueRange = new Vector2(0f, 1f);

	[Header("策划配置 | 准星散发值低于多少完全消失")]
	public float SpreadValueLimitMin = 0.06f;

	[Header("策划配置 | 准星UI十字瞄准敌人等时的颜色")]
	public Color Color_HitEnemyEtc = Color.red;

	[Header("策划配置 | 准星UI十字未瞄准敌人等时的颜色")]
	public Color Color_NotHitEnemyEtc = Color.white;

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

	[Header("初始阶段")]
	public Color Hotcolor0 = Color.yellow;

	[Header("过热阶段")]
	public Color Hotcolor100 = Color.red;

	[SerializeField]
	[Header("生命值单元对应血量")]
	protected int HealthUnitValue_Second = 150;

	[SerializeField]
	[Header("生命值最小单元数")]
	[Range(1f, 100f)]
	protected int HealthMinUnitNum_Second = 4;

	[SerializeField]
	[Header("生命值最大单元数")]
	[Range(1f, 100f)]
	protected int HealthMaxUnitNum_Second = 30;

	[SerializeField]
	[Header("生命值单元阴影偏移")]
	protected int HealthShadowOffset_Second = 2;

	[SerializeField]
	[Header("护盾值单元对应护盾量")]
	protected int ArmorUnitValue_Second = 100;

	[SerializeField]
	[Header("护盾值最小单元数")]
	[Range(1f, 100f)]
	protected int ArmorMinUnitNum_Second = 6;

	[SerializeField]
	[Header("护盾值最大单元数")]
	[Range(1f, 100f)]
	protected int ArmorMaxUnitNum_Second = 30;

	[SerializeField]
	[Header("护盾值单元阴影偏移")]
	protected int ArmorShadowOffset_Second = 2;

	[SerializeField]
	[Header("过渡时间")]
	protected float ColorDurationTime_Second = 1f;

	[SerializeField]
	[Header("健康色值")]
	protected Color32 Color_Normal_Second = new Color32(115, byte.MaxValue, 220, byte.MaxValue);

	[SerializeField]
	[Header("黄血警告阈值")]
	[Range(0f, 1f)]
	protected float WarnThreshold_Second = 0.7f;

	[SerializeField]
	[Header("黄血色值")]
	protected Color32 Color_Warn_Second = new Color32(byte.MaxValue, 164, 115, byte.MaxValue);

	[SerializeField]
	[Header("红血警告阈值")]
	[Range(0f, 1f)]
	protected float ErrorThreshold_Second = 0.35f;

	[SerializeField]
	[Header("红血色值")]
	protected Color32 Color_Error_Second = new Color32(byte.MaxValue, 115, 115, byte.MaxValue);

	[Header("低弹药百分比区间")]
	[Range(0f, 1f)]
	public float LowAmmoPercentRange_Second = 0.1f;

	[Header("低弹药颜色")]
	public Color LowAmmoPercentColor_Second = Color.red;

	[Header("低弹药闪烁触发百分比")]
	[Range(0f, 1f)]
	public float LowAmmoPercent_Second = 0.1f;

	[Header("低弹药闪烁触发延迟秒数")]
	public float LowAmmoDelayTime_Second = 1f;

	[Header("低弹药单次熄/亮所需秒数")]
	public float LowAmmoAlphaTime_Second = 1f;

	[Header("满滑条对应最大距离")]
	public float MaxDistanceSlider_Second = 50f;

	[Header("滑条变色区间1")]
	[Range(0f, 1f)]
	public float DistanceSliderRange1_Second = 0.67f;

	[Header("滑条变色区间2")]
	[Range(0f, 1f)]
	public float DistanceSliderRange2_Second = 0.33f;

	[Header("伤害降低最严重颜色")]
	public Color DistanceColorMax_Second = new Color32(byte.MaxValue, 115, 115, byte.MaxValue);

	[Header("滑条颜色1")]
	public Color DistanceColor1_Second = new Color32(byte.MaxValue, 164, 115, byte.MaxValue);

	[Header("滑条颜色2")]
	public Color DistanceColor2_Second = new Color32(115, byte.MaxValue, 220, byte.MaxValue);

	[Header("策划配置 | 准星当前武器最终散发值->UI扩散位移距离 的系数")]
	public float SpreadCoeff_Second = 30f;

	[Header("策划配置 | 准星散发最大偏移量")]
	public float SpreadOffsetMax_Second = 100f;

	[Header("策划配置 | 准星散发值出现透明效果的区间")]
	public Vector2 SpreadAlphaActiveRange_Second = new Vector2(0.06f, 0.4f);

	[Header("策划配置 | 准星散发值透明度区间")]
	public Vector2 SpreadAlphaValueRange_Second = new Vector2(0f, 1f);

	[Header("策划配置 | 准星散发值低于多少完全消失")]
	public float SpreadValueLimitMin_Second = 0.06f;

	[Header("策划配置 | 准星UI十字瞄准敌人等时的颜色")]
	public Color Color_HitEnemyEtc_Second = Color.red;

	[Header("策划配置 | 准星UI十字未瞄准敌人等时的颜色")]
	public Color Color_NotHitEnemyEtc_Second = Color.white;

	[Space(10f)]
	[Header("策划配置 | 开关：true表示-击杀动效不会被其他命中动效打断")]
	public bool bKillAnimationWontBeInterruptedByHitAnimation_Second;

	[Header("策划配置 | 每一次命中时，命中反馈会在±x°内随机一个值进行旋转。")]
	[Range(0f, 180f)]
	public float hitFeedbackRotateAngle_Second = 45f;

	[Header("策划配置 | 每一次命中时，命中反馈会根据在x~y倍率下进行一次缩放。")]
	public Vector2 hitFeedbackScaleRange_Second = new Vector2(0.7f, 1.5f);

	[Header("策划配置 | 每一次命中时，命中反馈的image会变色 |【注意】会被下一次命中或击杀的反馈表现打断！！！！！")]
	public Color hitFeedbackWeaknessColor_Second = Color.red;

	[Header("策划配置 | 命中反馈的image原本的颜色")]
	public Color hitFeedbackNormalColor_Second = Color.white;

	[Header("策划配置 | 每一次命中后过x秒，命中反馈的image会变回原本的颜色")]
	public float hitFeedbackDelay_Second = 1f;

	[Header("策划配置 | 命中反馈的image变回原本的颜色的渐变过程耗时x秒")]
	public float hitFeedbackDuration_Second = 0.5f;

	[Header("初始阶段")]
	public Color Hotcolor0_Second = Color.yellow;

	[Header("过热阶段")]
	public Color Hotcolor100_Second = Color.red;

	protected Animation _animation;

	private readonly string s_CircleMaskProgress = "_CircleMaskProgress";

	private readonly string s_MainTexFade = "_MainTexFade";

	private Camera currentMainCamera;

	private RectTransform panel;

	private HudState _hudState = HudState.GameResultHideUI | HudState.TimelineHideUI | HudState.InteractHideUI;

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

	public Animation Animation => _animation;

	protected virtual void Initialize()
	{
		IsInit = true;
		_animation = GetComponentInChildren<Animation>();
	}

	protected override void OnBattleUpdate()
	{
		if (IsInit)
		{
			base.OnBattleUpdate();
			UpdateControllers();
			ProcessDelayAction();
		}
	}

	protected virtual void UpdateControllers()
	{
	}

	protected void SetDelayAction(float time, Action action)
	{
		delayAction = action;
		DelayTime = time;
	}

	protected void ProcessDelayAction()
	{
		if (DelayTime > 0f)
		{
			DelayTime -= Time.deltaTime;
			if (DelayTime <= 0f)
			{
				delayAction?.Invoke();
				delayAction = null;
			}
		}
	}

	public Camera GetMainCamera(World world)
	{
		if (currentMainCamera != null)
		{
			return currentMainCamera;
		}
		Entity cameraEntity = GetCameraEntity(world);
		if (cameraEntity == null)
		{
			return null;
		}
		Camera camera = cameraEntity.GetEntityActor<CameraEntityActor4Client>()?.Camera;
		currentMainCamera = camera;
		return currentMainCamera;
	}

	private Entity GetCameraEntity(World world)
	{
		return world?.GetEntity(world.GetSingletonComponent<FastToolComponent>().CameraEntityId);
	}

	public Camera GetUICamera()
	{
		return MonoSingleton<UIViewManager>.Instance.GetUICamera();
	}

	protected override void OnBattleDelayOpen()
	{
		base.OnBattleDelayOpen();
		InitController();
		AddUpdate();
		IUIScreenController iUIScreenController = GetParentUI();
		if (iUIScreenController != null)
		{
			SortingOrder = iUIScreenController.SortingOrder;
		}
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected virtual void InitController()
	{
	}

	protected override void OnClose()
	{
		base.OnClose();
		RemoveUpdate();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		IsInit = false;
		RevertCrossHair();
		_animation = null;
		Signals.Get<WeaponAimStateChangeSignal>().Dispatch();
		CurReloadTime = 0f;
		TotalReloadTime = 0f;
		delayAction = null;
		DelayTime = 0f;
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
