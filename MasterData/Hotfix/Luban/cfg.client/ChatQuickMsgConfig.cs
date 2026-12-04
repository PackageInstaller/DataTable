using Luban.Serialization;

namespace cfg.client;

public sealed class ChatQuickMsgConfig : BeanBase
{
	public readonly int Id;

	public readonly int ChatType;

	public readonly int GameStage;

	public readonly int GameMode;

	public readonly int? Content;

	public readonly int Order;

	public const int __ID__ = -15719599;

	public ChatQuickMsgConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ChatType = _buf.ReadInt();
		GameStage = _buf.ReadInt();
		GameMode = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			Content = _buf.ReadInt();
		}
		else
		{
			Content = null;
		}
		Order = _buf.ReadInt();
	}

	public static ChatQuickMsgConfig DeserializeChatQuickMsgConfig(ByteBuf _buf)
	{
		return new ChatQuickMsgConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -15719599;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",ChatType:" + ChatType + ",GameStage:" + GameStage + ",GameMode:" + GameMode + ",Content:" + Content + ",Order:" + Order + ",}";
	}
}
