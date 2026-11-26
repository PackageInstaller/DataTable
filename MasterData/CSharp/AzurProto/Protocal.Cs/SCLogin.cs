using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCLogin : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__openId;

	private uint? __pbn__pid;

	private string __pbn__serverToken;

	private uint? __pbn__guid;

	private ulong? __pbn__sign;

	[ProtoMember(1, Name = "open_id")]
	[DefaultValue("")]
	public string openId
	{
		get
		{
			return __pbn__openId ?? "";
		}
		set
		{
			__pbn__openId = value;
		}
	}

	[ProtoMember(2, Name = "pid")]
	public uint pid
	{
		get
		{
			return __pbn__pid.GetValueOrDefault();
		}
		set
		{
			__pbn__pid = value;
		}
	}

	[ProtoMember(3, Name = "server_token")]
	[DefaultValue("")]
	public string serverToken
	{
		get
		{
			return __pbn__serverToken ?? "";
		}
		set
		{
			__pbn__serverToken = value;
		}
	}

	[ProtoMember(4, Name = "guid")]
	public uint guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(5, Name = "sign")]
	public ulong sign
	{
		get
		{
			return __pbn__sign.GetValueOrDefault();
		}
		set
		{
			__pbn__sign = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetOpenId(string openId)
	{
		if (!ProtoPoolBase.CheckDefault(openId))
		{
			this.openId = openId;
		}
	}

	public bool ShouldSerializeOpenId()
	{
		return __pbn__openId != null;
	}

	public void ResetOpenId()
	{
		__pbn__openId = null;
	}

	public void SetPid(uint pid)
	{
		if (!ProtoPoolBase.CheckDefault(pid))
		{
			this.pid = pid;
		}
	}

	public bool ShouldSerializePid()
	{
		return __pbn__pid.HasValue;
	}

	public void ResetPid()
	{
		__pbn__pid = null;
	}

	public void SetServerToken(string serverToken)
	{
		if (!ProtoPoolBase.CheckDefault(serverToken))
		{
			this.serverToken = serverToken;
		}
	}

	public bool ShouldSerializeServerToken()
	{
		return __pbn__serverToken != null;
	}

	public void ResetServerToken()
	{
		__pbn__serverToken = null;
	}

	public void SetGuid(uint guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public void SetSign(ulong sign)
	{
		if (!ProtoPoolBase.CheckDefault(sign))
		{
			this.sign = sign;
		}
	}

	public bool ShouldSerializeSign()
	{
		return __pbn__sign.HasValue;
	}

	public void ResetSign()
	{
		__pbn__sign = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetOpenId();
		ResetPid();
		ResetServerToken();
		ResetGuid();
		ResetSign();
	}
}
