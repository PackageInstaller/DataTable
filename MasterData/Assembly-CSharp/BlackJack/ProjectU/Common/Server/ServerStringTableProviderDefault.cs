using _0024b;

namespace BlackJack.ProjectU.Common.Server;

public class ServerStringTableProviderDefault : IStringTableProvider
{
	private readonly string _0024Arb;

	public ServerStringTableProviderDefault(string _1)
	{
		_0024Arb = _1;
	}

	private string _0024kFE(string _1)
	{
		return _0024f._0024DSc(_0024Arb, _1);
	}

	string IStringTableProvider.GetStringInDefaultStringTable(string _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kFE
		return this._0024kFE(_1);
	}
}
