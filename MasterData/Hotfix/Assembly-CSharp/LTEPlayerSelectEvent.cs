using System.Xml;
using UnityEngine;

public class LTEPlayerSelectEvent : LevelTriggerEventBase
{
	public int GunId;

	private const string MJMDLNCJLPO = "SpecifyGunId";

	private string LOGDKFALKIG => gameObject.name;

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 57.ToString());
		PLDPOFHAAMB.SetAttribute("SpecifyGunId", GunId.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		int.TryParse(JJFCCPGGFEN.GetAttribute("SpecifyGunId"), out GunId);
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		if (GunId == 0)
		{
			Debug.LogError(LOGDKFALKIG + "  GunId is 0");
		}
		JJFCCPGGFEN.SetAttribute("func", 49.ToString());
		JJFCCPGGFEN.SetAttribute("args", GunId.ToString());
		return true;
	}
}
