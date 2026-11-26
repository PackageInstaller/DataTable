using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.World;

public abstract class WorldUnitGroupUnitInfoBase : IClass
{
	private int m_WorldMapId;

	private bool m_IsInstanceCreated;

	private Vector3 m_OriginalPos;

	private Quaternion m_OriginalRot;

	public int WorldMapId => m_WorldMapId;

	public bool IsInstanceCreated => m_IsInstanceCreated;

	public Vector3 OriginalPos => m_OriginalPos;

	public Quaternion OriginalRot => m_OriginalRot;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void Init(int worldMapId)
	{
		m_WorldMapId = worldMapId;
		m_IsInstanceCreated = false;
		m_OriginalPos = Vector3.zero;
		m_OriginalRot = Quaternion.identity;
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, AzurWorld.Instance.CurWorldId);
		if (!(data == null))
		{
			m_OriginalPos = data.Position;
			m_OriginalRot = data.Rotation;
		}
	}

	public void SetInstanceCreated(bool isInstanceCreated)
	{
		m_IsInstanceCreated = isInstanceCreated;
	}

	public bool HasCreateInstance()
	{
		return m_IsInstanceCreated;
	}

	public abstract bool HasCreateUnit();

	public abstract void InformWhenMasterInstanceAllCreated();

	public abstract void InformWhenMasterEntityDestroyed();

	public abstract bool TryGetUnitTransform(out Transform transform);

	public virtual void OnReset()
	{
		m_WorldMapId = 0;
		m_IsInstanceCreated = false;
		m_OriginalPos = Vector3.zero;
		m_OriginalRot = Quaternion.identity;
	}
}
