using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class LTELineGeneration : LevelTriggerEventBase
{
	public OPIEFKADGMI typeIndex;

	public List<Dictionary<uint, uint>> LinesGridIdsDic = new List<Dictionary<uint, uint>>();

	public List<Dictionary<uint, Vector2>> LinesAreas = new List<Dictionary<uint, Vector2>>();

	public List<bool> LinesIsEndOnlyEdge = new List<bool>();

	public string Color = "";

	public string[] LineStyleName = new string[2] { "虚线", "实线" };

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		int num = 51;
		uint num2 = (uint)typeIndex;
		string text = num2.ToString();
		JJFCCPGGFEN.SetAttribute("func", num.ToString());
		text = text + "|" + Color.ToString() + "|";
		int num3 = 0;
		foreach (Dictionary<uint, uint> item in LinesGridIdsDic)
		{
			text += $"{LinesIsEndOnlyEdge.get_Item(num3++)}:";
			for (int i = 0; i < item.Count; i++)
			{
				text += item.get_Item((uint)i);
				text += ",";
			}
			if (text.LastIndexOf(',') == text.Length - 1)
			{
				text = text.Remove(text.LastIndexOf(','));
			}
			text += ";";
		}
		if (text.LastIndexOf(';') == text.Length - 1)
		{
			text = text.Remove(text.LastIndexOf(';'));
		}
		JJFCCPGGFEN.SetAttribute("args", text);
		return true;
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eLineGeneration;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		typeIndex = (OPIEFKADGMI)int.Parse(JJFCCPGGFEN.GetAttribute("typeIndex"));
		DJIINDFFMLF = int.Parse(JJFCCPGGFEN.GetAttribute("event_side"));
		delayEnabled = bool.Parse(JJFCCPGGFEN.GetAttribute("delay_enabled"));
		sortPriority = int.Parse(JJFCCPGGFEN.GetAttribute("sort"));
		Color = JJFCCPGGFEN.GetAttribute("Color");
		LinesAreas.Clear();
		LinesGridIdsDic.Clear();
		LinesIsEndOnlyEdge.Clear();
		for (int i = 0; i < JJFCCPGGFEN.ChildNodes.Count; i++)
		{
			XmlElement xmlElement = (XmlElement)JJFCCPGGFEN.ChildNodes.get_ItemOf(i);
			GameObject gameObject = new GameObject("连线" + i);
			gameObject.transform.parent = transform;
			LinesAreas.Add(new Dictionary<uint, Vector2>());
			LinesGridIdsDic.Add(new Dictionary<uint, uint>());
			for (int j = 0; j < xmlElement.ChildNodes.Count; j++)
			{
				XmlElement xmlElement2 = (XmlElement)xmlElement.ChildNodes.get_ItemOf(j);
				Vector2 value = BKMHGHJGIKD.BKAKCOILECK(xmlElement2.GetAttribute("transform"));
				uint key = uint.Parse(xmlElement2.GetAttribute("index"));
				GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
				gameObject2.name = "区域" + key;
				gameObject2.transform.parent = gameObject.transform;
				gameObject2.GetComponent<MeshRenderer>().material = null;
				gameObject2.GetComponent<BoxCollider>().size = new Vector3(1f, gameObject2.GetComponent<BoxCollider>().size.y, 1f);
				gameObject2.transform.position = new Vector3(value.x, 0f, value.y);
				LinesAreas.get_Item(i).Add(key, value);
			}
		}
		string[] array = JJFCCPGGFEN.GetAttribute("args").Split(FOLNGIKNDAM.BBGAPLBKDPF);
		Color = array[1];
		if (array.Length >= 3 && !MFOJJCADFLK.FNGCCMMKDEK(array[2]))
		{
			string[] array2 = array[2].Split(FOLNGIKNDAM.BMJKGGMKMKC);
			for (int k = 0; k < array2.Length; k++)
			{
				string[] array3 = array2[k].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
				LinesIsEndOnlyEdge.Add(bool.Parse(array3[0]));
				string[] array4 = array3[1].Split(FOLNGIKNDAM.DLOCGCPIOLD);
				for (uint num = 0u; num < array4.Length; num++)
				{
					LinesGridIdsDic.get_Item(k).Add(num, uint.Parse(array4[num]));
				}
			}
		}
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 59.ToString());
		XmlElement pLDPOFHAAMB = PLDPOFHAAMB;
		uint num = (uint)typeIndex;
		pLDPOFHAAMB.SetAttribute("typeIndex", num.ToString());
		PLDPOFHAAMB.SetAttribute("Color", Color);
		for (int i = 0; i < LinesAreas.Count; i++)
		{
			XmlElement xmlElement = JLAKIDBEJPC.CreateElement($"Areas{i}");
			foreach (KeyValuePair<uint, Vector2> item in LinesAreas.get_Item(i))
			{
				XmlElement xmlElement2 = JLAKIDBEJPC.CreateElement("Area");
				xmlElement2.SetAttribute("index", item.Key.ToString());
				xmlElement2.SetAttribute("transform", item.Value.ToString());
				xmlElement.AppendChild(xmlElement2);
			}
			PLDPOFHAAMB.AppendChild(xmlElement);
		}
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}
}
