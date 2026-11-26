using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlatformFriendInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__platformAccountId;

	private uint? __pbn__pid;

	[ProtoMember(1, Name = "platform_account_id")]
	[DefaultValue("")]
	public string platformAccountId
	{
		get
		{
			return __pbn__platformAccountId ?? "";
		}
		set
		{
			__pbn__platformAccountId = value;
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPlatformAccountId(string platformAccountId)
	{
		if (!ProtoPoolBase.CheckDefault(platformAccountId))
		{
			this.platformAccountId = platformAccountId;
		}
	}

	public bool ShouldSerializePlatformAccountId()
	{
		return __pbn__platformAccountId != null;
	}

	public void ResetPlatformAccountId()
	{
		__pbn__platformAccountId = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlatformAccountId();
		ResetPid();
	}
}
