using System.Xml;

public class LTBWeeklyPoint : LevelTriggerBase
{
	private const string MEINPFMIBHG = "TriggerRoot";

	public int CheckWeeklyPoint;

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", 27.ToString());
		string value = $"{CheckWeeklyPoint}";
		JJFCCPGGFEN.SetAttribute("args", value);
		return true;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 27.ToString());
		int checkWeeklyPoint = CheckWeeklyPoint;
		JJFCCPGGFEN.SetAttribute("weekly_point", checkWeeklyPoint.ToString());
		return base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN, LIPMLLHIBKH: true);
	}

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		CheckWeeklyPoint = DMLAAAJAFLL.LAAKMGKNHHM;
	}
}
