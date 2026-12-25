using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuddhaAffixInBattleUIController : UIControllerBase
{
	public bool m_isOpenUI;

	public int m_currentLevelId;

	public bool m_isShowOurAffix;

	public BuddhaLevelInfo m_buddhaLevelInfo;

	public bool m_isdefaultSort = true;

	public List<int> m_sortedOutAffixs;

	public List<int> m_sortedEnemyAffixs;

	public GameObjectPool<InBattleAffixItemUIController> m_itemPool;

	public Coroutine m_checkClick;

	public PointerEventData m_pointerEventData;

	public List<RaycastResult> m_raycastResults;

	public CommonUIStateController m_mainUIState;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_scrollRootUIState;

	[AutoBind("./Root/SealButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sealButton;

	[AutoBind("./Root/SealList/TopGroup/TltleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Root/SealList/SortButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sortButton;

	[AutoBind("./Root/SealList/CloseArrow", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Root/SealList/ButtonGroup/HelpButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ourAffixBtn;

	[AutoBind("./Root/SealList/ButtonGroup/HardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_enemyAffixBtn;

	[AutoBind("./Root/SealList/HelpScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_ScrollView;

	[AutoBind("./Root/SealList/HelpScrollView/Viewport/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemPrefab;

	[AutoBind("./Root/SealList/HelpScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Root/SealList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_listObj;

	[AutoBind("./Root/SealList/bg1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bgObj;

	[AutoBind("./Root/SealList/TopGroup/IconImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultyText;

	[AutoBind("./Root/SealList/TipsText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tipsText;

	[AutoBind("./Root/SealList/SortButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_sortBtnText;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SealUIPrefab.prefab";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_ourAffixBtn.OnClick.AddListener(() =>
		{
			OnAffixToggleClick(p1: true);
		});
		m_enemyAffixBtn.OnClick.AddListener(() =>
		{
			OnAffixToggleClick(p1: false);
		});
		m_sortButton.OnClick.AddListener(() =>
		{
			SwitchSortType(!m_isdefaultSort);
		});
		m_sealButton.OnClick.AddListener(OnOpenBtnClick);
		m_closeBtn.OnClick.AddListener(OnCloseBtnClick);
		m_itemPrefab.SetActiveSafely(p2: false);
		m_mainUIState = GetComponent<CommonUIStateController>();
		m_itemPool = new GameObjectPool<InBattleAffixItemUIController>();
		m_itemPool.Setup(m_itemPrefab, m_content);
	}

	public void InitByCurrentBattle()
	{
		m_isOpenUI = false;
		m_isShowOurAffix = false;
		m_currentLevelId = GameStaticVar.gamePlayer._0024KKd(0);
		if (m_currentLevelId != 0)
		{
			m_buddhaLevelInfo = GameStaticVar.gamePlayer._0024QLD(m_currentLevelId);
			m_isdefaultSort = true;
			m_sortedOutAffixs = m_buddhaLevelInfo.CurSelectedOurAffixIds.ToList();
			m_sortedEnemyAffixs = m_buddhaLevelInfo.CurSelectedEnemyAffixIds.ToList();
			m_sortedEnemyAffixs.Sort((int p1, int p2) =>
			{
				int num2 = BuddhaHelper._0024AoB(m_currentLevelId, p1);
				int num3 = BuddhaHelper._0024AoB(m_currentLevelId, p2);
				return Mathf.Clamp(num2 - num3, -1, 1);
			});
			ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(m_currentLevelId);
			ConfigDataBuddhaLevelGroupInfo configDataBuddhaLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaLevelGroupInfo(configDataBuddhaAffixLevelInfo.Group);
			m_titleText.text = ConfigDataUtils._0024Shb(configDataBuddhaLevelGroupInfo.NameStrKey);
			int num = BuddhaHelper._0024aoB(m_currentLevelId, m_sortedEnemyAffixs);
			m_difficultyText.text = num.ToString();
			m_listObj.SetActiveSafely(p2: false);
		}
	}

	public void ShowOrHideUIByBattleUILayoutEnum(BattleUILayoutEnum p1)
	{
		bool p2 = p1 == BattleUILayoutEnum.BasicCommonButton || p1 == BattleUILayoutEnum.Actor_Skill;
		this.SetActiveSafely(p2);
	}

	public void ShowUI(bool p1, bool p2)
	{
		if (!p1)
		{
			if (m_isOpenUI)
			{
				m_mainUIState.SetToUIStateExtra("Show", p2);
				m_scrollRootUIState.SetToUIStateExtra("CloseList", p2);
				m_isOpenUI = false;
			}
			if (m_checkClick != null)
			{
				StopCoroutine(m_checkClick);
				m_checkClick = null;
			}
			return;
		}
		SwitchAffixTypeAndRefreshUI(m_isShowOurAffix);
		if (!m_isOpenUI)
		{
			m_mainUIState.SetToUIStateExtra("Close", p2);
			m_scrollRootUIState.SetToUIStateExtra("ShowList", p2);
			m_isOpenUI = true;
		}
		if (m_checkClick != null)
		{
			StopCoroutine(m_checkClick);
		}
		m_checkClick = StartCoroutine(CheckClickCoroutine());
	}

	private void SwitchAffixTypeAndRefreshUI(bool p1)
	{
		m_itemPool.Deactive();
		m_sortButton.SetActiveSafely(!p1);
		m_isShowOurAffix = p1;
		List<int> list = null;
		if (m_isdefaultSort)
		{
			list = (m_isShowOurAffix ? m_buddhaLevelInfo.CurSelectedOurAffixIds : m_buddhaLevelInfo.CurSelectedEnemyAffixIds);
		}
		else
		{
			list = (m_isShowOurAffix ? m_sortedOutAffixs : m_sortedEnemyAffixs);
		}
		if (list.Count == 0)
		{
			m_tipsText.SetActiveSafely(p2: true);
			return;
		}
		m_tipsText.SetActiveSafely(p2: false);
		m_ScrollView.ScrollToTop();
		foreach (int item in list)
		{
			m_itemPool.Allocate().Show(m_currentLevelId, item, p1);
		}
	}

	private void OnAffixToggleClick(bool p1)
	{
		m_ourAffixBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra(p1 ? "Light" : "Normal");
		m_enemyAffixBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra(p1 ? "Normal" : "Light");
		SwitchAffixTypeAndRefreshUI(p1);
	}

	private void SwitchSortType(bool p1)
	{
		m_isdefaultSort = p1;
		SwitchAffixTypeAndRefreshUI(m_isShowOurAffix);
		m_sortBtnText.text = (p1 ? ConfigDataUtils._0024thb(StringTableId.StringTableId_FuTuChengTipsSortBtnDefault) : ConfigDataUtils._0024thb(StringTableId.StringTableId_FuTuChengTipsSortBtnDifficulty));
	}

	private void OnOpenBtnClick()
	{
		OnAffixToggleClick(m_isShowOurAffix);
		ShowUI(p1: true, p2: false);
	}

	private void OnCloseBtnClick()
	{
		ShowUI(p1: false, p2: false);
	}

	private IEnumerator CheckClickCoroutine()
	{
		EventSystem eventSystem = EventSystem.current;
		m_pointerEventData = new PointerEventData(eventSystem);
		m_raycastResults = new List<RaycastResult>();
		while (true)
		{
			yield return null;
			if (!DunHuangHelper.IsButtonDown())
			{
				continue;
			}
			if (Input.touchCount > 0)
			{
				m_pointerEventData.position = Input.GetTouch(0).position;
			}
			else
			{
				m_pointerEventData.position = Input.mousePosition;
			}
			_ = m_pointerEventData.position;
			eventSystem.RaycastAll(m_pointerEventData, m_raycastResults);
			bool flag = false;
			if (m_raycastResults.Count == 0)
			{
				flag = false;
			}
			else
			{
				foreach (RaycastResult raycastResult in m_raycastResults)
				{
					if (raycastResult.gameObject == m_bgObj)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				ShowUI(p1: false, p2: false);
			}
		}
	}

	public static bool IsNeedShowUI()
	{
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.isReportReplay)
		{
			return false;
		}
		if (BattleStaticVar.battleType != BattleType.BattleType_BuddhaChallenge)
		{
			return BattleStaticVar.battleType == BattleType.BattleType_BuddhaDaily;
		}
		return true;
	}
}
