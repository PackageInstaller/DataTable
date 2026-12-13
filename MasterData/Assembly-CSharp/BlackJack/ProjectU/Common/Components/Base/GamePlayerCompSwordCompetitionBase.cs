using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompSwordCompetitionBase : GamePlayerCompBase, IGamePlayerCompSwordCompetitionBase, IGamePlayerComp, IGamePlayerSwordCompetitionBase, ICustomizedProviderForBattle
{
	protected ISwordCompetitionDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	private IGamePlayerCompConditionBase _0024Xpb;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompPeakArenaBase m_compPeakArenaBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompCharacterBase m_compCharBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompSwordCompetitionBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "SwordCompetition";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024fQB()._0024aQd();
		m_compBasicBase = _0024fQB()._0024ypD<GamePlayerCompBasicCtxBase>("BasicCtx");
		_0024Xpb = _0024fQB()._0024ypD<GamePlayerCompConditionBase>("Condition");
		m_compBagBase = _0024fQB()._0024ypD<GamePlayerCompBagBase>("Bag");
		m_compPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		m_compBattleBase = _0024fQB()._0024ypD<GamePlayerCompBattleBase>("Battle");
		m_compCharBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compMissionBase = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		m_compPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBattleBase._0024Ikd(this);
		_0024Vjc();
		return true;
	}

	private void _0024Vjc()
	{
		foreach (int allSwordCompetitionAchievement in ConfigDataLoader.Instance.GetAllSwordCompetitionAchievements())
		{
			m_compMissionBase._0024TXD(allSwordCompetitionAchievement, out var _, out var _);
		}
	}

	public bool _0024pBe(int _1, out int _1)
	{
		ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(_1);
		if (configDataSwordCompetitionPointInfo == null)
		{
			_1 = 12400;
			return false;
		}
		if (!_0024PBe(_1, out _1))
		{
			return false;
		}
		if (configDataSwordCompetitionPointInfo.SwordCompetitionType == SwordCompetitionType.SwordCompetitionType_Battle)
		{
			if (configDataSwordCompetitionPointInfo.BattleInfo == null)
			{
				_1 = 12404;
				return false;
			}
			int iD = configDataSwordCompetitionPointInfo.BelongChapterInfo.ID;
			int num = ((!m_dcBase._0024YiE(iD, _1)) ? configDataSwordCompetitionPointInfo.BattleInfo.FirstEnergySuccess : configDataSwordCompetitionPointInfo.BattleInfo.EnergySuccess);
			if (!m_compBasicBase._0024ZiD(num))
			{
				_1 = 2005;
				return false;
			}
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		if (m_compPeakArenaBase != null && m_compPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024PBe(int _1, out int _1)
	{
		ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(_1);
		if (configDataSwordCompetitionPointInfo == null)
		{
			_1 = 12400;
			return false;
		}
		if (configDataSwordCompetitionPointInfo.BelongChapterInfo == null)
		{
			_1 = 12401;
			return false;
		}
		if (!_0024wjc(configDataSwordCompetitionPointInfo.BelongChapterInfo, out _1))
		{
			return false;
		}
		int iD = configDataSwordCompetitionPointInfo.BelongChapterInfo.ID;
		if (configDataSwordCompetitionPointInfo.PrePointId != 0 && !m_dcBase._0024YiE(iD, configDataSwordCompetitionPointInfo.PrePointId))
		{
			_1 = 12403;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024qBe(int _1, out int _1)
	{
		ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(_1);
		if (configDataSwordCompetitionChapterInfo == null)
		{
			_1 = 12401;
			return false;
		}
		return _0024wjc(configDataSwordCompetitionChapterInfo, out _1);
	}

	public bool _0024QBe(int _1)
	{
		ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(_1);
		if (configDataSwordCompetitionPointInfo == null || configDataSwordCompetitionPointInfo.BelongChapterInfo == null)
		{
			return false;
		}
		int iD = configDataSwordCompetitionPointInfo.BelongChapterInfo.ID;
		return m_dcBase._0024YiE(iD, _1);
	}

	public void _0024oNe(int _1)
	{
		ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(_1);
		if (configDataSwordCompetitionPointInfo != null && configDataSwordCompetitionPointInfo.BelongChapterInfo != null)
		{
			int iD = configDataSwordCompetitionPointInfo.BelongChapterInfo.ID;
			m_dcBase._0024ziE(iD, _1);
		}
	}

	protected bool _0024wjc(ConfigDataSwordCompetitionChapterInfo _1, out int _1)
	{
		if (!_1.IsOpened)
		{
			_1 = 12402;
			return false;
		}
		return _0024Xpb._0024aPD(_1.UnlockConditions, out _1);
	}

	public bool _0024rBe(int _1, List<BagItem> _1, out int _1)
	{
		if (!_0024pBe(_1, out _1))
		{
			return false;
		}
		ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(_1);
		switch (configDataSwordCompetitionPointInfo.SwordCompetitionType)
		{
		case SwordCompetitionType.SwordCompetitionType_Dialog:
			if (!_0024QBe(_1))
			{
				_0024oNe(_1);
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SwordCompetitionPointCompleted, _1);
				m_compPipeBase._0024QsD(gameEventDefault);
				if (_1 != null && configDataSwordCompetitionPointInfo.DialogPointRewardDropId > 0 && !_0024ONe(configDataSwordCompetitionPointInfo.DialogPointRewardDropId, GameFunctionType.GameFunctionType_YiJianLu, _1, out _1))
				{
					return false;
				}
			}
			m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_YiJianLu, BattleControlType.BattleControlType_Mone, BattleResult.Win);
			break;
		case SwordCompetitionType.SwordCompetitionType_Battle:
			m_compBattleBase._0024JJd(BattleType.BattleType_YiJianLu, _1, configDataSwordCompetitionPointInfo.BattleInfo.BattleSceneId, configDataSwordCompetitionPointInfo.SwordCompetitionBattleId);
			m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_YiJianLu, BattleControlType.BattleControlType_Mone, BattleResult.Start);
			break;
		}
		_1 = 0;
		return true;
	}

	protected virtual bool _0024ONe(int _1, GameFunctionType _1, List<BagItem> _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public int _0024RBe()
	{
		return m_dcBase._0024aIE();
	}

	public void _0024pNe(int _1, bool _1, List<int> _1, BattleRecord _1, BattleStatisticsInfo _1, List<int> _1)
	{
		ConfigDataSwordCompetitionBattleInfo battleInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(_1).BattleInfo;
		string text = battleInfo.ID.ToString();
		if (_1)
		{
			if (_0024QBe(_1))
			{
				if (battleInfo.EnergySuccess > 0)
				{
					m_compBasicBase._0024BjD(-battleInfo.EnergySuccess, GameFunctionType.GameFunctionType_YiJianLu, _1: true, text);
				}
				if (battleInfo.PlayerExpReward > 0)
				{
					m_compBasicBase._0024bjD(battleInfo.PlayerExpReward, GameFunctionType.GameFunctionType_YiJianLu, text);
				}
				if (_1 != null && battleInfo.CharacterExpReward > 0)
				{
					foreach (int item in _1)
					{
						m_compCharBase._0024smD(item, battleInfo.CharacterExpReward, GameFunctionType.GameFunctionType_YiJianLu);
					}
				}
			}
			else
			{
				_0024oNe(_1);
				m_compBasicBase._0024BjD(-battleInfo.FirstEnergySuccess, GameFunctionType.GameFunctionType_YiJianLu, _1: true, text);
				m_compBasicBase._0024bjD(battleInfo.FirstPlayerExpReward, GameFunctionType.GameFunctionType_YiJianLu, text);
				if (_1 != null)
				{
					foreach (int item2 in _1)
					{
						m_compCharBase._0024smD(item2, battleInfo.FirstCharacterExpReward, GameFunctionType.GameFunctionType_YiJianLu);
					}
				}
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SwordCompetitionPointCompleted, _1);
				m_compPipeBase._0024QsD(gameEventDefault);
			}
			if (_1 != null)
			{
				m_compBattleBase._0024Ckd(BattleType.BattleType_YiJianLu, _1, _1);
			}
			if (_1 != null && _1.Count > 0)
			{
				foreach (int item3 in _1)
				{
					if (!m_compBattleBase._0024wJd(item3))
					{
						m_compBattleBase._0024WJd(item3);
					}
				}
			}
		}
		else if (battleInfo.EnergyFail > 0)
		{
			m_compBasicBase._0024BjD(-battleInfo.EnergyFail, GameFunctionType.GameFunctionType_YiJianLu, _1: true, text);
		}
		if (_1 != null)
		{
			m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_YiJianLu, _1.m_controlTypes.get_Item(0), _1 ? BattleResult.Win : BattleResult.Fail, _1, _1);
		}
		m_compBattleBase._0024pJd();
	}

	public int _0024PNe()
	{
		return m_dcBase._0024AIE().Count((SwordCompetitionChapterInfo swordCompetitionChapterInfo) => swordCompetitionChapterInfo._0024rmb());
	}

	private IEnumerable<BattleType> _0024qNe()
	{
		return new List<BattleType> { BattleType.BattleType_YiJianLu };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Pkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qNe
		return this._0024qNe();
	}

	private bool _0024QNe(BattleType _1, out int _1)
	{
		if (_1 == BattleType.BattleType_YiJianLu)
		{
			int num = m_compBattleBase._0024IJd(1);
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(num);
			if (configDataBattleSceneInfo != null && !configDataBattleSceneInfo.IsSkipInit)
			{
				_1 = 0;
				return true;
			}
		}
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QNe
		return this._0024QNe(_1, out _1);
	}

	private IEnumerable<int> _0024rNe(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rNe
		return this._0024rNe(_1);
	}

	private BattleBase _0024RNe(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RNe
		return this._0024RNe(_1, _1);
	}

	private void _0024sNe(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sNe
		this._0024sNe(_1);
	}

	private void _0024SNe(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SNe
		this._0024SNe(_1, out _1);
	}

	private BattleCamp _0024tNe(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tNe
		return this._0024tNe(_1);
	}

	private bool _0024TNe(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $TNe
		return this._0024TNe(_1);
	}

	private bool _0024uNe(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uNe
		return this._0024uNe(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024UNe(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $UNe
		this._0024UNe(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024vNe(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vNe
		this._0024vNe(_1, ref _1, ref _1, _1);
	}

	private void _0024VNe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VNe
		this._0024VNe(_1, _1, ref _1, ref _1);
	}

	private void _0024wNe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wNe
		this._0024wNe(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024WNe(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WNe
		return this._0024WNe(_1);
	}
}
