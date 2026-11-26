using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MultiCampaignDelayKickOut : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__ts;

	private uint? __pbn__delay;

	[ProtoMember(1, Name = "ts")]
	public uint ts
	{
		get
		{
			return __pbn__ts.GetValueOrDefault();
		}
		set
		{
			__pbn__ts = value;
		}
	}

	[ProtoMember(2, Name = "delay")]
	public uint delay
	{
		get
		{
			return __pbn__delay.GetValueOrDefault();
		}
		set
		{
			__pbn__delay = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTs(uint ts)
	{
		if (!ProtoPoolBase.CheckDefault(ts))
		{
			this.ts = ts;
		}
	}

	public bool ShouldSerializeTs()
	{
		return __pbn__ts.HasValue;
	}

	public void ResetTs()
	{
		__pbn__ts = null;
	}

	public void SetDelay(uint delay)
	{
		if (!ProtoPoolBase.CheckDefault(delay))
		{
			this.delay = delay;
		}
	}

	public bool ShouldSerializeDelay()
	{
		return __pbn__delay.HasValue;
	}

	public void ResetDelay()
	{
		__pbn__delay = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTs();
		ResetDelay();
	}
}
