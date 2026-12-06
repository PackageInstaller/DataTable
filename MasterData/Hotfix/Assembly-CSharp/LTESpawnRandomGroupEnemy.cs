using System.Collections.Generic;
using System.Xml;
using LogEngine;
using UnityEngine;

public class LTESpawnRandomGroupEnemy : LevelTriggerEventBase
{
	public int performanceId = 1;

	public bool bUseBornSkill;

	public bool bForcePerformance;

	public bool isWatchMonster = true;

	public List<string> refreshShowPoints = new List<string>();

	public int cameraType;

	public string refreshShowPointsStr;

	public List<int> GroupRandomWeight = new List<int>();

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eSpawnRandomGroupEnemy;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	protected virtual void AGBFLNLOJIF(XmlElement JJFCCPGGFEN, bool GGCKGGGGNHO, int OHGNCLJIIIE)
	{
		int num = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "group_id") % (int)(LLDKCAAJPLP.OPALACLJDIA * 1000);
		for (int i = 0; i < JJFCCPGGFEN.ChildNodes.Count; i++)
		{
			XmlElement xmlElement = (XmlElement)JJFCCPGGFEN.ChildNodes.get_ItemOf(i);
			if (xmlElement.Name.Equals("Group"))
			{
				AGBFLNLOJIF(xmlElement, GGCKGGGGNHO: true, OHGNCLJIIIE);
			}
			else
			{
				BLKMBDLNPGA(xmlElement, GGCKGGGGNHO: true, OHGNCLJIIIE);
			}
		}
		BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "show_dead_camera");
		BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "modification");
		BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "is_multi");
		BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "guardradius");
		uint result = 0u;
		if (JJFCCPGGFEN.HasAttribute("args"))
		{
			string[] array = JJFCCPGGFEN.GetAttribute("args").Split(FOLNGIKNDAM.BBGAPLBKDPF);
			if (array.Length != 0)
			{
				uint.TryParse(array[0], out result);
			}
		}
		if (!GGCKGGGGNHO && !Application.isPlaying)
		{
			roleObjs[OHGNCLJIIIE] = LLDKCAAJPLP.MLCEPHLBOHE(-1L, 0u, num);
			if (roleObjs[OHGNCLJIIIE] == null)
			{
				LoggerHelper.Error("(刷怪事件)group_id:" + num + "的怪物组设置为空！");
			}
		}
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 42.ToString());
		string text = LLDKCAAJPLP.MGPPPEJGOOK(PDDEOKECIMH());
		text = text + "|" + performanceId;
		text = text + "|" + (bUseBornSkill ? "1" : "0");
		text = text + "|" + (bForcePerformance ? "1" : "0");
		text = text + "|" + cameraType;
		text = text + "|" + refreshShowPoints.Count + ";";
		if (refreshShowPoints.Count > 0)
		{
			for (int i = 0; i < refreshShowPoints.Count; i++)
			{
				text = ((i != 0) ? (text + ";(" + refreshShowPoints.get_Item(i) + ")") : (text + "(" + refreshShowPoints.get_Item(i) + ")"));
			}
		}
		text = text + "|" + (isWatchMonster ? 1 : 0);
		text += "|";
		for (int j = 0; j < GroupRandomWeight.Count; j++)
		{
			text = ((j != GroupRandomWeight.Count - 1) ? (text + $"{GroupRandomWeight.get_Item(j)};") : (text + $"{GroupRandomWeight.get_Item(j)}"));
		}
		JJFCCPGGFEN.SetAttribute("args", text);
		return true;
	}

	protected virtual bool OAJLFFGMKHN(GameObject BAPMMLCJDCC, XmlElement FEGENBAFJIK, int BEOJPGCJIDF, XmlDocument JLAKIDBEJPC)
	{
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("Role");
		EnemyElement enemyElement = LLDKCAAJPLP.BDCONLHDDMK(BAPMMLCJDCC);
		xmlElement.SetAttribute("id", BEOJPGCJIDF.ToString());
		xmlElement.SetAttribute("grid_id", enemyElement.gridId.ToString());
		xmlElement.SetAttribute("rotation", enemyElement.myRotation.ToString());
		if (enemyElement.GroupIDs.Count == 0)
		{
			LoggerHelper.Error("Enemy ID:" + enemyElement.ID + " MapPoint:" + enemyElement.gridId + " 没有设置Group ID");
			return false;
		}
		xmlElement.SetAttribute("group_id", enemyElement.GroupIDs.get_Item(enemyElement.GroupIDs.Count - 1).ToString());
		xmlElement.SetAttribute("show_dead_camera", enemyElement.showDeadCamera.ToString());
		xmlElement.SetAttribute("modification", enemyElement.modification.ToString());
		xmlElement.SetAttribute("element_id", enemyElement.elementId.ToString());
		xmlElement.SetAttribute("forbid_stage_balance", enemyElement.isForbidStageBalance.ToString());
		xmlElement.SetAttribute("is_multi", enemyElement.isMulti.ToString());
		xmlElement.SetAttribute("guardradius", enemyElement.Guardradius.ToString());
		xmlElement.SetAttribute("expand_skill", enemyElement.expandSkill.ToString());
		object arg = enemyElement.deadPerformance;
		string arg2 = enemyElement.ShowBossBloodBar.ToString();
		int mTargetTag = (int)enemyElement.mTargetTag;
		string text = $"{arg},{arg2},{mTargetTag.ToString()}";
		text += $",{enemyElement.IsRandom}";
		text += ",";
		if (enemyElement.IsRandom)
		{
			xmlElement.SetAttribute("role_id", enemyElement.ID.ToString());
			for (int i = 0; i < enemyElement.RandomIdList.Count; i++)
			{
				text = ((i >= enemyElement.RandomIdList.Count - 1) ? (text + $"{enemyElement.RandomIdList.get_Item(i)}") : (text + $"{enemyElement.RandomIdList.get_Item(i)};"));
			}
			text += ",";
			for (int j = 0; j < enemyElement.RandomWeight.Count; j++)
			{
				text = ((j >= enemyElement.RandomWeight.Count - 1) ? (text + $"{enemyElement.RandomWeight.get_Item(j)}") : (text + $"{enemyElement.RandomWeight.get_Item(j)};"));
			}
		}
		else
		{
			text += $",{enemyElement.IsRandom}";
			xmlElement.SetAttribute("role_id", enemyElement.ID.ToString());
		}
		xmlElement.SetAttribute("args", text);
		xmlElement.SetAttribute("birth_point", enemyElement.gridId.ToString());
		xmlElement.SetAttribute("specify_id", enemyElement.specifyId.ToString());
		FEGENBAFJIK.AppendChild(xmlElement);
		return true;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		FNPCDMBDLHL fNPCDMBDLHL = (FNPCDMBDLHL)int.Parse(JJFCCPGGFEN.GetAttribute("type"));
		if (JJFCCPGGFEN.HasAttribute("performance_id"))
		{
			performanceId = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "performance_id");
		}
		if (JJFCCPGGFEN.HasAttribute("use_born_skill"))
		{
			bUseBornSkill = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "use_born_skill");
		}
		if (JJFCCPGGFEN.HasAttribute("force_performance"))
		{
			bForcePerformance = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "force_performance");
		}
		if (JJFCCPGGFEN.HasAttribute("is_watch_spawn"))
		{
			isWatchMonster = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "is_watch_spawn");
		}
		else
		{
			isWatchMonster = true;
		}
		if (JJFCCPGGFEN.HasAttribute("camera_type"))
		{
			cameraType = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "camera_type");
		}
		numOfShowPoint = 0;
		refreshShowPoints.Clear();
		if (JJFCCPGGFEN.HasAttribute("refresh_show_pointsStr"))
		{
			refreshShowPointsStr = BKMHGHJGIKD.FEGBNMBHLLI(JJFCCPGGFEN, "refresh_show_pointsStr");
			string[] array = refreshShowPointsStr.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					string item = array[i].Split('(')[1].Split(')')[0];
					numOfShowPoint++;
					refreshShowPoints.Add(item);
				}
			}
		}
		XmlElement dMLAAAJAFLL = JJFCCPGGFEN.GetElementsByTagName("SpawnWeight").get_ItemOf(0) as XmlElement;
		int num = BKMHGHJGIKD.MPLIAOHHMHE(dMLAAAJAFLL, "Count");
		for (int j = 0; j < num; j++)
		{
			GroupRandomWeight.Add(BKMHGHJGIKD.MPLIAOHHMHE(dMLAAAJAFLL, $"weight{j}"));
		}
		if (fNPCDMBDLHL != GJPJBIGBCKM)
		{
			return;
		}
		XmlElement xmlElement = JJFCCPGGFEN.GetElementsByTagName("SpawnRoles").get_ItemOf(0) as XmlElement;
		roleObjs = new GameObject[xmlElement.ChildNodes.Count];
		mEventData = new ABGBPOFKNJA();
		mEventData.GJPJBIGBCKM = GJPJBIGBCKM;
		for (int k = 0; k < xmlElement.ChildNodes.Count; k++)
		{
			XmlElement xmlElement2 = xmlElement.ChildNodes.get_ItemOf(k) as XmlElement;
			if (xmlElement2.Name.Equals("Group"))
			{
				AGBFLNLOJIF(xmlElement2, GGCKGGGGNHO: false, k);
			}
			else
			{
				BLKMBDLNPGA(xmlElement2, GGCKGGGGNHO: false, k);
			}
			numOfRole = k + 1;
		}
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	protected virtual void BNLLEMNFBGM(GameObject PFCCCLNHAFL, XmlElement LAOCNDJGLHF, XmlDocument JLAKIDBEJPC)
	{
		int key = (int)(LLDKCAAJPLP.OPALACLJDIA * 1000) + PFCCCLNHAFL.GetComponent<EnemyGroup>().GroupID;
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("Group");
		xmlElement.SetAttribute("group_id", key.ToString());
		xmlElement.SetAttribute("expand_wave_id", PFCCCLNHAFL.GetComponent<EnemyGroup>().ExpandWaveId.ToString());
		int num = 0;
		if (LLDKCAAJPLP.NHNBFBLHDDD.ContainsKey(key))
		{
			num = LLDKCAAJPLP.NHNBFBLHDDD.get_Item(key).get_Item(0);
		}
		else
		{
			num = LLDKCAAJPLP.DELGCJLMGAM();
			List<int> value = new List<int>();
			LLDKCAAJPLP.NHNBFBLHDDD.set_Item(key, value);
		}
		foreach (Transform item in PFCCCLNHAFL.transform)
		{
			if (item.GetComponent<EnemyGroup>() != null)
			{
				BNLLEMNFBGM(item.gameObject, xmlElement, JLAKIDBEJPC);
				continue;
			}
			OAJLFFGMKHN(item.gameObject, xmlElement, num, JLAKIDBEJPC);
			List<int> list = LLDKCAAJPLP.NHNBFBLHDDD.get_Item(key);
			if (!list.Contains(num))
			{
				list.Add(num);
			}
			num++;
		}
		LAOCNDJGLHF.AppendChild(xmlElement);
	}

	protected virtual void BLKMBDLNPGA(XmlElement JJFCCPGGFEN, bool GGCKGGGGNHO, int LMOJOLOLOCJ)
	{
		int num = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "role_id");
		uint aDGAEJOCILH = BKMHGHJGIKD.ANLAFJGPLMP(JJFCCPGGFEN, "grid_id");
		int dONIJOKCEHD = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "group_id");
		_ = Vector3.zero;
		if (JJFCCPGGFEN.HasAttribute("rotation"))
		{
			BKMHGHJGIKD.KICGFNFLBHF(JJFCCPGGFEN.GetAttribute("rotation"));
		}
		BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "show_dead_camera");
		BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "modification");
		BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "is_multi");
		BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "guardradius");
		uint result = 0u;
		new List<uint>();
		new List<uint>();
		if (JJFCCPGGFEN.HasAttribute("args"))
		{
			string[] array = JJFCCPGGFEN.GetAttribute("args").Split(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array.Length != 0)
			{
				uint.TryParse(array[0], out result);
			}
		}
		if (!Application.isPlaying)
		{
			roleObjs[LMOJOLOLOCJ] = LLDKCAAJPLP.MLCEPHLBOHE(num, aDGAEJOCILH, dONIJOKCEHD);
			if (roleObjs[LMOJOLOLOCJ] == null)
			{
				LoggerHelper.Error("(刷怪事件)role_id:" + num + "的怪物设置为空！");
			}
		}
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 50.ToString());
		PLDPOFHAAMB.SetAttribute("performance_id", performanceId.ToString());
		PLDPOFHAAMB.SetAttribute("use_born_skill", bUseBornSkill.ToString());
		PLDPOFHAAMB.SetAttribute("force_performance", bForcePerformance.ToString());
		PLDPOFHAAMB.SetAttribute("is_watch_spawn", isWatchMonster.ToString());
		PLDPOFHAAMB.SetAttribute("camera_type", cameraType.ToString());
		refreshShowPointsStr = "";
		if (refreshShowPoints.Count > 0)
		{
			for (int i = 0; i < refreshShowPoints.Count; i++)
			{
				if (i == 0)
				{
					refreshShowPointsStr = refreshShowPointsStr + "(" + refreshShowPoints.get_Item(i) + ")";
				}
				else
				{
					refreshShowPointsStr = refreshShowPointsStr + ";(" + refreshShowPoints.get_Item(i) + ")";
				}
			}
		}
		PLDPOFHAAMB.SetAttribute("refresh_show_pointsStr", refreshShowPointsStr.ToString());
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("SpawnRoles");
		for (int j = 0; j < roleObjs.Length; j++)
		{
			if (!(roleObjs[j] == null))
			{
				if (roleObjs[j].GetComponent<EnemyGroup>() != null)
				{
					BNLLEMNFBGM(roleObjs[j], xmlElement, JLAKIDBEJPC);
				}
				else
				{
					OAJLFFGMKHN(roleObjs[j], xmlElement, 0, JLAKIDBEJPC);
				}
			}
		}
		PLDPOFHAAMB.AppendChild(xmlElement);
		XmlElement xmlElement2 = JLAKIDBEJPC.CreateElement("SpawnWeight");
		xmlElement2.SetAttribute("Count", GroupRandomWeight.Count.ToString());
		for (int k = 0; k < GroupRandomWeight.Count; k++)
		{
			xmlElement2.SetAttribute($"weight{k}", GroupRandomWeight.get_Item(k).ToString());
		}
		PLDPOFHAAMB.AppendChild(xmlElement2);
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}
}
