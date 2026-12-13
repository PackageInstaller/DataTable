using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompGDTribulation : GamePlayerCompGDTribulationBase, IGamePlayerCompGDTribulation, IGamePlayerCompGDTribulationBase, IGamePlayerComp, IGamePlayerGDTribulationBase, IGamePlayerGDTribulation, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IGDTribulationDataContainer _0024CDb;

	private IGamePlayerCompBag _0024dDb;

	public GamePlayerCompGDTribulation(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024CDb = _0024fQB()._0024PQd() as IGDTribulationDataContainer;
		_0024dDb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024qWd(int _1, int _1, int _1, List<BagItem> _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			_0024dDb._0024Ptd(_1, GameFunctionType.GameFunctionType_GDTribulation);
		}
		_0024DuB(_1, _1, _1);
	}

	public void _0024QWd(int _1, int _1, List<int> _1, List<BagItem> _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			_0024dDb._0024Ptd(_1, GameFunctionType.GameFunctionType_GDTribulation);
		}
		_0024guB(_1, _1, _1.m_battleSceneId, _1, _1, _1);
	}

	public void _0024rWd(int _1, int _1, int _1)
	{
		_0024HuB(_1, _1, _1);
	}

	public void _0024RWd(int _1, int _1, int _1, List<BagItem> _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			_0024dDb._0024Ptd(_1, GameFunctionType.GameFunctionType_GDTribulation);
		}
		_0024iuB(_1, _1, _1);
	}

	public void _0024sWd(int _1, int _1, List<BagItem> _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			_0024dDb._0024Ptd(_1, GameFunctionType.GameFunctionType_GDTribulation);
		}
		_0024IuB(_1, _1);
	}

	public void _0024SWd(int _1, int _1)
	{
		_0024juB(_1, _1);
	}

	public void _0024tWd(int _1, int _1, int _1)
	{
		_0024kuB(_1, _1, _1);
	}

	public void _0024TWd(int _1, int _1)
	{
		_0024KuB(_1, _1);
	}

	public void _0024uWd(int _1, int _1)
	{
		_0024luB(_1, _1);
	}

	public void _0024UWd(int _1, int _1, int _1, bool _1)
	{
		_0024muB(_1, _1, _1, _1);
	}

	public void _0024vWd(int _1, int _1, int _1, bool _1, List<int> _1)
	{
		_0024NuB(_1, _1, _1, _1, _1);
	}

	public void _0024VWd(int _1, int _1, List<int> _1)
	{
		_0024ouB(_1, _1, _1);
	}

	public void _0024wWd(int _1, List<BagItem> _1)
	{
		_0024dDb._0024Ptd(_1, GameFunctionType.GameFunctionType_GDTribulation);
		ConfigDataGDTribulationChallengeInfo configDataGDTribulationChallengeInfo = _0024puB();
		if (configDataGDTribulationChallengeInfo != null)
		{
			_0024CDb._0024IZe(configDataGDTribulationChallengeInfo.ActivityId, _1);
		}
	}

	public void _0024WWd(int _1, int _1)
	{
		_0024CDb._0024hZe(_1, _1);
	}

	public GDTribulationEntryInfo _0024xWd(int _1)
	{
		return _0024CDb._0024wze(_1);
	}

	public GDTribulationEntryInfo _0024XWd()
	{
		return _0024BuB();
	}

	public GDTribulationEntryInfo _0024yWd(int _1)
	{
		int _2 = 0;
		if (!_0024cuB(_1, out _2))
		{
			return null;
		}
		return _0024xWd(_1);
	}

	public GDTribulationLevelInfo _0024YWd(int _1, int _1)
	{
		return _0024CDb._0024dZe(_1, _1);
	}

	public int _0024zWd()
	{
		return _0024EuB();
	}

	public int _0024ZWd()
	{
		return _0024fuB();
	}

	public int _0024axd()
	{
		return _0024FuB();
	}

	public bool _0024Axd(int _1, out int _1, out int _1, out Dictionary<int, int> _1)
	{
		_1 = 0;
		_1 = 0;
		_1 = new Dictionary<int, int>();
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024CDb._0024wze(_1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null || gDTribulationEntryInfo.Config.FaBaoSetupCfg == null)
		{
			return false;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(gDTribulationEntryInfo.Config.FaBaoSetupCfg.FaBaoId);
		if (configDataFaBaoInfo == null || configDataFaBaoInfo.SoulSlotInfos.Count <= 0)
		{
			return false;
		}
		_1 = gDTribulationEntryInfo.Config.FaBaoSetupCfg.FaBaoId;
		_1 = gDTribulationEntryInfo.FaBaoLevel;
		int num = _0024Cxd(gDTribulationEntryInfo, GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_SlotLevel);
		if (num > 0)
		{
			ConfigDataFaBaoSoulSlotInfo soulSlotInfo = configDataFaBaoInfo.GetSoulSlotInfo(0);
			_1.set_Item(soulSlotInfo.ID, num);
		}
		return true;
	}

	public bool _0024QSd(BattleType _1, List<int> _1)
	{
		return false;
	}

	public bool _0024rSd(BattleType _1)
	{
		return true;
	}

	public void _0024RSd(BattleType _1, bool _1, ref bool _1, List<int> _1)
	{
	}

	public bool _0024sSd(BattleType _1, int _1)
	{
		if (_1 != BattleType.BattleType_GDTribulation)
		{
			return true;
		}
		int num = _0024EuB();
		int num2 = _0024fuB();
		if (_0024duB(num, num2) && _0024cxd(_1))
		{
			return false;
		}
		return true;
	}

	public void _0024bxd(PlayerTeamBattleFormationInfo _1, ConfigDataBattleSceneInfo _1)
	{
		if (_1 == null || !_0024BIB(_1, out var _2, out var _3, out var _4))
		{
			return;
		}
		for (int num = _1.m_members.Count - 1; num >= 0; num--)
		{
			PlayerTeamBattleFormationInfo.Item item = _1.m_members.get_Item(num);
			bool num2 = item.m_charIntanceInfo != null && item.m_charIntanceInfo.m_charId == _2;
			bool flag = item.m_location.HasValue && Grid2D._0024bfb(item.m_location.Value, _3);
			if (num2 | flag)
			{
				_1.m_members.RemoveAt(num);
			}
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_2);
		if (configDataCharacterInfo != null)
		{
			_1.m_members.Insert(0, new PlayerTeamBattleFormationInfo.Item
			{
				m_charIntanceInfo = _4._0024MLD(),
				m_actionValue = configDataCharacterInfo.InitActionValue,
				m_location = _3
			});
		}
	}

	public bool _0024Bxd(ConfigDataBattleSceneInfo _1, out int _1, out Grid2D _1)
	{
		IStaticActor _2;
		return _0024BIB(_1, out _1, out _1, out _2);
	}

	public bool _0024cxd(int _1)
	{
		if (m_compBattleBase == null || m_compBattleBase._0024iJd() != BattleType.BattleType_GDTribulation)
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024CDb?._0024wze(_0024EuB());
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null || !_0024duB(_0024EuB(), _0024fuB()))
		{
			return false;
		}
		ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderInfo(gDTribulationEntryInfo.LeaderCharId);
		if (configDataGDTribulationLeaderInfo != null)
		{
			return configDataGDTribulationLeaderInfo.CharId == _1;
		}
		return false;
	}

	private bool _0024BIB(ConfigDataBattleSceneInfo _1, out int _1, out Grid2D _1, out IStaticActor _1)
	{
		_1 = 0;
		_1 = Grid2D.Null;
		_1 = null;
		if (m_compBattleBase == null || m_compBattleBase._0024iJd() != BattleType.BattleType_GDTribulation)
		{
			return false;
		}
		if (_1 == null)
		{
			return false;
		}
		int num = _0024EuB();
		int num2 = _0024fuB();
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024CDb?._0024wze(num);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null || !gDTribulationEntryInfo.Config.IsSupportLeader())
		{
			return false;
		}
		if (!_0024duB(num, num2))
		{
			return false;
		}
		ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderInfo(gDTribulationEntryInfo.LeaderCharId);
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(num2);
		if (configDataGDTribulationLeaderInfo == null || configDataGDTribulationLevelInfo == null || configDataGDTribulationLevelInfo.LeaderFormationPos < 0 || configDataGDTribulationLevelInfo.LeaderFormationPos >= _1.AttackTeamFormationGrids.Count)
		{
			return false;
		}
		_1 = configDataGDTribulationLeaderInfo.CharId;
		ConfActorPose confActorPose = _1.AttackTeamFormationGrids.get_Item(configDataGDTribulationLevelInfo.LeaderFormationPos);
		_1 = new Grid2D(confActorPose.X, confActorPose.Y);
		_1 = _0024jUD(num, _1);
		if (_1 != null)
		{
			return _1._0024MLD() != null;
		}
		return false;
	}
}
