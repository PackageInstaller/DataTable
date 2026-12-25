using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeUnitResultUIController : MonoBehaviour
{
	private CommonUIStateController m_stateCtrl;

	private ScrollRect m_scroll;

	private GameObject m_propertyGroup;

	private RectTransform m_buffInfoTextParent;

	private Text m_buffInfoDescText;

	private Text m_buffNameText;

	private Image m_assistIcon;

	private Transform m_assistConditionParent;

	private GameObjectPool<BattleAssistConditionBaseItemUIController> m_assistCondPool = new GameObjectPool<BattleAssistConditionBaseItemUIController>();

	private Text m_passiveInfoText;

	private Text m_skillNameText;

	private UnderscoreLinkText m_skillDescText;

	private Text m_skillcdText;

	private Text m_skillTypeText;

	private Text m_skillRangeText;

	private Text m_skillSelectRangeText;

	private Image m_skillIcon;

	private GameObject m_costGroup;

	private GameObject m_skillDescParent;

	private SkillDescFormatScrollViewUIController m_formatDescCtrl;

	private GameObject m_formatSkillDescPrefab;

	private GameObject m_formatSkillDescParent;

	private void Awake()
	{
		m_stateCtrl = GetComponent<CommonUIStateController>();
		m_scroll = GetComponent<ScrollRect>();
		m_propertyGroup = base.transform.Find("Viewport/Content/PropertyInfo/PropertyGroup").gameObject;
		m_buffInfoTextParent = base.transform.Find("Viewport/Content/SkillInfoSimple/DescScrollView/Viewport/DescGroup").GetComponent<RectTransform>();
		m_buffInfoDescText = base.transform.Find("Viewport/Content/SkillInfoSimple/DescScrollView/Viewport/DescGroup/DescText").GetComponent<Text>();
		m_buffNameText = base.transform.Find("Viewport/Content/SkillInfoSimple/NameText").GetComponent<Text>();
		m_assistIcon = base.transform.Find("Viewport/Content/SkillInfoSimple/BattleAsssitGroup/BattleAsssitIcon").GetComponent<Image>();
		m_assistConditionParent = base.transform.Find("Viewport/Content/SkillInfoSimple/ConditionContent");
		m_assistCondPool.Setup(m_assistConditionParent.GetChild(0).gameObject, m_assistConditionParent.gameObject);
		m_passiveInfoText = base.transform.Find("Viewport/Content/PassiveInfo/InfoText1").GetComponent<Text>();
		m_skillNameText = base.transform.Find("Viewport/Content/SkillInfo/NameText").GetComponent<Text>();
		m_skillDescText = base.transform.Find("Viewport/Content/SkillInfo/DescGroup/DescText").GetComponent<UnderscoreLinkText>();
		m_skillcdText = base.transform.Find("Viewport/Content/SkillInfo/InfoGroup/ClamDown/InfoText").GetComponent<Text>();
		m_skillTypeText = base.transform.Find("Viewport/Content/SkillInfo/InfoGroup/Type/InfoText").GetComponent<Text>();
		m_skillSelectRangeText = base.transform.Find("Viewport/Content/SkillInfo/InfoGroup/Range/InfoText").GetComponent<Text>();
		m_skillRangeText = base.transform.Find("Viewport/Content/SkillInfo/InfoGroup/Scope/InfoText").GetComponent<Text>();
		m_skillIcon = base.transform.Find("Viewport/Content/SkillInfo/SkillGroup/SkillIcon").GetComponent<Image>();
		m_costGroup = base.transform.Find("Viewport/Content/SkillInfo/CostGroup").gameObject;
		m_skillDescParent = base.transform.Find("Viewport/Content/SkillInfo/DescGroup").gameObject;
		Transform transform = base.transform.Find("Viewport/Content/SkillInfo/DescGroup_New");
		if (transform != null)
		{
			m_formatSkillDescParent = transform.gameObject;
			m_formatSkillDescPrefab = transform.Find("DescItem").gameObject;
			m_formatDescCtrl = GameObjectUtility.AddControllerToGameObject<SkillDescFormatScrollViewUIController>(m_formatSkillDescParent);
			m_formatDescCtrl.Init(m_formatSkillDescPrefab, m_formatSkillDescParent);
			m_formatDescCtrl.EventOnLinkTextClick = OnContentLinkTextClick;
		}
		m_skillDescText.OnLinkClick.AddListener(OnContentLinkTextClick);
	}

	public void UpdateView(int p1, ConfigDataInnerPowerUnitInfo p2)
	{
		UpdateView(p2, null, p1);
	}

	public void UpdateView(int p1, InnerPowerSkillInfo p2)
	{
		UpdateView(null, p2, p1);
	}

	private void UpdateView(ConfigDataInnerPowerUnitInfo p1, InnerPowerSkillInfo p2, int p3)
	{
		m_scroll.content.anchoredPosition = new Vector2(m_scroll.content.anchoredPosition.x, 0f);
		string text = string.Empty;
		InnerPowerUnitTypeWrap innerPowerUnitTypeWrap = ((p2 != null) ? InnerPowerUnitTypeWrap.DSKILL : CharacterInnerUIUtil.GetInnerTypeWrap(p3, p1));
		switch (innerPowerUnitTypeWrap)
		{
		case InnerPowerUnitTypeWrap.Buff:
			text = "AbilitySimple";
			CharacterUtil.ShowPropertyGroup(m_propertyGroup, p1.Properties);
			m_buffInfoTextParent.anchoredPosition = new Vector2(m_buffInfoTextParent.anchoredPosition.x, 0f);
			CharacterInnerUIUtil.UpdateBuffTool(p1.BuffId, m_buffInfoDescText, m_buffNameText);
			break;
		case InnerPowerUnitTypeWrap.BattleAssit:
			text = "AbilitySimple";
			CharacterUtil.ShowPropertyGroup(m_propertyGroup, p1.Properties);
			m_buffInfoTextParent.anchoredPosition = new Vector2(m_buffInfoTextParent.anchoredPosition.x, 0f);
			CharacterInnerUIUtil.UpdateBattleAssitTool(p1.BattleAssistId, m_buffInfoDescText, m_buffNameText);
			UpdateAssistInfo(p1.BattleAssistId, p3);
			break;
		case InnerPowerUnitTypeWrap.SSKILL:
		{
			text = "Ability";
			CharacterUtil.ShowPropertyGroup(m_propertyGroup, p1.Properties);
			InnerPowerSkillInfo innerSkill = CharacterInnerUIUtil.GetInnerSkill(p3, p1);
			UpdateSkillTip(innerSkill.Id, innerSkill.IsActive ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill, p3);
			break;
		}
		case InnerPowerUnitTypeWrap.DSKILL:
			text = "Skill";
			UpdateSkillTip(p2.Id, p2.IsActive ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill, p3);
			break;
		case InnerPowerUnitTypeWrap.PropertyExt:
		case InnerPowerUnitTypeWrap.WeaponLevel:
		{
			text = "AllAttributes";
			CharacterUtil.ShowPropertyGroup(m_propertyGroup, p1.Properties);
			string text2 = ((innerPowerUnitTypeWrap == InnerPowerUnitTypeWrap.PropertyExt) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerPropertyExt) : string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_VarstrInfo_3), p1.WeaponLevel));
			m_passiveInfoText.text = text2;
			break;
		}
		case InnerPowerUnitTypeWrap.Property:
			text = "Attributes";
			CharacterUtil.ShowPropertyGroup(m_propertyGroup, p1.Properties);
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			m_stateCtrl.SetToUIStateExtra(text);
		}
	}

	private void UpdateSkillTip(int p1, SkillTypeEnum p2, int p3)
	{
		SkillUIInfo p4 = new SkillUIInfo(p1, p2);
		Text p5 = (ShowFormatSkillDesc(p4) ? null : m_skillDescText);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(p4, m_costGroup, m_skillNameText, p5);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(p4, m_skillcdText, m_skillTypeText, m_skillRangeText, m_skillSelectRangeText);
		string p6 = SkillUIInfo._0024HTb(p1, p2);
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(p3);
		m_skillIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetEffectSkinSkillIcon(staticActor, p6));
	}

	private bool ShowFormatSkillDesc(SkillUIInfo p1)
	{
		m_formatSkillDescParent.SetActiveSafely(p2: false);
		m_skillDescParent.SetActiveSafely(p2: false);
		if (m_formatDescCtrl == null || p1 == null)
		{
			m_skillDescParent.SetActiveSafely(p2: true);
			return false;
		}
		if (!m_formatDescCtrl.ShowFormatDesc(p1.m_desc, p1.m_skillType))
		{
			m_skillDescParent.SetActiveSafely(p2: true);
			return false;
		}
		m_formatSkillDescParent.SetActiveSafely(p2: true);
		return true;
	}

	private void UpdateAssistInfo(int p1, int p2)
	{
		m_assistCondPool.Deactive();
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p1);
		if (!string.IsNullOrEmpty(configDataBattleAssistInfo.Icon))
		{
			m_assistIcon.sprite = AssetUtility.GetSprite(configDataBattleAssistInfo.Icon);
		}
		bool p3 = false;
		BattleAssistConditionBaseItemUIController battleAssistConditionBaseItemUIController = m_assistCondPool.Allocate(out p3);
		battleAssistConditionBaseItemUIController.UpdateInfo(p2);
		Button btn = battleAssistConditionBaseItemUIController.gameObject.GetOrAddComponent<Button>();
		btn.onClick.RemoveAllListeners();
		btn.onClick.AddListener(() =>
		{
			CharacterAssistTipUITask.StartTask(btn.gameObject, p2, null);
		});
		ConfigDataBattleAssistActiveCondGroupInfo configDataBattleAssistActiveCondGroupInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondGroupInfo(configDataBattleAssistInfo.AssistActiveCondGroup);
		if (configDataBattleAssistActiveCondGroupInfo == null)
		{
			return;
		}
		foreach (int activeCond in configDataBattleAssistActiveCondGroupInfo.ActiveCondList)
		{
			ConfigDataBattleAssistActiveCondInfo activeCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(activeCond);
			if (activeCondInfo != null)
			{
				battleAssistConditionBaseItemUIController = m_assistCondPool.Allocate(out p3);
				battleAssistConditionBaseItemUIController.UpdateInfo(activeCondInfo);
				Button orAddComponent = battleAssistConditionBaseItemUIController.gameObject.GetOrAddComponent<Button>();
				orAddComponent.onClick.RemoveAllListeners();
				orAddComponent.onClick.AddListener(() =>
				{
					CharacterAssistTipUITask.StartTask(btn.gameObject, 0, activeCondInfo);
				});
			}
		}
	}

	private void OnContentLinkTextClick(string p1, string p2)
	{
		if (p1.Equals("skill"))
		{
			float width = transform.parent.parent.GetComponent<RectTransform>().rect.width;
			CommonSkillSimpleDescUIController.ShowSkillDesc(p2, transform.parent.parent, new Vector2(0f - width, 0f));
		}
		else if (p1.Equals("buff"))
		{
			float width2 = transform.parent.parent.GetComponent<RectTransform>().rect.width;
			CommonSkillSimpleDescUIController.ShowBuffDesc(p2, transform.parent.parent, new Vector2(0f - width2, 0f));
		}
	}
}
