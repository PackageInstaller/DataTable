using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CommentDataSectionBase : DataSection
{
	protected DateTime m_bannedTime = DateTime.MinValue;

	protected readonly Dictionary<int, PlayerCharCommentEntry> m_commentEntries = new Dictionary<int, PlayerCharCommentEntry>();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_Comment;
	}

	public bool _0024jVc(DateTime p1)
	{
		if (m_bannedTime != DateTime.MinValue)
		{
			return m_bannedTime >= p1;
		}
		return false;
	}

	public PlayerCharCommentEntry _0024JVc(int p1)
	{
		m_commentEntries.TryGetValue(p1, out var value);
		return value;
	}
}
