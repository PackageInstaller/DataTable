using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public class PlayerMapInfo
{
	private Vector3 m_PlayerPosition;

	private Vector3 m_PlayerMountPosition;

	private Vector3 m_PlayerPetPosition;

	private Quaternion m_PlayerPetRotation;

	private bool m_HasPetTransform;

	private float m_Angle;

	private EPlayerStatus m_PlayerState;

	private ulong m_MountId;

	private WorldMapPlayerMountStatusType m_MountState;

	private List<ulong> m_HeroGuids;

	private List<ulong> m_Pets;

	private List<uint> m_PetConfigIds;

	public bool isEmpty { get; private set; } = true;

	public void Populate(WorldMapPlayer basicInfo)
	{
		if (basicInfo == null)
		{
			return;
		}
		if (basicInfo.ShouldSerializeMount())
		{
			m_MountId = basicInfo.mount;
		}
		else
		{
			_ = m_MountId;
			_ = 0;
			m_MountId = 0uL;
		}
		if (basicInfo.ShouldSerializeMountStatus())
		{
			m_MountState = (WorldMapPlayerMountStatusType)basicInfo.mountStatus;
		}
		else
		{
			m_MountState = WorldMapPlayerMountStatusType.WmpmstDefault;
		}
		if (basicInfo.ShouldSerializeStatus())
		{
			m_PlayerState = (EPlayerStatus)basicInfo.status;
		}
		int index;
		MoveInfo mountMove;
		if (basicInfo.moves != null && basicInfo.moves.Count > 0)
		{
			index = basicInfo.moves.Count - 1;
			if (m_PlayerState == EPlayerStatus.Mount)
			{
				mountMove = basicInfo.mountMove;
				if (mountMove != null && mountMove.pos != null)
				{
					m_PlayerPosition = basicInfo.mountMove.pos.ToClientPos();
					goto IL_00d8;
				}
			}
			Position pos = basicInfo.moves.get_Item(index).pos;
			m_PlayerPosition = pos.ToClientPos();
			goto IL_00d8;
		}
		goto IL_010c;
		IL_010c:
		if (basicInfo.group != null)
		{
			if (m_HeroGuids == null)
			{
				m_HeroGuids = new List<ulong>();
			}
			if (basicInfo.group.heros != null)
			{
				m_HeroGuids.Clear();
				m_HeroGuids.AddRange(basicInfo.group.heros);
			}
			if (m_Pets == null)
			{
				m_Pets = new List<ulong>();
			}
			if (basicInfo.group.pets != null)
			{
				m_Pets.Clear();
				m_Pets.AddRange(basicInfo.group.pets);
			}
			if (m_PetConfigIds == null)
			{
				m_PetConfigIds = new List<uint>();
			}
			if (basicInfo.group.petCfgids != null)
			{
				m_PetConfigIds.Clear();
				m_PetConfigIds.AddRange(basicInfo.group.petCfgids);
			}
		}
		mountMove = basicInfo.mountMove;
		if (mountMove != null && mountMove.pos != null)
		{
			m_PlayerMountPosition = basicInfo.mountMove.pos.ToClientPos();
		}
		mountMove = basicInfo.petMove;
		m_HasPetTransform = mountMove != null && mountMove.pos != null;
		mountMove = basicInfo.petMove;
		if (mountMove != null && mountMove.pos != null)
		{
			m_PlayerPetPosition = basicInfo.petMove.pos.ToClientPos();
			m_PlayerPetRotation = Quaternion.Euler(Converter.ToFloat((int)basicInfo.petMove.pitch, 1f), Converter.ToFloat((int)basicInfo.petMove.angle, 1f), 0f);
		}
		isEmpty = false;
		return;
		IL_00d8:
		if (basicInfo.moves.get_Item(index).ShouldSerializeAngle())
		{
			float angle = (float)basicInfo.moves.get_Item(index).angle / 100f;
			m_Angle = angle;
		}
		goto IL_010c;
	}

	public void PopulatePos(Vector3 pos, float angle)
	{
		m_PlayerPosition = pos;
		m_Angle = angle;
	}

	public float GetPlayerAngle()
	{
		return m_Angle;
	}

	public Vector3 GetPlayerPosition()
	{
		return m_PlayerPosition;
	}

	public EPlayerStatus GetPlayerState()
	{
		return m_PlayerState;
	}

	public ulong GetMountId()
	{
		return m_MountId;
	}

	public WorldMapPlayerMountStatusType GetMountStatus()
	{
		return m_MountState;
	}

	public Vector3 GetMountPosition()
	{
		return m_PlayerMountPosition;
	}

	public Vector3 GetPetPosition()
	{
		return m_PlayerPetPosition;
	}

	internal bool TryGetPetTransform(out Vector3 position, out Quaternion rotation)
	{
		position = m_PlayerPetPosition;
		rotation = m_PlayerPetRotation;
		return m_HasPetTransform;
	}

	public IReadOnlyList<ulong> GetHeroGuids()
	{
		return m_HeroGuids;
	}

	public IReadOnlyList<ulong> GetPetGuids()
	{
		return m_Pets;
	}

	public IReadOnlyList<uint> GetPetConfigIds()
	{
		return m_PetConfigIds;
	}

	public bool GetPlayerInMountStatus()
	{
		return m_PlayerState == EPlayerStatus.Mount;
	}

	public void Clear()
	{
		isEmpty = true;
		m_HasPetTransform = false;
		m_PlayerPosition = Vector3.zero;
		m_Angle = 0f;
		m_MountId = 0uL;
		m_MountState = WorldMapPlayerMountStatusType.WmpmstDefault;
		m_PlayerState = EPlayerStatus.Normal;
	}
}
