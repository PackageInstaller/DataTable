using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GameSystemInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__sysId;

	private uint? __pbn__status;

	private string __pbn__reason;

	[ProtoMember(1)]
	public uint sysId
	{
		get
		{
			return __pbn__sysId.GetValueOrDefault();
		}
		set
		{
			__pbn__sysId = value;
		}
	}

	[ProtoMember(2, Name = "status")]
	public uint status
	{
		get
		{
			return __pbn__status.GetValueOrDefault();
		}
		set
		{
			__pbn__status = value;
		}
	}

	[ProtoMember(3, Name = "reason")]
	[DefaultValue("")]
	public string reason
	{
		get
		{
			return __pbn__reason ?? "";
		}
		set
		{
			__pbn__reason = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSysId(uint sysId)
	{
		if (!ProtoPoolBase.CheckDefault(sysId))
		{
			this.sysId = sysId;
		}
	}

	public bool ShouldSerializeSysId()
	{
		return __pbn__sysId.HasValue;
	}

	public void ResetSysId()
	{
		__pbn__sysId = null;
	}

	public void SetStatus(uint status)
	{
		if (!ProtoPoolBase.CheckDefault(status))
		{
			this.status = status;
		}
	}

	public bool ShouldSerializeStatus()
	{
		return __pbn__status.HasValue;
	}

	public void ResetStatus()
	{
		__pbn__status = null;
	}

	public void SetReason(string reason)
	{
		if (!ProtoPoolBase.CheckDefault(reason))
		{
			this.reason = reason;
		}
	}

	public bool ShouldSerializeReason()
	{
		return __pbn__reason != null;
	}

	public void ResetReason()
	{
		__pbn__reason = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSysId();
		ResetStatus();
		ResetReason();
	}
}
