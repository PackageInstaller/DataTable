using System.Collections.Generic;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Gameplay.Modules.BigWorld;
using Lens.RenderPipeline;

namespace UnityEngine.Rendering.Azur;

[ExecuteInEditMode]
public class CustomLayerCloudHub : MonoManualUpdate
{
	[Range(0f, 1f)]
	public float PositionCalibrationBias = 0.1f;

	public Renderer[] renderers;

	public Transform layerRoot;

	private readonly int _MainTex_ST = Shader.PropertyToID("_MainTex_ST");

	private readonly int _CameraDontClip = Shader.PropertyToID("_CameraDontClip");

	private MaterialPropertyBlock propBlocks;

	private Material[] _materials;

	private readonly List<Vector4> _lastTilingOffsets = new List<Vector4>();

	private readonly List<bool> _lastOffsetValid = new List<bool>();

	private float _lastPositionCalibrationBias;

	public override string ClassName => "CustomLayerCloudHub";

	public override int UpdateInterval { get; set; } = 1;

	public override bool ForceUpdateEveryFrame => false;

	public override ManualUpdateLodPreset LODPreset => ManualUpdateLodPreset.RenderDefault;

	public Material GetMaterial(int index)
	{
		Material[] materials = _materials;
		if (materials == null)
		{
			return null;
		}
		return materials[index];
	}

	protected override void OnEnable()
	{
		if (!Application.isPlaying)
		{
			renderers = GetComponentsInChildren<Renderer>();
			layerRoot = transform;
		}
		propBlocks = new MaterialPropertyBlock();
		if (renderers != null)
		{
			_ = Vector3.zero;
			if (Camera.main != null)
			{
				Camera main = Camera.main;
				_ = main.transform.position;
				_ = main.farClipPlane;
				_ = PositionCalibrationBias;
			}
			_materials = new Material[renderers.Length];
			for (int i = 0; i < renderers.Length; i++)
			{
				Renderer renderer = renderers[i];
				if (!(renderer == null))
				{
					_materials[i] = new Material(renderer.sharedMaterial);
					_materials[i].SetInt(_CameraDontClip, 1);
				}
			}
		}
		EnsureNativeFallbackDriver();
		base.OnEnable();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		if (_materials == null)
		{
			return;
		}
		Material[] materials = _materials;
		foreach (Material material in materials)
		{
			if (material != null)
			{
				Object.DestroyImmediate(material);
			}
		}
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<CustomLayerCloudHub, CustomLayerCloudHubFallbackDriver>(this);
	}

	public void MonoUpdate()
	{
		if (!Application.isPlaying || !Macro._OPEN_MANUALUPDATE)
		{
			ExecuteUpdateTick(Time.deltaTime);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		_ = Macro._OPEN_MANUALUPDATE;
	}

	public override void ManualUpdate()
	{
		ExecuteUpdateTick(Time.deltaTime);
	}

	private void ExecuteUpdateTick(float deltaTime)
	{
		InternalUpdate(deltaTime);
		SyncSnapshot();
	}

	protected override bool CheckDirty()
	{
		if (!Mathf.Approximately(PositionCalibrationBias, _lastPositionCalibrationBias))
		{
			return true;
		}
		if (renderers == null)
		{
			return _lastTilingOffsets.Count != 0;
		}
		if (renderers.Length != _lastTilingOffsets.Count)
		{
			return true;
		}
		for (int i = 0; i < renderers.Length; i++)
		{
			bool flag = TryGetCurrentOffset(i, out var offset);
			if (_lastOffsetValid.get_Item(i) != flag)
			{
				return true;
			}
			if (flag && _lastTilingOffsets.get_Item(i) != offset)
			{
				return true;
			}
		}
		return false;
	}

	private void SyncSnapshot()
	{
		_lastPositionCalibrationBias = PositionCalibrationBias;
		_lastTilingOffsets.Clear();
		_lastOffsetValid.Clear();
		if (renderers != null)
		{
			for (int i = 0; i < renderers.Length; i++)
			{
				bool item = TryGetCurrentOffset(i, out var offset);
				_lastOffsetValid.Add(item);
				_lastTilingOffsets.Add(offset);
			}
		}
	}

	private bool TryGetCurrentOffset(int index, out Vector4 offset)
	{
		offset = default;
		if (renderers == null || index < 0 || index >= renderers.Length)
		{
			return false;
		}
		Renderer renderer = renderers[index];
		if (renderer == null)
		{
			return false;
		}
		if (!renderer.gameObject.TryGetComponent<MatsUVProperty>(out var component))
		{
			return false;
		}
		if (component.tillingOffsets == null || component.tillingOffsets.Count <= 0)
		{
			return false;
		}
		offset = component.tillingOffsets.get_Item(0);
		return true;
	}

	private void OnTransformChildrenChanged()
	{
		MarkDirty();
	}

	private void InternalUpdate(float deltaTime)
	{
		if (renderers == null)
		{
			return;
		}
		for (int i = 0; i < renderers.Length; i++)
		{
			Renderer renderer = renderers[i];
			if (renderer != null && renderer.gameObject.TryGetComponent<MatsUVProperty>(out var component))
			{
				component.enabled = false;
				if (component.tillingOffsets.Count > 0)
				{
					renderer.AZGetPropertyBlock("CustomLayerCloudHub", propBlocks);
					propBlocks.SetVector(_MainTex_ST, component.tillingOffsets.get_Item(0));
					renderer.AZSetPropertyBlock("CustomLayerCloudHub", propBlocks);
				}
			}
		}
	}
}
