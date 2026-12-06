using System.Collections.Generic;

public class SkillPerformData
{
	public string Id;

	public string SkillPerformName;

	public string[] Phases;

	public string phasesStr;

	public string[] StaticParam;

	public string[] NextPerform;

	public string[] SkillParam;

	public Dictionary<string, object> SkillParamDic;

	public int DamageCount = -1;

	public int SkillId = -1;

	public bool IsPhase;

	public int SkillLv;

	public SkillType SkillType = SkillType.None;

	public SkillPerformData(object data, SkillBase skill)
	{
		Dictionary<string, object> dictionary = data as Dictionary<string, object>;
		Id = dictionary.get_Item("id").ToString();
		DamageCount = skill.DamageCount;
		SkillId = skill.ID;
		if (dictionary.TryGetValue("perform", out var value))
		{
			SkillPerformName = value.ToString();
			IsPhase = SkillPerformName == "SkillPhases";
		}
		if (dictionary.TryGetValue("staticParam", out var value2))
		{
			StaticParam = value2.ToString().Split(';');
		}
		if (dictionary.TryGetValue("skillParam", out var value3))
		{
			string[] array = value3.ToString().Split(';');
			SkillParam = new string[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				int num = int.Parse(array[i]);
				if (num == -1)
				{
					SkillParam[i] = array[i];
				}
				else
				{
					SkillParam[i] = skill.SkillParameter[num];
				}
			}
		}
		if (dictionary.TryGetValue("phases", out var value4))
		{
			Phases = value4.ToString().Split(';');
		}
		if (dictionary.TryGetValue("nextPerform", out var value5))
		{
			NextPerform = value5.ToString().Split(';');
		}
		else
		{
			NextPerform = new string[1] { "-1" };
		}
	}

	public SkillPerformData(object data, int skillId, int skillLv, SkillType skillType)
	{
		SkillId = skillId;
		SkillLv = skillLv;
		SkillType = skillType;
		ParsePerformData(data);
	}

	public SkillPerformData(object data, int buffId)
	{
		SkillId = buffId;
		ParsePerformData(data);
	}

	public SkillPerformData()
	{
	}

	private void ParsePerformData(object data)
	{
		Dictionary<string, object> dictionary = data as Dictionary<string, object>;
		Id = dictionary.get_Item("id").ToString();
		if (dictionary.TryGetValue("node", out var value))
		{
			SkillPerformName = value.ToString();
			IsPhase = SkillPerformName == "SkillPhases";
		}
		if (dictionary.TryGetValue("param", out var value2))
		{
			SkillParamDic = value2 as Dictionary<string, object>;
		}
		if (dictionary.TryGetValue("phases", out var value3))
		{
			Phases = value3.ToString().Split(';');
		}
		if (dictionary.TryGetValue("next_node", out var value4))
		{
			NextPerform = value4.ToString().Split(';');
		}
		else
		{
			NextPerform = new string[1] { "-1" };
		}
	}

	public static SkillPerformData CreateDefault()
	{
		SkillPerformData skillPerformData = new SkillPerformData();
		skillPerformData.Id = "0";
		skillPerformData.SkillPerformName = string.Empty;
		return skillPerformData;
	}

	public object Serialize(bool[] staticParamEnable, bool[] skillParamEnable)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("id", (object)((Id != null) ? Id : "0"));
		if (SkillPerformName != null)
		{
			dictionary.set_Item("perform", (object)SkillPerformName);
		}
		if (StaticParam != null && StaticParam.Length > 0)
		{
			dictionary.set_Item("staticParam", (object)BuffData.SerializeArr(StaticParam, ';', staticParamEnable));
		}
		if (SkillParam != null && SkillParam.Length > 0)
		{
			dictionary.set_Item("skillParam", (object)BuffData.SerializeArr(SkillParam, ';', skillParamEnable));
		}
		if (!string.IsNullOrEmpty(phasesStr))
		{
			dictionary.set_Item("phases", (object)phasesStr);
		}
		if (NextPerform != null && NextPerform.Length > 0)
		{
			dictionary.set_Item("nextPerform", (object)BuffData.SerializeArr(NextPerform, ';'));
		}
		return dictionary;
	}
}
