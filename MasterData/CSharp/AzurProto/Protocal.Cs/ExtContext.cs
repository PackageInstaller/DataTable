using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ExtContext : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__arg1;

	private uint? __pbn__arg2;

	private uint? __pbn__arg3;

	[ProtoMember(1, Name = "arg1")]
	public uint arg1
	{
		get
		{
			return __pbn__arg1.GetValueOrDefault();
		}
		set
		{
			__pbn__arg1 = value;
		}
	}

	[ProtoMember(2, Name = "arg2")]
	public uint arg2
	{
		get
		{
			return __pbn__arg2.GetValueOrDefault();
		}
		set
		{
			__pbn__arg2 = value;
		}
	}

	[ProtoMember(3, Name = "arg3")]
	public uint arg3
	{
		get
		{
			return __pbn__arg3.GetValueOrDefault();
		}
		set
		{
			__pbn__arg3 = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetArg1(uint arg1)
	{
		if (!ProtoPoolBase.CheckDefault(arg1))
		{
			this.arg1 = arg1;
		}
	}

	public bool ShouldSerializeArg1()
	{
		return __pbn__arg1.HasValue;
	}

	public void ResetArg1()
	{
		__pbn__arg1 = null;
	}

	public void SetArg2(uint arg2)
	{
		if (!ProtoPoolBase.CheckDefault(arg2))
		{
			this.arg2 = arg2;
		}
	}

	public bool ShouldSerializeArg2()
	{
		return __pbn__arg2.HasValue;
	}

	public void ResetArg2()
	{
		__pbn__arg2 = null;
	}

	public void SetArg3(uint arg3)
	{
		if (!ProtoPoolBase.CheckDefault(arg3))
		{
			this.arg3 = arg3;
		}
	}

	public bool ShouldSerializeArg3()
	{
		return __pbn__arg3.HasValue;
	}

	public void ResetArg3()
	{
		__pbn__arg3 = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetArg1();
		ResetArg2();
		ResetArg3();
	}
}
