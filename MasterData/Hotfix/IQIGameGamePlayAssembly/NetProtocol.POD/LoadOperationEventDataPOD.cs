using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class LoadOperationEventDataPOD : IPOD
{
	public static readonly Func<LoadOperationEventDataPOD> FACTORY = () => new LoadOperationEventDataPOD();

	public static Func<LoadOperationEventDataPOD> DynamicFactory = FACTORY;

	public void Serial(SOutputStream _out)
	{
	}

	public void UnSerial(SInputStream _in)
	{
	}

	public LoadOperationEventDataPOD Clone()
	{
		return DynamicFactory();
	}

	public void Clear()
	{
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LoadOperationEventDataPOD [");
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
