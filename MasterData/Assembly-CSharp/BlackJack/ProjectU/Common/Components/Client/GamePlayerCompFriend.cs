using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompFriend(IGamePlayerCompOwner _1) : GamePlayerCompFriendBase(_1), IGamePlayerCompFriend, IGamePlayerCompFriendBase, IGamePlayerComp, IGamePlayerFriendBase, IGamePlayerFriend
{
	protected class FriendAidCharacterCacheInfo
	{
		public string m_userId;

		public CharInstanceInfo m_charInfo;

		public IStaticActor m_actor;
	}

	protected List<UserSummary> m_friends = new List<UserSummary>();

	protected List<UserSummary> m_blocks = new List<UserSummary>();

	protected List<UserSummary> m_inviteds = new List<UserSummary>();

	protected List<UserSummary> m_lastFindPlayersList = new List<UserSummary>();

	protected List<UserSummary> m_lastRecommentPlayersList = new List<UserSummary>();

	protected readonly List<FriendAidCharSimpleInfo> m_cachedFriendAidList = new List<FriendAidCharSimpleInfo>();

	protected FriendAidCharacterCacheInfo m_friendAidCacheInfo;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_friends.Clear();
		m_blocks.Clear();
		m_inviteds.Clear();
		m_lastFindPlayersList.Clear();
		m_lastRecommentPlayersList.Clear();
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBasicCtx = _0024fQB()._0024ypD<IGamePlayerCompBasicCtx>("BasicCtx");
		return true;
	}

	public List<UserSummary> _0024zwd()
	{
		return m_friends;
	}

	public List<UserSummary> _0024Zwd()
	{
		List<UserSummary> list = new List<UserSummary>();
		foreach (UserSummary friend in m_friends)
		{
			if (_0024oTB(friend))
			{
				list.Add(friend);
			}
		}
		return list;
	}

	public List<UserSummary> _0024aWd()
	{
		List<UserSummary> list = new List<UserSummary>();
		foreach (UserSummary friend in m_friends)
		{
			if (!_0024oTB(friend))
			{
				list.Add(friend);
			}
		}
		return list;
	}

	public List<UserSummary> _0024AWd()
	{
		return m_blocks;
	}

	public List<UserSummary> _0024bWd()
	{
		return m_inviteds;
	}

	public void _0024BWd(UserSocialRelationInfo _1)
	{
		int flag = (int)_1.Flag;
		if ((flag & 1) != 0)
		{
			m_friends.Clear();
			foreach (UserSummary friend in _1.Friends)
			{
				m_friends.Add(friend);
			}
			_0024yiB(m_friends);
		}
		if ((flag & 2) != 0)
		{
			m_blocks.Clear();
			foreach (UserSummary block in _1.Blocks)
			{
				m_blocks.Add(block);
			}
			_0024yiB(m_blocks);
		}
		if ((flag & 4) == 0)
		{
			return;
		}
		m_inviteds.Clear();
		foreach (UserSummary invited in _1.Inviteds)
		{
			m_inviteds.Add(invited);
		}
		_0024yiB(m_inviteds);
	}

	public void _0024cWd(FriendSocialRelationFlag _1, bool _1, List<UserSummary> _1)
	{
		List<UserSummary> list = null;
		switch (_1)
		{
		case FriendSocialRelationFlag.Friend:
			list = m_friends;
			break;
		case FriendSocialRelationFlag.Block:
			list = m_blocks;
			break;
		case FriendSocialRelationFlag.Invited:
			list = m_inviteds;
			break;
		}
		if (list == null)
		{
			return;
		}
		if (_1)
		{
			foreach (UserSummary v in _1)
			{
				if (list.Find((UserSummary userSummary2) => userSummary2.UserId == v.UserId) == null)
				{
					list.Add(v);
				}
			}
		}
		else
		{
			foreach (UserSummary v2 in _1)
			{
				UserSummary userSummary = list.Find((UserSummary userSummary2) => userSummary2.UserId == v2.UserId);
				if (userSummary != null)
				{
					list.Remove(userSummary);
					m_dcBase._0024Aze(userSummary.UserId);
				}
			}
		}
		if (_1 == FriendSocialRelationFlag.Friend)
		{
			_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")?._0024QsD(new GameEventDefault(GameEventIdDefine.FriendChange, _1 ? 1 : 0, _1.Count));
		}
	}

	public List<UserSummary> _0024CWd()
	{
		return m_lastFindPlayersList;
	}

	public List<UserSummary> _0024dWd()
	{
		return m_lastRecommentPlayersList;
	}

	public void _0024DWd(List<UserSummary> _1)
	{
		m_lastFindPlayersList = _1;
	}

	public void _0024eWd(List<UserSummary> _1)
	{
		m_lastRecommentPlayersList = _1;
	}

	public override bool _0024EWd(string _1)
	{
		return m_friends.Exists((UserSummary userSummary) => userSummary.UserId == _1);
	}

	public bool _0024fWd(string _1)
	{
		return m_blocks.Exists((UserSummary userSummary) => userSummary.UserId == _1);
	}

	public void _0024FWd(Dictionary<BusinessCardDisPlayCharacterSite, int> _1)
	{
		m_dcBase._0024wYe(_1);
		_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new GameEventDefault(GameEventIdDefine.BusinessCardSet));
	}

	public void _0024gWd(List<string> _1)
	{
		_0024qTB(_1);
	}

	public void _0024GWd(CoupletsScrollType _1, int _1, int _1)
	{
		_0024RTB(_1, _1, _1);
	}

	public void _0024hWd()
	{
		_0024sTB();
	}

	public void _0024HWd(string _1, int _1, int _1)
	{
		_0024STB(_1, _1);
		_0024zuD(_1, 1);
	}

	public void _0024iWd(List<int> _1)
	{
		_0024tTB(_1);
	}

	public void _0024IWd(List<int> _1)
	{
		_0024ZuD(_1);
	}

	public void _0024jWd()
	{
		m_compBattleBase._0024NJd();
	}

	public void _0024JWd()
	{
		m_compBattleBase._0024oJd();
	}

	public void _0024kWd(List<FriendAidCharSimpleInfo> _1)
	{
		m_cachedFriendAidList.Clear();
		m_cachedFriendAidList.AddRange(_1);
	}

	public List<FriendAidCharSimpleInfo> _0024KWd()
	{
		return m_cachedFriendAidList;
	}

	public void _0024lWd(string _1, CharInstanceInfo _1)
	{
		m_friendAidCacheInfo = new FriendAidCharacterCacheInfo
		{
			m_userId = _1,
			m_charInfo = _1
		};
	}

	public CharInstanceInfo _0024LWd(string _1, int _1)
	{
		if (m_friendAidCacheInfo == null || m_friendAidCacheInfo.m_charInfo == null || m_friendAidCacheInfo.m_charInfo.m_charId != _1)
		{
			return null;
		}
		return m_friendAidCacheInfo.m_charInfo;
	}

	public IStaticActor _0024mWd(string _1, int _1)
	{
		if (m_friendAidCacheInfo == null || m_friendAidCacheInfo.m_charInfo == null || m_friendAidCacheInfo.m_charInfo.m_charId != _1)
		{
			return null;
		}
		if (m_friendAidCacheInfo.m_actor == null)
		{
			m_friendAidCacheInfo.m_actor = StaticActor.Builder._0024PoB(m_friendAidCacheInfo.m_charInfo, null, StaticActorSourceFromType.FriendAid);
		}
		return m_friendAidCacheInfo.m_actor;
	}

	public long _0024MWd(long _1, bool _1)
	{
		long result = _0024yuD(_1);
		if (_1)
		{
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.FriendAidUseComplete));
		}
		return result;
	}

	public bool _0024nWd(out int _1)
	{
		_1 = 0;
		if (m_friends.Count == 0)
		{
			_1 = 4154;
			return false;
		}
		HashSet<string> hashSet = m_dcBase._0024WYe();
		foreach (UserSummary friend in m_friends)
		{
			if (_0024oTB(friend) && !hashSet.Contains(friend.UserId))
			{
				return true;
			}
		}
		_1 = 4153;
		return false;
	}

	public override void _0024NWd(int _1)
	{
		base._0024NWd(_1);
		m_dcBase._0024yYe(_0024Zwd());
	}

	public void _0024yiB(List<UserSummary> _1)
	{
		_1.Reverse();
		_1.Sort(new ListExtensions.ComparisonComparer<UserSummary>((UserSummary userSummary, UserSummary userSummary2) =>
		{
			if (userSummary.Online && !userSummary2.Online)
			{
				return -1;
			}
			return (!userSummary.Online && userSummary2.Online) ? 1 : 0;
		}));
	}
}
