using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class Logic2GameNotifySaveLevelPOD : IPOD
{
	public static readonly Func<Logic2GameNotifySaveLevelPOD> FACTORY = () => new Logic2GameNotifySaveLevelPOD();

	public static Func<Logic2GameNotifySaveLevelPOD> DynamicFactory = FACTORY;

	public long levelId;

	public long pid;

	public object saveData;

	public static Action<object, SOutputStream> Serial_saveData;

	public static Func<SInputStream, object> UnSerial_saveData;

	public int levelCid;

	public string logicServerId;

	public int saveVersion;

	public Logic2GameNotifySaveLevelPOD()
	{
	}

	public Logic2GameNotifySaveLevelPOD(long levelId, long pid, object saveData, int levelCid, string logicServerId, int saveVersion)
	{
		this.levelId = levelId;
		this.pid = pid;
		this.saveData = saveData;
		this.levelCid = levelCid;
		this.logicServerId = logicServerId;
		this.saveVersion = saveVersion;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(levelId);
		_out.Write_long(pid);
		Serial_saveData(saveData, _out);
		_out.Write_int(levelCid);
		_out.Write_string(logicServerId);
		_out.Write_int(saveVersion);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		levelId = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		pid = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		saveData = UnSerial_saveData(_in);
		if (!_in.HasRemaining())
		{
			return;
		}
		levelCid = _in.Read_int();
		if (_in.HasRemaining())
		{
			logicServerId = _in.Read_string();
			if (_in.HasRemaining())
			{
				saveVersion = _in.Read_int();
			}
		}
	}

	public Logic2GameNotifySaveLevelPOD Clone()
	{
		Logic2GameNotifySaveLevelPOD logic2GameNotifySaveLevelPOD = DynamicFactory();
		logic2GameNotifySaveLevelPOD.levelId = levelId;
		logic2GameNotifySaveLevelPOD.pid = pid;
		logic2GameNotifySaveLevelPOD.saveData = saveData;
		logic2GameNotifySaveLevelPOD.levelCid = levelCid;
		logic2GameNotifySaveLevelPOD.logicServerId = logicServerId;
		logic2GameNotifySaveLevelPOD.saveVersion = saveVersion;
		return logic2GameNotifySaveLevelPOD;
	}

	public void Clear()
	{
		levelId = 0L;
		pid = 0L;
		saveData = null;
		levelCid = 0;
		logicServerId = null;
		saveVersion = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Logic2GameNotifySaveLevelPOD [");
		stringBuilder.Append("levelId=");
		stringBuilder.Append(levelId);
		stringBuilder.Append(", pid=");
		stringBuilder.Append(pid);
		stringBuilder.Append(", saveData=");
		stringBuilder.Append(saveData);
		stringBuilder.Append(", levelCid=");
		stringBuilder.Append(levelCid);
		stringBuilder.Append(", logicServerId=");
		stringBuilder.Append(logicServerId);
		stringBuilder.Append(", saveVersion=");
		stringBuilder.Append(saveVersion);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
