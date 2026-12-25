using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompFriend(IGamePlayerCompOwner p1) : GamePlayerCompFriendBase(p1), IGamePlayerCompFriend, IGamePlayerCompFriendBase, IGamePlayerComp, IGamePlayerFriendBase, IGamePlayerFriend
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

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBasicCtx = _0024NrB()._0024aQD<IGamePlayerCompBasicCtx>("BasicCtx");
		return true;
	}

	public List<UserSummary> _0024bXd()
	{
		return m_friends;
	}

	public List<UserSummary> _0024BXd()
	{
		List<UserSummary> list = new List<UserSummary>();
		foreach (UserSummary friend in m_friends)
		{
			if (_0024WuB(friend))
			{
				list.Add(friend);
			}
		}
		return list;
	}

	public List<UserSummary> _0024cXd()
	{
		List<UserSummary> list = new List<UserSummary>();
		foreach (UserSummary friend in m_friends)
		{
			if (!_0024WuB(friend))
			{
				list.Add(friend);
			}
		}
		return list;
	}

	public List<UserSummary> _0024CXd()
	{
		return m_blocks;
	}

	public List<UserSummary> _0024dXd()
	{
		return m_inviteds;
	}

	public void _0024DXd(UserSocialRelationInfo p1)
	{
		int flag = (int)p1.Flag;
		if ((flag & 1) != 0)
		{
			m_friends.Clear();
			foreach (UserSummary friend in p1.Friends)
			{
				m_friends.Add(friend);
			}
			_0024GjB(m_friends);
		}
		if ((flag & 2) != 0)
		{
			m_blocks.Clear();
			foreach (UserSummary block in p1.Blocks)
			{
				m_blocks.Add(block);
			}
			_0024GjB(m_blocks);
		}
		if ((flag & 4) == 0)
		{
			return;
		}
		m_inviteds.Clear();
		foreach (UserSummary invited in p1.Inviteds)
		{
			m_inviteds.Add(invited);
		}
		_0024GjB(m_inviteds);
	}

	public void _0024eXd(FriendSocialRelationFlag p1, bool p2, List<UserSummary> p3)
	{
		List<UserSummary> list = null;
		switch (p1)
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
		if (p2)
		{
			foreach (UserSummary v in p3)
			{
				if (list.Find((UserSummary userSummary2) => userSummary2.UserId == v.UserId) == null)
				{
					list.Add(v);
				}
			}
		}
		else
		{
			foreach (UserSummary v2 in p3)
			{
				UserSummary userSummary = list.Find((UserSummary userSummary2) => userSummary2.UserId == v2.UserId);
				if (userSummary != null)
				{
					list.Remove(userSummary);
					m_dcBase._0024PaE(userSummary.UserId);
				}
			}
		}
		if (p1 == FriendSocialRelationFlag.Friend)
		{
			_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")?._0024StD(new GameEventDefault(GameEventIdDefine.FriendChange, p2 ? 1 : 0, p3.Count));
		}
	}

	public List<UserSummary> _0024EXd()
	{
		return m_lastFindPlayersList;
	}

	public List<UserSummary> _0024fXd()
	{
		return m_lastRecommentPlayersList;
	}

	public void _0024FXd(List<UserSummary> p1)
	{
		m_lastFindPlayersList = p1;
	}

	public void _0024gXd(List<UserSummary> p1)
	{
		m_lastRecommentPlayersList = p1;
	}

	public override bool _0024GXd(string p1)
	{
		return m_friends.Exists((UserSummary userSummary) => userSummary.UserId == p1);
	}

	public bool _0024hXd(string p1)
	{
		return m_blocks.Exists((UserSummary userSummary) => userSummary.UserId == p1);
	}

	public void _0024HXd(Dictionary<BusinessCardDisPlayCharacterSite, int> p1)
	{
		m_dcBase._0024laE(p1);
		_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.BusinessCardSet));
	}

	public void _0024iXd(List<string> p1)
	{
		_0024YuB(p1);
	}

	public void _0024IXd(CoupletsScrollType p1, int p2, int p3)
	{
		_0024aUB(p1, p2, p3);
	}

	public void _0024jXd()
	{
		_0024AUB();
	}

	public void _0024JXd(string p1, int p2, int p3)
	{
		_0024bUB(p1, p2);
		_0024bVD(p3, 1);
	}

	public void _0024kXd(List<int> p1)
	{
		_0024BUB(p1);
	}

	public void _0024KXd(List<int> p1)
	{
		_0024BVD(p1);
	}

	public void _0024lXd()
	{
		m_compBattleBase._0024PKd();
	}

	public void _0024LXd()
	{
		m_compBattleBase._0024qKd();
	}

	public void _0024mXd(List<FriendAidCharSimpleInfo> p1)
	{
		m_cachedFriendAidList.Clear();
		m_cachedFriendAidList.AddRange(p1);
	}

	public List<FriendAidCharSimpleInfo> _0024MXd()
	{
		return m_cachedFriendAidList;
	}

	public void _0024nXd(string p1, CharInstanceInfo p2)
	{
		m_friendAidCacheInfo = new FriendAidCharacterCacheInfo
		{
			m_userId = p1,
			m_charInfo = p2
		};
	}

	public CharInstanceInfo _0024NXd(string p1, int p2)
	{
		if (m_friendAidCacheInfo == null || m_friendAidCacheInfo.m_charInfo == null || m_friendAidCacheInfo.m_charInfo.m_charId != p2)
		{
			return null;
		}
		return m_friendAidCacheInfo.m_charInfo;
	}

	public IStaticActor _0024oXd(string p1, int p2)
	{
		if (m_friendAidCacheInfo == null || m_friendAidCacheInfo.m_charInfo == null || m_friendAidCacheInfo.m_charInfo.m_charId != p2)
		{
			return null;
		}
		if (m_friendAidCacheInfo.m_actor == null)
		{
			m_friendAidCacheInfo.m_actor = StaticActor.Builder._0024yOB(m_friendAidCacheInfo.m_charInfo, null, StaticActorSourceFromType.FriendAid);
		}
		return m_friendAidCacheInfo.m_actor;
	}

	public long _0024OXd(long p1, bool p2)
	{
		long result = _0024aVD(p1);
		if (p2)
		{
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.FriendAidUseComplete));
		}
		return result;
	}

	public bool _0024pXd(out int p1)
	{
		p1 = 0;
		if (m_friends.Count == 0)
		{
			p1 = 4154;
			return false;
		}
		HashSet<string> hashSet = m_dcBase._0024LaE();
		foreach (UserSummary friend in m_friends)
		{
			if (_0024WuB(friend) && !hashSet.Contains(friend.UserId))
			{
				return true;
			}
		}
		p1 = 4153;
		return false;
	}

	public override void _0024PXd(int p1)
	{
		base._0024PXd(p1);
		m_dcBase._0024naE(_0024BXd());
	}

	public void _0024GjB(List<UserSummary> p1)
	{
		p1.Reverse();
		p1.Sort(new ListExtensions.ComparisonComparer<UserSummary>((UserSummary userSummary, UserSummary userSummary2) =>
		{
			if (userSummary.Online && !userSummary2.Online)
			{
				return -1;
			}
			return (!userSummary.Online && userSummary2.Online) ? 1 : 0;
		}));
	}
}
