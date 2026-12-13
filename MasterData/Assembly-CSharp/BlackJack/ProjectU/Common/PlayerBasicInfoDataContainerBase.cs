using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public abstract class PlayerBasicInfoDataContainerBase : IPlayerBasicInfoDataContainerBase
{
	private PlayerBasicInfoDataSectionBase _0024KzA;

	public virtual void _0024hMd(PlayerBasicInfoDataSectionBase _1)
	{
		_0024KzA = _1;
	}

	public string _0024HMd()
	{
		return _0024KzA.m_playerBasicInfo.PlatformId;
	}

	public string _0024iMd()
	{
		return _0024KzA.m_playerBasicInfo.PlayerName;
	}

	public int _0024IMd()
	{
		return _0024KzA.m_playerBasicInfo.Gender;
	}

	public void _0024jMd(string _1)
	{
		_0024KzA.m_playerBasicInfo.PlayerName = _1;
		_0024KzA._0024scd();
	}

	public void _0024JMd(DateTime _1)
	{
		_0024KzA.m_playerBasicInfo.BanNameChangeEndTime = _1;
		_0024KzA._0024scd();
	}

	public bool _0024kMd(DateTime _1)
	{
		return _0024KzA.m_playerBasicInfo.BanNameChangeEndTime < _1;
	}

	public void _0024KMd(bool _1)
	{
		_0024KzA.m_playerBasicInfo.HasGuideChangeName = _1;
		_0024KzA._0024scd();
	}

	public bool _0024lMd()
	{
		return _0024KzA.m_playerBasicInfo.HasGuideChangeName;
	}

	public DateTime _0024LMd()
	{
		return _0024KzA.m_playerBasicInfo.CreateTime;
	}

	public void _0024mMd(DateTime _1)
	{
		_0024KzA.m_playerBasicInfo.CreateTime = _1;
		_0024KzA._0024scd();
	}

	public DateTime _0024MMd()
	{
		return _0024KzA.m_playerBasicInfo.BackFlowTime;
	}

	public void _0024nMd(DateTime _1)
	{
		_0024KzA.m_playerBasicInfo.BackFlowTime = _1;
		_0024KzA._0024scd();
	}

	public int _0024NMd()
	{
		return _0024KzA.m_playerBasicInfo.Level;
	}

	public int _0024oMd()
	{
		return _0024KzA.m_playerBasicInfo.Exp;
	}

	public void _0024OMd(int _1)
	{
		_0024KzA.m_playerBasicInfo.Level = _1;
		_0024KzA._0024scd();
	}

	public void _0024pMd(int _1)
	{
		_0024KzA.m_playerBasicInfo.Exp = _1;
		_0024KzA._0024scd();
	}

	public IEnumerable<int> _0024PMd()
	{
		return _0024KzA.m_playerBasicInfo.UnLockedHeadFrameIds;
	}

	public bool _0024qMd(int _1)
	{
		return _0024KzA.m_playerBasicInfo.UnLockedHeadFrameIds.Contains(_1);
	}

	public void _0024QMd(int _1)
	{
		_0024KzA.m_playerBasicInfo.UnLockedHeadFrameIds.Add(_1);
		_0024KzA._0024scd();
	}

	public void _0024rMd(int _1)
	{
		if (_0024KzA.m_playerBasicInfo.UnLockedHeadFrameIds.Contains(_1))
		{
			_0024KzA.m_playerBasicInfo.UnLockedHeadFrameIds.Remove(_1);
			_0024KzA._0024scd();
		}
	}

	public IEnumerable<int> _0024RMd()
	{
		return _0024KzA.m_playerBasicInfo.UnlockedHeadIconIds;
	}

	public bool _0024sMd(int _1)
	{
		return _0024KzA.m_playerBasicInfo.UnlockedHeadIconIds.Contains(_1);
	}

	public void _0024SMd(int _1)
	{
		if (!_0024sMd(_1))
		{
			_0024KzA.m_playerBasicInfo.UnlockedHeadIconIds.Add(_1);
			_0024KzA._0024scd();
		}
	}

	public long _0024tMd()
	{
		return _0024KzA.m_playerBasicInfo.HeadIcon;
	}

	public int _0024TMd()
	{
		return HeadIconTools.GetHeadPortrait(_0024KzA.m_playerBasicInfo.HeadIcon);
	}

	public void _0024uMd(int _1)
	{
		HeadIconTools.SetHeadPortrait(ref _0024KzA.m_playerBasicInfo.HeadIcon, _1);
		_0024KzA._0024scd();
	}

	public void _0024UMd(int _1)
	{
		HeadIconTools.SetHeadPortrait(ref _0024KzA.m_playerBasicInfo.HeadBattleShow, _1);
		_0024KzA._0024scd();
	}

	public int _0024vMd()
	{
		return HeadIconTools.GetHeadPortrait(_0024KzA.m_playerBasicInfo.HeadBattleShow);
	}

	public void _0024VMd(int _1)
	{
		HeadIconTools.SetCharSkin(ref _0024KzA.m_playerBasicInfo.HeadBattleShow, _1);
		_0024KzA._0024scd();
	}

	public int _0024wMd()
	{
		return HeadIconTools.GetCharSkin(_0024KzA.m_playerBasicInfo.HeadBattleShow);
	}

	public long _0024WMd()
	{
		return _0024KzA.m_playerBasicInfo.HeadBattleShow;
	}

	public int _0024xMd()
	{
		return HeadIconTools.GetCharSkin(_0024KzA.m_playerBasicInfo.HeadIcon);
	}

	public void _0024XMd(int _1)
	{
		HeadIconTools.SetCharRarity(ref _0024KzA.m_playerBasicInfo.HeadIcon, _1);
		_0024KzA._0024scd();
	}

	public int _0024yMd()
	{
		return HeadIconTools.GetCharRarity(_0024KzA.m_playerBasicInfo.HeadIcon);
	}

	public void _0024YMd(int _1)
	{
		HeadIconTools.SetCharSkin(ref _0024KzA.m_playerBasicInfo.HeadIcon, _1);
		_0024KzA._0024scd();
	}

	public int _0024zMd()
	{
		return HeadIconTools.GetHeadFrame(_0024KzA.m_playerBasicInfo.HeadIcon);
	}

	public void _0024ZMd(int _1)
	{
		HeadIconTools.SetHeadFrame(ref _0024KzA.m_playerBasicInfo.HeadIcon, _1);
		_0024KzA._0024scd();
	}

	public void _0024and(PeakArenaFlag _1)
	{
		_0024KzA.m_playerBasicInfo.PeakArenaFlag.SetABit((int)_1);
		_0024KzA._0024scd();
	}

	public void _0024And(PeakArenaFlag _1)
	{
		if (_0024KzA.m_playerBasicInfo.PeakArenaFlag.IsBitSet((int)_1))
		{
			_0024KzA.m_playerBasicInfo.PeakArenaFlag.CleanABit((int)_1);
			_0024KzA._0024scd();
		}
	}

	public bool _0024bnd(PeakArenaFlag _1)
	{
		return _0024KzA.m_playerBasicInfo.PeakArenaFlag.IsBitSet((int)_1);
	}

	public IEnumerable<int> _0024Bnd()
	{
		return _0024KzA.m_playerBasicInfo.PeakArenaFlag.GetAllBitSets();
	}

	public IEnumerable<int> _0024cnd()
	{
		return _0024KzA.m_playerBasicInfo.UnLockedPetIds;
	}

	public void _0024Cnd(int _1)
	{
		_0024KzA.m_playerBasicInfo.PetId = _1;
		_0024KzA._0024scd();
	}

	public int _0024dnd()
	{
		return _0024KzA.m_playerBasicInfo.PetId;
	}

	public void _0024Dnd(int _1)
	{
		_0024KzA.m_playerBasicInfo.UnLockedPetIds.Add(_1);
		_0024KzA._0024scd();
	}

	public bool _0024end(int _1)
	{
		return _0024KzA.m_playerBasicInfo.GuideCompleteFlag.IsBitSet(_1);
	}

	public IEnumerable<int> _0024End()
	{
		return _0024KzA.m_playerBasicInfo.GuideCompleteFlag.GetAllBitSets();
	}

	public void _0024fnd(List<int> _1)
	{
		_0024KzA.m_playerBasicInfo.GuideCompleteFlag.SetBits(_1);
		_0024KzA._0024scd();
	}

	public bool _0024Fnd(GameFunctionType _1)
	{
		return _0024KzA.m_playerBasicInfo.FuncOpenFlag.IsBitSet((int)_1);
	}

	public IEnumerable<int> _0024gnd()
	{
		return _0024KzA.m_playerBasicInfo.FuncOpenFlag.GetAllBitSets();
	}

	public void _0024Gnd(IEnumerable<GameFunctionType> _1)
	{
		foreach (GameFunctionType item in _1)
		{
			_0024KzA.m_playerBasicInfo.FuncOpenFlag.SetABit((int)item);
		}
		_0024KzA._0024scd();
	}

	public void _0024hnd(IEnumerable<GameFunctionType> _1)
	{
		foreach (GameFunctionType item in _1)
		{
			_0024KzA.m_playerBasicInfo.FuncOpenFlag.CleanABit((int)item);
		}
		_0024KzA._0024scd();
	}

	public void _0024gSb()
	{
		_0024KzA.m_playerBasicInfo.GuideCompleteFlag.Clear();
		_0024KzA._0024scd();
	}

	public void _0024Hnd(List<int> _1)
	{
		_0024KzA.m_playerBasicInfo.GuideCompleteFlag.CleanBits(_1);
		_0024KzA._0024scd();
	}

	public void _0024ind()
	{
		_0024KzA.m_playerBasicInfo.GuideCompleteFlag.Clear();
		_0024KzA._0024scd();
	}

	public void _0024Ind(int _1)
	{
		_0024KzA.m_playerBasicInfo.Energy += _1;
		_0024KzA._0024scd();
	}

	public void _0024jnd()
	{
		_0024KzA.m_playerBasicInfo.Energy = 0;
		_0024KzA._0024scd();
	}

	public int _0024Jnd()
	{
		return _0024KzA.m_playerBasicInfo.Energy;
	}

	public void _0024knd(int _1)
	{
		_0024KzA.m_playerBasicInfo.Energy = _1;
		_0024KzA._0024scd();
	}

	public void _0024Knd(int _1)
	{
		_0024KzA.m_playerBasicInfo.BoxEnergy += _1;
		_0024KzA._0024scd();
	}

	public int _0024lnd()
	{
		return _0024KzA.m_playerBasicInfo.BoxEnergy;
	}

	public void _0024Lnd(int _1)
	{
		_0024KzA.m_playerBasicInfo.BoxEnergy = _1;
		_0024KzA._0024scd();
	}

	public int _0024mnd()
	{
		return _0024KzA.m_playerBasicInfo.BuyEnergyTimesDaily;
	}

	public void _0024Mnd(int _1)
	{
		_0024KzA.m_playerBasicInfo.BuyEnergyTimesDaily += _1;
		_0024KzA._0024scd();
	}

	public void _0024nnd()
	{
		_0024KzA.m_playerBasicInfo.BuyEnergyTimesDaily = 0;
		_0024KzA._0024scd();
	}

	public void _0024Nnd(CurrencyType _1, long _1, GameFunctionType _1, bool _1, bool _1)
	{
		if (_0024KzA.m_playerBasicInfo.Currencies.TryGetValue(_1, out var value) && _1 > 0 && value > long.MaxValue - _1)
		{
			_1 = long.MaxValue - value;
		}
		long num = value + _1;
		_0024KzA.m_playerBasicInfo.Currencies.set_Item(_1, num);
		DebugUtility._0024Odb("DC AddCurrency, UserId={0} type={1} count={2} causeId={3} isDailyLimit={4} isWeeklyLimit={5} now={6}", _0024KzA.m_playerBasicInfo.UserId, _1, _1, _1, _1, _1, num);
		if ((_1 > 0) & _1)
		{
			if (_0024KzA.m_playerBasicInfo.DailyGotLimitCurrencies.ContainsKey(_1))
			{
				long num2 = _0024KzA.m_playerBasicInfo.DailyGotLimitCurrencies.get_Item(_1);
				_0024KzA.m_playerBasicInfo.DailyGotLimitCurrencies.set_Item(_1, _1 + num2);
			}
			else
			{
				_0024KzA.m_playerBasicInfo.DailyGotLimitCurrencies.set_Item(_1, _1);
			}
		}
		if ((_1 > 0) & _1)
		{
			if (_0024KzA.m_playerBasicInfo.WeeklyGotLimitCurrencies.ContainsKey(_1))
			{
				long num3 = _0024KzA.m_playerBasicInfo.WeeklyGotLimitCurrencies.get_Item(_1);
				_0024KzA.m_playerBasicInfo.WeeklyGotLimitCurrencies.set_Item(_1, _1 + num3);
			}
			else
			{
				_0024KzA.m_playerBasicInfo.WeeklyGotLimitCurrencies.set_Item(_1, _1);
			}
		}
		_0024KzA._0024scd();
	}

	public void _0024ond()
	{
		_0024KzA.m_playerBasicInfo.DailyGotLimitCurrencies.Clear();
		_0024KzA._0024scd();
	}

	public void _0024Ond(CurrencyType _1)
	{
		if (_0024KzA.m_playerBasicInfo.DailyGotLimitCurrencies.Remove(_1))
		{
			_0024KzA._0024scd();
		}
	}

	public long _0024pnd(CurrencyType _1)
	{
		if (_0024KzA.m_playerBasicInfo.Currencies.ContainsKey(_1))
		{
			return _0024KzA.m_playerBasicInfo.Currencies.get_Item(_1);
		}
		return 0L;
	}

	public Dictionary<CurrencyType, long> _0024Pnd()
	{
		return _0024KzA.m_playerBasicInfo.Currencies;
	}

	public void _0024qnd(CurrencyType _1, long _1)
	{
		_0024KzA.m_playerBasicInfo.Currencies.set_Item(_1, _1);
		_0024KzA._0024scd();
	}

	public string _0024Qnd()
	{
		return _0024KzA.m_playerBasicInfo.UserId;
	}

	public DateTime _0024rnd()
	{
		return _0024KzA.m_playerBasicInfo.NextFlushPlayerActionTime;
	}

	public void _0024Rnd(DateTime _1)
	{
		_0024KzA.m_playerBasicInfo.NextFlushPlayerActionTime = _1;
		_0024KzA._0024scd();
	}

	public DateTime _0024snd()
	{
		return _0024KzA.m_playerBasicInfo.LoginTime;
	}

	public void _0024Snd(DateTime _1)
	{
		_0024KzA.m_playerBasicInfo.LoginTime = _1;
		_0024KzA._0024scd();
	}

	public DateTime _0024tnd()
	{
		return _0024KzA.m_playerBasicInfo.LogoutTime;
	}

	public DateTime _0024Tnd()
	{
		return _0024KzA.m_playerBasicInfo.EnergyFlushTime;
	}

	public bool _0024und()
	{
		return _0024KzA.m_playerBasicInfo.BoxEnergyFlush;
	}

	public void _0024Und(DateTime _1, bool _1)
	{
		if (!(_0024KzA.m_playerBasicInfo.EnergyFlushTime == _1))
		{
			_0024KzA.m_playerBasicInfo.EnergyFlushTime = _1;
			_0024KzA.m_playerBasicInfo.BoxEnergyFlush = _1;
			_0024KzA._0024scd();
		}
	}

	public DateTime _0024vnd()
	{
		return _0024KzA.m_playerBasicInfo.NextWeekFlushTime;
	}

	public void _0024Vnd(DateTime _1)
	{
		_0024KzA.m_playerBasicInfo.NextWeekFlushTime = _1;
		_0024KzA._0024scd();
	}

	public bool _0024wnd()
	{
		return _0024KzA.m_playerBasicInfo.BoxEnergyInit;
	}

	public void _0024Wnd()
	{
		_0024KzA.m_playerBasicInfo.BoxEnergyInit = true;
		_0024KzA._0024scd();
	}

	public int _0024xnd()
	{
		return _0024KzA.m_playerBasicInfo.VipLevel;
	}

	public void _0024Xnd(int _1)
	{
		_0024KzA.m_playerBasicInfo.VipLevel = _1;
		_0024KzA._0024scd();
	}

	public void _0024ynd(int _1)
	{
		_0024KzA.m_playerBasicInfo.AccumulateOnlinePeriod += _1;
		_0024KzA._0024scd();
	}

	public int _0024Ynd()
	{
		return _0024KzA.m_playerBasicInfo.AccumulateOnlinePeriod;
	}

	public void _0024znd(DateTime _1)
	{
		_0024KzA.m_funcProgressPoint = _1;
	}

	public DateTime _0024Znd()
	{
		return _0024KzA.m_funcProgressPoint;
	}

	public void _0024aNd(DateTime _1)
	{
		_0024KzA.m_skinShowProgressPoint = _1;
	}

	public DateTime _0024ANd()
	{
		return _0024KzA.m_skinShowProgressPoint;
	}

	public void _0024bNd(int _1)
	{
		_0024KzA.m_playerBasicInfo.RechargeRMBCount += _1;
		_0024KzA._0024scd();
	}

	public long _0024BNd()
	{
		return _0024KzA.m_playerBasicInfo.RechargeRMBCount;
	}

	public long _0024cNd(CurrencyType _1)
	{
		if (_0024KzA.m_playerBasicInfo.DailyGotLimitCurrencies.ContainsKey(_1))
		{
			return _0024KzA.m_playerBasicInfo.DailyGotLimitCurrencies.get_Item(_1);
		}
		return 0L;
	}

	public void _0024CNd()
	{
		_0024KzA.m_playerBasicInfo.WeeklyGotLimitCurrencies.Clear();
		_0024KzA._0024scd();
	}

	public void _0024dNd(CurrencyType _1)
	{
		if (_0024KzA.m_playerBasicInfo.WeeklyGotLimitCurrencies.Remove(_1))
		{
			_0024KzA._0024scd();
		}
	}

	public long _0024DNd(CurrencyType _1)
	{
		if (_0024KzA.m_playerBasicInfo.WeeklyGotLimitCurrencies.ContainsKey(_1))
		{
			return _0024KzA.m_playerBasicInfo.WeeklyGotLimitCurrencies.get_Item(_1);
		}
		return 0L;
	}

	public void _0024eNd(bool _1)
	{
		_0024KzA.m_playerBasicInfo.ArenaBattleInvitationFlag = _1;
		_0024KzA._0024scd();
	}

	public bool _0024ENd()
	{
		return _0024KzA.m_playerBasicInfo.ArenaBattleInvitationFlag;
	}

	public DateTime _0024fNd()
	{
		return _0024KzA.m_playerBasicInfo.ServerCreateTime;
	}

	public void _0024FNd(DateTime _1)
	{
		_0024KzA.m_playerBasicInfo.ServerCreateTime = _1;
	}

	public bool _0024gNd(CharacterShowSwitchType _1)
	{
		if (_0024KzA.m_playerBasicInfo.CharacterShowSwitchStates.TryGetValue(_1, out var value))
		{
			return value;
		}
		return true;
	}

	public bool _0024GNd()
	{
		if (_0024KzA.m_redPointInfo != null)
		{
			return _0024KzA.m_redPointInfo.Inited;
		}
		return false;
	}

	public PlayerBasicRedPointInfo _0024hNd()
	{
		return _0024KzA.m_redPointInfo;
	}

	public void _0024HNd(HashSet<int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_0024KzA.m_redPointInfo == null)
		{
			_0024KzA.m_redPointInfo = new PlayerBasicRedPointInfo();
		}
		_0024KzA.m_redPointInfo.Inited = true;
		_0024KzA.m_redPointInfo.RedPoints.Clear();
		foreach (int item in _1)
		{
			_0024KzA.m_redPointInfo.RedPoints.Add(item);
		}
		_0024KzA._0024scd();
	}

	public NoviceSpeedBuffInfo _0024iNd()
	{
		return _0024KzA.m_playerBasicInfo.NoviceSpeedInfo.CurrBuffInfo;
	}

	public bool _0024INd(NoviceSpeedBuffInfo _1)
	{
		_0024KzA.m_playerBasicInfo.NoviceSpeedInfo.CurrBuffInfo = _1;
		_0024KzA._0024scd();
		return true;
	}

	public bool _0024jNd()
	{
		_0024KzA.m_playerBasicInfo.NoviceSpeedInfo.CurrBuffInfo = null;
		_0024KzA._0024scd();
		return true;
	}

	public void _0024JNd(int _1)
	{
		if (!_0024KzA.m_playerBasicInfo.NoviceSpeedInfo.HistoryBuffIds.Contains(_1))
		{
			_0024KzA.m_playerBasicInfo.NoviceSpeedInfo.HistoryBuffIds.Add(_1);
			_0024KzA._0024scd();
		}
	}

	public bool _0024kNd(int _1)
	{
		return _0024KzA.m_playerBasicInfo.NoviceSpeedInfo.HistoryBuffIds.Contains(_1);
	}

	public void _0024KNd(int _1)
	{
		_0024KzA.m_playerBasicInfo.UnlockedTitles.Add(_1);
		_0024KzA._0024scd();
	}

	public IList<int> _0024lNd()
	{
		return _0024KzA.m_playerBasicInfo.UnlockedTitles;
	}

	public void _0024LNd(int _1)
	{
		_0024KzA.m_playerBasicInfo.TimeoutTitles.Add(_1);
		_0024KzA._0024scd();
	}

	public HashSet<int> _0024mNd()
	{
		return _0024KzA.m_playerBasicInfo.TimeoutTitles;
	}

	public IDictionary<int, DateTime> _0024MNd()
	{
		return _0024KzA.m_playerBasicInfo.UnlockedBadgeAndTime;
	}

	public void _0024nNd(int _1, DateTime _1)
	{
		_0024KzA.m_playerBasicInfo.UnlockedBadgeAndTime.Add(_1, _1);
		_0024KzA._0024scd();
	}

	public void _0024NNd(int _1, DateTime _1, int _1)
	{
		_0024KzA.m_playerBasicInfo.EquipedBadges.set_Item(_1, new KeyValuePair<int, DateTime>(_1, _1));
		_0024KzA._0024scd();
	}

	public void _0024oNd(Rarity _1, int _1)
	{
		_0024KzA.m_playerBasicInfo.UnlockedTrophiesRarityAndCount.get_Item(_1) += _1;
		_0024KzA._0024scd();
	}

	public IDictionary<Rarity, int> _0024ONd()
	{
		return _0024KzA.m_playerBasicInfo.UnlockedTrophiesRarityAndCount;
	}

	public IList<KeyValuePair<int, DateTime>> _0024pNd()
	{
		return _0024KzA.m_playerBasicInfo.EquipedBadges;
	}

	public int _0024PNd()
	{
		return _0024KzA.m_playerBasicInfo.EquipTitleId;
	}

	public void _0024qNd(int _1)
	{
		_0024KzA.m_playerBasicInfo.EquipTitleId = _1;
		_0024KzA._0024scd();
	}

	public PlayerLostRewardRetrievalInfo _0024QNd()
	{
		return _0024KzA.m_playerBasicInfo.RetrievalInfo;
	}

	public void _0024rNd(DateTime _1, int _1)
	{
		_0024KzA.m_playerBasicInfo.RetrievalInfo.TriggerTime = _1;
		_0024KzA.m_playerBasicInfo.RetrievalInfo.LostDayCount = _1;
		_0024KzA.m_playerBasicInfo.RetrievalInfo.CommonRetrieval = false;
		_0024KzA.m_playerBasicInfo.RetrievalInfo.PaidRetrieval = false;
		_0024KzA._0024scd();
	}

	public void _0024RNd(bool _1)
	{
		if (!_1)
		{
			_0024KzA.m_playerBasicInfo.RetrievalInfo.CommonRetrieval = true;
		}
		else
		{
			_0024KzA.m_playerBasicInfo.RetrievalInfo.PaidRetrieval = true;
		}
		_0024KzA._0024scd();
	}

	public void _0024sNd(CharacterShowSwitchType _1, bool _1)
	{
		_0024KzA.m_playerBasicInfo.CharacterShowSwitchStates.set_Item(_1, _1);
		_0024KzA._0024scd();
	}

	public int _0024SNd()
	{
		return _0024KzA.m_playerBasicInfo.VoucherNum;
	}

	public void _0024tNd(int _1)
	{
		if (_0024KzA.m_playerBasicInfo.VoucherNum != _1 && _1 >= 0)
		{
			_0024KzA.m_playerBasicInfo.VoucherNum = _1;
			_0024KzA._0024scd();
		}
	}
}
