using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSKiboDuelArenaAutoFightSync : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public enum Status
	{
		[ProtoEnum(Name = "INVALID")]
		Invalid,
		[ProtoEnum(Name = "START")]
		Start,
		[ProtoEnum(Name = "STOP")]
		Stop
	}

	private IExtension __pbn__extensionData;

	private Status? __pbn__status;

	[ProtoMember(1)]
	[DefaultValue(Status.Invalid)]
	public Status status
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetStatus(Status status)
	{
		if (!ProtoPoolBase.CheckDefault(in status))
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStatus();
	}
}
