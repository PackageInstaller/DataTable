using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianClueNoteUIController : UIControllerBase
{
	private int m_caseId;

	private int m_curPageIndex;

	private int m_maxPageIndex;

	private List<BaoQingTianClueItemUIController> m_clueItemList = new List<BaoQingTianClueItemUIController>();

	private List<BaoQingTianClueItemUIController> m_needPlayUnlockAniClueItemList = new List<BaoQingTianClueItemUIController>();

	private List<BaoQingTianClueNodeTabUIController> m_caseTabList = new List<BaoQingTianClueNodeTabUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/ReasoningButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_judgeButtonStateCtrl;

	[AutoBind("./Root/ReasoningButton/TextGroup/ReasoningText/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_judgeButtonRedPoint;

	[AutoBind("./Root/ReasoningButton/ProgressGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_processRoot;

	[AutoBind("./Root/ReasoningButton/ProgressGroup/PercentageText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_processText;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/ReasoningButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ratiocinateButton;

	[AutoBind("./Root/ClueRootGroup/NextPageButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_nextPageButton;

	[AutoBind("./Root/ClueRootGroup/FrontPageButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_prePageButton;

	[AutoBind("./Root/ClueRootGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_clueRoot;

	[AutoBind("./Root/BG/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_caseTabRoot;

	public event Action<int> EventOnClueItemClick;

	public event Action<int> EventOnCaseTabClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitClueItemParam();
		foreach (GameObject child in m_clueRoot.GetChildren())
		{
			child.SetActiveSafely(_1: true);
		}
		m_caseTabList.Clear();
		foreach (GameObject child2 in m_caseTabRoot.GetChildren())
		{
			m_caseTabList.Add(GameObjectUtility.AddControllerToGameObject<BaoQingTianClueNodeTabUIController>(child2));
		}
	}

	public void InitClueItemParam()
	{
		m_clueItemList.Clear();
		GetClueItemInChildren(m_clueRoot, ref m_clueItemList);
	}

	private void GetClueItemInChildren(GameObject _1, ref List<BaoQingTianClueItemUIController> _1)
	{
		if (_1 == null)
		{
			_1 = new List<BaoQingTianClueItemUIController>();
		}
		foreach (GameObject child in _1.GetChildren())
		{
			BaoQingTianClueItemParam component = child.GetComponent<BaoQingTianClueItemParam>();
			if (component != null)
			{
				BaoQingTianClueItemUIController baoQingTianClueItemUIController = GameObjectUtility.AddControllerToGameObject<BaoQingTianClueItemUIController>(component.gameObject);
				baoQingTianClueItemUIController.Init(component, OnClueItemClick);
				_1.Add(baoQingTianClueItemUIController);
				baoQingTianClueItemUIController.SetActiveSafely(_1: false);
			}
			GetClueItemInChildren(child, ref _1);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void InitCasePanel(List<int> _1)
	{
		for (int i = 0; i < m_caseTabList.Count; i++)
		{
			if (i >= _1.Count)
			{
				m_caseTabList.get_Item(i).SetActiveSafely(_1: false);
				continue;
			}
			m_caseTabList.get_Item(i).SetActiveSafely(_1: true);
			m_caseTabList.get_Item(i).InitItem(_1.get_Item(i), OnCaseTabClick);
		}
		List<int> list = new List<int>();
		foreach (int item in _1)
		{
			foreach (ConfigDataBaoQingTianNoteInfo noteConf in ConfigDataLoader.Instance.GetConfigDataBaoQingTianCaseInfo(item).NoteConfs)
			{
				list.Add(noteConf.ID);
			}
		}
		List<int> list2 = new List<int>();
		foreach (BaoQingTianClueItemUIController clueItem in m_clueItemList)
		{
			list2.Add(clueItem.ConfigId);
		}
		foreach (int item2 in list)
		{
			if (!list2.Contains(item2))
			{
				Debug.LogErrorFormat("BaoQingTianClueNoteUIController.InitCasePanel 配置中的 手记 配置没有对应BaoQingTianClueItemParam 节点 手记ID:{0}", item2);
			}
		}
	}

	public void UpdateCasePanel(int _1)
	{
		foreach (BaoQingTianClueNodeTabUIController caseTab in m_caseTabList)
		{
			caseTab.UpdateItem(_1);
		}
	}

	public void UpdateCluePanel(int _1, int _1, int _1)
	{
		m_caseId = _1;
		m_curPageIndex = _1;
		m_maxPageIndex = 1;
		m_needPlayUnlockAniClueItemList.Clear();
		foreach (BaoQingTianClueItemUIController clueItem in m_clueItemList)
		{
			clueItem.UpdateItem(_1, _1);
			if (clueItem.IsNeedPlayUnlockAni(m_caseId, m_curPageIndex))
			{
				m_needPlayUnlockAniClueItemList.Add(clueItem);
			}
			m_maxPageIndex = ((clueItem.CaseId == m_caseId && m_maxPageIndex < clueItem.PageIndex) ? clueItem.PageIndex : m_maxPageIndex);
		}
		m_processText.text = $"{Mathf.Clamp(_1, 0, 100)}%";
		bool flag = _1 >= 100;
		bool flag2 = GameStaticVar.gamePlayer._0024RdD(m_caseId);
		CommonUIStateController judgeButtonStateCtrl = m_judgeButtonStateCtrl;
		string text;
		if (flag2)
		{
			text = "Review";
		}
		else
		{
			text = (flag ? "CompeleteWithVFX" : "Incompelete");
		}
		judgeButtonStateCtrl.SetToUIStateExtra(text);
		m_processRoot.SetActiveSafely(!flag2);
		m_judgeButtonRedPoint.SetActiveSafely(flag && !flag2);
		m_prePageButton.gameObject.SetActiveSafely(m_curPageIndex > 1);
		m_nextPageButton.gameObject.SetActiveSafely(m_curPageIndex < m_maxPageIndex);
	}

	public void PlayUnlockAni()
	{
		List<int> clueReadList = BaoQTUtilty.GetClueReadList();
		bool flag = false;
		foreach (BaoQingTianClueItemUIController needPlayUnlockAniClueItem in m_needPlayUnlockAniClueItemList)
		{
			flag = true;
			clueReadList.Add(needPlayUnlockAniClueItem.ConfigId);
		}
		m_needPlayUnlockAniClueItemList.Clear();
		if (flag)
		{
			BaoQTUtilty.SetClueReadList(clueReadList);
		}
	}

	public bool CanChangePage(int _1)
	{
		int num = m_curPageIndex + _1;
		if (num > 0 && num <= m_maxPageIndex)
		{
			return true;
		}
		return false;
	}

	private void OnClueItemClick(int _1)
	{
		if (EventOnClueItemClick != null)
		{
			EventOnClueItemClick(_1);
		}
	}

	private void OnCaseTabClick(int _1)
	{
		if (EventOnCaseTabClick != null)
		{
			EventOnCaseTabClick(_1);
		}
	}
}
