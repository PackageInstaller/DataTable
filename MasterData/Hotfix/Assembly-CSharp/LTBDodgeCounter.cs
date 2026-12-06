using System.Xml;

public class LTBDodgeCounter : LevelTriggerBase
{
	public StageSide TriggerStageSide = StageSide.Player1;

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", 18.ToString());
		int triggerStageSide = (int)TriggerStageSide;
		JJFCCPGGFEN.SetAttribute("args", triggerStageSide.ToString());
		return true;
	}

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		TriggerStageSide = DMLAAAJAFLL.OJKILEINDEM;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 18.ToString());
		int triggerStageSide = (int)TriggerStageSide;
		JJFCCPGGFEN.SetAttribute("can_trigger_side", triggerStageSide.ToString());
		return base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN, LIPMLLHIBKH: true);
	}
}
