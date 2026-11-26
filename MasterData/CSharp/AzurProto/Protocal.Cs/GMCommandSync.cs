using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GMCommandSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__result;

	[ProtoMember(1, Name = "result")]
	public byte[] result
	{
		get
		{
			return __pbn__result;
		}
		set
		{
			__pbn__result = value;
		}
	}

	[ProtoMember(2, Name = "invisible_mail")]
	public GMInvisibleMailResult invisibleMail { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetResult(byte[] result)
	{
		if (!ProtoPoolBase.CheckDefault(result))
		{
			this.result = result;
		}
	}

	public bool ShouldSerializeResult()
	{
		return __pbn__result != null;
	}

	public void ResetResult()
	{
		__pbn__result = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetResult();
		if (invisibleMail != null)
		{
			ProtoFactory.Recycle(invisibleMail);
			invisibleMail = null;
		}
	}
}
