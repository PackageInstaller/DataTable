using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class LTEPollution : LevelTriggerEventBase
{
	public Vector2[] mAreaPoints2D;

	public bool mIsCreate = true;

	public int mSkillId;

	public int mPollutionId;

	private BoxCollider EFNHEIIICFF;

	private List<GameObject> MMGDLEAOPGE = new List<GameObject>();

	private uint[] KGGNBLJIOMP;

	private string BHFECJKIBAL
	{
		get
		{
			string text = string.Empty;
			List<uint> list = LLDKCAAJPLP.GPDHHEIFGED(mAreaPoints2D);
			if (list.Count >= 1)
			{
				text += list.get_Item(0);
			}
			for (int i = 1; i < list.Count; i++)
			{
				text = text + "," + list.get_Item(i);
			}
			return text;
		}
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 18.ToString());
		PLDPOFHAAMB.SetAttribute("is_create", mIsCreate.ToString());
		PLDPOFHAAMB.SetAttribute("skill_id", mSkillId.ToString());
		PLDPOFHAAMB.SetAttribute("contamination_id", mPollutionId.ToString());
		mAreaPoints2D = EOOFPGNPJEF();
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("AreaPoints");
		for (int i = 0; i < mAreaPoints2D.Length; i++)
		{
			XmlElement xmlElement2 = JLAKIDBEJPC.CreateElement("Point");
			xmlElement2.SetAttribute("pos", mAreaPoints2D[i].ToString());
			xmlElement.AppendChild(xmlElement2);
		}
		Transform transform = base.transform.Find("区域");
		xmlElement.SetAttribute("angle", transform.rotation.eulerAngles.y.ToString());
		PLDPOFHAAMB.AppendChild(xmlElement);
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.ePollution;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		if (int.Parse(JJFCCPGGFEN.GetAttribute("type")) != (int)GJPJBIGBCKM)
		{
			return;
		}
		XmlElement xmlElement = JJFCCPGGFEN.GetElementsByTagName("AreaPoints").get_ItemOf(0) as XmlElement;
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < xmlElement.ChildNodes.Count; i++)
		{
			Vector2 vector = BKMHGHJGIKD.BKAKCOILECK(((XmlElement)xmlElement.ChildNodes.get_ItemOf(i)).GetAttribute("pos"));
			list.Add(new Vector3(vector.x, 0.1f, vector.y));
		}
		List<Vector2> list2 = new List<Vector2>();
		for (int j = 0; j < list.Count; j++)
		{
			Vector3 vector2 = list.get_Item(j);
			list2.Add(new Vector2(vector2.x, vector2.z));
		}
		mAreaPoints2D = list2.ToArray();
		Transform transform = base.transform.Find("区域");
		if (transform != null)
		{
			EFNHEIIICFF = transform.GetComponent<BoxCollider>();
			if (EFNHEIIICFF != null && list2.Count == 4)
			{
				float magnitude = (list2.get_Item(3) - list2.get_Item(0)).magnitude;
				float magnitude2 = (list2.get_Item(1) - list2.get_Item(0)).magnitude;
				Vector3 size = new Vector3(magnitude, 1f, magnitude2);
				Vector2 vector3 = (list2.get_Item(0) + list2.get_Item(1) + list2.get_Item(2) + list2.get_Item(3)) / 4f;
				EFNHEIIICFF.transform.position = new Vector3(vector3.x, 0.1f, vector3.y);
				EFNHEIIICFF.size = size;
			}
		}
		mIsCreate = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "is_create");
		mSkillId = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "skill_id");
		mPollutionId = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "contamination_id");
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	private void NMFPABAAILM()
	{
		for (int i = 0; i < MMGDLEAOPGE.Count; i++)
		{
			if (MMGDLEAOPGE != null)
			{
				Object.Destroy(MMGDLEAOPGE.get_Item(i));
			}
		}
		MMGDLEAOPGE.Clear();
	}

	public void HIEILENNFIN()
	{
		if (KGGNBLJIOMP != null)
		{
			for (int i = 0; i < KGGNBLJIOMP.Length; i++)
			{
			}
		}
		NMFPABAAILM();
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", (mIsCreate ? 10 : 11).ToString());
		string text = mPollutionId.ToString();
		if (mIsCreate)
		{
			text = text + ":" + mSkillId + ":" + BHFECJKIBAL;
		}
		JJFCCPGGFEN.SetAttribute("args", text);
		return true;
	}
}
