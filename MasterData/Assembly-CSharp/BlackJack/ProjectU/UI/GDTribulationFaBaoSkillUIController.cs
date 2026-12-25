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

	public void ShowPanel(int p1, int p2, ConfigDataFaBaoInfo p3, List<int> p4)
	{
		m_skillId = p2;
		m_fabaoConf = p3;
		m_faBaoSkillConf = ConfigDataLoader.Instance.GetConfigDataFaBaoSkillInfo(p2);
		m_skillConf = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p2);
		ShowInfo(p1, p4);
		ResetScrollRect();
		m_panelState.SetToUIStateExtra("Show");
	}

	public void ClosePanel(Action p1 = null)
	{
		m_panelState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag && p1 != null)
			{
				p1();
			}
		});
	}

	private void OnContentLinkTextClick(string p1, string p2)
	{
		if (!p1.Equals("skill") && p1.Equals("buff") && int.TryParse(p2, out var result))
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

	private void ShowInfo(int p1, List<int> p2)
	{
		ShowDesc(p2);
		SkillUIInfo skillUIInfo = new SkillUIInfo(m_skillId, SkillTypeEnum.PositiveSkill);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, (Text)null, m_categoGroupText, m_scopeGroupText, (Text)null);
		m_titleText.text = skillUIInfo.m_name;
		GDTribulationEntryInfo p3 = GameStaticVar.gamePlayer._0024zXd(p1);
		int num = GameStaticVar.gamePlayer._0024Eyd(p3, GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_CoolDown);
		m_coolGrouptext.SetTextSafely(num + StringTableId.StringTableId_TurnTip.GetString());
		int p4 = GameStaticVar.gamePlayer._0024Eyd(p3, GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_TurnRecover);
		m_recoverValueText.SetTextSafely(p4);
		int p5 = GameStaticVar.gamePlayer._0024Eyd(p3, GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_SKillFaBaoPoint);
		m_costValueText.SetTextSafely(p5);
		int num2 = GameStaticVar.gamePlayer._0024Eyd(p3, GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_SkillBuf);
		if (num2 > 0)
		{
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(num2);
			AdjustSkillRange(num2);
			m_damageAddText.SetTextSafely(configDataActorBufInfo.BuffDesc);
		}
		else
		{
			m_damageAddText.SetTextSafely(StringTableId.StringTableId_GDFabaoSkillDamageExtraNotEnable.GetString());
		}
		m_buffDescPanel.SetActiveSafely(p2: false);
	}

	public void ResetScrollRect()
	{
		m_scrollRect.normalizedPosition = Vector2.one;
	}

	private void ShowDesc(List<int> p1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(ConfigDataUtils._0024Shb(m_skillConf.SkillDescStrKey));
		stringBuilder.Append("\n");
		foreach (int item in p1.OrderBy((int result) => result))
		{
			ConfigDataGDTribulationFaBaoInfo configDataGDTribulationFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoInfo(item);
			stringBuilder.Append(configDataGDTribulationFaBaoInfo.ModuleName);
			stringBuilder.Append("：");
			stringBuilder.Append(configDataGDTribulationFaBaoInfo.ModuleDesc);
			stringBuilder.Append("\n");
		}
		m_descText.SetActiveSafely(p2: true);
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

	private void AdjustSkillRange(int p1)
	{
		CommonPropertyInfo commonPropertyInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p1).PropertiesList.Find((CommonPropertyInfo commonPropertyInfo2) => commonPropertyInfo2.Id == PropertiesId.PropertiesId_AdditionalSkillEffectRange_D);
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
			m_scopeGroupText.text = ConfigDataUtils._0024Shb(configDataSkillRangeInfo.SkillEffectRangeStrKey);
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
