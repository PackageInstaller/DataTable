using System.Xml;
using UnityEngine;

public class LTESpawnFriend : LevelTriggerEventBase, INOIBBANPPM
{
	public uint gridId;

	public Vector3 vRotation;

	public GameObject arrowObj;

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		if (int.Parse(JJFCCPGGFEN.GetAttribute("type")) == (int)GJPJBIGBCKM)
		{
			idInTeam = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "id_in_team");
			gridId = BKMHGHJGIKD.ANLAFJGPLMP(JJFCCPGGFEN, "grid_id");
			vRotation = Vector3.zero;
			if (JJFCCPGGFEN.HasAttribute("rotation"))
			{
				vRotation = BKMHGHJGIKD.KICGFNFLBHF(JJFCCPGGFEN.GetAttribute("rotation"));
			}
			mEventData = new ABGBPOFKNJA();
			mEventData.GJPJBIGBCKM = FNPCDMBDLHL.eFriendSpawn;
			if (arrowObj == null && !Application.isPlaying)
			{
				arrowObj = Object.Instantiate(Resources.Load("InnerRes/EditorRes/EnemyEditor/Armstrong/Arrow2") as GameObject);
				arrowObj.transform.parent = gameObject.transform;
				arrowObj.transform.position = LevelEditTool.Instance.LMIIDBEPPIF.EFNOKNLJFLE(gridId).DNDDFBCEICN;
				arrowObj.transform.eulerAngles = vRotation + new Vector3(0f, -90f, 0f);
			}
			PNHMAIMCHNL(JJFCCPGGFEN);
		}
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 5.ToString());
		PLDPOFHAAMB.SetAttribute("id_in_team", idInTeam.ToString());
		PLDPOFHAAMB.SetAttribute("grid_id", gridId.ToString());
		PLDPOFHAAMB.SetAttribute("rotation", vRotation.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public void EIMFINJFFBG(Vector3 LLKOLAIIBDB)
	{
		if (arrowObj != null && gridId != 0)
		{
			if (gridId != 0)
			{
				arrowObj.gameObject.SetActive(value: true);
				arrowObj.transform.parent = gameObject.transform;
				arrowObj.transform.position = LevelEditTool.Instance.LMIIDBEPPIF.EFNOKNLJFLE(gridId).DNDDFBCEICN;
				arrowObj.transform.eulerAngles = LLKOLAIIBDB;
			}
			else
			{
				arrowObj.gameObject.SetActive(value: false);
			}
		}
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eFriendSpawn;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	public void JGFMPCCCNGP()
	{
		if (arrowObj != null)
		{
			if (gridId != 0)
			{
				arrowObj.gameObject.SetActive(value: true);
				arrowObj.transform.parent = gameObject.transform;
				arrowObj.transform.position = LevelEditTool.Instance.LMIIDBEPPIF.EFNOKNLJFLE(gridId).DNDDFBCEICN;
			}
			else
			{
				arrowObj.gameObject.SetActive(value: false);
			}
		}
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 2.ToString());
		string value = idInTeam.ToString() + ":" + gridId + ":" + vRotation.ToString();
		JJFCCPGGFEN.SetAttribute("args", value);
		return true;
	}

	public void ALPGPMGMIMO(uint OGCDMPENHOI)
	{
		gridId = OGCDMPENHOI;
		JGFMPCCCNGP();
	}

	public void AJDJGIBPJBJ()
	{
		if (arrowObj == null && !Application.isPlaying)
		{
			arrowObj = Object.Instantiate(Resources.Load("InnerRes/EditorRes/EnemyEditor/Armstrong/Arrow2") as GameObject);
			arrowObj.transform.parent = gameObject.transform;
			arrowObj.transform.eulerAngles = Vector3.zero;
		}
	}
}
