using System.Xml;
using UnityEngine;

public class LTESpawnWarningStop : LevelTriggerEventBase
{
	private const string DIFIAANBDMI = "SpawnWarningEnemyGroupID";

	private const string MEINPFMIBHG = "TriggerRoot";

	public LTESpawnWarning SpawnWarningEvent;

	private LTESpawnWarning LJMAHMHFHMI(int IHCHOJFOAAJ)
	{
		GameObject gameObject = GameObject.Find("TriggerRoot");
		if (gameObject != null)
		{
			LTESpawnWarning[] componentsInChildren = gameObject.GetComponentsInChildren<LTESpawnWarning>();
			foreach (LTESpawnWarning lTESpawnWarning in componentsInChildren)
			{
				if (lTESpawnWarning.roleObjs.Length != 0 && lTESpawnWarning.roleObjs[0] != null && lTESpawnWarning.roleObjs[0].GetComponent<EnemyGroup>() != null && (int)(LLDKCAAJPLP.OPALACLJDIA * 1000) + lTESpawnWarning.roleObjs[0].GetComponent<EnemyGroup>().GroupID == IHCHOJFOAAJ)
				{
					return lTESpawnWarning;
				}
			}
		}
		return null;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 52.ToString());
		if (SpawnWarningEvent != null)
		{
			if (SpawnWarningEvent.roleObjs.Length != 0 && SpawnWarningEvent.roleObjs[0] != null)
			{
				int num = (int)(LLDKCAAJPLP.OPALACLJDIA * 1000) + SpawnWarningEvent.roleObjs[0].GetComponent<EnemyGroup>().GroupID;
				PLDPOFHAAMB.SetAttribute("SpawnWarningEnemyGroupID", num.ToString());
			}
			else
			{
				Debug.LogError("暂停刷怪预警事件 : 选择的刷怪警告事件无怪物组");
			}
		}
		else
		{
			Debug.LogError("暂停刷怪预警事件 : 未选择目标刷怪警告事件");
		}
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 44.ToString());
		if (SpawnWarningEvent.roleObjs.Length != 0 && SpawnWarningEvent.roleObjs[0] != null)
		{
			JJFCCPGGFEN.SetAttribute("args", ((int)(LLDKCAAJPLP.OPALACLJDIA * 1000) + SpawnWarningEvent.roleObjs[0].GetComponent<EnemyGroup>().GroupID).ToString());
		}
		else
		{
			Debug.LogError("暂停刷怪预警事件 : 选择的刷怪警告事件无怪物组");
		}
		return true;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		int iHCHOJFOAAJ = 0;
		if (JJFCCPGGFEN.HasAttribute("SpawnWarningEnemyGroupID"))
		{
			iHCHOJFOAAJ = int.Parse(JJFCCPGGFEN.GetAttribute("SpawnWarningEnemyGroupID"));
		}
		SpawnWarningEvent = LJMAHMHFHMI(iHCHOJFOAAJ);
		gameObject.name = "暂停刷怪预警事件";
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eSpawnWarningStop;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}
}
