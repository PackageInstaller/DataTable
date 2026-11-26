using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ReadHandbookInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__bookId;

	private uint? __pbn__bookState;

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

	[ProtoMember(2, Name = "book_state")]
	public uint bookState
	{
		get
		{
			return __pbn__bookState.GetValueOrDefault();
		}
		set
		{
			__pbn__bookState = value;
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

	public void SetBookState(uint bookState)
	{
		if (!ProtoPoolBase.CheckDefault(bookState))
		{
			this.bookState = bookState;
		}
	}

	public bool ShouldSerializeBookState()
	{
		return __pbn__bookState.HasValue;
	}

	public void ResetBookState()
	{
		__pbn__bookState = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBookId();
		ResetBookState();
	}
}
