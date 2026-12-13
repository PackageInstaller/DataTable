using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class TeamQuitVoteInfo
{
	public bool m_isConfirmQuit;

	public uint m_voteStartDuration;

	public List<KeyValuePair<ControllerId, TeamVoteStatus>> m_voteResults = new List<KeyValuePair<ControllerId, TeamVoteStatus>>();

	public bool _0024sBb(ControllerId _1)
	{
		foreach (KeyValuePair<ControllerId, TeamVoteStatus> voteResult in m_voteResults)
		{
			if (voteResult.Key == _1)
			{
				return true;
			}
		}
		return false;
	}

	public void _0024SBb(ControllerId _1, TeamVoteStatus _1)
	{
		m_voteResults.Add(new KeyValuePair<ControllerId, TeamVoteStatus>(_1, _1));
	}
}
