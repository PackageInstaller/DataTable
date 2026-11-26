using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSChangePlayerStatus : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__status;

	private ulong? __pbn__arg;

	private bool? __pbn__doRecord;

	[ProtoMember(1, Name = "status")]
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

	[ProtoMember(2, Name = "arg")]
	public ulong arg
	{
		get
		{
			return __pbn__arg.GetValueOrDefault();
		}
		set
		{
			__pbn__arg = value;
		}
	}

	[ProtoMember(3)]
	public bool doRecord
	{
		get
		{
			return __pbn__doRecord == true;
		}
		set
		{
			__pbn__doRecord = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetArg(ulong arg)
	{
		if (!ProtoPoolBase.CheckDefault(arg))
		{
			this.arg = arg;
		}
	}

	public bool ShouldSerializeArg()
	{
		return __pbn__arg.HasValue;
	}

	public void ResetArg()
	{
		__pbn__arg = null;
	}

	public void SetDoRecord(bool doRecord)
	{
		if (!ProtoPoolBase.CheckDefault(doRecord))
		{
			this.doRecord = doRecord;
		}
	}

	public bool ShouldSerializeDoRecord()
	{
		return __pbn__doRecord.HasValue;
	}

	public void ResetDoRecord()
	{
		__pbn__doRecord = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStatus();
		ResetArg();
		ResetDoRecord();
	}
}
