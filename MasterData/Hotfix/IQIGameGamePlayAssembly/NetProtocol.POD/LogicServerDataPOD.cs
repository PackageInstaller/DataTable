using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class LogicServerDataPOD : IPOD
{
	public static readonly Func<LogicServerDataPOD> FACTORY = () => new LogicServerDataPOD();

	public static Func<LogicServerDataPOD> DynamicFactory = FACTORY;

	public string serverId;

	public string ip;

	public int port;

	public long time;

	public int levelCount;

	public int battleCount;

	public int playerCount;

	public bool forceSelect;

	public bool devMode;

	public bool testMode;

	public string progressId;

	public bool rejectConnect;

	public LogicServerDataPOD()
	{
	}

	public LogicServerDataPOD(string serverId, string ip, int port, long time, int levelCount, int battleCount, int playerCount, bool forceSelect, bool devMode, bool testMode, string progressId, bool rejectConnect)
	{
		this.serverId = serverId;
		this.ip = ip;
		this.port = port;
		this.time = time;
		this.levelCount = levelCount;
		this.battleCount = battleCount;
		this.playerCount = playerCount;
		this.forceSelect = forceSelect;
		this.devMode = devMode;
		this.testMode = testMode;
		this.progressId = progressId;
		this.rejectConnect = rejectConnect;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_string(serverId);
		_out.Write_string(ip);
		_out.Write_int(port);
		_out.Write_long(time);
		_out.Write_int(levelCount);
		_out.Write_int(battleCount);
		_out.Write_int(playerCount);
		_out.Write_boolean(forceSelect);
		_out.Write_boolean(devMode);
		_out.Write_boolean(testMode);
		_out.Write_string(progressId);
		_out.Write_boolean(rejectConnect);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		serverId = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		ip = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		port = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		time = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		levelCount = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		battleCount = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		playerCount = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		forceSelect = _in.Read_boolean();
		if (!_in.HasRemaining())
		{
			return;
		}
		devMode = _in.Read_boolean();
		if (!_in.HasRemaining())
		{
			return;
		}
		testMode = _in.Read_boolean();
		if (_in.HasRemaining())
		{
			progressId = _in.Read_string();
			if (_in.HasRemaining())
			{
				rejectConnect = _in.Read_boolean();
			}
		}
	}

	public LogicServerDataPOD Clone()
	{
		LogicServerDataPOD logicServerDataPOD = DynamicFactory();
		logicServerDataPOD.serverId = serverId;
		logicServerDataPOD.ip = ip;
		logicServerDataPOD.port = port;
		logicServerDataPOD.time = time;
		logicServerDataPOD.levelCount = levelCount;
		logicServerDataPOD.battleCount = battleCount;
		logicServerDataPOD.playerCount = playerCount;
		logicServerDataPOD.forceSelect = forceSelect;
		logicServerDataPOD.devMode = devMode;
		logicServerDataPOD.testMode = testMode;
		logicServerDataPOD.progressId = progressId;
		logicServerDataPOD.rejectConnect = rejectConnect;
		return logicServerDataPOD;
	}

	public void Clear()
	{
		serverId = null;
		ip = null;
		port = 0;
		time = 0L;
		levelCount = 0;
		battleCount = 0;
		playerCount = 0;
		forceSelect = false;
		devMode = false;
		testMode = false;
		progressId = null;
		rejectConnect = false;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LogicServerDataPOD [");
		stringBuilder.Append("serverId=");
		stringBuilder.Append(serverId);
		stringBuilder.Append(", ip=");
		stringBuilder.Append(ip);
		stringBuilder.Append(", port=");
		stringBuilder.Append(port);
		stringBuilder.Append(", time=");
		stringBuilder.Append(time);
		stringBuilder.Append(", levelCount=");
		stringBuilder.Append(levelCount);
		stringBuilder.Append(", battleCount=");
		stringBuilder.Append(battleCount);
		stringBuilder.Append(", playerCount=");
		stringBuilder.Append(playerCount);
		stringBuilder.Append(", forceSelect=");
		stringBuilder.Append(forceSelect);
		stringBuilder.Append(", devMode=");
		stringBuilder.Append(devMode);
		stringBuilder.Append(", testMode=");
		stringBuilder.Append(testMode);
		stringBuilder.Append(", progressId=");
		stringBuilder.Append(progressId);
		stringBuilder.Append(", rejectConnect=");
		stringBuilder.Append(rejectConnect);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
