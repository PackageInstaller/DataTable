using System.Xml;

public class LTBStrongholdClear : LevelTriggerBase
{
	public StageSide CollectStageSide = StageSide.Player1;

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 5.ToString());
		int collectStageSide = (int)CollectStageSide;
		JJFCCPGGFEN.SetAttribute("collect_side", collectStageSide.ToString());
		return base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN, LIPMLLHIBKH: true);
	}

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", 12.ToString());
		int collectStageSide = (int)CollectStageSide;
		JJFCCPGGFEN.SetAttribute("args", collectStageSide.ToString());
		return true;
	}

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		CollectStageSide = DMLAAAJAFLL.OJKILEINDEM;
	}
}
