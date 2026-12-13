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
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compConditionBase = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_dcBase = _0024fQB()._0024Rqd();
		m_compChasmBase = _0024fQB()._0024ypD<IGamePlayerCompChasmBase>("Chasm");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compMissionBase = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		_0024Hdc();
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBattleBase._0024Ikd(this);
		return true;
	}

	public bool _0024Nae(int _1)
	{
		return m_dcBase._0024WCE(_1);
	}

	public bool _0024oae(int _1, bool _1, out int _1)
	{
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1);
		if (configDataOldRegionLevelInfo == null)
		{
			_1 = 7900;
			return false;
		}
		if (configDataOldRegionLevelInfo.PreLevel != 0 && !_0024Nae(configDataOldRegionLevelInfo.PreLevel))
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
		if (!_0024tie(copyId.Value, out _1))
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

	public bool _0024tie(int _1, out int _1)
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
		if (!m_compConditionBase._0024aPD(configDataOldRegionCopyInfo.OpenCondition, out _1))
		{
			return false;
		}
		if (!configDataOldRegionCopyInfo.IsInOpenTimeRange(m_compBasicCtxBase._0024NTd()) && !m_compChasmBase._0024zud())
		{
			_1 = 7906;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024Oae(int _1, bool _1, out int _1)
	{
		if (!_0024oae(_1, _1, out _1))
		{
			return false;
		}
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1);
		int num = (_0024Nae(_1) ? configDataOldRegionLevelInfo.EnergySuccess : configDataOldRegionLevelInfo.FirstEnergySuccess);
		if (!m_compBasicCtxBase._0024ZiD(num))
		{
			_1 = 2005;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024pae(int _1)
	{
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1);
		m_compBattleBase._0024JJd(BattleType.BattleType_OldRegion, _1, configDataOldRegionLevelInfo.BattleSceneId);
	}

	public void _0024Pae(bool _1, int _1, int _1, int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1);
		ConfigDataLoader.Instance.GetConfigDataOldRegionCopyInfo(_1);
		_1.m_userId2FormationCharIds.TryGetValue(m_compBasicCtxBase._0024ojD(), out var value);
		bool flag = !_0024Nae(_1);
		if (_1)
		{
			_0024hdc(_1, _1);
		}
		_0024Ddc(configDataOldRegionLevelInfo, OldRegionCopyType.OldRegionCopyType_Single, GameFunctionType.GameFunctionType_OldRegionBattle, _1, flag, value);
		if (_1)
		{
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.OldRegionLevelScore, _1, m_dcBase._0024xCE(_1)));
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.OldRegionCopyScore, _1, m_dcBase._0024YCE(_1)));
			m_compBattleBase._0024Ckd(BattleType.BattleType_OldRegion, _1, _1._0024MEb());
		}
	}

	protected void _0024Ddc(ConfigDataOldRegionLevelInfo _1, OldRegionCopyType _1, GameFunctionType _1, bool _1, bool _1, List<int> _1)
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
					m_compCharacterBase._0024smD(item, num, _1);
				}
			}
			m_compBasicCtxBase._0024bjD(num2, _1, iD.ToString());
			m_compBasicCtxBase._0024BjD(num3, _1, _1: true, iD.ToString());
			_0024fdc(iD, m_dcBase._0024xCE(iD));
		}
		else
		{
			m_compBasicCtxBase._0024BjD(-_1.EnergyFail, _1, _1: true, iD.ToString());
		}
		m_compBattleBase._0024pJd();
		_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new EnumableGameEvent(GameEventIdDefine.OldRegionBattle, _1 ? 1 : 0, (int)_1, iD, 0, 0, 0, _1));
	}

	public bool _0024qae(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_OldRegionSweep, out _1))
		{
			return false;
		}
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1);
		if (configDataOldRegionLevelInfo == null)
		{
			_1 = 7900;
			return false;
		}
		OldRegionCopyBattleType oldRegionCopyBattleType = _0024Edc(_1);
		if (oldRegionCopyBattleType == OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			_1 = 7907;
			return false;
		}
		if (!_0024Oae(_1, _1: false, out _1))
		{
			return false;
		}
		OldRegionHighestInfo oldRegionHighestInfo = m_dcBase._0024adE(oldRegionCopyBattleType);
		if (oldRegionHighestInfo == null)
		{
			_1 = 7908;
			return false;
		}
		bool flag = _0024Nae(_1);
		bool flag2 = _0024Gdc(_1, oldRegionHighestInfo.BattleAchievementIndexes);
		if ((flag && (configDataOldRegionLevelInfo.EnergySuccess == 0 || configDataOldRegionLevelInfo.DropId == 0)) & flag2)
		{
			_1 = 7909;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024edc(int _1, bool _1, int _1)
	{
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1);
		_0024hdc(_1, 0);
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
		m_compBasicCtxBase._0024bjD(num, GameFunctionType.GameFunctionType_OldRegionSweep, _1.ToString());
		m_compBasicCtxBase._0024BjD(num2, GameFunctionType.GameFunctionType_OldRegionSweep, _1: false, _1.ToString());
		int? copyId = ConfigDataOldRegionHelper.GetCopyId(_1);
		if (copyId.HasValue)
		{
			ConfigDataLoader.Instance.GetConfigDataOldRegionCopyInfo(copyId.Value);
			_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new EnumableGameEvent(GameEventIdDefine.OldRegionBattle, 1, 1, _1));
		}
	}

	protected OldRegionCopyBattleType _0024Edc(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1)?.CopyBattleType ?? OldRegionCopyBattleType.OldRegionCopyBattleType_None;
	}

	protected void _0024fdc(int _1, int _1)
	{
		OldRegionCopyBattleType oldRegionCopyBattleType = _0024Edc(_1);
		if (oldRegionCopyBattleType != OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			OldRegionHighestInfo oldRegionHighestInfo = m_dcBase._0024adE(oldRegionCopyBattleType);
			if (oldRegionHighestInfo == null || _1 > oldRegionHighestInfo.Score)
			{
				m_dcBase._0024AdE(oldRegionCopyBattleType, _1);
			}
			List<int> list = _0024Fdc(_1);
			if (list.Count > 0)
			{
				m_dcBase._0024bdE(oldRegionCopyBattleType, list);
			}
		}
	}

	protected List<int> _0024Fdc(int _1)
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
			if (m_compBattleBase._0024wJd(num))
			{
				list.Add(i);
			}
		}
		return list;
	}

	protected List<int> _0024gdc(int _1, IEnumerable<int> _1)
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

	protected bool _0024Gdc(int _1, IEnumerable<int> _1)
	{
		foreach (int item in _0024gdc(_1, _1))
		{
			if (!m_compBattleBase._0024wJd(item))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024Qae(int _1, out int _1, out int _1)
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
					if (m_dcBase._0024WCE(level))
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
				if (m_compMissionBase._0024rxD(buddhaTask))
				{
					_1++;
				}
			}
		}
		return true;
	}

	protected void _0024hdc(int _1, int _1)
	{
		int num = m_dcBase._0024xCE(_1);
		m_dcBase._0024yCE(_1, _1);
		int? copyId = ConfigDataOldRegionHelper.GetCopyId(_1);
		if (copyId.HasValue && _1 > num)
		{
			ConfigDataOldRegionCopyInfo configDataOldRegionCopyInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionCopyInfo(copyId.Value);
			int num2 = m_dcBase._0024YCE(copyId.Value);
			int num3 = m_dcBase._0024XCE(configDataOldRegionCopyInfo.LevelList);
			if (num3 > num2)
			{
				m_dcBase._0024zCE(copyId.Value, num3);
			}
		}
	}

	protected void _0024Hdc()
	{
		if (m_dcBase._0024BdE())
		{
			return;
		}
		m_dcBase._0024ZCE();
		foreach (OldRegionLevelInfo item in m_dcBase._0024CdE())
		{
			_0024fdc(item.Id, item.Score);
		}
		m_dcBase._0024cdE(_1: true);
	}

	private IEnumerable<BattleType> _0024Tie()
	{
		return new List<BattleType>
		{
			BattleType.BattleType_OldRegion,
			BattleType.BattleType_OldRegionTeam
		};
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Pkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Tie
		return this._0024Tie();
	}

	private bool _0024uie(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uie
		return this._0024uie(_1, out _1);
	}

	private IEnumerable<int> _0024Uie(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Uie
		return this._0024Uie(_1);
	}

	private BattleBase _0024vie(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vie
		return this._0024vie(_1, _1);
	}

	private void _0024Vie(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Vie
		this._0024Vie(_1);
	}

	private void _0024wie(BattleType _1, out int _1)
	{
		_1 = 0;
		if (_1 == BattleType.BattleType_OldRegionTeam)
		{
			int num = m_compBattleBase._0024IJd(0);
			ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(num);
			if (configDataOldRegionLevelInfo != null)
			{
				_1 = configDataOldRegionLevelInfo.TeamRetreatEnergy;
			}
		}
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wie
		this._0024wie(_1, out _1);
	}

	private BattleCamp _0024Wie(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Wie
		return this._0024Wie(_1);
	}

	private bool _0024xie(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xie
		return this._0024xie(_1);
	}

	private bool _0024Xie(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Xie
		return this._0024Xie(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024yie(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yie
		this._0024yie(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024Yie(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		if (_1 == BattleType.BattleType_OldRegion)
		{
			int[] array = m_compBattleBase._0024jJd();
			if (array.Length < 2)
			{
				_0024hQB("BattleType_OldRegion param count invalid");
			}
			else
			{
				_1 = array[1];
			}
		}
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Yie
		this._0024Yie(_1, ref _1, ref _1, _1);
	}

	private void _0024zie(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zie
		this._0024zie(_1, _1, ref _1, ref _1);
	}

	private void _0024Zie(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Zie
		this._0024Zie(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024aIe(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $aIe
		return this._0024aIe(_1);
	}
}
