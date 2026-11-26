using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSStartMailClaimAll : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__requestSeq;

	[ProtoMember(1, Name = "request_seq")]
	public ulong requestSeq
	{
		get
		{
			return __pbn__requestSeq.GetValueOrDefault();
		}
		set
		{
			__pbn__requestSeq = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRequestSeq(ulong requestSeq)
	{
		if (!ProtoPoolBase.CheckDefault(requestSeq))
		{
			this.requestSeq = requestSeq;
		}
	}

	public bool ShouldSerializeRequestSeq()
	{
		return __pbn__requestSeq.HasValue;
	}

	public void ResetRequestSeq()
	{
		__pbn__requestSeq = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRequestSeq();
	}
}
