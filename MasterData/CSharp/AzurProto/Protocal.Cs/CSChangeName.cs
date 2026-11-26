using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSChangeName : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__name;

	private uint? __pbn__cr;

	private uint? __pbn__check;

	[ProtoMember(1, Name = "name")]
	public byte[] name
	{
		get
		{
			return __pbn__name;
		}
		set
		{
			__pbn__name = value;
		}
	}

	[ProtoMember(2, Name = "cr")]
	public uint cr
	{
		get
		{
			return __pbn__cr.GetValueOrDefault();
		}
		set
		{
			__pbn__cr = value;
		}
	}

	[ProtoMember(3, Name = "check")]
	public uint check
	{
		get
		{
			return __pbn__check.GetValueOrDefault();
		}
		set
		{
			__pbn__check = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetName(byte[] name)
	{
		if (!ProtoPoolBase.CheckDefault(name))
		{
			this.name = name;
		}
	}

	public bool ShouldSerializeName()
	{
		return __pbn__name != null;
	}

	public void ResetName()
	{
		__pbn__name = null;
	}

	public void SetCr(uint cr)
	{
		if (!ProtoPoolBase.CheckDefault(cr))
		{
			this.cr = cr;
		}
	}

	public bool ShouldSerializeCr()
	{
		return __pbn__cr.HasValue;
	}

	public void ResetCr()
	{
		__pbn__cr = null;
	}

	public void SetCheck(uint check)
	{
		if (!ProtoPoolBase.CheckDefault(check))
		{
			this.check = check;
		}
	}

	public bool ShouldSerializeCheck()
	{
		return __pbn__check.HasValue;
	}

	public void ResetCheck()
	{
		__pbn__check = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetName();
		ResetCr();
		ResetCheck();
	}
}
