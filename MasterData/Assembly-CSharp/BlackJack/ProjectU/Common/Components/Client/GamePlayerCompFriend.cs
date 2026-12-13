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

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBasicCtx = _0024kPB()._0024ikD<IGamePlayerCompBasicCtx>("BasicCtx");
		return true;
	}

	public List<UserSummary> _0024vRd()
	{
		return m_friends;
	}

	public List<UserSummary> _0024VRd()
	{
		List<UserSummary> list = new List<UserSummary>();
		foreach (UserSummary friend in m_friends)
		{
			if (_0024tSB(friend))
			{
				list.Add(friend);
			}
		}
		return list;
	}

	public List<UserSummary> _0024wRd()
	{
		List<UserSummary> list = new List<UserSummary>();
		foreach (UserSummary friend in m_friends)
		{
			if (!_0024tSB(friend))
			{
				list.Add(friend);
			}
		}
		return list;
	}

	public List<UserSummary> _0024WRd()
	{
		return m_blocks;
	}

	public List<UserSummary> _0024xRd()
	{
		return m_inviteds;
	}

	public void _0024XRd(UserSocialRelationInfo _1)
	{
		int flag = (int)_1.Flag;
		if ((flag & 1) != 0)
		{
			m_friends.Clear();
			foreach (UserSummary friend in _1.Friends)
			{
				m_friends.Add(friend);
			}
			_0024MHB(m_friends);
		}
		if ((flag & 2) != 0)
		{
			m_blocks.Clear();
			foreach (UserSummary block in _1.Blocks)
			{
				m_blocks.Add(block);
			}
			_0024MHB(m_blocks);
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
		_0024MHB(m_inviteds);
	}

	public void _0024yRd(FriendSocialRelationFlag _1, bool _1, List<UserSummary> _1)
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
					m_dcBase._0024GSe(userSummary.UserId);
				}
			}
		}
		if (_1 == FriendSocialRelationFlag.Friend)
		{
			_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")?._0024AnD(new GameEventDefault(GameEventIdDefine.FriendChange, _1 ? 1 : 0, _1.Count));
		}
	}

	public List<UserSummary> _0024YRd()
	{
		return m_lastFindPlayersList;
	}

	public List<UserSummary> _0024zRd()
	{
		return m_lastRecommentPlayersList;
	}

	public void _0024ZRd(List<UserSummary> _1)
	{
		m_lastFindPlayersList = _1;
	}

	public void _0024asd(List<UserSummary> _1)
	{
		m_lastRecommentPlayersList = _1;
	}

	public override bool _0024Asd(string _1)
	{
		return m_friends.Exists((UserSummary userSummary) => userSummary.UserId == _1);
	}

	public bool _0024bsd(string _1)
	{
		return m_blocks.Exists((UserSummary userSummary) => userSummary.UserId == _1);
	}

	public void _0024Bsd(Dictionary<BusinessCardDisPlayCharacterSite, int> _1)
	{
		m_dcBase._0024cSe(_1);
		_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.BusinessCardSet));
	}

	public void _0024csd(List<string> _1)
	{
		_0024vSB(_1);
	}

	public void _0024Csd(CoupletsScrollType _1, int _1, int _1)
	{
		_0024WSB(_1, _1, _1);
	}

	public void _0024dsd()
	{
		_0024xSB();
	}

	public void _0024Dsd(string _1, int _1, int _1)
	{
		_0024XSB(_1, _1);
		_0024jpD(_1, 1);
	}

	public void _0024esd(List<int> _1)
	{
		_0024ySB(_1);
	}

	public void _0024Esd(List<int> _1)
	{
		_0024JpD(_1);
	}

	public void _0024fsd()
	{
		m_compBattleBase._0024Lfd();
	}

	public void _0024Fsd()
	{
		m_compBattleBase._0024mfd();
	}

	public void _0024gsd(List<FriendAidCharSimpleInfo> _1)
	{
		m_cachedFriendAidList.Clear();
		m_cachedFriendAidList.AddRange(_1);
	}

	public List<FriendAidCharSimpleInfo> _0024Gsd()
	{
		return m_cachedFriendAidList;
	}

	public void _0024hsd(string _1, CharInstanceInfo _1)
	{
		m_friendAidCacheInfo = new FriendAidCharacterCacheInfo
		{
			m_userId = _1,
			m_charInfo = _1
		};
	}

	public CharInstanceInfo _0024Hsd(string _1, int _1)
	{
		if (m_friendAidCacheInfo == null || m_friendAidCacheInfo.m_charInfo == null || m_friendAidCacheInfo.m_charInfo.m_charId != _1)
		{
			return null;
		}
		return m_friendAidCacheInfo.m_charInfo;
	}

	public IStaticActor _0024isd(string _1, int _1)
	{
		if (m_friendAidCacheInfo == null || m_friendAidCacheInfo.m_charInfo == null || m_friendAidCacheInfo.m_charInfo.m_charId != _1)
		{
			return null;
		}
		if (m_friendAidCacheInfo.m_actor == null)
		{
			m_friendAidCacheInfo.m_actor = StaticActor.Builder._0024UnB(m_friendAidCacheInfo.m_charInfo, null, StaticActorSourceFromType.FriendAid);
		}
		return m_friendAidCacheInfo.m_actor;
	}

	public long _0024Isd(long _1, bool _1)
	{
		long result = _0024ipD(_1);
		if (_1)
		{
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.FriendAidUseComplete));
		}
		return result;
	}

	public bool _0024jsd(out int _1)
	{
		_1 = 0;
		if (m_friends.Count == 0)
		{
			_1 = 4154;
			return false;
		}
		HashSet<string> hashSet = m_dcBase._0024CSe();
		foreach (UserSummary friend in m_friends)
		{
			if (_0024tSB(friend) && !hashSet.Contains(friend.UserId))
			{
				return true;
			}
		}
		_1 = 4153;
		return false;
	}

	public override void _0024Jsd(int _1)
	{
		base._0024Jsd(_1);
		m_dcBase._0024eSe(_0024VRd());
	}

	public void _0024MHB(List<UserSummary> _1)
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
