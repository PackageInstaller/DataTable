using System;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class DormHomeRole<T> : IHomeAOI, IFrameUpdate, IComparable<IHomeAOI> where T : WorldUnit
{
	public T m_WorldUnit;

	private bool m_InEnter;

	private bool m_ExitEnter;

	private bool m_PriorityEnable;

	public int ObjectId { get; set; }

	public Vector3 Position => OnWorldPos();

	public Vector2Int CellPosition { get; set; }

	public bool IsInAOIRange { get; set; }

	public int LastUpdateFrame { get; set; }

	public IAOIHandler AOIHandler { get; set; }

	public float DistanceToPlayer { get; set; }

	public int MaxDistanceAOI { get; set; }

	public EAOILodLevel LodLevel { get; set; }

	public bool IsShowLog => false;

	public EAOIGroupType GroupType => OnGetAOIGroupType();

	public EAOIEntityType EntityType => EAOIEntityType.WanderingNPC;

	public DormHomeRole(T worldUnit)
	{
		m_WorldUnit = worldUnit;
	}

	public virtual EAOIGroupType OnGetAOIGroupType()
	{
		return EAOIGroupType.NPC;
	}

	public void OnInitAOIRange()
	{
		OnSetEntityVisible(visible: false);
	}

	public void OnEnterAOIRange()
	{
		if (!m_InEnter)
		{
			m_InEnter = true;
			m_ExitEnter = false;
			OnSetEntityVisible(visible: true);
		}
	}

	public void OnExitAOIRange()
	{
		if (!m_ExitEnter)
		{
			m_ExitEnter = true;
			m_InEnter = false;
			OnSetEntityVisible(visible: false);
		}
	}

	public void OnCellChanged(Vector2Int oldCell, Vector2Int newCell)
	{
	}

	public void OnLodLevelChanged(EAOILodLevel oldLod, EAOILodLevel newLod)
	{
	}

	public void UpdateFrame(int frameIndex)
	{
	}

	public int CompareTo(IHomeAOI other)
	{
		return DistanceToPlayer.CompareTo(other.DistanceToPlayer);
	}

	private Vector3 OnWorldPos()
	{
		if (m_WorldUnit == null)
		{
			return new Vector3(1000f, 1000f, 1000f);
		}
		return m_WorldUnit.GetCurrentPos();
	}

	private void OnSetEntityVisible(bool visible)
	{
		if (m_WorldUnit != null)
		{
			AzurWorld.visbleMgr.SetWorldUnitVisibleForHomeAoiByWorldUnitUid(visible, m_WorldUnit.id, EEntityHideSource.HomeNineAOI, VisibleManager.EVisibleSetterChannel.View);
		}
	}
}
