using _0024B;

namespace BlackJack.ProjectU.Common.Server;

public class ServerStringTableProviderDefault : IStringTableProvider
{
	private readonly string _0024XTb;

	public ServerStringTableProviderDefault(string _1)
	{
		_0024XTb = _1;
	}

	private string _0024AnE(string _1)
	{
		return _0024i._0024ZWc(_0024XTb, _1);
	}

	string IStringTableProvider.GetStringInDefaultStringTable(string _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AnE
		return this._0024AnE(_1);
	}
}
