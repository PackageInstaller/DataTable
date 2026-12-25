using System.Collections.Generic;
using BattleCommandSync.BattleCommand;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class GameSessionBase : IGameSession
{
	private readonly ulong _0024jXA;

	private GameSessionInitInfo _0024JXA;

	protected BattleCommandExecutor m_commandExecutor;

	protected GameSessionBase(ulong p1)
	{
		_0024jXA = p1;
	}

	public virtual bool _0024EJd(GameSessionInitInfo p1)
	{
		_0024JXA = p1;
		if (!_0024fJd(p1.BattleType, p1.BattleSceneId, p1.Formations, p1.BattleRandomSeed, p1.PlayerEnvInfos, p1.BattleParams, p1.AttackBattleAssistIds, p1.DefendBattleAssistIds, p1.BattleParamExts))
		{
			DebugUtility._0024WDb("InitBattle Fail");
		}
		_0024FJd(p1.ControllerInfos);
		m_commandExecutor = new BattleCommandExecutor(_0024eJd());
		return true;
	}

	public GameSessionInitInfo _0024DJd()
	{
		return _0024JXA;
	}

	public abstract BattleBase _0024eJd();

	public ulong _0024dJd()
	{
		return _0024jXA;
	}

	protected abstract bool _0024fJd(BattleType p1, int p2, List<PlayerTeamBattleFormationInfo> p3, int p4, List<PlayerEnvironmentInfo> p5 = null, List<int> p6 = null, List<int> p7 = null, List<int> p8 = null, Dictionary<GameInitParamType, int> p9 = null);

	protected abstract void _0024FJd(IEnumerable<GameSessionControllerInfo> p1);

	protected BattleBase _0024Eob(BattleType p1)
	{
		if (p1._0024LEb())
		{
			return new Battle4PeakArena(p1);
		}
		if (p1._0024nEb())
		{
			return new Battle4PVPSouShen(p1);
		}
		if (p1._0024NEb())
		{
			return new Battle4PVPLobby(p1);
		}
		return new Battle4MultiPlayer(p1);
	}

	protected uint _0024fob(BattleType p1, List<int> p2)
	{
		if (p1._0024LEb())
		{
			if (p2 != null && p2.Count > 0)
			{
				if (p1._0024mEb())
				{
					return (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaPlayerControllerInputTimeOut) * 1000);
				}
				int p3 = p2.get_Item(0);
				if (p3._0024OEb())
				{
					return (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PlayOffPlayerControllerInputTimeOut) * 1000);
				}
				if (p3._0024PEb())
				{
					return (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleInviteControllerInputTimeOut) * 1000);
				}
			}
			return (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaPlayerControllerInputTimeOut) * 1000);
		}
		if (p1 == BattleType.BattleType_ArenaBattle)
		{
			return (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleInviteControllerInputTimeOut) * 1000);
		}
		if (p1._0024nEb())
		{
			return (uint)(ConfigDataSouShenPVPConstInfo.ConstValue.TeamInputTimeout * 1000);
		}
		if (p1._0024NEb())
		{
			return (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaPlayerControllerInputTimeOut) * 1000);
		}
		return (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PlayerControllerInputTimeOut) * 1000);
	}
}
