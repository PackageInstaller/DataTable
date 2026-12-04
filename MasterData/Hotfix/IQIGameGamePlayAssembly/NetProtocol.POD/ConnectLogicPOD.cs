using System;
using System.Text;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;

namespace NetProtocol.POD;

public class ConnectLogicPOD : IPOD
{
	public static readonly Func<ConnectLogicPOD> FACTORY = () => new ConnectLogicPOD();

	public static Func<ConnectLogicPOD> DynamicFactory = FACTORY;

	public string token;

	public string logicServerId;

	public string gameServerId;

	public string host;

	public int port;

	public ConnectLogicReason reason;

	public int levelCid;

	public int regionCid;

	public ConnectLogicPOD()
	{
	}

	public ConnectLogicPOD(string token, string logicServerId, string gameServerId, string host, int port, ConnectLogicReason reason, int levelCid, int regionCid)
	{
		this.token = token;
		this.logicServerId = logicServerId;
		this.gameServerId = gameServerId;
		this.host = host;
		this.port = port;
		this.reason = reason;
		this.levelCid = levelCid;
		this.regionCid = regionCid;
	}

	public void Serial(SOutputStream _out)
	{
		if (token != null)
		{
			_out.WriteByte(1);
			_out.Write_string(token);
		}
		if (logicServerId != null)
		{
			_out.WriteByte(2);
			_out.Write_string(logicServerId);
		}
		if (gameServerId != null)
		{
			_out.WriteByte(3);
			_out.Write_string(gameServerId);
		}
		if (host != null)
		{
			_out.WriteByte(4);
			_out.Write_string(host);
		}
		if (port != 0)
		{
			_out.WriteByte(5);
			_out.Write_int(port);
		}
		if (reason != ConnectLogicReason.None)
		{
			_out.WriteByte(6);
			_out.Write_byte((sbyte)reason);
		}
		if (levelCid != 0)
		{
			_out.WriteByte(7);
			_out.Write_int(levelCid);
		}
		if (regionCid != 0)
		{
			_out.WriteByte(8);
			_out.Write_int(regionCid);
		}
	}

	public void UnSerial(SInputStream _in)
	{
		while (_in.HasRemaining())
		{
			switch ((int)_in.ReadByte())
			{
			case 1:
				token = _in.Read_string();
				break;
			case 2:
				logicServerId = _in.Read_string();
				break;
			case 3:
				gameServerId = _in.Read_string();
				break;
			case 4:
				host = _in.Read_string();
				break;
			case 5:
				port = _in.Read_int();
				break;
			case 6:
				reason = (ConnectLogicReason)_in.Read_byte();
				break;
			case 7:
				levelCid = _in.Read_int();
				break;
			case 8:
				regionCid = _in.Read_int();
				break;
			default:
				_in.SkipBinary();
				break;
			}
		}
	}

	public ConnectLogicPOD Clone()
	{
		ConnectLogicPOD connectLogicPOD = DynamicFactory();
		connectLogicPOD.token = token;
		connectLogicPOD.logicServerId = logicServerId;
		connectLogicPOD.gameServerId = gameServerId;
		connectLogicPOD.host = host;
		connectLogicPOD.port = port;
		connectLogicPOD.reason = reason;
		connectLogicPOD.levelCid = levelCid;
		connectLogicPOD.regionCid = regionCid;
		return connectLogicPOD;
	}

	public void Clear()
	{
		token = null;
		logicServerId = null;
		gameServerId = null;
		host = null;
		port = 0;
		reason = ConnectLogicReason.None;
		levelCid = 0;
		regionCid = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ConnectLogicPOD [");
		stringBuilder.Append("token=");
		stringBuilder.Append(token);
		stringBuilder.Append(", logicServerId=");
		stringBuilder.Append(logicServerId);
		stringBuilder.Append(", gameServerId=");
		stringBuilder.Append(gameServerId);
		stringBuilder.Append(", host=");
		stringBuilder.Append(host);
		stringBuilder.Append(", port=");
		stringBuilder.Append(port);
		stringBuilder.Append(", reason=");
		stringBuilder.Append(reason);
		stringBuilder.Append(", levelCid=");
		stringBuilder.Append(levelCid);
		stringBuilder.Append(", regionCid=");
		stringBuilder.Append(regionCid);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
