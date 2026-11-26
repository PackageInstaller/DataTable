using System.Collections.Generic;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Runtime;

[ExecuteAlways]
public class HangVertexAnimationTag : PropertyBlockTag, IManualUpdate
{
	private const float RootPositionEpsilonSqr = 0.01f;

	private Vector3 _lastRootPosition;

	private bool _hasLastRootPosition;

	public Transform root;

	public float hangLocalStrength = 1f;

	public Vector4 hangLocalWindDir = new Vector4(0f, 0f, 1f, 0f);

	public float hangLocalFrequency = 1f;

	public List<Renderer> renderers = new List<Renderer>();

	public string errorInfo;

	private bool _forceNeedUpdate;

	private int _classNameHash;

	private Transform AnimationRoot
	{
		get
		{
			if (root == null)
			{
				root = transform;
			}
			return root;
		}
	}

	public string ClassName => "HangVertexAnimationTag";

	public int ClassNameHash
	{
		get
		{
			if (_classNameHash == 0)
			{
				return _classNameHash = ClassName.GetHashCode();
			}
			return _classNameHash;
		}
	}

	public bool IsUpdateOnce => true;

	public bool ForceUpdateEveryFrame => false;

	public int CheckDirtyInterval => 1;

	public bool IsNeedUpdate
	{
		get
		{
			return _forceNeedUpdate;
		}
		set
		{
			_forceNeedUpdate = value;
		}
	}

	public int UpdateInterval => 1;

	public int ManagedIndex { get; set; } = -1;

	private void OnEnable()
	{
		Init();
		CacheRootPosition();
		if (ShouldRegisterManualUpdate())
		{
			WorldManager.GetManualUpdateHost()?.RegisterManualUpdate(this);
			MarkDirty();
		}
		EnsureNativeFallbackDriver();
	}

	public override void Init()
	{
		errorInfo = null;
		if (root == null)
		{
			root = transform;
		}
		foreach (Renderer renderer in renderers)
		{
			if (!(renderer != null))
			{
				continue;
			}
			if (renderer.sharedMaterials != null)
			{
				Material[] sharedMaterials = renderer.sharedMaterials;
				foreach (Material material in sharedMaterials)
				{
					if (material != null && !material.IsKeywordEnabled("_HANG_VERTEX_ANIMATION"))
					{
						Debug.LogError("material未开启HangVertexAnimationTag renderer" + renderer.name);
						errorInfo = "material未开启HangVertexAnimationTag renderer:" + renderer.name;
						break;
					}
				}
			}
			SetVector4(renderer, "_AnimationRoot", GetRootPosition());
			SetFloat(renderer, "_HangLocalStrength", hangLocalStrength);
			SetVector4(renderer, "_HangLocalWindDir", hangLocalWindDir);
			SetFloat(renderer, "_HangLocalFrequency", hangLocalFrequency);
		}
		RemoveUnusedRenderer(renderers);
		CacheRootPosition();
		_forceNeedUpdate = false;
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<HangVertexAnimationTag, HangVertexAnimationTagFallbackDriver>(this);
	}

	internal void MonoUpdate()
	{
		if (!Macro._OPEN_MANUALUPDATE)
		{
			ExecuteUpdateTick();
		}
	}

	private void OnUpdate(float dt)
	{
		_ = Macro._OPEN_MANUALUPDATE;
	}

	private void OnDisable()
	{
		_forceNeedUpdate = false;
		_hasLastRootPosition = false;
		RemoveAll();
		if (ManagedIndex != -1)
		{
			WorldManager.GetManualUpdateHost()?.UnregisterManualUpdate(ManagedIndex);
			ManagedIndex = -1;
		}
	}

	private void ExecuteUpdateTick()
	{
		if (_forceNeedUpdate || transform.hasChanged || HasRootPositionChanged())
		{
			Init();
		}
		CacheRootPosition();
		_forceNeedUpdate = false;
		transform.hasChanged = false;
	}

	private void LateUpdate()
	{
		if (HasRootPositionChanged())
		{
			UpdateAnimationRoot();
			CacheRootPosition();
		}
	}

	private void MarkDirty()
	{
		IsNeedUpdate = true;
	}

	private Vector3 GetRootPosition()
	{
		return AnimationRoot.position;
	}

	private bool HasRootPositionChanged()
	{
		if (_hasLastRootPosition)
		{
			return (GetRootPosition() - _lastRootPosition).sqrMagnitude > 0.01f;
		}
		return true;
	}

	private void CacheRootPosition()
	{
		_lastRootPosition = GetRootPosition();
		_hasLastRootPosition = true;
	}

	private void UpdateAnimationRoot()
	{
		Vector3 rootPosition = GetRootPosition();
		foreach (Renderer renderer in renderers)
		{
			if (renderer != null)
			{
				SetVector4(renderer, "_AnimationRoot", rootPosition);
			}
		}
	}

	private static bool ShouldRegisterManualUpdate()
	{
		return Application.isPlaying;
	}

	private static bool UseManualUpdatePath()
	{
		if (Application.isPlaying)
		{
			return Macro._OPEN_MANUALUPDATE;
		}
		return false;
	}

	private void OnTransformParentChanged()
	{
		MarkDirty();
	}

	public void ManualUpdate()
	{
		ExecuteUpdateTick();
	}

	private bool CheckDirty()
	{
		if (!_forceNeedUpdate && !transform.hasChanged)
		{
			return HasRootPositionChanged();
		}
		return true;
	}

	bool IManualUpdate.CheckDirty()
	{
		return CheckDirty();
	}
}
