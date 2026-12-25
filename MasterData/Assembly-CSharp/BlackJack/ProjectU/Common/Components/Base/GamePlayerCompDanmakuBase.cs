using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompDanmakuBase : GamePlayerCompBase, IGamePlayerCompDanmakuBase, IGamePlayerComp, IGamePlayerDanmakuBase
{
	protected IDanmakuDataContainerBase m_dcBase;

	private IGamePlayerCompBasicCtxBase _0024WJb;

	protected GamePlayerCompDanmakuBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "Danmaku";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024NrB()._0024Krd();
		_0024WJb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public bool _0024MQD()
	{
		return m_dcBase._0024uXe(_0024WJb._0024PUd());
	}

	public bool _0024nQD(BattleType p1, int p2, out int p3)
	{
		if (!Enum.IsDefined(typeof(BattleType), p1))
		{
			p3 = 5600;
			return false;
		}
		ConfigDataDanmuShowInfo value = ConfigDataLoader.Instance.GetAllConfigDataDanmuShowInfo().FirstOrDefault((KeyValuePair<int, ConfigDataDanmuShowInfo> keyValuePair) => keyValuePair.Value.BattleType == p1).Value;
		if (value == null || !value.IsEnable)
		{
			p3 = 5600;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p2) == null)
		{
			p3 = 5601;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024NQD(BattleType p1, int p2, PostDanmakuEntry p3, out int p4)
	{
		if (!Enum.IsDefined(typeof(BattleType), p1))
		{
			p4 = 5600;
			return false;
		}
		ConfigDataDanmuShowInfo value = ConfigDataLoader.Instance.GetAllConfigDataDanmuShowInfo().FirstOrDefault((KeyValuePair<int, ConfigDataDanmuShowInfo> keyValuePair) => keyValuePair.Value.BattleType == p1).Value;
		if (value == null || !value.IsEnable)
		{
			p4 = 5600;
			return false;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p2);
		if (p3.Turn > configDataBattleSceneInfo.TurnMax)
		{
			p4 = 5602;
			return false;
		}
		p4 = 0;
		return true;
	}
}
