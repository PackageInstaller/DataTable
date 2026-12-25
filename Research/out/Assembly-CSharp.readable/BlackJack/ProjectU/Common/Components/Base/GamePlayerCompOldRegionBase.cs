using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompOldRegionBase : GamePlayerCompBase, IGamePlayerCompOldRegionBase, IGamePlayerComp, IGamePlayerOldRegionBase, ICustomizedProviderForBattle
{
	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IOldRegionDataContainerBase m_dcBase;

	protected IGamePlayerCompChasmBase m_compChasmBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected GamePlayerCompOldRegionBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "OldRegion";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_dcBase = _0024NrB()._0024Trd();
		m_compChasmBase = _0024NrB()._0024aQD<IGamePlayerCompChasmBase>("Chasm");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		_0024VDc();
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBattleBase._0024Kld(this);
		return true;
	}

	public bool _0024Pbe(int p1)
	{
		return m_dcBase._0024neE(p1);
	}

	public bool _0024qbe(int p1, bool p2, out int p3)
	{
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(p1);
		if (configDataOldRegionLevelInfo == null)
		{
			p3 = 7900;
			return false;
		}
		if (configDataOldRegionLevelInfo.PreLevel != 0 && !_0024Pbe(configDataOldRegionLevelInfo.PreLevel))
		{
			p3 = 7901;
			return false;
		}
		int? copyId = ConfigDataOldRegionHelper.GetCopyId(p1);
		if (!copyId.HasValue)
		{
			p3 = 7902;
			return false;
		}
		if (!_0024iJe(copyId.Value, out p3))
		{
			return false;
		}
		if (p2 && ConfigDataLoader.Instance.GetConfigDataOldRegionCopyInfo(copyId.Value).CopyType != OldRegionCopyType.OldRegionCopyType_Team)
		{
			p3 = 7904;
			return false;
		}
		return true;
	}

	public bool _0024iJe(int p1, out int p2)
	{
		ConfigDataOldRegionCopyInfo configDataOldRegionCopyInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionCopyInfo(p1);
		if (configDataOldRegionCopyInfo == null)
		{
			p2 = 7903;
			return false;
		}
		if (!configDataOldRegionCopyInfo.IsOpen)
		{
			p2 = 7905;
			return false;
		}
		if (!m_compConditionBase._0024cQD(configDataOldRegionCopyInfo.OpenCondition, out p2))
		{
			return false;
		}
		if (!configDataOldRegionCopyInfo.IsInOpenTimeRange(m_compBasicCtxBase._0024PUd()) && !m_compChasmBase._0024bVd())
		{
			p2 = 7906;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024Qbe(int p1, bool p2, out int p3)
	{
		if (!_0024qbe(p1, p2, out p3))
		{
			return false;
		}
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(p1);
		int p4 = (_0024Pbe(p1) ? configDataOldRegionLevelInfo.EnergySuccess : configDataOldRegionLevelInfo.FirstEnergySuccess);
		if (!m_compBasicCtxBase._0024BJD(p4))
		{
			p3 = 2005;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p3 = 8946;
			return false;
		}
		p3 = 0;
		return true;
	}

	public void _0024rbe(int p1)
	{
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(p1);
		m_compBattleBase._0024LKd(BattleType.BattleType_OldRegion, p1, configDataOldRegionLevelInfo.BattleSceneId);
	}

	public void _0024Rbe(bool p1, int p2, int p3, int p4, BattleRecord p5, BattleResultStatInfo p6)
	{
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(p2);
		ConfigDataLoader.Instance.GetConfigDataOldRegionCopyInfo(p4);
		p6.m_userId2FormationCharIds.TryGetValue(m_compBasicCtxBase._0024qkD(), out var value);
		bool p7 = !_0024Pbe(p2);
		if (p1)
		{
			_0024vDc(p2, p3);
		}
		_0024RDc(configDataOldRegionLevelInfo, OldRegionCopyType.OldRegionCopyType_Single, GameFunctionType.GameFunctionType_OldRegionBattle, p1, p7, value);
		if (p1)
		{
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.OldRegionLevelScore, p2, m_dcBase._0024NeE(p2)));
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.OldRegionCopyScore, p4, m_dcBase._0024peE(p4)));
			m_compBattleBase._0024Eld(BattleType.BattleType_OldRegion, p5, p6._0024Sfb());
		}
	}

	protected void _0024RDc(ConfigDataOldRegionLevelInfo p1, OldRegionCopyType p2, GameFunctionType p3, bool p4, bool p5, List<int> p6)
	{
		int iD = p1.ID;
		if (p4)
		{
			int p7;
			int p8;
			int p9;
			if (p5)
			{
				p7 = p1.FirstCharExp;
				p8 = p1.FirstPlayerExp;
				p9 = -p1.FirstEnergySuccess;
			}
			else
			{
				p7 = p1.CharExp;
				p8 = p1.PlayerExp;
				p9 = -p1.EnergySuccess;
			}
			if (p6 != null)
			{
				foreach (int item in p6)
				{
					m_compCharacterBase._0024unD(item, p7, p3);
				}
			}
			m_compBasicCtxBase._0024dkD(p8, p3, iD.ToString());
			m_compBasicCtxBase._0024DkD(p9, p3, p3: true, iD.ToString());
			_0024tDc(iD, m_dcBase._0024NeE(iD));
		}
		else
		{
			m_compBasicCtxBase._0024DkD(-p1.EnergyFail, p3, p3: true, iD.ToString());
		}
		m_compBattleBase._0024rKd();
		_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new EnumableGameEvent(GameEventIdDefine.OldRegionBattle, p4 ? 1 : 0, (int)p2, iD, 0, 0, 0, p6));
	}

	public bool _0024sbe(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_OldRegionSweep, out p2))
		{
			return false;
		}
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(p1);
		if (configDataOldRegionLevelInfo == null)
		{
			p2 = 7900;
			return false;
		}
		OldRegionCopyBattleType oldRegionCopyBattleType = _0024SDc(p1);
		if (oldRegionCopyBattleType == OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			p2 = 7907;
			return false;
		}
		if (!_0024Qbe(p1, p2: false, out p2))
		{
			return false;
		}
		OldRegionHighestInfo oldRegionHighestInfo = m_dcBase._0024QeE(oldRegionCopyBattleType);
		if (oldRegionHighestInfo == null)
		{
			p2 = 7908;
			return false;
		}
		bool flag = _0024Pbe(p1);
		bool flag2 = _0024UDc(p1, oldRegionHighestInfo.BattleAchievementIndexes);
		if ((flag && (configDataOldRegionLevelInfo.EnergySuccess == 0 || configDataOldRegionLevelInfo.DropId == 0)) & flag2)
		{
			p2 = 7909;
			return false;
		}
		p2 = 0;
		return true;
	}

	protected void _0024sDc(int p1, bool p2, int p3)
	{
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(p1);
		_0024vDc(p1, 0);
		int p4;
		int p5;
		if (p2)
		{
			p4 = configDataOldRegionLevelInfo.FirstPlayerExp;
			p5 = -configDataOldRegionLevelInfo.FirstEnergySuccess;
		}
		else
		{
			p4 = configDataOldRegionLevelInfo.PlayerExp;
			p5 = -configDataOldRegionLevelInfo.EnergySuccess;
		}
		m_compBasicCtxBase._0024dkD(p4, GameFunctionType.GameFunctionType_OldRegionSweep, p1.ToString());
		m_compBasicCtxBase._0024DkD(p5, GameFunctionType.GameFunctionType_OldRegionSweep, p3: false, p1.ToString());
		int? copyId = ConfigDataOldRegionHelper.GetCopyId(p1);
		if (copyId.HasValue)
		{
			ConfigDataLoader.Instance.GetConfigDataOldRegionCopyInfo(copyId.Value);
			_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new EnumableGameEvent(GameEventIdDefine.OldRegionBattle, 1, 1, p1));
		}
	}

	protected OldRegionCopyBattleType _0024SDc(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(p1)?.CopyBattleType ?? OldRegionCopyBattleType.OldRegionCopyBattleType_None;
	}

	protected void _0024tDc(int p1, int p2)
	{
		OldRegionCopyBattleType oldRegionCopyBattleType = _0024SDc(p1);
		if (oldRegionCopyBattleType != OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			OldRegionHighestInfo oldRegionHighestInfo = m_dcBase._0024QeE(oldRegionCopyBattleType);
			if (oldRegionHighestInfo == null || p2 > oldRegionHighestInfo.Score)
			{
				m_dcBase._0024reE(oldRegionCopyBattleType, p2);
			}
			List<int> list = _0024TDc(p1);
			if (list.Count > 0)
			{
				m_dcBase._0024ReE(oldRegionCopyBattleType, list);
			}
		}
	}

	protected List<int> _0024TDc(int p1)
	{
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(p1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataOldRegionLevelInfo.BattleSceneId);
		if (configDataBattleSceneInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < configDataBattleSceneInfo.BattleAchievementIds.Count; i++)
		{
			int p2 = configDataBattleSceneInfo.BattleAchievementIds.get_Item(i);
			if (m_compBattleBase._0024yKd(p2))
			{
				list.Add(i);
			}
		}
		return list;
	}

	protected List<int> _0024uDc(int p1, IEnumerable<int> p2)
	{
		if (!p2.Any())
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(p1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataOldRegionLevelInfo.BattleSceneId);
		int count = configDataBattleSceneInfo.BattleAchievementIds.Count;
		foreach (int item in p2)
		{
			if (item < count)
			{
				list.Add(configDataBattleSceneInfo.BattleAchievementIds.get_Item(item));
			}
		}
		return list;
	}

	protected bool _0024UDc(int p1, IEnumerable<int> p2)
	{
		foreach (int item in _0024uDc(p1, p2))
		{
			if (!m_compBattleBase._0024yKd(item))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024Sbe(int p1, out int p2, out int p3)
	{
		p2 = 0;
		p3 = 0;
		ConfigDataOldRegionInfo configDataOldRegionInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionInfo(p1);
		if (configDataOldRegionInfo == null)
		{
			return false;
		}
		foreach (int copy in configDataOldRegionInfo.CopyList)
		{
			ConfigDataOldRegionCopyInfo configDataOldRegionCopyInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionCopyInfo(copy);
			if (configDataOldRegionCopyInfo == null)
			{
				continue;
			}
			if (configDataOldRegionCopyInfo.CopyType == OldRegionCopyType.OldRegionCopyType_Single || configDataOldRegionCopyInfo.CopyType == OldRegionCopyType.OldRegionCopyType_Team)
			{
				foreach (int level in configDataOldRegionCopyInfo.LevelList)
				{
					p3++;
					if (m_dcBase._0024neE(level))
					{
						p2++;
					}
				}
			}
			if (configDataOldRegionCopyInfo.CopyType != OldRegionCopyType.OldRegionCopyType_Buddha)
			{
				continue;
			}
			int typeParam = configDataOldRegionCopyInfo.TypeParam;
			ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(typeParam);
			if (configDataBuddhaCityInfo == null)
			{
				continue;
			}
			foreach (int buddhaTask in configDataBuddhaCityInfo.BuddhaTaskList)
			{
				p3++;
				if (m_compMissionBase._0024tyD(buddhaTask))
				{
					p2++;
				}
			}
		}
		return true;
	}

	protected void _0024vDc(int p1, int p2)
	{
		int num = m_dcBase._0024NeE(p1);
		m_dcBase._0024OeE(p1, p2);
		int? copyId = ConfigDataOldRegionHelper.GetCopyId(p1);
		if (copyId.HasValue && p2 > num)
		{
			ConfigDataOldRegionCopyInfo configDataOldRegionCopyInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionCopyInfo(copyId.Value);
			int num2 = m_dcBase._0024peE(copyId.Value);
			int num3 = m_dcBase._0024oeE(configDataOldRegionCopyInfo.LevelList);
			if (num3 > num2)
			{
				m_dcBase._0024PeE(copyId.Value, num3);
			}
		}
	}

	protected void _0024VDc()
	{
		if (m_dcBase._0024seE())
		{
			return;
		}
		m_dcBase._0024qeE();
		foreach (OldRegionLevelInfo item in m_dcBase._0024teE())
		{
			_0024tDc(item.Id, item.Score);
		}
		m_dcBase._0024SeE(p1: true);
	}

	private IEnumerable<BattleType> _0024IJe()
	{
		return new List<BattleType>
		{
			BattleType.BattleType_OldRegion,
			BattleType.BattleType_OldRegionTeam
		};
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Rld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IJe
		return this._0024IJe();
	}

	private bool _0024jJe(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jJe
		return this._0024jJe(p1, out p2);
	}

	private IEnumerable<int> _0024JJe(BattleType p1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JJe
		return this._0024JJe(p1);
	}

	private BattleBase _0024kJe(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kJe
		return this._0024kJe(p1, p2);
	}

	private void _0024KJe(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KJe
		this._0024KJe(p1);
	}

	private void _0024lJe(BattleType p1, out int p2)
	{
		p2 = 0;
		if (p1 == BattleType.BattleType_OldRegionTeam)
		{
			int p3 = m_compBattleBase._0024KKd(0);
			ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(p3);
			if (configDataOldRegionLevelInfo != null)
			{
				p2 = configDataOldRegionLevelInfo.TeamRetreatEnergy;
			}
		}
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lJe
		this._0024lJe(p1, out p2);
	}

	private BattleCamp _0024LJe(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LJe
		return this._0024LJe(p1);
	}

	private bool _0024mJe(BattleType p1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mJe
		return this._0024mJe(p1);
	}

	private bool _0024MJe(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MJe
		return this._0024MJe(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024nJe(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nJe
		this._0024nJe(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024NJe(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		if (p1 == BattleType.BattleType_OldRegion)
		{
			int[] array = m_compBattleBase._0024lKd();
			if (array.Length < 2)
			{
				_0024PrB("BattleType_OldRegion param count invalid");
			}
			else
			{
				p3 = array[1];
			}
		}
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NJe
		this._0024NJe(p1, ref p2, ref p3, p4);
	}

	private void _0024oJe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oJe
		this._0024oJe(p1, p2, ref p3, ref p4);
	}

	private void _0024OJe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OJe
		this._0024OJe(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024pJe(BattleType p1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pJe
		return this._0024pJe(p1);
	}
}
