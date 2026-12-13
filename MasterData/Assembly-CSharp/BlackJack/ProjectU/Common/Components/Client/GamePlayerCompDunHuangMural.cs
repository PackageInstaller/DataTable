using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompDunHuangMural : GamePlayerCompDunHuangMuralBase, IGamePlayerCompDunHuangMural, IGamePlayerCompDunHuangMuralBase, IGamePlayerComp, IGamePlayerDunHuangMuralBase, IGamePlayerDunHuangMural
{
	private IDunHuangMuralDataContainer _0024Kbb;

	public GamePlayerCompDunHuangMural(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Kbb = _0024kPB()._0024amd() as IDunHuangMuralDataContainer;
		return true;
	}

	public void _0024uQd(int _1, List<DunHuangMuralRegionInfo> _1)
	{
		ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(_1);
		if (configDataDunHuangMuralPaintInfo == null)
		{
			_0024MPB("OnDunHuangMuralPaintRepair, failed to find paint info:{0}", _1);
			return;
		}
		_0024Kbb._0024Ire(configDataDunHuangMuralPaintInfo.RegionIds);
		_0024Kbb._0024ire(_1);
		_0024lPB("OnDunHuangMuralPaintRepair, info:{0}", _1.ToString(','));
	}

	public void _0024UQd(int _1)
	{
		_0024Kbb._0024Jre(_1);
		m_compBasicCtxBase._0024JeD();
	}
}
