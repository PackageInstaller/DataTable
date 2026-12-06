using System.Xml;
using UnityEngine;

public class LTBStrongholdChange : LevelTriggerBase
{
	private const string MEINPFMIBHG = "TriggerRoot";

	public StageSide InitStageSide = StageSide.Player1;

	public StageSide TriggerStageSide = StageSide.Player1;

	[SerializeField]
	public LevelTriggerBase[] triggers = new LevelTriggerBase[0];

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		InitStageSide = DMLAAAJAFLL.FMLHIKAOMDI;
		TriggerStageSide = DMLAAAJAFLL.OFFKCMBFMMO;
		triggers = new LevelTriggerBase[DMLAAAJAFLL.CPJOGACFCMF.Count];
		for (int i = 0; i < DMLAAAJAFLL.CPJOGACFCMF.Count; i++)
		{
			triggers[i] = CGDBLOLLAIM(DMLAAAJAFLL.CPJOGACFCMF.get_Item(i));
		}
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 26.ToString());
		int initStageSide = (int)InitStageSide;
		JJFCCPGGFEN.SetAttribute("init_Side", initStageSide.ToString());
		initStageSide = (int)TriggerStageSide;
		JJFCCPGGFEN.SetAttribute("trigger_Side", initStageSide.ToString());
		string text = "";
		for (int i = 0; i < triggers.Length; i++)
		{
			text = ((i != 0) ? (text + $",{triggers[i].mTriggerData.AACBFHMKGLK}") : (text + $"{triggers[i].mTriggerData.AACBFHMKGLK}"));
		}
		JJFCCPGGFEN.SetAttribute("stronghold_triggers", text);
		return base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN, LIPMLLHIBKH: true);
	}

	private LevelTriggerBase CGDBLOLLAIM(int IHCHOJFOAAJ)
	{
		GameObject gameObject = GameObject.Find("TriggerRoot");
		if (gameObject != null)
		{
			LevelTriggerBase[] componentsInChildren = gameObject.GetComponentsInChildren<LevelTriggerBase>();
			foreach (LevelTriggerBase levelTriggerBase in componentsInChildren)
			{
				if (levelTriggerBase.mTriggerData.AACBFHMKGLK == IHCHOJFOAAJ)
				{
					return levelTriggerBase;
				}
			}
		}
		return null;
	}

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", 26.ToString());
		string text = $"{(int)InitStageSide}|{(int)TriggerStageSide}";
		if (triggers.Length != 0)
		{
			text += "|";
			for (int i = 0; i < triggers.Length; i++)
			{
				text = ((i != 0) ? (text + $",{triggers[i].mTriggerData.AACBFHMKGLK}") : (text + $"{triggers[i].mTriggerData.AACBFHMKGLK}"));
			}
		}
		JJFCCPGGFEN.SetAttribute("args", text);
		return true;
	}
}
