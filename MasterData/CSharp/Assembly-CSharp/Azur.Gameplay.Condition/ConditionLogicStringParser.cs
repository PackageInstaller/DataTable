using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;

namespace Azur.Gameplay.Condition;

public static class ConditionLogicStringParser
{
	public static ConditionData ParseLogicString(string logicStr)
	{
		if (string.IsNullOrWhiteSpace(logicStr))
		{
			return null;
		}
		string text = logicStr.Trim();
		if (text.Length == 0)
		{
			return null;
		}
		try
		{
			if (text.IndexOf('(') < 0 && text.IndexOf("&&", StringComparison.Ordinal) < 0 && text.IndexOf("||", StringComparison.Ordinal) < 0 && text.IndexOf('!') < 0)
			{
				return ParseBareTuple(text);
			}
			int i = 0;
			ConditionData result = ParseOr(ref i, logicStr);
			SkipSpace(ref i, logicStr);
			if (i < logicStr.Length)
			{
				return null;
			}
			return result;
		}
		catch
		{
			return null;
		}
	}

	public static List<int> FindFirstConditionParams(string logicStr, ECondType condType)
	{
		ConditionData conditionData = ParseLogicString(logicStr);
		if (conditionData == null)
		{
			return null;
		}
		try
		{
			return FindFirstConditionParamsInTree(conditionData, condType);
		}
		finally
		{
			conditionData.OnReset();
			PoolManager.Instance.FastRecycle(conditionData);
		}
	}

	private static List<int> FindFirstConditionParamsInTree(ConditionData data, ECondType condType)
	{
		if (data == null)
		{
			return null;
		}
		if (data.IsLogicCondition && data.SubConditionDataList != null)
		{
			foreach (ConditionData subConditionData in data.SubConditionDataList)
			{
				List<int> list = FindFirstConditionParamsInTree(subConditionData, condType);
				if (list != null)
				{
					return list;
				}
			}
			return null;
		}
		if (!data.IsLogicCondition && data.EWorldConditionType == condType && data.ParamList != null && data.ParamList.Count > 0)
		{
			return new List<int>(data.ParamList);
		}
		return null;
	}

	private static ConditionData ParseBareTuple(string s)
	{
		List<int> resultList = AzurCollectionPool<List<int>, int>.Get();
		try
		{
			char splitChar = ((s.IndexOf('#') >= 0) ? '#' : '\0');
			s.ToListIntCustom(ref resultList, splitChar);
			if (resultList.Count == 0)
			{
				return null;
			}
			ConditionData conditionData = PoolManager.Instance.FastGet<ConditionData>();
			conditionData.InitWorldCondition((ECondType)resultList.get_Item(0));
			conditionData.InitParams(resultList, skipFirst: false);
			return conditionData;
		}
		finally
		{
			AzurCollectionPool<List<int>, int>.Release(resultList);
		}
	}

	private static void SkipSpace(ref int i, string s)
	{
		while (i < s.Length && char.IsWhiteSpace(s.get_Chars(i)))
		{
			i++;
		}
	}

	private static bool Peek(ref int i, string s, string token)
	{
		SkipSpace(ref i, s);
		if (i + token.Length > s.Length)
		{
			return false;
		}
		for (int j = 0; j < token.Length; j++)
		{
			if (s.get_Chars(i + j) != token.get_Chars(j))
			{
				return false;
			}
		}
		return true;
	}

	private static bool Consume(ref int i, string s, string token)
	{
		if (!Peek(ref i, s, token))
		{
			return false;
		}
		i += token.Length;
		return true;
	}

	private static ConditionData ParseOr(ref int i, string s)
	{
		ConditionData conditionData = ParseAnd(ref i, s);
		SkipSpace(ref i, s);
		if (!Peek(ref i, s, "||"))
		{
			return conditionData;
		}
		ConditionData conditionData2 = PoolManager.Instance.FastGet<ConditionData>();
		conditionData2.InitLogicCondition(ELogicConditionType.Or);
		conditionData2.AddSubConditionData(conditionData);
		while (Consume(ref i, s, "||"))
		{
			conditionData2.AddSubConditionData(ParseAnd(ref i, s));
			if (!Peek(ref i, s, "||"))
			{
				break;
			}
		}
		return conditionData2;
	}

	private static ConditionData ParseAnd(ref int i, string s)
	{
		ConditionData conditionData = ParsePrimary(ref i, s);
		SkipSpace(ref i, s);
		if (!Peek(ref i, s, "&&"))
		{
			return conditionData;
		}
		ConditionData conditionData2 = PoolManager.Instance.FastGet<ConditionData>();
		conditionData2.InitLogicCondition(ELogicConditionType.And);
		conditionData2.AddSubConditionData(conditionData);
		while (Consume(ref i, s, "&&"))
		{
			conditionData2.AddSubConditionData(ParsePrimary(ref i, s));
			if (!Peek(ref i, s, "&&"))
			{
				break;
			}
		}
		return conditionData2;
	}

	private static ConditionData ParsePrimary(ref int i, string s)
	{
		SkipSpace(ref i, s);
		if (i >= s.Length)
		{
			throw new Exception("Unexpected end");
		}
		if (s.get_Chars(i) == '!')
		{
			i++;
			ConditionData subConditionData = ParsePrimary(ref i, s);
			ConditionData conditionData = PoolManager.Instance.FastGet<ConditionData>();
			conditionData.InitLogicCondition(ELogicConditionType.Not);
			conditionData.AddSubConditionData(subConditionData);
			return conditionData;
		}
		if (char.IsDigit(s.get_Chars(i)))
		{
			int num = i;
			while (i < s.Length && s.get_Chars(i) != ')' && !IsOperatorStart(i, s))
			{
				i++;
			}
			return ParseBareTuple(s.Substring(num, i - num).Trim());
		}
		if (s.get_Chars(i) != '(')
		{
			throw new Exception("Expected '(', '!' or digit");
		}
		i++;
		SkipSpace(ref i, s);
		if (i >= s.Length)
		{
			throw new Exception("Unexpected end");
		}
		if (s.get_Chars(i) == '-' || char.IsDigit(s.get_Chars(i)))
		{
			int num2 = i;
			while (i < s.Length && s.get_Chars(i) != ')')
			{
				i++;
			}
			string value = s.Substring(num2, i - num2);
			List<int> resultList = AzurCollectionPool<List<int>, int>.Get();
			try
			{
				value.ToListIntCustom(ref resultList);
				if (resultList.Count == 0)
				{
					throw new Exception("Empty tuple");
				}
				SkipSpace(ref i, s);
				if (i >= s.Length || s.get_Chars(i) != ')')
				{
					throw new Exception("Expected ')' after tuple");
				}
				i++;
				ConditionData conditionData2 = PoolManager.Instance.FastGet<ConditionData>();
				conditionData2.InitWorldCondition((ECondType)resultList.get_Item(0));
				conditionData2.InitParams(resultList, skipFirst: false);
				return conditionData2;
			}
			finally
			{
				AzurCollectionPool<List<int>, int>.Release(resultList);
			}
		}
		ConditionData result = ParseOr(ref i, s);
		SkipSpace(ref i, s);
		if (i >= s.Length || s.get_Chars(i) != ')')
		{
			throw new Exception("Expected ')' after expression");
		}
		i++;
		return result;
	}

	private static bool IsOperatorStart(int i, string s)
	{
		if (i + 1 >= s.Length)
		{
			return false;
		}
		if (s.get_Chars(i) != '|' || s.get_Chars(i + 1) != '|')
		{
			if (s.get_Chars(i) == '&')
			{
				return s.get_Chars(i + 1) == '&';
			}
			return false;
		}
		return true;
	}
}
