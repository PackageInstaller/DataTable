using System.Xml;
using UnityEngine;

public class LTEInteractRetreatPoint : LevelTriggerEventBase
{
	public EnemyGroup[] BindEnemyGroups;

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 63.ToString());
		string text = KPAOFCFOLKH();
		JJFCCPGGFEN.SetAttribute("args", text + ";");
		return true;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 67.ToString());
		string text = "";
		EnemyGroup[] bindEnemyGroups = BindEnemyGroups;
		foreach (EnemyGroup enemyGroup in bindEnemyGroups)
		{
			text = text + enemyGroup.GroupID + ",";
		}
		PLDPOFHAAMB.SetAttribute("bind_enemy_group_ids", text.TrimEnd(','));
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	private string KPAOFCFOLKH()
	{
		string text = "";
		EnemyGroup[] bindEnemyGroups = BindEnemyGroups;
		foreach (EnemyGroup enemyGroup in bindEnemyGroups)
		{
			text = text + ((int)(LLDKCAAJPLP.OPALACLJDIA * 1000) + enemyGroup.GroupID) + ",";
		}
		return text.TrimEnd(',');
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eInteractRetreatPoint;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		string[] array = JJFCCPGGFEN.GetAttribute("bind_enemy_group_ids").Split(FOLNGIKNDAM.DLOCGCPIOLD);
		BindEnemyGroups = new EnemyGroup[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			if (!string.IsNullOrWhiteSpace(text))
			{
				GameObject gameObject = LLDKCAAJPLP.MLCEPHLBOHE(-1L, 0u, int.Parse(text));
				BindEnemyGroups[i] = gameObject.GetComponent<EnemyGroup>();
			}
		}
		PNHMAIMCHNL(JJFCCPGGFEN);
	}
}
