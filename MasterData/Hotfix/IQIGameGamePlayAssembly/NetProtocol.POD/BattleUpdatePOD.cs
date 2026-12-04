using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class BattleUpdatePOD : IPOD
{
	public static readonly Func<BattleUpdatePOD> FACTORY = () => new BattleUpdatePOD();

	public static Func<BattleUpdatePOD> DynamicFactory = FACTORY;

	public int executerId;

	public int type;

	public object data;

	public static Action<object, SOutputStream> Serial_data;

	public static Func<SInputStream, object> UnSerial_data;

	public BattleUpdatePOD()
	{
	}

	public BattleUpdatePOD(int executerId, int type, object data)
	{
		this.executerId = executerId;
		this.type = type;
		this.data = data;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(executerId);
		_out.Write_int(type);
		Serial_data(data, _out);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		executerId = _in.Read_int();
		if (_in.HasRemaining())
		{
			type = _in.Read_int();
			if (_in.HasRemaining())
			{
				data = UnSerial_data(_in);
			}
		}
	}

	public BattleUpdatePOD Clone()
	{
		BattleUpdatePOD battleUpdatePOD = DynamicFactory();
		battleUpdatePOD.executerId = executerId;
		battleUpdatePOD.type = type;
		battleUpdatePOD.data = data;
		return battleUpdatePOD;
	}

	public void Clear()
	{
		executerId = 0;
		type = 0;
		data = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleUpdatePOD [");
		stringBuilder.Append("executerId=");
		stringBuilder.Append(executerId);
		stringBuilder.Append(", type=");
		stringBuilder.Append(type);
		stringBuilder.Append(", data=");
		stringBuilder.Append(data);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
