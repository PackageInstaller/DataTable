using System.Xml;
using UnityEngine;

public class LTBTurnCounter : LevelTriggerBase
{
	[SerializeField]
	public int triggerInterval = 1;

	public StageSide StageSide;

	public bool isSpecialTurn;

	public string specialTurns = string.Empty;

	public int triggerStartTurn;

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 7.ToString());
		JJFCCPGGFEN.SetAttribute("interval", triggerInterval.ToString());
		JJFCCPGGFEN.SetAttribute("count_stageside", StageSide.ToString());
		JJFCCPGGFEN.SetAttribute("is_special_turn", isSpecialTurn.ToString());
		JJFCCPGGFEN.SetAttribute("special_turns", specialTurns);
		JJFCCPGGFEN.SetAttribute("trigger_start_turn", triggerStartTurn.ToString());
		return base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN, LIPMLLHIBKH: true);
	}

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		triggerInterval = DMLAAAJAFLL.EGLGCNJGMCE;
		StageSide = DMLAAAJAFLL.IPOFHDBJHNK;
		isSpecialTurn = DMLAAAJAFLL.HCFEPBNMOIJ;
		specialTurns = DMLAAAJAFLL.MIMDKDEFFOL;
		triggerStartTurn = DMLAAAJAFLL.PMMIPGDKBMO;
	}

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", 8.ToString());
		int num = (isSpecialTurn ? 1 : 0);
		string value = $"{triggerInterval.ToString()};{StageSide.ToString()};{num.ToString()};{specialTurns};{triggerStartTurn}";
		JJFCCPGGFEN.SetAttribute("args", value);
		return true;
	}
}
