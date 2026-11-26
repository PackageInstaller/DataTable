using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSTransformStart : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__tranId;

	[ProtoMember(1, Name = "tran_id")]
	public uint tranId
	{
		get
		{
			return __pbn__tranId.GetValueOrDefault();
		}
		set
		{
			__pbn__tranId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTranId(uint tranId)
	{
		if (!ProtoPoolBase.CheckDefault(tranId))
		{
			this.tranId = tranId;
		}
	}

	public bool ShouldSerializeTranId()
	{
		return __pbn__tranId.HasValue;
	}

	public void ResetTranId()
	{
		__pbn__tranId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTranId();
	}
}
