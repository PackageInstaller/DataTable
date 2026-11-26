using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public struct EntityWrap : IEquatable<EntityWrap>
{
	private int m_entityID;

	public int tag;

	public bool isMain;

	public ulong unitId;

	public EntityHandle entity
	{
		get
		{
			if (Application.isPlaying)
			{
				if (isMain)
				{
					return EntityManager.ControllingEntity;
				}
				return EntityManager.GetEntity(m_entityID);
			}
			return null;
		}
		set
		{
			isMain = false;
			if (value == null)
			{
				m_entityID = -1;
			}
			else
			{
				m_entityID = value.entity.data.entityId;
			}
		}
	}

	public bool Equals(EntityWrap other)
	{
		if (m_entityID == other.m_entityID && tag == other.tag && isMain == other.isMain)
		{
			return unitId == other.unitId;
		}
		return false;
	}

	public override bool Equals(object other)
	{
		if (other is EntityWrap other2)
		{
			return Equals(other2);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(m_entityID, tag, isMain, unitId);
	}

	public static bool operator ==(EntityWrap lhs, EntityWrap rhs)
	{
		return lhs.Equals(rhs);
	}

	public static bool operator !=(EntityWrap lhs, EntityWrap rhs)
	{
		return !lhs.Equals(rhs);
	}
}
