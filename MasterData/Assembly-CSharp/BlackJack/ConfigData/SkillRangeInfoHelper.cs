using System;
using System.Collections.Generic;

namespace BlackJack.ConfigData;

public sealed class SkillRangeInfoHelper
{
	private static List<ConfigDataSkillRangeInfo> m_skillRangeInfos = new List<ConfigDataSkillRangeInfo>();

	public static void Init(IEnumerable<KeyValuePair<int, ConfigDataSkillRangeInfo>> p1)
	{
		foreach (KeyValuePair<int, ConfigDataSkillRangeInfo> item in p1)
		{
			m_skillRangeInfos.Add(item.Value);
		}
	}

	public static void ClearConfigDataCacheForGM()
	{
		m_skillRangeInfos.Clear();
	}

	public static SkillFormType GetCommonSkillSelectFormByAdditionalRange(SkillFormType p1, int p2)
	{
		if (p2 == 0)
		{
			return p1;
		}
		if (p2 > 0)
		{
			int num = p2 - 1;
			ConfigDataSkillRangeInfo configDataSkillRangeInfo = m_skillRangeInfos.Find((ConfigDataSkillRangeInfo configDataSkillRangeInfo3) => configDataSkillRangeInfo3.SrcSkillFromType == p1);
			int count = configDataSkillRangeInfo.SkillFormTypeTransformByAdditionalCommonSkillSelectRange.Count;
			if (count == 0)
			{
				return p1;
			}
			int index = ((num < count) ? num : (count - 1));
			return configDataSkillRangeInfo.SkillFormTypeTransformByAdditionalCommonSkillSelectRange.get_Item(index);
		}
		int num2 = Math.Abs(p2) - 1;
		ConfigDataSkillRangeInfo configDataSkillRangeInfo2 = m_skillRangeInfos.Find((ConfigDataSkillRangeInfo configDataSkillRangeInfo3) => configDataSkillRangeInfo3.SrcSkillFromType == p1);
		int count2 = configDataSkillRangeInfo2.SkillFormTypeTransformByLessCommonSkillSelectRange.Count;
		if (count2 == 0)
		{
			return p1;
		}
		int index2 = ((num2 < count2) ? num2 : (count2 - 1));
		return configDataSkillRangeInfo2.SkillFormTypeTransformByLessCommonSkillSelectRange.get_Item(index2);
	}

	public static SkillFormType GetUnCommonSkillSelectFormByAdditionalRange(SkillFormType p1, int p2)
	{
		if (p2 == 0)
		{
			return p1;
		}
		if (p2 > 0)
		{
			int num = p2 - 1;
			ConfigDataSkillRangeInfo configDataSkillRangeInfo = m_skillRangeInfos.Find((ConfigDataSkillRangeInfo configDataSkillRangeInfo3) => configDataSkillRangeInfo3.SrcSkillFromType == p1);
			int count = configDataSkillRangeInfo.SkillFormTypeTransformByAdditionalSkillSelectRange.Count;
			if (count == 0)
			{
				return p1;
			}
			int index = ((num < count) ? num : (count - 1));
			return configDataSkillRangeInfo.SkillFormTypeTransformByAdditionalSkillSelectRange.get_Item(index);
		}
		int num2 = Math.Abs(p2) - 1;
		ConfigDataSkillRangeInfo configDataSkillRangeInfo2 = m_skillRangeInfos.Find((ConfigDataSkillRangeInfo configDataSkillRangeInfo3) => configDataSkillRangeInfo3.SrcSkillFromType == p1);
		int count2 = configDataSkillRangeInfo2.SkillFormTypeTransformByLessSkillSelectRange.Count;
		if (count2 == 0)
		{
			return p1;
		}
		int index2 = ((num2 < count2) ? num2 : (count2 - 1));
		return configDataSkillRangeInfo2.SkillFormTypeTransformByLessSkillSelectRange.get_Item(index2);
	}

	public static SkillFormType GetEffectFormByAdditionalRange(SkillFormType p1, int p2)
	{
		if (p2 == 0)
		{
			return p1;
		}
		if (p2 > 0)
		{
			int num = p2 - 1;
			ConfigDataSkillRangeInfo configDataSkillRangeInfo = m_skillRangeInfos.Find((ConfigDataSkillRangeInfo configDataSkillRangeInfo3) => configDataSkillRangeInfo3.SrcSkillFromType == p1);
			int count = configDataSkillRangeInfo.SkillFormTypeTransformByAdditionalSkillEffectRange.Count;
			if (count == 0)
			{
				return p1;
			}
			int index = ((num < count) ? num : (count - 1));
			return configDataSkillRangeInfo.SkillFormTypeTransformByAdditionalSkillEffectRange.get_Item(index);
		}
		int num2 = Math.Abs(p2) - 1;
		ConfigDataSkillRangeInfo configDataSkillRangeInfo2 = m_skillRangeInfos.Find((ConfigDataSkillRangeInfo configDataSkillRangeInfo3) => configDataSkillRangeInfo3.SrcSkillFromType == p1);
		int count2 = configDataSkillRangeInfo2.SkillFormTypeTransformByLessSkillEffectRange.Count;
		if (count2 == 0)
		{
			return p1;
		}
		int index2 = ((num2 < count2) ? num2 : (count2 - 1));
		return configDataSkillRangeInfo2.SkillFormTypeTransformByLessSkillEffectRange.get_Item(index2);
	}

	public static SkillFormType GetSkillSelectFormByFixedSelectRange(SkillFormType p1, int p2, ref int p3)
	{
		if (p2 == 0)
		{
			return p1;
		}
		ConfigDataSkillRangeInfo configDataSkillRangeInfo = m_skillRangeInfos.Find((ConfigDataSkillRangeInfo configDataSkillRangeInfo2) => configDataSkillRangeInfo2.SrcSkillFromType == p1);
		int count = configDataSkillRangeInfo.SkillFormTypeTransformByFixedSelectRange.Count;
		if (count == 0)
		{
			return p1;
		}
		int num = p2 - 1;
		int num2 = ((num < count) ? num : (count - 1));
		int num3 = configDataSkillRangeInfo.SkillFormTypeTransformByFixedSelectRange.IndexOf(p1);
		if (num3 >= 0)
		{
			num2 = Math.Min(num2, num3);
			if (num2 > num3)
			{
				p3 = 1;
			}
			else if (num2 < num3)
			{
				p3 = -1;
			}
			else
			{
				p3 = 0;
			}
		}
		else
		{
			p3 = -1;
		}
		return configDataSkillRangeInfo.SkillFormTypeTransformByFixedSelectRange.get_Item(num2);
	}

	public static ConfigDataSkillRangeInfo GetSkillRangeInfoBySkillFormType(SkillFormType p1)
	{
		return m_skillRangeInfos.Find((ConfigDataSkillRangeInfo configDataSkillRangeInfo) => configDataSkillRangeInfo.SrcSkillFromType == p1);
	}
}
