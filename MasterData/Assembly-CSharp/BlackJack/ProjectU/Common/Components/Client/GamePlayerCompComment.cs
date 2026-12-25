using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompComment(IGamePlayerCompOwner p1) : GamePlayerCompCommentBase(p1), IGamePlayerCompComment, IGamePlayerCompCommentBase, IGamePlayerComp, IGamePlayerCommentBase, IGamePlayerComment
{
	private class CachedCharComment
	{
		public DateTime m_outTime;

		public List<CharCommentEntry> m_commentEntries;
	}

	private IGamePlayerCompBasicCtx _0024zdb;

	private readonly Dictionary<int, CachedCharComment> _0024Zdb = new Dictionary<int, CachedCharComment>();

	private readonly Dictionary<int, CachedCharComment> _0024aDb = new Dictionary<int, CachedCharComment>();

	private const float _0024ADb = 15f;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024zdb = m_compBasicCtxBase as IGamePlayerCompBasicCtx;
		return true;
	}

	public List<CharCommentEntry> _0024Jwd(int p1, CommentType p2)
	{
		CachedCharComment value;
		switch (p2)
		{
		case CommentType.HotComment:
			_0024Zdb.TryGetValue(p1, out value);
			break;
		case CommentType.LastestComment:
			_0024aDb.TryGetValue(p1, out value);
			break;
		default:
			value = null;
			break;
		}
		if (value == null)
		{
			return null;
		}
		if (value.m_outTime < _0024zdb._0024PUd())
		{
			switch (p2)
			{
			case CommentType.HotComment:
				_0024Zdb.Remove(p1);
				break;
			case CommentType.LastestComment:
				_0024aDb.Remove(p1);
				break;
			}
			return null;
		}
		return value.m_commentEntries;
	}

	public void _0024kwd(int p1, CommentType p2, List<CharCommentEntry> p3)
	{
		CachedCharComment value = new CachedCharComment
		{
			m_outTime = _0024zdb._0024PUd().AddSeconds(15.0),
			m_commentEntries = p3
		};
		switch (p2)
		{
		case CommentType.HotComment:
			_0024Zdb.set_Item(p1, value);
			break;
		case CommentType.LastestComment:
			_0024aDb.set_Item(p1, value);
			break;
		}
	}
}
