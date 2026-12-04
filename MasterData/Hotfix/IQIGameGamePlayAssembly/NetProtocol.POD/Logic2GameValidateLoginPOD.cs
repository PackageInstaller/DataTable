using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class Logic2GameValidateLoginPOD : IPOD
{
	public static readonly Func<Logic2GameValidateLoginPOD> FACTORY = () => new Logic2GameValidateLoginPOD();

	public static Func<Logic2GameValidateLoginPOD> DynamicFactory = FACTORY;

	public string token;

	public string logicServerId;

	public Logic2GameValidateLoginPOD()
	{
	}

	public Logic2GameValidateLoginPOD(string token, string logicServerId)
	{
		this.token = token;
		this.logicServerId = logicServerId;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_string(token);
		_out.Write_string(logicServerId);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			token = _in.Read_string();
			if (_in.HasRemaining())
			{
				logicServerId = _in.Read_string();
			}
		}
	}

	public Logic2GameValidateLoginPOD Clone()
	{
		Logic2GameValidateLoginPOD logic2GameValidateLoginPOD = DynamicFactory();
		logic2GameValidateLoginPOD.token = token;
		logic2GameValidateLoginPOD.logicServerId = logicServerId;
		return logic2GameValidateLoginPOD;
	}

	public void Clear()
	{
		token = null;
		logicServerId = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Logic2GameValidateLoginPOD [");
		stringBuilder.Append("token=");
		stringBuilder.Append(token);
		stringBuilder.Append(", logicServerId=");
		stringBuilder.Append(logicServerId);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
