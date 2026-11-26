using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BattleInfoReduce : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__baseTime;

	[ProtoMember(1, Name = "base_time")]
	public ulong baseTime
	{
		get
		{
			return __pbn__baseTime.GetValueOrDefault();
		}
		set
		{
			__pbn__baseTime = value;
		}
	}

	[ProtoMember(2, Name = "uint64_dic")]
	public ulong[] uint64Dics { get; set; }

	[ProtoMember(3, Name = "battle_info")]
	public List<BattleInfoData> battleInfoes { get; } = new List<BattleInfoData>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBaseTime(ulong baseTime)
	{
		if (!ProtoPoolBase.CheckDefault(baseTime))
		{
			this.baseTime = baseTime;
		}
	}

	public bool ShouldSerializeBaseTime()
	{
		return __pbn__baseTime.HasValue;
	}

	public void ResetBaseTime()
	{
		__pbn__baseTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBaseTime();
		uint64Dics = null;
		foreach (BattleInfoData battleInfo in battleInfoes)
		{
			if (battleInfo != null)
			{
				ProtoFactory.Recycle(battleInfo);
			}
		}
		battleInfoes.Clear();
	}
}
