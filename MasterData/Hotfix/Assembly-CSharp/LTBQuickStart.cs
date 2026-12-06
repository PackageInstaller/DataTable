using System.Xml;

public class LTBQuickStart : LevelTriggerBase
{
	public bool bTriggerOnStart = true;

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 3.ToString());
		JJFCCPGGFEN.SetAttribute("trigger_on_start", bTriggerOnStart.ToString());
		return base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN, LIPMLLHIBKH: true);
	}

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		bTriggerOnStart = DMLAAAJAFLL.BEKEEFBPBDO;
	}

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", 0.ToString());
		JJFCCPGGFEN.SetAttribute("args", "");
		return true;
	}
}
