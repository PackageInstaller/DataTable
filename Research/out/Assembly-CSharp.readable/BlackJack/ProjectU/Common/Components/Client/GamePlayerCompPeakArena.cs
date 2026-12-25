using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _0024A;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompPeakArena(IGamePlayerCompOwner p1) : GamePlayerCompPeakArenaBase(p1), IGamePlayerCompPeakArena, IGamePlayerPeakArena, IGamePlayerPeakArenaBase, IGamePlayerCompPeakArenaBase, IGamePlayerComp
{
	private class PlayerBoxInfo
	{
		public string UserId;

		[CompilerGenerated]
		private BattleType _0024cEb;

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
				return _0024cEb;
			}
			[CompilerGenerated]
			set
			{
				_0024cEb = value;
			}
		}
	}

	private _0024E _0024Web;

	private IGamePlayerCompBag _0024xeb;

	private GamePlayerCompEventPipe _0024Xeb;

	private List<PlayerBoxInfo> _0024yeb = new List<PlayerBoxInfo>();

	private PeakArenaGlobalSeasonInfo _0024Yeb;

	private long _0024zeb;

	private Dictionary<string, UserSummary> _0024Zeb = new Dictionary<string, UserSummary>();

	private Dictionary<string, List<int>> _0024aEb = new Dictionary<string, List<int>>();

	private List<int> _0024AEb = new List<int>();

	private List<ChatInfo> _0024bEb = new List<ChatInfo>();

	private int _0024BEb;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Web = m_dcBase as _0024E;
		_0024xeb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		_0024Xeb = m_compEventPipeBase as GamePlayerCompEventPipe;
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		int p = PeakArenaHelper._0024Hkb(m_compBasicBase._0024PUd());
		_0024FZd(p);
		return true;
	}

	public void _0024EZd(int p1)
	{
		_0024zEc(p1);
	}

	public void _0024fZd(int p1)
	{
		m_compMissionBase._0024LIe(MissionType.MissionType_PeakArenaPlus);
	}

	public void _0024FZd(int p1)
	{
		m_seasonId = p1;
	}

	public void _0024gZd(int p1)
	{
		m_dcBase._0024NfE(p1);
	}

	public void _0024GZd(int p1, int p2)
	{
		m_dcBase._0024ofE(p1, p2);
	}

	public void _0024hZd(List<PeakArenaBattleReportInfo> p1, int p2)
	{
		m_dcBase._0024RfE();
		foreach (PeakArenaBattleReportInfo item in p1)
		{
			_0024Web._0024vFD(item);
		}
		m_dcBase.NextBattleReportIndex = (byte)p2;
	}

	public int _0024HZd()
	{
		return m_dcBase._0024TfE();
	}

	public void _0024iZd(List<PeakArenaSelectedPublicBoxCharacterInfo> p1)
	{
		m_dcBase._0024ZfE(p1);
		m_charId2Actors.Clear();
	}

	public List<PeakArenaSelectedPublicBoxCharacterInfo> _0024IZd()
	{
		return _0024CGD().PublicBoxCharInfos;
	}

	public bool _0024jZd(string p1, List<CharInstanceInfo> p2, List<CharInstanceInfo> p3, List<CharInstanceInfo> p4)
	{
		PlayerBoxInfo playerBoxInfo = _0024yeb.FirstOrDefault((PlayerBoxInfo playerBoxInfo2) => playerBoxInfo2.UserId == p1);
		if (playerBoxInfo == null)
		{
			return false;
		}
		p2.AddRange(playerBoxInfo.SelfCharInstanceInfos);
		p3.AddRange(playerBoxInfo.PublicCharInstanceInfos);
		p4.AddRange(playerBoxInfo.PrepareCharInstanceInfos);
		return true;
	}

	public bool _0024JZd(string p1, List<int> p2, List<int> p3, List<int> p4)
	{
		PlayerBoxInfo playerBoxInfo = _0024yeb.FirstOrDefault((PlayerBoxInfo playerBoxInfo2) => playerBoxInfo2.UserId == p1);
		if (playerBoxInfo == null)
		{
			return false;
		}
		p2.AddRange(playerBoxInfo.InitSelfCharIds);
		p3.AddRange(playerBoxInfo.InitPublicCharIds);
		p4.AddRange(playerBoxInfo.InitPrepareCharIds);
		return true;
	}

	public long _0024kZd()
	{
		return _0024zeb;
	}

	public void _0024KZd(PeakArenaGlobalSeasonInfo p1, long p2)
	{
		if (p1 == null)
		{
			return;
		}
		if (_0024Yeb == null)
		{
			_0024Yeb = new PeakArenaGlobalSeasonInfo
			{
				Season = p1.Season,
				SeasonEndTime = p1.SeasonEndTime
			};
		}
		foreach (PeakArenaPlayOffMatchupInfo matchupInfo in p1.MatchupInfos)
		{
			int num = _0024Yeb.MatchupInfos.FindIndex((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.MatchupId == matchupInfo.MatchupId);
			if (num < 0)
			{
				_0024Yeb.MatchupInfos.Add(matchupInfo);
			}
			else
			{
				_0024Yeb.MatchupInfos.set_Item(num, matchupInfo);
			}
		}
		_0024zeb = p2;
	}

	public List<PeakArenaPlayOffMatchupInfo> _0024lZd(ArenaKnockoutsGroupType p1)
	{
		if (p1 == ArenaKnockoutsGroupType.Finals)
		{
			return _0024pjB();
		}
		return _0024qjB((int)(p1 - 1));
	}

	private List<PeakArenaPlayOffMatchupInfo> _0024OjB(List<PeakArenaPlayOffMatchupInfo> p1, int p2)
	{
		List<PeakArenaPlayOffMatchupInfo> list = new List<PeakArenaPlayOffMatchupInfo>(p1);
		foreach (PeakArenaPlayOffMatchupInfo item in p1)
		{
			PeakArenaPlayOffMatchupInfo parent = item;
			while (parent.MatchupId != p2)
			{
				parent = _0024Yeb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.MatchupId == parent.NextMatchupId);
				if (parent == null || list.FindIndex((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.MatchupId == parent.MatchupId) >= 0)
				{
					break;
				}
				list.Add(parent);
			}
		}
		return list;
	}

	private List<PeakArenaPlayOffMatchupInfo> _0024pjB()
	{
		if (_0024Yeb == null)
		{
			return EnumerableEmptyRefs.EmptyPlayOffMatchupInfoList;
		}
		List<PeakArenaPlayOffMatchupInfo> list = _0024Yeb.MatchupInfos.FindAll((PeakArenaPlayOffMatchupInfo p1) => p1.Round == 5);
		list.Sort((PeakArenaPlayOffMatchupInfo p1, PeakArenaPlayOffMatchupInfo p2) => p1.MatchupId.CompareTo(p2.MatchupId));
		return _0024OjB(list, 0);
	}

	private int _0024PjB(PeakArenaPlayOffMatchupInfo p1, int p2)
	{
		while (p2-- > 0)
		{
			if (p1.NextMatchupId > 0)
			{
				p1 = _0024Yeb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.MatchupId == p1.NextMatchupId);
				if (p1 == null)
				{
					return -1;
				}
				continue;
			}
			return -1;
		}
		return p1.MatchupId;
	}

	private List<PeakArenaPlayOffMatchupInfo> _0024qjB(int p1)
	{
		if (_0024Yeb == null)
		{
			return EnumerableEmptyRefs.EmptyPlayOffMatchupInfoList;
		}
		List<PeakArenaPlayOffMatchupInfo> list = _0024Yeb.MatchupInfos.FindAll((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.Round == 5);
		list.Sort((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo, PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo.MatchupId.CompareTo(peakArenaPlayOffMatchupInfo2.MatchupId));
		int num = p1 / 2;
		bool flag = p1 % 2 == 0;
		if (num >= list.Count)
		{
			return EnumerableEmptyRefs.EmptyPlayOffMatchupInfoList;
		}
		List<PeakArenaPlayOffMatchupInfo> list2 = new List<PeakArenaPlayOffMatchupInfo>();
		int num2 = (flag ? list.get_Item(num).PrevLeftMatchupId : list.get_Item(num).PrevRightMatchupId);
		foreach (PeakArenaPlayOffMatchupInfo matchupInfo in _0024Yeb.MatchupInfos)
		{
			if (matchupInfo.Round == 1 && _0024PjB(matchupInfo, 3) == num2)
			{
				list2.Add(matchupInfo);
			}
		}
		list2.Sort((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo, PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo.MatchupId.CompareTo(peakArenaPlayOffMatchupInfo2.MatchupId));
		return _0024OjB(list2, num2);
	}

	public List<PeakArenaPlayOffMatchupInfo> _0024LZd(int p1)
	{
		if (_0024Yeb == null)
		{
			return EnumerableEmptyRefs.EmptyPlayOffMatchupInfoList;
		}
		return _0024Yeb.MatchupInfos.FindAll((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.Round == p1);
	}

	public ArenaKnockoutsMatchState _0024mZd(int p1)
	{
		if (_0024Yeb == null)
		{
			return ArenaKnockoutsMatchState.NoMatch;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024Yeb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == p1);
		if (peakArenaPlayOffMatchupInfo == null)
		{
			return ArenaKnockoutsMatchState.NoMatch;
		}
		if (peakArenaPlayOffMatchupInfo.WinnerId._0024Lkb())
		{
			return ArenaKnockoutsMatchState.HasResult;
		}
		DateTime dateTime = m_compBasicBase._0024PUd();
		DateTime dateTime2 = PeakArenaHelper._0024lkb(dateTime, peakArenaPlayOffMatchupInfo.Round);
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

	public ArenaKnockoutsPlayerState _0024MZd(int p1, string p2)
	{
		if (_0024mZd(p1) == ArenaKnockoutsMatchState.Fighting)
		{
			return ArenaKnockoutsPlayerState.Fighting;
		}
		if (_0024Yeb == null)
		{
			return ArenaKnockoutsPlayerState.Error;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024Yeb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == p1);
		if (peakArenaPlayOffMatchupInfo == null)
		{
			return ArenaKnockoutsPlayerState.Error;
		}
		if ((peakArenaPlayOffMatchupInfo.PlayerOnLeft == null || !(peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId == p2)) && (peakArenaPlayOffMatchupInfo.PlayerOnRight == null || peakArenaPlayOffMatchupInfo.PlayerOnRight.UserId != p2))
		{
			return ArenaKnockoutsPlayerState.Error;
		}
		if (!peakArenaPlayOffMatchupInfo.WinnerId._0024Lkb())
		{
			return ArenaKnockoutsPlayerState.NoResult;
		}
		if (peakArenaPlayOffMatchupInfo.BattleInfos.Count > 0)
		{
			PeakArenaPlayOffBattleInfo peakArenaPlayOffBattleInfo = peakArenaPlayOffMatchupInfo.BattleInfos.get_Item(0);
			if (!peakArenaPlayOffBattleInfo.PlayerOnLeftReady || !peakArenaPlayOffBattleInfo.PlayerOnRightReady)
			{
				if (peakArenaPlayOffMatchupInfo.WinnerId == p2)
				{
					return ArenaKnockoutsPlayerState.Win;
				}
				return ArenaKnockoutsPlayerState.GiveUp;
			}
		}
		if (peakArenaPlayOffMatchupInfo.WinnerId == p2)
		{
			return ArenaKnockoutsPlayerState.Win;
		}
		return ArenaKnockoutsPlayerState.Fail;
	}

	public void _0024nZd(List<UserSummary> p1)
	{
		foreach (UserSummary item in p1)
		{
			_0024Zeb.set_Item(item.UserId, item);
		}
	}

	public UserSummary _0024NZd(ArenaKnockoutsGroupType p1, int p2, int p3)
	{
		List<PeakArenaPlayOffMatchupInfo> list = _0024lZd(p1);
		if (p2 >= 8 || p2 >= list.Count)
		{
			return null;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = list.get_Item(p2);
		string userId;
		if (p3 == 0)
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
		return _0024oZd(userId);
	}

	public UserSummary _0024oZd(string p1)
	{
		if (_0024Zeb.TryGetValue(p1, out var value))
		{
			return value;
		}
		return null;
	}

	public bool _0024OZd(ArenaKnockoutsGroupType p1, int p2)
	{
		if (p1 == ArenaKnockoutsGroupType.Finals)
		{
			return p2 == 0;
		}
		List<PeakArenaPlayOffMatchupInfo> list = _0024lZd(p1);
		if (list.Count == 0)
		{
			return false;
		}
		int num = _0024PjB(list.get_Item(0), 3);
		return p2 == num;
	}

	public int _0024pZd(int p1, string p2)
	{
		if (_0024Yeb == null)
		{
			return 0;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024Yeb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == p1);
		if (peakArenaPlayOffMatchupInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (PeakArenaPlayOffBattleInfo battleInfo in peakArenaPlayOffMatchupInfo.BattleInfos)
		{
			if (battleInfo.WinnerId == p2)
			{
				num++;
			}
		}
		return num;
	}

	public void _0024PZd(bool p1)
	{
		DateTime p2 = m_compBasicBase._0024PUd();
		if (PeakArenaHelper._0024Jkb(p2) == null || _0024Yeb == null)
		{
			return;
		}
		string userId = m_compBasicBase._0024qkD();
		int currentRound = PeakArenaHelper._0024Kkb(p2);
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024Yeb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.Round == currentRound && ((peakArenaPlayOffMatchupInfo2.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo2.PlayerOnLeft.UserId == userId) || (peakArenaPlayOffMatchupInfo2.PlayerOnRight != null && peakArenaPlayOffMatchupInfo2.PlayerOnRight.UserId == userId)));
		if (peakArenaPlayOffMatchupInfo == null || peakArenaPlayOffMatchupInfo.WinnerId._0024Lkb())
		{
			return;
		}
		bool flag = peakArenaPlayOffMatchupInfo.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId == userId;
		int num = peakArenaPlayOffMatchupInfo.BattleInfos.FindIndex((PeakArenaPlayOffBattleInfo peakArenaPlayOffBattleInfo) => !peakArenaPlayOffBattleInfo.WinnerId._0024Lkb());
		if (num >= 0 && (num <= 0 || p1))
		{
			if (flag)
			{
				peakArenaPlayOffMatchupInfo.BattleInfos.get_Item(num).PlayerOnLeftReady = p1;
			}
			else
			{
				peakArenaPlayOffMatchupInfo.BattleInfos.get_Item(num).PlayerOnRightReady = p1;
			}
			_0024OrB("SetPlayoffGetReady userId={0}, match id={1}, boRound={2}, isReady={3}", userId, peakArenaPlayOffMatchupInfo.MatchupId, num, p1);
		}
	}

	public ArenaKnockoutsGroupType _0024qZd()
	{
		string p = m_compBasicBase._0024qkD();
		return _0024QZd(p, p2: false);
	}

	public ArenaKnockoutsGroupType _0024QZd(string p1, bool p2)
	{
		if (_0024Yeb == null)
		{
			return ArenaKnockoutsGroupType.GroupNone;
		}
		List<PeakArenaPlayOffMatchupInfo> list = _0024Yeb.MatchupInfos.FindAll((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.Round == 5);
		int num = PeakArenaHelper._0024Kkb(m_compBasicBase._0024PUd());
		if (p2 && num >= 5)
		{
			if (list.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => (peakArenaPlayOffMatchupInfo2.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo2.PlayerOnLeft.UserId == p1) || (peakArenaPlayOffMatchupInfo2.PlayerOnRight != null && peakArenaPlayOffMatchupInfo2.PlayerOnRight.UserId == p1)) != null)
			{
				return ArenaKnockoutsGroupType.Finals;
			}
			return ArenaKnockoutsGroupType.GroupNone;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024Yeb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.Round == 1 && ((peakArenaPlayOffMatchupInfo2.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo2.PlayerOnLeft.UserId == p1) || (peakArenaPlayOffMatchupInfo2.PlayerOnRight != null && peakArenaPlayOffMatchupInfo2.PlayerOnRight.UserId == p1)));
		if (peakArenaPlayOffMatchupInfo == null)
		{
			return ArenaKnockoutsGroupType.GroupNone;
		}
		int num2 = _0024PjB(peakArenaPlayOffMatchupInfo, 3);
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

	public bool _0024rZd(string p1)
	{
		if (_0024Yeb == null)
		{
			return true;
		}
		PeakArenaPlayOffMatchupInfo match = _0024Yeb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.Round == 1 && ((peakArenaPlayOffMatchupInfo2.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo2.PlayerOnLeft.UserId == p1) || (peakArenaPlayOffMatchupInfo2.PlayerOnRight != null && peakArenaPlayOffMatchupInfo2.PlayerOnRight.UserId == p1)));
		if (match == null)
		{
			return true;
		}
		while (true)
		{
			string winnerId = match.WinnerId;
			if (!winnerId._0024Lkb())
			{
				return false;
			}
			if (winnerId != p1)
			{
				return true;
			}
			if (match.NextMatchupId == -1)
			{
				return false;
			}
			PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024Yeb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == match.NextMatchupId);
			if (peakArenaPlayOffMatchupInfo == null)
			{
				break;
			}
			match = peakArenaPlayOffMatchupInfo;
		}
		return true;
	}

	public void _0024RZd(int p1)
	{
		int p2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeItemToGold) * p1;
		m_compBagBase._0024OiD(ItemType.ItemType_Currency, 1, p2, GameFunctionType.GameFunctionType_PeakArena);
		m_dcBase._0024CFE(p1);
	}

	public long _0024sZd(int p1, string p2)
	{
		if (_0024Yeb == null)
		{
			return 0L;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024Yeb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == p1);
		if (peakArenaPlayOffMatchupInfo == null)
		{
			return 0L;
		}
		if (peakArenaPlayOffMatchupInfo.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId == p2)
		{
			return peakArenaPlayOffMatchupInfo.PlayerOnLeft.Jetton;
		}
		if (peakArenaPlayOffMatchupInfo.PlayerOnRight != null && peakArenaPlayOffMatchupInfo.PlayerOnRight.UserId == p2)
		{
			return peakArenaPlayOffMatchupInfo.PlayerOnRight.Jetton;
		}
		return 0L;
	}

	public int _0024SZd()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeItemId);
		return _0024xeb._0024liD<BagItem>(ItemType.ItemType_Item, configDataConfigableConstInt)?.m_count ?? 0;
	}

	public int _0024tZd()
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = _0024dGD();
		if (peakArenaSeasonInfo == null || peakArenaSeasonInfo.BetInfo == null)
		{
			return 0;
		}
		return peakArenaSeasonInfo.BetInfo.TodayBetJettonNums;
	}

	public int _0024TZd()
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = _0024dGD();
		if (peakArenaSeasonInfo == null || peakArenaSeasonInfo.BetInfo == null)
		{
			return 0;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeCountPerPurchase);
		return peakArenaSeasonInfo.BetInfo.TodayBuyJettonNums / configDataConfigableConstInt;
	}

	public void _0024uZd(PeakArenaBattleDataInfo p1)
	{
		_0024hYD(p1);
	}

	public void _0024UZd(int p1, int p2)
	{
		_0024Cfc(p1, p2);
	}

	public void _0024vZd(List<int> p1)
	{
		_0024dfc(p1);
	}

	public IEnumerable<int> _0024VZd(string p1)
	{
		if (!_0024aEb.TryGetValue(p1, out var value))
		{
			yield break;
		}
		foreach (int item in value)
		{
			yield return item;
		}
	}

	protected override void _0024wZd()
	{
		base._0024wZd();
		_0024CGD().PublicBoxCharInfos.Clear();
	}

	public override PeakArenaPlayOffMatchupInfo _0024WZd(string p1)
	{
		int num = PeakArenaHelper._0024Kkb(m_compBasicBase._0024PUd());
		if (num < 1 || num > 8)
		{
			return null;
		}
		foreach (PeakArenaPlayOffMatchupInfo item in _0024LZd(num))
		{
			if ((item.PlayerOnLeft != null && item.PlayerOnLeft.UserId == p1) || (item.PlayerOnRight != null && item.PlayerOnRight.UserId == p1))
			{
				return item;
			}
		}
		return null;
	}

	public override bool _0024xZd(int p1, string p2, int p3, out int p4)
	{
		if (!base._0024xZd(p1, p2, p3, out p4))
		{
			return false;
		}
		if (_0024Yeb == null)
		{
			p4 = 8900;
			return false;
		}
		return _0024Yeb._0024vkb(p1, p2, m_compBasicBase._0024qkD(), out p4);
	}

	public override void _0024XZd(int p1, int p2, string p3, int p4)
	{
		base._0024XZd(p1, p2, p3, p4);
		if (_0024Yeb == null)
		{
			return;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024Yeb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == p2);
		if (peakArenaPlayOffMatchupInfo != null)
		{
			if (peakArenaPlayOffMatchupInfo.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId == p3)
			{
				peakArenaPlayOffMatchupInfo.PlayerOnLeft.Jetton += p4;
			}
			if (peakArenaPlayOffMatchupInfo.PlayerOnRight != null && peakArenaPlayOffMatchupInfo.PlayerOnRight.UserId == p3)
			{
				peakArenaPlayOffMatchupInfo.PlayerOnRight.Jetton += p4;
			}
		}
	}

	public void _0024yZd(string p1, List<int> p2)
	{
		if (!_0024aEb.TryGetValue(p1, out var value))
		{
			value = new List<int>();
			_0024aEb.set_Item(p1, value);
		}
		value.Clear();
		if (p2 != null)
		{
			value.AddRange(p2);
		}
	}

	public void _0024YZd(string p1, BattleType p2, List<CharInstanceInfo> p3, List<CharInstanceInfo> p4, List<CharInstanceInfo> p5)
	{
		PlayerBoxInfo playerBoxInfo = _0024yeb.FirstOrDefault((PlayerBoxInfo playerBoxInfo2) => playerBoxInfo2.UserId == p1);
		if (playerBoxInfo != null)
		{
			return;
		}
		playerBoxInfo = new PlayerBoxInfo
		{
			UserId = p1,
			SelfCharInstanceInfos = p3,
			PublicCharInstanceInfos = p4,
			PrepareCharInstanceInfos = p5
		};
		playerBoxInfo.BattleType = p2;
		if (p2 == BattleType.BattleType_PeakArenaPlus || p2 == BattleType.BattleType_PeakArenaOldWorld)
		{
			playerBoxInfo.PublicCharInstanceInfos.Clear();
			playerBoxInfo.PrepareCharInstanceInfos.Clear();
		}
		_0024yeb.Add(playerBoxInfo);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("SaveBattlePlayerBox, userid:{0}, battleType:{1}, self count:{2}, public count:{3}, prepare count:{4},", p1, p2, p3.Count, p4.Count, p5.Count);
		if (p3.Count > 0)
		{
			stringBuilder.Append("selfCharIds:");
			foreach (CharInstanceInfo item in p3)
			{
				stringBuilder.AppendFormat("{0},", item.m_charId);
			}
		}
		if (p4.Count > 0)
		{
			stringBuilder.Append("publicCharIds:");
			foreach (CharInstanceInfo item2 in p4)
			{
				stringBuilder.AppendFormat("{0},", item2.m_charId);
			}
		}
		if (p5.Count > 0)
		{
			stringBuilder.Append("prepareCharIds:");
			foreach (CharInstanceInfo item3 in p5)
			{
				stringBuilder.AppendFormat("{0},", item3.m_charId);
			}
		}
		DebugUtility._0024VDb(stringBuilder.ToString());
	}

	public void _0024zZd(string p1, BattleType p2, List<int> p3, List<int> p4, List<int> p5)
	{
		PlayerBoxInfo playerBoxInfo = _0024yeb.FirstOrDefault((PlayerBoxInfo playerBoxInfo2) => playerBoxInfo2.UserId == p1);
		if (playerBoxInfo == null)
		{
			_0024qrB("SaveInitBattlePlayerBox, failed to find userid:{0}", p1);
			return;
		}
		playerBoxInfo.InitSelfCharIds.Clear();
		playerBoxInfo.InitPublicCharIds.Clear();
		playerBoxInfo.InitPrepareCharIds.Clear();
		playerBoxInfo.InitSelfCharIds.AddRange(p3);
		playerBoxInfo.InitPublicCharIds.AddRange(p4);
		playerBoxInfo.InitPrepareCharIds.AddRange(p5);
		playerBoxInfo.BattleType = p2;
		if (p2 == BattleType.BattleType_PeakArenaPlus || p2 == BattleType.BattleType_PeakArenaOldWorld)
		{
			playerBoxInfo.InitPublicCharIds.Clear();
			playerBoxInfo.InitPrepareCharIds.Clear();
		}
	}

	public void _0024ZZd()
	{
		_0024yeb.Clear();
	}

	public void _0024aaD(List<int> p1)
	{
		_0024AEb = new List<int>();
		if (p1 != null)
		{
			_0024AEb.AddRange(p1);
		}
	}

	protected override List<int> _0024AaD()
	{
		if (_0024AEb != null)
		{
			return _0024AEb;
		}
		return new List<int>();
	}

	public void _0024baD(string p1, BattleType p2, List<int> p3, List<int> p4)
	{
		PlayerBoxInfo playerBoxInfo = _0024yeb.FirstOrDefault((PlayerBoxInfo playerBoxInfo2) => playerBoxInfo2.UserId == p1);
		if (playerBoxInfo == null)
		{
			return;
		}
		List<CharInstanceInfo> list = new List<CharInstanceInfo>(playerBoxInfo.SelfCharInstanceInfos);
		list.AddRange(playerBoxInfo.PublicCharInstanceInfos);
		list.AddRange(playerBoxInfo.PrepareCharInstanceInfos);
		List<CharInstanceInfo> list2 = new List<CharInstanceInfo>();
		List<CharInstanceInfo> list3 = new List<CharInstanceInfo>();
		foreach (int charId in p3)
		{
			int num = list.FindIndex((CharInstanceInfo charInstanceInfo) => charInstanceInfo.m_charId == charId);
			if (num >= 0)
			{
				list2.Add(list.get_Item(num));
				list.RemoveAt(num);
			}
		}
		foreach (int charId2 in p4)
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
		playerBoxInfo.BattleType = p2;
		if (p2 == BattleType.BattleType_PeakArenaPlus || p2 == BattleType.BattleType_PeakArenaOldWorld)
		{
			playerBoxInfo.PublicCharInstanceInfos.Clear();
			playerBoxInfo.PrepareCharInstanceInfos.Clear();
		}
	}

	public void _0024BaD(int p1, int p2, string p3)
	{
		if (_0024Yeb != null)
		{
			PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024Yeb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == p1);
			if (peakArenaPlayOffMatchupInfo != null && ((peakArenaPlayOffMatchupInfo.PlayerOnLeft != null && !(peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId != p3)) || (peakArenaPlayOffMatchupInfo.PlayerOnRight != null && !(peakArenaPlayOffMatchupInfo.PlayerOnRight.UserId != p3))) && p2 >= 0 && p2 < peakArenaPlayOffMatchupInfo.BattleInfos.Count)
			{
				peakArenaPlayOffMatchupInfo.BattleInfos.get_Item(p2).WinnerId = p3;
			}
		}
	}

	public void _0024caD(string p1, List<int> p2, List<CharInstanceInfo> p3)
	{
		p3.Clear();
		PlayerBoxInfo playerBoxInfo = _0024yeb.FirstOrDefault((PlayerBoxInfo playerBoxInfo2) => playerBoxInfo2.UserId == p1);
		if (playerBoxInfo == null)
		{
			return;
		}
		foreach (int charId in p2)
		{
			CharInstanceInfo charInstanceInfo = playerBoxInfo.SelfCharInstanceInfos.FirstOrDefault((CharInstanceInfo charInstanceInfo2) => charInstanceInfo2.m_charId == charId);
			if (charInstanceInfo != null)
			{
				p3.Add(charInstanceInfo);
				continue;
			}
			charInstanceInfo = playerBoxInfo.PrepareCharInstanceInfos.FirstOrDefault((CharInstanceInfo charInstanceInfo2) => charInstanceInfo2.m_charId == charId);
			if (charInstanceInfo != null)
			{
				p3.Add(charInstanceInfo);
				continue;
			}
			charInstanceInfo = playerBoxInfo.PublicCharInstanceInfos.FirstOrDefault((CharInstanceInfo charInstanceInfo2) => charInstanceInfo2.m_charId == charId);
			if (charInstanceInfo != null)
			{
				p3.Add(charInstanceInfo);
			}
		}
	}

	public void _0024CaD(int p1, List<int> p2, List<int> p3)
	{
		_0024Afc(p1, p2, p3);
	}

	public List<ChatInfo> _0024daD(int p1)
	{
		if (p1 != _0024BEb)
		{
			_0024bEb.Clear();
		}
		return _0024bEb;
	}

	public void _0024DaD(int p1, ChatInfo p2)
	{
		if (p2 != null)
		{
			if (_0024BEb != p1)
			{
				_0024bEb.Clear();
				_0024BEb = p1;
			}
			_0024bEb.Add(p2);
		}
	}
}
