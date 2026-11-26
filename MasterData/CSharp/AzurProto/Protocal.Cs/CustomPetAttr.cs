using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CustomPetAttr : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__attrId;

	private int? __pbn__rating;

	[ProtoMember(1, Name = "attr_id")]
	public uint attrId
	{
		get
		{
			return __pbn__attrId.GetValueOrDefault();
		}
		set
		{
			__pbn__attrId = value;
		}
	}

	[ProtoMember(2, Name = "rating")]
	public int rating
	{
		get
		{
			return __pbn__rating.GetValueOrDefault();
		}
		set
		{
			__pbn__rating = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAttrId(uint attrId)
	{
		if (!ProtoPoolBase.CheckDefault(attrId))
		{
			this.attrId = attrId;
		}
	}

	public bool ShouldSerializeAttrId()
	{
		return __pbn__attrId.HasValue;
	}

	public void ResetAttrId()
	{
		__pbn__attrId = null;
	}

	public void SetRating(int rating)
	{
		if (!ProtoPoolBase.CheckDefault(rating))
		{
			this.rating = rating;
		}
	}

	public bool ShouldSerializeRating()
	{
		return __pbn__rating.HasValue;
	}

	public void ResetRating()
	{
		__pbn__rating = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAttrId();
		ResetRating();
	}
}
