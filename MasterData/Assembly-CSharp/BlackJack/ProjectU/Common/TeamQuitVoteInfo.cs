using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class TeamQuitVoteInfo
{
	public bool m_isConfirmQuit;

	public uint m_voteStartDuration;

	public List<KeyValuePair<ControllerId, TeamVoteStatus>> m_voteResults = new List<KeyValuePair<ControllerId, TeamVoteStatus>>();

	public bool _0024xcb(ControllerId p1)
	{
		foreach (KeyValuePair<ControllerId, TeamVoteStatus> voteResult in m_voteResults)
		{
			if (voteResult.Key == p1)
			{
				return true;
			}
		}
		return false;
	}

	public void _0024Xcb(ControllerId p1, TeamVoteStatus p2)
	{
		m_voteResults.Add(new KeyValuePair<ControllerId, TeamVoteStatus>(p1, p2));
	}
}
