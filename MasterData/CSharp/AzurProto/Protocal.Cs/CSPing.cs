using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPing : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__ping;

	private ulong? __pbn__clientTs;

	[ProtoMember(4, Name = "ping")]
	public uint ping
	{
		get
		{
			return __pbn__ping.GetValueOrDefault();
		}
		set
		{
			__pbn__ping = value;
		}
	}

	[ProtoMember(7, Name = "client_ts")]
	public ulong clientTs
	{
		get
		{
			return __pbn__clientTs.GetValueOrDefault();
		}
		set
		{
			__pbn__clientTs = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPing(uint ping)
	{
		if (!ProtoPoolBase.CheckDefault(ping))
		{
			this.ping = ping;
		}
	}

	public bool ShouldSerializePing()
	{
		return __pbn__ping.HasValue;
	}

	public void ResetPing()
	{
		__pbn__ping = null;
	}

	public void SetClientTs(ulong clientTs)
	{
		if (!ProtoPoolBase.CheckDefault(clientTs))
		{
			this.clientTs = clientTs;
		}
	}

	public bool ShouldSerializeClientTs()
	{
		return __pbn__clientTs.HasValue;
	}

	public void ResetClientTs()
	{
		__pbn__clientTs = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPing();
		ResetClientTs();
	}
}
