using System;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class LTEChangeCamp : LevelTriggerEventBase
{
	public StageSide ChangeToStageSide;

	public EnemyGroup[] EnemyGroupIDs;

	public string EffectPath;

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 27.ToString());
		List<int> list = new List<int>();
		EnemyGroup[] enemyGroupIDs = EnemyGroupIDs;
		foreach (EnemyGroup enemyGroup in enemyGroupIDs)
		{
			list.Add(enemyGroup.GroupID);
		}
		string text = LLDKCAAJPLP.MGPPPEJGOOK(list).Trim(',');
		text = text + "|" + (int)ChangeToStageSide;
		text = text + "|" + EffectPath;
		JJFCCPGGFEN.SetAttribute("args", text);
		return true;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		string[] array = JJFCCPGGFEN.GetAttribute("enmey_group_ids").Split(FOLNGIKNDAM.DLOCGCPIOLD);
		EnemyGroupIDs = new EnemyGroup[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject = LLDKCAAJPLP.MLCEPHLBOHE(-1L, 0u, int.Parse(array[i]));
			EnemyGroupIDs[i] = gameObject.GetComponent<EnemyGroup>();
		}
		ChangeToStageSide = (StageSide)Enum.Parse(typeof(StageSide), JJFCCPGGFEN.GetAttribute("change_to_stage_side"));
		EffectPath = JJFCCPGGFEN.GetAttribute("change_effect_path");
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eChangeStageSide;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 34.ToString());
		string text = "";
		EnemyGroup[] enemyGroupIDs = EnemyGroupIDs;
		foreach (EnemyGroup enemyGroup in enemyGroupIDs)
		{
			text = text + enemyGroup.GroupID + ",";
		}
		text = text.Trim(',');
		PLDPOFHAAMB.SetAttribute("enmey_group_ids", text);
		PLDPOFHAAMB.SetAttribute("change_to_stage_side", ChangeToStageSide.ToString());
		PLDPOFHAAMB.SetAttribute("change_effect_path", EffectPath);
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}
}
