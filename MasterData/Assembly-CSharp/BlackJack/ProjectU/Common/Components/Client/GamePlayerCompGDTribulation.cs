using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompGDTribulation : GamePlayerCompGDTribulationBase, IGamePlayerCompGDTribulation, IGamePlayerCompGDTribulationBase, IGamePlayerComp, IGamePlayerGDTribulationBase, IGamePlayerGDTribulation, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IGDTribulationDataContainer _0024aeb;

	private IGamePlayerCompBag _0024Aeb;

	public GamePlayerCompGDTribulation(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024aeb = _0024NrB()._0024RRd() as IGDTribulationDataContainer;
		_0024Aeb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024sXd(int p1, int p2, int p3, List<BagItem> p4)
	{
		if (p4 != null && p4.Count > 0)
		{
			_0024Aeb._0024Rud(p4, GameFunctionType.GameFunctionType_GDTribulation);
		}
		_0024mUB(p1, p2, p3);
	}

	public void _0024SXd(int p1, int p2, List<int> p3, List<BagItem> p4, BattleRecord p5, BattleResultStatInfo p6)
	{
		if (p4 != null && p4.Count > 0)
		{
			_0024Aeb._0024Rud(p4, GameFunctionType.GameFunctionType_GDTribulation);
		}
		_0024OUB(p1, p2, p5.m_battleSceneId, p3, p5, p6);
	}

	public void _0024tXd(int p1, int p2, int p3)
	{
		_0024qUB(p1, p2, p3);
	}

	public void _0024TXd(int p1, int p2, int p3, List<BagItem> p4)
	{
		if (p4 != null && p4.Count > 0)
		{
			_0024Aeb._0024Rud(p4, GameFunctionType.GameFunctionType_GDTribulation);
		}
		_0024QUB(p1, p2, p3);
	}

	public void _0024uXd(int p1, int p2, List<BagItem> p3)
	{
		if (p3 != null && p3.Count > 0)
		{
			_0024Aeb._0024Rud(p3, GameFunctionType.GameFunctionType_GDTribulation);
		}
		_0024rUB(p1, p2);
	}

	public void _0024UXd(int p1, int p2)
	{
		_0024RUB(p1, p2);
	}

	public void _0024vXd(int p1, int p2, int p3)
	{
		_0024SUB(p1, p2, p3);
	}

	public void _0024VXd(int p1, int p2)
	{
		_0024tUB(p1, p2);
	}

	public void _0024wXd(int p1, int p2)
	{
		_0024TUB(p1, p2);
	}

	public void _0024WXd(int p1, int p2, int p3, bool p4)
	{
		_0024UUB(p1, p2, p3, p4);
	}

	public void _0024xXd(int p1, int p2, int p3, bool p4, List<int> p5)
	{
		_0024wUB(p1, p2, p3, p4, p5);
	}

	public void _0024XXd(int p1, int p2, List<int> p3)
	{
		_0024WUB(p1, p2, p3);
	}

	public void _0024yXd(int p1, List<BagItem> p2)
	{
		_0024Aeb._0024Rud(p2, GameFunctionType.GameFunctionType_GDTribulation);
		ConfigDataGDTribulationChallengeInfo configDataGDTribulationChallengeInfo = _0024XUB();
		if (configDataGDTribulationChallengeInfo != null)
		{
			_0024aeb._0024XAE(configDataGDTribulationChallengeInfo.ActivityId, p1);
		}
	}

	public void _0024YXd(int p1, int p2)
	{
		_0024aeb._0024wAE(p1, p2);
	}

	public GDTribulationEntryInfo _0024zXd(int p1)
	{
		return _0024aeb._0024lAE(p1);
	}

	public GDTribulationEntryInfo _0024ZXd()
	{
		return _0024kUB();
	}

	public GDTribulationEntryInfo _0024ayd(int p1)
	{
		int p2 = 0;
		if (!_0024KUB(p1, out p2))
		{
			return null;
		}
		return _0024zXd(p1);
	}

	public GDTribulationLevelInfo _0024Ayd(int p1, int p2)
	{
		return _0024aeb._0024sAE(p1, p2);
	}

	public int _0024byd()
	{
		return _0024nUB();
	}

	public int _0024Byd()
	{
		return _0024NUB();
	}

	public int _0024cyd()
	{
		return _0024oUB();
	}

	public bool _0024Cyd(int p1, out int p2, out int p3, out Dictionary<int, int> p4)
	{
		p2 = 0;
		p3 = 0;
		p4 = new Dictionary<int, int>();
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024aeb._0024lAE(p1);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null || gDTribulationEntryInfo.Config.FaBaoSetupCfg == null)
		{
			return false;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(gDTribulationEntryInfo.Config.FaBaoSetupCfg.FaBaoId);
		if (configDataFaBaoInfo == null || configDataFaBaoInfo.SoulSlotInfos.Count <= 0)
		{
			return false;
		}
		p2 = gDTribulationEntryInfo.Config.FaBaoSetupCfg.FaBaoId;
		p3 = gDTribulationEntryInfo.FaBaoLevel;
		int num = _0024Eyd(gDTribulationEntryInfo, GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_SlotLevel);
		if (num > 0)
		{
			ConfigDataFaBaoSoulSlotInfo soulSlotInfo = configDataFaBaoInfo.GetSoulSlotInfo(0);
			p4.set_Item(soulSlotInfo.ID, num);
		}
		return true;
	}

	public bool _0024STd(BattleType p1, List<int> p2)
	{
		return false;
	}

	public bool _0024tTd(BattleType p1)
	{
		return true;
	}

	public void _0024TTd(BattleType p1, bool p2, ref bool p3, List<int> p4)
	{
	}

	public bool _0024uTd(BattleType p1, int p2)
	{
		if (p1 != BattleType.BattleType_GDTribulation)
		{
			return true;
		}
		int p3 = _0024nUB();
		int p4 = _0024NUB();
		if (_0024LUB(p3, p4) && _0024eyd(p2))
		{
			return false;
		}
		return true;
	}

	public void _0024dyd(PlayerTeamBattleFormationInfo p1, ConfigDataBattleSceneInfo p2)
	{
		if (p1 == null || !_0024kjB(p2, out var p3, out var p4, out var p5))
		{
			return;
		}
		for (int num = p1.m_members.Count - 1; num >= 0; num--)
		{
			PlayerTeamBattleFormationInfo.Item item = p1.m_members.get_Item(num);
			bool num2 = item.m_charIntanceInfo != null && item.m_charIntanceInfo.m_charId == p3;
			bool flag = item.m_location.HasValue && Grid2D._0024hFb(item.m_location.Value, p4);
			if (num2 | flag)
			{
				p1.m_members.RemoveAt(num);
			}
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p3);
		if (configDataCharacterInfo != null)
		{
			p1.m_members.Insert(0, new PlayerTeamBattleFormationInfo.Item
			{
				m_charIntanceInfo = p5._0024OMD(),
				m_actionValue = configDataCharacterInfo.InitActionValue,
				m_location = p4
			});
		}
	}

	public bool _0024Dyd(ConfigDataBattleSceneInfo p1, out int p2, out Grid2D p3)
	{
		IStaticActor p4;
		return _0024kjB(p1, out p2, out p3, out p4);
	}

	public bool _0024eyd(int p1)
	{
		if (m_compBattleBase == null || m_compBattleBase._0024kKd() != BattleType.BattleType_GDTribulation)
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024aeb?._0024lAE(_0024nUB());
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null || !_0024LUB(_0024nUB(), _0024NUB()))
		{
			return false;
		}
		ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderInfo(gDTribulationEntryInfo.LeaderCharId);
		if (configDataGDTribulationLeaderInfo != null)
		{
			return configDataGDTribulationLeaderInfo.CharId == p1;
		}
		return false;
	}

	private bool _0024kjB(ConfigDataBattleSceneInfo p1, out int p2, out Grid2D p3, out IStaticActor p4)
	{
		p2 = 0;
		p3 = Grid2D.Null;
		p4 = null;
		if (m_compBattleBase == null || m_compBattleBase._0024kKd() != BattleType.BattleType_GDTribulation)
		{
			return false;
		}
		if (p1 == null)
		{
			return false;
		}
		int p5 = _0024nUB();
		int num = _0024NUB();
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024aeb?._0024lAE(p5);
		if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.Config == null || !gDTribulationEntryInfo.Config.IsSupportLeader())
		{
			return false;
		}
		if (!_0024LUB(p5, num))
		{
			return false;
		}
		ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderInfo(gDTribulationEntryInfo.LeaderCharId);
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(num);
		if (configDataGDTribulationLeaderInfo == null || configDataGDTribulationLevelInfo == null || configDataGDTribulationLevelInfo.LeaderFormationPos < 0 || configDataGDTribulationLevelInfo.LeaderFormationPos >= p1.AttackTeamFormationGrids.Count)
		{
			return false;
		}
		p2 = configDataGDTribulationLeaderInfo.CharId;
		ConfActorPose confActorPose = p1.AttackTeamFormationGrids.get_Item(configDataGDTribulationLevelInfo.LeaderFormationPos);
		p3 = new Grid2D(confActorPose.X, confActorPose.Y);
		p4 = _0024lVD(p5, p2);
		if (p4 != null)
		{
			return p4._0024OMD() != null;
		}
		return false;
	}
}
