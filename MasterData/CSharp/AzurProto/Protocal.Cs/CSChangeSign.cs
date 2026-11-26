using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSChangeSign : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__sign;

	[ProtoMember(1, Name = "sign")]
	public byte[] sign
	{
		get
		{
			return __pbn__sign;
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

	public void SetSign(byte[] sign)
	{
		if (!ProtoPoolBase.CheckDefault(sign))
		{
			this.sign = sign;
		}
	}

	public bool ShouldSerializeSign()
	{
		return __pbn__sign != null;
	}

	public void ResetSign()
	{
		__pbn__sign = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSign();
	}
}
