using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidSelectUIController : UIControllerBase
{
	public Action actionOnReturnBtnClicked;

	public Action actionOnExplainBtnClicked;

	public Action actionOnStartBtnClicked;

	public Action<CaveRaidInfo> actionOnClicked;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_explainBtn;

	[AutoBind("./BottomGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_leftTimeText;

	[AutoBind("./BeginButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_startBtn;

	[AutoBind("./BeginButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_startBtnState;

	[AutoBind("./RaidScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_stageScroll;

	[AutoBind("./RaidScrollView/Viewport/StageGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_stageItemRoot;

	[AutoBind("./BottomGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummyRoot;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_mainButton;

	private List<CaveRaidSelectTrailItemUIController> m_trainItemCtrlList = new List<CaveRaidSelectTrailItemUIController>();

	private List<CommonItemIconUIController> m_commonItemCtrlList = new List<CommonItemIconUIController>();

	private int m_leftSec;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
		m_explainBtn.onClick.AddListener(OnExplainBtnClicked);
		m_startBtn.onClick.AddListener(OnStartBtnClicked);
		InitTrainItemCtrl(m_stageItemRoot);
		InitCommonItemCtrl(m_itemDummyRoot);
	}

	public void PlayShowAnim(Action p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	public void UpdateView(CaveRaidGroupInfo p1, CaveRaidInfo p2, MountainSeasonState p3)
	{
		int b = -1;
		int a = -1;
		for (int i = 0; i < p1.itemInfoList.Count; i++)
		{
			CaveRaidInfo caveRaidInfo = p1.itemInfoList.get_Item(i) as CaveRaidInfo;
			if (i < m_trainItemCtrlList.Count)
			{
				bool flag = caveRaidInfo == p2;
				bool flag2 = !caveRaidInfo.isUnlocked;
				CaveRaidSelectTrailItemUIController caveRaidSelectTrailItemUIController = m_trainItemCtrlList.get_Item(i);
				caveRaidSelectTrailItemUIController.SetActiveSafely(p2: true);
				caveRaidSelectTrailItemUIController.UpdateView(caveRaidInfo);
				caveRaidSelectTrailItemUIController.RefreshCtrlState(flag2, flag);
				if (!flag2)
				{
					b = i;
				}
				if ((p3 != MountainSeasonState.NotStart) & flag)
				{
					a = i;
				}
				caveRaidSelectTrailItemUIController.RefreshRunningState(p3, flag);
			}
		}
		for (int j = p1.itemInfoList.Count; j < m_trainItemCtrlList.Count; j++)
		{
			m_trainItemCtrlList.get_Item(j).SetActiveSafely(p2: false);
		}
		m_startBtnState.SetToUIStateExtra((p3 == MountainSeasonState.Completed) ? "Grey" : "Normal");
		int num = Mathf.Min(a, b);
		if (num < 0)
		{
			num = Mathf.Max(a, b);
		}
		num = Mathf.Min(num, m_trainItemCtrlList.Count);
		if (num >= 0)
		{
			UIUtility.SetNormalizeOfScrollIndex(m_stageScroll, num, m_trainItemCtrlList.Count);
		}
		else if (m_stageScroll != null)
		{
			m_stageScroll.horizontalNormalizedPosition = 0f;
		}
		UpdateResourceGroup();
		if (p2 != null)
		{
			UIUtility.RefreshItemCtrlListByDropGroup(m_commonItemCtrlList, p2.config.Preview);
		}
	}

	public void Select(CaveRaidInfo p1)
	{
		UIUtility.RefreshItemCtrlListByDropGroup(m_commonItemCtrlList, p1.config.Preview);
		for (int i = 0; i < m_trainItemCtrlList.Count; i++)
		{
			CaveRaidSelectTrailItemUIController caveRaidSelectTrailItemUIController = m_trainItemCtrlList.get_Item(i);
			if (caveRaidSelectTrailItemUIController.info != null)
			{
				bool flag = caveRaidSelectTrailItemUIController.info == p1;
				MountainSeasonState p2 = ((GameStaticVar.gamePlayer != null) ? GameStaticVar.gamePlayer._0024Ozd() : MountainSeasonState.NotStart);
				m_trainItemCtrlList.get_Item(i).Select(flag);
				m_trainItemCtrlList.get_Item(i).RefreshRunningState(p2, flag);
			}
		}
	}

	public void UpdateResourceGroup()
	{
	}

	private void OnReturnBtnClicked()
	{
		if (actionOnReturnBtnClicked != null)
		{
			actionOnReturnBtnClicked();
		}
	}

	private void OnExplainBtnClicked()
	{
		if (actionOnExplainBtnClicked != null)
		{
			actionOnExplainBtnClicked();
		}
	}

	private void OnStartBtnClicked()
	{
		if (actionOnStartBtnClicked != null)
		{
			actionOnStartBtnClicked();
		}
	}

	private void OnClicked(CaveRaidInfo p1)
	{
		if (actionOnClicked != null)
		{
			actionOnClicked(p1);
		}
	}

	private void InitTrainItemCtrl(GameObject p1)
	{
		for (int i = 0; i < p1.transform.childCount; i++)
		{
			CaveRaidSelectTrailItemUIController caveRaidSelectTrailItemUIController = GameObjectUtility.AddControllerToGameObject<CaveRaidSelectTrailItemUIController>(p1.transform.GetChild(i).gameObject);
			caveRaidSelectTrailItemUIController.actionOnClicked = OnClicked;
			m_trainItemCtrlList.Add(caveRaidSelectTrailItemUIController);
		}
	}

	private void InitCommonItemCtrl(GameObject p1)
	{
		for (int i = 0; i < p1.transform.childCount; i++)
		{
			CommonItemIconUIController item = UIUtility.AttachCommonItemIconCtrl(p1.transform.GetChild(i), p2: true, p3: false);
			m_commonItemCtrlList.Add(item);
		}
	}

	private void Update()
	{
		if (PlayerContextBase.GetInstance() is ProjectUPlayerContext projectUPlayerContext)
		{
			TimeSpan p = projectUPlayerContext.GamePlayer._0024lZD() - projectUPlayerContext.GetCurrServerTime();
			int num = (int)p.TotalSeconds;
			if (m_leftSec != num)
			{
				m_leftTimeText.text = UIUtility.TimeSpanToString4(p);
				m_leftSec = num;
			}
		}
	}
}
