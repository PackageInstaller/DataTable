using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CommentDataContainerBase : ICommentDataContainerBase
{
	protected CommentDataSectionBase m_dsBase;

	public virtual void _0024hXe(CommentDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public bool _0024gXe(DateTime p1)
	{
		return m_dsBase._0024jVc(p1);
	}

	public PlayerCharCommentEntry _0024GXe(int p1)
	{
		return m_dsBase._0024JVc(p1);
	}
}
