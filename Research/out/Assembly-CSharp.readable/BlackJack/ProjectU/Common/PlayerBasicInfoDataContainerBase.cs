using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public abstract class PlayerBasicInfoDataContainerBase : IPlayerBasicInfoDataContainerBase
{
	private PlayerBasicInfoDataSectionBase _0024DBb;

	public virtual void _0024nsd(PlayerBasicInfoDataSectionBase p1)
	{
		_0024DBb = p1;
	}

	public string _0024Nsd()
	{
		return _0024DBb.m_playerBasicInfo.PlatformId;
	}

	public string _0024osd()
	{
		return _0024DBb.m_playerBasicInfo.PlayerName;
	}

	public int _0024Osd()
	{
		return _0024DBb.m_playerBasicInfo.Gender;
	}

	public void _0024psd(string p1)
	{
		_0024DBb.m_playerBasicInfo.PlayerName = p1;
		_0024DBb._0024wHd();
	}

	public void _0024Psd(DateTime p1)
	{
		_0024DBb.m_playerBasicInfo.BanNameChangeEndTime = p1;
		_0024DBb._0024wHd();
	}

	public bool _0024qsd(DateTime p1)
	{
		return _0024DBb.m_playerBasicInfo.BanNameChangeEndTime < p1;
	}

	public void _0024Qsd(bool p1)
	{
		_0024DBb.m_playerBasicInfo.HasGuideChangeName = p1;
		_0024DBb._0024wHd();
	}

	public bool _0024rsd()
	{
		return _0024DBb.m_playerBasicInfo.HasGuideChangeName;
	}

	public DateTime _0024Rsd()
	{
		return _0024DBb.m_playerBasicInfo.CreateTime;
	}

	public void _0024ssd(DateTime p1)
	{
		_0024DBb.m_playerBasicInfo.CreateTime = p1;
		_0024DBb._0024wHd();
	}

	public DateTime _0024Ssd()
	{
		return _0024DBb.m_playerBasicInfo.BackFlowTime;
	}

	public void _0024tsd(DateTime p1)
	{
		_0024DBb.m_playerBasicInfo.BackFlowTime = p1;
		_0024DBb._0024wHd();
	}

	public int _0024Tsd()
	{
		return _0024DBb.m_playerBasicInfo.Level;
	}

	public int _0024usd()
	{
		return _0024DBb.m_playerBasicInfo.Exp;
	}

	public void _0024Usd(int p1)
	{
		_0024DBb.m_playerBasicInfo.Level = p1;
		_0024DBb._0024wHd();
	}

	public void _0024vsd(int p1)
	{
		_0024DBb.m_playerBasicInfo.Exp = p1;
		_0024DBb._0024wHd();
	}

	public IEnumerable<int> _0024Vsd()
	{
		return _0024DBb.m_playerBasicInfo.UnLockedHeadFrameIds;
	}

	public bool _0024wsd(int p1)
	{
		return _0024DBb.m_playerBasicInfo.UnLockedHeadFrameIds.Contains(p1);
	}

	public void _0024Wsd(int p1)
	{
		_0024DBb.m_playerBasicInfo.UnLockedHeadFrameIds.Add(p1);
		_0024DBb._0024wHd();
	}

	public void _0024xsd(int p1)
	{
		if (_0024DBb.m_playerBasicInfo.UnLockedHeadFrameIds.Contains(p1))
		{
			_0024DBb.m_playerBasicInfo.UnLockedHeadFrameIds.Remove(p1);
			_0024DBb._0024wHd();
		}
	}

	public IEnumerable<int> _0024Xsd()
	{
		return _0024DBb.m_playerBasicInfo.UnlockedHeadIconIds;
	}

	public bool _0024ysd(int p1)
	{
		return _0024DBb.m_playerBasicInfo.UnlockedHeadIconIds.Contains(p1);
	}

	public void _0024Ysd(int p1)
	{
		if (!_0024ysd(p1))
		{
			_0024DBb.m_playerBasicInfo.UnlockedHeadIconIds.Add(p1);
			_0024DBb._0024wHd();
		}
	}

	public long _0024zsd()
	{
		return _0024DBb.m_playerBasicInfo.HeadIcon;
	}

	public int _0024Zsd()
	{
		return HeadIconTools.GetHeadPortrait(_0024DBb.m_playerBasicInfo.HeadIcon);
	}

	public void _0024aSd(int p1)
	{
		HeadIconTools.SetHeadPortrait(ref _0024DBb.m_playerBasicInfo.HeadIcon, p1);
		_0024DBb._0024wHd();
	}

	public void _0024ASd(int p1)
	{
		HeadIconTools.SetHeadPortrait(ref _0024DBb.m_playerBasicInfo.HeadBattleShow, p1);
		_0024DBb._0024wHd();
	}

	public int _0024bSd()
	{
		return HeadIconTools.GetHeadPortrait(_0024DBb.m_playerBasicInfo.HeadBattleShow);
	}

	public void _0024BSd(int p1)
	{
		HeadIconTools.SetCharSkin(ref _0024DBb.m_playerBasicInfo.HeadBattleShow, p1);
		_0024DBb._0024wHd();
	}

	public int _0024cSd()
	{
		return HeadIconTools.GetCharSkin(_0024DBb.m_playerBasicInfo.HeadBattleShow);
	}

	public long _0024CSd()
	{
		return _0024DBb.m_playerBasicInfo.HeadBattleShow;
	}

	public int _0024dSd()
	{
		return HeadIconTools.GetCharSkin(_0024DBb.m_playerBasicInfo.HeadIcon);
	}

	public void _0024DSd(int p1)
	{
		HeadIconTools.SetCharRarity(ref _0024DBb.m_playerBasicInfo.HeadIcon, p1);
		_0024DBb._0024wHd();
	}

	public int _0024eSd()
	{
		return HeadIconTools.GetCharRarity(_0024DBb.m_playerBasicInfo.HeadIcon);
	}

	public void _0024ESd(int p1)
	{
		HeadIconTools.SetCharSkin(ref _0024DBb.m_playerBasicInfo.HeadIcon, p1);
		_0024DBb._0024wHd();
	}

	public int _0024fSd()
	{
		return HeadIconTools.GetHeadFrame(_0024DBb.m_playerBasicInfo.HeadIcon);
	}

	public void _0024FSd(int p1)
	{
		HeadIconTools.SetHeadFrame(ref _0024DBb.m_playerBasicInfo.HeadIcon, p1);
		_0024DBb._0024wHd();
	}

	public void _0024gSd(PeakArenaFlag p1)
	{
		_0024DBb.m_playerBasicInfo.PeakArenaFlag.SetABit((int)p1);
		_0024DBb._0024wHd();
	}

	public void _0024GSd(PeakArenaFlag p1)
	{
		if (_0024DBb.m_playerBasicInfo.PeakArenaFlag.IsBitSet((int)p1))
		{
			_0024DBb.m_playerBasicInfo.PeakArenaFlag.CleanABit((int)p1);
			_0024DBb._0024wHd();
		}
	}

	public bool _0024hSd(PeakArenaFlag p1)
	{
		return _0024DBb.m_playerBasicInfo.PeakArenaFlag.IsBitSet((int)p1);
	}

	public IEnumerable<int> _0024HSd()
	{
		return _0024DBb.m_playerBasicInfo.PeakArenaFlag.GetAllBitSets();
	}

	public IEnumerable<int> _0024iSd()
	{
		return _0024DBb.m_playerBasicInfo.UnLockedPetIds;
	}

	public void _0024ISd(int p1)
	{
		_0024DBb.m_playerBasicInfo.PetId = p1;
		_0024DBb._0024wHd();
	}

	public int _0024jSd()
	{
		return _0024DBb.m_playerBasicInfo.PetId;
	}

	public void _0024JSd(int p1)
	{
		_0024DBb.m_playerBasicInfo.UnLockedPetIds.Add(p1);
		_0024DBb._0024wHd();
	}

	public bool _0024kSd(int p1)
	{
		return _0024DBb.m_playerBasicInfo.GuideCompleteFlag.IsBitSet(p1);
	}

	public IEnumerable<int> _0024KSd()
	{
		return _0024DBb.m_playerBasicInfo.GuideCompleteFlag.GetAllBitSets();
	}

	public void _0024lSd(List<int> p1)
	{
		_0024DBb.m_playerBasicInfo.GuideCompleteFlag.SetBits(p1);
		_0024DBb._0024wHd();
	}

	public bool _0024LSd(GameFunctionType p1)
	{
		return _0024DBb.m_playerBasicInfo.FuncOpenFlag.IsBitSet((int)p1);
	}

	public IEnumerable<int> _0024mSd()
	{
		return _0024DBb.m_playerBasicInfo.FuncOpenFlag.GetAllBitSets();
	}

	public void _0024MSd(IEnumerable<GameFunctionType> p1)
	{
		foreach (GameFunctionType item in p1)
		{
			_0024DBb.m_playerBasicInfo.FuncOpenFlag.SetABit((int)item);
		}
		_0024DBb._0024wHd();
	}

	public void _0024nSd(IEnumerable<GameFunctionType> p1)
	{
		foreach (GameFunctionType item in p1)
		{
			_0024DBb.m_playerBasicInfo.FuncOpenFlag.CleanABit((int)item);
		}
		_0024DBb._0024wHd();
	}

	public void _0024stb()
	{
		_0024DBb.m_playerBasicInfo.GuideCompleteFlag.Clear();
		_0024DBb._0024wHd();
	}

	public void _0024NSd(List<int> p1)
	{
		_0024DBb.m_playerBasicInfo.GuideCompleteFlag.CleanBits(p1);
		_0024DBb._0024wHd();
	}

	public void _0024oSd()
	{
		_0024DBb.m_playerBasicInfo.GuideCompleteFlag.Clear();
		_0024DBb._0024wHd();
	}

	public void _0024OSd(int p1)
	{
		_0024DBb.m_playerBasicInfo.Energy += p1;
		_0024DBb._0024wHd();
	}

	public void _0024pSd()
	{
		_0024DBb.m_playerBasicInfo.Energy = 0;
		_0024DBb._0024wHd();
	}

	public int _0024PSd()
	{
		return _0024DBb.m_playerBasicInfo.Energy;
	}

	public void _0024qSd(int p1)
	{
		_0024DBb.m_playerBasicInfo.Energy = p1;
		_0024DBb._0024wHd();
	}

	public void _0024QSd(int p1)
	{
		_0024DBb.m_playerBasicInfo.BoxEnergy += p1;
		_0024DBb._0024wHd();
	}

	public int _0024rSd()
	{
		return _0024DBb.m_playerBasicInfo.BoxEnergy;
	}

	public void _0024RSd(int p1)
	{
		_0024DBb.m_playerBasicInfo.BoxEnergy = p1;
		_0024DBb._0024wHd();
	}

	public int _0024sSd()
	{
		return _0024DBb.m_playerBasicInfo.BuyEnergyTimesDaily;
	}

	public void _0024SSd(int p1)
	{
		_0024DBb.m_playerBasicInfo.BuyEnergyTimesDaily += p1;
		_0024DBb._0024wHd();
	}

	public void _0024tSd()
	{
		_0024DBb.m_playerBasicInfo.BuyEnergyTimesDaily = 0;
		_0024DBb._0024wHd();
	}

	public void _0024TSd(CurrencyType p1, long p2, GameFunctionType p3, bool p4, bool p5)
	{
		if (_0024DBb.m_playerBasicInfo.Currencies.TryGetValue(p1, out var value) && p2 > 0 && value > long.MaxValue - p2)
		{
			p2 = long.MaxValue - value;
		}
		long num = value + p2;
		_0024DBb.m_playerBasicInfo.Currencies.set_Item(p1, num);
		DebugUtility._0024VDb("DC AddCurrency, UserId={0} type={1} count={2} causeId={3} isDailyLimit={4} isWeeklyLimit={5} now={6}", _0024DBb.m_playerBasicInfo.UserId, p1, p2, p3, p4, p5, num);
		if ((p2 > 0) & p4)
		{
			if (_0024DBb.m_playerBasicInfo.DailyGotLimitCurrencies.ContainsKey(p1))
			{
				long num2 = _0024DBb.m_playerBasicInfo.DailyGotLimitCurrencies.get_Item(p1);
				_0024DBb.m_playerBasicInfo.DailyGotLimitCurrencies.set_Item(p1, p2 + num2);
			}
			else
			{
				_0024DBb.m_playerBasicInfo.DailyGotLimitCurrencies.set_Item(p1, p2);
			}
		}
		if ((p2 > 0) & p5)
		{
			if (_0024DBb.m_playerBasicInfo.WeeklyGotLimitCurrencies.ContainsKey(p1))
			{
				long num3 = _0024DBb.m_playerBasicInfo.WeeklyGotLimitCurrencies.get_Item(p1);
				_0024DBb.m_playerBasicInfo.WeeklyGotLimitCurrencies.set_Item(p1, p2 + num3);
			}
			else
			{
				_0024DBb.m_playerBasicInfo.WeeklyGotLimitCurrencies.set_Item(p1, p2);
			}
		}
		_0024DBb._0024wHd();
	}

	public void _0024uSd()
	{
		_0024DBb.m_playerBasicInfo.DailyGotLimitCurrencies.Clear();
		_0024DBb._0024wHd();
	}

	public void _0024USd(CurrencyType p1)
	{
		if (_0024DBb.m_playerBasicInfo.DailyGotLimitCurrencies.Remove(p1))
		{
			_0024DBb._0024wHd();
		}
	}

	public long _0024vSd(CurrencyType p1)
	{
		if (_0024DBb.m_playerBasicInfo.Currencies.ContainsKey(p1))
		{
			return _0024DBb.m_playerBasicInfo.Currencies.get_Item(p1);
		}
		return 0L;
	}

	public Dictionary<CurrencyType, long> _0024VSd()
	{
		return _0024DBb.m_playerBasicInfo.Currencies;
	}

	public void _0024wSd(CurrencyType p1, long p2)
	{
		_0024DBb.m_playerBasicInfo.Currencies.set_Item(p1, p2);
		_0024DBb._0024wHd();
	}

	public string _0024WSd()
	{
		return _0024DBb.m_playerBasicInfo.UserId;
	}

	public DateTime _0024xSd()
	{
		return _0024DBb.m_playerBasicInfo.NextFlushPlayerActionTime;
	}

	public void _0024XSd(DateTime p1)
	{
		_0024DBb.m_playerBasicInfo.NextFlushPlayerActionTime = p1;
		_0024DBb._0024wHd();
	}

	public DateTime _0024ySd()
	{
		return _0024DBb.m_playerBasicInfo.LoginTime;
	}

	public void _0024YSd(DateTime p1)
	{
		_0024DBb.m_playerBasicInfo.LoginTime = p1;
		_0024DBb._0024wHd();
	}

	public DateTime _0024zSd()
	{
		return _0024DBb.m_playerBasicInfo.LogoutTime;
	}

	public DateTime _0024ZSd()
	{
		return _0024DBb.m_playerBasicInfo.EnergyFlushTime;
	}

	public bool _0024atd()
	{
		return _0024DBb.m_playerBasicInfo.BoxEnergyFlush;
	}

	public void _0024Atd(DateTime p1, bool p2)
	{
		if (!(_0024DBb.m_playerBasicInfo.EnergyFlushTime == p1))
		{
			_0024DBb.m_playerBasicInfo.EnergyFlushTime = p1;
			_0024DBb.m_playerBasicInfo.BoxEnergyFlush = p2;
			_0024DBb._0024wHd();
		}
	}

	public DateTime _0024btd()
	{
		return _0024DBb.m_playerBasicInfo.NextWeekFlushTime;
	}

	public void _0024Btd(DateTime p1)
	{
		_0024DBb.m_playerBasicInfo.NextWeekFlushTime = p1;
		_0024DBb._0024wHd();
	}

	public bool _0024ctd()
	{
		return _0024DBb.m_playerBasicInfo.BoxEnergyInit;
	}

	public void _0024Ctd()
	{
		_0024DBb.m_playerBasicInfo.BoxEnergyInit = true;
		_0024DBb._0024wHd();
	}

	public int _0024dtd()
	{
		return _0024DBb.m_playerBasicInfo.VipLevel;
	}

	public void _0024Dtd(int p1)
	{
		_0024DBb.m_playerBasicInfo.VipLevel = p1;
		_0024DBb._0024wHd();
	}

	public void _0024etd(int p1)
	{
		_0024DBb.m_playerBasicInfo.AccumulateOnlinePeriod += p1;
		_0024DBb._0024wHd();
	}

	public int _0024Etd()
	{
		return _0024DBb.m_playerBasicInfo.AccumulateOnlinePeriod;
	}

	public void _0024ftd(DateTime p1)
	{
		_0024DBb.m_funcProgressPoint = p1;
	}

	public DateTime _0024Ftd()
	{
		return _0024DBb.m_funcProgressPoint;
	}

	public void _0024gtd(DateTime p1)
	{
		_0024DBb.m_skinShowProgressPoint = p1;
	}

	public DateTime _0024Gtd()
	{
		return _0024DBb.m_skinShowProgressPoint;
	}

	public void _0024htd(int p1)
	{
		_0024DBb.m_playerBasicInfo.RechargeRMBCount += p1;
		_0024DBb._0024wHd();
	}

	public long _0024Htd()
	{
		return _0024DBb.m_playerBasicInfo.RechargeRMBCount;
	}

	public long _0024itd(CurrencyType p1)
	{
		if (_0024DBb.m_playerBasicInfo.DailyGotLimitCurrencies.ContainsKey(p1))
		{
			return _0024DBb.m_playerBasicInfo.DailyGotLimitCurrencies.get_Item(p1);
		}
		return 0L;
	}

	public void _0024Itd()
	{
		_0024DBb.m_playerBasicInfo.WeeklyGotLimitCurrencies.Clear();
		_0024DBb._0024wHd();
	}

	public void _0024jtd(CurrencyType p1)
	{
		if (_0024DBb.m_playerBasicInfo.WeeklyGotLimitCurrencies.Remove(p1))
		{
			_0024DBb._0024wHd();
		}
	}

	public long _0024Jtd(CurrencyType p1)
	{
		if (_0024DBb.m_playerBasicInfo.WeeklyGotLimitCurrencies.ContainsKey(p1))
		{
			return _0024DBb.m_playerBasicInfo.WeeklyGotLimitCurrencies.get_Item(p1);
		}
		return 0L;
	}

	public void _0024ktd(bool p1)
	{
		_0024DBb.m_playerBasicInfo.ArenaBattleInvitationFlag = p1;
		_0024DBb._0024wHd();
	}

	public bool _0024Ktd()
	{
		return _0024DBb.m_playerBasicInfo.ArenaBattleInvitationFlag;
	}

	public DateTime _0024ltd()
	{
		return _0024DBb.m_playerBasicInfo.ServerCreateTime;
	}

	public void _0024Ltd(DateTime p1)
	{
		_0024DBb.m_playerBasicInfo.ServerCreateTime = p1;
	}

	public bool _0024mtd(CharacterShowSwitchType p1)
	{
		if (_0024DBb.m_playerBasicInfo.CharacterShowSwitchStates.TryGetValue(p1, out var value))
		{
			return value;
		}
		return true;
	}

	public bool _0024Mtd()
	{
		if (_0024DBb.m_redPointInfo != null)
		{
			return _0024DBb.m_redPointInfo.Inited;
		}
		return false;
	}

	public PlayerBasicRedPointInfo _0024ntd()
	{
		return _0024DBb.m_redPointInfo;
	}

	public void _0024Ntd(HashSet<int> p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (_0024DBb.m_redPointInfo == null)
		{
			_0024DBb.m_redPointInfo = new PlayerBasicRedPointInfo();
		}
		_0024DBb.m_redPointInfo.Inited = true;
		_0024DBb.m_redPointInfo.RedPoints.Clear();
		foreach (int item in p1)
		{
			_0024DBb.m_redPointInfo.RedPoints.Add(item);
		}
		_0024DBb._0024wHd();
	}

	public NoviceSpeedBuffInfo _0024otd()
	{
		return _0024DBb.m_playerBasicInfo.NoviceSpeedInfo.CurrBuffInfo;
	}

	public bool _0024Otd(NoviceSpeedBuffInfo p1)
	{
		_0024DBb.m_playerBasicInfo.NoviceSpeedInfo.CurrBuffInfo = p1;
		_0024DBb._0024wHd();
		return true;
	}

	public bool _0024ptd()
	{
		_0024DBb.m_playerBasicInfo.NoviceSpeedInfo.CurrBuffInfo = null;
		_0024DBb._0024wHd();
		return true;
	}

	public void _0024Ptd(int p1)
	{
		if (!_0024DBb.m_playerBasicInfo.NoviceSpeedInfo.HistoryBuffIds.Contains(p1))
		{
			_0024DBb.m_playerBasicInfo.NoviceSpeedInfo.HistoryBuffIds.Add(p1);
			_0024DBb._0024wHd();
		}
	}

	public bool _0024qtd(int p1)
	{
		return _0024DBb.m_playerBasicInfo.NoviceSpeedInfo.HistoryBuffIds.Contains(p1);
	}

	public void _0024Qtd(int p1)
	{
		_0024DBb.m_playerBasicInfo.UnlockedTitles.Add(p1);
		_0024DBb._0024wHd();
	}

	public IList<int> _0024rtd()
	{
		return _0024DBb.m_playerBasicInfo.UnlockedTitles;
	}

	public void _0024Rtd(int p1)
	{
		_0024DBb.m_playerBasicInfo.TimeoutTitles.Add(p1);
		_0024DBb._0024wHd();
	}

	public HashSet<int> _0024std()
	{
		return _0024DBb.m_playerBasicInfo.TimeoutTitles;
	}

	public IDictionary<int, DateTime> _0024Std()
	{
		return _0024DBb.m_playerBasicInfo.UnlockedBadgeAndTime;
	}

	public void _0024ttd(int p1, DateTime p2)
	{
		_0024DBb.m_playerBasicInfo.UnlockedBadgeAndTime.Add(p1, p2);
		_0024DBb._0024wHd();
	}

	public void _0024Ttd(int p1, DateTime p2, int p3)
	{
		_0024DBb.m_playerBasicInfo.EquipedBadges.set_Item(p3, new KeyValuePair<int, DateTime>(p1, p2));
		_0024DBb._0024wHd();
	}

	public void _0024utd(Rarity p1, int p2)
	{
		_0024DBb.m_playerBasicInfo.UnlockedTrophiesRarityAndCount.get_Item(p1) += p2;
		_0024DBb._0024wHd();
	}

	public IDictionary<Rarity, int> _0024Utd()
	{
		return _0024DBb.m_playerBasicInfo.UnlockedTrophiesRarityAndCount;
	}

	public IList<KeyValuePair<int, DateTime>> _0024vtd()
	{
		return _0024DBb.m_playerBasicInfo.EquipedBadges;
	}

	public int _0024Vtd()
	{
		return _0024DBb.m_playerBasicInfo.EquipTitleId;
	}

	public void _0024wtd(int p1)
	{
		_0024DBb.m_playerBasicInfo.EquipTitleId = p1;
		_0024DBb._0024wHd();
	}

	public PlayerLostRewardRetrievalInfo _0024Wtd()
	{
		return _0024DBb.m_playerBasicInfo.RetrievalInfo;
	}

	public void _0024xtd(DateTime p1, int p2)
	{
		_0024DBb.m_playerBasicInfo.RetrievalInfo.TriggerTime = p1;
		_0024DBb.m_playerBasicInfo.RetrievalInfo.LostDayCount = p2;
		_0024DBb.m_playerBasicInfo.RetrievalInfo.CommonRetrieval = false;
		_0024DBb.m_playerBasicInfo.RetrievalInfo.PaidRetrieval = false;
		_0024DBb._0024wHd();
	}

	public void _0024Xtd(bool p1)
	{
		if (!p1)
		{
			_0024DBb.m_playerBasicInfo.RetrievalInfo.CommonRetrieval = true;
		}
		else
		{
			_0024DBb.m_playerBasicInfo.RetrievalInfo.PaidRetrieval = true;
		}
		_0024DBb._0024wHd();
	}

	public void _0024ytd(CharacterShowSwitchType p1, bool p2)
	{
		_0024DBb.m_playerBasicInfo.CharacterShowSwitchStates.set_Item(p1, p2);
		_0024DBb._0024wHd();
	}

	public int _0024Ytd()
	{
		return _0024DBb.m_playerBasicInfo.VoucherNum;
	}

	public void _0024ztd(int p1)
	{
		if (_0024DBb.m_playerBasicInfo.VoucherNum != p1 && p1 >= 0)
		{
			_0024DBb.m_playerBasicInfo.VoucherNum = p1;
			_0024DBb._0024wHd();
		}
	}
}
