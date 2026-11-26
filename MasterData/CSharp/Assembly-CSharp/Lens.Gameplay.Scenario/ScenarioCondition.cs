using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Scenario;

public class ScenarioCondition
{
	private List<int> conditionTmp = new List<int>();

	public bool Check(string condition)
	{
		if (string.IsNullOrEmpty(condition))
		{
			return true;
		}
		if (condition.Contains('|'))
		{
			string[] array = condition.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				if (!CheckSingle(array[i]))
				{
					return false;
				}
			}
			return true;
		}
		return CheckSingle(condition);
	}

	public bool CheckSingle(string single)
	{
		conditionTmp.Clear();
		ParseCondition(single, conditionTmp);
		if (conditionTmp.Count > 0)
		{
			return AzurWorld.ConditionMgr.CheckCond(conditionTmp);
		}
		return true;
	}

	public bool CheckWithSaveData(int activityId, int saveId, string condition)
	{
		if (string.IsNullOrEmpty(condition))
		{
			MJLog.LogError("配置输入不对");
			return false;
		}
		string[] array = condition.Split('|');
		foreach (string text in array)
		{
			if (string.IsNullOrEmpty(text))
			{
				MJLog.LogError("配置输入不对，存在空条件");
				return false;
			}
			string[] array2 = text.Split('#');
			if (array2.Length < 2 || !int.TryParse(array2[0], out var result) || !int.TryParse(array2[1], out var result2))
			{
				MJLog.LogError("配置输入不对：{0}", text);
				return false;
			}
			if (result2 != activityId)
			{
				return false;
			}
			switch (result)
			{
			case 80009:
			{
				if (array2.Length < 4 || !int.TryParse(array2[2], out var result5) || !int.TryParse(array2[3], out var result6))
				{
					MJLog.LogError("配置输入不对，参数错误：{0}", text);
					return false;
				}
				if (!AzurWorld.scenarioManager.EndlessTrial.Data.ScenarioSaves.TryGetValue(activityId, out var value4) || !value4.ArchiveDic.TryGetValue(saveId, out var value5) || !value5.AttributeDic.TryGetValue(result5, out var value6))
				{
					return false;
				}
				if (AzurWorld.scenarioManager.DataHelper.GetAttrRank(activityId, value6.Value) < result6)
				{
					return false;
				}
				break;
			}
			case 80018:
			{
				if (array2.Length < 3 || !int.TryParse(array2[2], out var result7))
				{
					MJLog.LogError("配置输入不对，参数错误：{0}", text);
					return false;
				}
				if (!AzurWorld.scenarioManager.EndlessTrial.Data.ScenarioSaves.TryGetValue(activityId, out var value7) || !value7.ArchiveDic.TryGetValue(saveId, out var value8))
				{
					return false;
				}
				if (value8.StartingId != result7)
				{
					return false;
				}
				break;
			}
			case 80026:
			{
				if (array2.Length < 4 || !int.TryParse(array2[2], out var result3) || !int.TryParse(array2[3], out var result4))
				{
					MJLog.LogError("配置输入不对，参数错误：{0}", text);
					return false;
				}
				if (!AzurWorld.scenarioManager.EndlessTrial.Data.ScenarioSaves.TryGetValue(activityId, out var value) || !value.ArchiveDic.TryGetValue(saveId, out var value2) || !value2.AssistCharDic.TryGetValue(result3, out var value3))
				{
					return false;
				}
				if (value3.value < result4)
				{
					return false;
				}
				break;
			}
			default:
				MJLog.LogError("未实现的条件检查，ID：{0}，配置：{1}", result, text);
				return false;
			}
		}
		return true;
	}

	public bool CheckSkillUnlockCondition(int skillId)
	{
		return CheckSkillUnlockCondition(skillId, 0, 0);
	}

	public bool CheckSkillUnlockCondition(int skillId, int activityId, int saveId)
	{
		TDGameEventsCulSkillTree data = TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetData(skillId);
		if (data == null)
		{
			return false;
		}
		if (data.systemId == 60001)
		{
			return true;
		}
		if (string.IsNullOrEmpty(data.unlockcondition))
		{
			return true;
		}
		bool flag = activityId > 0 && saveId > 0;
		if (data.unlockcondition.Contains("|"))
		{
			string[] array = data.unlockcondition.Split('|');
			foreach (string condition in array)
			{
				if (flag ? CheckWithSaveData(activityId, saveId, condition) : Check(condition))
				{
					return true;
				}
			}
			return false;
		}
		if (!flag)
		{
			return Check(data.unlockcondition);
		}
		return CheckWithSaveData(activityId, saveId, data.unlockcondition);
	}

	public void ParseCondition(string s, List<int> result)
	{
		if (string.IsNullOrEmpty(s))
		{
			return;
		}
		int num = 0;
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < s.Length; i++)
		{
			char c = s.get_Chars(i);
			switch (c)
			{
			case '#':
				if (flag)
				{
					result.Add(flag2 ? (-num) : num);
					num = 0;
					flag = false;
					flag2 = false;
				}
				break;
			case '-':
				flag2 = true;
				break;
			default:
				num = num * 10 + (c - 48);
				flag = true;
				break;
			}
		}
		if (flag)
		{
			result.Add(flag2 ? (-num) : num);
		}
	}
}
