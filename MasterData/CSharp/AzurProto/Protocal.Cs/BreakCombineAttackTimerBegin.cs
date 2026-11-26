using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BreakCombineAttackTimerBegin : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__uuid;

	private ulong? __pbn__endTime;

	private uint? __pbn__playerNum;

	[ProtoMember(1, Name = "uuid")]
	public ulong uuid
	{
		get
		{
			return __pbn__uuid.GetValueOrDefault();
		}
		set
		{
			__pbn__uuid = value;
		}
	}

	[ProtoMember(2, Name = "end_time")]
	public ulong endTime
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

	[ProtoMember(3, Name = "player_num")]
	public uint playerNum
	{
		get
		{
			return __pbn__playerNum.GetValueOrDefault();
		}
		set
		{
			__pbn__playerNum = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUuid(ulong uuid)
	{
		if (!ProtoPoolBase.CheckDefault(uuid))
		{
			this.uuid = uuid;
		}
	}

	public bool ShouldSerializeUuid()
	{
		return __pbn__uuid.HasValue;
	}

	public void ResetUuid()
	{
		__pbn__uuid = null;
	}

	public void SetEndTime(ulong endTime)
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

	public void SetPlayerNum(uint playerNum)
	{
		if (!ProtoPoolBase.CheckDefault(playerNum))
		{
			this.playerNum = playerNum;
		}
	}

	public bool ShouldSerializePlayerNum()
	{
		return __pbn__playerNum.HasValue;
	}

	public void ResetPlayerNum()
	{
		__pbn__playerNum = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUuid();
		ResetEndTime();
		ResetPlayerNum();
	}
}
