using System.Xml;
using UnityEngine;

public class LTEStaticEnemySkillShow : LevelTriggerEventBase
{
	public string TimeLineName;

	public bool CanSkip;

	public bool IsStartSeamlessTransition;

	public float StartBlackScreenTime;

	public bool IsEndSeamlessTransition;

	public float EndBlackScreenTime;

	public uint ShowRoleStcId;

	public bool HideAllRoles;

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 55.ToString());
		JJFCCPGGFEN.SetAttribute("args", $"{TimeLineName}|{CanSkip}|{IsStartSeamlessTransition}|{StartBlackScreenTime}|" + $"{IsEndSeamlessTransition}|{EndBlackScreenTime}|{ShowRoleStcId}|{HideAllRoles}");
		return true;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		int num = int.Parse(JJFCCPGGFEN.GetAttribute("type"));
		TimeLineName = JJFCCPGGFEN.GetAttribute("TimeLineName");
		ShowRoleStcId = uint.Parse(JJFCCPGGFEN.GetAttribute("ShowRoleStcId"));
		if (!bool.TryParse(JJFCCPGGFEN.GetAttribute("CanSkip"), out CanSkip))
		{
			CanSkip = false;
		}
		if (!bool.TryParse(JJFCCPGGFEN.GetAttribute("HideAllRoles"), out HideAllRoles))
		{
			HideAllRoles = false;
		}
		if (!bool.TryParse(JJFCCPGGFEN.GetAttribute("BeginWithoutMask"), out IsStartSeamlessTransition))
		{
			IsStartSeamlessTransition = false;
		}
		StartBlackScreenTime = BKMHGHJGIKD.EJGKDHBPJHO(JJFCCPGGFEN, "BeginningMaskTime");
		if (Mathf.Approximately(StartBlackScreenTime, 0f))
		{
			StartBlackScreenTime = 1.5f;
		}
		if (!bool.TryParse(JJFCCPGGFEN.GetAttribute("EndWithoutMask"), out IsEndSeamlessTransition))
		{
			IsEndSeamlessTransition = false;
		}
		EndBlackScreenTime = BKMHGHJGIKD.EJGKDHBPJHO(JJFCCPGGFEN, "EndingMaskTime");
		if (Mathf.Approximately(EndBlackScreenTime, 0f))
		{
			EndBlackScreenTime = 1.5f;
		}
		if (num == (int)GJPJBIGBCKM)
		{
			PNHMAIMCHNL(JJFCCPGGFEN);
		}
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 61.ToString());
		PLDPOFHAAMB.SetAttribute("TimeLineName", TimeLineName);
		PLDPOFHAAMB.SetAttribute("CanSkip", CanSkip.ToString());
		PLDPOFHAAMB.SetAttribute("BeginWithoutMask", IsStartSeamlessTransition.ToString());
		PLDPOFHAAMB.SetAttribute("BeginningMaskTime", StartBlackScreenTime.ToString());
		PLDPOFHAAMB.SetAttribute("EndWithoutMask", IsEndSeamlessTransition.ToString());
		PLDPOFHAAMB.SetAttribute("EndingMaskTime", EndBlackScreenTime.ToString());
		PLDPOFHAAMB.SetAttribute("ShowRoleStcId", ShowRoleStcId.ToString());
		PLDPOFHAAMB.SetAttribute("HideAllRoles", HideAllRoles.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eStaticEnemySkillShow;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}
}
