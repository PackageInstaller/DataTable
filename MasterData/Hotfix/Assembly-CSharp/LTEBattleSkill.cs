using System;
using System.Collections.Generic;
using System.Xml;
using GF2.FixedMath;
using UnityEngine;

public class LTEBattleSkill : LevelTriggerEventBase
{
	public string BattleSkillIDs = "";

	public StageSide UseSkillStageSide = StageSide.Player3;

	private Vector2[] FBLJOFJJDFE;

	private BoxCollider EFNHEIIICFF;

	public bool BindEnemyGroup;

	public EnemyGroup[] BindEnemyGroups;

	public bool IgnoreRelativeEnemyStageSideFilter;

	public bool IsSkillTargetSelect;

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
		if (list.Count > 1)
		{
			throw new Exception("释放技能事件选择了多个点位！");
		}
		if (text.LastIndexOf(',') == text.Length - 1)
		{
			text = text.Remove(text.LastIndexOf(','));
		}
		return text;
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 24.ToString());
		string text = $"{BattleSkillIDs};{(int)UseSkillStageSide}";
		string text2 = (BindEnemyGroup ? string.Empty : KNMDCDIPGLN());
		string text3 = (BindEnemyGroup ? KPAOFCFOLKH() : string.Empty);
		string text4 = (IgnoreRelativeEnemyStageSideFilter ? 1.ToString() : 0.ToString());
		string text5 = (IsSkillTargetSelect ? 1.ToString() : 0.ToString());
		JJFCCPGGFEN.SetAttribute("args", text + ";" + text2 + ";" + text3 + ";" + text4 + ";" + text5);
		return true;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		if (int.Parse(JJFCCPGGFEN.GetAttribute("type")) != (int)GJPJBIGBCKM)
		{
			return;
		}
		BattleSkillIDs = JJFCCPGGFEN.GetAttribute("skill_id");
		UseSkillStageSide = (StageSide)BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "use_skill_stageside");
		BindEnemyGroup = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "bind_enemy_group");
		if (BindEnemyGroup)
		{
			string[] array = JJFCCPGGFEN.GetAttribute("bind_enemy_group_ids").Split(FOLNGIKNDAM.DLOCGCPIOLD);
			BindEnemyGroups = new EnemyGroup[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				GameObject gameObject = LLDKCAAJPLP.MLCEPHLBOHE(-1L, 0u, int.Parse(array[i]));
				BindEnemyGroups[i] = gameObject.GetComponent<EnemyGroup>();
			}
			IgnoreRelativeEnemyStageSideFilter = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "IgnoreRelativeEnemyStageSideFilter");
		}
		else
		{
			XmlElement xmlElement = JJFCCPGGFEN.GetElementsByTagName("AreaPoints").get_ItemOf(0) as XmlElement;
			List<Vector2> list = new List<Vector2>();
			for (int j = 0; j < xmlElement.ChildNodes.Count; j++)
			{
				Vector2 vector = BKMHGHJGIKD.BKAKCOILECK(((XmlElement)xmlElement.ChildNodes.get_ItemOf(j)).GetAttribute("pos"));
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
		}
		IsSkillTargetSelect = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "is_skillTarget_select");
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	private AMOAOLHFPOP[] IALEPFBAIPI()
	{
		return LLDKCAAJPLP.JKMGHABEIIJ(FBLJOFJJDFE).ToArray();
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 31.ToString());
		PLDPOFHAAMB.SetAttribute("skill_id", BattleSkillIDs);
		XmlElement pLDPOFHAAMB = PLDPOFHAAMB;
		int useSkillStageSide = (int)UseSkillStageSide;
		pLDPOFHAAMB.SetAttribute("use_skill_stageside", useSkillStageSide.ToString());
		PLDPOFHAAMB.SetAttribute("bind_enemy_group", BindEnemyGroup.ToString());
		if (BindEnemyGroup)
		{
			string text = "";
			EnemyGroup[] bindEnemyGroups = BindEnemyGroups;
			foreach (EnemyGroup enemyGroup in bindEnemyGroups)
			{
				text = text + enemyGroup.GroupID + ",";
			}
			PLDPOFHAAMB.SetAttribute("bind_enemy_group_ids", text.TrimEnd(','));
			PLDPOFHAAMB.SetAttribute("IgnoreRelativeEnemyStageSideFilter", IgnoreRelativeEnemyStageSideFilter.ToString());
		}
		else
		{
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
		}
		PLDPOFHAAMB.SetAttribute("is_skillTarget_select", IsSkillTargetSelect.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eBattleSkill;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	private string KPAOFCFOLKH()
	{
		string text = "";
		EnemyGroup[] bindEnemyGroups = BindEnemyGroups;
		foreach (EnemyGroup enemyGroup in bindEnemyGroups)
		{
			if (enemyGroup == null)
			{
				Debug.LogError("仅提示：事件 - " + gameObject.name + " 存在空配置!");
			}
			else
			{
				text = text + ((int)(LLDKCAAJPLP.OPALACLJDIA * 1000) + enemyGroup.GroupID) + ",";
			}
		}
		return text.TrimEnd(',');
	}
}
