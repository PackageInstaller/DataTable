using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CommentDataContainerBase : ICommentDataContainerBase
{
	protected CommentDataSectionBase m_dsBase;

	public virtual void _0024swe(CommentDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public bool _0024rwe(DateTime _1)
	{
		return m_dsBase._0024oUc(_1);
	}

	public PlayerCharCommentEntry _0024Rwe(int _1)
	{
		return m_dsBase._0024OUc(_1);
	}
}
