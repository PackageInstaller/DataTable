using System.Xml;

public class LTBCampChangeCheck : LevelTriggerBase
{
	public bool bImmediateTriggerIfChange;

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", 24.ToString());
		JJFCCPGGFEN.SetAttribute("args", $"{bImmediateTriggerIfChange}|{LLDKCAAJPLP.MGPPPEJGOOK(NABCKELIEKA())}");
		return true;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 24.ToString());
		JJFCCPGGFEN.SetAttribute("bImmediateTriggerIfChange", bImmediateTriggerIfChange.ToString());
		return base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
	}

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		bImmediateTriggerIfChange = DMLAAAJAFLL.JMPKMBMOFFO;
	}
}
