using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleCardHistoryUIController : UIControllerBase
{
	public const int MaxShowCardHistoryCount = 40;

	public CloseSelfUIWhenClickOut m_closeSelfUIWhenClickOut;

	public List<CardRecord> m_cardRecords;

	public GameObjectPool<BattleCardHistoryCharItem> m_charCardItemPool;

	public GameObjectPool<BattleCardHistorySpellItem> m_spellCardItemPool;

	public GameObjectPool<BattleCardHistoryRefinerSkillItem> m_refinerSkillItemPool;

	public GameObjectPool<BattleCardHistoryFatigueDamageItem> m_fatigueDamageItemPool;

	public BattleSkillDescItemUIController m_skillDetailUIController;

	public BuffDescItemUIController m_buffDetailUIController;

	[AutoBind("./MainRoot", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchScrollUIState;

	[AutoBind("./MainRoot/ScrollView4", AutoBindAttribute.InitState.Inactive, false)]
	public ScrollRect m_scrollViewAuto;

	[AutoBind("./MainRoot/ScrollView5", AutoBindAttribute.InitState.Inactive, false)]
	public ScrollRect m_scrollViewFixed;

	[AutoBind("./MainRoot/ScrollView1", AutoBindAttribute.InitState.Inactive, false)]
	public ScrollRect m_scrollViewSingle;

	[AutoBind("./MainRoot/ScrollView4/Viewport/Content/Layout", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scrollViewAutoRoot;

	[AutoBind("./MainRoot/ScrollView5/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scrollViewFixedRoot;

	[AutoBind("./MainRoot/ScrollView1/Viewport/Content/Layout", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scrollViewSingleRoot;

	[AutoBind("./MainRoot/ScrollView4/Viewport/Content/Layout/PlayerGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_charCardItem1;

	[AutoBind("./MainRoot/ScrollView4/Viewport/Content/Layout/MonsterGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_spellCardItem1;

	[AutoBind("./MainRoot/ScrollView5/Viewport/Content/PlayerGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_charCardItem2;

	[AutoBind("./MainRoot/ScrollView5/Viewport/Content/MonsterGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_spellCardItem2;

	[AutoBind("./MainRoot/ScrollView1/Viewport/Content/Layout/PlayerGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_charCardItem3;

	[AutoBind("./MainRoot/ScrollView1/Viewport/Content/Layout/MonsterGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_spellCardItem3;

	[AutoBind("./MainRoot/ScrollView4/Viewport/Content/Layout/SkillGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_skillGroup1;

	[AutoBind("./MainRoot/ScrollView5/Viewport/Content/SkillGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_skillGroup2;

	[AutoBind("./MainRoot/ScrollView1/Viewport/Content/Layout/SkillGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_skillGroup3;

	[AutoBind("./MainRoot/ScrollView4/Viewport/Content/Background/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_scroll1bGImage;

	[AutoBind("./MainRoot/ScrollView5/Background/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_scroll2bGImage;

	[AutoBind("./MainRoot/MovingGlowState", AutoBindAttribute.InitState.NotInit, false)]
	public SplineEffectPlayer m_splineEffectPlayer;

	[AutoBind("./MainRoot/MovingGlow", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_movingGlow;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bGImage;

	[AutoBind("./Dummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tipsDummy;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SearchGodBattlePrefab/SearchGodSearchHistoryPrefab.prefab";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_scrollViewAuto.GetComponent<CommonUIStateController>().SetToUIStateExtra("Close", true);
		m_scrollViewFixed.GetComponent<CommonUIStateController>().SetToUIStateExtra("Close", true);
		m_charCardItemPool = new GameObjectPool<BattleCardHistoryCharItem>();
		m_charCardItemPool.Setup(m_charCardItem1, m_scrollViewSingleRoot);
		m_spellCardItemPool = new GameObjectPool<BattleCardHistorySpellItem>();
		m_spellCardItemPool.Setup(m_spellCardItem1, m_scrollViewSingleRoot);
		m_refinerSkillItemPool = new GameObjectPool<BattleCardHistoryRefinerSkillItem>();
		m_refinerSkillItemPool.Setup(m_skillGroup1, m_scrollViewSingleRoot);
		m_fatigueDamageItemPool = new GameObjectPool<BattleCardHistoryFatigueDamageItem>();
		m_fatigueDamageItemPool.Setup(m_spellCardItem1, m_scrollViewSingleRoot);
		m_skillDetailUIController = BattleSkillDescItemUIController.Create(m_tipsDummy.transform);
		m_skillDetailUIController.SetActiveSafely(_1: false);
		m_buffDetailUIController = BuffDescItemUIController.Create(m_tipsDummy.transform);
		m_buffDetailUIController.SetActiveSafely(_1: false);
		HideAllScroll();
	}

	public static BattleCardHistoryUIController Create(Transform _1)
	{
		GameObject gameObject = Object.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SearchGodBattlePrefab/SearchGodSearchHistoryPrefab.prefab"), _1);
		BattleCardHistoryUIController historyUI = GameObjectUtility.AddControllerToGameObject<BattleCardHistoryUIController>(gameObject);
		historyUI.m_closeSelfUIWhenClickOut = gameObject.AddComponent<CloseSelfUIWhenClickOut>();
		historyUI.m_closeSelfUIWhenClickOut.EventOnCloseUI += () =>
		{
			historyUI.ShowMainUI(false, false).Start(delegate
			{
				Singleton<EventManager>.Instance._0024sNb(EventID.SouShenBattleHistoryCloseEnd, _1: false);
				historyUI.HideAllScroll();
			});
		};
		historyUI.m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(historyUI.m_scroll1bGImage.gameObject);
		historyUI.m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(historyUI.m_scroll2bGImage.gameObject);
		historyUI.m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(historyUI.m_skillDetailUIController.gameObject);
		historyUI.m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(historyUI.m_buffDetailUIController.gameObject);
		historyUI.m_bGImage.SetActiveSafely(_1: false);
		return historyUI;
	}

	public UIProcess ShowMainUI(bool _1, bool _1 = false)
	{
		if (_1 && m_closeSelfUIWhenClickOut != null)
		{
			m_closeSelfUIWhenClickOut.OpenUI();
		}
		ScrollRect scrollRect;
		if (_1 && m_cardRecords.Count == 1)
		{
			scrollRect = m_scrollViewSingle;
		}
		else
		{
			scrollRect = ((m_cardRecords.Count > 4) ? m_scrollViewFixed : m_scrollViewAuto);
		}
		string text = (_1 ? "Close1" : "Close");
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(scrollRect.GetComponent<CommonUIStateController>(), _1 ? "Show" : text, false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshUI(List<CardRecord> _1, bool _1 = false)
	{
		m_charCardItemPool.Deactive();
		m_spellCardItemPool.Deactive();
		m_refinerSkillItemPool.Deactive();
		m_fatigueDamageItemPool.Deactive();
		m_cardRecords = _1;
		if (m_cardRecords == null)
		{
			return;
		}
		ScrollRect scrollRect = null;
		GameObject gameObject = null;
		_ = m_cardRecords.Count;
		if (_1 && m_cardRecords.Count == 1)
		{
			scrollRect = m_scrollViewSingle;
			gameObject = m_scrollViewSingleRoot;
		}
		else if (m_cardRecords.Count <= 4)
		{
			scrollRect = m_scrollViewAuto;
			gameObject = m_scrollViewAutoRoot;
		}
		else
		{
			scrollRect = m_scrollViewFixed;
			gameObject = m_scrollViewFixedRoot;
		}
		scrollRect.ScrollToTop();
		for (int i = 0; i < m_cardRecords.Count && i < 40; i++)
		{
			CardRecord cardRecord = m_cardRecords.get_Item(i);
			switch (cardRecord.Type)
			{
			case RecordType.RecordType_MonsterRefinerSpell:
			{
				bool _4 = false;
				BattleCardHistoryRefinerSkillItem battleCardHistoryRefinerSkillItem = m_refinerSkillItemPool.Allocate(out _4, gameObject);
				if (_4)
				{
					battleCardHistoryRefinerSkillItem.SetLinkTextEvent(OnClickLinkText);
				}
				battleCardHistoryRefinerSkillItem.RefreshUI(cardRecord);
				break;
			}
			case RecordType.RecordType_PlayCard:
			{
				bool _3 = false;
				if (cardRecord.Card._0024oLA() == SouShenCardType.SouShenCardType_Spell)
				{
					BattleCardHistorySpellItem battleCardHistorySpellItem = m_spellCardItemPool.Allocate(out _3, gameObject);
					if (_3)
					{
						battleCardHistorySpellItem.SetLinkTextEvent(OnClickLinkText);
					}
					battleCardHistorySpellItem.RefreshUI(cardRecord);
				}
				else
				{
					m_charCardItemPool.Allocate(out _3, gameObject).RefreshUI(cardRecord);
				}
				break;
			}
			case RecordType.RecordType_FatigueDamage:
			{
				bool _2 = false;
				m_fatigueDamageItemPool.Allocate(out _2, gameObject).RefreshUI(cardRecord);
				break;
			}
			}
		}
	}

	private void HideAllScroll()
	{
		m_scrollViewAuto.SetActiveSafely(_1: false);
		m_scrollViewFixed.SetActiveSafely(_1: false);
		m_scrollViewSingle.SetActiveSafely(_1: false);
	}

	private void OnClickLinkText(string _1, string _1)
	{
		if (int.TryParse(_1, out var result))
		{
			if (_1 == "skill")
			{
				m_skillDetailUIController.UpdateSkillInfoWithId(result, SkillTypeEnum.PositiveSkill, _1: false);
			}
			else if (_1 == "buff")
			{
				m_buffDetailUIController.UpdateAndShow(result);
			}
		}
	}
}
