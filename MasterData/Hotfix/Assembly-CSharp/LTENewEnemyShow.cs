using System.Xml;

public class LTENewEnemyShow : LevelTriggerEventBase
{
	public int EnemyID;

	public double GridID;

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		if (int.Parse(JJFCCPGGFEN.GetAttribute("type")) == (int)GJPJBIGBCKM)
		{
			EnemyID = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "enemy_id");
			GridID = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "grid_id");
			PNHMAIMCHNL(JJFCCPGGFEN);
		}
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 32.ToString());
		PLDPOFHAAMB.SetAttribute("enemy_id", EnemyID.ToString());
		PLDPOFHAAMB.SetAttribute("grid_id", GridID.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 25.ToString());
		JJFCCPGGFEN.SetAttribute("args", EnemyID + "|" + GridID);
		return true;
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eNewEnemyShow;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}
}
