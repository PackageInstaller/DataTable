using System.Xml;
using UnityEngine;

public class LTBPlayerControl : LevelTriggerBase
{
	[SerializeField]
	public int triggerInterval = 1;

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		triggerInterval = DMLAAAJAFLL.EGLGCNJGMCE;
		bSetTriggerPhrase = true;
		sideOp[0] = true;
		sideOp[1] = false;
		sideOp[2] = false;
		sideOp[3] = false;
		triggerTimeToggleValue[0] = false;
		triggerTimeToggleValue[0] = false;
		triggerTimeToggleValue[0] = false;
		triggerTimeToggleValue[3] = true;
		triggerTimeToggleValue[0] = false;
	}

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", 15.ToString());
		string value = triggerInterval.ToString() ?? "";
		JJFCCPGGFEN.SetAttribute("args", value);
		return true;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 15.ToString());
		JJFCCPGGFEN.SetAttribute("interval", triggerInterval.ToString());
		return base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN, LIPMLLHIBKH: true);
	}
}
