using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class RequestSaveLevelPOD : IPOD
{
	public static readonly Func<RequestSaveLevelPOD> FACTORY = () => new RequestSaveLevelPOD();

	public static Func<RequestSaveLevelPOD> DynamicFactory = FACTORY;

	public long levelId;

	public int levelCid;

	public object saveData;

	public static Action<object, SOutputStream> Serial_saveData;

	public static Func<SInputStream, object> UnSerial_saveData;

	public int saveVersion;

	public RequestSaveLevelPOD()
	{
	}

	public RequestSaveLevelPOD(long levelId, int levelCid, object saveData, int saveVersion)
	{
		this.levelId = levelId;
		this.levelCid = levelCid;
		this.saveData = saveData;
		this.saveVersion = saveVersion;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(levelId);
		_out.Write_int(levelCid);
		Serial_saveData(saveData, _out);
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
		levelCid = _in.Read_int();
		if (_in.HasRemaining())
		{
			saveData = UnSerial_saveData(_in);
			if (_in.HasRemaining())
			{
				saveVersion = _in.Read_int();
			}
		}
	}

	public RequestSaveLevelPOD Clone()
	{
		RequestSaveLevelPOD requestSaveLevelPOD = DynamicFactory();
		requestSaveLevelPOD.levelId = levelId;
		requestSaveLevelPOD.levelCid = levelCid;
		requestSaveLevelPOD.saveData = saveData;
		requestSaveLevelPOD.saveVersion = saveVersion;
		return requestSaveLevelPOD;
	}

	public void Clear()
	{
		levelId = 0L;
		levelCid = 0;
		saveData = null;
		saveVersion = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RequestSaveLevelPOD [");
		stringBuilder.Append("levelId=");
		stringBuilder.Append(levelId);
		stringBuilder.Append(", levelCid=");
		stringBuilder.Append(levelCid);
		stringBuilder.Append(", saveData=");
		stringBuilder.Append(saveData);
		stringBuilder.Append(", saveVersion=");
		stringBuilder.Append(saveVersion);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
