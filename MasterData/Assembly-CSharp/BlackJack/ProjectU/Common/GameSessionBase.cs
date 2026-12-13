using System.Collections.Generic;
using BattleCommandSync.BattleCommand;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class GameSessionBase : IGameSession
{
	private readonly ulong _0024WvA;

	private GameSessionInitInfo _0024xvA;

	protected BattleCommandExecutor m_commandExecutor;

	protected GameSessionBase(ulong _1)
	{
		_0024WvA = _1;
	}

	public virtual bool _0024Aed(GameSessionInitInfo _1)
	{
		_0024xvA = _1;
		if (!_0024bed(_1.BattleType, _1.BattleSceneId, _1.Formations, _1.BattleRandomSeed, _1.PlayerEnvInfos, _1.BattleParams, _1.AttackBattleAssistIds, _1.DefendBattleAssistIds, _1.BattleParamExts))
		{
			DebugUtility._0024Pdb("InitBattle Fail");
		}
		_0024Bed(_1.ControllerInfos);
		m_commandExecutor = new BattleCommandExecutor(_0024aed());
		return true;
	}

	public GameSessionInitInfo _0024ZDd()
	{
		return _0024xvA;
	}

	public abstract BattleBase _0024aed();

	public ulong _0024zDd()
	{
		return _0024WvA;
	}

	protected abstract bool _0024bed(BattleType _1, int _1, List<PlayerTeamBattleFormationInfo> _1, int _1, List<PlayerEnvironmentInfo> _1 = null, List<int> _1 = null, List<int> _1 = null, List<int> _1 = null, Dictionary<GameInitParamType, int> _1 = null);

	protected abstract void _0024Bed(IEnumerable<GameSessionControllerInfo> _1);

	protected BattleBase _0024vnb(BattleType _1)
	{
		if (_1._0024Eeb())
		{
			return new Battle4PeakArena(_1);
		}
		if (_1._0024geb())
		{
			return new Battle4PVPSouShen(_1);
		}
		if (_1._0024Geb())
		{
			return new Battle4PVPLobby(_1);
		}
		return new Battle4MultiPlayer(_1);
	}

	protected uint _0024Vnb(BattleType _1, List<int> _1)
	{
		if (_1._0024Eeb())
		{
			if (_1 != null && _1.Count > 0)
			{
				if (_1._0024feb())
				{
					return (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaPlayerControllerInputTimeOut) * 1000);
				}
				int num = _1.get_Item(0);
				if (num._0024Heb())
				{
					return (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PlayOffPlayerControllerInputTimeOut) * 1000);
				}
				if (num._0024Ieb())
				{
					return (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleInviteControllerInputTimeOut) * 1000);
				}
			}
			return (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaPlayerControllerInputTimeOut) * 1000);
		}
		if (_1 == BattleType.BattleType_ArenaBattle)
		{
			return (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleInviteControllerInputTimeOut) * 1000);
		}
		if (_1._0024geb())
		{
			return (uint)(ConfigDataSouShenPVPConstInfo.ConstValue.TeamInputTimeout * 1000);
		}
		if (_1._0024Geb())
		{
			return (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaPlayerControllerInputTimeOut) * 1000);
		}
		return (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PlayerControllerInputTimeOut) * 1000);
	}
}
