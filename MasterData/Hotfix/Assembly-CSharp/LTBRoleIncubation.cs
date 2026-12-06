using System.Xml;

public class LTBRoleIncubation : LevelTriggerBase
{
	public int IncubationTime;

	public uint IncubationId;

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", 23.ToString());
		JJFCCPGGFEN.SetAttribute("args", JGONLABMKHB());
		return true;
	}

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		IncubationTime = DMLAAAJAFLL.ICCNMHOKJHF;
		IncubationId = DMLAAAJAFLL.IILGABBOJIC;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 23.ToString());
		JJFCCPGGFEN.SetAttribute("incubation_time", IncubationTime.ToString());
		JJFCCPGGFEN.SetAttribute("incubation_id", IncubationId.ToString());
		return base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
	}

	private string JGONLABMKHB()
	{
		return IncubationTime + "|" + IncubationId + "|" + LLDKCAAJPLP.MGPPPEJGOOK(NABCKELIEKA());
	}
}
