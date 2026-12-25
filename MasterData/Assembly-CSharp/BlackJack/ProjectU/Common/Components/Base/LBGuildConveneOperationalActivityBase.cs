using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBGuildConveneOperationalActivityBase : LBOperationalActivityBase, ILBGuildConveneOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly ConveneOperationalActivityInfo _0024ZNb;

	public LBGuildConveneOperationalActivityBase(OperationalActivityInfoBase p1, ILBOperationalActivityEnv p2)
		: base(p1, p2)
	{
		_0024ZNb = p1 as ConveneOperationalActivityInfo;
	}

	public bool _0024yJe(int p1)
	{
		return ((1 << p1) & _0024ZNb.ReceiveRewardIndexes) != 0;
	}

	public int _0024YJe()
	{
		return _0024ZNb.PlayerContribution;
	}

	public ConfigDataGuildConveneInfo _0024zJe()
	{
		int p = _0024Fke().OperationalActivityParms.get_Item(0).P1;
		return ConfigDataLoader.Instance.GetConfigDataGuildConveneInfo(p);
	}
}
