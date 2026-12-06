using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

public class SkillInfo
{
	private static readonly Regex linkRegex = new Regex("<link=([^>\\n\\s]+)>(.*?)(</link>)", RegexOptions.Singleline);

	public int ID { get; protected set; }

	public int Lv { get; protected set; }

	public SkillBase skBase { get; protected set; }

	public SkillInfo Clone()
	{
		SkillInfo skillInfo = new SkillInfo();
		skillInfo.ID = ID;
		skillInfo.Lv = Lv;
		skillInfo.skBase = skBase;
		return skillInfo;
	}

	public static SkillInfo Create(SkillMode type, int skId, int skLv)
	{
		WMUtils.Assert(skId > 0 && skLv > -1);
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.GetDicByKey(dic: type switch
		{
			SkillMode.Active => LogicCache.DicActiveSkill, 
			SkillMode.Command => LogicCache.DicCommandSkill, 
			SkillMode.Passive => LogicCache.DicPassiveSkill, 
			SkillMode.Tactics => LogicCache.DicTacticsSkill, 
			_ => LogicCache.DicWeatherSkill, 
		}, key: skId + "_" + skLv);
		if (readOnlyDictionary == null)
		{
			Debug.LogError("没有找到此技能：skId:" + skId);
			return null;
		}
		SkillInfo skillInfo = new SkillInfo();
		skillInfo.ID = skId;
		skillInfo.Lv = skLv;
		try
		{
			skillInfo.skBase = ProcessSkillBase(skillInfo.ID, skillInfo.Lv, type, readOnlyDictionary);
			return skillInfo;
		}
		catch (Exception ex)
		{
			if (WMUtilPlatform.IsEditor)
			{
				Debug.LogError("SkillInfo.Create error: " + ex.ToString());
				Debug.LogError("技能配置错误!!! 技能id:" + skillInfo.ID);
			}
			return null;
		}
	}

	private static SkillBase ProcessSkillBase(int skId, int skLv, SkillMode skillMode, IReadOnlyDictionary<string, string> dicSkBase)
	{
		if (skId == 0)
		{
			Debug.LogError("error！ skill id:" + skId);
			return null;
		}
		SkillBase skillBase = new SkillBase();
		skillBase.ID = skId;
		skillBase.Lv = skLv;
		skillBase.Name = dicSkBase.get_Item("name");
		skillBase.SkillType = (SkillType)int.Parse(dicSkBase.get_Item("skill_type"));
		skillBase.SkillMode = skillMode;
		skillBase.SkillLogic = dicSkBase.get_Item("skill_logic");
		skillBase.SkillReadyState = "SkillNeedTargetReadyState";
		skillBase.SkillTagList = new List<SkillTag>();
		if (dicSkBase.ContainsKey("special_tag") && !string.IsNullOrEmpty(dicSkBase.get_Item("special_tag")))
		{
			string[] array = dicSkBase.get_Item("special_tag").Split(';');
			string[] array2 = array;
			foreach (string s in array2)
			{
				SkillTag item = (SkillTag)int.Parse(s);
				skillBase.SkillTagList.Add(item);
			}
		}
		if (!string.IsNullOrEmpty(dicSkBase.get_Item("ready_state")) && dicSkBase.get_Item("ready_state") != "0")
		{
			skillBase.SkillReadyState = dicSkBase.get_Item("ready_state");
		}
		if (!string.IsNullOrEmpty(dicSkBase.get_Item("ready_state_param")))
		{
			skillBase.SkillReadyStateParam = dicSkBase.get_Item("ready_state_param");
		}
		if (dicSkBase.TryGetValue("use_condition", out var value))
		{
			if (!string.IsNullOrEmpty(value))
			{
				skillBase.UseConditionLogic = value;
			}
			else
			{
				skillBase.UseConditionLogic = ReadyStateToAuto(skillBase.SkillReadyState);
			}
		}
		skillBase.SkillRangeDesc = dicSkBase.get_Item("skill_range_desc");
		if (dicSkBase.ContainsKey("skill_field_desc"))
		{
			skillBase.SkillFieldDesc = dicSkBase.get_Item("skill_field_desc");
		}
		skillBase.SkillRangeType = (SkillRangeType)int.Parse(dicSkBase.get_Item("range_type"));
		string text = dicSkBase.get_Item("skill_param");
		skillBase.SkillParameter = text.Split(';');
		skillBase.SkillParameterValue = text.Split(';');
		if (!string.IsNullOrEmpty(dicSkBase.get_Item("enemy_attack_back")))
		{
			skillBase.EnemyAttackBack = dicSkBase.get_Item("enemy_attack_back") == "1";
		}
		if (!string.IsNullOrEmpty(dicSkBase.get_Item("duration")))
		{
			skillBase.Duration = int.Parse(dicSkBase.get_Item("duration"));
		}
		if (!string.IsNullOrEmpty(dicSkBase.get_Item("skill_lv_param_base")))
		{
			string[] array3 = dicSkBase.get_Item("skill_lv_param_base").Split(';');
			for (int j = 0; j < skillBase.SkillParameter.Length; j++)
			{
				skillBase.SkillParameter[j] = string.Format(array3[j], skillBase.SkillParameter[j]);
			}
		}
		if (dicSkBase.TryGetValue("damage_count", out var value2) && !string.IsNullOrEmpty(dicSkBase.get_Item("damage_count")))
		{
			skillBase.DamageCount = int.Parse(value2);
		}
		dicSkBase.TryGetValue("version", out var value3);
		if (!string.IsNullOrEmpty(value3) && value3 == "2")
		{
			skillBase.vesrion = 2;
			skillBase.PerformData = GetPerformData2(skillBase, dicSkBase.get_Item("perform_info"));
		}
		else
		{
			skillBase.PerformData = GetPerformData(dicSkBase, skillBase, "perform_info");
		}
		skillBase.PerformPhasesData = GetPerformData(dicSkBase, skillBase, "perform_phases");
		skillBase.BuffData = GetBuffData(dicSkBase, "buff_info");
		skillBase.StartBuffData = GetBuffData(dicSkBase, "start_buff");
		skillBase.Desc = GetDesc(dicSkBase.get_Item("desc"), dicSkBase.get_Item("buffs"));
		skillBase.DescWithoutBuff = RemoveLink(dicSkBase.get_Item("desc"));
		skillBase.DescWithLink = dicSkBase.get_Item("desc");
		string dialogue = ((!dicSkBase.ContainsKey("cutin_dialogue")) ? string.Empty : dicSkBase.get_Item("cutin_dialogue"));
		skillBase.ParseCutinDialogue(dialogue);
		if (dicSkBase.ContainsKey("cutin_type"))
		{
			string text2 = dicSkBase.get_Item("cutin_type");
			if (!string.IsNullOrEmpty(text2))
			{
				skillBase.SkillCutinType = (SkillCutinType)int.Parse(text2);
			}
		}
		if (dicSkBase.ContainsKey("camera_zoomin"))
		{
			string text3 = dicSkBase.get_Item("camera_zoomin");
			if (string.IsNullOrEmpty(text3) || text3 == "0")
			{
				skillBase.needCameraZoomIn = SkillShowType.None;
			}
			else
			{
				skillBase.needCameraZoomIn = (SkillShowType)int.Parse(text3);
			}
		}
		skillBase.CameraFocusOnCaster = dicSkBase.ContainsKey("focus_on_attacker") && dicSkBase.get_Item("focus_on_attacker") == "1";
		string[] array4 = Common.ExplodeRemoveEmpty(dicSkBase.get_Item("skill_targets"), ";");
		string[] array5 = Common.ExplodeRemoveEmpty(dicSkBase.get_Item("targets_params"), ";");
		if (array4.Length != array5.Length)
		{
			Debug.LogError("技能目标Or参数配置错误，ID:" + skId + " " + dicSkBase.get_Item("skill_targets") + "/       " + dicSkBase.get_Item("targets_params"));
			return null;
		}
		skillBase.SkillTargets = new Dictionary<SkillTargets, string>();
		for (int k = 0; k < array4.Length; k++)
		{
			SkillTargets key = (SkillTargets)int.Parse(array4[k]);
			string value4 = array5[k];
			skillBase.SkillTargets.Add(key, value4);
		}
		skillBase.IsGrids = skillBase.SkillTargets.ContainsKey(SkillTargets.Grids);
		skillBase.IsNeedTarget = dicSkBase.get_Item("needTarget") == "1";
		if (dicSkBase.ContainsKey("can_change_range"))
		{
			skillBase.CanChangeRange = dicSkBase.get_Item("can_change_range") != "0";
		}
		if (dicSkBase.ContainsKey("cd_type"))
		{
			skillBase.CDType = (SkillCDType)int.Parse(dicSkBase.get_Item("cd_type"));
			if (skillBase.CDType == SkillCDType.CD)
			{
				skillBase.MaxCD = int.Parse(dicSkBase.get_Item("cd_param"));
			}
			else
			{
				string[] array6 = dicSkBase.get_Item("cd_param").Split(';');
				skillBase.MaxPower = int.Parse(array6[0]);
			}
		}
		skillBase.CDOnBattleStart = (dicSkBase.ContainsKey("start_cd") ? int.Parse(dicSkBase.get_Item("start_cd")) : 0);
		skillBase.sIcon = dicSkBase.get_Item("icon");
		skillBase.indicatorType = MapGridType.Skill;
		skillBase.skillPerform = dicSkBase.get_Item("perform");
		skillBase.readyAction = dicSkBase.get_Item("ready_action");
		skillBase.needClick = dicSkBase.get_Item("needClick") == "1";
		skillBase.alphaChange = dicSkBase.get_Item("alpha_change") == "1";
		if (dicSkBase.ContainsKey("pre_warning"))
		{
			string text4 = dicSkBase.get_Item("pre_warning");
			skillBase.preWarningRound = ((!string.IsNullOrEmpty(text4)) ? int.Parse(text4) : (-1));
		}
		if (dicSkBase.ContainsKey("range_grids"))
		{
			string text5 = (skillBase.skillRangeStr = dicSkBase.get_Item("range_grids"));
			string[] array7 = text5.Split(';');
			try
			{
				if (array7.Length > 1)
				{
					skillBase.gridRangeIs99 = array7[1] == "99";
				}
				skillBase.gridRangeType = (GridRangeType)int.Parse(array7[0]);
			}
			catch
			{
				skillBase.gridRangeType = GridRangeType.Manhattan;
			}
			if (skillBase.gridRangeType != GridRangeType.AttackRange && skillBase.gridRangeType != GridRangeType.WalkRange)
			{
				skillBase.rangeGrids = MapGridRange.CalcRange(text5);
				if (skillBase.SkillTargets.ContainsKey(SkillTargets.FriendsOrEnmies) && skillBase.SkillTargets.get_Item(SkillTargets.FriendsOrEnmies) == "0")
				{
					skillBase.rangeGrids.Add(GridVector.zero);
				}
			}
		}
		if (dicSkBase.ContainsKey("grid_filter") && !string.IsNullOrEmpty(dicSkBase.get_Item("grid_filter")))
		{
			string text6 = dicSkBase.get_Item("grid_filter");
			string[] array8 = text6.Split(';');
			for (int l = 0; l < array8.Length; l++)
			{
				string[] array9 = array8[l].Split('#');
				GridFilterType key2 = (GridFilterType)int.Parse(array9[0]);
				string[] collection = array9[1].Split('_');
				List<string> list = new List<string>();
				list.AddRange(collection);
				skillBase.rangeGridsFilter.Add(key2, list);
			}
		}
		if (dicSkBase.ContainsKey("shoot_way"))
		{
			string text7 = dicSkBase.get_Item("shoot_way");
			if (!string.IsNullOrEmpty(text7))
			{
				skillBase.SetShootWay((WeaponShootWay)int.Parse(text7));
			}
		}
		if (dicSkBase.ContainsKey("isReckonInAction"))
		{
			string text8 = dicSkBase.get_Item("isReckonInAction");
			if (!string.IsNullOrEmpty(text8))
			{
				skillBase.isReckonInAction = text8 == "1";
			}
			else
			{
				skillBase.isReckonInAction = true;
			}
		}
		if (dicSkBase.ContainsKey("need_grid_bomb_perform"))
		{
			string text9 = dicSkBase.get_Item("need_grid_bomb_perform").Trim();
			if (!string.IsNullOrEmpty(text9))
			{
				skillBase.NeedGridBombPerform = text9 == "1";
			}
		}
		if (dicSkBase.ContainsKey("warningGrid"))
		{
			string text10 = dicSkBase.get_Item("warningGrid");
			if (string.IsNullOrEmpty(text10))
			{
				text10 = "skill_warning_1";
			}
			skillBase.warningGrid = "UIPrefabsInMap/SelectGrid/" + text10 + ".prefab";
		}
		else
		{
			skillBase.warningGrid = "UIPrefabsInMap/SelectGrid/skill_warning_1.prefab";
		}
		if (dicSkBase.ContainsKey("disable_after_move"))
		{
			skillBase.disableAfterMove = dicSkBase.get_Item("disable_after_move").ToString() == "1";
		}
		return skillBase;
	}

	private static string ReadyStateToAuto(string readyState)
	{
		switch (readyState)
		{
		case "SkillAssaultGridReadyState":
		case "SkillAssaultReadyState":
		case "SkillNeedGridReadyState":
		case "SkillTargetFieldReadyState":
			return readyState + "_Auto";
		case "Skill20106ReadyState":
			return "SkillNeedGridReadyState_Auto";
		default:
			return null;
		}
	}

	private static string GetDesc(string baseDesc, string buffInSkill)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(RemoveLink(baseDesc));
		if (string.IsNullOrEmpty(buffInSkill))
		{
			return stringBuilder.ToString();
		}
		string[] array = buffInSkill.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append("\n<color=#0072FF>");
			string key = array[i];
			IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(key, LogicCache.DicSkillStatus);
			stringBuilder.Append(dicByKey.get_Item("name"));
			stringBuilder.Append("</color>\n");
			stringBuilder.Append(dicByKey.get_Item("desc"));
		}
		return stringBuilder.ToString();
	}

	private static string RemoveLink(string baseDesc)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		MatchCollection matchCollection = linkRegex.Matches(baseDesc);
		if (matchCollection.Count <= 0)
		{
			return baseDesc;
		}
		foreach (Match item in matchCollection)
		{
			stringBuilder.Append(baseDesc.Substring(num, item.Index - num));
			stringBuilder.Append(item.Groups.get_Item(2).Value);
			num = item.Index + item.Length;
		}
		stringBuilder.Append(baseDesc.Substring(num, baseDesc.Length - num));
		return stringBuilder.ToString();
	}

	private static List<SkillPerformData> GetPerformData(IReadOnlyDictionary<string, string> tempTableInfo, SkillBase skill, string key)
	{
		List<SkillPerformData> list = new List<SkillPerformData>();
		if (!tempTableInfo.ContainsKey(key))
		{
			return list;
		}
		if (string.IsNullOrEmpty(tempTableInfo.get_Item(key)))
		{
			return list;
		}
		List<object> list2 = WMJson.Deserialize(tempTableInfo.get_Item(key)) as List<object>;
		for (int i = 0; i < list2.Count; i++)
		{
			SkillPerformData item = new SkillPerformData(list2.get_Item(i), skill);
			list.Add(item);
		}
		return list;
	}

	private static List<SkillPerformData> GetPerformData2(SkillBase skill, string performInfo)
	{
		List<SkillPerformData> list = new List<SkillPerformData>();
		string path = "SkillAsset/Skill/Skill" + skill.ID + "/" + performInfo + ".txt";
		Dictionary<string, object> dictionary = ParseSkillLogic(path);
		skill.DriverInfo = dictionary.get_Item("skill_driver") as Dictionary<string, object>;
		skill.SkillLogic = skill.DriverInfo.get_Item("name").ToString();
		Dictionary<string, object> dictionary2 = dictionary.get_Item("node_arr") as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item2 in dictionary2)
		{
			SkillPerformData item = new SkillPerformData(item2.Value, skill.ID, skill.Lv, skill.SkillType);
			list.Add(item);
		}
		return list;
	}

	public static Dictionary<string, object> ParseSkillLogic(string path)
	{
		TextAsset textAsset = WMResources.Load<TextAsset>(path);
		string[] array = textAsset.text.Split("\n".get_Chars(0));
		Stack<Dictionary<string, object>> stack = new Stack<Dictionary<string, object>>();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		stack.Push(dictionary);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (!string.IsNullOrEmpty(text) && !text.StartsWith("//") && !text.StartsWith("{"))
			{
				string[] array2 = text.Split(' ');
				if (array2.Length == 2)
				{
					stack.Peek().Add(array2[0], array2[1]);
					continue;
				}
				if (text.StartsWith("}"))
				{
					stack.Pop();
					continue;
				}
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				stack.Peek().Add(text, dictionary2);
				stack.Push(dictionary2);
			}
		}
		return dictionary;
	}

	public static List<StatusData> GetBuffData(IReadOnlyDictionary<string, string> tempTableInfo, string key)
	{
		List<StatusData> list = new List<StatusData>();
		if (!tempTableInfo.TryGetValue(key, out var value))
		{
			return list;
		}
		if (string.IsNullOrEmpty(value))
		{
			return list;
		}
		List<object> list2 = WMJson.Deserialize(value) as List<object>;
		for (int i = 0; i < list2.Count; i++)
		{
			StatusData item = new StatusData(list2.get_Item(i));
			list.Add(item);
		}
		return list;
	}

	public void AddSkillRange(int addRange)
	{
		if (skBase.gridRangeType != GridRangeType.AttackRange && skBase.gridRangeType != GridRangeType.WalkRange)
		{
			skBase.rangeGrids = MapGridRange.CalcRange(skBase.skillRangeStr, addRange);
		}
	}
}
