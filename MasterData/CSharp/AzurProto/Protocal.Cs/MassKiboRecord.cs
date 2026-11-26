using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MassKiboRecord : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__areaId;

	private uint? __pbn__ruleId;

	private uint? __pbn__rebornPosId;

	private uint? __pbn__preStartTimeStamp;

	private uint? __pbn__startTimeStamp;

	private uint? __pbn__spawnerObjectId;

	[ProtoMember(1, Name = "area_id")]
	public uint areaId
	{
		get
		{
			return __pbn__areaId.GetValueOrDefault();
		}
		set
		{
			__pbn__areaId = value;
		}
	}

	[ProtoMember(2, Name = "rule_id")]
	public uint ruleId
	{
		get
		{
			return __pbn__ruleId.GetValueOrDefault();
		}
		set
		{
			__pbn__ruleId = value;
		}
	}

	[ProtoMember(3, Name = "reborn_pos_id")]
	public uint rebornPosId
	{
		get
		{
			return __pbn__rebornPosId.GetValueOrDefault();
		}
		set
		{
			__pbn__rebornPosId = value;
		}
	}

	[ProtoMember(4, Name = "pre_start_time_stamp")]
	public uint preStartTimeStamp
	{
		get
		{
			return __pbn__preStartTimeStamp.GetValueOrDefault();
		}
		set
		{
			__pbn__preStartTimeStamp = value;
		}
	}

	[ProtoMember(5, Name = "start_time_stamp")]
	public uint startTimeStamp
	{
		get
		{
			return __pbn__startTimeStamp.GetValueOrDefault();
		}
		set
		{
			__pbn__startTimeStamp = value;
		}
	}

	[ProtoMember(6, Name = "spawner_object_id")]
	public uint spawnerObjectId
	{
		get
		{
			return __pbn__spawnerObjectId.GetValueOrDefault();
		}
		set
		{
			__pbn__spawnerObjectId = value;
		}
	}

	[ProtoMember(7, Name = "kibo_objects")]
	public List<MassKiboObjToExpand> kiboObjects { get; } = new List<MassKiboObjToExpand>();

	[ProtoMember(8, Name = "progress")]
	public MassKiboProgress progress { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAreaId(uint areaId)
	{
		if (!ProtoPoolBase.CheckDefault(areaId))
		{
			this.areaId = areaId;
		}
	}

	public bool ShouldSerializeAreaId()
	{
		return __pbn__areaId.HasValue;
	}

	public void ResetAreaId()
	{
		__pbn__areaId = null;
	}

	public void SetRuleId(uint ruleId)
	{
		if (!ProtoPoolBase.CheckDefault(ruleId))
		{
			this.ruleId = ruleId;
		}
	}

	public bool ShouldSerializeRuleId()
	{
		return __pbn__ruleId.HasValue;
	}

	public void ResetRuleId()
	{
		__pbn__ruleId = null;
	}

	public void SetRebornPosId(uint rebornPosId)
	{
		if (!ProtoPoolBase.CheckDefault(rebornPosId))
		{
			this.rebornPosId = rebornPosId;
		}
	}

	public bool ShouldSerializeRebornPosId()
	{
		return __pbn__rebornPosId.HasValue;
	}

	public void ResetRebornPosId()
	{
		__pbn__rebornPosId = null;
	}

	public void SetPreStartTimeStamp(uint preStartTimeStamp)
	{
		if (!ProtoPoolBase.CheckDefault(preStartTimeStamp))
		{
			this.preStartTimeStamp = preStartTimeStamp;
		}
	}

	public bool ShouldSerializePreStartTimeStamp()
	{
		return __pbn__preStartTimeStamp.HasValue;
	}

	public void ResetPreStartTimeStamp()
	{
		__pbn__preStartTimeStamp = null;
	}

	public void SetStartTimeStamp(uint startTimeStamp)
	{
		if (!ProtoPoolBase.CheckDefault(startTimeStamp))
		{
			this.startTimeStamp = startTimeStamp;
		}
	}

	public bool ShouldSerializeStartTimeStamp()
	{
		return __pbn__startTimeStamp.HasValue;
	}

	public void ResetStartTimeStamp()
	{
		__pbn__startTimeStamp = null;
	}

	public void SetSpawnerObjectId(uint spawnerObjectId)
	{
		if (!ProtoPoolBase.CheckDefault(spawnerObjectId))
		{
			this.spawnerObjectId = spawnerObjectId;
		}
	}

	public bool ShouldSerializeSpawnerObjectId()
	{
		return __pbn__spawnerObjectId.HasValue;
	}

	public void ResetSpawnerObjectId()
	{
		__pbn__spawnerObjectId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAreaId();
		ResetRuleId();
		ResetRebornPosId();
		ResetPreStartTimeStamp();
		ResetStartTimeStamp();
		ResetSpawnerObjectId();
		foreach (MassKiboObjToExpand kiboObject in kiboObjects)
		{
			if (kiboObject != null)
			{
				ProtoFactory.Recycle(kiboObject);
			}
		}
		kiboObjects.Clear();
		if (progress != null)
		{
			ProtoFactory.Recycle(progress);
			progress = null;
		}
	}
}
