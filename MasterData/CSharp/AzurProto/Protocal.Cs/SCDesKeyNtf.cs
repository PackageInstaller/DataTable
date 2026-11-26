using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCDesKeyNtf : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__encrptKey;

	[ProtoMember(1)]
	public byte[] encrptKey
	{
		get
		{
			return __pbn__encrptKey;
		}
		set
		{
			__pbn__encrptKey = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEncrptKey(byte[] encrptKey)
	{
		if (!ProtoPoolBase.CheckDefault(encrptKey))
		{
			this.encrptKey = encrptKey;
		}
	}

	public bool ShouldSerializeEncrptKey()
	{
		return __pbn__encrptKey != null;
	}

	public void ResetEncrptKey()
	{
		__pbn__encrptKey = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEncrptKey();
	}
}
