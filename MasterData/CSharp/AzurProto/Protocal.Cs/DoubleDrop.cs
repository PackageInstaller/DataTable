using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DoubleDrop : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__resetTime;

	[ProtoMember(1, Name = "data")]
	public List<DoubleDropData> datas { get; } = new List<DoubleDropData>();

	[ProtoMember(2, Name = "reset_time")]
	public ulong resetTime
	{
		get
		{
			return __pbn__resetTime.GetValueOrDefault();
		}
		set
		{
			__pbn__resetTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetResetTime(ulong resetTime)
	{
		if (!ProtoPoolBase.CheckDefault(resetTime))
		{
			this.resetTime = resetTime;
		}
	}

	public bool ShouldSerializeResetTime()
	{
		return __pbn__resetTime.HasValue;
	}

	public void ResetResetTime()
	{
		__pbn__resetTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (DoubleDropData data in datas)
		{
			if (data != null)
			{
				ProtoFactory.Recycle(data);
			}
		}
		datas.Clear();
		ResetResetTime();
	}
}
