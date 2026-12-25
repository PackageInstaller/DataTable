using _0024B;

namespace BlackJack.ProjectU.Common.Server;

public class ServerStringTableProviderDefault : IStringTableProvider
{
	private readonly string _0024uub;

	public ServerStringTableProviderDefault(string p1)
	{
		_0024uub = p1;
	}

	private string _0024soE(string p1)
	{
		return _0024i._0024UXc(_0024uub, p1);
	}

	string IStringTableProvider.GetStringInDefaultStringTable(string p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $soE
		return this._0024soE(p1);
	}
}
