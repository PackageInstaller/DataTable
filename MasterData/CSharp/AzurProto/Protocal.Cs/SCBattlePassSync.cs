using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCBattlePassSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__weekEndTime;

	private ulong? __pbn__battlepassEndTime;

	[ProtoMember(1, Name = "info")]
	public BattlePassInfo info { get; set; }

	[ProtoMember(2, Name = "week_end_time")]
	public ulong weekEndTime
	{
		get
		{
			return __pbn__weekEndTime.GetValueOrDefault();
		}
		set
		{
			__pbn__weekEndTime = value;
		}
	}

	[ProtoMember(3, Name = "battlepass_end_time")]
	public ulong battlepassEndTime
	{
		get
		{
			return __pbn__battlepassEndTime.GetValueOrDefault();
		}
		set
		{
			__pbn__battlepassEndTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetWeekEndTime(ulong weekEndTime)
	{
		if (!ProtoPoolBase.CheckDefault(weekEndTime))
		{
			this.weekEndTime = weekEndTime;
		}
	}

	public bool ShouldSerializeWeekEndTime()
	{
		return __pbn__weekEndTime.HasValue;
	}

	public void ResetWeekEndTime()
	{
		__pbn__weekEndTime = null;
	}

	public void SetBattlepassEndTime(ulong battlepassEndTime)
	{
		if (!ProtoPoolBase.CheckDefault(battlepassEndTime))
		{
			this.battlepassEndTime = battlepassEndTime;
		}
	}

	public bool ShouldSerializeBattlepassEndTime()
	{
		return __pbn__battlepassEndTime.HasValue;
	}

	public void ResetBattlepassEndTime()
	{
		__pbn__battlepassEndTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (info != null)
		{
			ProtoFactory.Recycle(info);
			info = null;
		}
		ResetWeekEndTime();
		ResetBattlepassEndTime();
	}
}
