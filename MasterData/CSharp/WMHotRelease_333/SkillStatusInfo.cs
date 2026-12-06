using System.Collections.Generic;
using UnityEngine;

public class SkillStatusInfo
{
	public Dictionary<ExtraRemoveCondition, string> ExtraRemoveConditions;

	private IReadOnlyDictionary<string, string> _tableData;

	public static Color NormalColor = new Color(0.9f, 0.88f, 0.8f);

	public static Color RedColor = new Color(0.85f, 0.13f, 0.13f);

	public static Color GreenColor = new Color(0.24f, 0.86f, 0.027f);

	public int Version { get; private set; }

	public string Id { get; private set; }

	public string Name { get; private set; }

	public string Desc { get; private set; }

	public bool IsPositive { get; private set; }

	public bool CannotBeImmunized { get; private set; }

	public bool CanDisperse { get; private set; }

	public bool CanForceDelete { get; private set; }

	public int MaxLayer { get; private set; }

	public bool ShowLayer { get; private set; } = true;

	public string ScriptName { get; private set; }

	public string[] ParamArr { get; private set; }

	public string Effect { get; private set; }

	public string DurationEffect { get; private set; }

	public string TriggerEffect { get; private set; }

	public BuffTipType buffTipType { get; private set; }

	public string Icon { get; private set; }

	public Color tipColor { get; private set; } = Color.white;

	public List<StatusData> AppendStatus { get; private set; }

	public List<BuffTag> Tags { get; private set; } = new List<BuffTag>();

	public List<SkillPerformData> ActivePerformData { get; private set; } = new List<SkillPerformData>();

	public List<SkillPerformData> DisablePerformData { get; private set; } = new List<SkillPerformData>();

	public List<SkillPerformData> AddLayerPerformData { get; private set; } = new List<SkillPerformData>();

	public List<SkillPerformData> ReduceLayerPerformData { get; private set; } = new List<SkillPerformData>();

	public Dictionary<string, object> DriverInfo { get; private set; }

	public string SkinName { get; private set; }

	public SkillStatusInfo(int statusId)
	{
		_tableData = LogicCache.GetDicByKey(statusId.ToString(), LogicCache.DicSkillStatus);
		Version = int.Parse(_tableData.get_Item("version"));
		Id = _tableData.get_Item("id");
		Name = _tableData.get_Item("name");
		IsPositive = _tableData.get_Item("positive") == "1";
		BuffTag item = ((!IsPositive) ? BuffTag.NegativeTag : BuffTag.PositiveTag);
		Tags.Add(item);
		if (!string.IsNullOrEmpty(_tableData.get_Item("tags").Trim()))
		{
			string[] array = _tableData.get_Item("tags").Trim().Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				Tags.Add((BuffTag)int.Parse(array[i]));
			}
		}
		if (!string.IsNullOrEmpty(_tableData.get_Item("extra_remove_conditions").Trim()))
		{
			string[] array2 = Common.ExplodeRemoveEmpty(_tableData.get_Item("extra_remove_conditions"), ";");
			string[] array3 = Common.ExplodeRemoveEmpty(_tableData.get_Item("extra_remove_params"), ";");
			if (array2.Length != array3.Length)
			{
				Debug.LogError("状态的额外解除条件和参数数量不符，状态ID:" + Id);
				return;
			}
			ExtraRemoveConditions = new Dictionary<ExtraRemoveCondition, string>();
			for (int j = 0; j < array2.Length; j++)
			{
				ExtraRemoveCondition key = (ExtraRemoveCondition)int.Parse(array2[j]);
				string value = array3[j];
				ExtraRemoveConditions.Add(key, value);
			}
		}
		CannotBeImmunized = _tableData.get_Item("CannotBeImmunized") == "1";
		CanDisperse = _tableData.get_Item("disperse") == "1";
		CanForceDelete = _tableData.get_Item("delete") == "1";
		MaxLayer = int.Parse(_tableData.get_Item("max_layer"));
		if (MaxLayer <= 0)
		{
			MaxLayer = 1;
		}
		ShowLayer = _tableData.get_Item("show_layer") != "0" && MaxLayer > 1;
		ScriptName = _tableData.get_Item("script_name");
		Effect = _tableData.get_Item("effect");
		DurationEffect = _tableData.get_Item("duration_effect");
		TriggerEffect = _tableData.get_Item("trigger_effect");
		string text = _tableData.get_Item("tip_type");
		if (string.IsNullOrEmpty(text))
		{
			buffTipType = BuffTipType.None;
		}
		else
		{
			buffTipType = (BuffTipType)int.Parse(text);
		}
		tipColor = GetTipColor(_tableData.get_Item("tip_color"));
		Icon = _tableData.get_Item("icon");
		GetParam();
		AppendStatus = SkillInfo.GetBuffData(_tableData, "buff_info");
		if (Version == 1)
		{
			GetPerformData(Id, ScriptName);
		}
		else if (string.IsNullOrEmpty(ScriptName))
		{
			ScriptName = "SkillStatus" + Id;
		}
		SkinName = _tableData.get_Item("skin");
	}

	private void GetPerformData(string buffId, string fileName)
	{
		int buffId2 = int.Parse(buffId);
		string path = ((!string.IsNullOrEmpty(fileName)) ? ("SkillAsset/Buff/" + fileName + ".txt") : ("SkillAsset/Buff/Buff" + buffId + ".txt"));
		Dictionary<string, object> dictionary = SkillInfo.ParseSkillLogic(path);
		DriverInfo = dictionary.get_Item("skill_driver") as Dictionary<string, object>;
		ScriptName = DriverInfo.get_Item("name").ToString();
		GetPerformList(dictionary, "active_node_arr", buffId2, ActivePerformData);
		GetPerformList(dictionary, "disable_node_arr", buffId2, DisablePerformData);
		GetPerformList(dictionary, "add_layer_node_arr", buffId2, AddLayerPerformData);
		GetPerformList(dictionary, "reduce_layer_node_arr", buffId2, ReduceLayerPerformData);
	}

	private void GetPerformList(Dictionary<string, object> data, string key, int buffId, List<SkillPerformData> list)
	{
		if (!data.ContainsKey(key))
		{
			return;
		}
		Dictionary<string, object> dictionary = data.get_Item(key) as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item2 in dictionary)
		{
			SkillPerformData item = new SkillPerformData(item2.Value, buffId);
			list.Add(item);
		}
	}

	private Color GetTipColor(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return NormalColor;
		}
		return int.Parse(str) switch
		{
			2 => RedColor, 
			3 => GreenColor, 
			_ => NormalColor, 
		};
	}

	private void GetParam()
	{
		ParamArr = _tableData.get_Item("param").Split(';');
		Desc = GetDesc();
		if (!string.IsNullOrEmpty(_tableData.get_Item("param_base")))
		{
			string[] array = _tableData.get_Item("param_base").Split(';');
			for (int i = 0; i < ParamArr.Length; i++)
			{
				ParamArr[i] = string.Format(array[i], ParamArr[i]);
			}
		}
	}

	private string GetDesc()
	{
		string text = _tableData.get_Item("param_desc_config");
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(';');
			string[] array2 = new string[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				string[] array3 = array[i].Split('_');
				int num = int.Parse(array3[0]);
				int num2 = int.Parse(array3[1]);
				string text2 = array3[2];
				string text3 = ParamArr[num];
				if (text2 == "1")
				{
					text3 = (float.Parse(text3) * 100f).ToString();
				}
				else if (text2 == "2")
				{
					text3 = Mathf.Abs(float.Parse(text3)).ToString();
				}
				array2[num2] = text3;
			}
			return string.Format(_tableData.get_Item("desc"), array2);
		}
		return _tableData.get_Item("desc");
	}
}
