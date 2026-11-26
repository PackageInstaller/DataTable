using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPamiMailChoose : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__textId;

	private uint? __pbn__replyId;

	[ProtoMember(1, Name = "text_id")]
	public uint textId
	{
		get
		{
			return __pbn__textId.GetValueOrDefault();
		}
		set
		{
			__pbn__textId = value;
		}
	}

	[ProtoMember(2, Name = "reply_id")]
	public uint replyId
	{
		get
		{
			return __pbn__replyId.GetValueOrDefault();
		}
		set
		{
			__pbn__replyId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTextId(uint textId)
	{
		if (!ProtoPoolBase.CheckDefault(textId))
		{
			this.textId = textId;
		}
	}

	public bool ShouldSerializeTextId()
	{
		return __pbn__textId.HasValue;
	}

	public void ResetTextId()
	{
		__pbn__textId = null;
	}

	public void SetReplyId(uint replyId)
	{
		if (!ProtoPoolBase.CheckDefault(replyId))
		{
			this.replyId = replyId;
		}
	}

	public bool ShouldSerializeReplyId()
	{
		return __pbn__replyId.HasValue;
	}

	public void ResetReplyId()
	{
		__pbn__replyId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTextId();
		ResetReplyId();
	}
}
