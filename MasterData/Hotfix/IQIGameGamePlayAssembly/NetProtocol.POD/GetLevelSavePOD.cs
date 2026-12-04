using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class GetLevelSavePOD : IPOD
{
	public static readonly Func<GetLevelSavePOD> FACTORY = () => new GetLevelSavePOD();

	public static Func<GetLevelSavePOD> DynamicFactory = FACTORY;

	public object saveData;

	public static Action<object, SOutputStream> Serial_saveData;

	public static Func<SInputStream, object> UnSerial_saveData;

	public GetLevelSavePOD()
	{
	}

	public GetLevelSavePOD(object saveData)
	{
		this.saveData = saveData;
	}

	public void Serial(SOutputStream _out)
	{
		Serial_saveData(saveData, _out);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			saveData = UnSerial_saveData(_in);
		}
	}

	public GetLevelSavePOD Clone()
	{
		GetLevelSavePOD getLevelSavePOD = DynamicFactory();
		getLevelSavePOD.saveData = saveData;
		return getLevelSavePOD;
	}

	public void Clear()
	{
		saveData = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GetLevelSavePOD [");
		stringBuilder.Append("saveData=");
		stringBuilder.Append(saveData);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
