using System.Collections.Generic;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Render.Effect;

[ExecuteInEditMode]
public class CrystalMaterialHelper : MonoManualUpdate
{
	[Header("Target")]
	public List<Transform> targetList = new List<Transform>();

	private List<Material> materialList = new List<Material>();

	[Header("Power")]
	[Range(0f, 1f)]
	public float emissionPower1;

	[Range(0f, 1f)]
	public float emissionPower2;

	private int _EmissionPower1 = Shader.PropertyToID("_EmissionPower1");

	private int _EmissionPower2 = Shader.PropertyToID("_EmissionPower2");

	private readonly List<int> _lastTargetIds = new List<int>();

	private float _lastEmissionPower1;

	private float _lastEmissionPower2;

	public override string ClassName => "CrystalMaterialHelper";

	public override bool IsUpdateOnce => false;

	public override int UpdateInterval { get; set; } = 1;

	public override ManualUpdateLodPreset LODPreset => ManualUpdateLodPreset.RenderDefault;

	protected override void OnEnable()
	{
		GetMaterials();
		EnsureNativeFallbackDriver();
		base.OnEnable();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<CrystalMaterialHelper, CrystalMaterialHelperFallbackDriver>(this);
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

	public override void ManualUpdate()
	{
		ExecuteUpdateTick();
	}

	private void ExecuteUpdateTick()
	{
		if (NeedRefreshMaterialList())
		{
			GetMaterials();
		}
		SetMaterialProperty();
		ClearDirty();
		SyncSnapshot();
	}

	protected override bool CheckDirty()
	{
		if (!Mathf.Approximately(_lastEmissionPower1, emissionPower1) || !Mathf.Approximately(_lastEmissionPower2, emissionPower2))
		{
			return true;
		}
		if (materialList.Count == 0 && targetList.Count > 0)
		{
			return true;
		}
		if (NeedRefreshMaterialList())
		{
			return true;
		}
		return false;
	}

	private bool NeedRefreshMaterialList()
	{
		if (targetList.Count != _lastTargetIds.Count)
		{
			return true;
		}
		for (int i = 0; i < targetList.Count; i++)
		{
			Transform transform = targetList.get_Item(i);
			int num = ((transform != null) ? transform.GetInstanceID() : 0);
			if (_lastTargetIds.get_Item(i) != num)
			{
				return true;
			}
		}
		return false;
	}

	private void SyncSnapshot()
	{
		_lastEmissionPower1 = emissionPower1;
		_lastEmissionPower2 = emissionPower2;
		_lastTargetIds.Clear();
		for (int i = 0; i < targetList.Count; i++)
		{
			Transform transform = targetList.get_Item(i);
			_lastTargetIds.Add((transform != null) ? transform.GetInstanceID() : 0);
		}
	}

	private void GetMaterials()
	{
		materialList.Clear();
		foreach (Transform target in targetList)
		{
			if (!(target == null))
			{
				Material[] sharedMaterials = target.GetComponent<MeshRenderer>().sharedMaterials;
				foreach (Material item in sharedMaterials)
				{
					materialList.Add(item);
				}
			}
		}
	}

	private void SetMaterialProperty()
	{
		foreach (Material material in materialList)
		{
			material?.SetFloat(_EmissionPower1, emissionPower1);
			material?.SetFloat(_EmissionPower2, emissionPower2);
		}
	}
}
