using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationFaBaoSkillUIController : UIControllerBase
{
	private FaBaoSkillBufUIController m_bufCtrl;

	private int m_skillId;

	public ConfigDataSkillInfo m_skillConf;

	public ConfigDataFaBaoSkillInfo m_faBaoSkillConf;

	public ConfigDataFaBaoInfo m_fabaoConf;

	public Action ActionOnBackBtnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBG;

	[AutoBind("./Root/PanelGroup/Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Root/PanelGroup/Detail/TitleGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costValueText;

	[AutoBind("./Root/PanelGroup/Detail/TitleGroup/ValueText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_recoverValueText;

	[AutoBind("./Root/PanelGroup/Detail/MiddleGroup/CategoGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_categoGroupText;

	[AutoBind("./Root/PanelGroup/Detail/MiddleGroup/ScopeGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scopeGroupText;

	[AutoBind("./Root/PanelGroup/Detail/MiddleGroup/CoolGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_coolGrouptext;

	[AutoBind("./Root/PanelGroup/Detail/DescScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./Root/PanelGroup/Detail/DescScrollView/Viewport/DescGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	[AutoBind("./Root/PanelGroup/Detail/BuffDescPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buffDescPanel;

	[AutoBind("./Root/PanelGroup/Detail/DownText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_damageAddText;

	protected override void OnBindFiledsCompleted()
	{
		m_blackBG.AddClickListener(OnBGClick);
		if (m_descText as UnderscoreLinkText != null)
		{
			(m_descText as UnderscoreLinkText).OnLinkClick.AddListener(OnContentLinkTextClick);
		}
		if (m_buffDescPanel != null)
		{
			m_bufCtrl = GameObjectUtility.AddControllerToGameObject<FaBaoSkillBufUIController>(m_buffDescPanel.gameObject);
		}
	}

	public void ShowPanel(int _1, int _1, ConfigDataFaBaoInfo _1, List<int> _1)
	{
		m_skillId = _1;
		m_fabaoConf = _1;
		m_faBaoSkillConf = ConfigDataLoader.Instance.GetConfigDataFaBaoSkillInfo(_1);
		m_skillConf = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
		ShowInfo(_1, _1);
		ResetScrollRect();
		m_panelState.SetToUIStateExtra("Show");
	}

	public void ClosePanel(Action _1 = null)
	{
		m_panelState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		if (!_1.Equals("skill") && _1.Equals("buff") && int.TryParse(_1, out var result))
		{
			m_bufCtrl.ShowView(result);
		}
	}

	private int GetCurlevel()
	{
		foreach (KeyValuePair<int, ConfigDataFaBaoSkillInfo> item in m_fabaoConf.SkillGroupInfo)
		{
			if (item.Value.Equals(m_faBaoSkillConf))
			{
				return item.Key;
			}
		}
		return 1;
	}

	private void ShowInfo(int _1, List<int> _1)
	{
		ShowDesc(_1);
		SkillUIInfo skillUIInfo = new SkillUIInfo(m_skillId, SkillTypeEnum.PositiveSkill);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, (Text)null, m_categoGroupText, m_scopeGroupText, (Text)null);
		m_titleText.text = skillUIInfo.m_name;
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024tsd(_1);
		int num = GameStaticVar.gamePlayer._0024Ysd(gDTribulationEntryInfo, GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_CoolDown);
		m_coolGrouptext.SetTextSafely(num + StringTableId.StringTableId_TurnTip.GetString());
		int num2 = GameStaticVar.gamePlayer._0024Ysd(gDTribulationEntryInfo, GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_TurnRecover);
		m_recoverValueText.SetTextSafely(num2);
		int num3 = GameStaticVar.gamePlayer._0024Ysd(gDTribulationEntryInfo, GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_SKillFaBaoPoint);
		m_costValueText.SetTextSafely(num3);
		int num4 = GameStaticVar.gamePlayer._0024Ysd(gDTribulationEntryInfo, GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_SkillBuf);
		if (num4 > 0)
		{
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(num4);
			AdjustSkillRange(num4);
			m_damageAddText.SetTextSafely(configDataActorBufInfo.BuffDesc);
		}
		else
		{
			m_damageAddText.SetTextSafely(StringTableId.StringTableId_GDFabaoSkillDamageExtraNotEnable.GetString());
		}
		m_buffDescPanel.SetActiveSafely(_1: false);
	}

	public void ResetScrollRect()
	{
		m_scrollRect.normalizedPosition = Vector2.one;
	}

	private void ShowDesc(List<int> _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(ConfigDataUtils._0024kGb(m_skillConf.SkillDescStrKey));
		stringBuilder.Append("\n");
		foreach (int item in _1.OrderBy((int result) => result))
		{
			ConfigDataGDTribulationFaBaoInfo configDataGDTribulationFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoInfo(item);
			stringBuilder.Append(configDataGDTribulationFaBaoInfo.ModuleName);
			stringBuilder.Append("：");
			stringBuilder.Append(configDataGDTribulationFaBaoInfo.ModuleDesc);
			stringBuilder.Append("\n");
		}
		m_descText.SetActiveSafely(_1: true);
		string text = stringBuilder.ToString();
		if (m_descText is UnderscoreLinkText)
		{
			((UnderscoreLinkText)m_descText).SetContentText(text);
		}
		else
		{
			m_descText.text = UnderscoreLinkText.ReplaceLink(text);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_descText.transform as RectTransform);
	}

	private void AdjustSkillRange(int _1)
	{
		CommonPropertyInfo commonPropertyInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1).PropertiesList.Find((CommonPropertyInfo commonPropertyInfo2) => commonPropertyInfo2.Id == PropertiesId.PropertiesId_AdditionalSkillEffectRange_D);
		if (commonPropertyInfo == null)
		{
			return;
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_skillId);
		if (configDataSkillInfo == null)
		{
			return;
		}
		SkillFormType skillFormType = configDataSkillInfo.CastAreaFormType + commonPropertyInfo.Value;
		ConfigDataSkillRangeInfo configDataSkillRangeInfo = null;
		foreach (KeyValuePair<int, ConfigDataSkillRangeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSkillRangeInfo())
		{
			if (item.Value.SrcSkillFromType == skillFormType)
			{
				configDataSkillRangeInfo = item.Value;
				break;
			}
		}
		if (configDataSkillRangeInfo != null)
		{
			m_scopeGroupText.text = ConfigDataUtils._0024kGb(configDataSkillRangeInfo.SkillEffectRangeStrKey);
		}
	}

	private void OnBGClick()
	{
		if (ActionOnBackBtnClick != null)
		{
			ActionOnBackBtnClick();
		}
	}
}
