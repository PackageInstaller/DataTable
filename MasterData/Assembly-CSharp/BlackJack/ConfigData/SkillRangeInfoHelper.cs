using System;
using System.Collections.Generic;

namespace BlackJack.ConfigData;

public sealed class SkillRangeInfoHelper
{
	private static List<ConfigDataSkillRangeInfo> m_skillRangeInfos = new List<ConfigDataSkillRangeInfo>();

	public static void Init(IEnumerable<KeyValuePair<int, ConfigDataSkillRangeInfo>> _1)
	{
		foreach (KeyValuePair<int, ConfigDataSkillRangeInfo> item in _1)
		{
			m_skillRangeInfos.Add(item.Value);
		}
	}

	public static void ClearConfigDataCacheForGM()
	{
		m_skillRangeInfos.Clear();
	}

	public static SkillFormType GetCommonSkillSelectFormByAdditionalRange(SkillFormType _1, int _1)
	{
		if (_1 == 0)
		{
			return _1;
		}
		if (_1 > 0)
		{
			int num = _1 - 1;
			ConfigDataSkillRangeInfo configDataSkillRangeInfo = m_skillRangeInfos.Find((ConfigDataSkillRangeInfo configDataSkillRangeInfo3) => configDataSkillRangeInfo3.SrcSkillFromType == _1);
			int count = configDataSkillRangeInfo.SkillFormTypeTransformByAdditionalCommonSkillSelectRange.Count;
			if (count == 0)
			{
				return _1;
			}
			int index = ((num < count) ? num : (count - 1));
			return configDataSkillRangeInfo.SkillFormTypeTransformByAdditionalCommonSkillSelectRange.get_Item(index);
		}
		int num2 = Math.Abs(_1) - 1;
		ConfigDataSkillRangeInfo configDataSkillRangeInfo2 = m_skillRangeInfos.Find((ConfigDataSkillRangeInfo configDataSkillRangeInfo3) => configDataSkillRangeInfo3.SrcSkillFromType == _1);
		int count2 = configDataSkillRangeInfo2.SkillFormTypeTransformByLessCommonSkillSelectRange.Count;
		if (count2 == 0)
		{
			return _1;
		}
		int index2 = ((num2 < count2) ? num2 : (count2 - 1));
		return configDataSkillRangeInfo2.SkillFormTypeTransformByLessCommonSkillSelectRange.get_Item(index2);
	}

	public static SkillFormType GetUnCommonSkillSelectFormByAdditionalRange(SkillFormType _1, int _1)
	{
		if (_1 == 0)
		{
			return _1;
		}
		if (_1 > 0)
		{
			int num = _1 - 1;
			ConfigDataSkillRangeInfo configDataSkillRangeInfo = m_skillRangeInfos.Find((ConfigDataSkillRangeInfo configDataSkillRangeInfo3) => configDataSkillRangeInfo3.SrcSkillFromType == _1);
			int count = configDataSkillRangeInfo.SkillFormTypeTransformByAdditionalSkillSelectRange.Count;
			if (count == 0)
			{
				return _1;
			}
			int index = ((num < count) ? num : (count - 1));
			return configDataSkillRangeInfo.SkillFormTypeTransformByAdditionalSkillSelectRange.get_Item(index);
		}
		int num2 = Math.Abs(_1) - 1;
		ConfigDataSkillRangeInfo configDataSkillRangeInfo2 = m_skillRangeInfos.Find((ConfigDataSkillRangeInfo configDataSkillRangeInfo3) => configDataSkillRangeInfo3.SrcSkillFromType == _1);
		int count2 = configDataSkillRangeInfo2.SkillFormTypeTransformByLessSkillSelectRange.Count;
		if (count2 == 0)
		{
			return _1;
		}
		int index2 = ((num2 < count2) ? num2 : (count2 - 1));
		return configDataSkillRangeInfo2.SkillFormTypeTransformByLessSkillSelectRange.get_Item(index2);
	}

	public static SkillFormType GetEffectFormByAdditionalRange(SkillFormType _1, int _1)
	{
		if (_1 == 0)
		{
			return _1;
		}
		if (_1 > 0)
		{
			int num = _1 - 1;
			ConfigDataSkillRangeInfo configDataSkillRangeInfo = m_skillRangeInfos.Find((ConfigDataSkillRangeInfo configDataSkillRangeInfo3) => configDataSkillRangeInfo3.SrcSkillFromType == _1);
			int count = configDataSkillRangeInfo.SkillFormTypeTransformByAdditionalSkillEffectRange.Count;
			if (count == 0)
			{
				return _1;
			}
			int index = ((num < count) ? num : (count - 1));
			return configDataSkillRangeInfo.SkillFormTypeTransformByAdditionalSkillEffectRange.get_Item(index);
		}
		int num2 = Math.Abs(_1) - 1;
		ConfigDataSkillRangeInfo configDataSkillRangeInfo2 = m_skillRangeInfos.Find((ConfigDataSkillRangeInfo configDataSkillRangeInfo3) => configDataSkillRangeInfo3.SrcSkillFromType == _1);
		int count2 = configDataSkillRangeInfo2.SkillFormTypeTransformByLessSkillEffectRange.Count;
		if (count2 == 0)
		{
			return _1;
		}
		int index2 = ((num2 < count2) ? num2 : (count2 - 1));
		return configDataSkillRangeInfo2.SkillFormTypeTransformByLessSkillEffectRange.get_Item(index2);
	}

	public static SkillFormType GetSkillSelectFormByFixedSelectRange(SkillFormType _1, int _1, ref int _1)
	{
		if (_1 == 0)
		{
			return _1;
		}
		ConfigDataSkillRangeInfo configDataSkillRangeInfo = m_skillRangeInfos.Find((ConfigDataSkillRangeInfo configDataSkillRangeInfo2) => configDataSkillRangeInfo2.SrcSkillFromType == _1);
		int count = configDataSkillRangeInfo.SkillFormTypeTransformByFixedSelectRange.Count;
		if (count == 0)
		{
			return _1;
		}
		int num = _1 - 1;
		int num2 = ((num < count) ? num : (count - 1));
		int num3 = configDataSkillRangeInfo.SkillFormTypeTransformByFixedSelectRange.IndexOf(_1);
		if (num3 >= 0)
		{
			num2 = Math.Min(num2, num3);
			if (num2 > num3)
			{
				_1 = 1;
			}
			else if (num2 < num3)
			{
				_1 = -1;
			}
			else
			{
				_1 = 0;
			}
		}
		else
		{
			_1 = -1;
		}
		return configDataSkillRangeInfo.SkillFormTypeTransformByFixedSelectRange.get_Item(num2);
	}

	public static ConfigDataSkillRangeInfo GetSkillRangeInfoBySkillFormType(SkillFormType _1)
	{
		return m_skillRangeInfos.Find((ConfigDataSkillRangeInfo configDataSkillRangeInfo) => configDataSkillRangeInfo.SrcSkillFromType == _1);
	}
}
