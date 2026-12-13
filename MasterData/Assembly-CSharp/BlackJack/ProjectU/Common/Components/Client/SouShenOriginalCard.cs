using System;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SouShenOriginalCard : SouShenCardBase
{
	private int _0024pfb;

	public SouShenOriginalCard(int _1, int _1)
		: base(_1)
	{
		_0024pfb = _1;
	}

	public override int _0024qcD()
	{
		return _0024pfb;
	}

	public override int _0024PcD()
	{
		throw new NotImplementedException();
	}
}
