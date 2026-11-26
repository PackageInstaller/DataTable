using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ReadHandbookGet : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__bookId;

	private uint? __pbn__getType;

	[ProtoMember(1, Name = "book_id")]
	public uint bookId
	{
		get
		{
			return __pbn__bookId.GetValueOrDefault();
		}
		set
		{
			__pbn__bookId = value;
		}
	}

	[ProtoMember(2, Name = "get_type")]
	public uint getType
	{
		get
		{
			return __pbn__getType.GetValueOrDefault();
		}
		set
		{
			__pbn__getType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBookId(uint bookId)
	{
		if (!ProtoPoolBase.CheckDefault(bookId))
		{
			this.bookId = bookId;
		}
	}

	public bool ShouldSerializeBookId()
	{
		return __pbn__bookId.HasValue;
	}

	public void ResetBookId()
	{
		__pbn__bookId = null;
	}

	public void SetGetType(uint getType)
	{
		if (!ProtoPoolBase.CheckDefault(getType))
		{
			this.getType = getType;
		}
	}

	public bool ShouldSerializeGetType()
	{
		return __pbn__getType.HasValue;
	}

	public void ResetGetType()
	{
		__pbn__getType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBookId();
		ResetGetType();
	}
}
