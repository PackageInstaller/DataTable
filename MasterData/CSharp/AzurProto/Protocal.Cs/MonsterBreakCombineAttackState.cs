using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MonsterBreakCombineAttackState : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__endTime;

	private uint? __pbn__playerNum;

	private ulong? __pbn__sumDamage;

	[ProtoMember(1, Name = "end_time")]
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

	[ProtoMember(2, Name = "triggereds")]
	public List<MonsterBreakCombineTriggered> triggereds { get; } = new List<MonsterBreakCombineTriggered>();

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

	[ProtoMember(4, Name = "sum_damage")]
	public ulong sumDamage
	{
		get
		{
			return __pbn__sumDamage.GetValueOrDefault();
		}
		set
		{
			__pbn__sumDamage = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetSumDamage(ulong sumDamage)
	{
		if (!ProtoPoolBase.CheckDefault(sumDamage))
		{
			this.sumDamage = sumDamage;
		}
	}

	public bool ShouldSerializeSumDamage()
	{
		return __pbn__sumDamage.HasValue;
	}

	public void ResetSumDamage()
	{
		__pbn__sumDamage = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEndTime();
		foreach (MonsterBreakCombineTriggered triggered in triggereds)
		{
			if (triggered != null)
			{
				ProtoFactory.Recycle(triggered);
			}
		}
		triggereds.Clear();
		ResetPlayerNum();
		ResetSumDamage();
	}
}
