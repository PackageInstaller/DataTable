using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class LTEGridGeneration : LevelTriggerEventBase
{
	public int typeIndexId = 1;

	public Dictionary<Vector2, Vector2> Areas = new Dictionary<Vector2, Vector2>();

	public List<uint> gridIds = new List<uint>();

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		int num = 30;
		string text = typeIndexId.ToString();
		JJFCCPGGFEN.SetAttribute("func", num.ToString());
		text = text + "|" + DJIINDFFMLF + "|";
		for (int i = 0; i < gridIds.Count; i++)
		{
			text += gridIds.get_Item(i);
			text += ",";
		}
		if (text.LastIndexOf(',') == text.Length - 1)
		{
			text = text.Remove(text.LastIndexOf(','));
		}
		JJFCCPGGFEN.SetAttribute("args", text);
		return true;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		typeIndexId = int.Parse(JJFCCPGGFEN.GetAttribute("typeIndexId"));
		DJIINDFFMLF = int.Parse(JJFCCPGGFEN.GetAttribute("event_side"));
		delayEnabled = bool.Parse(JJFCCPGGFEN.GetAttribute("delay_enabled"));
		sortPriority = int.Parse(JJFCCPGGFEN.GetAttribute("sort"));
		for (int i = 0; i < JJFCCPGGFEN.ChildNodes.Count; i++)
		{
			XmlElement xmlElement = (XmlElement)JJFCCPGGFEN.ChildNodes.get_ItemOf(i);
			Vector2 key = BKMHGHJGIKD.BKAKCOILECK(xmlElement.GetAttribute("transform"));
			Vector2 value = BKMHGHJGIKD.BKAKCOILECK(xmlElement.GetAttribute("size"));
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			gameObject.name = "区域" + i;
			gameObject.transform.parent = transform;
			gameObject.GetComponent<MeshRenderer>().material = null;
			gameObject.GetComponent<BoxCollider>().size = new Vector3(value.x, gameObject.GetComponent<BoxCollider>().size.y, value.y);
			gameObject.transform.position = new Vector3(key.x, 0f, key.y);
			Areas.Add(key, value);
		}
		string attribute = JJFCCPGGFEN.GetAttribute("args");
		string text = "";
		string[] array = attribute.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		if (array.Length >= 3)
		{
			string text2 = array[2];
			for (int j = 0; j < text2.Length; j++)
			{
				if (text2.get_Chars(j) == ',')
				{
					gridIds.Add(uint.Parse(text));
					text = "";
					continue;
				}
				if (j == text2.Length - 1)
				{
					text += text2.get_Chars(j);
					gridIds.Add(uint.Parse(text));
				}
				text += text2.get_Chars(j);
			}
		}
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eGirdGeneration;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 37.ToString());
		PLDPOFHAAMB.SetAttribute("typeIndexId", typeIndexId.ToString());
		foreach (KeyValuePair<Vector2, Vector2> area in Areas)
		{
			XmlElement xmlElement = JLAKIDBEJPC.CreateElement("Area");
			xmlElement.SetAttribute("transform", area.Key.ToString());
			xmlElement.SetAttribute("size", area.Value.ToString());
			PLDPOFHAAMB.AppendChild(xmlElement);
		}
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}
}
