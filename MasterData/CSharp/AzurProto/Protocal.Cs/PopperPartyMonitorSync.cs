using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PopperPartyMonitorSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private long? __pbn__kickTime;

	[ProtoMember(1, Name = "kick_time")]
	public long kickTime
	{
		get
		{
			return __pbn__kickTime.GetValueOrDefault();
		}
		set
		{
			__pbn__kickTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetKickTime(long kickTime)
	{
		if (!ProtoPoolBase.CheckDefault(kickTime))
		{
			this.kickTime = kickTime;
		}
	}

	public bool ShouldSerializeKickTime()
	{
		return __pbn__kickTime.HasValue;
	}

	public void ResetKickTime()
	{
		__pbn__kickTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetKickTime();
	}
}
