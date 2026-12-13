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

	private IGamePlayerCompBasicCtx _0024gbb;

	private readonly Dictionary<int, CachedCharComment> _0024Gbb = new Dictionary<int, CachedCharComment>();

	private readonly Dictionary<int, CachedCharComment> _0024hbb = new Dictionary<int, CachedCharComment>();

	private const float _0024Hbb = 15f;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024gbb = m_compBasicCtxBase as IGamePlayerCompBasicCtx;
		return true;
	}

	public List<CharCommentEntry> _0024DQd(int _1, CommentType _1)
	{
		CachedCharComment value;
		switch (_1)
		{
		case CommentType.HotComment:
			_0024Gbb.TryGetValue(_1, out value);
			break;
		case CommentType.LastestComment:
			_0024hbb.TryGetValue(_1, out value);
			break;
		default:
			value = null;
			break;
		}
		if (value == null)
		{
			return null;
		}
		if (value.m_outTime < _0024gbb._0024Jpd())
		{
			switch (_1)
			{
			case CommentType.HotComment:
				_0024Gbb.Remove(_1);
				break;
			case CommentType.LastestComment:
				_0024hbb.Remove(_1);
				break;
			}
			return null;
		}
		return value.m_commentEntries;
	}

	public void _0024eQd(int _1, CommentType _1, List<CharCommentEntry> _1)
	{
		CachedCharComment value = new CachedCharComment
		{
			m_outTime = _0024gbb._0024Jpd().AddSeconds(15.0),
			m_commentEntries = _1
		};
		switch (_1)
		{
		case CommentType.HotComment:
			_0024Gbb.set_Item(_1, value);
			break;
		case CommentType.LastestComment:
			_0024hbb.set_Item(_1, value);
			break;
		}
	}
}
