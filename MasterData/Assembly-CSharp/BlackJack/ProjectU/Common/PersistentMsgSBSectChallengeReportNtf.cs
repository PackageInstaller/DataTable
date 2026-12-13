namespace BlackJack.ProjectU.Common;

public class PersistentMsgSBSectChallengeReportNtf : PersistentMsgBase
{
	public bool m_alreadySaved;

	public ulong m_reportId;

	public SBSectChallengeReportInfo m_report;

	public PersistentMsgSBSectChallengeReportNtf()
	{
		m_type = PersistentMsgType.SBSectChallengeReport;
	}
}
