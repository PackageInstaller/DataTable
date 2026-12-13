using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompGDTribulation : GamePlayerCompGDTribulationBase, IGamePlayerCompGDTribulation, IGamePlayerCompGDTribulationBase, IGamePlayerComp, IGamePlayerGDTribulationBase, IGamePlayerGDTribulation, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IGDTribulationDataContainer _0024hBb;

	private IGamePlayerCompBag _0024HBb;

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
		_0024hBb = _0024kPB()._0024Mmd() as IGDTribulationDataContainer;
		_0024HBb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024msd(int _1, int _1, int _1, List<BagItem> _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			_0024HBb._0024LOd(_1, GameFunctionType.GameFunctionType_GDTribulation);
		}
		_0024ItB(_1, _1, _1);
	}

	public void _0024Msd(int _1, int _1, List<int> _1, List<BagItem> _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			_0024HBb._0024LOd(_1, GameFunctionType.GameFunctionType_GDTribulation);
		}
		_0024ltB(_1, _1, _1.m_battleSceneId, _1, _1, _1);
	}

	public void _0024nsd(int _1, int _1, int _1)
	{
		_0024MtB(_1, _1, _1);
	}

	public void _0024Nsd(int _1, int _1, int _1, List<BagItem> _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			_0024HBb._0024LOd(_1, GameFunctionType.GameFunctionType_GDTribulation);
		}
		_0024ntB(_1, _1, _1);
	}

	public void _0024osd(int _1, int _1, List<BagItem> _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			_0024HBb._0024LOd(_1, GameFunctionType.GameFunctionType_GDTribulation);
		}
		_0024NtB(_1, _1);
	}

	public void _0024Osd(int _1, int _1)
	{
		_0024otB(_1, _1);
	}

	public void _0024psd(int _1, int _1, int _1)
	{
		_0024ptB(_1, _1, _1);
	}

	public void _0024Psd(int _1, int _1)
	{
		_0024PtB(_1, _1);
	}

	public void _0024qsd(int _1, int _1)
	{
		_0024qtB(_1, _1);
	}

	public void _0024Qsd(int _1, int _1, int _1, bool _1)
	{
		_0024rtB(_1, _1, _1, _1);
	}

	public void _0024rsd(int _1, int _1, int _1, bool _1, List<int> _1)
	{
		_0024StB(_1, _1, _1, _1, _1);
	}

	public void _0024Rsd(int _1, int _1, List<int> _1)
	{
		_0024ttB(_1, _1, _1);
	}

	public void _0024ssd(int _1, List<BagItem> _1)
	{
		_0024HBb._0024LOd(_1, GameFunctionType.GameFunctionType_GDTribulation);
		ConfigDataGDTribulationChallengeInfo configDataGDTribulationChallengeInfo = _0024utB();
		if (configDataGDTribulationChallengeInfo != null)
		{
			_0024hBb._0024Ote(configDataGDTribulationChallengeInfo.ActivityId, _1);
		}
	}

	public void _0024Ssd(int _1, int _1)
	{
		_0024hBb._0024nte(_1, _1);
	}

	public GDTribulationEntryInfo _0024tsd(int _1)
	{
		return _0024hBb._0024cte(_1);
	}

	public GDTribulationEntryInfo _0024Tsd()
	{
		return _0024GtB();
	}

	public GDTribulationEntryInfo _0024usd(int _1)
	{
		int _2 = 0;
		if (!_0024htB(_1, out _2))
		{
			return null;
		}
		return _0024tsd(_1);
	}

	public GDTribulationLevelInfo _0024Usd(int _1, int _1)
	{
		return _0024hBb._0024jte(_1, _1);
	}

	public int _0024vsd()
	{
		return _0024JtB();
	}

	public int _0024Vsd()
	{
		return _0024ktB();
	}

	public int _0024wsd()
	{
		return _0024KtB();
	}

	public bool _0024Wsd(int _1, out int _1, out int _1, out Dictionary<int, int> _1)
	{
		_1 = 0;
		_1 = 0;
		_1 = new Dictionary<int, int>();
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024hBb._0024cte(_1);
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
		int num = _0024Ysd(gDTribulationEntryInfo, GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_SlotLevel);
		if (num > 0)
		{
			ConfigDataFaBaoSoulSlotInfo soulSlotInfo = configDataFaBaoInfo.GetSoulSlotInfo(0);
			_1.set_Item(soulSlotInfo.ID, num);
		}
		return true;
	}

	public bool _0024Mod(BattleType _1, List<int> _1)
	{
		return false;
	}

	public bool _0024nod(BattleType _1)
	{
		return true;
	}

	public void _0024Nod(BattleType _1, bool _1, ref bool _1, List<int> _1)
	{
	}

	public bool _0024ood(BattleType _1, int _1)
	{
		if (_1 != BattleType.BattleType_GDTribulation)
		{
			return true;
		}
		int num = _0024JtB();
		int num2 = _0024ktB();
		if (_0024itB(num, num2) && _0024ysd(_1))
		{
			return false;
		}
		return true;
	}

	public void _0024xsd(PlayerTeamBattleFormationInfo _1, ConfigDataBattleSceneInfo _1)
	{
		if (_1 == null || !_0024qHB(_1, out var _2, out var _3, out var _4))
		{
			return;
		}
		for (int num = _1.m_members.Count - 1; num >= 0; num--)
		{
			PlayerTeamBattleFormationInfo.Item item = _1.m_members.get_Item(num);
			bool num2 = item.m_charIntanceInfo != null && item.m_charIntanceInfo.m_charId == _2;
			bool flag = item.m_location.HasValue && Grid2D._0024ZEb(item.m_location.Value, _3);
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
				m_charIntanceInfo = _4._0024oGD(),
				m_actionValue = configDataCharacterInfo.InitActionValue,
				m_location = _3
			});
		}
	}

	public bool _0024Xsd(ConfigDataBattleSceneInfo _1, out int _1, out Grid2D _1)
	{
		IStaticActor _2;
		return _0024qHB(_1, out _1, out _1, out _2);
	}

	public bool _0024ysd(int _1)
	{
		if (m_compBattleBase == null || m_compBattleBase._0024gfd() != BattleType.BattleType_GDTribulation)
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024hBb?._0024cte(_0024JtB());
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null || !_0024itB(_0024JtB(), _0024ktB()))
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

	private bool _0024qHB(ConfigDataBattleSceneInfo _1, out int _1, out Grid2D _1, out IStaticActor _1)
	{
		_1 = 0;
		_1 = Grid2D.Null;
		_1 = null;
		if (m_compBattleBase == null || m_compBattleBase._0024gfd() != BattleType.BattleType_GDTribulation)
		{
			return false;
		}
		if (_1 == null)
		{
			return false;
		}
		int num = _0024JtB();
		int num2 = _0024ktB();
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024hBb?._0024cte(num);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null || !gDTribulationEntryInfo.Config.IsSupportLeader())
		{
			return false;
		}
		if (!_0024itB(num, num2))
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
		_1 = _0024tpD(num, _1);
		if (_1 != null)
		{
			return _1._0024oGD() != null;
		}
		return false;
	}
}
