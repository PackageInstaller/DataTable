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

	protected GamePlayerCompOldRegionBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compConditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_dcBase = _0024kPB()._0024OLd();
		m_compChasmBase = _0024kPB()._0024ikD<IGamePlayerCompChasmBase>("Chasm");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compMissionBase = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		_0024iAc();
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBattleBase._0024gFd(this);
		return true;
	}

	public bool _0024wUD(int _1)
	{
		return m_dcBase._0024owe(_1);
	}

	public bool _0024WUD(int _1, bool _1, out int _1)
	{
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1);
		if (configDataOldRegionLevelInfo == null)
		{
			_1 = 7900;
			return false;
		}
		if (configDataOldRegionLevelInfo.PreLevel != 0 && !_0024wUD(configDataOldRegionLevelInfo.PreLevel))
		{
			_1 = 7901;
			return false;
		}
		int? copyId = ConfigDataOldRegionHelper.GetCopyId(_1);
		if (!copyId.HasValue)
		{
			_1 = 7902;
			return false;
		}
		if (!_0024hce(copyId.Value, out _1))
		{
			return false;
		}
		if (_1 && ConfigDataLoader.Instance.GetConfigDataOldRegionCopyInfo(copyId.Value).CopyType != OldRegionCopyType.OldRegionCopyType_Team)
		{
			_1 = 7904;
			return false;
		}
		return true;
	}

	public bool _0024hce(int _1, out int _1)
	{
		ConfigDataOldRegionCopyInfo configDataOldRegionCopyInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionCopyInfo(_1);
		if (configDataOldRegionCopyInfo == null)
		{
			_1 = 7903;
			return false;
		}
		if (!configDataOldRegionCopyInfo.IsOpen)
		{
			_1 = 7905;
			return false;
		}
		if (!m_compConditionBase._0024kkD(configDataOldRegionCopyInfo.OpenCondition, out _1))
		{
			return false;
		}
		if (!configDataOldRegionCopyInfo.IsInOpenTimeRange(m_compBasicCtxBase._0024Jpd()) && !m_compChasmBase._0024vPd())
		{
			_1 = 7906;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024xUD(int _1, bool _1, out int _1)
	{
		if (!_0024WUD(_1, _1, out _1))
		{
			return false;
		}
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1);
		int num = (_0024wUD(_1) ? configDataOldRegionLevelInfo.EnergySuccess : configDataOldRegionLevelInfo.FirstEnergySuccess);
		if (!m_compBasicCtxBase._0024bDD(num))
		{
			_1 = 2005;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024XUD(int _1)
	{
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1);
		m_compBattleBase._0024Hfd(BattleType.BattleType_OldRegion, _1, configDataOldRegionLevelInfo.BattleSceneId);
	}

	public void _0024yUD(bool _1, int _1, int _1, int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1);
		ConfigDataLoader.Instance.GetConfigDataOldRegionCopyInfo(_1);
		_1.m_userId2FormationCharIds.TryGetValue(m_compBasicCtxBase._0024PeD(), out var value);
		bool flag = !_0024wUD(_1);
		if (_1)
		{
			_0024HAc(_1, _1);
		}
		_0024eAc(configDataOldRegionLevelInfo, OldRegionCopyType.OldRegionCopyType_Single, GameFunctionType.GameFunctionType_OldRegionBattle, _1, flag, value);
		if (_1)
		{
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.OldRegionLevelScore, _1, m_dcBase._0024Owe(_1)));
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.OldRegionCopyScore, _1, m_dcBase._0024qwe(_1)));
			m_compBattleBase._0024aFd(BattleType.BattleType_OldRegion, _1, _1._0024lEb());
		}
	}

	protected void _0024eAc(ConfigDataOldRegionLevelInfo _1, OldRegionCopyType _1, GameFunctionType _1, bool _1, bool _1, List<int> _1)
	{
		int iD = _1.ID;
		if (_1)
		{
			int num;
			int num2;
			int num3;
			if (_1)
			{
				num = _1.FirstCharExp;
				num2 = _1.FirstPlayerExp;
				num3 = -_1.FirstEnergySuccess;
			}
			else
			{
				num = _1.CharExp;
				num2 = _1.PlayerExp;
				num3 = -_1.EnergySuccess;
			}
			if (_1 != null)
			{
				foreach (int item in _1)
				{
					m_compCharacterBase._0024chD(item, num, _1);
				}
			}
			m_compBasicCtxBase._0024CeD(num2, _1, iD.ToString());
			m_compBasicCtxBase._0024deD(num3, _1, _1: true, iD.ToString());
			_0024FAc(iD, m_dcBase._0024Owe(iD));
		}
		else
		{
			m_compBasicCtxBase._0024deD(-_1.EnergyFail, _1, _1: true, iD.ToString());
		}
		m_compBattleBase._0024nfd();
		_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new EnumableGameEvent(GameEventIdDefine.OldRegionBattle, _1 ? 1 : 0, (int)_1, iD, 0, 0, 0, _1));
	}

	public bool _0024YUD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_OldRegionSweep, out _1))
		{
			return false;
		}
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1);
		if (configDataOldRegionLevelInfo == null)
		{
			_1 = 7900;
			return false;
		}
		OldRegionCopyBattleType oldRegionCopyBattleType = _0024fAc(_1);
		if (oldRegionCopyBattleType == OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			_1 = 7907;
			return false;
		}
		if (!_0024xUD(_1, _1: false, out _1))
		{
			return false;
		}
		OldRegionHighestInfo oldRegionHighestInfo = m_dcBase._0024Rwe(oldRegionCopyBattleType);
		if (oldRegionHighestInfo == null)
		{
			_1 = 7908;
			return false;
		}
		bool flag = _0024wUD(_1);
		bool flag2 = _0024hAc(_1, oldRegionHighestInfo.BattleAchievementIndexes);
		if ((flag && (configDataOldRegionLevelInfo.EnergySuccess == 0 || configDataOldRegionLevelInfo.DropId == 0)) & flag2)
		{
			_1 = 7909;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024EAc(int _1, bool _1, int _1)
	{
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1);
		_0024HAc(_1, 0);
		int num;
		int num2;
		if (_1)
		{
			num = configDataOldRegionLevelInfo.FirstPlayerExp;
			num2 = -configDataOldRegionLevelInfo.FirstEnergySuccess;
		}
		else
		{
			num = configDataOldRegionLevelInfo.PlayerExp;
			num2 = -configDataOldRegionLevelInfo.EnergySuccess;
		}
		m_compBasicCtxBase._0024CeD(num, GameFunctionType.GameFunctionType_OldRegionSweep, _1.ToString());
		m_compBasicCtxBase._0024deD(num2, GameFunctionType.GameFunctionType_OldRegionSweep, _1: false, _1.ToString());
		int? copyId = ConfigDataOldRegionHelper.GetCopyId(_1);
		if (copyId.HasValue)
		{
			ConfigDataLoader.Instance.GetConfigDataOldRegionCopyInfo(copyId.Value);
			_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new EnumableGameEvent(GameEventIdDefine.OldRegionBattle, 1, 1, _1));
		}
	}

	protected OldRegionCopyBattleType _0024fAc(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1)?.CopyBattleType ?? OldRegionCopyBattleType.OldRegionCopyBattleType_None;
	}

	protected void _0024FAc(int _1, int _1)
	{
		OldRegionCopyBattleType oldRegionCopyBattleType = _0024fAc(_1);
		if (oldRegionCopyBattleType != OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			OldRegionHighestInfo oldRegionHighestInfo = m_dcBase._0024Rwe(oldRegionCopyBattleType);
			if (oldRegionHighestInfo == null || _1 > oldRegionHighestInfo.Score)
			{
				m_dcBase._0024swe(oldRegionCopyBattleType, _1);
			}
			List<int> list = _0024gAc(_1);
			if (list.Count > 0)
			{
				m_dcBase._0024Swe(oldRegionCopyBattleType, list);
			}
		}
	}

	protected List<int> _0024gAc(int _1)
	{
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataOldRegionLevelInfo.BattleSceneId);
		if (configDataBattleSceneInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < configDataBattleSceneInfo.BattleAchievementIds.Count; i++)
		{
			int num = configDataBattleSceneInfo.BattleAchievementIds.get_Item(i);
			if (m_compBattleBase._0024ufd(num))
			{
				list.Add(i);
			}
		}
		return list;
	}

	protected List<int> _0024GAc(int _1, IEnumerable<int> _1)
	{
		if (!_1.Any())
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataOldRegionLevelInfo.BattleSceneId);
		int count = configDataBattleSceneInfo.BattleAchievementIds.Count;
		foreach (int item in _1)
		{
			if (item < count)
			{
				list.Add(configDataBattleSceneInfo.BattleAchievementIds.get_Item(item));
			}
		}
		return list;
	}

	protected bool _0024hAc(int _1, IEnumerable<int> _1)
	{
		foreach (int item in _0024GAc(_1, _1))
		{
			if (!m_compBattleBase._0024ufd(item))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024zUD(int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		ConfigDataOldRegionInfo configDataOldRegionInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionInfo(_1);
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
					_1++;
					if (m_dcBase._0024owe(level))
					{
						_1++;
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
				_1++;
				if (m_compMissionBase._0024ZRD(buddhaTask))
				{
					_1++;
				}
			}
		}
		return true;
	}

	protected void _0024HAc(int _1, int _1)
	{
		int num = m_dcBase._0024Owe(_1);
		m_dcBase._0024Pwe(_1, _1);
		int? copyId = ConfigDataOldRegionHelper.GetCopyId(_1);
		if (copyId.HasValue && _1 > num)
		{
			ConfigDataOldRegionCopyInfo configDataOldRegionCopyInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionCopyInfo(copyId.Value);
			int num2 = m_dcBase._0024qwe(copyId.Value);
			int num3 = m_dcBase._0024pwe(configDataOldRegionCopyInfo.LevelList);
			if (num3 > num2)
			{
				m_dcBase._0024Qwe(copyId.Value, num3);
			}
		}
	}

	protected void _0024iAc()
	{
		if (m_dcBase._0024twe())
		{
			return;
		}
		m_dcBase._0024rwe();
		foreach (OldRegionLevelInfo item in m_dcBase._0024uwe())
		{
			_0024FAc(item.Id, item.Score);
		}
		m_dcBase._0024Twe(_1: true);
	}

	private IEnumerable<BattleType> _0024Hce()
	{
		return new List<BattleType>
		{
			BattleType.BattleType_OldRegion,
			BattleType.BattleType_OldRegionTeam
		};
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024nFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Hce
		return this._0024Hce();
	}

	private bool _0024ice(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ice
		return this._0024ice(_1, out _1);
	}

	private IEnumerable<int> _0024Ice(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ice
		return this._0024Ice(_1);
	}

	private BattleBase _0024jce(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jce
		return this._0024jce(_1, _1);
	}

	private void _0024Jce(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Jce
		this._0024Jce(_1);
	}

	private void _0024kce(BattleType _1, out int _1)
	{
		_1 = 0;
		if (_1 == BattleType.BattleType_OldRegionTeam)
		{
			int num = m_compBattleBase._0024Gfd(0);
			ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(num);
			if (configDataOldRegionLevelInfo != null)
			{
				_1 = configDataOldRegionLevelInfo.TeamRetreatEnergy;
			}
		}
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kce
		this._0024kce(_1, out _1);
	}

	private BattleCamp _0024Kce(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Kce
		return this._0024Kce(_1);
	}

	private bool _0024lce(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lce
		return this._0024lce(_1);
	}

	private bool _0024Lce(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Lce
		return this._0024Lce(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024mce(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mce
		this._0024mce(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024Mce(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		if (_1 == BattleType.BattleType_OldRegion)
		{
			int[] array = m_compBattleBase._0024hfd();
			if (array.Length < 2)
			{
				_0024mPB("BattleType_OldRegion param count invalid");
			}
			else
			{
				_1 = array[1];
			}
		}
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Mce
		this._0024Mce(_1, ref _1, ref _1, _1);
	}

	private void _0024nce(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nce
		this._0024nce(_1, _1, ref _1, ref _1);
	}

	private void _0024Nce(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Nce
		this._0024Nce(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024oce(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oce
		return this._0024oce(_1);
	}
}
