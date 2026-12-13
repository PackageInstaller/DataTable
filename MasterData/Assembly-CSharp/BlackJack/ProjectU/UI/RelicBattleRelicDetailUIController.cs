using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RelicBattleRelicDetailUIController : UIControllerBase
{
	private int m_relicId;

	private GameObjectPool<RelicBattleRelicDetailBuffItemUIController> m_bufItemPool = new GameObjectPool<RelicBattleRelicDetailBuffItemUIController>();

	private List<RelicBattleRelicDetailBuffItemUIController> m_buffItemList = new List<RelicBattleRelicDetailBuffItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/PanelGroup/Detail/InfoGroup/Type/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_typeText;

	[AutoBind("./Root/PanelGroup/Detail/InfoGroup/CoolGroup/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cdText;

	[AutoBind("./Root/PanelGroup/Detail/InfoGroup/RangeGroup/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillSelectRangeText;

	[AutoBind("./Root/PanelGroup/Detail/InfoGroup/ScopeGroup/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillRangeText;

	[AutoBind("./Root/PanelGroup/Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Root/PanelGroup/Detail/DescScrollView/Viewport/DescGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillDesc;

	[AutoBind("./Root/PanelGroup/Detail/DescScrollView/Viewport/DescGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_skillDescRoot;

	[AutoBind("./Root/PanelGroup/EffectDetail/DescScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_buffItemScrollRect;

	[AutoBind("./Root/PanelGroup/EffectDetail/DescScrollView/Viewport/DescGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buffItemRoot;

	[AutoBind("./Root/PanelGroup/EffectDetail/DescScrollView/Viewport/DescGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buffItemObj;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_skillDesc is UnderscoreLinkText)
		{
			((UnderscoreLinkText)m_skillDesc).OnLinkClick.AddListener(OnContentLinkTextClick);
		}
		GameObjectUtility.AddControllerToGameObject<RelicBattleRelicDetailBuffItemUIController>(m_buffItemObj);
		m_bufItemPool.Setup(m_buffItemObj, m_buffItemRoot);
		m_buffItemObj.SetActiveSafely(_1: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(int _1)
	{
		m_relicId = _1;
		UpdateRelicInfo();
		UpdateBuffList();
	}

	public void SetScrollRectEnable(bool _1)
	{
		m_buffItemScrollRect.enabled = _1;
	}

	public void ResetScrollPos()
	{
		m_buffItemRoot.transform.localPosition = Vector3.zero;
		foreach (RelicBattleRelicDetailBuffItemUIController buffItem in m_buffItemList)
		{
			buffItem.ResetScorllViewPos();
		}
	}

	private void UpdateRelicInfo()
	{
		ConfigDataRelicBattleRelicInfo configDataRelicBattleRelicInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleRelicInfo(m_relicId);
		SkillUIInfo skillUIInfo = new SkillUIInfo(configDataRelicBattleRelicInfo.ShowSkillId, SBSectMechanismUIUtil.GetSkillType(configDataRelicBattleRelicInfo.ShowSkillId));
		m_nameText.SetTextSafely(configDataRelicBattleRelicInfo.Name);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, null, null, m_skillDesc);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, m_cdText, m_typeText, m_skillRangeText, m_skillSelectRangeText);
		m_skillDescRoot.localPosition = Vector3.zero;
	}

	private void UpdateBuffList()
	{
		m_bufItemPool.Deactive();
		m_buffItemList.Clear();
		ConfigDataRelicBattleRelicInfo configDataRelicBattleRelicInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleRelicInfo(m_relicId);
		foreach (int showBuff in configDataRelicBattleRelicInfo.ShowBuffList)
		{
			bool  = false;
			RelicBattleRelicDetailBuffItemUIController relicBattleRelicDetailBuffItemUIController = m_bufItemPool.Allocate(out );
			if ()
			{
				relicBattleRelicDetailBuffItemUIController.Init();
			}
			relicBattleRelicDetailBuffItemUIController.UpdateBufItem(showBuff);
			m_buffItemList.Add(relicBattleRelicDetailBuffItemUIController);
		}
		foreach (int showBattleAssist in configDataRelicBattleRelicInfo.ShowBattleAssistList)
		{
			bool _2 = false;
			RelicBattleRelicDetailBuffItemUIController relicBattleRelicDetailBuffItemUIController2 = m_bufItemPool.Allocate(out _2);
			if (_2)
			{
				relicBattleRelicDetailBuffItemUIController2.Init();
			}
			relicBattleRelicDetailBuffItemUIController2.UpdateBattleAssistItem(showBattleAssist);
			m_buffItemList.Add(relicBattleRelicDetailBuffItemUIController2);
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		UIUtility.OnContentLinkTextClick(_1, _1, m_skillDesc.gameObject);
	}
}
