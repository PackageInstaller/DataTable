using System.Collections.Generic;
using System.Text;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;

namespace HttpProto;

public static class Parser
{
	private static StringBuilder _strBuilder = new StringBuilder();

	public static void ParseJsonStr(string in_str, Dictionary<string, int> ot_result)
	{
		if (string.IsNullOrEmpty(in_str))
		{
			return;
		}
		JSONObject jSONObject = new JSONObject(in_str);
		if (jSONObject == null || !jSONObject.IsObject || jSONObject.keys == null || jSONObject.list == null || jSONObject.list.Count != jSONObject.keys.Count)
		{
			return;
		}
		for (int i = 0; i < jSONObject.keys.Count; i++)
		{
			string key = jSONObject.keys.get_Item(i);
			int value = (int)jSONObject.list.get_Item(i).n;
			if (!ot_result.ContainsKey(key))
			{
				ot_result.Add(key, value);
			}
			else
			{
				ot_result.Add(key, value);
			}
		}
	}

	public static void ParseJsonStr(string in_str, Dictionary<string, string> ot_result)
	{
		if (string.IsNullOrEmpty(in_str))
		{
			return;
		}
		JSONObject jSONObject = new JSONObject(in_str);
		if (jSONObject == null || !jSONObject.IsObject || jSONObject.keys == null || jSONObject.list == null || jSONObject.list.Count != jSONObject.keys.Count)
		{
			return;
		}
		for (int i = 0; i < jSONObject.keys.Count; i++)
		{
			string key = jSONObject.keys.get_Item(i);
			string value = "";
			if (jSONObject.list.get_Item(i).type == JSONObject.Type.NUMBER)
			{
				value = jSONObject.list.get_Item(i).i.ToString();
			}
			else if (jSONObject.list.get_Item(i).type == JSONObject.Type.STRING)
			{
				value = jSONObject.list.get_Item(i).str;
			}
			else if (jSONObject.list.get_Item(i).type == JSONObject.Type.BOOL)
			{
				value = jSONObject.list.get_Item(i).b.ToString();
			}
			if (!ot_result.ContainsKey(key))
			{
				ot_result.Add(key, value);
			}
			else
			{
				ot_result.Add(key, value);
			}
		}
	}

	public static string GetJsonStringOfCharacterSkill(int in_charId, int[] in_list)
	{
		if (in_list == null)
		{
			return "";
		}
		_strBuilder.Remove(0, _strBuilder.Length);
		_strBuilder.Append("[");
		for (int i = 0; i < in_list.Length; i++)
		{
			int num = GLMisc.GetMySkillOwnerCharacterId(in_list[i]);
			if (num == -1)
			{
				num = in_charId;
			}
			_strBuilder.Append("{\"characterid\":");
			_strBuilder.Append(num.ToString());
			_strBuilder.Append(",\"skillid\":");
			_strBuilder.Append(in_list[i].ToString());
			_strBuilder.Append("}");
			if (i != in_list.Length - 1)
			{
				_strBuilder.Append(",");
			}
		}
		_strBuilder.Append("]");
		return _strBuilder.ToString();
	}

	public static string GetJsonStringOfTaskUpdate(List<VecIntIntStrInt> in_list)
	{
		if (in_list == null)
		{
			return "";
		}
		_strBuilder.Remove(0, _strBuilder.Length);
		_strBuilder.Append("[");
		for (int i = 0; i < in_list.Count; i++)
		{
			_strBuilder.Append("{\"task_id\":");
			_strBuilder.Append(in_list.get_Item(i).a.ToString());
			_strBuilder.Append(",\"cond_list\":");
			_strBuilder.Append("[");
			_strBuilder.Append("{");
			_strBuilder.Append("\"type\":");
			_strBuilder.Append(in_list.get_Item(i).b.ToString());
			_strBuilder.Append(",\"mark\":");
			_strBuilder.Append('"');
			_strBuilder.Append(in_list.get_Item(i).c);
			_strBuilder.Append('"');
			_strBuilder.Append(",\"value\":");
			_strBuilder.Append(in_list.get_Item(i).d.ToString());
			_strBuilder.Append("}");
			_strBuilder.Append("]");
			_strBuilder.Append("}");
			if (i != in_list.Count - 1)
			{
				_strBuilder.Append(",");
			}
		}
		_strBuilder.Append("]");
		return _strBuilder.ToString();
	}

	public static string GetJsonStringOfEquipWear(List<long> in_list)
	{
		if (in_list == null)
		{
			return "";
		}
		_strBuilder.Remove(0, _strBuilder.Length);
		_strBuilder.Append("[");
		for (int i = 0; i < in_list.Count; i++)
		{
			_strBuilder.Append(in_list.get_Item(i).ToString());
			if (i != in_list.Count - 1)
			{
				_strBuilder.Append(",");
			}
		}
		_strBuilder.Append("]");
		return _strBuilder.ToString();
	}

	public static string GetJsonStringOfEquipUpgrade(List<ProtoData_Item> in_itemList)
	{
		if (in_itemList == null)
		{
			return "";
		}
		_strBuilder.Remove(0, _strBuilder.Length);
		_strBuilder.Append("[");
		for (int i = 0; i < in_itemList.Count; i++)
		{
			ProtoData_Item protoData_Item = in_itemList.get_Item(i);
			_strBuilder.Append("{");
			_strBuilder.Append("\"itemid\"");
			_strBuilder.Append(":");
			_strBuilder.Append(protoData_Item.itemId);
			_strBuilder.Append(",");
			_strBuilder.Append("\"item_num\"");
			_strBuilder.Append(":1");
			_strBuilder.Append(",");
			_strBuilder.Append("\"level\"");
			_strBuilder.Append(":");
			_strBuilder.Append(protoData_Item.level);
			_strBuilder.Append("}");
			if (i != in_itemList.Count - 1)
			{
				_strBuilder.Append(",");
			}
		}
		_strBuilder.Append("]");
		return _strBuilder.ToString();
	}

	public static string GetJsonStringOfLevelChallengeStar(List<VecInt2> in_list)
	{
		if (in_list == null)
		{
			return "";
		}
		_strBuilder.Remove(0, _strBuilder.Length);
		int count = in_list.Count;
		int num = 0;
		_strBuilder.Append("[");
		for (int i = 0; i < in_list.Count; i++)
		{
			_strBuilder.Append("{");
			_strBuilder.Append('"');
			_strBuilder.Append("id");
			_strBuilder.Append('"');
			_strBuilder.Append(":");
			_strBuilder.Append(in_list.get_Item(i).x);
			_strBuilder.Append(",");
			_strBuilder.Append('"');
			_strBuilder.Append("parameter");
			_strBuilder.Append('"');
			_strBuilder.Append(":");
			_strBuilder.Append(in_list.get_Item(i).y);
			_strBuilder.Append("}");
			num++;
			if (num != count)
			{
				_strBuilder.Append(",");
			}
		}
		_strBuilder.Append("]");
		return _strBuilder.ToString();
	}

	public static string GetJsonStringOfNewEquipUpgrade(List<VecLongInt> in_list)
	{
		if (in_list == null)
		{
			return "";
		}
		_strBuilder.Remove(0, _strBuilder.Length);
		int count = in_list.Count;
		int num = 0;
		_strBuilder.Append("[");
		for (int i = 0; i < in_list.Count; i++)
		{
			_strBuilder.Append("{");
			_strBuilder.Append('"');
			_strBuilder.Append("itemId");
			_strBuilder.Append('"');
			_strBuilder.Append(":");
			_strBuilder.Append(in_list.get_Item(i).x);
			_strBuilder.Append(",");
			_strBuilder.Append('"');
			_strBuilder.Append("itemNum");
			_strBuilder.Append('"');
			_strBuilder.Append(":");
			_strBuilder.Append(in_list.get_Item(i).y);
			_strBuilder.Append("}");
			num++;
			if (num != count)
			{
				_strBuilder.Append(",");
			}
		}
		_strBuilder.Append("]");
		return _strBuilder.ToString();
	}

	public static string GetJsonStringOfCharacterLvUpgrade(List<VecLongInt> in_list)
	{
		if (in_list == null)
		{
			return "";
		}
		_strBuilder.Remove(0, _strBuilder.Length);
		int count = in_list.Count;
		int num = 0;
		_strBuilder.Append("[");
		for (int i = 0; i < in_list.Count; i++)
		{
			_strBuilder.Append("{");
			_strBuilder.Append('"');
			_strBuilder.Append("itemId");
			_strBuilder.Append('"');
			_strBuilder.Append(":");
			_strBuilder.Append(in_list.get_Item(i).x);
			_strBuilder.Append(",");
			_strBuilder.Append('"');
			_strBuilder.Append("itemNum");
			_strBuilder.Append('"');
			_strBuilder.Append(":");
			_strBuilder.Append(in_list.get_Item(i).y);
			_strBuilder.Append("}");
			num++;
			if (num != count)
			{
				_strBuilder.Append(",");
			}
		}
		_strBuilder.Append("]");
		return _strBuilder.ToString();
	}

	public static string GetJsonStringOfNewEquipAwake(List<VecLongInt> in_list)
	{
		if (in_list == null)
		{
			return "";
		}
		_strBuilder.Remove(0, _strBuilder.Length);
		int count = in_list.Count;
		int num = 0;
		_strBuilder.Append("[");
		for (int i = 0; i < in_list.Count; i++)
		{
			_strBuilder.Append("{");
			_strBuilder.Append('"');
			_strBuilder.Append("itemId");
			_strBuilder.Append('"');
			_strBuilder.Append(":");
			_strBuilder.Append(in_list.get_Item(i).x);
			_strBuilder.Append(",");
			_strBuilder.Append('"');
			_strBuilder.Append("itemNum");
			_strBuilder.Append('"');
			_strBuilder.Append(":");
			_strBuilder.Append(in_list.get_Item(i).y);
			_strBuilder.Append("}");
			num++;
			if (num != count)
			{
				_strBuilder.Append(",");
			}
		}
		_strBuilder.Append("]");
		return _strBuilder.ToString();
	}

	public static string GetJsonStringOfDecomposeList(List<VecLongInt> in_list)
	{
		if (in_list == null)
		{
			return "";
		}
		_strBuilder.Remove(0, _strBuilder.Length);
		int count = in_list.Count;
		int num = 0;
		_strBuilder.Append("[");
		for (int i = 0; i < in_list.Count; i++)
		{
			_strBuilder.Append("{");
			_strBuilder.Append('"');
			_strBuilder.Append("itemId");
			_strBuilder.Append('"');
			_strBuilder.Append(":");
			_strBuilder.Append(in_list.get_Item(i).x);
			_strBuilder.Append(",");
			_strBuilder.Append('"');
			_strBuilder.Append("itemNum");
			_strBuilder.Append('"');
			_strBuilder.Append(":");
			_strBuilder.Append(in_list.get_Item(i).y);
			_strBuilder.Append("}");
			num++;
			if (num != count)
			{
				_strBuilder.Append(",");
			}
		}
		_strBuilder.Append("]");
		return _strBuilder.ToString();
	}

	public static string GetJsonStringOfAddItemsList(List<VecInt2> in_list)
	{
		if (in_list == null)
		{
			return "";
		}
		_strBuilder.Remove(0, _strBuilder.Length);
		int count = in_list.Count;
		int num = 0;
		_strBuilder.Append("[");
		for (int i = 0; i < in_list.Count; i++)
		{
			_strBuilder.Append("{");
			_strBuilder.Append('"');
			_strBuilder.Append("itemId");
			_strBuilder.Append('"');
			_strBuilder.Append(":");
			_strBuilder.Append(in_list.get_Item(i).x);
			_strBuilder.Append(",");
			_strBuilder.Append('"');
			_strBuilder.Append("itemNum");
			_strBuilder.Append('"');
			_strBuilder.Append(":");
			_strBuilder.Append(in_list.get_Item(i).y);
			_strBuilder.Append("}");
			num++;
			if (num != count)
			{
				_strBuilder.Append(",");
			}
		}
		_strBuilder.Append("]");
		return _strBuilder.ToString();
	}

	public static string GetJsonStringOfList(List<int> in_list)
	{
		if (in_list == null)
		{
			return "";
		}
		_strBuilder.Remove(0, _strBuilder.Length);
		int count = in_list.Count;
		int num = 0;
		_strBuilder.Append("[");
		for (int i = 0; i < in_list.Count; i++)
		{
			_strBuilder.Append(in_list.get_Item(i));
			num++;
			if (num != count)
			{
				_strBuilder.Append(",");
			}
		}
		_strBuilder.Append("]");
		return _strBuilder.ToString();
	}

	public static string GetJsonStringOfList(List<long> in_list)
	{
		if (in_list == null)
		{
			return "";
		}
		_strBuilder.Remove(0, _strBuilder.Length);
		int count = in_list.Count;
		int num = 0;
		_strBuilder.Append("[");
		for (int i = 0; i < in_list.Count; i++)
		{
			_strBuilder.Append(in_list.get_Item(i));
			num++;
			if (num != count)
			{
				_strBuilder.Append(",");
			}
		}
		_strBuilder.Append("]");
		return _strBuilder.ToString();
	}

	public static string GetJsonStringOfCharacterArray(int[] in_list)
	{
		if (in_list == null)
		{
			return "";
		}
		_strBuilder.Remove(0, _strBuilder.Length);
		int num = in_list.Length;
		int num2 = 0;
		_strBuilder.Append("[");
		for (int i = 0; i < in_list.Length; i++)
		{
			_strBuilder.Append(in_list[i]);
			num2++;
			if (num2 != num)
			{
				_strBuilder.Append(",");
			}
		}
		_strBuilder.Append("]");
		return _strBuilder.ToString();
	}

	public static string GetJsonStringOfMessageStep(ProtoData_Message_step step)
	{
		if (step == null)
		{
			return "";
		}
		_strBuilder.Remove(0, _strBuilder.Length);
		_strBuilder.Append("{");
		_strBuilder.Append('"');
		_strBuilder.Append("id");
		_strBuilder.Append('"');
		_strBuilder.Append(':');
		_strBuilder.Append(step.id);
		_strBuilder.Append(',');
		_strBuilder.Append('"');
		_strBuilder.Append("option");
		_strBuilder.Append('"');
		_strBuilder.Append(':');
		_strBuilder.Append(step.option);
		_strBuilder.Append(',');
		_strBuilder.Append('"');
		_strBuilder.Append("index");
		_strBuilder.Append('"');
		_strBuilder.Append(':');
		_strBuilder.Append(step.index);
		_strBuilder.Append("}");
		return _strBuilder.ToString();
	}
}
