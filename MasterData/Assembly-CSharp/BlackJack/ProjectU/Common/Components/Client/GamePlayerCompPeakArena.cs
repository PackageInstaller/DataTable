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
		private BattleType _0024icb;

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
				return _0024icb;
			}
			[CompilerGenerated]
			set
			{
				_0024icb = value;
			}
		}
	}

	private _0024E _0024Ccb;

	private IGamePlayerCompBag _0024dcb;

	private GamePlayerCompEventPipe _0024Dcb;

	private List<PlayerBoxInfo> _0024ecb = new List<PlayerBoxInfo>();

	private PeakArenaGlobalSeasonInfo _0024Ecb;

	private long _0024fcb;

	private Dictionary<string, UserSummary> _0024Fcb = new Dictionary<string, UserSummary>();

	private Dictionary<string, List<int>> _0024gcb = new Dictionary<string, List<int>>();

	private List<int> _0024Gcb = new List<int>();

	private List<ChatInfo> _0024hcb = new List<ChatInfo>();

	private int _0024Hcb;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Ccb = m_dcBase as _0024E;
		_0024dcb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		_0024Dcb = m_compEventPipeBase as GamePlayerCompEventPipe;
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		int num = PeakArenaHelper._0024yjb(m_compBasicBase._0024Jpd());
		_0024TTd(num);
		return true;
	}

	public void _0024STd(int _1)
	{
		_0024LBc(_1);
	}

	public void _0024tTd(int _1)
	{
		m_compMissionBase._0024Kbe(MissionType.MissionType_PeakArenaPlus);
	}

	public void _0024TTd(int _1)
	{
		m_seasonId = _1;
	}

	public void _0024uTd(int _1)
	{
		m_dcBase._0024Oxe(_1);
	}

	public void _0024UTd(int _1, int _1)
	{
		m_dcBase._0024pxe(_1, _1);
	}

	public void _0024vTd(List<PeakArenaBattleReportInfo> _1, int _1)
	{
		m_dcBase._0024Sxe();
		foreach (PeakArenaBattleReportInfo item in _1)
		{
			_0024Ccb._0024VZd(item);
		}
		m_dcBase.NextBattleReportIndex = (byte)_1;
	}

	public int _0024VTd()
	{
		return m_dcBase._0024Uxe();
	}

	public void _0024wTd(List<PeakArenaSelectedPublicBoxCharacterInfo> _1)
	{
		m_dcBase._0024AXe(_1);
		m_charId2Actors.Clear();
	}

	public List<PeakArenaSelectedPublicBoxCharacterInfo> _0024WTd()
	{
		return _0024cAD().PublicBoxCharInfos;
	}

	public bool _0024xTd(string _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1)
	{
		PlayerBoxInfo playerBoxInfo = _0024ecb.FirstOrDefault((PlayerBoxInfo playerBoxInfo2) => playerBoxInfo2.UserId == _1);
		if (playerBoxInfo == null)
		{
			return false;
		}
		_1.AddRange(playerBoxInfo.SelfCharInstanceInfos);
		_1.AddRange(playerBoxInfo.PublicCharInstanceInfos);
		_1.AddRange(playerBoxInfo.PrepareCharInstanceInfos);
		return true;
	}

	public bool _0024XTd(string _1, List<int> _1, List<int> _1, List<int> _1)
	{
		PlayerBoxInfo playerBoxInfo = _0024ecb.FirstOrDefault((PlayerBoxInfo playerBoxInfo2) => playerBoxInfo2.UserId == _1);
		if (playerBoxInfo == null)
		{
			return false;
		}
		_1.AddRange(playerBoxInfo.InitSelfCharIds);
		_1.AddRange(playerBoxInfo.InitPublicCharIds);
		_1.AddRange(playerBoxInfo.InitPrepareCharIds);
		return true;
	}

	public long _0024yTd()
	{
		return _0024fcb;
	}

	public void _0024YTd(PeakArenaGlobalSeasonInfo _1, long _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_0024Ecb == null)
		{
			_0024Ecb = new PeakArenaGlobalSeasonInfo
			{
				Season = _1.Season,
				SeasonEndTime = _1.SeasonEndTime
			};
		}
		foreach (PeakArenaPlayOffMatchupInfo matchupInfo in _1.MatchupInfos)
		{
			int num = _0024Ecb.MatchupInfos.FindIndex((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.MatchupId == matchupInfo.MatchupId);
			if (num < 0)
			{
				_0024Ecb.MatchupInfos.Add(matchupInfo);
			}
			else
			{
				_0024Ecb.MatchupInfos.set_Item(num, matchupInfo);
			}
		}
		_0024fcb = _1;
	}

	public List<PeakArenaPlayOffMatchupInfo> _0024zTd(ArenaKnockoutsGroupType _1)
	{
		if (_1 == ArenaKnockoutsGroupType.Finals)
		{
			return _0024UHB();
		}
		return _0024VHB((int)(_1 - 1));
	}

	private List<PeakArenaPlayOffMatchupInfo> _0024uHB(List<PeakArenaPlayOffMatchupInfo> _1, int _1)
	{
		List<PeakArenaPlayOffMatchupInfo> list = new List<PeakArenaPlayOffMatchupInfo>(_1);
		foreach (PeakArenaPlayOffMatchupInfo item in _1)
		{
			PeakArenaPlayOffMatchupInfo parent = item;
			while (parent.MatchupId != _1)
			{
				parent = _0024Ecb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.MatchupId == parent.NextMatchupId);
				if (parent == null || list.FindIndex((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.MatchupId == parent.MatchupId) >= 0)
				{
					break;
				}
				list.Add(parent);
			}
		}
		return list;
	}

	private List<PeakArenaPlayOffMatchupInfo> _0024UHB()
	{
		if (_0024Ecb == null)
		{
			return EnumerableEmptyRefs.EmptyPlayOffMatchupInfoList;
		}
		List<PeakArenaPlayOffMatchupInfo> list = _0024Ecb.MatchupInfos.FindAll((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.Round == 5);
		list.Sort((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo, PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo.MatchupId.CompareTo(peakArenaPlayOffMatchupInfo2.MatchupId));
		return _0024uHB(list, 0);
	}

	private int _0024vHB(PeakArenaPlayOffMatchupInfo _1, int _1)
	{
		while (_1-- > 0)
		{
			if (_1.NextMatchupId > 0)
			{
				_1 = _0024Ecb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.MatchupId == _1.NextMatchupId);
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

	private List<PeakArenaPlayOffMatchupInfo> _0024VHB(int _1)
	{
		if (_0024Ecb == null)
		{
			return EnumerableEmptyRefs.EmptyPlayOffMatchupInfoList;
		}
		List<PeakArenaPlayOffMatchupInfo> list = _0024Ecb.MatchupInfos.FindAll((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.Round == 5);
		list.Sort((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo, PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo.MatchupId.CompareTo(peakArenaPlayOffMatchupInfo2.MatchupId));
		int num = _1 / 2;
		bool flag = _1 % 2 == 0;
		if (num >= list.Count)
		{
			return EnumerableEmptyRefs.EmptyPlayOffMatchupInfoList;
		}
		List<PeakArenaPlayOffMatchupInfo> list2 = new List<PeakArenaPlayOffMatchupInfo>();
		int num2 = (flag ? list.get_Item(num).PrevLeftMatchupId : list.get_Item(num).PrevRightMatchupId);
		foreach (PeakArenaPlayOffMatchupInfo matchupInfo in _0024Ecb.MatchupInfos)
		{
			if (matchupInfo.Round == 1 && _0024vHB(matchupInfo, 3) == num2)
			{
				list2.Add(matchupInfo);
			}
		}
		list2.Sort((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo, PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo.MatchupId.CompareTo(peakArenaPlayOffMatchupInfo2.MatchupId));
		return _0024uHB(list2, num2);
	}

	public List<PeakArenaPlayOffMatchupInfo> _0024ZTd(int _1)
	{
		if (_0024Ecb == null)
		{
			return EnumerableEmptyRefs.EmptyPlayOffMatchupInfoList;
		}
		return _0024Ecb.MatchupInfos.FindAll((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.Round == _1);
	}

	public ArenaKnockoutsMatchState _0024aud(int _1)
	{
		if (_0024Ecb == null)
		{
			return ArenaKnockoutsMatchState.NoMatch;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024Ecb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == _1);
		if (peakArenaPlayOffMatchupInfo == null)
		{
			return ArenaKnockoutsMatchState.NoMatch;
		}
		if (peakArenaPlayOffMatchupInfo.WinnerId._0024cJb())
		{
			return ArenaKnockoutsMatchState.HasResult;
		}
		DateTime dateTime = m_compBasicBase._0024Jpd();
		DateTime dateTime2 = PeakArenaHelper._0024BJb(dateTime, peakArenaPlayOffMatchupInfo.Round);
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

	public ArenaKnockoutsPlayerState _0024Aud(int _1, string _1)
	{
		if (_0024aud(_1) == ArenaKnockoutsMatchState.Fighting)
		{
			return ArenaKnockoutsPlayerState.Fighting;
		}
		if (_0024Ecb == null)
		{
			return ArenaKnockoutsPlayerState.Error;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024Ecb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == _1);
		if (peakArenaPlayOffMatchupInfo == null)
		{
			return ArenaKnockoutsPlayerState.Error;
		}
		if ((peakArenaPlayOffMatchupInfo.PlayerOnLeft == null || !(peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId == _1)) && (peakArenaPlayOffMatchupInfo.PlayerOnRight == null || peakArenaPlayOffMatchupInfo.PlayerOnRight.UserId != _1))
		{
			return ArenaKnockoutsPlayerState.Error;
		}
		if (!peakArenaPlayOffMatchupInfo.WinnerId._0024cJb())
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

	public void _0024bud(List<UserSummary> _1)
	{
		foreach (UserSummary item in _1)
		{
			_0024Fcb.set_Item(item.UserId, item);
		}
	}

	public UserSummary _0024Bud(ArenaKnockoutsGroupType _1, int _1, int _1)
	{
		List<PeakArenaPlayOffMatchupInfo> list = _0024zTd(_1);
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
		return _0024cud(userId);
	}

	public UserSummary _0024cud(string _1)
	{
		if (_0024Fcb.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	public bool _0024Cud(ArenaKnockoutsGroupType _1, int _1)
	{
		if (_1 == ArenaKnockoutsGroupType.Finals)
		{
			return _1 == 0;
		}
		List<PeakArenaPlayOffMatchupInfo> list = _0024zTd(_1);
		if (list.Count == 0)
		{
			return false;
		}
		int num = _0024vHB(list.get_Item(0), 3);
		return _1 == num;
	}

	public int _0024dud(int _1, string _1)
	{
		if (_0024Ecb == null)
		{
			return 0;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024Ecb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == _1);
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

	public void _0024Dud(bool _1)
	{
		DateTime dateTime = m_compBasicBase._0024Jpd();
		if (PeakArenaHelper._0024aJb(dateTime) == null || _0024Ecb == null)
		{
			return;
		}
		string userId = m_compBasicBase._0024PeD();
		int currentRound = PeakArenaHelper._0024bJb(dateTime);
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024Ecb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.Round == currentRound && ((peakArenaPlayOffMatchupInfo2.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo2.PlayerOnLeft.UserId == userId) || (peakArenaPlayOffMatchupInfo2.PlayerOnRight != null && peakArenaPlayOffMatchupInfo2.PlayerOnRight.UserId == userId)));
		if (peakArenaPlayOffMatchupInfo == null || peakArenaPlayOffMatchupInfo.WinnerId._0024cJb())
		{
			return;
		}
		bool flag = peakArenaPlayOffMatchupInfo.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId == userId;
		int num = peakArenaPlayOffMatchupInfo.BattleInfos.FindIndex((PeakArenaPlayOffBattleInfo peakArenaPlayOffBattleInfo) => !peakArenaPlayOffBattleInfo.WinnerId._0024cJb());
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
			_0024lPB("SetPlayoffGetReady userId={0}, match id={1}, boRound={2}, isReady={3}", userId, peakArenaPlayOffMatchupInfo.MatchupId, num, _1);
		}
	}

	public ArenaKnockoutsGroupType _0024eud()
	{
		string text = m_compBasicBase._0024PeD();
		return _0024Eud(text, _1: false);
	}

	public ArenaKnockoutsGroupType _0024Eud(string _1, bool _1)
	{
		if (_0024Ecb == null)
		{
			return ArenaKnockoutsGroupType.GroupNone;
		}
		List<PeakArenaPlayOffMatchupInfo> list = _0024Ecb.MatchupInfos.FindAll((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.Round == 5);
		int num = PeakArenaHelper._0024bJb(m_compBasicBase._0024Jpd());
		if (_1 && num >= 5)
		{
			if (list.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => (peakArenaPlayOffMatchupInfo2.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo2.PlayerOnLeft.UserId == _1) || (peakArenaPlayOffMatchupInfo2.PlayerOnRight != null && peakArenaPlayOffMatchupInfo2.PlayerOnRight.UserId == _1)) != null)
			{
				return ArenaKnockoutsGroupType.Finals;
			}
			return ArenaKnockoutsGroupType.GroupNone;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024Ecb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.Round == 1 && ((peakArenaPlayOffMatchupInfo2.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo2.PlayerOnLeft.UserId == _1) || (peakArenaPlayOffMatchupInfo2.PlayerOnRight != null && peakArenaPlayOffMatchupInfo2.PlayerOnRight.UserId == _1)));
		if (peakArenaPlayOffMatchupInfo == null)
		{
			return ArenaKnockoutsGroupType.GroupNone;
		}
		int num2 = _0024vHB(peakArenaPlayOffMatchupInfo, 3);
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

	public bool _0024fud(string _1)
	{
		if (_0024Ecb == null)
		{
			return true;
		}
		PeakArenaPlayOffMatchupInfo match = _0024Ecb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.Round == 1 && ((peakArenaPlayOffMatchupInfo2.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo2.PlayerOnLeft.UserId == _1) || (peakArenaPlayOffMatchupInfo2.PlayerOnRight != null && peakArenaPlayOffMatchupInfo2.PlayerOnRight.UserId == _1)));
		if (match == null)
		{
			return true;
		}
		while (true)
		{
			string winnerId = match.WinnerId;
			if (!winnerId._0024cJb())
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
			PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024Ecb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == match.NextMatchupId);
			if (peakArenaPlayOffMatchupInfo == null)
			{
				break;
			}
			match = peakArenaPlayOffMatchupInfo;
		}
		return true;
	}

	public void _0024Fud(int _1)
	{
		int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeItemToGold) * _1;
		m_compBagBase._0024ocD(ItemType.ItemType_Currency, 1, num, GameFunctionType.GameFunctionType_PeakArena);
		m_dcBase._0024DXe(_1);
	}

	public long _0024gud(int _1, string _1)
	{
		if (_0024Ecb == null)
		{
			return 0L;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024Ecb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == _1);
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

	public int _0024Gud()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeItemId);
		return _0024dcb._0024KcD<BagItem>(ItemType.ItemType_Item, configDataConfigableConstInt)?.m_count ?? 0;
	}

	public int _0024hud()
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = _0024CAD();
		if (peakArenaSeasonInfo == null || peakArenaSeasonInfo.BetInfo == null)
		{
			return 0;
		}
		return peakArenaSeasonInfo.BetInfo.TodayBetJettonNums;
	}

	public int _0024Hud()
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = _0024CAD();
		if (peakArenaSeasonInfo == null || peakArenaSeasonInfo.BetInfo == null)
		{
			return 0;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeCountPerPurchase);
		return peakArenaSeasonInfo.BetInfo.TodayBuyJettonNums / configDataConfigableConstInt;
	}

	public void _0024iud(PeakArenaBattleDataInfo _1)
	{
		_0024NsD(_1);
	}

	public void _0024Iud(int _1, int _1)
	{
		_0024pBc(_1, _1);
	}

	public void _0024jud(List<int> _1)
	{
		_0024PBc(_1);
	}

	public IEnumerable<int> _0024Jud(string _1)
	{
		if (!_0024gcb.TryGetValue(_1, out var value))
		{
			yield break;
		}
		foreach (int item in value)
		{
			yield return item;
		}
	}

	protected override void _0024kud()
	{
		base._0024kud();
		_0024cAD().PublicBoxCharInfos.Clear();
	}

	public override PeakArenaPlayOffMatchupInfo _0024Kud(string _1)
	{
		int num = PeakArenaHelper._0024bJb(m_compBasicBase._0024Jpd());
		if (num < 1 || num > 8)
		{
			return null;
		}
		foreach (PeakArenaPlayOffMatchupInfo item in _0024ZTd(num))
		{
			if ((item.PlayerOnLeft != null && item.PlayerOnLeft.UserId == _1) || (item.PlayerOnRight != null && item.PlayerOnRight.UserId == _1))
			{
				return item;
			}
		}
		return null;
	}

	public override bool _0024lud(int _1, string _1, int _1, out int _1)
	{
		if (!base._0024lud(_1, _1, _1, out _1))
		{
			return false;
		}
		if (_0024Ecb == null)
		{
			_1 = 8900;
			return false;
		}
		return _0024Ecb._0024LJb(_1, _1, m_compBasicBase._0024PeD(), out _1);
	}

	public override void _0024Lud(int _1, int _1, string _1, int _1)
	{
		base._0024Lud(_1, _1, _1, _1);
		if (_0024Ecb == null)
		{
			return;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024Ecb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == _1);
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

	public void _0024mud(string _1, List<int> _1)
	{
		if (!_0024gcb.TryGetValue(_1, out var value))
		{
			value = new List<int>();
			_0024gcb.set_Item(_1, value);
		}
		value.Clear();
		if (_1 != null)
		{
			value.AddRange(_1);
		}
	}

	public void _0024Mud(string _1, BattleType _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1)
	{
		PlayerBoxInfo playerBoxInfo = _0024ecb.FirstOrDefault((PlayerBoxInfo playerBoxInfo2) => playerBoxInfo2.UserId == _1);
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
		_0024ecb.Add(playerBoxInfo);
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
		DebugUtility._0024Odb(stringBuilder.ToString());
	}

	public void _0024nud(string _1, BattleType _1, List<int> _1, List<int> _1, List<int> _1)
	{
		PlayerBoxInfo playerBoxInfo = _0024ecb.FirstOrDefault((PlayerBoxInfo playerBoxInfo2) => playerBoxInfo2.UserId == _1);
		if (playerBoxInfo == null)
		{
			_0024MPB("SaveInitBattlePlayerBox, failed to find userid:{0}", _1);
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

	public void _0024Nud()
	{
		_0024ecb.Clear();
	}

	public void _0024oud(List<int> _1)
	{
		_0024Gcb = new List<int>();
		if (_1 != null)
		{
			_0024Gcb.AddRange(_1);
		}
	}

	protected override List<int> _0024Oud()
	{
		if (_0024Gcb != null)
		{
			return _0024Gcb;
		}
		return new List<int>();
	}

	public void _0024pud(string _1, BattleType _1, List<int> _1, List<int> _1)
	{
		PlayerBoxInfo playerBoxInfo = _0024ecb.FirstOrDefault((PlayerBoxInfo playerBoxInfo2) => playerBoxInfo2.UserId == _1);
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

	public void _0024Pud(int _1, int _1, string _1)
	{
		if (_0024Ecb != null)
		{
			PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024Ecb.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == _1);
			if (peakArenaPlayOffMatchupInfo != null && ((peakArenaPlayOffMatchupInfo.PlayerOnLeft != null && !(peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId != _1)) || (peakArenaPlayOffMatchupInfo.PlayerOnRight != null && !(peakArenaPlayOffMatchupInfo.PlayerOnRight.UserId != _1))) && _1 >= 0 && _1 < peakArenaPlayOffMatchupInfo.BattleInfos.Count)
			{
				peakArenaPlayOffMatchupInfo.BattleInfos.get_Item(_1).WinnerId = _1;
			}
		}
	}

	public void _0024qud(string _1, List<int> _1, List<CharInstanceInfo> _1)
	{
		_1.Clear();
		PlayerBoxInfo playerBoxInfo = _0024ecb.FirstOrDefault((PlayerBoxInfo playerBoxInfo2) => playerBoxInfo2.UserId == _1);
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

	public void _0024Qud(int _1, List<int> _1, List<int> _1)
	{
		_0024nBc(_1, _1, _1);
	}

	public List<ChatInfo> _0024rud(int _1)
	{
		if (_1 != _0024Hcb)
		{
			_0024hcb.Clear();
		}
		return _0024hcb;
	}

	public void _0024Rud(int _1, ChatInfo _1)
	{
		if (_1 != null)
		{
			if (_0024Hcb != _1)
			{
				_0024hcb.Clear();
				_0024Hcb = _1;
			}
			_0024hcb.Add(_1);
		}
	}
}
