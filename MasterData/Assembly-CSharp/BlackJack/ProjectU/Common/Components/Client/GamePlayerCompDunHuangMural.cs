using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompDunHuangMural : GamePlayerCompDunHuangMuralBase, IGamePlayerCompDunHuangMural, IGamePlayerCompDunHuangMuralBase, IGamePlayerComp, IGamePlayerDunHuangMuralBase, IGamePlayerDunHuangMural
{
	private IDunHuangMuralDataContainer _0024gdb;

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
		_0024gdb = _0024fQB()._0024dQd() as IDunHuangMuralDataContainer;
		return true;
	}

	public void _0024yvd(int _1, List<DunHuangMuralRegionInfo> _1)
	{
		ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(_1);
		if (configDataDunHuangMuralPaintInfo == null)
		{
			_0024HQB("OnDunHuangMuralPaintRepair, failed to find paint info:{0}", _1);
			return;
		}
		_0024gdb._0024CXe(configDataDunHuangMuralPaintInfo.RegionIds);
		_0024gdb._0024cXe(_1);
		_0024gQB("OnDunHuangMuralPaintRepair, info:{0}", _1.ToString(','));
	}

	public void _0024Yvd(int _1)
	{
		_0024gdb._0024DXe(_1);
		m_compBasicCtxBase._0024ijD();
	}
}
