using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public abstract class PlayerBasicInfoDataContainerBase : IPlayerBasicInfoDataContainerBase
{
	private PlayerBasicInfoDataSectionBase _0024gbb;

	public virtual void _0024lrd(PlayerBasicInfoDataSectionBase _1)
	{
		_0024gbb = _1;
	}

	public string _0024Lrd()
	{
		return _0024gbb.m_playerBasicInfo.PlatformId;
	}

	public string _0024mrd()
	{
		return _0024gbb.m_playerBasicInfo.PlayerName;
	}

	public int _0024Mrd()
	{
		return _0024gbb.m_playerBasicInfo.Gender;
	}

	public void _0024nrd(string _1)
	{
		_0024gbb.m_playerBasicInfo.PlayerName = _1;
		_0024gbb._0024uGd();
	}

	public void _0024Nrd(DateTime _1)
	{
		_0024gbb.m_playerBasicInfo.BanNameChangeEndTime = _1;
		_0024gbb._0024uGd();
	}

	public bool _0024ord(DateTime _1)
	{
		return _0024gbb.m_playerBasicInfo.BanNameChangeEndTime < _1;
	}

	public void _0024Ord(bool _1)
	{
		_0024gbb.m_playerBasicInfo.HasGuideChangeName = _1;
		_0024gbb._0024uGd();
	}

	public bool _0024prd()
	{
		return _0024gbb.m_playerBasicInfo.HasGuideChangeName;
	}

	public DateTime _0024Prd()
	{
		return _0024gbb.m_playerBasicInfo.CreateTime;
	}

	public void _0024qrd(DateTime _1)
	{
		_0024gbb.m_playerBasicInfo.CreateTime = _1;
		_0024gbb._0024uGd();
	}

	public DateTime _0024Qrd()
	{
		return _0024gbb.m_playerBasicInfo.BackFlowTime;
	}

	public void _0024rrd(DateTime _1)
	{
		_0024gbb.m_playerBasicInfo.BackFlowTime = _1;
		_0024gbb._0024uGd();
	}

	public int _0024Rrd()
	{
		return _0024gbb.m_playerBasicInfo.Level;
	}

	public int _0024srd()
	{
		return _0024gbb.m_playerBasicInfo.Exp;
	}

	public void _0024Srd(int _1)
	{
		_0024gbb.m_playerBasicInfo.Level = _1;
		_0024gbb._0024uGd();
	}

	public void _0024trd(int _1)
	{
		_0024gbb.m_playerBasicInfo.Exp = _1;
		_0024gbb._0024uGd();
	}

	public IEnumerable<int> _0024Trd()
	{
		return _0024gbb.m_playerBasicInfo.UnLockedHeadFrameIds;
	}

	public bool _0024urd(int _1)
	{
		return _0024gbb.m_playerBasicInfo.UnLockedHeadFrameIds.Contains(_1);
	}

	public void _0024Urd(int _1)
	{
		_0024gbb.m_playerBasicInfo.UnLockedHeadFrameIds.Add(_1);
		_0024gbb._0024uGd();
	}

	public void _0024vrd(int _1)
	{
		if (_0024gbb.m_playerBasicInfo.UnLockedHeadFrameIds.Contains(_1))
		{
			_0024gbb.m_playerBasicInfo.UnLockedHeadFrameIds.Remove(_1);
			_0024gbb._0024uGd();
		}
	}

	public IEnumerable<int> _0024Vrd()
	{
		return _0024gbb.m_playerBasicInfo.UnlockedHeadIconIds;
	}

	public bool _0024wrd(int _1)
	{
		return _0024gbb.m_playerBasicInfo.UnlockedHeadIconIds.Contains(_1);
	}

	public void _0024Wrd(int _1)
	{
		if (!_0024wrd(_1))
		{
			_0024gbb.m_playerBasicInfo.UnlockedHeadIconIds.Add(_1);
			_0024gbb._0024uGd();
		}
	}

	public long _0024xrd()
	{
		return _0024gbb.m_playerBasicInfo.HeadIcon;
	}

	public int _0024Xrd()
	{
		return HeadIconTools.GetHeadPortrait(_0024gbb.m_playerBasicInfo.HeadIcon);
	}

	public void _0024yrd(int _1)
	{
		HeadIconTools.SetHeadPortrait(ref _0024gbb.m_playerBasicInfo.HeadIcon, _1);
		_0024gbb._0024uGd();
	}

	public void _0024Yrd(int _1)
	{
		HeadIconTools.SetHeadPortrait(ref _0024gbb.m_playerBasicInfo.HeadBattleShow, _1);
		_0024gbb._0024uGd();
	}

	public int _0024zrd()
	{
		return HeadIconTools.GetHeadPortrait(_0024gbb.m_playerBasicInfo.HeadBattleShow);
	}

	public void _0024Zrd(int _1)
	{
		HeadIconTools.SetCharSkin(ref _0024gbb.m_playerBasicInfo.HeadBattleShow, _1);
		_0024gbb._0024uGd();
	}

	public int _0024aRd()
	{
		return HeadIconTools.GetCharSkin(_0024gbb.m_playerBasicInfo.HeadBattleShow);
	}

	public long _0024ARd()
	{
		return _0024gbb.m_playerBasicInfo.HeadBattleShow;
	}

	public int _0024bRd()
	{
		return HeadIconTools.GetCharSkin(_0024gbb.m_playerBasicInfo.HeadIcon);
	}

	public void _0024BRd(int _1)
	{
		HeadIconTools.SetCharRarity(ref _0024gbb.m_playerBasicInfo.HeadIcon, _1);
		_0024gbb._0024uGd();
	}

	public int _0024cRd()
	{
		return HeadIconTools.GetCharRarity(_0024gbb.m_playerBasicInfo.HeadIcon);
	}

	public void _0024CRd(int _1)
	{
		HeadIconTools.SetCharSkin(ref _0024gbb.m_playerBasicInfo.HeadIcon, _1);
		_0024gbb._0024uGd();
	}

	public int _0024dRd()
	{
		return HeadIconTools.GetHeadFrame(_0024gbb.m_playerBasicInfo.HeadIcon);
	}

	public void _0024DRd(int _1)
	{
		HeadIconTools.SetHeadFrame(ref _0024gbb.m_playerBasicInfo.HeadIcon, _1);
		_0024gbb._0024uGd();
	}

	public void _0024eRd(PeakArenaFlag _1)
	{
		_0024gbb.m_playerBasicInfo.PeakArenaFlag.SetABit((int)_1);
		_0024gbb._0024uGd();
	}

	public void _0024ERd(PeakArenaFlag _1)
	{
		if (_0024gbb.m_playerBasicInfo.PeakArenaFlag.IsBitSet((int)_1))
		{
			_0024gbb.m_playerBasicInfo.PeakArenaFlag.CleanABit((int)_1);
			_0024gbb._0024uGd();
		}
	}

	public bool _0024fRd(PeakArenaFlag _1)
	{
		return _0024gbb.m_playerBasicInfo.PeakArenaFlag.IsBitSet((int)_1);
	}

	public IEnumerable<int> _0024FRd()
	{
		return _0024gbb.m_playerBasicInfo.PeakArenaFlag.GetAllBitSets();
	}

	public IEnumerable<int> _0024gRd()
	{
		return _0024gbb.m_playerBasicInfo.UnLockedPetIds;
	}

	public void _0024GRd(int _1)
	{
		_0024gbb.m_playerBasicInfo.PetId = _1;
		_0024gbb._0024uGd();
	}

	public int _0024hRd()
	{
		return _0024gbb.m_playerBasicInfo.PetId;
	}

	public void _0024HRd(int _1)
	{
		_0024gbb.m_playerBasicInfo.UnLockedPetIds.Add(_1);
		_0024gbb._0024uGd();
	}

	public bool _0024iRd(int _1)
	{
		return _0024gbb.m_playerBasicInfo.GuideCompleteFlag.IsBitSet(_1);
	}

	public IEnumerable<int> _0024IRd()
	{
		return _0024gbb.m_playerBasicInfo.GuideCompleteFlag.GetAllBitSets();
	}

	public void _0024jRd(List<int> _1)
	{
		_0024gbb.m_playerBasicInfo.GuideCompleteFlag.SetBits(_1);
		_0024gbb._0024uGd();
	}

	public bool _0024JRd(GameFunctionType _1)
	{
		return _0024gbb.m_playerBasicInfo.FuncOpenFlag.IsBitSet((int)_1);
	}

	public IEnumerable<int> _0024kRd()
	{
		return _0024gbb.m_playerBasicInfo.FuncOpenFlag.GetAllBitSets();
	}

	public void _0024KRd(IEnumerable<GameFunctionType> _1)
	{
		foreach (GameFunctionType item in _1)
		{
			_0024gbb.m_playerBasicInfo.FuncOpenFlag.SetABit((int)item);
		}
		_0024gbb._0024uGd();
	}

	public void _0024lRd(IEnumerable<GameFunctionType> _1)
	{
		foreach (GameFunctionType item in _1)
		{
			_0024gbb.m_playerBasicInfo.FuncOpenFlag.CleanABit((int)item);
		}
		_0024gbb._0024uGd();
	}

	public void _0024KSb()
	{
		_0024gbb.m_playerBasicInfo.GuideCompleteFlag.Clear();
		_0024gbb._0024uGd();
	}

	public void _0024LRd(List<int> _1)
	{
		_0024gbb.m_playerBasicInfo.GuideCompleteFlag.CleanBits(_1);
		_0024gbb._0024uGd();
	}

	public void _0024mRd()
	{
		_0024gbb.m_playerBasicInfo.GuideCompleteFlag.Clear();
		_0024gbb._0024uGd();
	}

	public void _0024MRd(int _1)
	{
		_0024gbb.m_playerBasicInfo.Energy += _1;
		_0024gbb._0024uGd();
	}

	public void _0024nRd()
	{
		_0024gbb.m_playerBasicInfo.Energy = 0;
		_0024gbb._0024uGd();
	}

	public int _0024NRd()
	{
		return _0024gbb.m_playerBasicInfo.Energy;
	}

	public void _0024oRd(int _1)
	{
		_0024gbb.m_playerBasicInfo.Energy = _1;
		_0024gbb._0024uGd();
	}

	public void _0024ORd(int _1)
	{
		_0024gbb.m_playerBasicInfo.BoxEnergy += _1;
		_0024gbb._0024uGd();
	}

	public int _0024pRd()
	{
		return _0024gbb.m_playerBasicInfo.BoxEnergy;
	}

	public void _0024PRd(int _1)
	{
		_0024gbb.m_playerBasicInfo.BoxEnergy = _1;
		_0024gbb._0024uGd();
	}

	public int _0024qRd()
	{
		return _0024gbb.m_playerBasicInfo.BuyEnergyTimesDaily;
	}

	public void _0024QRd(int _1)
	{
		_0024gbb.m_playerBasicInfo.BuyEnergyTimesDaily += _1;
		_0024gbb._0024uGd();
	}

	public void _0024rRd()
	{
		_0024gbb.m_playerBasicInfo.BuyEnergyTimesDaily = 0;
		_0024gbb._0024uGd();
	}

	public void _0024RRd(CurrencyType _1, long _1, GameFunctionType _1, bool _1, bool _1)
	{
		if (_0024gbb.m_playerBasicInfo.Currencies.TryGetValue(_1, out var value) && _1 > 0 && value > long.MaxValue - _1)
		{
			_1 = long.MaxValue - value;
		}
		long num = value + _1;
		_0024gbb.m_playerBasicInfo.Currencies.set_Item(_1, num);
		DebugUtility._0024qdb("DC AddCurrency, UserId={0} type={1} count={2} causeId={3} isDailyLimit={4} isWeeklyLimit={5} now={6}", _0024gbb.m_playerBasicInfo.UserId, _1, _1, _1, _1, _1, num);
		if ((_1 > 0) & _1)
		{
			if (_0024gbb.m_playerBasicInfo.DailyGotLimitCurrencies.ContainsKey(_1))
			{
				long num2 = _0024gbb.m_playerBasicInfo.DailyGotLimitCurrencies.get_Item(_1);
				_0024gbb.m_playerBasicInfo.DailyGotLimitCurrencies.set_Item(_1, _1 + num2);
			}
			else
			{
				_0024gbb.m_playerBasicInfo.DailyGotLimitCurrencies.set_Item(_1, _1);
			}
		}
		if ((_1 > 0) & _1)
		{
			if (_0024gbb.m_playerBasicInfo.WeeklyGotLimitCurrencies.ContainsKey(_1))
			{
				long num3 = _0024gbb.m_playerBasicInfo.WeeklyGotLimitCurrencies.get_Item(_1);
				_0024gbb.m_playerBasicInfo.WeeklyGotLimitCurrencies.set_Item(_1, _1 + num3);
			}
			else
			{
				_0024gbb.m_playerBasicInfo.WeeklyGotLimitCurrencies.set_Item(_1, _1);
			}
		}
		_0024gbb._0024uGd();
	}

	public void _0024sRd()
	{
		_0024gbb.m_playerBasicInfo.DailyGotLimitCurrencies.Clear();
		_0024gbb._0024uGd();
	}

	public void _0024SRd(CurrencyType _1)
	{
		if (_0024gbb.m_playerBasicInfo.DailyGotLimitCurrencies.Remove(_1))
		{
			_0024gbb._0024uGd();
		}
	}

	public long _0024tRd(CurrencyType _1)
	{
		if (_0024gbb.m_playerBasicInfo.Currencies.ContainsKey(_1))
		{
			return _0024gbb.m_playerBasicInfo.Currencies.get_Item(_1);
		}
		return 0L;
	}

	public Dictionary<CurrencyType, long> _0024TRd()
	{
		return _0024gbb.m_playerBasicInfo.Currencies;
	}

	public void _0024uRd(CurrencyType _1, long _1)
	{
		_0024gbb.m_playerBasicInfo.Currencies.set_Item(_1, _1);
		_0024gbb._0024uGd();
	}

	public string _0024URd()
	{
		return _0024gbb.m_playerBasicInfo.UserId;
	}

	public DateTime _0024vRd()
	{
		return _0024gbb.m_playerBasicInfo.NextFlushPlayerActionTime;
	}

	public void _0024VRd(DateTime _1)
	{
		_0024gbb.m_playerBasicInfo.NextFlushPlayerActionTime = _1;
		_0024gbb._0024uGd();
	}

	public DateTime _0024wRd()
	{
		return _0024gbb.m_playerBasicInfo.LoginTime;
	}

	public void _0024WRd(DateTime _1)
	{
		_0024gbb.m_playerBasicInfo.LoginTime = _1;
		_0024gbb._0024uGd();
	}

	public DateTime _0024xRd()
	{
		return _0024gbb.m_playerBasicInfo.LogoutTime;
	}

	public DateTime _0024XRd()
	{
		return _0024gbb.m_playerBasicInfo.EnergyFlushTime;
	}

	public bool _0024yRd()
	{
		return _0024gbb.m_playerBasicInfo.BoxEnergyFlush;
	}

	public void _0024YRd(DateTime _1, bool _1)
	{
		if (!(_0024gbb.m_playerBasicInfo.EnergyFlushTime == _1))
		{
			_0024gbb.m_playerBasicInfo.EnergyFlushTime = _1;
			_0024gbb.m_playerBasicInfo.BoxEnergyFlush = _1;
			_0024gbb._0024uGd();
		}
	}

	public DateTime _0024zRd()
	{
		return _0024gbb.m_playerBasicInfo.NextWeekFlushTime;
	}

	public void _0024ZRd(DateTime _1)
	{
		_0024gbb.m_playerBasicInfo.NextWeekFlushTime = _1;
		_0024gbb._0024uGd();
	}

	public bool _0024asd()
	{
		return _0024gbb.m_playerBasicInfo.BoxEnergyInit;
	}

	public void _0024Asd()
	{
		_0024gbb.m_playerBasicInfo.BoxEnergyInit = true;
		_0024gbb._0024uGd();
	}

	public int _0024bsd()
	{
		return _0024gbb.m_playerBasicInfo.VipLevel;
	}

	public void _0024Bsd(int _1)
	{
		_0024gbb.m_playerBasicInfo.VipLevel = _1;
		_0024gbb._0024uGd();
	}

	public void _0024csd(int _1)
	{
		_0024gbb.m_playerBasicInfo.AccumulateOnlinePeriod += _1;
		_0024gbb._0024uGd();
	}

	public int _0024Csd()
	{
		return _0024gbb.m_playerBasicInfo.AccumulateOnlinePeriod;
	}

	public void _0024dsd(DateTime _1)
	{
		_0024gbb.m_funcProgressPoint = _1;
	}

	public DateTime _0024Dsd()
	{
		return _0024gbb.m_funcProgressPoint;
	}

	public void _0024esd(DateTime _1)
	{
		_0024gbb.m_skinShowProgressPoint = _1;
	}

	public DateTime _0024Esd()
	{
		return _0024gbb.m_skinShowProgressPoint;
	}

	public void _0024fsd(int _1)
	{
		_0024gbb.m_playerBasicInfo.RechargeRMBCount += _1;
		_0024gbb._0024uGd();
	}

	public long _0024Fsd()
	{
		return _0024gbb.m_playerBasicInfo.RechargeRMBCount;
	}

	public long _0024gsd(CurrencyType _1)
	{
		if (_0024gbb.m_playerBasicInfo.DailyGotLimitCurrencies.ContainsKey(_1))
		{
			return _0024gbb.m_playerBasicInfo.DailyGotLimitCurrencies.get_Item(_1);
		}
		return 0L;
	}

	public void _0024Gsd()
	{
		_0024gbb.m_playerBasicInfo.WeeklyGotLimitCurrencies.Clear();
		_0024gbb._0024uGd();
	}

	public void _0024hsd(CurrencyType _1)
	{
		if (_0024gbb.m_playerBasicInfo.WeeklyGotLimitCurrencies.Remove(_1))
		{
			_0024gbb._0024uGd();
		}
	}

	public long _0024Hsd(CurrencyType _1)
	{
		if (_0024gbb.m_playerBasicInfo.WeeklyGotLimitCurrencies.ContainsKey(_1))
		{
			return _0024gbb.m_playerBasicInfo.WeeklyGotLimitCurrencies.get_Item(_1);
		}
		return 0L;
	}

	public void _0024isd(bool _1)
	{
		_0024gbb.m_playerBasicInfo.ArenaBattleInvitationFlag = _1;
		_0024gbb._0024uGd();
	}

	public bool _0024Isd()
	{
		return _0024gbb.m_playerBasicInfo.ArenaBattleInvitationFlag;
	}

	public DateTime _0024jsd()
	{
		return _0024gbb.m_playerBasicInfo.ServerCreateTime;
	}

	public void _0024Jsd(DateTime _1)
	{
		_0024gbb.m_playerBasicInfo.ServerCreateTime = _1;
	}

	public bool _0024ksd(CharacterShowSwitchType _1)
	{
		if (_0024gbb.m_playerBasicInfo.CharacterShowSwitchStates.TryGetValue(_1, out var value))
		{
			return value;
		}
		return true;
	}

	public bool _0024Ksd()
	{
		if (_0024gbb.m_redPointInfo != null)
		{
			return _0024gbb.m_redPointInfo.Inited;
		}
		return false;
	}

	public PlayerBasicRedPointInfo _0024lsd()
	{
		return _0024gbb.m_redPointInfo;
	}

	public void _0024Lsd(HashSet<int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_0024gbb.m_redPointInfo == null)
		{
			_0024gbb.m_redPointInfo = new PlayerBasicRedPointInfo();
		}
		_0024gbb.m_redPointInfo.Inited = true;
		_0024gbb.m_redPointInfo.RedPoints.Clear();
		foreach (int item in _1)
		{
			_0024gbb.m_redPointInfo.RedPoints.Add(item);
		}
		_0024gbb._0024uGd();
	}

	public NoviceSpeedBuffInfo _0024msd()
	{
		return _0024gbb.m_playerBasicInfo.NoviceSpeedInfo.CurrBuffInfo;
	}

	public bool _0024Msd(NoviceSpeedBuffInfo _1)
	{
		_0024gbb.m_playerBasicInfo.NoviceSpeedInfo.CurrBuffInfo = _1;
		_0024gbb._0024uGd();
		return true;
	}

	public bool _0024nsd()
	{
		_0024gbb.m_playerBasicInfo.NoviceSpeedInfo.CurrBuffInfo = null;
		_0024gbb._0024uGd();
		return true;
	}

	public void _0024Nsd(int _1)
	{
		if (!_0024gbb.m_playerBasicInfo.NoviceSpeedInfo.HistoryBuffIds.Contains(_1))
		{
			_0024gbb.m_playerBasicInfo.NoviceSpeedInfo.HistoryBuffIds.Add(_1);
			_0024gbb._0024uGd();
		}
	}

	public bool _0024osd(int _1)
	{
		return _0024gbb.m_playerBasicInfo.NoviceSpeedInfo.HistoryBuffIds.Contains(_1);
	}

	public void _0024Osd(int _1)
	{
		_0024gbb.m_playerBasicInfo.UnlockedTitles.Add(_1);
		_0024gbb._0024uGd();
	}

	public IList<int> _0024psd()
	{
		return _0024gbb.m_playerBasicInfo.UnlockedTitles;
	}

	public void _0024Psd(int _1)
	{
		_0024gbb.m_playerBasicInfo.TimeoutTitles.Add(_1);
		_0024gbb._0024uGd();
	}

	public HashSet<int> _0024qsd()
	{
		return _0024gbb.m_playerBasicInfo.TimeoutTitles;
	}

	public IDictionary<int, DateTime> _0024Qsd()
	{
		return _0024gbb.m_playerBasicInfo.UnlockedBadgeAndTime;
	}

	public void _0024rsd(int _1, DateTime _1)
	{
		_0024gbb.m_playerBasicInfo.UnlockedBadgeAndTime.Add(_1, _1);
		_0024gbb._0024uGd();
	}

	public void _0024Rsd(int _1, DateTime _1, int _1)
	{
		_0024gbb.m_playerBasicInfo.EquipedBadges.set_Item(_1, new KeyValuePair<int, DateTime>(_1, _1));
		_0024gbb._0024uGd();
	}

	public void _0024ssd(Rarity _1, int _1)
	{
		_0024gbb.m_playerBasicInfo.UnlockedTrophiesRarityAndCount.get_Item(_1) += _1;
		_0024gbb._0024uGd();
	}

	public IDictionary<Rarity, int> _0024Ssd()
	{
		return _0024gbb.m_playerBasicInfo.UnlockedTrophiesRarityAndCount;
	}

	public IList<KeyValuePair<int, DateTime>> _0024tsd()
	{
		return _0024gbb.m_playerBasicInfo.EquipedBadges;
	}

	public int _0024Tsd()
	{
		return _0024gbb.m_playerBasicInfo.EquipTitleId;
	}

	public void _0024usd(int _1)
	{
		_0024gbb.m_playerBasicInfo.EquipTitleId = _1;
		_0024gbb._0024uGd();
	}

	public PlayerLostRewardRetrievalInfo _0024Usd()
	{
		return _0024gbb.m_playerBasicInfo.RetrievalInfo;
	}

	public void _0024vsd(DateTime _1, int _1)
	{
		_0024gbb.m_playerBasicInfo.RetrievalInfo.TriggerTime = _1;
		_0024gbb.m_playerBasicInfo.RetrievalInfo.LostDayCount = _1;
		_0024gbb.m_playerBasicInfo.RetrievalInfo.CommonRetrieval = false;
		_0024gbb.m_playerBasicInfo.RetrievalInfo.PaidRetrieval = false;
		_0024gbb._0024uGd();
	}

	public void _0024Vsd(bool _1)
	{
		if (!_1)
		{
			_0024gbb.m_playerBasicInfo.RetrievalInfo.CommonRetrieval = true;
		}
		else
		{
			_0024gbb.m_playerBasicInfo.RetrievalInfo.PaidRetrieval = true;
		}
		_0024gbb._0024uGd();
	}

	public void _0024wsd(CharacterShowSwitchType _1, bool _1)
	{
		_0024gbb.m_playerBasicInfo.CharacterShowSwitchStates.set_Item(_1, _1);
		_0024gbb._0024uGd();
	}

	public int _0024Wsd()
	{
		return _0024gbb.m_playerBasicInfo.VoucherNum;
	}

	public void _0024xsd(int _1)
	{
		if (_0024gbb.m_playerBasicInfo.VoucherNum != _1 && _1 >= 0)
		{
			_0024gbb.m_playerBasicInfo.VoucherNum = _1;
			_0024gbb._0024uGd();
		}
	}
}
