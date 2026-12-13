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

	public static BattleSkillDescItemUIController Create(Transform _1)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefabNew_ABS/SkillDetailRoot.prefab"), _1);
		GameObject gameObject2 = gameObject.FindChild("MainRoot");
		BattleSkillDescItemUIController ui = GameObjectUtility.AddControllerToGameObject<BattleSkillDescItemUIController>(gameObject2);
		if (ui.m_skillDesc != null)
		{
			ui.m_skillDesc.SetContentAutoData(new LinkClickAutoShowData(true));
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
			m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
			{
				m_skillTip.SetActiveSafely(_1: false);
			});
		}
		else
		{
			m_skillTip.SetActiveSafely(_1: false);
		}
	}

	public void UpdateSkillInfo(SkillTypeEnum _1, int _1, ISkill _1, bool _1, Vector2 _1)
	{
		UpdateSkillInfo(_1, _1, _1, _1);
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_skillDetailRect);
		m_skillDetailRect.anchoredPosition = AdjustSkillDetailVerticalPosition(_1);
	}

	private Vector2 AdjustSkillDetailVerticalPosition(Vector2 _1)
	{
		if (m_skillDetailRect == null)
		{
			return _1;
		}
		Canvas componentInParent = GetComponentInParent<Canvas>();
		RectTransform rectTransform = ((componentInParent != null) ? componentInParent.GetComponent<RectTransform>() : null);
		if (rectTransform == null)
		{
			return _1;
		}
		m_skillDetailRect.anchoredPosition = _1;
		Canvas.ForceUpdateCanvases();
		Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(rectTransform, m_skillDetailRect);
		float num = rectTransform.rect.yMin - bounds.min.y;
		if (num > 0f)
		{
			_1.y += num;
			m_skillDetailRect.anchoredPosition = _1;
			Canvas.ForceUpdateCanvases();
			bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(rectTransform, m_skillDetailRect);
		}
		num = rectTransform.rect.yMax - bounds.max.y;
		if (num < 0f)
		{
			_1.y += num;
		}
		return _1;
	}

	public void UpdateSkillInfo(SkillTypeEnum _1, int _1, ISkill _1, bool _1)
	{
		if (_1 != null)
		{
			switch (_1)
			{
			case SkillTypeEnum.PassiveSkill:
				UpdatePassiveSkillInfo(_1, _1: false);
				break;
			case SkillTypeEnum.PositiveSkill:
				UpdatePositiveSkillInfo(_1, _1, _1: false);
				break;
			}
		}
		else
		{
			UpdateSkillInfoWithId(_1, _1, _1);
		}
		m_skillTip.SetActiveSafely(_1: true);
		gameObject.SetActiveSafely(_1: true);
		if (m_mainStateCtrl != null)
		{
			m_mainStateCtrl.SetToUIStateExtra("Show");
		}
	}

	public void UpdateSkillInfoWithId(int _1, SkillTypeEnum _1, bool _1)
	{
		switch (_1)
		{
		case SkillTypeEnum.PassiveSkill:
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
			if (configDataPassiveSkillInfo != null)
			{
				UpdateSkillName(m_skillName, ConfigDataUtils._0024kGb(configDataPassiveSkillInfo.NameStrKey));
				ShowFormatSkillDesc(configDataPassiveSkillInfo.Desc, SkillTypeEnum.PassiveSkill);
				UpdateSkillIcon(m_icon, configDataPassiveSkillInfo.Icon);
				m_skillTypeValue.text = ConfigDataUtils._0024kGb(configDataPassiveSkillInfo.SkillTypeDescStrKey);
				m_skillCdValue.text = "-";
				m_skillSelectRangeValue.text = "-";
				m_skillRangeValue.text = "-";
			}
			break;
		}
		case SkillTypeEnum.PositiveSkill:
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
			if (configDataSkillInfo != null)
			{
				UpdateSkillName(m_skillName, ConfigDataUtils._0024kGb(configDataSkillInfo.NameStrKey));
				ShowFormatSkillDesc(configDataSkillInfo.SkillDesc, SkillTypeEnum.PositiveSkill);
				UpdateSkillIcon(m_icon, configDataSkillInfo.Icon);
				m_skillTypeValue.text = ConfigDataUtils._0024kGb(configDataSkillInfo.SkillTypeDescStrKey);
				m_skillCdValue.text = $"{configDataSkillInfo.SkillCD}{ConfigDataUtils._0024KGb(StringTableId.StringTableId_TurnTip)}";
				SkillFormType gridSelectFormType = configDataSkillInfo.GridSelectFormType;
				SkillFormType castAreaFormType = configDataSkillInfo.CastAreaFormType;
				Color color = m_skillSelectRangeValue.color;
				Color color2 = m_skillRangeValue.color;
				UpdateSkillRangeInfo(gridSelectFormType, color, castAreaFormType, color2, _1);
			}
			break;
		}
		}
		m_skillTip.SetActiveSafely(_1: true);
		gameObject.SetActiveSafely(_1: true);
		if (m_mainStateCtrl != null)
		{
			m_mainStateCtrl.SetToUIStateExtra("Show");
		}
	}

	private void UpdatePassiveSkillInfo(ISkill _1, bool _1)
	{
		if (_1 != null)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1._0024AoC());
			if (configDataPassiveSkillInfo != null)
			{
				UpdateSkillName(m_skillName, ConfigDataUtils._0024kGb(configDataPassiveSkillInfo.NameStrKey));
				ShowFormatSkillDesc(configDataPassiveSkillInfo.Desc, SkillTypeEnum.PassiveSkill);
				UpdateSkillIcon(m_icon, configDataPassiveSkillInfo.Icon);
				m_skillTypeValue.text = ConfigDataUtils._0024kGb(configDataPassiveSkillInfo.SkillTypeDescStrKey);
				m_skillCdValue.text = "-";
				m_skillSelectRangeValue.text = "-";
				m_skillRangeValue.text = "-";
				UpdateSkillCastPointInfo(_1, configDataPassiveSkillInfo.SkillPointsCost);
			}
		}
	}

	private void UpdatePositiveSkillInfo(ISkill _1, bool _1, bool _1)
	{
		if (_1 == null)
		{
			return;
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1._0024AoC());
		if (configDataSkillInfo == null)
		{
			return;
		}
		UpdateSkillName(m_skillName, ConfigDataUtils._0024kGb(configDataSkillInfo.NameStrKey));
		ShowFormatSkillDesc(configDataSkillInfo.SkillDesc, SkillTypeEnum.PositiveSkill);
		UpdateSkillIcon(m_icon, configDataSkillInfo.Icon);
		SkillFormType skillFormType = configDataSkillInfo.GridSelectFormType;
		SkillFormType skillFormType2 = configDataSkillInfo.CastAreaFormType;
		Color color = m_skillSelectRangeValue.color;
		Color color2 = m_skillRangeValue.color;
		if (_1 is ActorSkillBase actorSkillBase)
		{
			SkillFormType skillFormType3 = actorSkillBase._0024fEA();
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
			if (!actorSkillBase._0024dCA())
			{
				int num = (int)(long)actorSkillBase._0024SdA();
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
		UpdateSkillRangeInfo(skillFormType, color, skillFormType2, color2, _1);
		m_skillTypeValue.text = ConfigDataUtils._0024kGb(configDataSkillInfo.SkillTypeDescStrKey);
		m_skillCdValue.text = $"{configDataSkillInfo.SkillCD}{ConfigDataUtils._0024KGb(StringTableId.StringTableId_TurnTip)}";
		UpdateSkillCastPointInfo(_1, configDataSkillInfo.SkillPointsCost);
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
				m_skillSelectRangeValue.text = UIUtility.AddColorTag(ConfigDataUtils._0024kGb(text), _1);
				if (flag2)
				{
					break;
				}
			}
			if (!flag2 && item.Value.SrcSkillFromType == _1)
			{
				flag2 = true;
				string text2 = (_1 ? item.Value.BossSkillEffectRangeStrKey : item.Value.SkillEffectRangeStrKey);
				m_skillRangeValue.text = UIUtility.AddColorTag(ConfigDataUtils._0024kGb(text2), _1);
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

	private bool ShowFormatSkillDesc(string _1, SkillTypeEnum _1)
	{
		m_formatDescScrollView.SetActiveSafely(_1: false);
		m_descParent.SetActiveSafely(_1: false);
		if (m_formatDescCtrl == null)
		{
			m_descParent.SetActiveSafely(_1: true);
			UpdateSkillDesc(m_skillDesc, _1);
			return false;
		}
		if (!m_formatDescCtrl.ShowFormatDesc(_1, _1))
		{
			m_descParent.SetActiveSafely(_1: true);
			UpdateSkillDesc(m_skillDesc, _1);
			return false;
		}
		m_formatDescScrollView.SetActiveSafely(_1: true);
		return true;
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		ActionOnContentClick?.Invoke(_1, int.Parse(_1));
	}
}
