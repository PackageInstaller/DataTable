using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SkillDescItemUIController : SKillDescItemBase
{
	private int m_skillId;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_gmButton;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_icon;

	[AutoBind("./IconImage/Times", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_times;

	[AutoBind("./IconImage/Times/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_timesText;

	[AutoBind("./NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillName;

	[AutoBind("./ScrollRect/ViewPort/Desc/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected UnderscoreLinkText m_skillDesc;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_skillTypeUIState;

	[AutoBind("./IconImage/State", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_skillStateUIState;

	[AutoBind("./IconImage/State/CD1/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_cd1;

	[AutoBind("./IconImage/State/CD2/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_cd2;

	[AutoBind("./NameGroup/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_costGroupState;

	[AutoBind("./PropertyGroup/Category/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillTypeValue;

	[AutoBind("./PropertyGroup/CD/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillCdValue;

	[AutoBind("./PropertyGroup/SkillSelectRange/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillSelectRangeValue;

	[AutoBind("./PropertyGroup/SkillRange/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillRangeValue;

	[AutoBind("./IconImage/AngerPointRoot/SkillEnergyGroup2", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_skillEnergyGroup2;

	[AutoBind("./IconImage/AngerPointRoot/SkillEnergyGroup3", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_skillEnergyGroup3;

	[AutoBind("./IconImage/AngerPointRoot/SkillEnergyGroup4", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_skillEnergyGroup4;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skillDesc.OnLinkClick.RemoveAllListeners();
		m_skillDesc.OnLinkClick.AddListener(EventOnClickLinkText);
	}

	public override void Clear()
	{
		base.Clear();
		m_skillDesc.OnLinkClick.RemoveAllListeners();
	}

	public void Close()
	{
		gameObject.SetActiveSafely(p2: false);
	}

	public void UpdatePassiveSkillInfo(ISkill p1, int p2, bool p3, bool p4, BattleActorInfo p5)
	{
		if (p1 != null)
		{
			m_skillId = p1._0024wtC();
			gameObject.SetActiveSafely(p2: true);
			m_skillTypeUIState.SetToUIStateExtra("PassiveSkill");
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(m_skillId);
			if (configDataPassiveSkillInfo != null)
			{
				UpdateSkillName(m_skillName, ConfigDataUtils._0024Shb(configDataPassiveSkillInfo.NameStrKey));
				string p6 = ConfigDataUtils._0024Shb(configDataPassiveSkillInfo.DescStrKey);
				UpdateSkillDesc(m_skillDesc, p6);
				UpdateSkillIcon(m_icon, configDataPassiveSkillInfo.Icon, p5);
				m_skillTypeValue.text = ConfigDataUtils._0024Shb(configDataPassiveSkillInfo.SkillTypeDescStrKey);
				m_skillCdValue.text = "-";
				m_skillSelectRangeValue.text = "-";
				m_skillRangeValue.text = "-";
				UpdateSkillCdInfo(m_cd2, p2, "CD2", p1);
				UpdateSkillCastPointInfo(p4, configDataPassiveSkillInfo.SkillPointsCost);
				UpdateSkillEnergyState(p1._0024aTC(), p1._0024khA(), p1._0024KhA());
				UpdateSkillSwapInfo(configDataPassiveSkillInfo.SkillSwap);
			}
		}
	}

	public void UpdatePassiveSkillInfoWithId(int p1, int p2, bool p3, bool p4, BattleActorInfo p5)
	{
		m_skillId = p1;
		gameObject.SetActiveSafely(p2: true);
		m_skillTypeUIState.SetToUIStateExtra("PassiveSkill");
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p1);
		if (configDataPassiveSkillInfo != null)
		{
			UpdateSkillName(m_skillName, ConfigDataUtils._0024Shb(configDataPassiveSkillInfo.NameStrKey));
			string p6 = ConfigDataUtils._0024Shb(configDataPassiveSkillInfo.DescStrKey);
			UpdateSkillDesc(m_skillDesc, p6);
			UpdateSkillIcon(m_icon, configDataPassiveSkillInfo.Icon, p5);
			m_skillTypeValue.text = ConfigDataUtils._0024Shb(configDataPassiveSkillInfo.SkillTypeDescStrKey);
			m_skillCdValue.text = "-";
			m_skillSelectRangeValue.text = "-";
			m_skillRangeValue.text = "-";
			UpdateSkillCdInfo(m_cd2, p2, "CD2");
			UpdateSkillCastPointInfo(p4, configDataPassiveSkillInfo.SkillPointsCost);
			UpdateSkillEnergyState(p1: false, 0, 0);
			UpdateSkillSwapInfo(configDataPassiveSkillInfo.SkillSwap);
		}
	}

	public void UpdatePositiveSkillInfo(ISkill p1, int p2, bool p3, bool p4, BattleActorInfo p5)
	{
		if (p1 == null)
		{
			return;
		}
		gameObject.SetActiveSafely(p2: true);
		m_skillTypeUIState.SetToUIStateExtra("PositiveSkill");
		m_skillId = p1._0024wtC();
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_skillId);
		if (configDataSkillInfo == null)
		{
			return;
		}
		SkillFormType skillFormType = configDataSkillInfo.GridSelectFormType;
		SkillFormType skillFormType2 = configDataSkillInfo.CastAreaFormType;
		Color p6 = m_skillSelectRangeValue.color;
		Color p7 = m_skillRangeValue.color;
		if (p1 is ActorSkillBase actorSkillBase)
		{
			SkillFormType skillFormType3 = actorSkillBase._0024HEA();
			if (skillFormType != skillFormType3)
			{
				if (skillFormType3 > skillFormType)
				{
					p6 = Color.green;
				}
				else if (skillFormType3 < skillFormType)
				{
					p6 = Color.red;
				}
				skillFormType = skillFormType3;
			}
			if (!actorSkillBase._0024FCA())
			{
				int num = (int)(long)actorSkillBase._0024vdA();
				SkillFormType effectFormByAdditionalRange = SkillRangeInfoHelper.GetEffectFormByAdditionalRange(skillFormType2, num);
				if (skillFormType2 != effectFormByAdditionalRange)
				{
					if (num > 0)
					{
						p7 = Color.green;
					}
					else if (num < 0)
					{
						p7 = Color.red;
					}
					skillFormType2 = effectFormByAdditionalRange;
				}
			}
		}
		UpdateSkillName(m_skillName, ConfigDataUtils._0024Shb(configDataSkillInfo.NameStrKey));
		string p8 = ConfigDataUtils._0024Shb(configDataSkillInfo.SkillDescStrKey);
		UpdateSkillDesc(m_skillDesc, p8);
		UpdateSkillIcon(m_icon, configDataSkillInfo.Icon, p5);
		m_skillTypeValue.text = ConfigDataUtils._0024Shb(configDataSkillInfo.SkillTypeDescStrKey);
		m_skillCdValue.text = $"{configDataSkillInfo.SkillCD}{ConfigDataUtils._0024thb(StringTableId.StringTableId_TurnTip)}";
		UpdateSkillCdInfo(m_cd1, p2, "CD1", p1);
		UpdateSkillRangeInfo(skillFormType, p6, skillFormType2, p7, p3);
		UpdateSkillCastPointInfo(p4, configDataSkillInfo.SkillPointsCost);
		UpdateSkillEnergyState(p1._0024aTC(), p1._0024khA(), p1._0024KhA());
		UpdateSkillSwapInfo(configDataSkillInfo.SkillSwap);
	}

	public void UpdatePositiveSkillInfoWithId(int p1, int p2, bool p3, bool p4, BattleActorInfo p5)
	{
		m_skillId = p1;
		gameObject.SetActiveSafely(p2: true);
		m_skillTypeUIState.SetToUIStateExtra("PositiveSkill");
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1);
		if (configDataSkillInfo != null)
		{
			UpdateSkillName(m_skillName, ConfigDataUtils._0024Shb(configDataSkillInfo.NameStrKey));
			string p6 = ConfigDataUtils._0024Shb(configDataSkillInfo.SkillDescStrKey);
			UpdateSkillDesc(m_skillDesc, p6);
			UpdateSkillIcon(m_icon, configDataSkillInfo.Icon, p5);
			m_skillTypeValue.text = ConfigDataUtils._0024Shb(configDataSkillInfo.SkillTypeDescStrKey);
			m_skillCdValue.text = $"{configDataSkillInfo.SkillCD}{ConfigDataUtils._0024thb(StringTableId.StringTableId_TurnTip)}";
			UpdateSkillCdInfo(m_cd1, p2, "CD1");
			SkillFormType gridSelectFormType = configDataSkillInfo.GridSelectFormType;
			SkillFormType castAreaFormType = configDataSkillInfo.CastAreaFormType;
			Color color = m_skillSelectRangeValue.color;
			Color color2 = m_skillRangeValue.color;
			UpdateSkillRangeInfo(gridSelectFormType, color, castAreaFormType, color2, p3);
			UpdateSkillCastPointInfo(p4, configDataSkillInfo.SkillPointsCost);
			UpdateSkillEnergyState(p1: false, 0, 0);
			UpdateSkillSwapInfo(configDataSkillInfo.SkillSwap);
		}
	}

	private void UpdateSkillRangeInfo(SkillFormType p1, Color p2, SkillFormType p3, Color p4, bool p5)
	{
		m_skillSelectRangeValue.text = "-";
		m_skillRangeValue.text = "-";
		Dictionary<int, ConfigDataSkillRangeInfo> allConfigDataSkillRangeInfo = ConfigDataLoader.Instance.GetAllConfigDataSkillRangeInfo();
		bool flag = false;
		bool flag2 = false;
		foreach (KeyValuePair<int, ConfigDataSkillRangeInfo> item in allConfigDataSkillRangeInfo)
		{
			if (!flag && item.Value.SrcSkillFromType == p1)
			{
				flag = true;
				string p6 = (p5 ? item.Value.BossSkillSelectRangeStrKey : item.Value.SkillSelectRangeStrKey);
				m_skillSelectRangeValue.text = UIUtility.AddColorTag(ConfigDataUtils._0024Shb(p6), p2);
				if (flag2)
				{
					break;
				}
			}
			if (!flag2 && item.Value.SrcSkillFromType == p3)
			{
				flag2 = true;
				string p7 = (p5 ? item.Value.BossSkillEffectRangeStrKey : item.Value.SkillEffectRangeStrKey);
				m_skillRangeValue.text = UIUtility.AddColorTag(ConfigDataUtils._0024Shb(p7), p4);
				if (flag)
				{
					break;
				}
			}
		}
	}

	private void UpdateSkillCastPointInfo(bool p1, int p2)
	{
		if (p1 && p2 > 0)
		{
			m_costGroupState.SetToUIStateExtra(p2.ToString());
			m_costGroupState.SetActiveSafely(p2: true);
		}
		else
		{
			m_costGroupState.SetActiveSafely(p2: false);
		}
	}

	private void UpdateSkillEnergyState(bool p1, int p2, int p3)
	{
		if (p1)
		{
			switch (p3)
			{
			case 2:
				m_skillEnergyGroup3.SetToUIStateExtra("None", p2: true, p3: false);
				m_skillEnergyGroup4.SetToUIStateExtra("None", p2: true, p3: false);
				m_skillEnergyGroup2.SetToUIStateExtra(p2.ToString(), p2: true, p3: false);
				break;
			case 3:
				m_skillEnergyGroup2.SetToUIStateExtra("None", p2: true, p3: false);
				m_skillEnergyGroup4.SetToUIStateExtra("None", p2: true, p3: false);
				m_skillEnergyGroup3.SetToUIStateExtra(p2.ToString(), p2: true, p3: false);
				break;
			case 4:
				m_skillEnergyGroup2.SetToUIStateExtra("None", p2: true, p3: false);
				m_skillEnergyGroup3.SetToUIStateExtra("None", p2: true, p3: false);
				m_skillEnergyGroup4.SetToUIStateExtra(p2.ToString(), p2: true, p3: false);
				break;
			default:
				m_skillEnergyGroup2.SetToUIStateExtra("None", p2: true, p3: false);
				m_skillEnergyGroup3.SetToUIStateExtra("None", p2: true, p3: false);
				m_skillEnergyGroup4.SetToUIStateExtra("None", p2: true, p3: false);
				break;
			}
		}
		else
		{
			m_skillEnergyGroup2.SetToUIStateExtra("None", p2: true, p3: false);
			m_skillEnergyGroup3.SetToUIStateExtra("None", p2: true, p3: false);
			m_skillEnergyGroup4.SetToUIStateExtra("None", p2: true, p3: false);
		}
	}

	private void UpdateSkillCdInfo(Text p1, int p2, string p3)
	{
		UpdateSkillCdInfo(p1, p2, p3, null);
	}

	private void UpdateSkillCdInfo(Text p1, int p2, string p3, ISkill p4)
	{
		if (p2 > 0)
		{
			m_skillStateUIState.SetToUIStateExtra(p3);
			p1.text = p2.ToString();
		}
		else if (IsSkillDisabledByBuf(p4))
		{
			m_skillStateUIState.SetToUIStateExtra("Feng");
		}
		else
		{
			m_skillStateUIState.SetToUIStateExtra("Normal");
		}
	}

	private bool IsSkillDisabledByBuf(ISkill p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1._0024bTC(out var p2))
		{
			return false;
		}
		if (p2 == 1023)
		{
			return true;
		}
		if (p1._0024VtC())
		{
			return p2 == 3215;
		}
		return false;
	}

	private void UpdateSkillSwapInfo(int p1)
	{
		ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(p1);
		if (configDataSkillSwapInfo != null && configDataSkillSwapInfo.SkillSignIndex > 0)
		{
			m_times.SetActiveSafely(p2: true);
			m_timesText.text = configDataSkillSwapInfo.SkillSignIndex.ToString();
		}
		else
		{
			m_times.SetActiveSafely(p2: false);
		}
	}

	private void OnClick(UIControllerBase p1)
	{
		m_skillDesc.SetContentText($"<color=#00ff00ff>[Debug:{m_skillId}]</color>{m_skillDesc.text} ");
	}
}
