using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class StrMsg : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__str;

	[ProtoMember(1, Name = "str")]
	public byte[] str
	{
		get
		{
			return __pbn__str;
		}
		set
		{
			__pbn__str = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetStr(byte[] str)
	{
		if (!ProtoPoolBase.CheckDefault(str))
		{
			this.str = str;
		}
	}

	public bool ShouldSerializeStr()
	{
		return __pbn__str != null;
	}

	public void ResetStr()
	{
		__pbn__str = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStr();
	}
}
