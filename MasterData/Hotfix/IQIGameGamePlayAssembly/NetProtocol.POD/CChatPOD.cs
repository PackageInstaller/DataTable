using System;
using System.Text;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;

namespace NetProtocol.POD;

public class CChatPOD : IPOD
{
	public static readonly Func<CChatPOD> FACTORY = () => new CChatPOD();

	public static Func<CChatPOD> DynamicFactory = FACTORY;

	public ChatChannel channel;

	public ChatType type;

	public long targetId;

	public string content;

	public CChatPOD()
	{
	}

	public CChatPOD(ChatChannel channel, ChatType type, long targetId, string content)
	{
		this.channel = channel;
		this.type = type;
		this.targetId = targetId;
		this.content = content;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_byte((sbyte)channel);
		_out.Write_byte((sbyte)type);
		_out.Write_long(targetId);
		_out.Write_string(content);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		channel = (ChatChannel)_in.Read_byte();
		if (!_in.HasRemaining())
		{
			return;
		}
		type = (ChatType)_in.Read_byte();
		if (_in.HasRemaining())
		{
			targetId = _in.Read_long();
			if (_in.HasRemaining())
			{
				content = _in.Read_string();
			}
		}
	}

	public CChatPOD Clone()
	{
		CChatPOD cChatPOD = DynamicFactory();
		cChatPOD.channel = channel;
		cChatPOD.type = type;
		cChatPOD.targetId = targetId;
		cChatPOD.content = content;
		return cChatPOD;
	}

	public void Clear()
	{
		channel = (ChatChannel)0;
		type = (ChatType)0;
		targetId = 0L;
		content = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CChatPOD [");
		stringBuilder.Append("channel=");
		stringBuilder.Append(channel);
		stringBuilder.Append(", type=");
		stringBuilder.Append(type);
		stringBuilder.Append(", targetId=");
		stringBuilder.Append(targetId);
		stringBuilder.Append(", content=");
		stringBuilder.Append(content);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
