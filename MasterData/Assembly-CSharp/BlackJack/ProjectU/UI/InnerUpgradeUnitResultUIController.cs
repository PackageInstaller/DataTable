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

	public void UpdateView(int _1, ConfigDataInnerPowerUnitInfo _1)
	{
		UpdateView(_1, null, _1);
	}

	public void UpdateView(int _1, InnerPowerSkillInfo _1)
	{
		UpdateView(null, _1, _1);
	}

	private void UpdateView(ConfigDataInnerPowerUnitInfo _1, InnerPowerSkillInfo _1, int _1)
	{
		m_scroll.content.anchoredPosition = new Vector2(m_scroll.content.anchoredPosition.x, 0f);
		string text = string.Empty;
		InnerPowerUnitTypeWrap innerPowerUnitTypeWrap = ((_1 != null) ? InnerPowerUnitTypeWrap.DSKILL : CharacterInnerUIUtil.GetInnerTypeWrap(_1, _1));
		switch (innerPowerUnitTypeWrap)
		{
		case InnerPowerUnitTypeWrap.Buff:
			text = "AbilitySimple";
			CharacterUtil.ShowPropertyGroup(m_propertyGroup, _1.Properties);
			m_buffInfoTextParent.anchoredPosition = new Vector2(m_buffInfoTextParent.anchoredPosition.x, 0f);
			CharacterInnerUIUtil.UpdateBuffTool(_1.BuffId, m_buffInfoDescText, m_buffNameText);
			break;
		case InnerPowerUnitTypeWrap.BattleAssit:
			text = "AbilitySimple";
			CharacterUtil.ShowPropertyGroup(m_propertyGroup, _1.Properties);
			m_buffInfoTextParent.anchoredPosition = new Vector2(m_buffInfoTextParent.anchoredPosition.x, 0f);
			CharacterInnerUIUtil.UpdateBattleAssitTool(_1.BattleAssistId, m_buffInfoDescText, m_buffNameText);
			UpdateAssistInfo(_1.BattleAssistId, _1);
			break;
		case InnerPowerUnitTypeWrap.SSKILL:
		{
			text = "Ability";
			CharacterUtil.ShowPropertyGroup(m_propertyGroup, _1.Properties);
			InnerPowerSkillInfo innerSkill = CharacterInnerUIUtil.GetInnerSkill(_1, _1);
			UpdateSkillTip(innerSkill.Id, innerSkill.IsActive ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill, _1);
			break;
		}
		case InnerPowerUnitTypeWrap.DSKILL:
			text = "Skill";
			UpdateSkillTip(_1.Id, _1.IsActive ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill, _1);
			break;
		case InnerPowerUnitTypeWrap.PropertyExt:
		case InnerPowerUnitTypeWrap.WeaponLevel:
		{
			text = "AllAttributes";
			CharacterUtil.ShowPropertyGroup(m_propertyGroup, _1.Properties);
			string text2 = ((innerPowerUnitTypeWrap == InnerPowerUnitTypeWrap.PropertyExt) ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_InnerPropertyExt) : string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_VarstrInfo_3), _1.WeaponLevel));
			m_passiveInfoText.text = text2;
			break;
		}
		case InnerPowerUnitTypeWrap.Property:
			text = "Attributes";
			CharacterUtil.ShowPropertyGroup(m_propertyGroup, _1.Properties);
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			m_stateCtrl.SetToUIStateExtra(text);
		}
	}

	private void UpdateSkillTip(int _1, SkillTypeEnum _1, int _1)
	{
		SkillUIInfo skillUIInfo = new SkillUIInfo(_1, _1);
		Text text = (ShowFormatSkillDesc(skillUIInfo) ? null : m_skillDescText);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, m_costGroup, m_skillNameText, text);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, m_skillcdText, m_skillTypeText, m_skillRangeText, m_skillSelectRangeText);
		string text2 = SkillUIInfo._0024VSb(_1, _1);
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(_1);
		m_skillIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetEffectSkinSkillIcon(staticActor, text2));
	}

	private bool ShowFormatSkillDesc(SkillUIInfo _1)
	{
		m_formatSkillDescParent.SetActiveSafely(_1: false);
		m_skillDescParent.SetActiveSafely(_1: false);
		if (m_formatDescCtrl == null || _1 == null)
		{
			m_skillDescParent.SetActiveSafely(_1: true);
			return false;
		}
		if (!m_formatDescCtrl.ShowFormatDesc(_1.m_desc, _1.m_skillType))
		{
			m_skillDescParent.SetActiveSafely(_1: true);
			return false;
		}
		m_formatSkillDescParent.SetActiveSafely(_1: true);
		return true;
	}

	private void UpdateAssistInfo(int _1, int _1)
	{
		m_assistCondPool.Deactive();
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1);
		if (!string.IsNullOrEmpty(configDataBattleAssistInfo.Icon))
		{
			m_assistIcon.sprite = AssetUtility.GetSprite(configDataBattleAssistInfo.Icon);
		}
		bool _2 = false;
		BattleAssistConditionBaseItemUIController battleAssistConditionBaseItemUIController = m_assistCondPool.Allocate(out _2);
		battleAssistConditionBaseItemUIController.UpdateInfo(_1);
		Button btn = battleAssistConditionBaseItemUIController.gameObject.GetOrAddComponent<Button>();
		btn.onClick.RemoveAllListeners();
		btn.onClick.AddListener(() =>
		{
			CharacterAssistTipUITask.StartTask(btn.gameObject, _1, null);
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
				battleAssistConditionBaseItemUIController = m_assistCondPool.Allocate(out _2);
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

	private void OnContentLinkTextClick(string _1, string _1)
	{
		if (_1.Equals("skill"))
		{
			float width = transform.parent.parent.GetComponent<RectTransform>().rect.width;
			CommonSkillSimpleDescUIController.ShowSkillDesc(_1, transform.parent.parent, new Vector2(0f - width, 0f));
		}
		else if (_1.Equals("buff"))
		{
			float width2 = transform.parent.parent.GetComponent<RectTransform>().rect.width;
			CommonSkillSimpleDescUIController.ShowBuffDesc(_1, transform.parent.parent, new Vector2(0f - width2, 0f));
		}
	}
}
