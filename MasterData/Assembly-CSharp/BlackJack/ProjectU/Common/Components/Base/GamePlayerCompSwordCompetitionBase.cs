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

	private IGamePlayerCompConditionBase _0024xMb;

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
		m_dcBase = _0024kPB()._0024xLd();
		m_compBasicBase = _0024kPB()._0024ikD<GamePlayerCompBasicCtxBase>("BasicCtx");
		_0024xMb = _0024kPB()._0024ikD<GamePlayerCompConditionBase>("Condition");
		m_compBagBase = _0024kPB()._0024ikD<GamePlayerCompBagBase>("Bag");
		m_compPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		m_compBattleBase = _0024kPB()._0024ikD<GamePlayerCompBattleBase>("Battle");
		m_compCharBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compMissionBase = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		m_compPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBattleBase._0024gFd(this);
		_0024wGc();
		return true;
	}

	private void _0024wGc()
	{
		foreach (int allSwordCompetitionAchievement in ConfigDataLoader.Instance.GetAllSwordCompetitionAchievements())
		{
			m_compMissionBase._0024cSD(allSwordCompetitionAchievement, out var _, out var _);
		}
	}

	public bool _0024XwD(int _1, out int _1)
	{
		ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(_1);
		if (configDataSwordCompetitionPointInfo == null)
		{
			_1 = 12400;
			return false;
		}
		if (!_0024ywD(_1, out _1))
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
			int num = ((!m_dcBase._0024qBE(iD, _1)) ? configDataSwordCompetitionPointInfo.BattleInfo.FirstEnergySuccess : configDataSwordCompetitionPointInfo.BattleInfo.EnergySuccess);
			if (!m_compBasicBase._0024bDD(num))
			{
				_1 = 2005;
				return false;
			}
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		if (m_compPeakArenaBase != null && m_compPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024ywD(int _1, out int _1)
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
		if (!_0024WGc(configDataSwordCompetitionPointInfo.BelongChapterInfo, out _1))
		{
			return false;
		}
		int iD = configDataSwordCompetitionPointInfo.BelongChapterInfo.ID;
		if (configDataSwordCompetitionPointInfo.PrePointId != 0 && !m_dcBase._0024qBE(iD, configDataSwordCompetitionPointInfo.PrePointId))
		{
			_1 = 12403;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024YwD(int _1, out int _1)
	{
		ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(_1);
		if (configDataSwordCompetitionChapterInfo == null)
		{
			_1 = 12401;
			return false;
		}
		return _0024WGc(configDataSwordCompetitionChapterInfo, out _1);
	}

	public bool _0024zwD(int _1)
	{
		ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(_1);
		if (configDataSwordCompetitionPointInfo == null || configDataSwordCompetitionPointInfo.BelongChapterInfo == null)
		{
			return false;
		}
		int iD = configDataSwordCompetitionPointInfo.BelongChapterInfo.ID;
		return m_dcBase._0024qBE(iD, _1);
	}

	public void _0024cHe(int _1)
	{
		ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(_1);
		if (configDataSwordCompetitionPointInfo != null && configDataSwordCompetitionPointInfo.BelongChapterInfo != null)
		{
			int iD = configDataSwordCompetitionPointInfo.BelongChapterInfo.ID;
			m_dcBase._0024QBE(iD, _1);
		}
	}

	protected bool _0024WGc(ConfigDataSwordCompetitionChapterInfo _1, out int _1)
	{
		if (!_1.IsOpened)
		{
			_1 = 12402;
			return false;
		}
		return _0024xMb._0024kkD(_1.UnlockConditions, out _1);
	}

	public bool _0024ZwD(int _1, List<BagItem> _1, out int _1)
	{
		if (!_0024XwD(_1, out _1))
		{
			return false;
		}
		ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(_1);
		switch (configDataSwordCompetitionPointInfo.SwordCompetitionType)
		{
		case SwordCompetitionType.SwordCompetitionType_Dialog:
			if (!_0024zwD(_1))
			{
				_0024cHe(_1);
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SwordCompetitionPointCompleted, _1);
				m_compPipeBase._0024AnD(gameEventDefault);
				if (_1 != null && configDataSwordCompetitionPointInfo.DialogPointRewardDropId > 0 && !_0024CHe(configDataSwordCompetitionPointInfo.DialogPointRewardDropId, GameFunctionType.GameFunctionType_YiJianLu, _1, out _1))
				{
					return false;
				}
			}
			m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_YiJianLu, BattleControlType.BattleControlType_Mone, BattleResult.Win);
			break;
		case SwordCompetitionType.SwordCompetitionType_Battle:
			m_compBattleBase._0024Hfd(BattleType.BattleType_YiJianLu, _1, configDataSwordCompetitionPointInfo.BattleInfo.BattleSceneId, configDataSwordCompetitionPointInfo.SwordCompetitionBattleId);
			m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_YiJianLu, BattleControlType.BattleControlType_Mone, BattleResult.Start);
			break;
		}
		_1 = 0;
		return true;
	}

	protected virtual bool _0024CHe(int _1, GameFunctionType _1, List<BagItem> _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public int _0024aWD()
	{
		return m_dcBase._0024RBE();
	}

	public void _0024dHe(int _1, bool _1, List<int> _1, BattleRecord _1, BattleStatisticsInfo _1, List<int> _1)
	{
		ConfigDataSwordCompetitionBattleInfo battleInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(_1).BattleInfo;
		string text = battleInfo.ID.ToString();
		if (_1)
		{
			if (_0024zwD(_1))
			{
				if (battleInfo.EnergySuccess > 0)
				{
					m_compBasicBase._0024deD(-battleInfo.EnergySuccess, GameFunctionType.GameFunctionType_YiJianLu, _1: true, text);
				}
				if (battleInfo.PlayerExpReward > 0)
				{
					m_compBasicBase._0024CeD(battleInfo.PlayerExpReward, GameFunctionType.GameFunctionType_YiJianLu, text);
				}
				if (_1 != null && battleInfo.CharacterExpReward > 0)
				{
					foreach (int item in _1)
					{
						m_compCharBase._0024chD(item, battleInfo.CharacterExpReward, GameFunctionType.GameFunctionType_YiJianLu);
					}
				}
			}
			else
			{
				_0024cHe(_1);
				m_compBasicBase._0024deD(-battleInfo.FirstEnergySuccess, GameFunctionType.GameFunctionType_YiJianLu, _1: true, text);
				m_compBasicBase._0024CeD(battleInfo.FirstPlayerExpReward, GameFunctionType.GameFunctionType_YiJianLu, text);
				if (_1 != null)
				{
					foreach (int item2 in _1)
					{
						m_compCharBase._0024chD(item2, battleInfo.FirstCharacterExpReward, GameFunctionType.GameFunctionType_YiJianLu);
					}
				}
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SwordCompetitionPointCompleted, _1);
				m_compPipeBase._0024AnD(gameEventDefault);
			}
			if (_1 != null)
			{
				m_compBattleBase._0024aFd(BattleType.BattleType_YiJianLu, _1, _1);
			}
			if (_1 != null && _1.Count > 0)
			{
				foreach (int item3 in _1)
				{
					if (!m_compBattleBase._0024ufd(item3))
					{
						m_compBattleBase._0024Ufd(item3);
					}
				}
			}
		}
		else if (battleInfo.EnergyFail > 0)
		{
			m_compBasicBase._0024deD(-battleInfo.EnergyFail, GameFunctionType.GameFunctionType_YiJianLu, _1: true, text);
		}
		if (_1 != null)
		{
			m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_YiJianLu, _1.m_controlTypes.get_Item(0), _1 ? BattleResult.Win : BattleResult.Fail, _1, _1);
		}
		m_compBattleBase._0024nfd();
	}

	public int _0024DHe()
	{
		return m_dcBase._0024sBE().Count((SwordCompetitionChapterInfo swordCompetitionChapterInfo) => swordCompetitionChapterInfo._0024Nmb());
	}

	private IEnumerable<BattleType> _0024eHe()
	{
		return new List<BattleType> { BattleType.BattleType_YiJianLu };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024nFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eHe
		return this._0024eHe();
	}

	private bool _0024EHe(BattleType _1, out int _1)
	{
		if (_1 == BattleType.BattleType_YiJianLu)
		{
			int num = m_compBattleBase._0024Gfd(1);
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

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EHe
		return this._0024EHe(_1, out _1);
	}

	private IEnumerable<int> _0024fHe(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fHe
		return this._0024fHe(_1);
	}

	private BattleBase _0024FHe(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FHe
		return this._0024FHe(_1, _1);
	}

	private void _0024gHe(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gHe
		this._0024gHe(_1);
	}

	private void _0024GHe(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GHe
		this._0024GHe(_1, out _1);
	}

	private BattleCamp _0024hHe(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hHe
		return this._0024hHe(_1);
	}

	private bool _0024HHe(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HHe
		return this._0024HHe(_1);
	}

	private bool _0024iHe(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iHe
		return this._0024iHe(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024IHe(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IHe
		this._0024IHe(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024jHe(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jHe
		this._0024jHe(_1, ref _1, ref _1, _1);
	}

	private void _0024JHe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JHe
		this._0024JHe(_1, _1, ref _1, ref _1);
	}

	private void _0024kHe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kHe
		this._0024kHe(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024KHe(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KHe
		return this._0024KHe(_1);
	}
}
