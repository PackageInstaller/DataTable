using System.Xml;
using GF2.Data;

public class LTEHighLightProperty : LevelTriggerEventBase
{
	public EnemyElement EnemyElement;

	public string Icon;

	public DevelopProperty Property1;

	public DevelopProperty Property2;

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 69.ToString());
		PLDPOFHAAMB.SetAttribute("enemy_id", (EnemyElement?.ID ?? 0).ToString());
		PLDPOFHAAMB.SetAttribute("icon", Icon ?? string.Empty);
		XmlElement pLDPOFHAAMB = PLDPOFHAAMB;
		int property = (int)Property1;
		pLDPOFHAAMB.SetAttribute("property_1", property.ToString());
		XmlElement pLDPOFHAAMB2 = PLDPOFHAAMB;
		property = (int)Property2;
		pLDPOFHAAMB2.SetAttribute("property_2", property.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		int mHNEDBJJAJC = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "enemy_id");
		EnemyElement = LLDKCAAJPLP.DDBGPFOCEPC(mHNEDBJJAJC);
		Icon = BKMHGHJGIKD.FEGBNMBHLLI(JJFCCPGGFEN, "icon");
		Property1 = (DevelopProperty)BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "property_1");
		Property2 = (DevelopProperty)BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "property_2");
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 66.ToString());
		string empty = string.Empty;
		string text = empty;
		object[] array = new object[4]
		{
			EnemyElement?.ID ?? 0,
			Icon ?? string.Empty,
			null,
			null
		};
		int property = (int)Property1;
		array[2] = property.ToString();
		property = (int)Property2;
		array[3] = property.ToString();
		empty = text + string.Format("{0}|{1}|{2}|{3}", array);
		JJFCCPGGFEN.SetAttribute("args", empty);
		return true;
	}
}
