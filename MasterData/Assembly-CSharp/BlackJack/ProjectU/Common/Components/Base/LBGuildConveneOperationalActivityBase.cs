using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBGuildConveneOperationalActivityBase : LBOperationalActivityBase, ILBGuildConveneOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly ConveneOperationalActivityInfo _0024cNb;

	public LBGuildConveneOperationalActivityBase(OperationalActivityInfoBase _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		_0024cNb = _1 as ConveneOperationalActivityInfo;
	}

	public bool _0024jIe(int _1)
	{
		return ((1 << _1) & _0024cNb.ReceiveRewardIndexes) != 0;
	}

	public int _0024JIe()
	{
		return _0024cNb.PlayerContribution;
	}

	public ConfigDataGuildConveneInfo _0024kIe()
	{
		int p = _0024QIe().OperationalActivityParms.get_Item(0).P1;
		return ConfigDataLoader.Instance.GetConfigDataGuildConveneInfo(p);
	}
}
