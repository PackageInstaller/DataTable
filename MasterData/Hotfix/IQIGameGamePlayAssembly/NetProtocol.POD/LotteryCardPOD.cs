using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class LotteryCardPOD : IPOD
{
	public static readonly Func<LotteryCardPOD> FACTORY = () => new LotteryCardPOD();

	public static Func<LotteryCardPOD> DynamicFactory = FACTORY;

	public int cardId;

	public bool fragmentization;

	public bool isNew;

	public LotteryCardPOD()
	{
	}

	public LotteryCardPOD(int cardId, bool fragmentization, bool isNew)
	{
		this.cardId = cardId;
		this.fragmentization = fragmentization;
		this.isNew = isNew;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(cardId);
		_out.Write_boolean(fragmentization);
		_out.Write_boolean(isNew);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		cardId = _in.Read_int();
		if (_in.HasRemaining())
		{
			fragmentization = _in.Read_boolean();
			if (_in.HasRemaining())
			{
				isNew = _in.Read_boolean();
			}
		}
	}

	public LotteryCardPOD Clone()
	{
		LotteryCardPOD lotteryCardPOD = DynamicFactory();
		lotteryCardPOD.cardId = cardId;
		lotteryCardPOD.fragmentization = fragmentization;
		lotteryCardPOD.isNew = isNew;
		return lotteryCardPOD;
	}

	public void Clear()
	{
		cardId = 0;
		fragmentization = false;
		isNew = false;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LotteryCardPOD [");
		stringBuilder.Append("cardId=");
		stringBuilder.Append(cardId);
		stringBuilder.Append(", fragmentization=");
		stringBuilder.Append(fragmentization);
		stringBuilder.Append(", isNew=");
		stringBuilder.Append(isNew);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
