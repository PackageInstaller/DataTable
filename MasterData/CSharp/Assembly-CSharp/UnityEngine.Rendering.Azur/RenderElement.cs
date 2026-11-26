using System;
using System.Text;
using Azur.Gameplay.Log;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld;

namespace UnityEngine.Rendering.Azur;

[ExecuteInEditMode]
[ControlExecuteInEditor]
public abstract class RenderElement : MonoManualUpdate
{
	public EWeatherGroup groupType;

	public int useRaycastFading;

	public LayerMask raycastMask;

	public float raycastEnd;

	public Renderer elementRenderer;

	public Mesh elementMesh;

	public int layer;

	public MaterialPropertyBlock propertyBlock;

	[NonSerialized]
	public float elementFadeValue = 1f;

	public Material elementMaterial;

	public float extraIntensity;

	[Range(0f, 1f)]
	public float borderThickness;

	[Range(0f, 1f)]
	public float borderRange;

	private Vector3 _lastPosition;

	private int _lastUseRaycastFading;

	private int _lastRaycastMaskValue;

	private float _lastRaycastEnd;

	public override string ClassName => "RenderElement";

	public override bool IsUpdateOnce { get; set; }

	public override int UpdateInterval { get; set; } = 1;

	public override ManualUpdateLodPreset LODPreset => ManualUpdateLodPreset.RenderDefault;

	protected override void OnEnable()
	{
		if (elementRenderer == null)
		{
			elementRenderer = gameObject.GetComponent<Renderer>();
		}
		if (elementRenderer == null)
		{
			MJLog.LogError("RenderElement物体缺少Renderer组件!! {0}", GetGameObjectPath(gameObject));
		}
		if (elementMesh == null && gameObject.GetComponent<MeshFilter>() != null)
		{
			elementMesh = gameObject.GetComponent<MeshFilter>().sharedMesh;
		}
		elementMaterial = elementRenderer.sharedMaterial;
		if (propertyBlock == null)
		{
			propertyBlock = new MaterialPropertyBlock();
		}
		EnsureNativeFallbackDriver();
		base.OnEnable();
	}

	private static string GetGameObjectPath(GameObject obj)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append('/');
		stringBuilder.Append(obj.name);
		while (obj.transform.parent != null)
		{
			obj = obj.transform.parent.gameObject;
			stringBuilder.Insert(0, obj.name);
			stringBuilder.Insert(0, '/');
		}
		return stringBuilder.ToString();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
	}

	protected virtual void OnDestroy()
	{
	}

	protected virtual void OnTransformParentChanged()
	{
		MarkDirty();
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<RenderElement, RenderElementFallbackDriver>(this);
	}

	protected internal virtual void MonoUpdate()
	{
		if (!this.IsDisableExecute() && (!Application.isPlaying || !Macro._OPEN_MANUALUPDATE))
		{
			ExecuteUpdateTick();
		}
	}

	protected virtual void OnUpdate(float dt)
	{
		_ = Macro._OPEN_MANUALUPDATE;
	}

	public override void ManualUpdate()
	{
		if (!this.IsDisableExecute())
		{
			ExecuteUpdateTick();
		}
	}

	private void ExecuteUpdateTick()
	{
		InternalUpdateTick();
		ClearDirty();
		SyncDirtySnapshot();
	}

	protected override bool CheckDirty()
	{
		if (transform.hasChanged)
		{
			return true;
		}
		if (useRaycastFading != _lastUseRaycastFading || raycastMask.value != _lastRaycastMaskValue || !Mathf.Approximately(raycastEnd, _lastRaycastEnd))
		{
			return true;
		}
		if (useRaycastFading <= 0)
		{
			return !Mathf.Approximately(elementFadeValue, 1f);
		}
		return false;
	}

	protected virtual void SyncDirtySnapshot()
	{
		_lastPosition = transform.position;
		_lastUseRaycastFading = useRaycastFading;
		_lastRaycastMaskValue = raycastMask.value;
		_lastRaycastEnd = raycastEnd;
		transform.hasChanged = false;
	}

	protected virtual void InternalUpdateTick()
	{
		if (useRaycastFading > 0)
		{
			float racastFading = GetRacastFading();
			elementFadeValue = racastFading;
		}
		else
		{
			elementFadeValue = 1f;
		}
	}

	private void OnDrawGizmosSelected()
	{
		DrawGizmos(selected: true);
	}

	private void OnDrawGizmos()
	{
		DrawGizmos(selected: false);
	}

	private void DrawGizmos(bool selected)
	{
		Color color = new Color(0f, 0f, 0f, 0.1f);
		if (selected)
		{
			color = new Color(0f, 0f, 0f, 1f);
		}
		Gizmos.color = color;
		if (selected && useRaycastFading > 0)
		{
			Gizmos.DrawLine(transform.position, new Vector3(transform.position.x, transform.position.y - raycastEnd, transform.position.z));
		}
		Bounds bounds;
		if (elementMesh != null)
		{
			bounds = elementMesh.bounds;
			Gizmos.matrix = transform.localToWorldMatrix;
		}
		else
		{
			bounds = elementRenderer.bounds;
		}
		Gizmos.DrawWireCube(bounds.center, bounds.size);
	}

	private float GetRacastFading()
	{
		if (Physics.Raycast(transform.position + new Vector3(0f, 0.05f, 0f), -Vector3.up, out var hitInfo, float.PositiveInfinity, raycastMask))
		{
			return 1f - Mathf.Clamp01(hitInfo.distance / raycastEnd);
		}
		return 0f;
	}
}
