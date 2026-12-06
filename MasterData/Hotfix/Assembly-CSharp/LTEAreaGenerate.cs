using System;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public abstract class LTEAreaGenerate : LevelTriggerEventBase
{
	public int triggerId;

	private const string BDNEECOALFG = "area_type_id";

	public int AreaTypeId = 1;

	public Dictionary<Vector2, Vector2> Areas = new Dictionary<Vector2, Vector2>();

	public List<uint> gridIds = new List<uint>();

	private Vector2 KFNCLFMPCCK;

	private BoxCollider CFMHMNOPCHH;

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = DENCEKLAGIP();
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	public abstract KLIANLLDGJL NAGDMGHIIDB();

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		int num = (int)NAGDMGHIIDB();
		string text = AreaTypeId.ToString();
		JJFCCPGGFEN.SetAttribute("func", num.ToString());
		text += "|";
		if (gridIds.Count == 0)
		{
			KDFOLHIEBKP();
		}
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

	public abstract FNPCDMBDLHL DENCEKLAGIP();

	public void KDFOLHIEBKP()
	{
		List<GameObject> list = new List<GameObject>();
		if (transform.childCount > 0)
		{
			for (int i = 0; i < transform.childCount; i++)
			{
				list.Add(transform.GetChild(i).gameObject);
			}
		}
		Areas.Clear();
		gridIds.Clear();
		for (int j = 0; j < list.Count; j++)
		{
			List<uint> list2 = new List<uint>();
			CFMHMNOPCHH = list.get_Item(j).GetComponent<BoxCollider>();
			KFNCLFMPCCK = new Vector2(list.get_Item(j).transform.position.x, list.get_Item(j).transform.position.z);
			List<Vector2> list3 = new List<Vector2>();
			float y = CFMHMNOPCHH.transform.rotation.eulerAngles.y;
			if (CFMHMNOPCHH != null)
			{
				list3.Add(KFNCLFMPCCK + BKMHGHJGIKD.DCLAJKEOCMC(new Vector2(-1f * CFMHMNOPCHH.size.x / 2f, -1f * CFMHMNOPCHH.size.z / 2f), y));
				list3.Add(KFNCLFMPCCK + BKMHGHJGIKD.DCLAJKEOCMC(new Vector2(-1f * CFMHMNOPCHH.size.x / 2f, CFMHMNOPCHH.size.z / 2f), y));
				list3.Add(KFNCLFMPCCK + BKMHGHJGIKD.DCLAJKEOCMC(new Vector2(CFMHMNOPCHH.size.x / 2f, CFMHMNOPCHH.size.z / 2f), y));
				list3.Add(KFNCLFMPCCK + BKMHGHJGIKD.DCLAJKEOCMC(new Vector2(CFMHMNOPCHH.size.x / 2f, -1f * CFMHMNOPCHH.size.z / 2f), y));
			}
			if (!(list3.get_Item(2).x - list3.get_Item(0).x >= 1.79f) || !(list3.get_Item(2).y - list3.get_Item(0).y >= 1.79f))
			{
				continue;
			}
			int num = (int)((list3.get_Item(2).x - list3.get_Item(0).x) / 1.79f);
			int num2 = (int)((list3.get_Item(2).y - list3.get_Item(0).y) / 1.79f);
			for (int k = 1; k <= num; k++)
			{
				for (int l = 1; l <= num2; l++)
				{
					Vector2 vector = new Vector2((float)Math.Round((list3.get_Item(0).x + 0.9f + 1.8f * (float)(k - 1)) * 10f) / 10f, (float)Math.Round((list3.get_Item(0).y + 0.9f + 1.8f * (float)(l - 1)) * 10f) / 10f);
					Vector3 vector2 = LAPHFPGPNCG.ECKIIOJOJLF(new Vector3(vector.x, 0f, vector.y));
					ushort fABHKIENPEK = (ushort)vector2.x;
					ushort lMBGELDDLDF = (ushort)vector2.z;
					uint item = OEOECJDKKGM.OOMJHFMKNCA(fABHKIENPEK, lMBGELDDLDF);
					if (!Areas.ContainsKey(KFNCLFMPCCK))
					{
						Areas.Add(KFNCLFMPCCK, new Vector2(CFMHMNOPCHH.size.x, CFMHMNOPCHH.size.z));
					}
					list2.Add(item);
					gridIds.Add(item);
				}
			}
		}
	}

	public abstract int EAGJKDBGCLL();

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		triggerId = IHCHOJFOAAJ;
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", ((int)DENCEKLAGIP()).ToString());
		PLDPOFHAAMB.SetAttribute("area_type_id", EAGJKDBGCLL().ToString());
		foreach (KeyValuePair<Vector2, Vector2> area in Areas)
		{
			XmlElement xmlElement = JLAKIDBEJPC.CreateElement("Area");
			xmlElement.SetAttribute("transform", area.Key.ToString());
			xmlElement.SetAttribute("size", area.Value.ToString());
			PLDPOFHAAMB.AppendChild(xmlElement);
		}
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		AreaTypeId = int.Parse(JJFCCPGGFEN.GetAttribute("area_type_id"));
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
}
