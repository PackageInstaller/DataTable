using System;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SouShenOriginalCard : SouShenCardBase
{
	private int _0024Sdb;

	public SouShenOriginalCard(int _1, int _1)
		: base(_1)
	{
		_0024Sdb = _1;
	}

	public override int _0024gXd()
	{
		return _0024Sdb;
	}

	public override int _0024FXd()
	{
		throw new NotImplementedException();
	}
}
