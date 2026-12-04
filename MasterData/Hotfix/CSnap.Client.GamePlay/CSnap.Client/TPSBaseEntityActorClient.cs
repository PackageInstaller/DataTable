using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class TPSBaseEntityActorClient : TPSBaseEntityActor, ICullingGroup, IVisibleProxy
{
	protected bool _isRegisteredToCullingGroup;

	protected Vector3 _boundingSphereCenter = Vector3.negativeInfinity;

	private float _boundingSphereRadius = -1f;

	private Transform _boundingSphereTransform;

	protected bool _cullingGroupVisible = true;

	protected int _cullingGroupLOD;

	private const int DefaultRenderLayer = 1;

	protected float _ScreenCoverageRatio;

	protected bool _isVisibleStateDirty;

	protected bool ForceBecameVisible;

	private bool _wasVisibleLastFrame;

	protected EOutlineState _curOutlineState;

	protected IVisibleProxy.VisibleState _curVisibleState;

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

	public virtual Vector3 BoundingSpherePosition
	{
		get
		{
			if (IsInitBoundingSphere)
			{
				return _boundingSphereTransform.TransformPoint(_boundingSphereCenter);
			}
			return Vector3.zero;
		}
	}

	public float BoundingSphereRadius
	{
		get
		{
			if (IsInitBoundingSphere)
			{
				return _boundingSphereTransform.lossyScale.x * _boundingSphereRadius;
			}
			return 0f;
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
			if (!GameEntryIni.ENABLE_CPURASTER)
			{
				value = true;
			}
			if (OwnerEntity != null && IsInitBoundingSphere && _cullingGroupVisible != value)
			{
				_cullingGroupVisible = value;
				IsVisual = value;
				SetVisibleStateDirty();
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
			if (OwnerEntity != null && IsInitBoundingSphere && _cullingGroupLOD != value)
			{
				_cullingGroupLOD = value;
				SetVisibleStateDirty();
			}
		}
	}

	public string Name => gameObject.name;

	public int ID => (int)(OwnerEntity?.ID ?? 0);

	public CullingGroupType CullingGroupType => CullingGroupType.Entity;

	public bool IsInitBoundingSphere { get; private set; }

	public bool JustBecameVisible { get; set; }

	public float CoverageRatio
	{
		get
		{
			return _ScreenCoverageRatio;
		}
		set
		{
			_ScreenCoverageRatio = value;
		}
	}

	protected override void OnInit(World world, Entity ownerEntity)
	{
		base.OnInit(world, ownerEntity);
		InitVisible();
	}

	protected override void OnShutdown()
	{
		ShutDownVisible();
		base.OnShutdown();
		ResetCullingState();
	}

	public override void MonoUpdate(float deltaTime)
	{
		base.MonoUpdate(deltaTime);
		UpdateVisibleState();
	}

	protected void UpdateVisibleState()
	{
		if (_isVisibleStateDirty && OnUpdateVisibleState())
		{
			_isVisibleStateDirty = false;
		}
	}

	protected virtual bool OnUpdateVisibleState()
	{
		return true;
	}

	public void SetupBoundingSphere()
	{
		BoundingSphere componentInChildren = gameObject.GetComponentInChildren<BoundingSphere>();
		if (componentInChildren != null)
		{
			_boundingSphereTransform = componentInChildren.transform;
			_boundingSphereCenter = componentInChildren.center;
			_boundingSphereRadius = componentInChildren.radius;
			IsInitBoundingSphere = true;
		}
	}

	public void ResetCullingState()
	{
		CullingGroupVisible = true;
		CullingGroupLOD = 0;
		IsRegisteredToCullingGroup = false;
	}

	public virtual void DebugCullingStateChange(bool isActive, float distance, bool maxRadiusUseDistanceLOD)
	{
	}

	public void UpdateVisibilityState()
	{
		bool cullingGroupVisible = CullingGroupVisible;
		JustBecameVisible = (!_wasVisibleLastFrame & cullingGroupVisible) || ForceBecameVisible;
		_wasVisibleLastFrame = cullingGroupVisible;
	}

	public void SetVisibleStateDirty()
	{
		_isVisibleStateDirty = true;
		_curVisibleState = IVisibleProxy.VisibleState.Visible;
		if (_cullingGroupLOD >= 3)
		{
			_curVisibleState |= IVisibleProxy.VisibleState.OutOfRange;
		}
		else if (!_cullingGroupVisible)
		{
			_curVisibleState |= IVisibleProxy.VisibleState.OutsideFrustum;
		}
		if (this is IDepthTest depthTest && !((Enum)_curVisibleState).HasFlag((Enum)(object)IVisibleProxy.VisibleState.OutsideFrustum) && !depthTest.DepthTestResult)
		{
			_curVisibleState |= IVisibleProxy.VisibleState.Occluded;
			if (_curOutlineState != EOutlineState.Disable)
			{
				_curVisibleState |= IVisibleProxy.VisibleState.Translucent;
			}
		}
		RenderSettingComponent component = OwnerEntity.GetComponent<RenderSettingComponent, Game>();
		if (component != null)
		{
			component.VisibleState = _curVisibleState;
			component.CullingLOD = _cullingGroupLOD;
			OwnerEntity.ModifyComponent<RenderSettingComponent, Game>(1);
		}
	}

	protected void RenderModifyComplete()
	{
		SetOutLine(GetCurOutLineState());
	}

	protected virtual List<Renderer> GetAllRender()
	{
		return null;
	}

	protected bool FilterXRayRender(Renderer renderer)
	{
		if (renderer == null)
		{
			return false;
		}
		if (renderer.gameObject.GetComponent<SkinnedMeshRenderer>() == null)
		{
			return false;
		}
		if (renderer.gameObject.GetComponent<ParticleSystem>() != null || renderer.gameObject.GetComponent<ParticleSystemRenderer>() != null)
		{
			return false;
		}
		return true;
	}

	protected virtual void InitVisible()
	{
		SetOutLine(GetCurOutLineState());
	}

	public EOutlineState GetCurOutLineState()
	{
		EOutlineState result = EOutlineState.Disable;
		OutLineInfoComponent outLineInfoComponent = OwnerEntity?.GetComponent<OutLineInfoComponent, Game>();
		if (outLineInfoComponent != null)
		{
			result = outLineInfoComponent.m_Mask;
		}
		return result;
	}

	public int GetCullingGroupLOD()
	{
		return CullingGroupLOD;
	}

	public void SetOutLine(EOutlineState state)
	{
		_curOutlineState = state;
		AnimationDataComponent component = OwnerEntity.GetComponent<AnimationDataComponent, Game>();
		if (component != null)
		{
			if (_curOutlineState != EOutlineState.Disable && _cullingGroupVisible)
			{
				component.isVisible = true;
			}
			else
			{
				component.isVisible = _cullingGroupVisible;
			}
			component.distanceLOD = _cullingGroupLOD;
		}
		SetVisibleStateDirty();
		List<Renderer> allRender = GetAllRender();
		if (allRender == null)
		{
			return;
		}
		foreach (Renderer item in allRender)
		{
			if (!(item == null))
			{
				if (state == EOutlineState.Disable)
				{
					item.renderingLayerMask = 1u;
				}
				else
				{
					item.renderingLayerMask = (uint)(1 | (1 << (int)state));
				}
			}
		}
		MonoSingleton<OutLineManager>.Instance.RegisterOutLine(state);
	}

	protected virtual void ShutDownVisible()
	{
		SetOutLine(EOutlineState.Disable);
		_isVisibleStateDirty = false;
	}

	public bool RayCheck(Vector3 cameraPos, Vector3 targetPos, int targetLayerMask, out RaycastHit hitInfo)
	{
		int layerMask = (1 << UnityLayersUtil.LayerMask_StaticActor) | (1 << targetLayerMask);
		if (Physics.Raycast(cameraPos, targetPos - cameraPos, out hitInfo, 500f, layerMask) && hitInfo.collider.gameObject.layer == targetLayerMask)
		{
			return true;
		}
		return false;
	}

	public virtual bool CheckRenderVisible()
	{
		if (!CullingGroupVisible)
		{
			return false;
		}
		return true;
	}

	public bool IsRenderedVisible()
	{
		return CheckRenderVisible();
	}

	public virtual IVisibleProxy.VisibleState GetVisibleState()
	{
		return _curVisibleState;
	}
}
