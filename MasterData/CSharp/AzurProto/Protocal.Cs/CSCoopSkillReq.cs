using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSCoopSkillReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__unitId;

	private ulong? __pbn__targetId;

	private uint? __pbn__banSlotMin;

	private uint? __pbn__banSlotMax;

	private ulong? __pbn__minPass;

	[ProtoMember(1, Name = "unit_id")]
	public ulong unitId
	{
		get
		{
			return __pbn__unitId.GetValueOrDefault();
		}
		set
		{
			__pbn__unitId = value;
		}
	}

	[ProtoMember(2, Name = "target_id")]
	public ulong targetId
	{
		get
		{
			return __pbn__targetId.GetValueOrDefault();
		}
		set
		{
			__pbn__targetId = value;
		}
	}

	[ProtoMember(3, Name = "participant_units")]
	public List<CSCoopSkillUnit> participantUnits { get; } = new List<CSCoopSkillUnit>();

	[ProtoMember(4, Name = "ban_slot_min")]
	public uint banSlotMin
	{
		get
		{
			return __pbn__banSlotMin.GetValueOrDefault();
		}
		set
		{
			__pbn__banSlotMin = value;
		}
	}

	[ProtoMember(5, Name = "ban_slot_max")]
	public uint banSlotMax
	{
		get
		{
			return __pbn__banSlotMax.GetValueOrDefault();
		}
		set
		{
			__pbn__banSlotMax = value;
		}
	}

	[ProtoMember(6, Name = "control_types")]
	public uint[] controlTypes { get; set; }

	[ProtoMember(7, Name = "min_pass")]
	public ulong minPass
	{
		get
		{
			return __pbn__minPass.GetValueOrDefault();
		}
		set
		{
			__pbn__minPass = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUnitId(ulong unitId)
	{
		if (!ProtoPoolBase.CheckDefault(unitId))
		{
			this.unitId = unitId;
		}
	}

	public bool ShouldSerializeUnitId()
	{
		return __pbn__unitId.HasValue;
	}

	public void ResetUnitId()
	{
		__pbn__unitId = null;
	}

	public void SetTargetId(ulong targetId)
	{
		if (!ProtoPoolBase.CheckDefault(targetId))
		{
			this.targetId = targetId;
		}
	}

	public bool ShouldSerializeTargetId()
	{
		return __pbn__targetId.HasValue;
	}

	public void ResetTargetId()
	{
		__pbn__targetId = null;
	}

	public void SetBanSlotMin(uint banSlotMin)
	{
		if (!ProtoPoolBase.CheckDefault(banSlotMin))
		{
			this.banSlotMin = banSlotMin;
		}
	}

	public bool ShouldSerializeBanSlotMin()
	{
		return __pbn__banSlotMin.HasValue;
	}

	public void ResetBanSlotMin()
	{
		__pbn__banSlotMin = null;
	}

	public void SetBanSlotMax(uint banSlotMax)
	{
		if (!ProtoPoolBase.CheckDefault(banSlotMax))
		{
			this.banSlotMax = banSlotMax;
		}
	}

	public bool ShouldSerializeBanSlotMax()
	{
		return __pbn__banSlotMax.HasValue;
	}

	public void ResetBanSlotMax()
	{
		__pbn__banSlotMax = null;
	}

	public void SetMinPass(ulong minPass)
	{
		if (!ProtoPoolBase.CheckDefault(minPass))
		{
			this.minPass = minPass;
		}
	}

	public bool ShouldSerializeMinPass()
	{
		return __pbn__minPass.HasValue;
	}

	public void ResetMinPass()
	{
		__pbn__minPass = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnitId();
		ResetTargetId();
		foreach (CSCoopSkillUnit participantUnit in participantUnits)
		{
			if (participantUnit != null)
			{
				ProtoFactory.Recycle(participantUnit);
			}
		}
		participantUnits.Clear();
		ResetBanSlotMin();
		ResetBanSlotMax();
		controlTypes = null;
		ResetMinPass();
	}
}
