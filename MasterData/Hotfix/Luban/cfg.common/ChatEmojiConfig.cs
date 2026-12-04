using Luban.Serialization;

namespace cfg.common;

public sealed class ChatEmojiConfig : BeanBase
{
	public readonly int Id;

	public readonly int GroupId;

	public readonly int Icon;

	public readonly bool IsGIF;

	public readonly int? IconName;

	public const int __ID__ = -645809523;

	public ChatEmojiConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		GroupId = _buf.ReadInt();
		Icon = _buf.ReadInt();
		IsGIF = _buf.ReadBool();
		if (_buf.ReadBool())
		{
			IconName = _buf.ReadInt();
		}
		else
		{
			IconName = null;
		}
	}

	public static ChatEmojiConfig DeserializeChatEmojiConfig(ByteBuf _buf)
	{
		return new ChatEmojiConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -645809523;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",GroupId:" + GroupId + ",Icon:" + Icon + ",IsGIF:" + IsGIF + ",IconName:" + IconName + ",}";
	}
}
