using System.Collections.Generic;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

[ExecuteAlways]
public class ParticleFadeController : MonoManualUpdate
{
	public enum SomeEnum
	{
		OneDirMode,
		MultiDirMode
	}

	public Camera mainCamera;

	public float sphereRadius;

	public float updateInterval = 0.1f;

	public bool showDebugLines = true;

	public bool lastUpdate;

	public bool useSharedMaterial = true;

	public SomeEnum DirMode;

	[Header("Original Object")]
	public GameObject objectRenderer;

	public float minDistance;

	public float maxDistance = 20f;

	public Vector4 CameraDistance = new Vector4(0f, 20f, 40f, 60f);

	[Header("Debug Info")]
	[SerializeField]
	private float currentDistance;

	private Vector3 cameraPosition;

	private Vector3 objectPosition;

	[Header("相机远离特效时，特效渐隐  ")]
	public float originalAlphaIntensities = 1f;

	public List<ParticleSystem> particles = new List<ParticleSystem>();

	[Header("相机靠近特效时，特效渐隐")]
	public float originalAlphaIntensities01 = 1f;

	public List<ParticleSystem> particles01 = new List<ParticleSystem>();

	private float lastUpdateTime;

	private MaterialPropertyBlock props;

	private Vector3 _lastCameraPosition;

	private Vector3 _lastObjectPosition;

	private Vector4 _lastCameraDistance;

	private bool _lastShowDebugLines;

	private bool _lastUseSharedMaterial;

	private float _lastMinDistance;

	private float _lastMaxDistance;

	private float _lastSphereRadius;

	private int _lastDirMode;

	private float _lastUpdateInterval;

	private float lastFadeValue = -1f;

	private bool lastRenderState = true;

	private int DisValue => (int)DirMode;

	public override string ClassName => "ParticleFadeController";

	public override bool IsUpdateOnce => false;

	public override int UpdateInterval { get; set; } = 1;

	public override ManualUpdateLodPreset LODPreset
	{
		get
		{
			if (showDebugLines)
			{
				return ManualUpdateLodPreset.None;
			}
			return ManualUpdateLodPreset.EffectDefault;
		}
	}

	protected override void OnEnable()
	{
		objectRenderer = GetComponent<GameObject>();
		if (objectRenderer == null)
		{
			objectRenderer = gameObject;
		}
		if (mainCamera == null)
		{
			mainCamera = Camera.main;
		}
		lastUpdateTime = Time.time;
		props = new MaterialPropertyBlock();
		EnsureNativeFallbackDriver();
		base.OnEnable();
		ApplyInitialFade();
	}

	private void ApplyInitialFade()
	{
		if (props != null)
		{
			if (mainCamera == null || objectRenderer == null)
			{
				ParticleMaterialsSetValue(particles, 0f);
				ParticleMaterialsSetValue(particles01, 0f);
			}
			else
			{
				UpdateMaterialParameters();
			}
		}
	}

	protected override void OnDisable()
	{
		SetProps();
		base.OnDisable();
	}

	private void OnDestroy()
	{
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<ParticleFadeController, ParticleFadeControllerFallbackDriver>(this);
	}

	internal void MonoUpdate()
	{
		if (!Application.isPlaying || !Macro._OPEN_MANUALUPDATE)
		{
			ExecuteUpdateTick();
		}
	}

	public override void ManualUpdate()
	{
		ExecuteUpdateTick();
	}

	private void ExecuteUpdateTick()
	{
		if (mainCamera == null || objectRenderer == null)
		{
			return;
		}
		if (lastUpdate)
		{
			if (Time.time - lastUpdateTime >= updateInterval)
			{
				UpdateMaterialParameters();
				lastUpdateTime = Time.time;
			}
		}
		else
		{
			UpdateMaterialParameters();
		}
		if (showDebugLines)
		{
			DrawDebugLines();
		}
		ClearDirty();
		SyncSnapshot();
	}

	protected override bool CheckDirty()
	{
		if (!lastUpdate)
		{
			return true;
		}
		if (showDebugLines)
		{
			return true;
		}
		if (Time.time - lastUpdateTime < updateInterval)
		{
			return false;
		}
		if (mainCamera == null || objectRenderer == null)
		{
			return true;
		}
		Transform transform = mainCamera.transform;
		Transform transform2 = objectRenderer.transform;
		if (transform.hasChanged || transform2.hasChanged)
		{
			return true;
		}
		if (!(_lastCameraPosition != transform.position) && !(_lastObjectPosition != transform2.position) && !(_lastCameraDistance != CameraDistance) && _lastShowDebugLines == showDebugLines && _lastUseSharedMaterial == useSharedMaterial && Mathf.Approximately(_lastMinDistance, minDistance) && Mathf.Approximately(_lastMaxDistance, maxDistance) && Mathf.Approximately(_lastSphereRadius, sphereRadius) && _lastDirMode == DisValue)
		{
			return !Mathf.Approximately(_lastUpdateInterval, updateInterval);
		}
		return true;
	}

	private void SyncSnapshot()
	{
		_lastShowDebugLines = showDebugLines;
		_lastUseSharedMaterial = useSharedMaterial;
		_lastMinDistance = minDistance;
		_lastMaxDistance = maxDistance;
		_lastSphereRadius = sphereRadius;
		_lastDirMode = DisValue;
		_lastUpdateInterval = updateInterval;
		_lastCameraDistance = CameraDistance;
		if (mainCamera != null)
		{
			_lastCameraPosition = mainCamera.transform.position;
			mainCamera.transform.hasChanged = false;
		}
		if (objectRenderer != null)
		{
			_lastObjectPosition = objectRenderer.transform.position;
			objectRenderer.transform.hasChanged = false;
		}
	}

	private void OnTransformParentChanged()
	{
		MarkDirty();
	}

	private void UpdateMaterialParameters()
	{
		float num = 0f;
		_ = CameraDistance;
		float y = CameraDistance.y;
		float z = CameraDistance.z;
		float w = CameraDistance.w;
		float value = 0f;
		float value2 = 0f;
		switch (DisValue)
		{
		case 0:
			num = CalculateDistanceToEdge();
			value = Mathf.Clamp01(Mathf.InverseLerp(maxDistance, minDistance, num));
			value2 = Mathf.Clamp01(Mathf.InverseLerp(minDistance, maxDistance, num));
			break;
		case 1:
			num = CalculateDistanceToCamera();
			if (num > z && num <= w)
			{
				value = Mathf.InverseLerp(w, z, num);
			}
			else if (num > y && num <= z)
			{
				value = Mathf.InverseLerp(y, z, num);
			}
			break;
		}
		if (num > z && num <= w)
		{
			value = Mathf.InverseLerp(w, z, num);
		}
		else if (num > y && num <= z)
		{
			value = Mathf.InverseLerp(y, z, num);
		}
		ParticleMaterialsSetValue(particles, value);
		ParticleMaterialsSetValue(particles01, value2);
	}

	private void SetProps()
	{
		ParticleMaterialsSetValue(particles, 1f);
		ParticleMaterialsSetValue(particles01, 1f);
	}

	private void ParticleMaterialsSetValue(List<ParticleSystem> ps, float value)
	{
		foreach (ParticleSystem p in ps)
		{
			if (p == null)
			{
				break;
			}
			ParticleSystemRenderer component = p.GetComponent<ParticleSystemRenderer>();
			if (component == null)
			{
				break;
			}
			component.AZGetPropertyBlock("ParticleFadeController", props);
			EffectUtility.SetFXFadeControl(props, value);
			component.AZSetPropertyBlock("ParticleFadeController", props);
		}
	}

	private float CalculateDistanceToCamera()
	{
		if (mainCamera == null || objectRenderer == null)
		{
			return float.MaxValue;
		}
		float num = Vector3.Distance(mainCamera.transform.position, objectRenderer.transform.position);
		return Mathf.Max(0f, num - sphereRadius);
	}

	private float CalculateDistanceToEdge()
	{
		if (mainCamera == null || objectRenderer == null)
		{
			return float.MaxValue;
		}
		Vector3 position = objectRenderer.transform.position;
		float num = Vector3.Distance(mainCamera.transform.position, position);
		return Mathf.Max(0f, num - sphereRadius);
	}

	private void DrawDebugLines()
	{
		if (!(mainCamera == null) && !(objectRenderer == null))
		{
			Vector3 position = transform.position;
			Vector3 position2 = mainCamera.transform.position;
			Vector3 end = position + (position2 - position).normalized * sphereRadius;
			Debug.DrawLine(position2, end, Color.green);
			Debug.DrawLine(position, end, Color.red);
		}
	}
}
