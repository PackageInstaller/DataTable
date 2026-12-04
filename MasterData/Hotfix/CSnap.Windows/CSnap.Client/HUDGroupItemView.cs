#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HUDGroupItemView : HUDBaseItemView, ICullingGroup
{
	protected bool HasInitialized;

	protected ITransformView CharacterControllerProxy;

	protected float UIHeight;

	[SerializeField]
	private CanvasGroup m_TweenCanvasGroup;

	private bool _isTweenCanvasGroupValid;

	private bool _hasCheckedTweenCanvasGroup;

	[Header("UI高度偏移")]
	[SerializeField]
	protected float OverrideUIHeight;

	[Header("整体最小缩放比例")]
	[SerializeField]
	protected float MinScale = 0.5f;

	[Header("整体最大缩放比例")]
	[SerializeField]
	protected float MaxScale = 1.5f;

	[Header("缩放为1时的标准距离")]
	[SerializeField]
	protected float StandardDistance = 10f;

	protected RectTransform PanelRectTrans;

	protected RectTransform SelfRectTrans;

	[Header("被命中显示时间")]
	[SerializeField]
	protected float DisplayDuration = 1f;

	[Header("瞄准显示时间")]
	public float AimedDisplayDuration = 0.4f;

	protected float RemainDisplayTime;

	[Header("血条FadeOut时间")]
	[SerializeField]
	protected float BattleStateFadeOutDuration = 0.6f;

	private float m_tweenAlpha;

	protected bool bPreBattleStateDisplay;

	protected bool bIsBoss;

	protected AICombatSate PreCombatState;

	[Header("血条受击光显示时间")]
	public float OnTakenDamageLightDisplayDuration = 0.5f;

	[SerializeField]
	public HUDBaseItemView[] aryHudItemView;

	protected HUDHeadHpItemViewBse hpItemView;

	protected bool _isHpItemViewValid;

	protected HUDWarningItemView warnItemView;

	[HideInInspector]
	public HUDState HudState;

	protected float BattleStateFadeOutTime;

	public bool ForceDisplay;

	public bool SpecialDisplay;

	private static readonly Dictionary<uint, HUDGroupItemView> _entityId2Hud = new Dictionary<uint, HUDGroupItemView>(128);

	protected bool _cullingGroupVisible = true;

	protected int _cullingGroupLOD;

	protected bool _isRegisteredToCullingGroup;

	private bool IsTweenCanvasGroupValid
	{
		get
		{
			if (!_hasCheckedTweenCanvasGroup)
			{
				_hasCheckedTweenCanvasGroup = true;
				_isTweenCanvasGroupValid = m_TweenCanvasGroup != null;
			}
			return _isTweenCanvasGroupValid;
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
					SetAlpha(0f);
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
		return eType == EHUDType.Group;
	}

	private void InitActive()
	{
		HudState = HUDState.None;
		BattleStateFadeOutTime = 0f;
		RemainDisplayTime = 0f;
		SetAlpha(0f);
	}

	public override void OnCreate(uint ownerEntityId)
	{
		base.OnCreate(ownerEntityId);
		if (OwnerEntity == null)
		{
			Log.Error($"[HUD] OwnerEntity is null in HUDGroupItemView.OnCreate for entity {ownerEntityId}. Maybe Disconneted");
			return;
		}
		_entityId2Hud.TryAdd(CacheOwnerEntityId, this);
		m_tweenAlpha = 0f;
		InitActive();
		if (aryHudItemView != null)
		{
			int i = 0;
			for (int num = aryHudItemView.Length; i < num; i++)
			{
				HUDBaseItemView hUDBaseItemView = aryHudItemView[i];
				if (!(hUDBaseItemView != null))
				{
					continue;
				}
				hUDBaseItemView.OnCreate(ownerEntityId);
				if (hUDBaseItemView.IsHudType(EHUDType.Hp) || hUDBaseItemView.IsHudType(EHUDType.PlayerHp) || hUDBaseItemView.IsHudType(EHUDType.TurretHp))
				{
					if (hUDBaseItemView is HUDHeadHpItemViewBse hUDHeadHpItemViewBse)
					{
						hpItemView = hUDHeadHpItemViewBse;
						_isHpItemViewValid = true;
						hpItemView.DisplayTimeTotal = OnTakenDamageLightDisplayDuration;
					}
				}
				else if (hUDBaseItemView.IsHudType(EHUDType.Warn))
				{
					warnItemView = hUDBaseItemView as HUDWarningItemView;
				}
			}
		}
		if (OwnerEntityActor is IBeAttackAble beAttackAble)
		{
			beAttackAble.OnTakenDamage = (Action<ApplyDamageInfo>)Delegate.Combine(beAttackAble.OnTakenDamage, new Action<ApplyDamageInfo>(OnTakenDamage));
		}
		PreCombatState = AICombatSate.None;
		if (transform.parent != null)
		{
			PanelRectTrans = transform.parent.GetComponent<RectTransform>();
		}
		SelfRectTrans = GetComponent<RectTransform>();
		IEntityActor entityActor = OwnerEntity.GetEntityActor<IEntityActor>();
		if (entityActor != null)
		{
			CharacterControllerProxy = entityActor as ITransformView;
			GameObject gameObject = (entityActor as IViewExtend)?.GetLogicGameObject();
			if (gameObject != null)
			{
				float uIHeight = MonoUtility.GetUIHeight(gameObject, tryUseViewProxy: true);
				UIHeight = uIHeight + OverrideUIHeight;
			}
			else
			{
				UIHeight = OverrideUIHeight;
			}
		}
		bIsBoss = MonsterUtility.IsBossType(OwnerEntity);
		RemainDisplayTime = 0f;
		HasInitialized = true;
		bPreBattleStateDisplay = false;
		FreshActiveState();
		transform.localScale = Vector3.one;
	}

	public override void Recycle()
	{
		_isHpItemViewValid = false;
		_entityId2Hud.Remove(CacheOwnerEntityId);
		CullingGroupVisible = false;
		if (OwnerEntityActor is IBeAttackAble beAttackAble)
		{
			beAttackAble.OnTakenDamage = (Action<ApplyDamageInfo>)Delegate.Remove(beAttackAble.OnTakenDamage, new Action<ApplyDamageInfo>(OnTakenDamage));
		}
		base.Recycle();
		int i = 0;
		for (int num = aryHudItemView.Length; i < num; i++)
		{
			aryHudItemView[i].Recycle();
		}
		HasInitialized = false;
	}

	public override void AddListeners()
	{
		int i = 0;
		for (int num = aryHudItemView.Length; i < num; i++)
		{
			aryHudItemView[i].AddListeners();
		}
	}

	public override void RemoveListeners()
	{
		int i = 0;
		for (int num = aryHudItemView.Length; i < num; i++)
		{
			aryHudItemView[i].RemoveListeners();
		}
	}

	public void SetActive(EHUDType eType, bool bValue)
	{
		int i = 0;
		for (int num = aryHudItemView.Length; i < num; i++)
		{
			HUDBaseItemView hUDBaseItemView = aryHudItemView[i];
			if (hUDBaseItemView.IsHudType(eType))
			{
				hUDBaseItemView.SetActive(bValue);
			}
		}
	}

	public void SetAlpha(EHUDType eType, float fValue)
	{
		int i = 0;
		for (int num = aryHudItemView.Length; i < num; i++)
		{
			HUDBaseItemView hUDBaseItemView = aryHudItemView[i];
			if (hUDBaseItemView.IsHudType(eType))
			{
				hUDBaseItemView.SetAlpha(fValue);
			}
		}
	}

	public HUDBaseItemView GetItemView(EHUDType eType)
	{
		int i = 0;
		for (int num = aryHudItemView.Length; i < num; i++)
		{
			HUDBaseItemView hUDBaseItemView = aryHudItemView[i];
			if (hUDBaseItemView.IsHudType(eType))
			{
				return hUDBaseItemView;
			}
		}
		return null;
	}

	public void SetIsAlly(bool isAlly)
	{
		int i = 0;
		for (int num = aryHudItemView.Length; i < num; i++)
		{
			HUDBaseItemView hUDBaseItemView = aryHudItemView[i];
			if (hUDBaseItemView.IsHudType(EHUDType.TurretHp))
			{
				(hUDBaseItemView as HUDTurretHeadHpItemView)?.SetIsAlly(isAlly);
			}
			else if (hUDBaseItemView.IsHudType(EHUDType.PlayerHp))
			{
				(hUDBaseItemView as HUDHeadPlayerHpItemView)?.SetIsAlly(isAlly);
			}
		}
	}

	public void SetHPColor(Color color)
	{
		int i = 0;
		for (int num = aryHudItemView.Length; i < num; i++)
		{
			HUDBaseItemView hUDBaseItemView = aryHudItemView[i];
			if (hUDBaseItemView.IsHudType(EHUDType.Hp))
			{
				(hUDBaseItemView as HUDHeadHpItemView)?.SetHpColor(color);
			}
		}
	}

	protected float GetTweenAlpha()
	{
		return m_tweenAlpha;
	}

	protected void SetTweenAlpha(float fValue)
	{
		m_tweenAlpha = fValue;
		if (IsTweenCanvasGroupValid)
		{
			m_TweenCanvasGroup.alpha = fValue;
		}
		FreshActiveState();
	}

	private void FreshActiveState()
	{
		if (IsCanvasGroupValid && IsTweenCanvasGroupValid)
		{
			float num = canvasGroup.alpha * m_TweenCanvasGroup.alpha;
			if (!canvasGroup.gameObject.activeSelf || !m_TweenCanvasGroup.gameObject.activeSelf)
			{
				num = 0f;
			}
			if (_isHpItemViewValid)
			{
				hpItemView.ParentActive = num - 0.1f > 0f;
			}
			SetActive(EHUDType.HealEffect, num > 0.1f);
		}
	}

	public override void SetActive(bool bValue)
	{
		base.SetActive(bValue);
		FreshActiveState();
	}

	public override void SetAlpha(float fValue)
	{
		base.SetAlpha(fValue);
		FreshActiveState();
	}

	protected virtual void OnTakenDamage(ApplyDamageInfo damageInfo)
	{
		if (OwnerWorld != null && damageInfo != null)
		{
			Entity entity = OwnerWorld.GetEntity(damageInfo.CasterEntityID);
			if ((entity == null || entity.HasTag(1002)) && CullingGroupVisible)
			{
				HudState = HUDState.Display;
				RemainDisplayTime = DisplayDuration;
				SetTweenAlpha(1f);
			}
		}
	}

	protected void RefreshRotationAndScaleWithUICamera()
	{
		Camera main = Camera.main;
		if (CharacterControllerProxy != null)
		{
			float num = Vector3.Distance(CharacterControllerProxy.GetPosition().ToVector3(), main.transform.position);
			if (num > 0f)
			{
				transform.localScale = Vector3.one * Mathf.Clamp(StandardDistance / num * MonoSingleton<UIViewManager>.Instance.GetScaleFactor(), MinScale, MaxScale);
			}
		}
	}

	protected virtual float GetRadius()
	{
		return MonoUtility.GetRadius(OwnerEntityActor.gameObject);
	}

	protected virtual float GetHeight()
	{
		return MonoUtility.GetHeight(OwnerEntityActor.gameObject) / 2f;
	}

	protected virtual float GetUIHeight()
	{
		return UIHeight;
	}

	public Vector2 GetScreenSize(RectTransform trans)
	{
		if (trans != null && trans.parent != null)
		{
			return trans.rect.size * transform.parent.localScale * MonoSingleton<UIViewManager>.Instance.GetScaleFactor();
		}
		return Vector2.zero;
	}

	public Vector2 GetScreenPos(RectTransform trans)
	{
		Vector2 result = Vector2.zero;
		if (trans != null)
		{
			Camera uICamera = MonoSingleton<UIViewManager>.Instance.GetUICamera();
			bool flag = MonoSingleton<UIViewManager>.Instance.GetCanvas().renderMode == RenderMode.ScreenSpaceCamera;
			result = (((bool)uICamera & flag) ? uICamera.WorldToScreenPoint(trans.position) : trans.position);
		}
		return result;
	}

	public Vector3 GetWorldPosScreenPosWithUICamera(Vector3 worldPos)
	{
		return MonoSingleton<UIViewManager>.Instance.GetUICamera().WorldToScreenPoint(worldPos);
	}

	public Vector3 GetWorldPosScreenPosWithMainCamera(Vector3 worldPos)
	{
		if ((object)Camera.main == null)
		{
			return Vector3.zero;
		}
		return Camera.main.WorldToScreenPoint(worldPos);
	}

	public bool IsEntityInCameraView(Transform headTrans, Camera cam)
	{
		Vector3 position = headTrans.position;
		Vector3 vector = cam.WorldToViewportPoint(position);
		if (vector.z > 0f)
		{
			float x = vector.x;
			if (x > 0f && x < 1f)
			{
				float y = vector.y;
				if (y > 0f)
				{
					return y < 1f;
				}
			}
		}
		return false;
	}

	public override void DoRefresh(float deltaTime)
	{
		if (HasInitialized && (CullingGroupVisible || ForceDisplay || SpecialDisplay) && CharacterControllerProxy != null)
		{
			float uIHeight = GetUIHeight();
			Vector3 vector = CharacterControllerProxy.GetPosition().ToVector3();
			Vector3 worldPosScreenPosWithMainCamera = GetWorldPosScreenPosWithMainCamera(new Vector3(vector.x, uIHeight, vector.z));
			if (PanelRectTrans != null)
			{
				RectTransformUtility.ScreenPointToLocalPointInRectangle(PanelRectTrans, worldPosScreenPosWithMainCamera, MonoSingleton<UIViewManager>.Instance.GetUICamera(), out var localPoint);
				SelfRectTrans.localPosition = localPoint;
			}
			RefreshRotationAndScaleWithUICamera();
			RefreshHUDState(deltaTime);
			int i = 0;
			for (int num = aryHudItemView.Length; i < num; i++)
			{
				aryHudItemView[i].DoRefresh(deltaTime);
			}
		}
	}

	protected virtual void RefreshHUDState(float deltaTime)
	{
		if (HudState == HUDState.Display)
		{
			RemainDisplayTime -= deltaTime;
			if (RemainDisplayTime <= 0f)
			{
				HudState = HUDState.Fadeout;
				RemainDisplayTime = 0f;
				BattleStateFadeOutTime = BattleStateFadeOutDuration;
			}
			else if (CullingGroupVisible)
			{
				SetAlpha(1f);
				SetTweenAlpha(1f);
			}
		}
		else if (HudState == HUDState.Fadeout)
		{
			BattleStateFadeOutTime -= deltaTime;
			if (BattleStateFadeOutTime <= 0f)
			{
				HudState = HUDState.None;
				BattleStateFadeOutTime = 0f;
				SetAlpha(0f);
			}
			else if (CullingGroupVisible)
			{
				SetAlpha(1f);
				SetTweenAlpha(BattleStateFadeOutTime / BattleStateFadeOutDuration);
			}
		}
	}

	public virtual void OnAimed()
	{
		HudState = HUDState.Display;
		RemainDisplayTime = AimedDisplayDuration;
		SetAlpha(1f);
		SetTweenAlpha(1f);
	}

	public static Transform GetHeadTransform(EntityActor entityActor)
	{
		if (entityActor != null)
		{
			if (entityActor.OwnerEntity.HasTag(1003))
			{
				return entityActor.FindLogicSocket<MonsterAvatarLoaderLogicSocket>()?.FindTransformFromAvatarMesh("Head", 1);
			}
			if (entityActor.OwnerEntity.HasTag(1001))
			{
				return entityActor.FindLogicSocket<RolePawnAvatarLoaderLogicSocket>()?.FindTransformFromAvatarMesh("Head");
			}
		}
		return null;
	}

	public static bool TryGetHudByEntityId(uint entityId, out HUDGroupItemView hud)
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
