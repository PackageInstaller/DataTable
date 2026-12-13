using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompDanmakuBase : GamePlayerCompBase, IGamePlayerCompDanmakuBase, IGamePlayerComp, IGamePlayerDanmakuBase
{
	protected IDanmakuDataContainerBase m_dcBase;

	private IGamePlayerCompBasicCtxBase _0024zhb;

	protected GamePlayerCompDanmakuBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		m_dcBase = _0024kPB()._0024FLd();
		_0024zhb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public bool _0024UkD()
	{
		return m_dcBase._0024lqe(_0024zhb._0024Jpd());
	}

	public bool _0024vkD(BattleType _1, int _1, out int _1)
	{
		if (!Enum.IsDefined(typeof(BattleType), _1))
		{
			_1 = 5600;
			return false;
		}
		ConfigDataDanmuShowInfo value = ConfigDataLoader.Instance.GetAllConfigDataDanmuShowInfo().FirstOrDefault((KeyValuePair<int, ConfigDataDanmuShowInfo> keyValuePair) => keyValuePair.Value.BattleType == _1).Value;
		if (value == null || !value.IsEnable)
		{
			_1 = 5600;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1) == null)
		{
			_1 = 5601;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024VkD(BattleType _1, int _1, PostDanmakuEntry _1, out int _1)
	{
		if (!Enum.IsDefined(typeof(BattleType), _1))
		{
			_1 = 5600;
			return false;
		}
		ConfigDataDanmuShowInfo value = ConfigDataLoader.Instance.GetAllConfigDataDanmuShowInfo().FirstOrDefault((KeyValuePair<int, ConfigDataDanmuShowInfo> keyValuePair) => keyValuePair.Value.BattleType == _1).Value;
		if (value == null || !value.IsEnable)
		{
			_1 = 5600;
			return false;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (_1.Turn > configDataBattleSceneInfo.TurnMax)
		{
			_1 = 5602;
			return false;
		}
		_1 = 0;
		return true;
	}
}
