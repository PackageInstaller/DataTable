using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class LTEEnemySpawnShow : LevelTriggerEventBase
{
	public EnemyGroup[] EnemyGroupIDs;

	public int PerformanceId;

	public List<string> RefreshShowPoints = new List<string>();

	public bool IsWatchMonster = true;

	public bool IsStartSeamlessTransition;

	public float StartBlackScreenTime;

	public bool IsEndSeamlessTransition;

	public float EndBlackScreenTime;

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 28.ToString());
		List<int> list = new List<int>();
		EnemyGroup[] enemyGroupIDs = EnemyGroupIDs;
		foreach (EnemyGroup enemyGroup in enemyGroupIDs)
		{
			list.Add(enemyGroup.GroupID);
		}
		string text = LLDKCAAJPLP.MGPPPEJGOOK(list);
		string text2 = BNFJDHBEGCM(RefreshShowPoints);
		text = text.Trim(':');
		JJFCCPGGFEN.SetAttribute("args", $"{text}|{PerformanceId}|{text2}|{IsWatchMonster}|{IsStartSeamlessTransition}|{StartBlackScreenTime}|{IsEndSeamlessTransition}|{EndBlackScreenTime}");
		return true;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 35.ToString());
		string text = "";
		if (EnemyGroupIDs != null)
		{
			EnemyGroup[] enemyGroupIDs = EnemyGroupIDs;
			foreach (EnemyGroup enemyGroup in enemyGroupIDs)
			{
				text = text + enemyGroup.GroupID + ":";
			}
		}
		text = text.Trim(':');
		PLDPOFHAAMB.SetAttribute("EnemyGroupIDs", text);
		PLDPOFHAAMB.SetAttribute("PerformanceId", PerformanceId.ToString());
		PLDPOFHAAMB.SetAttribute("RefreshShowPoints", BNFJDHBEGCM(RefreshShowPoints));
		PLDPOFHAAMB.SetAttribute("is_watch_spawn", IsWatchMonster.ToString());
		PLDPOFHAAMB.SetAttribute("BeginWithoutMask", IsStartSeamlessTransition.ToString());
		PLDPOFHAAMB.SetAttribute("BeginningMaskTime", StartBlackScreenTime.ToString());
		PLDPOFHAAMB.SetAttribute("EndWithoutMask", IsEndSeamlessTransition.ToString());
		PLDPOFHAAMB.SetAttribute("EndingMaskTime", EndBlackScreenTime.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eSpawnRoleShow;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	private string BNFJDHBEGCM(List<string> FNMKOGOHBDM)
	{
		string text = "";
		for (int i = 0; i < FNMKOGOHBDM.Count; i++)
		{
			text = ((i != 0) ? (text + ";(" + FNMKOGOHBDM.get_Item(i) + ")") : (text + "(" + FNMKOGOHBDM.get_Item(i) + ")"));
		}
		return text;
	}

	private List<string> GGMNJLAAIOD(string PANOBDFJPLK)
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(PANOBDFJPLK))
		{
			string[] array = PANOBDFJPLK.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					list.Add(array[i].TrimStart('(').TrimEnd(')'));
				}
			}
		}
		return list;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		if (int.Parse(JJFCCPGGFEN.GetAttribute("type")) == (int)GJPJBIGBCKM)
		{
			PerformanceId = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "PerformanceId");
			string[] array = JJFCCPGGFEN.GetAttribute("EnemyGroupIDs").Split(FOLNGIKNDAM.JCPGMGCIBNJ);
			EnemyGroupIDs = new EnemyGroup[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				GameObject gameObject = LLDKCAAJPLP.MLCEPHLBOHE(-1L, 0u, int.Parse(array[i]));
				EnemyGroupIDs[i] = gameObject.GetComponent<EnemyGroup>();
			}
			RefreshShowPoints = GGMNJLAAIOD(JJFCCPGGFEN.GetAttribute("RefreshShowPoints"));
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
			PNHMAIMCHNL(JJFCCPGGFEN);
		}
	}
}
