using System.Collections.Generic;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Framework.Extension;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

[ExecuteInEditMode]
[ControlExecuteInEditor]
public class LineRendererHelper : MonoManualUpdate
{
	[Header("Curve Ctrl")]
	public List<Transform> ctrlPoints = new List<Transform>();

	public bool close;

	public bool realtimeUpdate;

	[Header("Line Renderer")]
	public LineRenderer line;

	public Material material;

	public float segment = 10f;

	public float widthMulti = 1f;

	[Header("Ray")]
	public bool useAsRay;

	public float rayDistance = 2000f;

	public bool useHit;

	public LayerMask hitColLayer = 1;

	public float alphaTransStartDis = -1f;

	[Header("Debug")]
	public bool debug;

	public float debugSphereRadius = 0.1f;

	private Color debugColor = Color.white;

	private readonly List<Vector3> ctrlPos = new List<Vector3>(64);

	private List<Vector3> pos = new List<Vector3>(64);

	private Vector3 rayEnd;

	private bool _rayDirty = true;

	private Vector3 _lastRayPos;

	private Vector3 _lastRayFwd;

	private float _lastRayDistance;

	private float _lastRaySegment;

	private bool _lastUseHit;

	private int _lastHitLayerValue;

	private float _lastAlphaTransStartDis;

	private Gradient _cachedGradient;

	private readonly GradientAlphaKey[] _alphaKeys2 = new GradientAlphaKey[2];

	public override string ClassName => "LineRendererHelper";

	public override bool IsUpdateOnce => false;

	public override int UpdateInterval { get; set; } = 1;

	public override ManualUpdateLodPreset LODPreset => ManualUpdateLodPreset.EffectDefault;

	public override void ManualUpdate()
	{
		UpdateLogic();
		ClearDirty();
	}

	protected override void OnEnable()
	{
		if (line == null)
		{
			TryGetComponent<LineRenderer>(out line);
		}
		if (material == null)
		{
			material = line?.sharedMaterial;
		}
		MarkRayDirty();
		UpdateLogic();
		UpdateEveryFrame();
		EnsureNativeFallbackDriver();
		base.OnEnable();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
	}

	protected override bool CheckDirty()
	{
		if (realtimeUpdate)
		{
			return true;
		}
		if (!useAsRay)
		{
			return false;
		}
		if (_rayDirty)
		{
			return true;
		}
		Transform transform = base.transform;
		if (!(transform.position != _lastRayPos))
		{
			return transform.forward != _lastRayFwd;
		}
		return true;
	}

	private void MarkRayDirty()
	{
		_rayDirty = true;
	}

	public void UpdateLogic()
	{
		if (useAsRay)
		{
			SetUpRay_DirtyOptimized();
		}
		else
		{
			_ = realtimeUpdate;
		}
		transform.hasChanged = false;
	}

	public void UpdateEveryFrame()
	{
		if (line == null)
		{
			return;
		}
		line.widthMultiplier = widthMulti;
		if (useAsRay)
		{
			Transform transform = base.transform;
			Vector3 position = transform.position;
			Vector3 forward = transform.forward;
			int num = Mathf.CeilToInt((rayEnd - position).magnitude / segment);
			int num2 = num + 1;
			pos.Clear();
			if (pos.Capacity < num2)
			{
				pos.Capacity = num2;
			}
			for (int i = 0; i < num; i++)
			{
				pos.Add(position + forward * ((float)i * segment));
			}
			pos.Add(rayEnd);
			line.positionCount = pos.Count;
			line.SetPositions(NoAllocHelpersUtility.ExtractArrayFromListT(pos));
		}
		else if (realtimeUpdate && ctrlPoints.Count >= 2 && !(segment < (float)(ctrlPoints.Count - 1)))
		{
			int count = ctrlPoints.Count;
			ctrlPos.Clear();
			if (ctrlPos.Capacity < count)
			{
				ctrlPos.Capacity = count;
			}
			List<Transform> list = ctrlPoints;
			for (int j = 0; j < count; j++)
			{
				ctrlPos.Add(list.get_Item(j).position);
			}
			int divCount = Mathf.CeilToInt(segment / (float)(count - 1));
			pos.Clear();
			SplineObjectsDrawerUtility.Bake(ctrlPos, ref pos, divCount, close);
			line.positionCount = pos.Count;
			line.SetPositions(NoAllocHelpersUtility.ExtractArrayFromListT(pos));
		}
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<LineRendererHelper, LineRendererHelperFallbackDriver>(this);
	}

	internal void MonoUpdate()
	{
		if (!this.IsDisableExecute() && (!Application.isPlaying || !Macro._OPEN_MANUALUPDATE))
		{
			UpdateLogic();
		}
	}

	private void LateUpdate()
	{
		if (!this.IsDisableExecute())
		{
			UpdateEveryFrame();
		}
	}

	private void SetUpRay_DirtyOptimized()
	{
		if (line == null)
		{
			return;
		}
		Transform transform = base.transform;
		Vector3 position = transform.position;
		Vector3 forward = transform.forward;
		int value = hitColLayer.value;
		if (!_rayDirty && !(position != _lastRayPos) && !(forward != _lastRayFwd) && Mathf.Approximately(rayDistance, _lastRayDistance) && Mathf.Approximately(segment, _lastRaySegment) && useHit == _lastUseHit && value == _lastHitLayerValue && Mathf.Approximately(alphaTransStartDis, _lastAlphaTransStartDis))
		{
			return;
		}
		_rayDirty = false;
		_lastRayPos = position;
		_lastRayFwd = forward;
		_lastRayDistance = rayDistance;
		_lastRaySegment = segment;
		_lastUseHit = useHit;
		_lastHitLayerValue = value;
		_lastAlphaTransStartDis = alphaTransStartDis;
		rayEnd = position + forward * rayDistance;
		if (useHit && Physics.Raycast(position, forward, out var hitInfo, rayDistance, hitColLayer) && hitInfo.collider != null)
		{
			rayEnd = hitInfo.point;
		}
		float magnitude = (rayEnd - position).magnitude;
		if (alphaTransStartDis >= 0f)
		{
			if (_cachedGradient == null)
			{
				_cachedGradient = new Gradient();
			}
			_alphaKeys2[0].alpha = 0f;
			_alphaKeys2[0].time = 0f;
			_alphaKeys2[1].alpha = 1f;
			_alphaKeys2[1].time = ((magnitude > 0.0001f) ? (alphaTransStartDis / magnitude) : 0f);
			_cachedGradient.SetKeys(line.colorGradient.colorKeys, _alphaKeys2);
			line.colorGradient = _cachedGradient;
		}
		debugColor = Color.white;
	}

	private void SetUpLinePos()
	{
		if (!Application.isPlaying)
		{
			ctrlPoints.Clear();
			Transform[] componentsInChildren = gameObject.GetComponentsInChildren<Transform>();
			int i = 1;
			for (int num = componentsInChildren.Length; i < num; i++)
			{
				ctrlPoints.Add(componentsInChildren[i]);
			}
		}
		segment = Mathf.CeilToInt(segment);
		if (line == null || ctrlPoints.Count < 2 || segment < (float)(ctrlPoints.Count - 1))
		{
			debugColor = Color.red;
			return;
		}
		int count = ctrlPoints.Count;
		ctrlPos.Clear();
		if (ctrlPos.Capacity < count)
		{
			ctrlPos.Capacity = count;
		}
		List<Transform> list = ctrlPoints;
		for (int j = 0; j < count; j++)
		{
			ctrlPos.Add(list.get_Item(j).position);
		}
		int divCount = Mathf.CeilToInt(segment / (float)(count - 1));
		pos.Clear();
		SplineObjectsDrawerUtility.Bake(ctrlPos, ref pos, divCount, close);
		debugColor = Color.white;
	}

	private void OnTransformParentChanged()
	{
		MarkRayDirty();
		MarkDirty();
	}

	private void OnTransformChildrenChanged()
	{
		MarkRayDirty();
		MarkDirty();
	}

	private void OnDrawGizmos()
	{
		if (!debug)
		{
			return;
		}
		Gizmos.color = debugColor;
		if (useAsRay)
		{
			for (int i = 0; i < pos.Count - 1; i++)
			{
				if (i == 0)
				{
					Gizmos.DrawSphere(pos.get_Item(i), debugSphereRadius);
				}
				Gizmos.DrawLine(pos.get_Item(i), pos.get_Item(i + 1));
			}
		}
		else
		{
			for (int j = 0; j < ctrlPos.Count; j++)
			{
				Gizmos.DrawSphere(ctrlPos.get_Item(j), debugSphereRadius);
			}
			for (int k = 0; k < pos.Count - 1; k++)
			{
				Gizmos.DrawLine(pos.get_Item(k), pos.get_Item(k + 1));
			}
		}
	}
}
