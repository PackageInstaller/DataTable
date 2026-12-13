using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SkillUIInfo
{
	public int m_skillId;

	public int m_skillCost;

	public SkillTypeEnum m_skillType;

	public string m_name;

	public string m_desc;

	public string m_icon;

	public string m_typeValue;

	public string m_cdValue;

	public string m_selectRangleValue;

	public string m_rangeValue;

	public SkillUIInfo(int _1, SkillTypeEnum _1)
	{
		_0024vSb(_1, _1);
	}

	public void _0024vSb(int _1, SkillTypeEnum _1)
	{
		m_skillId = _1;
		m_skillType = _1;
		if (m_skillType == SkillTypeEnum.PositiveSkill)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_skillId);
			if (configDataSkillInfo != null)
			{
				m_name = ConfigDataUtils._0024kGb(configDataSkillInfo.NameStrKey);
				m_icon = configDataSkillInfo.Icon;
				m_skillCost = configDataSkillInfo.SkillPointsCost;
			}
			if (configDataSkillInfo == null)
			{
				return;
			}
			m_desc = ConfigDataUtils._0024kGb(configDataSkillInfo.SkillDescStrKey);
			m_typeValue = ConfigDataUtils._0024kGb(configDataSkillInfo.SkillTypeDescStrKey);
			m_cdValue = ((configDataSkillInfo.SkillCD != 0) ? (configDataSkillInfo.SkillCD + ConfigDataUtils._0024KGb(StringTableId.StringTableId_TurnTip)) : "-");
			ConfigDataSkillRangeInfo configDataSkillRangeInfo = null;
			foreach (KeyValuePair<int, ConfigDataSkillRangeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSkillRangeInfo())
			{
				if (item.Value.SrcSkillFromType == configDataSkillInfo.GridSelectFormType)
				{
					configDataSkillRangeInfo = item.Value;
					break;
				}
			}
			if (configDataSkillRangeInfo != null)
			{
				m_selectRangleValue = ConfigDataUtils._0024kGb(configDataSkillRangeInfo.SkillSelectRangeStrKey);
			}
			foreach (KeyValuePair<int, ConfigDataSkillRangeInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataSkillRangeInfo())
			{
				if (item2.Value.SrcSkillFromType == configDataSkillInfo.CastAreaFormType)
				{
					configDataSkillRangeInfo = item2.Value;
					break;
				}
			}
			if (configDataSkillRangeInfo != null)
			{
				m_rangeValue = ConfigDataUtils._0024kGb(configDataSkillRangeInfo.SkillEffectRangeStrKey);
			}
		}
		else if (m_skillType == SkillTypeEnum.PassiveSkill)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(m_skillId);
			if (configDataPassiveSkillInfo != null)
			{
				m_skillCost = configDataPassiveSkillInfo.SkillPointsCost;
				m_name = ConfigDataUtils._0024kGb(configDataPassiveSkillInfo.NameStrKey);
				m_icon = configDataPassiveSkillInfo.Icon;
				m_desc = ConfigDataUtils._0024kGb(configDataPassiveSkillInfo.DescStrKey);
				m_typeValue = ConfigDataUtils._0024kGb(configDataPassiveSkillInfo.SkillTypeDescStrKey);
				m_cdValue = "-";
				m_selectRangleValue = "-";
				m_rangeValue = "-";
			}
		}
	}

	public static string _0024VSb(int _1, SkillTypeEnum _1)
	{
		switch (_1)
		{
		case SkillTypeEnum.PositiveSkill:
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
			if (configDataSkillInfo == null)
			{
				return string.Empty;
			}
			return configDataSkillInfo.Icon;
		}
		case SkillTypeEnum.PassiveSkill:
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
			if (configDataPassiveSkillInfo == null)
			{
				return string.Empty;
			}
			return configDataPassiveSkillInfo.Icon;
		}
		default:
			return string.Empty;
		}
	}
}
