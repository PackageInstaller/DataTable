using System.Collections.Generic;

public class StatusData
{
	public int Id;

	public int damageIndex = 1;

	public SkillTrigger trigger = SkillTrigger.None;

	public bool TargetIsSelf;

	public int[][] TargetIncParam;

	public int[][] TargetExcParam;

	public bool IsTargetGrid;

	public string HandleFilterStr = "-1";

	public int Duration = -1;

	public int Layer = 1;

	public int MaxLayer = -1;

	public Dictionary<ExtraRemoveCondition, string> ExtraRemoveConditions;

	public string[] ParamFromSkill;

	public IndicatorDir IndicatorDir;

	public StatusData(object data)
	{
		Dictionary<string, object> dictionary = data as Dictionary<string, object>;
		IndicatorDir = IndicatorDir.None;
		Id = int.Parse(dictionary.get_Item("id").ToString());
		if (dictionary.ContainsKey("duration"))
		{
			Duration = int.Parse(dictionary.get_Item("duration").ToString());
		}
		TargetIsSelf = dictionary.get_Item("target").ToString() == "0";
		if (dictionary.TryGetValue("targetParam", out var value))
		{
			Dictionary<string, object> dictionary2 = value as Dictionary<string, object>;
			if (dictionary2.TryGetValue("inc", out var value2))
			{
				string[] array = value2.ToString().Split(';');
				TargetIncParam = new int[array.Length][];
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split('_');
					TargetIncParam[i] = new int[array2.Length];
					for (int j = 0; j < array2.Length; j++)
					{
						TargetIncParam[i][j] = int.Parse(array2[j]);
					}
				}
			}
			if (dictionary2.TryGetValue("exc", out var value3))
			{
				string[] array3 = value3.ToString().Split(';');
				TargetExcParam = new int[array3.Length][];
				for (int k = 0; k < array3.Length; k++)
				{
					string[] array4 = array3[k].Split('_');
					TargetExcParam[k] = new int[array4.Length];
					for (int l = 0; l < array4.Length; l++)
					{
						TargetExcParam[k][l] = int.Parse(array4[l]);
					}
				}
			}
			if (dictionary2.TryGetValue("grid", out var value4))
			{
				IsTargetGrid = value4.ToString() == "1";
			}
		}
		if (dictionary.TryGetValue("layer", out var value5))
		{
			Layer = int.Parse(value5.ToString());
		}
		if (dictionary.TryGetValue("maxLayer", out var value6))
		{
			MaxLayer = int.Parse(value6.ToString());
		}
		if (dictionary.TryGetValue("damageIndex", out var value7))
		{
			damageIndex = int.Parse(value7.ToString());
		}
		if (dictionary.TryGetValue("trigger", out var value8))
		{
			trigger = (SkillTrigger)int.Parse(value8.ToString());
		}
		if (dictionary.TryGetValue("handleFilter", out var value9))
		{
			HandleFilterStr = value9.ToString();
		}
		if (dictionary.ContainsKey("extraRemoveConditions"))
		{
			ExtraRemoveConditions = new Dictionary<ExtraRemoveCondition, string>();
			string text = dictionary.get_Item("extraRemoveConditions").ToString();
			string[] array5 = text.Split(';');
			for (int m = 0; m < array5.Length; m++)
			{
				string[] array6 = array5[m].Split(',');
				ExtraRemoveCondition key = (ExtraRemoveCondition)int.Parse(array6[0]);
				string value10 = string.Empty;
				if (array6.Length == 2)
				{
					value10 = array6[1];
				}
				ExtraRemoveConditions.Add(key, value10);
			}
		}
		if (dictionary.TryGetValue("paramFromSkill", out var value11))
		{
			string text2 = value11.ToString();
			ParamFromSkill = text2.Split(';');
		}
	}

	public StatusData(Dictionary<string, object> data)
	{
		Id = int.Parse(data.get_Item("id").ToString());
		if (data.ContainsKey("duration"))
		{
			Duration = int.Parse(data.get_Item("duration").ToString());
		}
		if (data.ContainsKey("extra_remove_conditions"))
		{
			ExtraRemoveConditions = new Dictionary<ExtraRemoveCondition, string>();
			string text = data.get_Item("extra_remove_conditions").ToString();
			string[] array = text.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(',');
				ExtraRemoveCondition key = (ExtraRemoveCondition)int.Parse(array2[0]);
				string value = string.Empty;
				if (array2.Length == 2)
				{
					value = array2[1];
				}
				ExtraRemoveConditions.Add(key, value);
			}
		}
		TargetIsSelf = data.get_Item("target").ToString() == "0";
		if (data.TryGetValue("target_param", out var value2))
		{
			Dictionary<string, object> dictionary = value2 as Dictionary<string, object>;
			if (dictionary.TryGetValue("inc", out var value3))
			{
				Dictionary<string, object> dictionary2 = value3 as Dictionary<string, object>;
				TargetIncParam = new int[dictionary2.Count][];
				int num = 0;
				foreach (KeyValuePair<string, object> item in dictionary2)
				{
					string[] array3 = item.Value.ToString().Split(',');
					TargetIncParam[num] = new int[array3.Length];
					for (int j = 0; j < array3.Length; j++)
					{
						TargetIncParam[num][j] = int.Parse(array3[j]);
					}
					num++;
				}
			}
			if (dictionary.TryGetValue("exc", out var value4))
			{
				Dictionary<string, object> dictionary3 = value4 as Dictionary<string, object>;
				TargetExcParam = new int[dictionary3.Count][];
				int num2 = 0;
				foreach (KeyValuePair<string, object> item2 in dictionary3)
				{
					string[] array4 = item2.Value.ToString().Split(',');
					TargetExcParam[num2] = new int[array4.Length];
					for (int k = 0; k < array4.Length; k++)
					{
						TargetExcParam[num2][k] = int.Parse(array4[k]);
					}
					num2++;
				}
			}
			if (dictionary.TryGetValue("grid", out var value5))
			{
				IsTargetGrid = value5.ToString() == "1";
			}
		}
		if (data.TryGetValue("layer", out var value6))
		{
			Layer = int.Parse(value6.ToString());
		}
		if (data.TryGetValue("max_layer", out var value7))
		{
			MaxLayer = int.Parse(value7.ToString());
		}
	}

	public StatusData(StatusData data)
	{
		Id = data.Id;
		damageIndex = data.damageIndex;
		trigger = data.trigger;
		TargetIsSelf = data.TargetIsSelf;
		if (data.TargetIncParam != null)
		{
			TargetIncParam = new int[data.TargetIncParam.Length][];
			for (int i = 0; i < data.TargetIncParam.Length; i++)
			{
				TargetIncParam[i] = new int[data.TargetIncParam[i].Length];
				for (int j = 0; j < data.TargetIncParam[i].Length; j++)
				{
					TargetIncParam[i][j] = data.TargetIncParam[i][j];
				}
			}
		}
		if (data.TargetExcParam != null)
		{
			TargetExcParam = new int[data.TargetExcParam.Length][];
			for (int k = 0; k < data.TargetExcParam.Length; k++)
			{
				TargetExcParam[k] = new int[data.TargetExcParam[k].Length];
				for (int l = 0; l < data.TargetExcParam[k].Length; l++)
				{
					TargetExcParam[k][l] = data.TargetExcParam[k][l];
				}
			}
		}
		IsTargetGrid = data.IsTargetGrid;
		HandleFilterStr = data.HandleFilterStr;
		Duration = data.Duration;
		Layer = data.Layer;
		MaxLayer = data.MaxLayer;
	}

	public StatusData()
	{
	}

	public static StatusData CreateDefault()
	{
		StatusData statusData = new StatusData();
		statusData.Id = 0;
		statusData.TargetIsSelf = false;
		return statusData;
	}

	public object Serialize(bool[] staticParamEnable, bool[] skillParamEnable)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("id", (object)Id);
		dictionary.set_Item("target", (object)((!TargetIsSelf) ? "1" : "0"));
		dictionary.set_Item("duration", (object)Duration);
		dictionary.set_Item("damageIndex", (object)damageIndex);
		dictionary.set_Item("trigger", (object)(int)trigger);
		dictionary.set_Item("handleFilter", (object)HandleFilterStr);
		return dictionary;
	}
}
