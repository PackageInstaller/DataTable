using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SvrListInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private byte[] __pbn__ip;

	private uint? __pbn__port;

	private byte[] __pbn__desc;

	[ProtoMember(1, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "ip")]
	public byte[] ip
	{
		get
		{
			return __pbn__ip;
		}
		set
		{
			__pbn__ip = value;
		}
	}

	[ProtoMember(3, Name = "port")]
	public uint port
	{
		get
		{
			return __pbn__port.GetValueOrDefault();
		}
		set
		{
			__pbn__port = value;
		}
	}

	[ProtoMember(4, Name = "desc")]
	public byte[] desc
	{
		get
		{
			return __pbn__desc;
		}
		set
		{
			__pbn__desc = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetIp(byte[] ip)
	{
		if (!ProtoPoolBase.CheckDefault(ip))
		{
			this.ip = ip;
		}
	}

	public bool ShouldSerializeIp()
	{
		return __pbn__ip != null;
	}

	public void ResetIp()
	{
		__pbn__ip = null;
	}

	public void SetPort(uint port)
	{
		if (!ProtoPoolBase.CheckDefault(port))
		{
			this.port = port;
		}
	}

	public bool ShouldSerializePort()
	{
		return __pbn__port.HasValue;
	}

	public void ResetPort()
	{
		__pbn__port = null;
	}

	public void SetDesc(byte[] desc)
	{
		if (!ProtoPoolBase.CheckDefault(desc))
		{
			this.desc = desc;
		}
	}

	public bool ShouldSerializeDesc()
	{
		return __pbn__desc != null;
	}

	public void ResetDesc()
	{
		__pbn__desc = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetIp();
		ResetPort();
		ResetDesc();
	}
}
