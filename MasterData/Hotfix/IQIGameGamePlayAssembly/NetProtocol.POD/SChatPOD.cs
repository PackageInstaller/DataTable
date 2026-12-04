using System;
using System.Text;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;

namespace NetProtocol.POD;

public class SChatPOD : IPOD
{
	public static readonly Func<SChatPOD> FACTORY = () => new SChatPOD();

	public static Func<SChatPOD> DynamicFactory = FACTORY;

	public PlayerSimplePOD sender;

	public ChatChannel channel;

	public ChatType type;

	public long targetId;

	public string content;

	public int time;

	public SChatPOD()
	{
	}

	public SChatPOD(PlayerSimplePOD sender, ChatChannel channel, ChatType type, long targetId, string content, int time)
	{
		this.sender = sender;
		this.channel = channel;
		this.type = type;
		this.targetId = targetId;
		this.content = content;
		this.time = time;
	}

	public void Serial(SOutputStream _out)
	{
		if (sender != null)
		{
			_out.WriteByte(1);
			_out.Write_pod(sender);
		}
		if (channel != 0)
		{
			_out.WriteByte(2);
			_out.Write_byte((sbyte)channel);
		}
		if (type != 0)
		{
			_out.WriteByte(3);
			_out.Write_byte((sbyte)type);
		}
		if (targetId != 0L)
		{
			_out.WriteByte(4);
			_out.Write_long(targetId);
		}
		if (content != null)
		{
			_out.WriteByte(5);
			_out.Write_string(content);
		}
		if (time != 0)
		{
			_out.WriteByte(6);
			_out.Write_int(time);
		}
	}

	public void UnSerial(SInputStream _in)
	{
		while (_in.HasRemaining())
		{
			switch ((int)_in.ReadByte())
			{
			case 1:
				sender = _in.Read_pod(PlayerSimplePOD.DynamicFactory);
				break;
			case 2:
				channel = (ChatChannel)_in.Read_byte();
				break;
			case 3:
				type = (ChatType)_in.Read_byte();
				break;
			case 4:
				targetId = _in.Read_long();
				break;
			case 5:
				content = _in.Read_string();
				break;
			case 6:
				time = _in.Read_int();
				break;
			default:
				_in.SkipBinary();
				break;
			}
		}
	}

	public SChatPOD Clone()
	{
		SChatPOD sChatPOD = DynamicFactory();
		if (sender != null)
		{
			sChatPOD.sender = sender.Clone();
		}
		sChatPOD.channel = channel;
		sChatPOD.type = type;
		sChatPOD.targetId = targetId;
		sChatPOD.content = content;
		sChatPOD.time = time;
		return sChatPOD;
	}

	public void Clear()
	{
		sender = null;
		channel = (ChatChannel)0;
		type = (ChatType)0;
		targetId = 0L;
		content = null;
		time = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SChatPOD [");
		stringBuilder.Append("sender=");
		stringBuilder.Append(sender);
		stringBuilder.Append(", channel=");
		stringBuilder.Append(channel);
		stringBuilder.Append(", type=");
		stringBuilder.Append(type);
		stringBuilder.Append(", targetId=");
		stringBuilder.Append(targetId);
		stringBuilder.Append(", content=");
		stringBuilder.Append(content);
		stringBuilder.Append(", time=");
		stringBuilder.Append(time);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
