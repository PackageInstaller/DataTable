using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ActivityCreditCardUseHistory : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__cardType;

	[ProtoMember(1, Name = "history")]
	public CardBase history { get; set; }

	[ProtoMember(2, Name = "card_type")]
	public uint cardType
	{
		get
		{
			return __pbn__cardType.GetValueOrDefault();
		}
		set
		{
			__pbn__cardType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCardType(uint cardType)
	{
		if (!ProtoPoolBase.CheckDefault(cardType))
		{
			this.cardType = cardType;
		}
	}

	public bool ShouldSerializeCardType()
	{
		return __pbn__cardType.HasValue;
	}

	public void ResetCardType()
	{
		__pbn__cardType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (history != null)
		{
			ProtoFactory.Recycle(history);
			history = null;
		}
		ResetCardType();
	}
}
