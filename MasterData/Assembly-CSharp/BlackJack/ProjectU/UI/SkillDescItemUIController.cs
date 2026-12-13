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
		gameObject.SetActiveSafely(_1: false);
	}

	public void UpdatePassiveSkillInfo(ISkill _1, int _1, bool _1, bool _1, BattleActorInfo _1)
	{
		if (_1 != null)
		{
			m_skillId = _1._0024XsC();
			gameObject.SetActiveSafely(_1: true);
			m_skillTypeUIState.SetToUIStateExtra("PassiveSkill");
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(m_skillId);
			if (configDataPassiveSkillInfo != null)
			{
				UpdateSkillName(m_skillName, ConfigDataUtils._0024MGb(configDataPassiveSkillInfo.NameStrKey));
				string text = ConfigDataUtils._0024MGb(configDataPassiveSkillInfo.DescStrKey);
				UpdateSkillDesc(m_skillDesc, text);
				UpdateSkillIcon(m_icon, configDataPassiveSkillInfo.Icon, _1);
				m_skillTypeValue.text = ConfigDataUtils._0024MGb(configDataPassiveSkillInfo.SkillTypeDescStrKey);
				m_skillCdValue.text = "-";
				m_skillSelectRangeValue.text = "-";
				m_skillRangeValue.text = "-";
				UpdateSkillCdInfo(m_cd2, _1, "CD2", _1);
				UpdateSkillCastPointInfo(_1, configDataPassiveSkillInfo.SkillPointsCost);
				UpdateSkillEnergyState(_1._0024BSC(), _1._0024VGA(), _1._0024wGA());
				UpdateSkillSwapInfo(configDataPassiveSkillInfo.SkillSwap);
			}
		}
	}

	public void UpdatePassiveSkillInfoWithId(int _1, int _1, bool _1, bool _1, BattleActorInfo _1)
	{
		m_skillId = _1;
		gameObject.SetActiveSafely(_1: true);
		m_skillTypeUIState.SetToUIStateExtra("PassiveSkill");
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
		if (configDataPassiveSkillInfo != null)
		{
			UpdateSkillName(m_skillName, ConfigDataUtils._0024MGb(configDataPassiveSkillInfo.NameStrKey));
			string text = ConfigDataUtils._0024MGb(configDataPassiveSkillInfo.DescStrKey);
			UpdateSkillDesc(m_skillDesc, text);
			UpdateSkillIcon(m_icon, configDataPassiveSkillInfo.Icon, _1);
			m_skillTypeValue.text = ConfigDataUtils._0024MGb(configDataPassiveSkillInfo.SkillTypeDescStrKey);
			m_skillCdValue.text = "-";
			m_skillSelectRangeValue.text = "-";
			m_skillRangeValue.text = "-";
			UpdateSkillCdInfo(m_cd2, _1, "CD2");
			UpdateSkillCastPointInfo(_1, configDataPassiveSkillInfo.SkillPointsCost);
			UpdateSkillEnergyState(_1: false, 0, 0);
			UpdateSkillSwapInfo(configDataPassiveSkillInfo.SkillSwap);
		}
	}

	public void UpdatePositiveSkillInfo(ISkill _1, int _1, bool _1, bool _1, BattleActorInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		gameObject.SetActiveSafely(_1: true);
		m_skillTypeUIState.SetToUIStateExtra("PositiveSkill");
		m_skillId = _1._0024XsC();
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_skillId);
		if (configDataSkillInfo == null)
		{
			return;
		}
		SkillFormType skillFormType = configDataSkillInfo.GridSelectFormType;
		SkillFormType skillFormType2 = configDataSkillInfo.CastAreaFormType;
		Color color = m_skillSelectRangeValue.color;
		Color color2 = m_skillRangeValue.color;
		if (_1 is ActorSkillBase actorSkillBase)
		{
			SkillFormType skillFormType3 = actorSkillBase._0024dEA();
			if (skillFormType != skillFormType3)
			{
				if (skillFormType3 > skillFormType)
				{
					color = Color.green;
				}
				else if (skillFormType3 < skillFormType)
				{
					color = Color.red;
				}
				skillFormType = skillFormType3;
			}
			if (!actorSkillBase._0024ACA())
			{
				int num = (int)(long)actorSkillBase._0024qdA();
				SkillFormType effectFormByAdditionalRange = SkillRangeInfoHelper.GetEffectFormByAdditionalRange(skillFormType2, num);
				if (skillFormType2 != effectFormByAdditionalRange)
				{
					if (num > 0)
					{
						color2 = Color.green;
					}
					else if (num < 0)
					{
						color2 = Color.red;
					}
					skillFormType2 = effectFormByAdditionalRange;
				}
			}
		}
		UpdateSkillName(m_skillName, ConfigDataUtils._0024MGb(configDataSkillInfo.NameStrKey));
		string text = ConfigDataUtils._0024MGb(configDataSkillInfo.SkillDescStrKey);
		UpdateSkillDesc(m_skillDesc, text);
		UpdateSkillIcon(m_icon, configDataSkillInfo.Icon, _1);
		m_skillTypeValue.text = ConfigDataUtils._0024MGb(configDataSkillInfo.SkillTypeDescStrKey);
		m_skillCdValue.text = $"{configDataSkillInfo.SkillCD}{ConfigDataUtils._0024nGb(StringTableId.StringTableId_TurnTip)}";
		UpdateSkillCdInfo(m_cd1, _1, "CD1", _1);
		UpdateSkillRangeInfo(skillFormType, color, skillFormType2, color2, _1);
		UpdateSkillCastPointInfo(_1, configDataSkillInfo.SkillPointsCost);
		UpdateSkillEnergyState(_1._0024BSC(), _1._0024VGA(), _1._0024wGA());
		UpdateSkillSwapInfo(configDataSkillInfo.SkillSwap);
	}

	public void UpdatePositiveSkillInfoWithId(int _1, int _1, bool _1, bool _1, BattleActorInfo _1)
	{
		m_skillId = _1;
		gameObject.SetActiveSafely(_1: true);
		m_skillTypeUIState.SetToUIStateExtra("PositiveSkill");
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
		if (configDataSkillInfo != null)
		{
			UpdateSkillName(m_skillName, ConfigDataUtils._0024MGb(configDataSkillInfo.NameStrKey));
			string text = ConfigDataUtils._0024MGb(configDataSkillInfo.SkillDescStrKey);
			UpdateSkillDesc(m_skillDesc, text);
			UpdateSkillIcon(m_icon, configDataSkillInfo.Icon, _1);
			m_skillTypeValue.text = ConfigDataUtils._0024MGb(configDataSkillInfo.SkillTypeDescStrKey);
			m_skillCdValue.text = $"{configDataSkillInfo.SkillCD}{ConfigDataUtils._0024nGb(StringTableId.StringTableId_TurnTip)}";
			UpdateSkillCdInfo(m_cd1, _1, "CD1");
			SkillFormType gridSelectFormType = configDataSkillInfo.GridSelectFormType;
			SkillFormType castAreaFormType = configDataSkillInfo.CastAreaFormType;
			Color color = m_skillSelectRangeValue.color;
			Color color2 = m_skillRangeValue.color;
			UpdateSkillRangeInfo(gridSelectFormType, color, castAreaFormType, color2, _1);
			UpdateSkillCastPointInfo(_1, configDataSkillInfo.SkillPointsCost);
			UpdateSkillEnergyState(_1: false, 0, 0);
			UpdateSkillSwapInfo(configDataSkillInfo.SkillSwap);
		}
	}

	private void UpdateSkillRangeInfo(SkillFormType _1, Color _1, SkillFormType _1, Color _1, bool _1)
	{
		m_skillSelectRangeValue.text = "-";
		m_skillRangeValue.text = "-";
		Dictionary<int, ConfigDataSkillRangeInfo> allConfigDataSkillRangeInfo = ConfigDataLoader.Instance.GetAllConfigDataSkillRangeInfo();
		bool flag = false;
		bool flag2 = false;
		foreach (KeyValuePair<int, ConfigDataSkillRangeInfo> item in allConfigDataSkillRangeInfo)
		{
			if (!flag && item.Value.SrcSkillFromType == _1)
			{
				flag = true;
				string text = (_1 ? item.Value.BossSkillSelectRangeStrKey : item.Value.SkillSelectRangeStrKey);
				m_skillSelectRangeValue.text = UIUtility.AddColorTag(ConfigDataUtils._0024MGb(text), _1);
				if (flag2)
				{
					break;
				}
			}
			if (!flag2 && item.Value.SrcSkillFromType == _1)
			{
				flag2 = true;
				string text2 = (_1 ? item.Value.BossSkillEffectRangeStrKey : item.Value.SkillEffectRangeStrKey);
				m_skillRangeValue.text = UIUtility.AddColorTag(ConfigDataUtils._0024MGb(text2), _1);
				if (flag)
				{
					break;
				}
			}
		}
	}

	private void UpdateSkillCastPointInfo(bool _1, int _1)
	{
		if (_1 && _1 > 0)
		{
			m_costGroupState.SetToUIStateExtra(_1.ToString());
			m_costGroupState.SetActiveSafely(_1: true);
		}
		else
		{
			m_costGroupState.SetActiveSafely(_1: false);
		}
	}

	private void UpdateSkillEnergyState(bool _1, int _1, int _1)
	{
		if (_1)
		{
			switch (_1)
			{
			case 2:
				m_skillEnergyGroup3.SetToUIStateExtra("None", true, false);
				m_skillEnergyGroup4.SetToUIStateExtra("None", true, false);
				m_skillEnergyGroup2.SetToUIStateExtra(_1.ToString(), true, false);
				break;
			case 3:
				m_skillEnergyGroup2.SetToUIStateExtra("None", true, false);
				m_skillEnergyGroup4.SetToUIStateExtra("None", true, false);
				m_skillEnergyGroup3.SetToUIStateExtra(_1.ToString(), true, false);
				break;
			case 4:
				m_skillEnergyGroup2.SetToUIStateExtra("None", true, false);
				m_skillEnergyGroup3.SetToUIStateExtra("None", true, false);
				m_skillEnergyGroup4.SetToUIStateExtra(_1.ToString(), true, false);
				break;
			default:
				m_skillEnergyGroup2.SetToUIStateExtra("None", true, false);
				m_skillEnergyGroup3.SetToUIStateExtra("None", true, false);
				m_skillEnergyGroup4.SetToUIStateExtra("None", true, false);
				break;
			}
		}
		else
		{
			m_skillEnergyGroup2.SetToUIStateExtra("None", true, false);
			m_skillEnergyGroup3.SetToUIStateExtra("None", true, false);
			m_skillEnergyGroup4.SetToUIStateExtra("None", true, false);
		}
	}

	private void UpdateSkillCdInfo(Text _1, int _1, string _1)
	{
		UpdateSkillCdInfo(_1, _1, _1, null);
	}

	private void UpdateSkillCdInfo(Text _1, int _1, string _1, ISkill _1)
	{
		if (_1 > 0)
		{
			m_skillStateUIState.SetToUIStateExtra(_1);
			_1.text = _1.ToString();
		}
		else if (IsSkillDisabledByBuf(_1))
		{
			m_skillStateUIState.SetToUIStateExtra("Feng");
		}
		else
		{
			m_skillStateUIState.SetToUIStateExtra("Normal");
		}
	}

	private bool IsSkillDisabledByBuf(ISkill _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1._0024CSC(out var _2))
		{
			return false;
		}
		if (_2 == 1023)
		{
			return true;
		}
		if (_1._0024xsC())
		{
			return _2 == 3215;
		}
		return false;
	}

	private void UpdateSkillSwapInfo(int _1)
	{
		ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(_1);
		if (configDataSkillSwapInfo != null && configDataSkillSwapInfo.SkillSignIndex > 0)
		{
			m_times.SetActiveSafely(_1: true);
			m_timesText.text = configDataSkillSwapInfo.SkillSignIndex.ToString();
		}
		else
		{
			m_times.SetActiveSafely(_1: false);
		}
	}

	private void OnClick(UIControllerBase _1)
	{
		m_skillDesc.SetContentText($"<color=#00ff00ff>[Debug:{m_skillId}]</color>{m_skillDesc.text} ");
	}
}
