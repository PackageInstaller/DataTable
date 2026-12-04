using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class HUDBodyPartHpItemView : HUDBaseItemView, ICullingGroup
{
	[SerializeField]
	private UICircleBarController slider_hpBar;

	[SerializeField]
	private Image img_hpLastHit;

	[SerializeField]
	private Animation anim;

	[SerializeField]
	private CanvasGroup trans_fx_light;

	[SerializeField]
	private Image fillImage;

	[SerializeField]
	private SpriteProvider sp_hpFill;

	[SerializeField]
	public UIImageSlider slider_Handle;

	public Transform LeftLine;

	public Transform RightLine;

	[HideInInspector]
	public EPropertyEnum Property1;

	[HideInInspector]
	public EPropertyEnum Property2;

	[HideInInspector]
	public string SocketName;

	[HideInInspector]
	public bool IsLeft;

	protected float RemainDisplayTime;

	private float BattleStateFadeOutTime;

	protected RectTransform PanelRectTrans;

	protected RectTransform SelfRectTrans;

	private Transform SocketTransform;

	[Header("Scale Settings")]
	[SerializeField]
	protected float MinScale = 0.5f;

	[SerializeField]
	protected float MaxScale = 1.5f;

	[SerializeField]
	protected float StandardDistance = 10f;

	private HUDState HudState;

	[Header("Duration Settings")]
	[SerializeField]
	protected float BattleStateFadeOutDuration = 0.6f;

	[SerializeField]
	protected float DisplayDuration = 1f;

	[SerializeField]
	public float OnTakenDamageLightDisplayDuration = 0.2f;

	private Vector2 Offset = new Vector2(50f, 50f);

	private static readonly Dictionary<uint, HUDBodyPartHpItemView> _entityId2Hud = new Dictionary<uint, HUDBodyPartHpItemView>(128);

	protected bool _cullingGroupVisible = true;

	private int _cullingGroupLOD;

	protected bool _isRegisteredToCullingGroup;

	public float OnTakenDamageLightDisplayTimeRemain { get; private set; }

	public bool IsRegisteredToCullingGroup
	{
		get
		{
			return _isRegisteredToCullingGroup;
		}
		set
		{
			_isRegisteredToCullingGroup = value;
		}
	}

	public virtual bool CullingGroupVisible
	{
		get
		{
			return _cullingGroupVisible;
		}
		set
		{
			if (IsInitBoundingSphere && OwnerEntity != null && _cullingGroupVisible != value)
			{
				_cullingGroupVisible = value;
				if (!_cullingGroupVisible)
				{
					HudState = HUDState.None;
					BattleStateFadeOutTime = 0f;
					RemainDisplayTime = 0f;
					SetTweenAlpha(0f);
					transform.localScale = Vector3.zero;
				}
			}
		}
	}

	public virtual int CullingGroupLOD
	{
		get
		{
			return _cullingGroupLOD;
		}
		set
		{
			if (IsInitBoundingSphere && OwnerEntity != null && _cullingGroupLOD != value)
			{
				_cullingGroupLOD = value;
			}
		}
	}

	public string Name => gameObject.name;

	public int ID => GetInstanceID();

	public CullingGroupType CullingGroupType => CullingGroupType.HUD;

	public bool IsInitBoundingSphere
	{
		get
		{
			if (OwnerEntityActor is ICullingGroup cullingGroup)
			{
				return cullingGroup.IsInitBoundingSphere;
			}
			return false;
		}
	}

	public Vector3 BoundingSpherePosition
	{
		get
		{
			if (OwnerEntityActor is ICullingGroup cullingGroup)
			{
				return cullingGroup.BoundingSpherePosition;
			}
			return Vector3.negativeInfinity;
		}
	}

	public float BoundingSphereRadius
	{
		get
		{
			if (OwnerEntityActor is ICullingGroup cullingGroup)
			{
				return cullingGroup.BoundingSphereRadius;
			}
			return -1f;
		}
	}

	public float CoverageRatio { get; set; }

	public override bool IsHudType(EHUDType eType)
	{
		return eType == EHUDType.BodyPart;
	}

	public override void OnCreate(uint ownerEntityId)
	{
		base.OnCreate(ownerEntityId);
		_entityId2Hud.TryAdd(CacheOwnerEntityId, this);
		InitializeComponents();
		SetupHPGrid();
		SetupTransforms();
		SetupLines();
		OnTakenDamage();
		UpdateHealthBar();
		SetIsAlly();
	}

	public override void Recycle()
	{
		_entityId2Hud.Remove(CacheOwnerEntityId);
		base.Recycle();
	}

	private void InitializeComponents()
	{
		CanvasGroup component = img_hpLastHit.GetComponent<CanvasGroup>();
		if (component != null)
		{
			component.alpha = 0f;
		}
	}

	private void SetupHPGrid()
	{
		if (slider_hpBar == null)
		{
			return;
		}
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, Property2);
		if (finalPropertyValue != 0f)
		{
			HudCommonConfig hudCommonConfig = MonoSingleton<UIViewManager>.Instance.GetPbConfigService().GetTables().TbHudCommonConfig.Get(2200);
			if (hudCommonConfig != null && hudCommonConfig.SplitConfig != 0)
			{
				float density = finalPropertyValue / (float)hudCommonConfig.SplitConfig;
				slider_hpBar.Density = density;
			}
		}
	}

	private void SetupTransforms()
	{
		PanelRectTrans = transform.parent.GetComponent<RectTransform>();
		SelfRectTrans = GetComponent<RectTransform>();
		SocketTransform = OwnerEntityActor.FindLogicSocket<MonsterAvatarLoaderLogicSocket>().FindTransformFromAvatarMeshNoWeapon(SocketName);
	}

	public void SetIsAlly()
	{
		slider_hpBar.UIGlobalTextture = sp_hpFill.GetSprite(0);
	}

	private void SetupLines()
	{
		LeftLine.gameObject.SetActive(IsLeft);
		RightLine.gameObject.SetActive(!IsLeft);
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		trans_fx_light.alpha = 0f;
	}

	protected override void OnClose()
	{
		base.OnClose();
		trans_fx_light.alpha = 0f;
	}

	public override void AddListeners()
	{
		base.AddListeners();
		AddPropertyListeners();
	}

	public override void RemoveListeners()
	{
		base.RemoveListeners();
		RemovePropertyListeners();
	}

	private void AddPropertyListeners()
	{
		if (OwnerEntity != null)
		{
			PropertyComponent component = OwnerEntity.GetComponent<PropertyComponent>();
			if (component != null)
			{
				component.RegisterOnValueChangeEvent(Property1, OnHealthChange);
				component.RegisterOnValueChangeEvent(Property2, OnHealthChange);
			}
		}
	}

	private void RemovePropertyListeners()
	{
		if (OwnerEntity != null)
		{
			PropertyComponent component = OwnerEntity.GetComponent<PropertyComponent>();
			if (component != null)
			{
				component.UnRegisterOnValueChangeEvent(Property1, OnHealthChange);
				component.UnRegisterOnValueChangeEvent(Property2, OnHealthChange);
			}
		}
	}

	public override void DoRefresh(float deltaTime)
	{
		if (bActive && CullingGroupVisible)
		{
			base.DoRefresh(deltaTime);
			UpdateDamageLight(deltaTime);
			UpdateHUDState(deltaTime);
			UpdateTransform();
		}
	}

	private void UpdateDamageLight(float deltaTime)
	{
		if ((bool)trans_fx_light)
		{
			trans_fx_light.alpha = ((OnTakenDamageLightDisplayTimeRemain > 0f) ? 1f : 0f);
		}
		if (OnTakenDamageLightDisplayTimeRemain > 0f)
		{
			OnTakenDamageLightDisplayTimeRemain -= deltaTime;
			OnTakenDamageLightDisplayTimeRemain = Mathf.Max(0f, OnTakenDamageLightDisplayTimeRemain);
		}
	}

	private void UpdateHUDState(float deltaTime)
	{
		switch (HudState)
		{
		case HUDState.Display:
			UpdateDisplayState(deltaTime);
			break;
		case HUDState.Fadeout:
			UpdateFadeoutState(deltaTime);
			break;
		}
	}

	private void UpdateDisplayState(float deltaTime)
	{
		RemainDisplayTime -= deltaTime;
		if (RemainDisplayTime <= 0f)
		{
			HudState = HUDState.Fadeout;
			RemainDisplayTime = 0f;
			BattleStateFadeOutTime = BattleStateFadeOutDuration;
		}
	}

	private void UpdateFadeoutState(float deltaTime)
	{
		BattleStateFadeOutTime -= deltaTime;
		if (BattleStateFadeOutTime <= 0f)
		{
			HudState = HUDState.None;
			BattleStateFadeOutTime = 0f;
		}
		SetTweenAlpha(BattleStateFadeOutTime / BattleStateFadeOutDuration);
	}

	private void UpdateTransform()
	{
		if (!(SocketTransform == null))
		{
			UpdatePosition();
			RefreshRotationAndScaleWithUICamera();
		}
	}

	private void UpdatePosition()
	{
		Vector3 worldPosScreenPosWithMainCamera = GetWorldPosScreenPosWithMainCamera(SocketTransform.position);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(PanelRectTrans, worldPosScreenPosWithMainCamera, MonoSingleton<UIViewManager>.Instance.GetUICamera(), out var localPoint);
		if (IsLeft)
		{
			SelfRectTrans.localPosition = localPoint - Offset;
		}
		else
		{
			SelfRectTrans.localPosition = localPoint + Offset;
		}
	}

	protected void SetTweenAlpha(float fValue)
	{
		SetAlpha(fValue);
	}

	private void OnTakenDamage()
	{
		if (CullingGroupVisible)
		{
			HudState = HUDState.Display;
			RemainDisplayTime = DisplayDuration;
			SetTweenAlpha(1f);
			OnTakenDamageLightDisplayTimeRemain = OnTakenDamageLightDisplayDuration;
		}
	}

	public Vector3 GetWorldPosScreenPosWithMainCamera(Vector3 worldPos)
	{
		if (!Camera.main)
		{
			return Vector3.zero;
		}
		return Camera.main.WorldToScreenPoint(worldPos);
	}

	protected void RefreshRotationAndScaleWithUICamera()
	{
		Camera uICamera = MonoSingleton<UIViewManager>.Instance.GetUICamera();
		if (uICamera != null)
		{
			UpdateRotation(uICamera);
			UpdateScale(uICamera);
		}
	}

	private void UpdateRotation(Camera uiCamera)
	{
		transform.LookAt(transform.position + uiCamera.transform.rotation * Vector3.forward, uiCamera.transform.rotation * Vector3.up);
	}

	private void UpdateScale(Camera uiCamera)
	{
		float num = Vector3.Distance(transform.position, uiCamera.transform.position);
		if (num > 0f)
		{
			transform.localScale = Vector3.one * Mathf.Clamp(StandardDistance / num * MonoSingleton<UIViewManager>.Instance.GetScaleFactor(), MinScale, MaxScale);
		}
	}

	private void OnHealthChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		if (OwnerEntity != null)
		{
			OnTakenDamage();
			UpdateHealthBar();
			UpdateLastHitIndicator(oldValue, newValue);
		}
	}

	private void UpdateHealthBar()
	{
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, Property1);
		float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, Property2);
		float num = ((finalPropertyValue2 == 0f) ? 1f : Mathf.Clamp01(finalPropertyValue / finalPropertyValue2));
		if (slider_hpBar != null)
		{
			slider_hpBar.ControlLerp = num;
		}
		if (fillImage != null)
		{
			fillImage.fillAmount = num;
		}
		if (slider_Handle != null)
		{
			slider_Handle.Value = num;
		}
	}

	private void UpdateLastHitIndicator(float oldValue, float newValue)
	{
		if (!(oldValue <= 0f) && !(newValue >= oldValue))
		{
			float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, Property2);
			img_hpLastHit.fillAmount = oldValue / finalPropertyValue;
			anim.Play();
		}
	}

	public static bool TryGetHudByEntityId(uint entityId, out HUDBodyPartHpItemView hud)
	{
		return _entityId2Hud.TryGetValue(entityId, out hud);
	}

	public static void ClearEntityId2HudCache()
	{
		_entityId2Hud.Clear();
	}

	public void SetupBoundingSphere()
	{
	}

	public void ResetCullingState()
	{
		CullingGroupVisible = true;
		CullingGroupLOD = 0;
		IsRegisteredToCullingGroup = false;
	}

	public void DebugCullingStateChange(bool isActive, float distance, bool maxRadiusUseDistanceLOD)
	{
	}
}
