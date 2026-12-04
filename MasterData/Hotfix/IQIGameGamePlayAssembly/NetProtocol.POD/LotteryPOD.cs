using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class LotteryPOD : IPOD
{
	public static readonly Func<LotteryPOD> FACTORY = () => new LotteryPOD();

	public static Func<LotteryPOD> DynamicFactory = FACTORY;

	public int lotteryCid;

	public int todayCount;

	public LotteryPOD()
	{
	}

	public LotteryPOD(int lotteryCid, int todayCount)
	{
		this.lotteryCid = lotteryCid;
		this.todayCount = todayCount;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(lotteryCid);
		_out.Write_int(todayCount);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			lotteryCid = _in.Read_int();
			if (_in.HasRemaining())
			{
				todayCount = _in.Read_int();
			}
		}
	}

	public LotteryPOD Clone()
	{
		LotteryPOD lotteryPOD = DynamicFactory();
		lotteryPOD.lotteryCid = lotteryCid;
		lotteryPOD.todayCount = todayCount;
		return lotteryPOD;
	}

	public void Clear()
	{
		lotteryCid = 0;
		todayCount = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LotteryPOD [");
		stringBuilder.Append("lotteryCid=");
		stringBuilder.Append(lotteryCid);
		stringBuilder.Append(", todayCount=");
		stringBuilder.Append(todayCount);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
