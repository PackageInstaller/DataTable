using System.Collections.Generic;
using Lens.Framework.Extension;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lens.RenderPipeline.PrefabBrush;

[ExecuteAlways]
[ControlExecuteInEditor]
public class PrefabBrush : MonoBehaviour
{
	[HideInInspector]
	public PrefabBrushPresets data;

	[HideInInspector]
	public bool usingOffset;

	[HideInInspector]
	public Vector3 offset;

	[Header("Settings")]
	public bool onEdited = true;

	public bool drawGizmos;

	public bool limitInScene = true;

	public bool applyAllScene = true;

	private List<Unit> selectedUnits = new List<Unit>();

	public HashSet<IObjects> objectsSet = new HashSet<IObjects>();

	private Dictionary<Unit, PrefabBrushGroup> groupMap;

	private static readonly ProfilerMarker LateUpdateMarker = new ProfilerMarker("PrefabBrush.LateUpdate");

	private static readonly ProfilerMarker LateUpdateDisableCheckMarker = new ProfilerMarker("PrefabBrush.LateUpdate.IsDisableExecute");

	private static readonly ProfilerMarker TickMarker = new ProfilerMarker("PrefabBrush.Tick");

	private static readonly ProfilerMarker TickGroupUpdateMarker = new ProfilerMarker("PrefabBrush.Tick.GroupUpdate");

	public Dictionary<Vector2Int, PatchData> patchDataMap;

	public List<Unit> SelectedUnits => selectedUnits;

	public Unit FirstSelectedUnit
	{
		get
		{
			if (selectedUnits.Count == 0)
			{
				return null;
			}
			return selectedUnits.get_Item(0);
		}
	}

	public bool Actived
	{
		get
		{
			if ((bool)data && data.units != null)
			{
				return data.units.Length != 0;
			}
			return false;
		}
	}

	public void OnEnable()
	{
		patchDataMap = new Dictionary<Vector2Int, PatchData>();
		if (groupMap != null)
		{
			OnDisable();
		}
		groupMap = new Dictionary<Unit, PrefabBrushGroup>();
		if (data?.units == null)
		{
			return;
		}
		Unit[] units = data.units;
		foreach (Unit unit in units)
		{
			if (!(unit?.prefab == null))
			{
				FlushRenderer(unit);
			}
		}
	}

	protected void OnDisable()
	{
		if (groupMap == null)
		{
			return;
		}
		foreach (KeyValuePair<Unit, PrefabBrushGroup> item in groupMap)
		{
			item.Value.Dispose();
		}
		groupMap = null;
	}

	protected void LateUpdate()
	{
		using (LateUpdateMarker.Auto())
		{
			using (LateUpdateDisableCheckMarker.Auto())
			{
				if (this.IsDisableExecute())
				{
					return;
				}
			}
			Tick();
		}
	}

	protected void OnDrawGizmosSelected()
	{
		if (drawGizmos)
		{
			Scene activeScene = SceneManager.GetActiveScene();
			Vector3 size = Const.GRID_SIZE * Vector3.one;
			Vector3 center = PrefabBrushUtility.GetSceneOrigin(activeScene) + new Vector3(size.x, 0f, size.z) * 0.5f;
			Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
			Gizmos.DrawCube(center, size);
		}
	}

	public void Tick()
	{
		using (TickMarker.Auto())
		{
			if (groupMap == null)
			{
				return;
			}
			foreach (KeyValuePair<Unit, PrefabBrushGroup> item in groupMap)
			{
				using (TickGroupUpdateMarker.Auto())
				{
					item.Value.Update();
				}
			}
		}
	}

	public void ClearNullUnits()
	{
		if (!Actived)
		{
			return;
		}
		List<Unit> list = new List<Unit>();
		for (int i = 0; i < data.units.Length; i++)
		{
			if ((bool)data.units[i].prefab)
			{
				list.Add(data.units[i]);
			}
		}
		data.units = list.ToArray();
	}

	public void InitSelected()
	{
		selectedUnits.Clear();
		if (!Actived)
		{
			return;
		}
		for (int i = 0; i < data.units.Length; i++)
		{
			if (data.units[i].tick)
			{
				selectedUnits.Add(data.units[i]);
			}
		}
		if (selectedUnits.Count == 0 && data.units.Length != 0)
		{
			Select(0);
		}
	}

	public void ClearSelected()
	{
		if (Actived)
		{
			for (int i = 0; i < data.units.Length; i++)
			{
				data.units[i].tick = false;
			}
			objectsSet.Clear();
			selectedUnits.Clear();
		}
	}

	public void Select(int index)
	{
	}

	public void UnSelect(int index)
	{
	}

	public Unit GetRandomSelected()
	{
		if (selectedUnits.Count == 0)
		{
			return null;
		}
		return selectedUnits.get_Item(Random.Range(0, selectedUnits.Count));
	}

	public void FlushRenderer(Unit unit)
	{
		if (!unit.packed)
		{
			return;
		}
		MakeGroup(unit);
		foreach (KeyValuePair<Vector2Int, PatchData> item in patchDataMap)
		{
			foreach (PatchGroup group in item.Value.groups)
			{
				if (group.prefab == unit.prefab)
				{
					group.usingOffset = unit.usingOffset;
					if (unit.usingOffset)
					{
						group.offset = unit.offset;
					}
					groupMap.get_Item(unit).Append(item.Key, group);
				}
			}
		}
	}

	public void RemovePatchGroup(GameObject prefab)
	{
		foreach (KeyValuePair<Vector2Int, PatchData> item in patchDataMap)
		{
			List<PatchGroup> groups = item.Value.groups;
			for (int num = groups.Count - 1; num >= 0; num--)
			{
				if (groups.get_Item(num).prefab == prefab)
				{
					groups.RemoveAt(num);
				}
			}
		}
	}

	private void MakeGroup(Unit unit)
	{
		if (!groupMap.ContainsKey(unit))
		{
			PrefabBrushGroup value = new PrefabBrushGroup(unit.prefab);
			groupMap.Add(unit, value);
		}
	}

	public void UseOffset()
	{
		Unit[] units = data.units;
		foreach (Unit unit in units)
		{
			unit.usingOffset = true;
			unit.offset = offset;
			FlushRenderer(unit);
		}
	}

	public void UnuseOffset()
	{
		Unit[] units = data.units;
		foreach (Unit unit in units)
		{
			unit.usingOffset = false;
			FlushRenderer(unit);
		}
	}
}
