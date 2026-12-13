using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ClientGameSession(ulong _1) : GameSessionBase(_1), IClientGameSession, IGameSession
{
	private readonly List<IBattleCommand> _0024EVA = new List<IBattleCommand>();

	private int _0024fVA;

	private readonly List<IClientGameSessionController> _0024FVA = new List<IClientGameSessionController>();

	private BattleBase _0024gVA;

	public override BattleBase _0024aed()
	{
		return _0024gVA;
	}

	protected override bool _0024bed(BattleType _1, int _1, List<PlayerTeamBattleFormationInfo> _1, int _1, List<PlayerEnvironmentInfo> _1 = null, List<int> _1 = null, List<int> _1 = null, List<int> _1 = null, Dictionary<GameInitParamType, int> _1 = null)
	{
		_0024gVA = _0024vnb(_1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		BattleBeginInfo battleBeginInfo = new BattleBeginInfo
		{
			m_randomSeed = _1
		};
		BattleInitInfo battleInitInfo = BattleInitInfoHelper._0024IYA(configDataBattleSceneInfo, _1, battleBeginInfo, null, null, _1, null, null, _1, _1, null, null, null, null, null);
		battleInitInfo.m_battleType = _1;
		battleInitInfo.m_playerTeamInputTimeOut = _0024Vnb(_1, _1);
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
		return _0024gVA._0024YXC(battleInitInfo);
	}

	protected override void _0024Bed(IEnumerable<GameSessionControllerInfo> _1)
	{
		foreach (GameSessionControllerInfo item2 in _1)
		{
			ClientGameSessionController item = new ClientGameSessionController(this, item2);
			_0024FVA.Add(item);
		}
	}

	public void _0024zed(IBattleCommand _1)
	{
		if (_0024fVA + 1 != _1._0024odd())
		{
			DebugUtility._0024Pdb("ClientGameSession::CommitBattleCommand Command:{0} LastStepNum:{1} CurStepNum:{2}", _1._0024Ndd(), _0024fVA, _1._0024odd());
		}
		if (_0024Zed(_1._0024Ndd(), out var _2))
		{
			_0024fVA = _1._0024odd();
			_0024EVA.Add(_1);
			DebugUtility._0024Odb("ClientGameSession::CommitBattleCommand Command:{0} ErrCode:{1}", _1._0024Ndd(), _2);
		}
		else
		{
			_0024fNb(_1._0024Ndd(), _2);
		}
	}

	protected virtual bool _0024Zed(IRawBattleCommand _1, out int _1)
	{
		return m_commandExecutor.CheckCommandExec(_1, out _1);
	}

	protected void _0024fNb(IRawBattleCommand _1, int _1)
	{
		DebugUtility._0024Pdb("Exec {0} fail errCode{1}", _1._0024ndd(), _1);
	}

	public IClientGameSessionController _0024Yed(string _1)
	{
		return _0024FVA.Find((IClientGameSessionController clientGameSessionController) => clientGameSessionController._0024aEd().BasicInfo.UserId == _1);
	}
}
