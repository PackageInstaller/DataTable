using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerKiboDuelBase : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__useSlot;

	private uint? __pbn__lastSlot;

	[ProtoMember(1, Name = "use_slot")]
	public uint useSlot
	{
		get
		{
			return __pbn__useSlot.GetValueOrDefault();
		}
		set
		{
			__pbn__useSlot = value;
		}
	}

	[ProtoMember(2, Name = "groups")]
	public List<PetDuelGroupInfo> groups { get; } = new List<PetDuelGroupInfo>();

	[ProtoMember(3, Name = "records")]
	public List<PetDuelRecordInfo> records { get; } = new List<PetDuelRecordInfo>();

	[ProtoMember(4, Name = "last_position")]
	public MoveInfo lastPosition { get; set; }

	[ProtoMember(5, Name = "area_infos")]
	public List<PetDuelAreaInfo> areaInfos { get; } = new List<PetDuelAreaInfo>();

	[ProtoMember(6, Name = "unlock_skills")]
	public uint[] unlockSkills { get; set; }

	[ProtoMember(7, Name = "last_slot")]
	public uint lastSlot
	{
		get
		{
			return __pbn__lastSlot.GetValueOrDefault();
		}
		set
		{
			__pbn__lastSlot = value;
		}
	}

	[ProtoMember(8, Name = "locked_kibo_duel")]
	public uint[] lockedKiboDuels { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUseSlot(uint useSlot)
	{
		if (!ProtoPoolBase.CheckDefault(useSlot))
		{
			this.useSlot = useSlot;
		}
	}

	public bool ShouldSerializeUseSlot()
	{
		return __pbn__useSlot.HasValue;
	}

	public void ResetUseSlot()
	{
		__pbn__useSlot = null;
	}

	public void SetLastSlot(uint lastSlot)
	{
		if (!ProtoPoolBase.CheckDefault(lastSlot))
		{
			this.lastSlot = lastSlot;
		}
	}

	public bool ShouldSerializeLastSlot()
	{
		return __pbn__lastSlot.HasValue;
	}

	public void ResetLastSlot()
	{
		__pbn__lastSlot = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUseSlot();
		foreach (PetDuelGroupInfo group in groups)
		{
			if (group != null)
			{
				ProtoFactory.Recycle(group);
			}
		}
		groups.Clear();
		foreach (PetDuelRecordInfo record in records)
		{
			if (record != null)
			{
				ProtoFactory.Recycle(record);
			}
		}
		records.Clear();
		if (lastPosition != null)
		{
			ProtoFactory.Recycle(lastPosition);
			lastPosition = null;
		}
		foreach (PetDuelAreaInfo areaInfo in areaInfos)
		{
			if (areaInfo != null)
			{
				ProtoFactory.Recycle(areaInfo);
			}
		}
		areaInfos.Clear();
		unlockSkills = null;
		ResetLastSlot();
		lockedKiboDuels = null;
	}
}
