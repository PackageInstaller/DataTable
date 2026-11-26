using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCKiboDuelArenaStingerInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__stage;

	private ulong? __pbn__endTime;

	[ProtoMember(1, Name = "stage")]
	public ulong stage
	{
		get
		{
			return __pbn__stage.GetValueOrDefault();
		}
		set
		{
			__pbn__stage = value;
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

	[ProtoMember(3, Name = "args")]
	public List<string> args { get; } = new List<string>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetStage(ulong stage)
	{
		if (!ProtoPoolBase.CheckDefault(stage))
		{
			this.stage = stage;
		}
	}

	public bool ShouldSerializeStage()
	{
		return __pbn__stage.HasValue;
	}

	public void ResetStage()
	{
		__pbn__stage = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStage();
		ResetEndTime();
		args.Clear();
	}
}
