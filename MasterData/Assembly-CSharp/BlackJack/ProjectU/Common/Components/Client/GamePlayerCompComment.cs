using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompComment(IGamePlayerCompOwner _1) : GamePlayerCompCommentBase(_1), IGamePlayerCompComment, IGamePlayerCompCommentBase, IGamePlayerComp, IGamePlayerCommentBase, IGamePlayerComment
{
	private class CachedCharComment
	{
		public DateTime m_outTime;

		public List<CharCommentEntry> m_commentEntries;
	}

	private IGamePlayerCompBasicCtx _0024Bdb;

	private readonly Dictionary<int, CachedCharComment> _0024cdb = new Dictionary<int, CachedCharComment>();

	private readonly Dictionary<int, CachedCharComment> _0024Cdb = new Dictionary<int, CachedCharComment>();

	private const float _0024ddb = 15f;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Bdb = m_compBasicCtxBase as IGamePlayerCompBasicCtx;
		return true;
	}

	public List<CharCommentEntry> _0024Hvd(int _1, CommentType _1)
	{
		CachedCharComment value;
		switch (_1)
		{
		case CommentType.HotComment:
			_0024cdb.TryGetValue(_1, out value);
			break;
		case CommentType.LastestComment:
			_0024Cdb.TryGetValue(_1, out value);
			break;
		default:
			value = null;
			break;
		}
		if (value == null)
		{
			return null;
		}
		if (value.m_outTime < _0024Bdb._0024NTd())
		{
			switch (_1)
			{
			case CommentType.HotComment:
				_0024cdb.Remove(_1);
				break;
			case CommentType.LastestComment:
				_0024Cdb.Remove(_1);
				break;
			}
			return null;
		}
		return value.m_commentEntries;
	}

	public void _0024ivd(int _1, CommentType _1, List<CharCommentEntry> _1)
	{
		CachedCharComment value = new CachedCharComment
		{
			m_outTime = _0024Bdb._0024NTd().AddSeconds(15.0),
			m_commentEntries = _1
		};
		switch (_1)
		{
		case CommentType.HotComment:
			_0024cdb.set_Item(_1, value);
			break;
		case CommentType.LastestComment:
			_0024Cdb.set_Item(_1, value);
			break;
		}
	}
}
