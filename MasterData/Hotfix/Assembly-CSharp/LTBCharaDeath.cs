using System.Xml;

public class LTBCharaDeath : LevelTriggerBase
{
	public int numOfDeath;

	public StageSide TriggerStageSide = StageSide.Player1;

	public bool IsDefendMachine;

	public bool IsOnlyGun;

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", 6.ToString());
		string[] array = new string[7]
		{
			numOfDeath.ToString(),
			"|",
			null,
			null,
			null,
			null,
			null
		};
		int triggerStageSide = (int)TriggerStageSide;
		array[2] = triggerStageSide.ToString();
		array[3] = "|";
		array[4] = IsDefendMachine.ToString();
		array[5] = "|";
		array[6] = IsOnlyGun.ToString();
		JJFCCPGGFEN.SetAttribute("args", string.Concat(array));
		return true;
	}

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		numOfDeath = DMLAAAJAFLL.LDHGLMLKDFL;
		TriggerStageSide = DMLAAAJAFLL.OJKILEINDEM;
		IsDefendMachine = DMLAAAJAFLL.MBELIFBFGLK;
		IsOnlyGun = DMLAAAJAFLL.EFFPHBNLKPO;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 11.ToString());
		JJFCCPGGFEN.SetAttribute("num_of_death", numOfDeath.ToString());
		int triggerStageSide = (int)TriggerStageSide;
		JJFCCPGGFEN.SetAttribute("can_trigger_side", triggerStageSide.ToString());
		JJFCCPGGFEN.SetAttribute("is_defend_machine", IsDefendMachine.ToString());
		JJFCCPGGFEN.SetAttribute("is_only_gun", IsOnlyGun.ToString());
		return base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN, LIPMLLHIBKH: true);
	}
}
