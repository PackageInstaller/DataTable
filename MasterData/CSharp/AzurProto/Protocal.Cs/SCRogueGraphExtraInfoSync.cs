using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCRogueGraphExtraInfoSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__rogueId;

	private uint? __pbn__graphId;

	private uint? __pbn__maxDifficultyStatic;

	private uint? __pbn__state;

	private uint? __pbn__maxDifficultyRotate;

	private uint? __pbn__turnId;

	private uint? __pbn__endTime;

	[ProtoMember(1, Name = "rogue_id")]
	public uint rogueId
	{
		get
		{
			return __pbn__rogueId.GetValueOrDefault();
		}
		set
		{
			__pbn__rogueId = value;
		}
	}

	[ProtoMember(2, Name = "graph_id")]
	public uint graphId
	{
		get
		{
			return __pbn__graphId.GetValueOrDefault();
		}
		set
		{
			__pbn__graphId = value;
		}
	}

	[ProtoMember(3, Name = "max_difficulty_static")]
	public uint maxDifficultyStatic
	{
		get
		{
			return __pbn__maxDifficultyStatic.GetValueOrDefault();
		}
		set
		{
			__pbn__maxDifficultyStatic = value;
		}
	}

	[ProtoMember(4, Name = "rogue_ids")]
	public uint[] rogueIds { get; set; }

	[ProtoMember(5, Name = "state")]
	public uint state
	{
		get
		{
			return __pbn__state.GetValueOrDefault();
		}
		set
		{
			__pbn__state = value;
		}
	}

	[ProtoMember(6, Name = "skills")]
	public uint[] skills { get; set; }

	[ProtoMember(7, Name = "max_difficulty_rotate")]
	public uint maxDifficultyRotate
	{
		get
		{
			return __pbn__maxDifficultyRotate.GetValueOrDefault();
		}
		set
		{
			__pbn__maxDifficultyRotate = value;
		}
	}

	[ProtoMember(8, Name = "turn_id")]
	public uint turnId
	{
		get
		{
			return __pbn__turnId.GetValueOrDefault();
		}
		set
		{
			__pbn__turnId = value;
		}
	}

	[ProtoMember(9, Name = "end_time")]
	public uint endTime
	{
		get
		{
			return __pbn__endTime.GetValueOrDefault();
		}
		set
		{
			__pbn__endTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRogueId(uint rogueId)
	{
		if (!ProtoPoolBase.CheckDefault(rogueId))
		{
			this.rogueId = rogueId;
		}
	}

	public bool ShouldSerializeRogueId()
	{
		return __pbn__rogueId.HasValue;
	}

	public void ResetRogueId()
	{
		__pbn__rogueId = null;
	}

	public void SetGraphId(uint graphId)
	{
		if (!ProtoPoolBase.CheckDefault(graphId))
		{
			this.graphId = graphId;
		}
	}

	public bool ShouldSerializeGraphId()
	{
		return __pbn__graphId.HasValue;
	}

	public void ResetGraphId()
	{
		__pbn__graphId = null;
	}

	public void SetMaxDifficultyStatic(uint maxDifficultyStatic)
	{
		if (!ProtoPoolBase.CheckDefault(maxDifficultyStatic))
		{
			this.maxDifficultyStatic = maxDifficultyStatic;
		}
	}

	public bool ShouldSerializeMaxDifficultyStatic()
	{
		return __pbn__maxDifficultyStatic.HasValue;
	}

	public void ResetMaxDifficultyStatic()
	{
		__pbn__maxDifficultyStatic = null;
	}

	public void SetState(uint state)
	{
		if (!ProtoPoolBase.CheckDefault(state))
		{
			this.state = state;
		}
	}

	public bool ShouldSerializeState()
	{
		return __pbn__state.HasValue;
	}

	public void ResetState()
	{
		__pbn__state = null;
	}

	public void SetMaxDifficultyRotate(uint maxDifficultyRotate)
	{
		if (!ProtoPoolBase.CheckDefault(maxDifficultyRotate))
		{
			this.maxDifficultyRotate = maxDifficultyRotate;
		}
	}

	public bool ShouldSerializeMaxDifficultyRotate()
	{
		return __pbn__maxDifficultyRotate.HasValue;
	}

	public void ResetMaxDifficultyRotate()
	{
		__pbn__maxDifficultyRotate = null;
	}

	public void SetTurnId(uint turnId)
	{
		if (!ProtoPoolBase.CheckDefault(turnId))
		{
			this.turnId = turnId;
		}
	}

	public bool ShouldSerializeTurnId()
	{
		return __pbn__turnId.HasValue;
	}

	public void ResetTurnId()
	{
		__pbn__turnId = null;
	}

	public void SetEndTime(uint endTime)
	{
		if (!ProtoPoolBase.CheckDefault(endTime))
		{
			this.endTime = endTime;
		}
	}

	public bool ShouldSerializeEndTime()
	{
		return __pbn__endTime.HasValue;
	}

	public void ResetEndTime()
	{
		__pbn__endTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRogueId();
		ResetGraphId();
		ResetMaxDifficultyStatic();
		rogueIds = null;
		ResetState();
		skills = null;
		ResetMaxDifficultyRotate();
		ResetTurnId();
		ResetEndTime();
	}
}
