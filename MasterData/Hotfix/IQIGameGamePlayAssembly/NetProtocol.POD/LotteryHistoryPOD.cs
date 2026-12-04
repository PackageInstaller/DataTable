using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class LotteryHistoryPOD : IPOD
{
	public static readonly Func<LotteryHistoryPOD> FACTORY = () => new LotteryHistoryPOD();

	public static Func<LotteryHistoryPOD> DynamicFactory = FACTORY;

	public int time;

	public LotteryCardPOD card;

	public int lotteryCid;

	public LotteryHistoryPOD()
	{
	}

	public LotteryHistoryPOD(int time, LotteryCardPOD card, int lotteryCid)
	{
		this.time = time;
		this.card = card;
		this.lotteryCid = lotteryCid;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(time);
		_out.Write_pod(card);
		_out.Write_int(lotteryCid);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		time = _in.Read_int();
		if (_in.HasRemaining())
		{
			card = _in.Read_pod(LotteryCardPOD.DynamicFactory);
			if (_in.HasRemaining())
			{
				lotteryCid = _in.Read_int();
			}
		}
	}

	public LotteryHistoryPOD Clone()
	{
		LotteryHistoryPOD lotteryHistoryPOD = DynamicFactory();
		lotteryHistoryPOD.time = time;
		if (card != null)
		{
			lotteryHistoryPOD.card = card.Clone();
		}
		lotteryHistoryPOD.lotteryCid = lotteryCid;
		return lotteryHistoryPOD;
	}

	public void Clear()
	{
		time = 0;
		card = null;
		lotteryCid = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LotteryHistoryPOD [");
		stringBuilder.Append("time=");
		stringBuilder.Append(time);
		stringBuilder.Append(", card=");
		stringBuilder.Append(card);
		stringBuilder.Append(", lotteryCid=");
		stringBuilder.Append(lotteryCid);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
