using System;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SouShenOriginalCard : SouShenCardBase
{
	private int _0024MFb;

	public SouShenOriginalCard(int p1, int p2)
		: base(p1)
	{
		_0024MFb = p2;
	}

	public override int _0024sdD()
	{
		return _0024MFb;
	}

	public override int _0024RdD()
	{
		throw new NotImplementedException();
	}
}
