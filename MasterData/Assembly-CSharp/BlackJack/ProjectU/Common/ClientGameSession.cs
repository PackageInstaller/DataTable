using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ClientGameSession(ulong _1) : GameSessionBase(_1), IClientGameSession, IGameSession
{
	private readonly List<IBattleCommand> _0024VxA = new List<IBattleCommand>();

	private int _0024wxA;

	private readonly List<IClientGameSessionController> _0024WxA = new List<IClientGameSessionController>();

	private BattleBase _0024xxA;

	public override BattleBase _0024cId()
	{
		return _0024xxA;
	}

	protected override bool _0024dId(BattleType _1, int _1, List<PlayerTeamBattleFormationInfo> _1, int _1, List<PlayerEnvironmentInfo> _1 = null, List<int> _1 = null, List<int> _1 = null, List<int> _1 = null, Dictionary<GameInitParamType, int> _1 = null)
	{
		_0024xxA = _0024Ynb(_1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		BattleBeginInfo battleBeginInfo = new BattleBeginInfo
		{
			m_randomSeed = _1
		};
		BattleInitInfo battleInitInfo = BattleInitInfoHelper._0024JYA(configDataBattleSceneInfo, _1, battleBeginInfo, null, null, _1, null, null, _1, _1, null, null, null, null, null);
		battleInitInfo.m_battleType = _1;
		battleInitInfo.m_playerTeamInputTimeOut = _0024znb(_1, _1);
		if (_1 != null && _1.Count > 0)
		{
			battleInitInfo.m_battleParams.AddRange(_1);
		}
		if (_1 != null)
		{
			foreach (KeyValuePair<GameInitParamType, int> item in _1)
			{
				battleInitInfo.m_battleParamExts.set_Item(item.Key, item.Value);
			}
		}
		return _0024xxA._0024ACd(battleInitInfo);
	}

	protected override void _0024DId(IEnumerable<GameSessionControllerInfo> _1)
	{
		foreach (GameSessionControllerInfo item2 in _1)
		{
			ClientGameSessionController item = new ClientGameSessionController(this, item2);
			_0024WxA.Add(item);
		}
	}

	public void _0024bjd(IBattleCommand _1)
	{
		if (_0024wxA + 1 != _1._0024qHd())
		{
			DebugUtility._0024rdb("ClientGameSession::CommitBattleCommand Command:{0} LastStepNum:{1} CurStepNum:{2}", _1._0024PHd(), _0024wxA, _1._0024qHd());
		}
		if (_0024Bjd(_1._0024PHd(), out var _2))
		{
			_0024wxA = _1._0024qHd();
			_0024VxA.Add(_1);
			DebugUtility._0024qdb("ClientGameSession::CommitBattleCommand Command:{0} ErrCode:{1}", _1._0024PHd(), _2);
		}
		else
		{
			_0024INb(_1._0024PHd(), _2);
		}
	}

	protected virtual bool _0024Bjd(IRawBattleCommand _1, out int _1)
	{
		return m_commandExecutor.CheckCommandExec(_1, out _1);
	}

	protected void _0024INb(IRawBattleCommand _1, int _1)
	{
		DebugUtility._0024rdb("Exec {0} fail errCode{1}", _1._0024pHd(), _1);
	}

	public IClientGameSessionController _0024Ajd(string _1)
	{
		return _0024WxA.Find((IClientGameSessionController clientGameSessionController) => clientGameSessionController._0024cjd().BasicInfo.UserId == _1);
	}
}
