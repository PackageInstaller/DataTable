using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCWorldVotingSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private WorldVotingType? __pbn__type;

	private ulong? __pbn__votingVal;

	private uint? __pbn__votingNum;

	private ulong? __pbn__startSec;

	private uint? __pbn__duration;

	private uint? __pbn__currVoting;

	[ProtoMember(1, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "type")]
	[DefaultValue(WorldVotingType.WorldVotingTypeNone)]
	public WorldVotingType type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(3, Name = "voting_val")]
	public ulong votingVal
	{
		get
		{
			return __pbn__votingVal.GetValueOrDefault();
		}
		set
		{
			__pbn__votingVal = value;
		}
	}

	[ProtoMember(4, Name = "voting_num")]
	public uint votingNum
	{
		get
		{
			return __pbn__votingNum.GetValueOrDefault();
		}
		set
		{
			__pbn__votingNum = value;
		}
	}

	[ProtoMember(5, Name = "start_sec")]
	public ulong startSec
	{
		get
		{
			return __pbn__startSec.GetValueOrDefault();
		}
		set
		{
			__pbn__startSec = value;
		}
	}

	[ProtoMember(6, Name = "duration")]
	public uint duration
	{
		get
		{
			return __pbn__duration.GetValueOrDefault();
		}
		set
		{
			__pbn__duration = value;
		}
	}

	[ProtoMember(7, Name = "curr_voting")]
	public uint currVoting
	{
		get
		{
			return __pbn__currVoting.GetValueOrDefault();
		}
		set
		{
			__pbn__currVoting = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetType(WorldVotingType type)
	{
		if (!ProtoPoolBase.CheckDefault(in type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetVotingVal(ulong votingVal)
	{
		if (!ProtoPoolBase.CheckDefault(votingVal))
		{
			this.votingVal = votingVal;
		}
	}

	public bool ShouldSerializeVotingVal()
	{
		return __pbn__votingVal.HasValue;
	}

	public void ResetVotingVal()
	{
		__pbn__votingVal = null;
	}

	public void SetVotingNum(uint votingNum)
	{
		if (!ProtoPoolBase.CheckDefault(votingNum))
		{
			this.votingNum = votingNum;
		}
	}

	public bool ShouldSerializeVotingNum()
	{
		return __pbn__votingNum.HasValue;
	}

	public void ResetVotingNum()
	{
		__pbn__votingNum = null;
	}

	public void SetStartSec(ulong startSec)
	{
		if (!ProtoPoolBase.CheckDefault(startSec))
		{
			this.startSec = startSec;
		}
	}

	public bool ShouldSerializeStartSec()
	{
		return __pbn__startSec.HasValue;
	}

	public void ResetStartSec()
	{
		__pbn__startSec = null;
	}

	public void SetDuration(uint duration)
	{
		if (!ProtoPoolBase.CheckDefault(duration))
		{
			this.duration = duration;
		}
	}

	public bool ShouldSerializeDuration()
	{
		return __pbn__duration.HasValue;
	}

	public void ResetDuration()
	{
		__pbn__duration = null;
	}

	public void SetCurrVoting(uint currVoting)
	{
		if (!ProtoPoolBase.CheckDefault(currVoting))
		{
			this.currVoting = currVoting;
		}
	}

	public bool ShouldSerializeCurrVoting()
	{
		return __pbn__currVoting.HasValue;
	}

	public void ResetCurrVoting()
	{
		__pbn__currVoting = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetType();
		ResetVotingVal();
		ResetVotingNum();
		ResetStartSec();
		ResetDuration();
		ResetCurrVoting();
	}
}
