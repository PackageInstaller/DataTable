using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ClientGameSession(ulong p1) : GameSessionBase(p1), IClientGameSession, IGameSession
{
	private readonly List<IBattleCommand> _0024rXA = new List<IBattleCommand>();

	private int _0024RXA;

	private readonly List<IClientGameSessionController> _0024sXA = new List<IClientGameSessionController>();

	private BattleBase _0024SXA;

	public override BattleBase _0024eJd()
	{
		return _0024SXA;
	}

	protected override bool _0024fJd(BattleType p1, int p2, List<PlayerTeamBattleFormationInfo> p3, int p4, List<PlayerEnvironmentInfo> p5 = null, List<int> p6 = null, List<int> p7 = null, List<int> p8 = null, Dictionary<GameInitParamType, int> p9 = null)
	{
		_0024SXA = _0024Eob(p1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p2);
		BattleBeginInfo p10 = new BattleBeginInfo
		{
			m_randomSeed = p4
		};
		BattleInitInfo battleInitInfo = BattleInitInfoHelper._0024ezA(configDataBattleSceneInfo, p3, p10, null, null, p5, null, null, p7, p8, null, null, null, null, null);
		battleInitInfo.m_battleType = p1;
		battleInitInfo.m_playerTeamInputTimeOut = _0024fob(p1, p6);
		if (p6 != null && p6.Count > 0)
		{
			battleInitInfo.m_battleParams.AddRange(p6);
		}
		if (p9 != null)
		{
			foreach (KeyValuePair<GameInitParamType, int> item in p9)
			{
				battleInitInfo.m_battleParamExts.set_Item(item.Key, item.Value);
			}
		}
		return _0024SXA._0024CDd(battleInitInfo);
	}

	protected override void _0024FJd(IEnumerable<GameSessionControllerInfo> p1)
	{
		foreach (GameSessionControllerInfo item2 in p1)
		{
			ClientGameSessionController item = new ClientGameSessionController(this, item2);
			_0024sXA.Add(item);
		}
	}

	public void _0024dkd(IBattleCommand p1)
	{
		if (_0024RXA + 1 != p1._0024sId())
		{
			DebugUtility._0024WDb("ClientGameSession::CommitBattleCommand Command:{0} LastStepNum:{1} CurStepNum:{2}", p1._0024RId(), _0024RXA, p1._0024sId());
		}
		if (_0024Dkd(p1._0024RId(), out var p2))
		{
			_0024RXA = p1._0024sId();
			_0024rXA.Add(p1);
			DebugUtility._0024VDb("ClientGameSession::CommitBattleCommand Command:{0} ErrCode:{1}", p1._0024RId(), p2);
		}
		else
		{
			_0024Oob(p1._0024RId(), p2);
		}
	}

	protected virtual bool _0024Dkd(IRawBattleCommand p1, out int p2)
	{
		return m_commandExecutor.CheckCommandExec(p1, out p2);
	}

	protected void _0024Oob(IRawBattleCommand p1, int p2)
	{
		DebugUtility._0024WDb("Exec {0} fail errCode{1}", p1._0024rId(), p2);
	}

	public IClientGameSessionController _0024Ckd(string p1)
	{
		return _0024sXA.Find((IClientGameSessionController clientGameSessionController) => clientGameSessionController._0024ekd().BasicInfo.UserId == p1);
	}
}
