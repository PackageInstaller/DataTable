using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerAwakenUnitSkillInfoUIController : MonoBehaviour
{
	private Text m_skillNameText;

	private UnderscoreLinkText m_skillDescText;

	private Text m_skillcdText;

	private Text m_skillTypeText;

	private Text m_skillRangeText;

	private Text m_skillSelectRangeText;

	private Image m_skillIcon;

	private GameObject m_costGroup;

	private SkillDescFormatScrollViewUIController m_formatDescCtrl;

	private GameObject m_formatSkillDescPrefab;

	private GameObject m_formatSkillDescParent;

	private CommonUIStateController m_skillDescUIState;

	private void Awake()
	{
		m_skillNameText = transform.Find("Viewport/Content/SkillInfo/NameText").GetComponent<Text>();
		m_skillDescText = transform.Find("Viewport/Content/SkillInfo/DescGroup/DescText").GetComponent<UnderscoreLinkText>();
		m_skillcdText = transform.Find("Viewport/Content/SkillInfo/InfoGroup/ClamDown/InfoText").GetComponent<Text>();
		m_skillTypeText = transform.Find("Viewport/Content/SkillInfo/InfoGroup/Type/InfoText").GetComponent<Text>();
		m_skillSelectRangeText = transform.Find("Viewport/Content/SkillInfo/InfoGroup/Range/InfoText").GetComponent<Text>();
		m_skillRangeText = transform.Find("Viewport/Content/SkillInfo/InfoGroup/Scope/InfoText").GetComponent<Text>();
		m_skillIcon = transform.Find("Viewport/Content/SkillInfo/SkillGroup/SkillIcon").GetComponent<Image>();
		m_costGroup = transform.Find("Viewport/Content/SkillInfo/CostGroup").gameObject;
		m_skillDescUIState = transform.Find("Viewport/Content/SkillInfo/DescState").GetComponent<CommonUIStateController>();
		m_formatSkillDescParent = transform.Find("Viewport/Content/SkillInfo/DescGroup_New/Viewport/Content").gameObject;
		m_formatSkillDescPrefab = transform.Find("Viewport/Content/SkillInfo/DescGroup_New/Viewport/Content/DescItem").gameObject;
		if (m_formatSkillDescParent != null)
		{
			m_formatDescCtrl = GameObjectUtility.AddControllerToGameObject<SkillDescFormatScrollViewUIController>(m_formatSkillDescParent);
			m_formatDescCtrl.Init(m_formatSkillDescPrefab, m_formatSkillDescParent);
			m_formatDescCtrl.EventOnLinkTextClick = OnContentLinkTextClick;
		}
		m_skillDescText.OnLinkClick.AddListener(OnContentLinkTextClick);
	}

	public void UpdateView(int _1, SkillTypeEnum _1, IStaticActor _1, SkillStatus _1)
	{
		SkillUIInfo skillUIInfo = new SkillUIInfo(_1, _1);
		UnderscoreLinkText underscoreLinkText = m_skillDescText;
		if (ShowFormatSkillDesc(skillUIInfo))
		{
			underscoreLinkText = null;
		}
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, m_costGroup, m_skillNameText, underscoreLinkText);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, m_skillcdText, m_skillTypeText, m_skillRangeText, m_skillSelectRangeText);
		string text = SkillUIInfo._0024atb(_1, _1);
		m_skillIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetEffectSkinSkillIcon(_1, text));
		if (_1 == SkillStatus.Learned)
		{
			UIUtility.SetImageDefault(m_skillIcon.gameObject);
		}
		else
		{
			UIUtility.SetImageGray(m_skillIcon.gameObject);
		}
	}

	private bool ShowFormatSkillDesc(SkillUIInfo _1)
	{
		if (m_skillDescUIState == null || m_formatDescCtrl == null || _1 == null)
		{
			return false;
		}
		if (!m_formatDescCtrl.ShowFormatDesc(_1.m_desc, _1.m_skillType))
		{
			m_skillDescUIState.SetToUIStateExtra("Normal");
			return false;
		}
		m_skillDescUIState.SetToUIStateExtra("Format");
		return true;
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
