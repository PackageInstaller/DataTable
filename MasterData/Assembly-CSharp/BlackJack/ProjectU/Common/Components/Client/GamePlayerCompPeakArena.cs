using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _0024A;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompPeakArena(IGamePlayerCompOwner _1) : GamePlayerCompPeakArenaBase(_1), IGamePlayerCompPeakArena, IGamePlayerPeakArena, IGamePlayerPeakArenaBase, IGamePlayerCompPeakArenaBase, IGamePlayerComp
{
	private class PlayerBoxInfo
	{
		public string UserId;

		[CompilerGenerated]
		private BattleType _0024Eeb;

		public List<CharInstanceInfo> SelfCharInstanceInfos = new List<CharInstanceInfo>();

		public List<CharInstanceInfo> PublicCharInstanceInfos = new List<CharInstanceInfo>();

		public List<CharInstanceInfo> PrepareCharInstanceInfos = new List<CharInstanceInfo>();

		public List<int> InitSelfCharIds = new List<int>();

		public List<int> InitPublicCharIds = new List<int>();

		public List<int> InitPrepareCharIds = new List<int>();

		public BattleType BattleType
		{
			[CompilerGenerated]
			get
			{
				return _0024Eeb;
			}
			[CompilerGenerated]
			set
			{
				_0024Eeb = value;
			}
		}
	}

	private _0024E _0024zDb;

	private IGamePlayerCompBag _0024ZDb;

	private GamePlayerCompEventPipe _0024aeb;

	private List<PlayerBoxInfo> _0024Aeb = new List<PlayerBoxInfo>();

	private PeakArenaGlobalSeasonInfo _0024beb;

	private long _0024Beb;

	private Dictionary<string, UserSummary> _0024ceb = new Dictionary<string, UserSummary>();

	private Dictionary<string, List<int>> _0024Ceb = new Dictionary<string, List<int>>();

	private List<int> _0024deb = new List<int>();

	private List<ChatInfo> _0024Deb = new List<ChatInfo>();

	private int _0024eeb;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024zDb = m_dcBase as _0024E;
		_0024ZDb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		_0024aeb = m_compEventPipeBase as GamePlayerCompEventPipe;
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		int num = PeakArenaHelper._0024BJb(m_compBasicBase._0024NTd());
		_0024DYd(num);
		return true;
	}

	public void _0024CYd(int _1)
	{
		_0024lec(_1);
	}

	public void _0024dYd(int _1)
	{
		m_compMissionBase._0024Whe(MissionType.MissionType_PeakArenaPlus);
	}

	public void _0024DYd(int _1)
	{
		m_seasonId = _1;
	}

	public void _0024eYd(int _1)
	{
		m_dcBase._0024xDE(_1);
	}

	public void _0024EYd(int _1, int _1)
	{
		m_dcBase._0024XDE(_1, _1);
	}

	public void _0024fYd(List<PeakArenaBattleReportInfo> _1, int _1)
	{
		m_dcBase._0024beE();
		foreach (PeakArenaBattleReportInfo item in _1)
		{
			_0024zDb._0024tED(item);
		}
		m_dcBase.NextBattleReportIndex = (byte)_1;
	}

	public int _0024FYd()
	{
		return m_dcBase._0024deE();
	}

	public void _0024gYd(List<PeakArenaSelectedPublicBoxCharacterInfo> _1)
	{
		m_dcBase._0024jeE(_1);
		m_charId2Actors.Clear();
	}

	public List<PeakArenaSelectedPublicBoxCharacterInfo> _0024GYd()
	{
		return _0024AFD().PublicBoxCharInfos;
	}

	public bool _0024hYd(string _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1)
	{
		PlayerBoxInfo playerBoxInfo = _0024Aeb.FirstOrDefault((PlayerBoxInfo playerBoxInfo2) => playerBoxInfo2.UserId == _1);
		if (playerBoxInfo == null)
		{
			return false;
		}
		_1.AddRange(playerBoxInfo.SelfCharInstanceInfos);
		_1.AddRange(playerBoxInfo.PublicCharInstanceInfos);
		_1.AddRange(playerBoxInfo.PrepareCharInstanceInfos);
		return true;
	}

	public bool _0024HYd(string _1, List<int> _1, List<int> _1, List<int> _1)
	{
		PlayerBoxInfo playerBoxInfo = _0024Aeb.FirstOrDefault((PlayerBoxInfo playerBoxInfo2) => playerBoxInfo2.UserId == _1);
		if (playerBoxInfo == null)
		{
			return false;
		}
		_1.AddRange(playerBoxInfo.InitSelfCharIds);
		_1.AddRange(playerBoxInfo.InitPublicCharIds);
		_1.AddRange(playerBoxInfo.InitPrepareCharIds);
		return true;
	}

	public long _0024iYd()
	{
		return _0024Beb;
	}

	public void _0024IYd(PeakArenaGlobalSeasonInfo _1, long _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_0024beb == null)
		{
			_0024beb = new PeakArenaGlobalSeasonInfo
			{
				Season = _1.Season,
				SeasonEndTime = _1.SeasonEndTime
			};
		}
		foreach (PeakArenaPlayOffMatchupInfo matchupInfo in _1.MatchupInfos)
		{
			int num = _0024beb.MatchupInfos.FindIndex((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.MatchupId == matchupInfo.MatchupId);
			if (num < 0)
			{
				_0024beb.MatchupInfos.Add(matchupInfo);
			}
			else
			{
				_0024beb.MatchupInfos.set_Item(num, matchupInfo);
			}
		}
		_0024Beb = _1;
	}

	public List<PeakArenaPlayOffMatchupInfo> _0024jYd(ArenaKnockoutsGroupType _1)
	{
		if (_1 == ArenaKnockoutsGroupType.Finals)
		{
			return _0024GIB();
		}
		return _0024HIB((int)(_1 - 1));
	}

	private List<PeakArenaPlayOffMatchupInfo> _0024gIB(List<PeakArenaPlayOffMatchupInfo> _1, int _1)
	{
		List<PeakArenaPlayOffMatchupInfo> list = new List<PeakArenaPlayOffMatchupInfo>(_1);
		foreach (PeakArenaPlayOffMatchupInfo item in _1)
		{
			PeakArenaPlayOffMatchupInfo parent = item;
			while (parent.MatchupId != _1)
			{
				parent = _0024beb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.MatchupId == parent.NextMatchupId);
				if (parent == null || list.FindIndex((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.MatchupId == parent.MatchupId) >= 0)
				{
					break;
				}
				list.Add(parent);
			}
		}
		return list;
	}

	private List<PeakArenaPlayOffMatchupInfo> _0024GIB()
	{
		if (_0024beb == null)
		{
			return EnumerableEmptyRefs.EmptyPlayOffMatchupInfoList;
		}
		List<PeakArenaPlayOffMatchupInfo> list = _0024beb.MatchupInfos.FindAll((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.Round == 5);
		list.Sort((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo, PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo.MatchupId.CompareTo(peakArenaPlayOffMatchupInfo2.MatchupId));
		return _0024gIB(list, 0);
	}

	private int _0024hIB(PeakArenaPlayOffMatchupInfo _1, int _1)
	{
		while (_1-- > 0)
		{
			if (_1.NextMatchupId > 0)
			{
				_1 = _0024beb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.MatchupId == _1.NextMatchupId);
				if (_1 == null)
				{
					return -1;
				}
				continue;
			}
			return -1;
		}
		return _1.MatchupId;
	}

	private List<PeakArenaPlayOffMatchupInfo> _0024HIB(int _1)
	{
		if (_0024beb == null)
		{
			return EnumerableEmptyRefs.EmptyPlayOffMatchupInfoList;
		}
		List<PeakArenaPlayOffMatchupInfo> list = _0024beb.MatchupInfos.FindAll((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.Round == 5);
		list.Sort((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo, PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo.MatchupId.CompareTo(peakArenaPlayOffMatchupInfo2.MatchupId));
		int num = _1 / 2;
		bool flag = _1 % 2 == 0;
		if (num >= list.Count)
		{
			return EnumerableEmptyRefs.EmptyPlayOffMatchupInfoList;
		}
		List<PeakArenaPlayOffMatchupInfo> list2 = new List<PeakArenaPlayOffMatchupInfo>();
		int num2 = (flag ? list.get_Item(num).PrevLeftMatchupId : list.get_Item(num).PrevRightMatchupId);
		foreach (PeakArenaPlayOffMatchupInfo matchupInfo in _0024beb.MatchupInfos)
		{
			if (matchupInfo.Round == 1 && _0024hIB(matchupInfo, 3) == num2)
			{
				list2.Add(matchupInfo);
			}
		}
		list2.Sort((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo, PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo.MatchupId.CompareTo(peakArenaPlayOffMatchupInfo2.MatchupId));
		return _0024gIB(list2, num2);
	}

	public List<PeakArenaPlayOffMatchupInfo> _0024JYd(int _1)
	{
		if (_0024beb == null)
		{
			return EnumerableEmptyRefs.EmptyPlayOffMatchupInfoList;
		}
		return _0024beb.MatchupInfos.FindAll((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.Round == _1);
	}

	public ArenaKnockoutsMatchState _0024kYd(int _1)
	{
		if (_0024beb == null)
		{
			return ArenaKnockoutsMatchState.NoMatch;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024beb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == _1);
		if (peakArenaPlayOffMatchupInfo == null)
		{
			return ArenaKnockoutsMatchState.NoMatch;
		}
		if (peakArenaPlayOffMatchupInfo.WinnerId._0024FJb())
		{
			return ArenaKnockoutsMatchState.HasResult;
		}
		DateTime dateTime = m_compBasicBase._0024NTd();
		DateTime dateTime2 = PeakArenaHelper._0024fJb(dateTime, peakArenaPlayOffMatchupInfo.Round);
		if (dateTime < dateTime2)
		{
			return ArenaKnockoutsMatchState.NotStarted;
		}
		if ((peakArenaPlayOffMatchupInfo.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId == "0") || (peakArenaPlayOffMatchupInfo.PlayerOnRight != null && peakArenaPlayOffMatchupInfo.PlayerOnRight.UserId == "0"))
		{
			return ArenaKnockoutsMatchState.HasResult;
		}
		return ArenaKnockoutsMatchState.Fighting;
	}

	public ArenaKnockoutsPlayerState _0024KYd(int _1, string _1)
	{
		if (_0024kYd(_1) == ArenaKnockoutsMatchState.Fighting)
		{
			return ArenaKnockoutsPlayerState.Fighting;
		}
		if (_0024beb == null)
		{
			return ArenaKnockoutsPlayerState.Error;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024beb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == _1);
		if (peakArenaPlayOffMatchupInfo == null)
		{
			return ArenaKnockoutsPlayerState.Error;
		}
		if ((peakArenaPlayOffMatchupInfo.PlayerOnLeft == null || !(peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId == _1)) && (peakArenaPlayOffMatchupInfo.PlayerOnRight == null || peakArenaPlayOffMatchupInfo.PlayerOnRight.UserId != _1))
		{
			return ArenaKnockoutsPlayerState.Error;
		}
		if (!peakArenaPlayOffMatchupInfo.WinnerId._0024FJb())
		{
			return ArenaKnockoutsPlayerState.NoResult;
		}
		if (peakArenaPlayOffMatchupInfo.BattleInfos.Count > 0)
		{
			PeakArenaPlayOffBattleInfo peakArenaPlayOffBattleInfo = peakArenaPlayOffMatchupInfo.BattleInfos.get_Item(0);
			if (!peakArenaPlayOffBattleInfo.PlayerOnLeftReady || !peakArenaPlayOffBattleInfo.PlayerOnRightReady)
			{
				if (peakArenaPlayOffMatchupInfo.WinnerId == _1)
				{
					return ArenaKnockoutsPlayerState.Win;
				}
				return ArenaKnockoutsPlayerState.GiveUp;
			}
		}
		if (peakArenaPlayOffMatchupInfo.WinnerId == _1)
		{
			return ArenaKnockoutsPlayerState.Win;
		}
		return ArenaKnockoutsPlayerState.Fail;
	}

	public void _0024lYd(List<UserSummary> _1)
	{
		foreach (UserSummary item in _1)
		{
			_0024ceb.set_Item(item.UserId, item);
		}
	}

	public UserSummary _0024LYd(ArenaKnockoutsGroupType _1, int _1, int _1)
	{
		List<PeakArenaPlayOffMatchupInfo> list = _0024jYd(_1);
		if (_1 >= 8 || _1 >= list.Count)
		{
			return null;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = list.get_Item(_1);
		string userId;
		if (_1 == 0)
		{
			if (peakArenaPlayOffMatchupInfo.PlayerOnLeft == null)
			{
				return null;
			}
			userId = peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId;
		}
		else
		{
			if (peakArenaPlayOffMatchupInfo.PlayerOnRight == null)
			{
				return null;
			}
			userId = peakArenaPlayOffMatchupInfo.PlayerOnRight.UserId;
		}
		return _0024mYd(userId);
	}

	public UserSummary _0024mYd(string _1)
	{
		if (_0024ceb.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	public bool _0024MYd(ArenaKnockoutsGroupType _1, int _1)
	{
		if (_1 == ArenaKnockoutsGroupType.Finals)
		{
			return _1 == 0;
		}
		List<PeakArenaPlayOffMatchupInfo> list = _0024jYd(_1);
		if (list.Count == 0)
		{
			return false;
		}
		int num = _0024hIB(list.get_Item(0), 3);
		return _1 == num;
	}

	public int _0024nYd(int _1, string _1)
	{
		if (_0024beb == null)
		{
			return 0;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024beb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == _1);
		if (peakArenaPlayOffMatchupInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (PeakArenaPlayOffBattleInfo battleInfo in peakArenaPlayOffMatchupInfo.BattleInfos)
		{
			if (battleInfo.WinnerId == _1)
			{
				num++;
			}
		}
		return num;
	}

	public void _0024NYd(bool _1)
	{
		DateTime dateTime = m_compBasicBase._0024NTd();
		if (PeakArenaHelper._0024DJb(dateTime) == null || _0024beb == null)
		{
			return;
		}
		string userId = m_compBasicBase._0024ojD();
		int currentRound = PeakArenaHelper._0024EJb(dateTime);
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024beb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.Round == currentRound && ((peakArenaPlayOffMatchupInfo2.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo2.PlayerOnLeft.UserId == userId) || (peakArenaPlayOffMatchupInfo2.PlayerOnRight != null && peakArenaPlayOffMatchupInfo2.PlayerOnRight.UserId == userId)));
		if (peakArenaPlayOffMatchupInfo == null || peakArenaPlayOffMatchupInfo.WinnerId._0024FJb())
		{
			return;
		}
		bool flag = peakArenaPlayOffMatchupInfo.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId == userId;
		int num = peakArenaPlayOffMatchupInfo.BattleInfos.FindIndex((PeakArenaPlayOffBattleInfo peakArenaPlayOffBattleInfo) => !peakArenaPlayOffBattleInfo.WinnerId._0024FJb());
		if (num >= 0 && (num <= 0 || _1))
		{
			if (flag)
			{
				peakArenaPlayOffMatchupInfo.BattleInfos.get_Item(num).PlayerOnLeftReady = _1;
			}
			else
			{
				peakArenaPlayOffMatchupInfo.BattleInfos.get_Item(num).PlayerOnRightReady = _1;
			}
			_0024gQB("SetPlayoffGetReady userId={0}, match id={1}, boRound={2}, isReady={3}", userId, peakArenaPlayOffMatchupInfo.MatchupId, num, _1);
		}
	}

	public ArenaKnockoutsGroupType _0024oYd()
	{
		string text = m_compBasicBase._0024ojD();
		return _0024OYd(text, _1: false);
	}

	public ArenaKnockoutsGroupType _0024OYd(string _1, bool _1)
	{
		if (_0024beb == null)
		{
			return ArenaKnockoutsGroupType.GroupNone;
		}
		List<PeakArenaPlayOffMatchupInfo> list = _0024beb.MatchupInfos.FindAll((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.Round == 5);
		int num = PeakArenaHelper._0024EJb(m_compBasicBase._0024NTd());
		if (_1 && num >= 5)
		{
			if (list.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => (peakArenaPlayOffMatchupInfo2.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo2.PlayerOnLeft.UserId == _1) || (peakArenaPlayOffMatchupInfo2.PlayerOnRight != null && peakArenaPlayOffMatchupInfo2.PlayerOnRight.UserId == _1)) != null)
			{
				return ArenaKnockoutsGroupType.Finals;
			}
			return ArenaKnockoutsGroupType.GroupNone;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024beb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.Round == 1 && ((peakArenaPlayOffMatchupInfo2.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo2.PlayerOnLeft.UserId == _1) || (peakArenaPlayOffMatchupInfo2.PlayerOnRight != null && peakArenaPlayOffMatchupInfo2.PlayerOnRight.UserId == _1)));
		if (peakArenaPlayOffMatchupInfo == null)
		{
			return ArenaKnockoutsGroupType.GroupNone;
		}
		int num2 = _0024hIB(peakArenaPlayOffMatchupInfo, 3);
		if (num2 < 0)
		{
			return ArenaKnockoutsGroupType.GroupNone;
		}
		list.Sort((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2, PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo3) => peakArenaPlayOffMatchupInfo2.MatchupId.CompareTo(peakArenaPlayOffMatchupInfo3.MatchupId));
		int num3 = 0;
		foreach (PeakArenaPlayOffMatchupInfo item in list)
		{
			num3++;
			if (item.PrevLeftMatchupId == num2)
			{
				break;
			}
			num3++;
			if (item.PrevRightMatchupId == num2)
			{
				break;
			}
		}
		if (num3 >= 1 && num3 <= 16)
		{
			return (ArenaKnockoutsGroupType)num3;
		}
		return ArenaKnockoutsGroupType.GroupNone;
	}

	public bool _0024pYd(string _1)
	{
		if (_0024beb == null)
		{
			return true;
		}
		PeakArenaPlayOffMatchupInfo match = _0024beb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.Round == 1 && ((peakArenaPlayOffMatchupInfo2.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo2.PlayerOnLeft.UserId == _1) || (peakArenaPlayOffMatchupInfo2.PlayerOnRight != null && peakArenaPlayOffMatchupInfo2.PlayerOnRight.UserId == _1)));
		if (match == null)
		{
			return true;
		}
		while (true)
		{
			string winnerId = match.WinnerId;
			if (!winnerId._0024FJb())
			{
				return false;
			}
			if (winnerId != _1)
			{
				return true;
			}
			if (match.NextMatchupId == -1)
			{
				return false;
			}
			PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024beb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == match.NextMatchupId);
			if (peakArenaPlayOffMatchupInfo == null)
			{
				break;
			}
			match = peakArenaPlayOffMatchupInfo;
		}
		return true;
	}

	public void _0024PYd(int _1)
	{
		int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeItemToGold) * _1;
		m_compBagBase._0024MhD(ItemType.ItemType_Currency, 1, num, GameFunctionType.GameFunctionType_PeakArena);
		m_dcBase._0024meE(_1);
	}

	public long _0024qYd(int _1, string _1)
	{
		if (_0024beb == null)
		{
			return 0L;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024beb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == _1);
		if (peakArenaPlayOffMatchupInfo == null)
		{
			return 0L;
		}
		if (peakArenaPlayOffMatchupInfo.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId == _1)
		{
			return peakArenaPlayOffMatchupInfo.PlayerOnLeft.Jetton;
		}
		if (peakArenaPlayOffMatchupInfo.PlayerOnRight != null && peakArenaPlayOffMatchupInfo.PlayerOnRight.UserId == _1)
		{
			return peakArenaPlayOffMatchupInfo.PlayerOnRight.Jetton;
		}
		return 0L;
	}

	public int _0024QYd()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeItemId);
		return _0024ZDb._0024jhD<BagItem>(ItemType.ItemType_Item, configDataConfigableConstInt)?.m_count ?? 0;
	}

	public int _0024rYd()
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = _0024bFD();
		if (peakArenaSeasonInfo == null || peakArenaSeasonInfo.BetInfo == null)
		{
			return 0;
		}
		return peakArenaSeasonInfo.BetInfo.TodayBetJettonNums;
	}

	public int _0024RYd()
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = _0024bFD();
		if (peakArenaSeasonInfo == null || peakArenaSeasonInfo.BetInfo == null)
		{
			return 0;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeCountPerPurchase);
		return peakArenaSeasonInfo.BetInfo.TodayBuyJettonNums / configDataConfigableConstInt;
	}

	public void _0024sYd(PeakArenaBattleDataInfo _1)
	{
		_0024fXD(_1);
	}

	public void _0024SYd(int _1, int _1)
	{
		_0024Oec(_1, _1);
	}

	public void _0024tYd(List<int> _1)
	{
		_0024pec(_1);
	}

	public IEnumerable<int> _0024TYd(string _1)
	{
		if (!_0024Ceb.TryGetValue(_1, out var value))
		{
			yield break;
		}
		foreach (int item in value)
		{
			yield return item;
		}
	}

	protected override void _0024uYd()
	{
		base._0024uYd();
		_0024AFD().PublicBoxCharInfos.Clear();
	}

	public override PeakArenaPlayOffMatchupInfo _0024UYd(string _1)
	{
		int num = PeakArenaHelper._0024EJb(m_compBasicBase._0024NTd());
		if (num < 1 || num > 8)
		{
			return null;
		}
		foreach (PeakArenaPlayOffMatchupInfo item in _0024JYd(num))
		{
			if ((item.PlayerOnLeft != null && item.PlayerOnLeft.UserId == _1) || (item.PlayerOnRight != null && item.PlayerOnRight.UserId == _1))
			{
				return item;
			}
		}
		return null;
	}

	public override bool _0024vYd(int _1, string _1, int _1, out int _1)
	{
		if (!base._0024vYd(_1, _1, _1, out _1))
		{
			return false;
		}
		if (_0024beb == null)
		{
			_1 = 8900;
			return false;
		}
		return _0024beb._0024pJb(_1, _1, m_compBasicBase._0024ojD(), out _1);
	}

	public override void _0024VYd(int _1, int _1, string _1, int _1)
	{
		base._0024VYd(_1, _1, _1, _1);
		if (_0024beb == null)
		{
			return;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024beb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == _1);
		if (peakArenaPlayOffMatchupInfo != null)
		{
			if (peakArenaPlayOffMatchupInfo.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId == _1)
			{
				peakArenaPlayOffMatchupInfo.PlayerOnLeft.Jetton += _1;
			}
			if (peakArenaPlayOffMatchupInfo.PlayerOnRight != null && peakArenaPlayOffMatchupInfo.PlayerOnRight.UserId == _1)
			{
				peakArenaPlayOffMatchupInfo.PlayerOnRight.Jetton += _1;
			}
		}
	}

	public void _0024wYd(string _1, List<int> _1)
	{
		if (!_0024Ceb.TryGetValue(_1, out var value))
		{
			value = new List<int>();
			_0024Ceb.set_Item(_1, value);
		}
		value.Clear();
		if (_1 != null)
		{
			value.AddRange(_1);
		}
	}

	public void _0024WYd(string _1, BattleType _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1)
	{
		PlayerBoxInfo playerBoxInfo = _0024Aeb.FirstOrDefault((PlayerBoxInfo playerBoxInfo2) => playerBoxInfo2.UserId == _1);
		if (playerBoxInfo != null)
		{
			return;
		}
		playerBoxInfo = new PlayerBoxInfo
		{
			UserId = _1,
			SelfCharInstanceInfos = _1,
			PublicCharInstanceInfos = _1,
			PrepareCharInstanceInfos = _1
		};
		playerBoxInfo.BattleType = _1;
		if (_1 == BattleType.BattleType_PeakArenaPlus || _1 == BattleType.BattleType_PeakArenaOldWorld)
		{
			playerBoxInfo.PublicCharInstanceInfos.Clear();
			playerBoxInfo.PrepareCharInstanceInfos.Clear();
		}
		_0024Aeb.Add(playerBoxInfo);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("SaveBattlePlayerBox, userid:{0}, battleType:{1}, self count:{2}, public count:{3}, prepare count:{4},", _1, _1, _1.Count, _1.Count, _1.Count);
		if (_1.Count > 0)
		{
			stringBuilder.Append("selfCharIds:");
			foreach (CharInstanceInfo item in _1)
			{
				stringBuilder.AppendFormat("{0},", item.m_charId);
			}
		}
		if (_1.Count > 0)
		{
			stringBuilder.Append("publicCharIds:");
			foreach (CharInstanceInfo item2 in _1)
			{
				stringBuilder.AppendFormat("{0},", item2.m_charId);
			}
		}
		if (_1.Count > 0)
		{
			stringBuilder.Append("prepareCharIds:");
			foreach (CharInstanceInfo item3 in _1)
			{
				stringBuilder.AppendFormat("{0},", item3.m_charId);
			}
		}
		DebugUtility._0024qdb(stringBuilder.ToString());
	}

	public void _0024xYd(string _1, BattleType _1, List<int> _1, List<int> _1, List<int> _1)
	{
		PlayerBoxInfo playerBoxInfo = _0024Aeb.FirstOrDefault((PlayerBoxInfo playerBoxInfo2) => playerBoxInfo2.UserId == _1);
		if (playerBoxInfo == null)
		{
			_0024HQB("SaveInitBattlePlayerBox, failed to find userid:{0}", _1);
			return;
		}
		playerBoxInfo.InitSelfCharIds.Clear();
		playerBoxInfo.InitPublicCharIds.Clear();
		playerBoxInfo.InitPrepareCharIds.Clear();
		playerBoxInfo.InitSelfCharIds.AddRange(_1);
		playerBoxInfo.InitPublicCharIds.AddRange(_1);
		playerBoxInfo.InitPrepareCharIds.AddRange(_1);
		playerBoxInfo.BattleType = _1;
		if (_1 == BattleType.BattleType_PeakArenaPlus || _1 == BattleType.BattleType_PeakArenaOldWorld)
		{
			playerBoxInfo.InitPublicCharIds.Clear();
			playerBoxInfo.InitPrepareCharIds.Clear();
		}
	}

	public void _0024XYd()
	{
		_0024Aeb.Clear();
	}

	public void _0024yYd(List<int> _1)
	{
		_0024deb = new List<int>();
		if (_1 != null)
		{
			_0024deb.AddRange(_1);
		}
	}

	protected override List<int> _0024YYd()
	{
		if (_0024deb != null)
		{
			return _0024deb;
		}
		return new List<int>();
	}

	public void _0024zYd(string _1, BattleType _1, List<int> _1, List<int> _1)
	{
		PlayerBoxInfo playerBoxInfo = _0024Aeb.FirstOrDefault((PlayerBoxInfo playerBoxInfo2) => playerBoxInfo2.UserId == _1);
		if (playerBoxInfo == null)
		{
			return;
		}
		List<CharInstanceInfo> list = new List<CharInstanceInfo>(playerBoxInfo.SelfCharInstanceInfos);
		list.AddRange(playerBoxInfo.PublicCharInstanceInfos);
		list.AddRange(playerBoxInfo.PrepareCharInstanceInfos);
		List<CharInstanceInfo> list2 = new List<CharInstanceInfo>();
		List<CharInstanceInfo> list3 = new List<CharInstanceInfo>();
		foreach (int charId in _1)
		{
			int num = list.FindIndex((CharInstanceInfo charInstanceInfo) => charInstanceInfo.m_charId == charId);
			if (num >= 0)
			{
				list2.Add(list.get_Item(num));
				list.RemoveAt(num);
			}
		}
		foreach (int charId2 in _1)
		{
			int num2 = list.FindIndex((CharInstanceInfo charInstanceInfo) => charInstanceInfo.m_charId == charId2);
			if (num2 >= 0)
			{
				list3.Add(list.get_Item(num2));
				list.RemoveAt(num2);
			}
		}
		playerBoxInfo.SelfCharInstanceInfos = list2;
		playerBoxInfo.PublicCharInstanceInfos = list3;
		playerBoxInfo.PrepareCharInstanceInfos = list;
		playerBoxInfo.BattleType = _1;
		if (_1 == BattleType.BattleType_PeakArenaPlus || _1 == BattleType.BattleType_PeakArenaOldWorld)
		{
			playerBoxInfo.PublicCharInstanceInfos.Clear();
			playerBoxInfo.PrepareCharInstanceInfos.Clear();
		}
	}

	public void _0024ZYd(int _1, int _1, string _1)
	{
		if (_0024beb != null)
		{
			PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024beb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == _1);
			if (peakArenaPlayOffMatchupInfo != null && ((peakArenaPlayOffMatchupInfo.PlayerOnLeft != null && !(peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId != _1)) || (peakArenaPlayOffMatchupInfo.PlayerOnRight != null && !(peakArenaPlayOffMatchupInfo.PlayerOnRight.UserId != _1))) && _1 >= 0 && _1 < peakArenaPlayOffMatchupInfo.BattleInfos.Count)
			{
				peakArenaPlayOffMatchupInfo.BattleInfos.get_Item(_1).WinnerId = _1;
			}
		}
	}

	public void _0024azd(string _1, List<int> _1, List<CharInstanceInfo> _1)
	{
		_1.Clear();
		PlayerBoxInfo playerBoxInfo = _0024Aeb.FirstOrDefault((PlayerBoxInfo playerBoxInfo2) => playerBoxInfo2.UserId == _1);
		if (playerBoxInfo == null)
		{
			return;
		}
		foreach (int charId in _1)
		{
			CharInstanceInfo charInstanceInfo = playerBoxInfo.SelfCharInstanceInfos.FirstOrDefault((CharInstanceInfo charInstanceInfo2) => charInstanceInfo2.m_charId == charId);
			if (charInstanceInfo != null)
			{
				_1.Add(charInstanceInfo);
				continue;
			}
			charInstanceInfo = playerBoxInfo.PrepareCharInstanceInfos.FirstOrDefault((CharInstanceInfo charInstanceInfo2) => charInstanceInfo2.m_charId == charId);
			if (charInstanceInfo != null)
			{
				_1.Add(charInstanceInfo);
				continue;
			}
			charInstanceInfo = playerBoxInfo.PublicCharInstanceInfos.FirstOrDefault((CharInstanceInfo charInstanceInfo2) => charInstanceInfo2.m_charId == charId);
			if (charInstanceInfo != null)
			{
				_1.Add(charInstanceInfo);
			}
		}
	}

	public void _0024Azd(int _1, List<int> _1, List<int> _1)
	{
		_0024Mec(_1, _1, _1);
	}

	public List<ChatInfo> _0024bzd(int _1)
	{
		if (_1 != _0024eeb)
		{
			_0024Deb.Clear();
		}
		return _0024Deb;
	}

	public void _0024Bzd(int _1, ChatInfo _1)
	{
		if (_1 != null)
		{
			if (_0024eeb != _1)
			{
				_0024Deb.Clear();
				_0024eeb = _1;
			}
			_0024Deb.Add(_1);
		}
	}
}
