using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSSetDefaultCatchCard : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__catchCardId;

	[ProtoMember(1, Name = "catch_card_id")]
	public uint catchCardId
	{
		get
		{
			return __pbn__catchCardId.GetValueOrDefault();
		}
		set
		{
			__pbn__catchCardId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCatchCardId(uint catchCardId)
	{
		if (!ProtoPoolBase.CheckDefault(catchCardId))
		{
			this.catchCardId = catchCardId;
		}
	}

	public bool ShouldSerializeCatchCardId()
	{
		return __pbn__catchCardId.HasValue;
	}

	public void ResetCatchCardId()
	{
		__pbn__catchCardId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCatchCardId();
	}
}
