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

	private IGamePlayerCompConditionBase _0024vPb;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompPeakArenaBase m_compPeakArenaBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompCharacterBase m_compCharBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompSwordCompetitionBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		m_dcBase = _0024NrB()._0024cRd();
		m_compBasicBase = _0024NrB()._0024aQD<GamePlayerCompBasicCtxBase>("BasicCtx");
		_0024vPb = _0024NrB()._0024aQD<GamePlayerCompConditionBase>("Condition");
		m_compBagBase = _0024NrB()._0024aQD<GamePlayerCompBagBase>("Bag");
		m_compPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		m_compBattleBase = _0024NrB()._0024aQD<GamePlayerCompBattleBase>("Battle");
		m_compCharBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		m_compPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBattleBase._0024Kld(this);
		_0024Jkc();
		return true;
	}

	private void _0024Jkc()
	{
		foreach (int allSwordCompetitionAchievement in ConfigDataLoader.Instance.GetAllSwordCompetitionAchievements())
		{
			m_compMissionBase._0024VYD(allSwordCompetitionAchievement, out var _, out var _);
		}
	}

	public bool _0024rCe(int p1, out int p2)
	{
		ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(p1);
		if (configDataSwordCompetitionPointInfo == null)
		{
			p2 = 12400;
			return false;
		}
		if (!_0024RCe(p1, out p2))
		{
			return false;
		}
		if (configDataSwordCompetitionPointInfo.SwordCompetitionType == SwordCompetitionType.SwordCompetitionType_Battle)
		{
			if (configDataSwordCompetitionPointInfo.BattleInfo == null)
			{
				p2 = 12404;
				return false;
			}
			int iD = configDataSwordCompetitionPointInfo.BelongChapterInfo.ID;
			int p3 = ((!m_dcBase._0024pJE(iD, p1)) ? configDataSwordCompetitionPointInfo.BattleInfo.FirstEnergySuccess : configDataSwordCompetitionPointInfo.BattleInfo.EnergySuccess);
			if (!m_compBasicBase._0024BJD(p3))
			{
				p2 = 2005;
				return false;
			}
		}
		if (m_compBagBase._0024TiD())
		{
			p2 = 3001;
			return false;
		}
		if (m_compPeakArenaBase != null && m_compPeakArenaBase._0024cbe())
		{
			p2 = 8946;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024RCe(int p1, out int p2)
	{
		ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(p1);
		if (configDataSwordCompetitionPointInfo == null)
		{
			p2 = 12400;
			return false;
		}
		if (configDataSwordCompetitionPointInfo.BelongChapterInfo == null)
		{
			p2 = 12401;
			return false;
		}
		if (!_0024kkc(configDataSwordCompetitionPointInfo.BelongChapterInfo, out p2))
		{
			return false;
		}
		int iD = configDataSwordCompetitionPointInfo.BelongChapterInfo.ID;
		if (configDataSwordCompetitionPointInfo.PrePointId != 0 && !m_dcBase._0024pJE(iD, configDataSwordCompetitionPointInfo.PrePointId))
		{
			p2 = 12403;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024sCe(int p1, out int p2)
	{
		ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(p1);
		if (configDataSwordCompetitionChapterInfo == null)
		{
			p2 = 12401;
			return false;
		}
		return _0024kkc(configDataSwordCompetitionChapterInfo, out p2);
	}

	public bool _0024SCe(int p1)
	{
		ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(p1);
		if (configDataSwordCompetitionPointInfo == null || configDataSwordCompetitionPointInfo.BelongChapterInfo == null)
		{
			return false;
		}
		int iD = configDataSwordCompetitionPointInfo.BelongChapterInfo.ID;
		return m_dcBase._0024pJE(iD, p1);
	}

	public void _0024dpe(int p1)
	{
		ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(p1);
		if (configDataSwordCompetitionPointInfo != null && configDataSwordCompetitionPointInfo.BelongChapterInfo != null)
		{
			int iD = configDataSwordCompetitionPointInfo.BelongChapterInfo.ID;
			m_dcBase._0024PJE(iD, p1);
		}
	}

	protected bool _0024kkc(ConfigDataSwordCompetitionChapterInfo p1, out int p2)
	{
		if (!p1.IsOpened)
		{
			p2 = 12402;
			return false;
		}
		return _0024vPb._0024cQD(p1.UnlockConditions, out p2);
	}

	public bool _0024tCe(int p1, List<BagItem> p2, out int p3)
	{
		if (!_0024rCe(p1, out p3))
		{
			return false;
		}
		ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(p1);
		switch (configDataSwordCompetitionPointInfo.SwordCompetitionType)
		{
		case SwordCompetitionType.SwordCompetitionType_Dialog:
			if (!_0024SCe(p1))
			{
				_0024dpe(p1);
				GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.SwordCompetitionPointCompleted, p1);
				m_compPipeBase._0024StD(p4);
				if (p2 != null && configDataSwordCompetitionPointInfo.DialogPointRewardDropId > 0 && !_0024Dpe(configDataSwordCompetitionPointInfo.DialogPointRewardDropId, GameFunctionType.GameFunctionType_YiJianLu, p2, out p3))
				{
					return false;
				}
			}
			m_operateLog.OutputFightOperateLog(p1, BattleType.BattleType_YiJianLu, BattleControlType.BattleControlType_Mone, BattleResult.Win);
			break;
		case SwordCompetitionType.SwordCompetitionType_Battle:
			m_compBattleBase._0024LKd(BattleType.BattleType_YiJianLu, p1, configDataSwordCompetitionPointInfo.BattleInfo.BattleSceneId, configDataSwordCompetitionPointInfo.SwordCompetitionBattleId);
			m_operateLog.OutputFightOperateLog(p1, BattleType.BattleType_YiJianLu, BattleControlType.BattleControlType_Mone, BattleResult.Start);
			break;
		}
		p3 = 0;
		return true;
	}

	protected virtual bool _0024Dpe(int p1, GameFunctionType p2, List<BagItem> p3, out int p4)
	{
		p4 = 0;
		return true;
	}

	public int _0024TCe()
	{
		return m_dcBase._0024QJE();
	}

	public void _0024epe(int p1, bool p2, List<int> p3, BattleRecord p4, BattleStatisticsInfo p5, List<int> p6)
	{
		ConfigDataSwordCompetitionBattleInfo battleInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(p1).BattleInfo;
		string text = battleInfo.ID.ToString();
		if (p2)
		{
			if (_0024SCe(p1))
			{
				if (battleInfo.EnergySuccess > 0)
				{
					m_compBasicBase._0024DkD(-battleInfo.EnergySuccess, GameFunctionType.GameFunctionType_YiJianLu, p3: true, text);
				}
				if (battleInfo.PlayerExpReward > 0)
				{
					m_compBasicBase._0024dkD(battleInfo.PlayerExpReward, GameFunctionType.GameFunctionType_YiJianLu, text);
				}
				if (p3 != null && battleInfo.CharacterExpReward > 0)
				{
					foreach (int item in p3)
					{
						m_compCharBase._0024unD(item, battleInfo.CharacterExpReward, GameFunctionType.GameFunctionType_YiJianLu);
					}
				}
			}
			else
			{
				_0024dpe(p1);
				m_compBasicBase._0024DkD(-battleInfo.FirstEnergySuccess, GameFunctionType.GameFunctionType_YiJianLu, p3: true, text);
				m_compBasicBase._0024dkD(battleInfo.FirstPlayerExpReward, GameFunctionType.GameFunctionType_YiJianLu, text);
				if (p3 != null)
				{
					foreach (int item2 in p3)
					{
						m_compCharBase._0024unD(item2, battleInfo.FirstCharacterExpReward, GameFunctionType.GameFunctionType_YiJianLu);
					}
				}
				GameEventDefault p7 = new GameEventDefault(GameEventIdDefine.SwordCompetitionPointCompleted, p1);
				m_compPipeBase._0024StD(p7);
			}
			if (p4 != null)
			{
				m_compBattleBase._0024Eld(BattleType.BattleType_YiJianLu, p4, p5);
			}
			if (p6 != null && p6.Count > 0)
			{
				foreach (int item3 in p6)
				{
					if (!m_compBattleBase._0024yKd(item3))
					{
						m_compBattleBase._0024YKd(item3);
					}
				}
			}
		}
		else if (battleInfo.EnergyFail > 0)
		{
			m_compBasicBase._0024DkD(-battleInfo.EnergyFail, GameFunctionType.GameFunctionType_YiJianLu, p3: true, text);
		}
		if (p4 != null)
		{
			m_operateLog.OutputFightOperateLog(p1, BattleType.BattleType_YiJianLu, p4.m_controlTypes.get_Item(0), p2 ? BattleResult.Win : BattleResult.Fail, p4, p5);
		}
		m_compBattleBase._0024rKd();
	}

	public int _0024Epe()
	{
		return m_dcBase._0024rJE().Count((SwordCompetitionChapterInfo p1) => p1._0024xMb());
	}

	private IEnumerable<BattleType> _0024fpe()
	{
		return new List<BattleType> { BattleType.BattleType_YiJianLu };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Rld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fpe
		return this._0024fpe();
	}

	private bool _0024Fpe(BattleType p1, out int p2)
	{
		if (p1 == BattleType.BattleType_YiJianLu)
		{
			int p3 = m_compBattleBase._0024KKd(1);
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p3);
			if (configDataBattleSceneInfo != null && !configDataBattleSceneInfo.IsSkipInit)
			{
				p2 = 0;
				return true;
			}
		}
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Fpe
		return this._0024Fpe(p1, out p2);
	}

	private IEnumerable<int> _0024gpe(BattleType p1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gpe
		return this._0024gpe(p1);
	}

	private BattleBase _0024Gpe(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Gpe
		return this._0024Gpe(p1, p2);
	}

	private void _0024hpe(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hpe
		this._0024hpe(p1);
	}

	private void _0024Hpe(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Hpe
		this._0024Hpe(p1, out p2);
	}

	private BattleCamp _0024ipe(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ipe
		return this._0024ipe(p1);
	}

	private bool _0024Ipe(BattleType p1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ipe
		return this._0024Ipe(p1);
	}

	private bool _0024jpe(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jpe
		return this._0024jpe(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024Jpe(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Jpe
		this._0024Jpe(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024kpe(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kpe
		this._0024kpe(p1, ref p2, ref p3, p4);
	}

	private void _0024Kpe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Kpe
		this._0024Kpe(p1, p2, ref p3, ref p4);
	}

	private void _0024lpe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lpe
		this._0024lpe(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024Lpe(BattleType p1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Lpe
		return this._0024Lpe(p1);
	}
}
