using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class MessageCodePOD : IPOD
{
	public static readonly Func<MessageCodePOD> FACTORY = () => new MessageCodePOD();

	public static Func<MessageCodePOD> DynamicFactory = FACTORY;

	public int code;

	public string msg;

	public MessageCodePOD()
	{
	}

	public MessageCodePOD(int code, string msg)
	{
		this.code = code;
		this.msg = msg;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(code);
		_out.Write_string(msg);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			code = _in.Read_int();
			if (_in.HasRemaining())
			{
				msg = _in.Read_string();
			}
		}
	}

	public MessageCodePOD Clone()
	{
		MessageCodePOD messageCodePOD = DynamicFactory();
		messageCodePOD.code = code;
		messageCodePOD.msg = msg;
		return messageCodePOD;
	}

	public void Clear()
	{
		code = 0;
		msg = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MessageCodePOD [");
		stringBuilder.Append("code=");
		stringBuilder.Append(code);
		stringBuilder.Append(", msg=");
		stringBuilder.Append(msg);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
