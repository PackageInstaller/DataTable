using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBGuildConveneOperationalActivityBase : LBOperationalActivityBase, ILBGuildConveneOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly ConveneOperationalActivityInfo _0024Blb;

	public LBGuildConveneOperationalActivityBase(OperationalActivityInfoBase _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		_0024Blb = _1 as ConveneOperationalActivityInfo;
	}

	public bool _0024xce(int _1)
	{
		return ((1 << _1) & _0024Blb.ReceiveRewardIndexes) != 0;
	}

	public int _0024Xce()
	{
		return _0024Blb.PlayerContribution;
	}

	public ConfigDataGuildConveneInfo _0024yce()
	{
		int p = _0024ECe().OperationalActivityParms.get_Item(0).P1;
		return ConfigDataLoader.Instance.GetConfigDataGuildConveneInfo(p);
	}
}
