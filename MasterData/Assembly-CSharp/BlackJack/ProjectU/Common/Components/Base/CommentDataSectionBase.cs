using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CommentDataSectionBase : DataSection
{
	protected DateTime m_bannedTime = DateTime.MinValue;

	protected readonly Dictionary<int, PlayerCharCommentEntry> m_commentEntries = new Dictionary<int, PlayerCharCommentEntry>();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_Comment;
	}

	public bool _0024tqc(DateTime _1)
	{
		if (m_bannedTime != DateTime.MinValue)
		{
			return m_bannedTime >= _1;
		}
		return false;
	}

	public PlayerCharCommentEntry _0024Tqc(int _1)
	{
		m_commentEntries.TryGetValue(_1, out var value);
		return value;
	}
}
