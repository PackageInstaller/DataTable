using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompBossChallengeBase : GamePlayerCompBase, IGamePlayerCompBossChallengeBase, IGamePlayerComp, IGamePlayerBossChallengeBase, ICustomizedProviderForBattle
{
	private IGamePlayerCompEventPipeBase _0024hIb;

	private IGamePlayerCompBattleBase _0024HIb;

	private IBossChallengeDataContainerBase _0024iIb;

	private IGamePlayerCompBasicCtxBase _0024IIb;

	private IGamePlayerCompFuncOpenBase _0024jIb;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected GamePlayerCompBossChallengeBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "BossChallenge";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024hIb = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024jIb = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024HIb = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		_0024IIb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024NrB()._0024aQD<GamePlayerCompBagBase>("Bag");
		_0024iIb = _0024NrB()._0024wrd();
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024HIb._0024Kld(this);
		return true;
	}

	public bool _0024VKD(int p1, out int p2)
	{
		if (!_0024jIb._0024dVD(GameFunctionType.GameFunctionType_BossChallengeBattle, out p2))
		{
			return false;
		}
		ConfigDataBossChallengeLevelInfo configDataBossChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeLevelInfo(p1);
		if (configDataBossChallengeLevelInfo == null)
		{
			p2 = 9201;
			return false;
		}
		ConfigDataBossChallengeEntryInfo configDataBossChallengeEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeEntryInfo(configDataBossChallengeLevelInfo.EntryId);
		if (configDataBossChallengeEntryInfo == null)
		{
			p2 = 9202;
			return false;
		}
		DateTime dateTime = _0024IIb._0024PUd();
		if (dateTime < configDataBossChallengeEntryInfo.StartTime || dateTime >= configDataBossChallengeEntryInfo.EndTime)
		{
			p2 = 9203;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p2 = 3001;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p2 = 8946;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024wKD(int p1)
	{
		ConfigDataBossChallengeLevelInfo configDataBossChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeLevelInfo(p1);
		_0024HIb._0024LKd(BattleType.BattleType_BossChallenge, p1, configDataBossChallengeLevelInfo.BattleSceneID);
	}

	public virtual void _0024XUd(bool p1, int p2, int p3, BattleResultStatInfo p4)
	{
		_0024HIb._0024rKd();
		if (p1)
		{
			_0024iIb._0024kve(p2);
		}
	}

	protected bool _0024MNB(int p1, int p2, int p3, HashSet<int> p4, out int p5, out int p6)
	{
		string text = _0024IIb._0024qkD();
		if (_0024iIb._0024lve(p1, p2, p3, p4))
		{
			_0024OrB("GamePlayerCompBossChallenge::ProcessScore update node info succ,userId:{0},entryId:{1},nodeId:{2},nodeScore:{3},usedCharIds:{4}", text, p1, p2, p3, string.Join(",", p4.Select((int num) => num.ToString()).ToArray()));
		}
		p5 = _0024iIb._0024mve(p1);
		p6 = _0024iIb._0024Mve(p1);
		if (p5 <= p6)
		{
			return false;
		}
		_0024iIb._0024nve(p1, p5);
		_0024hIb._0024StD(new GameEventDefault(GameEventIdDefine.BossChallengeEntryHistoryMaxScore, p1, _0024iIb._0024Mve(p1)));
		return true;
	}

	public void _0024WKD(int p1)
	{
		ConfigDataBossChallengeInfo configDataBossChallengeInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeInfo(p1);
		_0024iIb._0024Kve(configDataBossChallengeInfo.EntryId, p1);
	}

	public HashSet<int> _0024xKD(int p1, int p2)
	{
		return _0024iIb._0024Lve(p1, p2);
	}

	public int _0024XKD(int p1)
	{
		return _0024iIb._0024Mve(p1);
	}

	private IEnumerable<BattleType> _0024yKD()
	{
		return new List<BattleType> { BattleType.BattleType_BossChallenge };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Rld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yKD
		return this._0024yKD();
	}

	private bool _0024YKD(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YKD
		return this._0024YKD(p1, out p2);
	}

	private IEnumerable<int> _0024zKD(BattleType p1)
	{
		int p2 = _0024HIb._0024KKd(0);
		ConfigDataBossChallengeLevelInfo configDataBossChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeLevelInfo(p2);
		if (configDataBossChallengeLevelInfo != null)
		{
			return _0024xKD(configDataBossChallengeLevelInfo.EntryId, configDataBossChallengeLevelInfo.NodeId);
		}
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zKD
		return this._0024zKD(p1);
	}

	private BattleBase _0024ZKD(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZKD
		return this._0024ZKD(p1, p2);
	}

	private void _0024alD(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $alD
		this._0024alD(p1);
	}

	private void _0024AlD(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AlD
		this._0024AlD(p1, out p2);
	}

	private BattleCamp _0024blD(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $blD
		return this._0024blD(p1);
	}

	private bool _0024BlD(BattleType p1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BlD
		return this._0024BlD(p1);
	}

	private bool _0024clD(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $clD
		return this._0024clD(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024ClD(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ClD
		this._0024ClD(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024dlD(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dlD
		this._0024dlD(p1, ref p2, ref p3, p4);
	}

	private void _0024DlD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DlD
		this._0024DlD(p1, p2, ref p3, ref p4);
	}

	private void _0024elD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $elD
		this._0024elD(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024ElD(BattleType p1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ElD
		return this._0024ElD(p1);
	}
}
