using System.Collections.Generic;

public class BuffData
{
	public string Name;

	public int damageIndex = 1;

	public SkillTrigger trigger = SkillTrigger.None;

	public string HandleFilterStr = "-1";

	public bool TargetIsSelf;

	public int[] TargetIncParam;

	public int[] TargetExcParam;

	public string[] StaticParam;

	public string[] SkillParam;

	public int Duration;

	public BuffTag[] AppendTags;

	public BuffData(object data, SkillBase skill)
	{
		Dictionary<string, object> dictionary = data as Dictionary<string, object>;
		Name = dictionary.get_Item("name").ToString();
		TargetIsSelf = dictionary.get_Item("target").ToString() == "0";
		Duration = skill.Duration;
		if (dictionary.TryGetValue("targetParam", out var value))
		{
			Dictionary<string, object> dictionary2 = value as Dictionary<string, object>;
			if (dictionary2.TryGetValue("inc", out var value2))
			{
				string[] array = value2.ToString().Split(';');
				TargetIncParam = new int[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					TargetIncParam[i] = int.Parse(array[i]);
				}
			}
			if (dictionary2.TryGetValue("exc", out var value3))
			{
				string[] array2 = value3.ToString().Split(';');
				TargetExcParam = new int[array2.Length];
				for (int j = 0; j < array2.Length; j++)
				{
					TargetExcParam[j] = int.Parse(array2[j]);
				}
			}
		}
		if (dictionary.TryGetValue("staticParam", out var value4))
		{
			StaticParam = value4.ToString().Split(';');
		}
		if (dictionary.TryGetValue("skillParam", out var value5))
		{
			string[] array3 = value5.ToString().Split(';');
			SkillParam = new string[array3.Length];
			for (int k = 0; k < array3.Length; k++)
			{
				int num = int.Parse(array3[k]);
				if (num == -1)
				{
					SkillParam[k] = array3[k];
				}
				else
				{
					SkillParam[k] = skill.SkillParameter[num];
				}
			}
		}
		if (dictionary.TryGetValue("appendTag", out var value6))
		{
			string[] array4 = value6.ToString().Split(';');
			AppendTags = new BuffTag[array4.Length];
			for (int l = 0; l < array4.Length; l++)
			{
				AppendTags[l] = (BuffTag)int.Parse(array4[l]);
			}
		}
		if (dictionary.TryGetValue("duration", out var value7))
		{
			Duration = int.Parse(value7.ToString());
		}
		if (dictionary.TryGetValue("damageIndex", out var value8))
		{
			damageIndex = int.Parse(value8.ToString());
		}
		if (dictionary.TryGetValue("trigger", out var value9))
		{
			trigger = (SkillTrigger)int.Parse(value9.ToString());
		}
		if (dictionary.TryGetValue("handleFilter", out var value10))
		{
			HandleFilterStr = value10.ToString();
		}
	}

	public BuffData()
	{
	}

	public static BuffData CreateDefault()
	{
		BuffData buffData = new BuffData();
		buffData.Name = string.Empty;
		buffData.TargetIsSelf = false;
		return buffData;
	}

	public object Serialize(bool[] staticParamEnable, bool[] skillParamEnable)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("name", (object)Name);
		dictionary.set_Item("target", (object)((!TargetIsSelf) ? "1" : "0"));
		if (StaticParam != null && StaticParam.Length > 0)
		{
			dictionary.set_Item("staticParam", (object)SerializeArr(StaticParam, ';', staticParamEnable));
		}
		if (SkillParam != null && SkillParam.Length > 0)
		{
			dictionary.set_Item("skillParam", (object)SerializeArr(SkillParam, ';', skillParamEnable));
		}
		if (AppendTags != null && AppendTags.Length > 0)
		{
			dictionary.set_Item("appendTag", (object)SerializeArr(AppendTags, ';'));
		}
		dictionary.set_Item("duration", (object)Duration);
		dictionary.set_Item("damageIndex", (object)damageIndex);
		dictionary.set_Item("trigger", (object)(int)trigger);
		dictionary.set_Item("handleFilter", (object)HandleFilterStr);
		return dictionary;
	}

	public static string SerializeArr(string[] arr, char splitChar, bool[] enable = null)
	{
		string text = string.Empty;
		for (int i = 0; i < arr.Length; i++)
		{
			if (enable != null && !enable[i])
			{
				arr[i] = "-1";
			}
			text = text + arr[i] + splitChar;
		}
		return text.TrimEnd(splitChar);
	}

	public static string SerializeArr(int[] arr, char splitChar, bool[] enable = null)
	{
		string text = string.Empty;
		for (int i = 0; i < arr.Length; i++)
		{
			if (enable != null && !enable[i])
			{
				arr[i] = -1;
			}
			text = text + arr[i].ToString() + splitChar;
		}
		return text.TrimEnd(splitChar);
	}

	public static string SerializeArr(BuffTag[] arr, char splitChar)
	{
		string text = string.Empty;
		for (int i = 0; i < arr.Length; i++)
		{
			string text2 = text;
			int num = (int)arr[i];
			text = text2 + num.ToString() + splitChar;
		}
		return text.TrimEnd(splitChar);
	}
}
