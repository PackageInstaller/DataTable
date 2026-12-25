using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardSpellTipUIController : UIControllerBase
{
	private bool m_selfIsRight;

	private BattleSkillDescItemUIController m_skillDetailUIController;

	private BuffDescItemUIController m_buffDetailUIController;

	private CloseSelfUIWhenClickOut m_closeSelfUIWhenClickOut;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./MainRoot/Background/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bGImage;

	[AutoBind("./MainRoot", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftRightUiState;

	[AutoBind("./MainRoot/TopActorInfo/NameRoot/Name", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./MainRoot/TopActorInfo/CostGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_manaCostText;

	[AutoBind("./MainRoot/TopActorInfo/ActorIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_cardIcon;

	[AutoBind("./MainRoot/TopActorInfo/TypeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_teamTypeUIState;

	[AutoBind("./MainRoot/CenterBasicInfo/Movement", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_durationRoot;

	[AutoBind("./MainRoot/CenterBasicInfo/AttackRange", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_AttackRangeRoot;

	[AutoBind("./MainRoot/CenterBasicInfo/Category", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_CategoryRoot;

	[AutoBind("./MainRoot/CenterBasicInfo/Range", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillRangeRoot;

	[AutoBind("./MainRoot/CenterBasicInfo/Category/Value", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_CategoryValue;

	[AutoBind("./MainRoot/CenterBasicInfo/Movement/Value", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_durationValue;

	[AutoBind("./MainRoot/CenterBasicInfo/Range/Value", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillRangeValue;

	[AutoBind("./MainRoot/CenterBasicInfo/AttackRange/Value", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_AttackRangeValue;

	[AutoBind("./MainRoot/BottomSkillInfo/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_skillDesScrollView;

	[AutoBind("./MainRoot/BottomSkillInfo/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillNameText;

	[AutoBind("./MainRoot/BottomSkillInfo/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_skillDesText;

	[AutoBind("./Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy1;

	[AutoBind("./Dummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy2;

	[AutoBind("./MainRoot/TopActorInfo/PassiveTag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_passiveTag;

	public event Action EventOnCloseButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeSelfUIWhenClickOut = gameObject.AddComponent<CloseSelfUIWhenClickOut>();
		m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_bGImage.gameObject);
		m_closeSelfUIWhenClickOut.EventOnCloseUI += OnCloseButtonClick;
		m_skillDesText.OnLinkClick.RemoveAllListeners();
		m_skillDesText.OnLinkClick.AddListener(OnClickLinkText);
		m_skillDetailUIController = BattleSkillDescItemUIController.Create(m_dummy1.transform);
		m_skillDetailUIController.SetActiveSafely(p2: false);
		m_buffDetailUIController = BuffDescItemUIController.Create(m_dummy1.transform);
		m_buffDetailUIController.SetActiveSafely(p2: false);
		m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_skillDetailUIController.gameObject);
		m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_buffDetailUIController.gameObject);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		if (p1)
		{
			m_closeSelfUIWhenClickOut.OpenUI();
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdateRefinerPanel(int p1)
	{
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(p1);
		if (configDataSouShenMonsterRefinerInfo != null)
		{
			m_nameText.text = configDataSouShenMonsterRefinerInfo.SpellEffectName;
			m_skillDesText.text = configDataSouShenMonsterRefinerInfo.SpellEffectDesc;
			m_manaCostText.text = configDataSouShenMonsterRefinerInfo.MonsterRefinerSpellCost.ToString();
			bool flag = configDataSouShenMonsterRefinerInfo.SpellEffects.IsNullOrEmpty();
			m_manaCostText.SetActiveSafely(!flag);
			m_skillNameText.text = StringTableId.StringTableId_SouShenSkillTitle.GetString();
			m_cardIcon.sprite = AssetUtility.GetSprite(configDataSouShenMonsterRefinerInfo.SepllIcon);
			SouShenUIUtility.ShowRefinerSkillDescByInfoTool(p1, m_durationValue, m_CategoryValue, m_skillRangeValue, m_AttackRangeValue, m_durationRoot, m_CategoryRoot, m_skillRangeRoot, m_AttackRangeRoot);
			m_skillDesScrollView.ScrollToTop();
			m_passiveTag.SetActiveSafely(flag);
		}
	}

	public void UpdatePanel(bool p1)
	{
		m_selfIsRight = p1;
		m_leftRightUiState.SetToUIStateExtra(p1 ? "Right" : "Left", p2: true);
		m_teamTypeUIState.SetToUIStateExtra("We");
		m_skillDesScrollView.ScrollToTop();
		UpdateLinkUIDummy();
	}

	private void UpdateLinkUIDummy()
	{
		if (m_selfIsRight)
		{
			m_skillDetailUIController.m_parentRectTransform.gameObject.SetParent(m_dummy1);
			m_buffDetailUIController.gameObject.SetParent(m_dummy1);
		}
		else
		{
			m_skillDetailUIController.m_parentRectTransform.gameObject.SetParent(m_dummy2);
			m_buffDetailUIController.gameObject.SetParent(m_dummy2);
		}
		m_skillDetailUIController.m_parentRectTransform.localPosition = Vector3.zero;
		m_buffDetailUIController.transform.localPosition = Vector3.zero;
	}

	private void OnClickLinkText(string p1, string p2)
	{
		if (int.TryParse(p2, out var result))
		{
			if (p1 == "skill")
			{
				m_skillDetailUIController.UpdateSkillInfoWithId(result, SkillTypeEnum.PositiveSkill, p3: false);
			}
			else if (p1 == "buff")
			{
				m_buffDetailUIController.UpdateAndShow(result);
			}
		}
	}

	private void OnCloseButtonClick()
	{
		if (EventOnCloseButtonClick != null)
		{
			EventOnCloseButtonClick();
		}
	}
}
