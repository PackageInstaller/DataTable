using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleSkillDescItemUIController : SKillDescItemBase
{
	private CommonUIStateController m_mainStateCtrl;

	private SkillDescFormatScrollViewUIController m_formatDescCtrl;

	public Action<string, int> ActionOnContentClick;

	[AutoBindWithParent("../", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_skillTip;

	[AutoBindWithParent("../", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_parentRectTransform;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected RectTransform m_skillDetailRect;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_icon;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillName;

	[AutoBind("./Desc/Text", AutoBindAttribute.InitState.NotInit, true)]
	public UnderscoreLinkText m_skillDesc;

	[AutoBind("./IconImage/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_costGroupState;

	[AutoBind("./PropertyGroup/Category/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillTypeValue;

	[AutoBind("./PropertyGroup/CD/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillCdValue;

	[AutoBind("./PropertyGroup/SkillSelectRange/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillSelectRangeValue;

	[AutoBind("./PropertyGroup/SkillRange/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillRangeValue;

	[AutoBind("./Desc", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_descParent;

	[AutoBind("./DescScrollView_New", AutoBindAttribute.InitState.NotInit, true)]
	private GameObject m_formatDescScrollView;

	[AutoBind("./DescScrollView_New/Viewport/Content", AutoBindAttribute.InitState.NotInit, true)]
	private GameObject m_formatDescItemParent;

	[AutoBind("./DescScrollView_New/Viewport/Content/DescItem", AutoBindAttribute.InitState.NotInit, true)]
	private GameObject m_formatDescItemPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_skillDesc == null)
		{
			m_skillDesc = m_descParent.FindChild("DescScrollView/Viewport/DescGroup/DescText").GetComponent<UnderscoreLinkText>();
		}
		m_mainStateCtrl = m_skillTip.GetComponent<CommonUIStateController>();
		m_skillDesc.OnLinkClick.AddListener(OnContentLinkTextClick);
		if (m_formatDescScrollView != null)
		{
			m_formatDescCtrl = GameObjectUtility.AddControllerToGameObject<SkillDescFormatScrollViewUIController>(m_formatDescScrollView);
			m_formatDescCtrl.Init(m_formatDescItemPrefab, m_formatDescItemParent);
			m_formatDescCtrl.EventOnLinkTextClick = OnContentLinkTextClick;
		}
	}

	public static BattleSkillDescItemUIController Create(Transform p1)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefabNew_ABS/SkillDetailRoot.prefab"), p1);
		GameObject p2 = gameObject.FindChild("MainRoot");
		BattleSkillDescItemUIController ui = GameObjectUtility.AddControllerToGameObject<BattleSkillDescItemUIController>(p2);
		if (ui.m_skillDesc != null)
		{
			ui.m_skillDesc.SetContentAutoData(new LinkClickAutoShowData(p1: true));
		}
		ButtonEx component = gameObject.GetComponent<ButtonEx>();
		if ((bool)component)
		{
			component.OnClick.AddListener(() =>
			{
				ui.Close();
			});
		}
		return ui;
	}

	public void Close()
	{
		if (m_mainStateCtrl != null)
		{
			m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
			{
				m_skillTip.SetActiveSafely(p2: false);
			});
		}
		else
		{
			m_skillTip.SetActiveSafely(p2: false);
		}
	}

	public void UpdateSkillInfo(SkillTypeEnum p1, int p2, ISkill p3, bool p4, Vector2 p5)
	{
		UpdateSkillInfo(p1, p2, p3, p4);
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_skillDetailRect);
		m_skillDetailRect.anchoredPosition = AdjustSkillDetailVerticalPosition(p5);
	}

	private Vector2 AdjustSkillDetailVerticalPosition(Vector2 p1)
	{
		if (m_skillDetailRect == null)
		{
			return p1;
		}
		Canvas componentInParent = GetComponentInParent<Canvas>();
		RectTransform rectTransform = ((componentInParent != null) ? componentInParent.GetComponent<RectTransform>() : null);
		if (rectTransform == null)
		{
			return p1;
		}
		m_skillDetailRect.anchoredPosition = p1;
		Canvas.ForceUpdateCanvases();
		Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(rectTransform, m_skillDetailRect);
		float num = rectTransform.rect.yMin - bounds.min.y;
		if (num > 0f)
		{
			p1.y += num;
			m_skillDetailRect.anchoredPosition = p1;
			Canvas.ForceUpdateCanvases();
			bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(rectTransform, m_skillDetailRect);
		}
		num = rectTransform.rect.yMax - bounds.max.y;
		if (num < 0f)
		{
			p1.y += num;
		}
		return p1;
	}

	public void UpdateSkillInfo(SkillTypeEnum p1, int p2, ISkill p3, bool p4)
	{
		if (p3 != null)
		{
			switch (p1)
			{
			case SkillTypeEnum.PassiveSkill:
				UpdatePassiveSkillInfo(p3, p2: false);
				break;
			case SkillTypeEnum.PositiveSkill:
				UpdatePositiveSkillInfo(p3, p4, p3: false);
				break;
			}
		}
		else
		{
			UpdateSkillInfoWithId(p2, p1, p4);
		}
		m_skillTip.SetActiveSafely(p2: true);
		gameObject.SetActiveSafely(p2: true);
		if (m_mainStateCtrl != null)
		{
			m_mainStateCtrl.SetToUIStateExtra("Show");
		}
	}

	public void UpdateSkillInfoWithId(int p1, SkillTypeEnum p2, bool p3)
	{
		switch (p2)
		{
		case SkillTypeEnum.PassiveSkill:
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p1);
			if (configDataPassiveSkillInfo != null)
			{
				UpdateSkillName(m_skillName, ConfigDataUtils._0024Shb(configDataPassiveSkillInfo.NameStrKey));
				ShowFormatSkillDesc(configDataPassiveSkillInfo.Desc, SkillTypeEnum.PassiveSkill);
				UpdateSkillIcon(m_icon, configDataPassiveSkillInfo.Icon);
				m_skillTypeValue.text = ConfigDataUtils._0024Shb(configDataPassiveSkillInfo.SkillTypeDescStrKey);
				m_skillCdValue.text = "-";
				m_skillSelectRangeValue.text = "-";
				m_skillRangeValue.text = "-";
			}
			break;
		}
		case SkillTypeEnum.PositiveSkill:
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1);
			if (configDataSkillInfo != null)
			{
				UpdateSkillName(m_skillName, ConfigDataUtils._0024Shb(configDataSkillInfo.NameStrKey));
				ShowFormatSkillDesc(configDataSkillInfo.SkillDesc, SkillTypeEnum.PositiveSkill);
				UpdateSkillIcon(m_icon, configDataSkillInfo.Icon);
				m_skillTypeValue.text = ConfigDataUtils._0024Shb(configDataSkillInfo.SkillTypeDescStrKey);
				m_skillCdValue.text = $"{configDataSkillInfo.SkillCD}{ConfigDataUtils._0024thb(StringTableId.StringTableId_TurnTip)}";
				SkillFormType gridSelectFormType = configDataSkillInfo.GridSelectFormType;
				SkillFormType castAreaFormType = configDataSkillInfo.CastAreaFormType;
				Color color = m_skillSelectRangeValue.color;
				Color color2 = m_skillRangeValue.color;
				UpdateSkillRangeInfo(gridSelectFormType, color, castAreaFormType, color2, p3);
			}
			break;
		}
		}
		m_skillTip.SetActiveSafely(p2: true);
		gameObject.SetActiveSafely(p2: true);
		if (m_mainStateCtrl != null)
		{
			m_mainStateCtrl.SetToUIStateExtra("Show");
		}
	}

	private void UpdatePassiveSkillInfo(ISkill p1, bool p2)
	{
		if (p1 != null)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p1._0024wtC());
			if (configDataPassiveSkillInfo != null)
			{
				UpdateSkillName(m_skillName, ConfigDataUtils._0024Shb(configDataPassiveSkillInfo.NameStrKey));
				ShowFormatSkillDesc(configDataPassiveSkillInfo.Desc, SkillTypeEnum.PassiveSkill);
				UpdateSkillIcon(m_icon, configDataPassiveSkillInfo.Icon);
				m_skillTypeValue.text = ConfigDataUtils._0024Shb(configDataPassiveSkillInfo.SkillTypeDescStrKey);
				m_skillCdValue.text = "-";
				m_skillSelectRangeValue.text = "-";
				m_skillRangeValue.text = "-";
				UpdateSkillCastPointInfo(p2, configDataPassiveSkillInfo.SkillPointsCost);
			}
		}
	}

	private void UpdatePositiveSkillInfo(ISkill p1, bool p2, bool p3)
	{
		if (p1 == null)
		{
			return;
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1._0024wtC());
		if (configDataSkillInfo == null)
		{
			return;
		}
		UpdateSkillName(m_skillName, ConfigDataUtils._0024Shb(configDataSkillInfo.NameStrKey));
		ShowFormatSkillDesc(configDataSkillInfo.SkillDesc, SkillTypeEnum.PositiveSkill);
		UpdateSkillIcon(m_icon, configDataSkillInfo.Icon);
		SkillFormType skillFormType = configDataSkillInfo.GridSelectFormType;
		SkillFormType skillFormType2 = configDataSkillInfo.CastAreaFormType;
		Color p4 = m_skillSelectRangeValue.color;
		Color p5 = m_skillRangeValue.color;
		if (p1 is ActorSkillBase actorSkillBase)
		{
			SkillFormType skillFormType3 = actorSkillBase._0024HEA();
			if (skillFormType != skillFormType3)
			{
				if (skillFormType3 > skillFormType)
				{
					p4 = Color.green;
				}
				else if (skillFormType3 < skillFormType)
				{
					p4 = Color.red;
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
						p5 = Color.green;
					}
					else if (num < 0)
					{
						p5 = Color.red;
					}
					skillFormType2 = effectFormByAdditionalRange;
				}
			}
		}
		UpdateSkillRangeInfo(skillFormType, p4, skillFormType2, p5, p2);
		m_skillTypeValue.text = ConfigDataUtils._0024Shb(configDataSkillInfo.SkillTypeDescStrKey);
		m_skillCdValue.text = $"{configDataSkillInfo.SkillCD}{ConfigDataUtils._0024thb(StringTableId.StringTableId_TurnTip)}";
		UpdateSkillCastPointInfo(p3, configDataSkillInfo.SkillPointsCost);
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

	private bool ShowFormatSkillDesc(string p1, SkillTypeEnum p2)
	{
		m_formatDescScrollView.SetActiveSafely(p2: false);
		m_descParent.SetActiveSafely(p2: false);
		if (m_formatDescCtrl == null)
		{
			m_descParent.SetActiveSafely(p2: true);
			UpdateSkillDesc(m_skillDesc, p1);
			return false;
		}
		if (!m_formatDescCtrl.ShowFormatDesc(p1, p2))
		{
			m_descParent.SetActiveSafely(p2: true);
			UpdateSkillDesc(m_skillDesc, p1);
			return false;
		}
		m_formatDescScrollView.SetActiveSafely(p2: true);
		return true;
	}

	private void OnContentLinkTextClick(string p1, string p2)
	{
		ActionOnContentClick?.Invoke(p1, int.Parse(p2));
	}
}
