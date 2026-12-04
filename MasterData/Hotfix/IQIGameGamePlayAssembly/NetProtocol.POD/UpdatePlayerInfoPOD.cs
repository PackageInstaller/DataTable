using System;
using System.Text;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;

namespace NetProtocol.POD;

public class UpdatePlayerInfoPOD : IPOD
{
	public static readonly Func<UpdatePlayerInfoPOD> FACTORY = () => new UpdatePlayerInfoPOD();

	public static Func<UpdatePlayerInfoPOD> DynamicFactory = FACTORY;

	public PlayerInfoKey key;

	public int intValue;

	public string stringValue;

	public UpdatePlayerInfoPOD()
	{
	}

	public UpdatePlayerInfoPOD(PlayerInfoKey key, int intValue, string stringValue)
	{
		this.key = key;
		this.intValue = intValue;
		this.stringValue = stringValue;
	}

	public void Serial(SOutputStream _out)
	{
		if (key != 0)
		{
			_out.WriteByte(1);
			_out.Write_byte((sbyte)key);
		}
		if (intValue != 0)
		{
			_out.WriteByte(2);
			_out.Write_int(intValue);
		}
		if (stringValue != null)
		{
			_out.WriteByte(3);
			_out.Write_string(stringValue);
		}
	}

	public void UnSerial(SInputStream _in)
	{
		while (_in.HasRemaining())
		{
			switch ((int)_in.ReadByte())
			{
			case 1:
				key = (PlayerInfoKey)_in.Read_byte();
				break;
			case 2:
				intValue = _in.Read_int();
				break;
			case 3:
				stringValue = _in.Read_string();
				break;
			default:
				_in.SkipBinary();
				break;
			}
		}
	}

	public UpdatePlayerInfoPOD Clone()
	{
		UpdatePlayerInfoPOD updatePlayerInfoPOD = DynamicFactory();
		updatePlayerInfoPOD.key = key;
		updatePlayerInfoPOD.intValue = intValue;
		updatePlayerInfoPOD.stringValue = stringValue;
		return updatePlayerInfoPOD;
	}

	public void Clear()
	{
		key = (PlayerInfoKey)0;
		intValue = 0;
		stringValue = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("UpdatePlayerInfoPOD [");
		stringBuilder.Append("key=");
		stringBuilder.Append(key);
		stringBuilder.Append(", intValue=");
		stringBuilder.Append(intValue);
		stringBuilder.Append(", stringValue=");
		stringBuilder.Append(stringValue);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
