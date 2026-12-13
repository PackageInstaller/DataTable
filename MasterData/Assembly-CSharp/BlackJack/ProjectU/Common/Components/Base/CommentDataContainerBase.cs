using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CommentDataContainerBase : ICommentDataContainerBase
{
	protected CommentDataSectionBase m_dsBase;

	public virtual void _0024yPe(CommentDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public bool _0024xPe(DateTime _1)
	{
		return m_dsBase._0024tqc(_1);
	}

	public PlayerCharCommentEntry _0024XPe(int _1)
	{
		return m_dsBase._0024Tqc(_1);
	}
}
