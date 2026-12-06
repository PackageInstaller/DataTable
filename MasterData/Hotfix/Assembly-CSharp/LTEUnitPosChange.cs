using System.Collections.Generic;
using System.Xml;
using GF2.FixedMath;
using UnityEngine;

public class LTEUnitPosChange : LevelTriggerEventBase
{
	public enum BGCGFHEOJBB
	{
		Normal,
		Front,
		Back,
		Left,
		Right
	}

	public uint TransGridPoint;

	public StageSide TransStageSide;

	private Vector2[] FBLJOFJJDFE;

	private BoxCollider EFNHEIIICFF;

	public BGCGFHEOJBB m_FaceType;

	private AMOAOLHFPOP[] IALEPFBAIPI()
	{
		return LLDKCAAJPLP.JKMGHABEIIJ(FBLJOFJJDFE).ToArray();
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		if (int.Parse(JJFCCPGGFEN.GetAttribute("type")) != (int)GJPJBIGBCKM)
		{
			return;
		}
		TransGridPoint = uint.Parse(JJFCCPGGFEN.GetAttribute("TransGridPoint"));
		TransStageSide = (StageSide)BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "TransStageSide");
		m_FaceType = (BGCGFHEOJBB)BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "m_FaceType");
		XmlElement xmlElement = JJFCCPGGFEN.GetElementsByTagName("AreaPoints").get_ItemOf(0) as XmlElement;
		List<Vector2> list = new List<Vector2>();
		for (int i = 0; i < xmlElement.ChildNodes.Count; i++)
		{
			Vector2 vector = BKMHGHJGIKD.BKAKCOILECK(((XmlElement)xmlElement.ChildNodes.get_ItemOf(i)).GetAttribute("pos"));
			list.Add(new Vector2(vector.x, vector.y));
		}
		FBLJOFJJDFE = list.ToArray();
		float y = BKMHGHJGIKD.EJGKDHBPJHO(xmlElement, "angle");
		Transform transform = base.transform.Find("区域");
		if (transform != null)
		{
			EFNHEIIICFF = transform.GetComponent<BoxCollider>();
			if (EFNHEIIICFF != null && list.Count == 4)
			{
				float magnitude = (list.get_Item(3) - list.get_Item(0)).magnitude;
				float magnitude2 = (list.get_Item(1) - list.get_Item(0)).magnitude;
				Vector3 size = new Vector3(magnitude, 1f, magnitude2);
				Vector2 vector2 = (list.get_Item(0) + list.get_Item(1) + list.get_Item(2) + list.get_Item(3)) / 4f;
				EFNHEIIICFF.transform.position = new Vector3(vector2.x, 0.1f, vector2.y);
				EFNHEIIICFF.size = size;
			}
		}
		transform.Rotate(new Vector3(0f, y, 0f));
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	private string KNMDCDIPGLN()
	{
		AMOAOLHFPOP[] array = IALEPFBAIPI();
		if (array == null || array.Length == 0)
		{
			return "";
		}
		string text = string.Empty;
		List<uint> list = new List<uint>();
		for (int i = 0; i < array.Length; i++)
		{
			uint num = OEOECJDKKGM.OOMJHFMKNCA((ushort)Mathf.FloorToInt(fix64.EPKDOJLJKKD(OEOECJDKKGM.IBODMENCKFG, fix64.MEKONCAOKFG(array[i].HIBJHKBGELE.x)).AEGDKGKFIEC()), (ushort)Mathf.FloorToInt(fix64.EPKDOJLJKKD(OEOECJDKKGM.IBODMENCKFG, fix64.MEKONCAOKFG(array[i].HIBJHKBGELE.z)).AEGDKGKFIEC()));
			if (!list.Contains(num))
			{
				list.Add(num);
				text += num;
				if (i < array.Length - 1)
				{
					text += ",";
				}
			}
		}
		if (text.LastIndexOf(',') == text.Length - 1)
		{
			text = text.Remove(text.LastIndexOf(','));
		}
		return text;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 46.ToString());
		PLDPOFHAAMB.SetAttribute("TransGridPoint", TransGridPoint.ToString());
		XmlElement pLDPOFHAAMB = PLDPOFHAAMB;
		int transStageSide = (int)TransStageSide;
		pLDPOFHAAMB.SetAttribute("TransStageSide", transStageSide.ToString());
		XmlElement pLDPOFHAAMB2 = PLDPOFHAAMB;
		transStageSide = (int)m_FaceType;
		pLDPOFHAAMB2.SetAttribute("m_FaceType", transStageSide.ToString());
		FBLJOFJJDFE = EOOFPGNPJEF();
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("AreaPoints");
		for (int i = 0; i < FBLJOFJJDFE.Length; i++)
		{
			XmlElement xmlElement2 = JLAKIDBEJPC.CreateElement("Point");
			xmlElement2.SetAttribute("pos", FBLJOFJJDFE[i].ToString());
			xmlElement.AppendChild(xmlElement2);
		}
		Transform transform = base.transform.Find("区域");
		xmlElement.SetAttribute("angle", transform.rotation.eulerAngles.y.ToString());
		PLDPOFHAAMB.AppendChild(xmlElement);
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eUnitPosChange;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		int num = 38;
		string arg = $"{TransGridPoint};{(int)TransStageSide}";
		string arg2 = KNMDCDIPGLN();
		JJFCCPGGFEN.SetAttribute("func", num.ToString());
		JJFCCPGGFEN.SetAttribute("args", $"{arg};{arg2};{(int)m_FaceType}");
		return true;
	}
}
