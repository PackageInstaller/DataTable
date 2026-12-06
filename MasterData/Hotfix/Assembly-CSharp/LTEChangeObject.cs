using System;
using System.Collections.Generic;
using System.Xml;
using Battle.LevelTrigger;
using UnityEngine;

public class LTEChangeObject : LevelTriggerEventBase
{
	public FDJEJPIBMPE changeType;

	public GameObject myObj;

	public GameObject GLCAGCIDPKJ
	{
		get
		{
			return myObj;
		}
		set
		{
			myObj = value;
		}
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		if (int.Parse(JJFCCPGGFEN.GetAttribute("type")) == (int)GJPJBIGBCKM && JJFCCPGGFEN.HasAttribute("env_object_guid"))
		{
			changeType = (FDJEJPIBMPE)Enum.Parse(typeof(FDJEJPIBMPE), JJFCCPGGFEN.GetAttribute("changeType"));
			uint fODFCDFMHCG = uint.Parse(JJFCCPGGFEN.GetAttribute("env_object_guid"));
			myObj = DJKJKHJKCMF(fODFCDFMHCG);
			mEventData = new ABGBPOFKNJA();
			mEventData.GJPJBIGBCKM = FNPCDMBDLHL.eChangeobject;
			PNHMAIMCHNL(JJFCCPGGFEN);
		}
	}

	public uint CIKICFDIIFL(GameObject MOLHOKGFCDF)
	{
		if (MOLHOKGFCDF == null)
		{
			Debug.LogError("仅提示：事件 - " + gameObject.name + " 存在空配置!");
			return 0u;
		}
		LTEChangeObjectTag component = MOLHOKGFCDF.GetComponent<LTEChangeObjectTag>();
		if (component == null)
		{
			throw new ArgumentException("当前LTEChangeObject挂载的不是LTEChangeObjectTag");
		}
		return component.guid;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		if (myObj == null)
		{
			Debug.LogError("仅提示：事件 - " + gameObject.name + " 存在空配置!");
			return false;
		}
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 9.ToString());
		PLDPOFHAAMB.SetAttribute("changeType", changeType.ToString());
		PLDPOFHAAMB.SetAttribute("env_object_guid", CIKICFDIIFL(myObj).ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 8.ToString());
		JJFCCPGGFEN.SetAttribute("args", $"{CIKICFDIIFL(myObj)}:{(int)changeType}");
		return true;
	}

	public GameObject DJKJKHJKCMF(uint FODFCDFMHCG)
	{
		GameObject gameObject = GameObject.Find("_ObstacleRoot");
		List<LTEChangeObjectTag> list = global::CBJBMMNFNCJ<List<LTEChangeObjectTag>>.BPNNBLKPKGL();
		list.Clear();
		gameObject.GetComponentsInChildren(includeInactive: true, list);
		GameObject result = null;
		foreach (LTEChangeObjectTag item in list)
		{
			if (item.guid == FODFCDFMHCG)
			{
				result = item.gameObject;
			}
		}
		list.Clear();
		global::CBJBMMNFNCJ<List<LTEChangeObjectTag>>.ReleaseGlobal(list);
		return result;
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eChangeobject;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}
}
