using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueTalentUITask(string p1) : UITask(typeof(XiYouRogueTalentUITask).Name)
{
	private XiYouRogueTalentUIController m_mainCtrl;

	private Dictionary<int, List<int>> m_talentDic = new Dictionary<int, List<int>>();

	private int m_selectedTalentId;

	private List<int> m_needItemIdList = new List<int>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "XiYouRogueTalentUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouRoguelikeTalentUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouRogueTalentUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouRogueTalentUIController"),
			m_ctrlName = "XiYouRogueTalentUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static XiYouRogueTalentUITask StartUITask(UIIntent p1, Action<bool> p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(XiYouRogueTalentUITask).Name);
		XiYouRogueTalentUITask obj = UIManager.Instance.StartUITask(p3, p2: true, p3: false, null, p2) as XiYouRogueTalentUITask;
		if (obj == null)
		{
			Debug.LogError("start XiYouRogueTalentUITask failed.");
		}
		return obj;
	}

	public static bool HasCanStudyTalent()
	{
		int p = 0;
		foreach (ConfigDataXiyouFacultyInfo value in ConfigDataLoader.Instance.GetAllConfigDataXiyouFacultyInfo().Values)
		{
			if (GameStaticVar.gamePlayer._0024xGe(value.ID, out p))
			{
				return true;
			}
		}
		return false;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		_ = m_mainCtrl != null;
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as XiYouRogueTalentUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.EventOnTalentItemClick += OnTalentItemClick;
			m_mainCtrl.TipCtrl.SetButtonClickListener("m_backButton", OnTalentPanelCloseButtonClick);
			m_mainCtrl.TipCtrl.SetButtonClickListener("m_backBgButton", OnTalentPanelCloseButtonClick);
			m_mainCtrl.TipCtrl.SetButtonClickListener("m_activeButton", OnActiveTalentButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		m_selectedTalentId = 0;
		m_talentDic.Clear();
		m_needItemIdList.Clear();
		foreach (int key in ConfigDataLoader.Instance.GetAllConfigDataXiyouFacultyGroupInfo().Keys)
		{
			m_talentDic.set_Item(key, new List<int>());
		}
		foreach (ConfigDataXiyouFacultyInfo value in ConfigDataLoader.Instance.GetAllConfigDataXiyouFacultyInfo().Values)
		{
			if (m_talentDic.ContainsKey(value.GroupId))
			{
				m_talentDic.get_Item(value.GroupId).Add(value.ID);
			}
			foreach (ItemInfo needItem in value.NeedItems)
			{
				if (!m_needItemIdList.Contains(needItem.ItemId))
				{
					m_needItemIdList.Add(needItem.ItemId);
				}
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.UpdatePanel(m_talentDic);
		}
		m_mainCtrl.RefreshPanel(m_needItemIdList);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.TipCtrl.ShowOrCloseTip(p1: false, p2: true);
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("XiYouRogueUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("XiYouRogueUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_XiYouTalent);
	}

	private void OnTalentItemClick(int p1)
	{
		Debug.Log("XiYouRogueUITask.OnTalentItemClick");
		if (CheckTalentUnlock(p1))
		{
			m_selectedTalentId = p1;
			m_mainCtrl.TipCtrl.UpdateTip(p1);
			m_mainCtrl.TipCtrl.ShowOrCloseTip(p1: true, p2: false);
		}
	}

	private void OnActiveTalentButtonClick(UIControllerBase p1)
	{
		Debug.Log("XiYouRogueUITask.OnActiveTalentButtonClick");
		if (!CheckTalentUnlock(m_selectedTalentId))
		{
			return;
		}
		int p2 = 0;
		GameStaticVar.gamePlayer._0024xGe(m_selectedTalentId, out p2);
		if (p2 != 0)
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			return;
		}
		XiYouTalentStudyNetTask xiYouTalentStudyNetTask = new XiYouTalentStudyNetTask(m_selectedTalentId);
		xiYouTalentStudyNetTask.EventOnStop += (Task task) =>
		{
			if (task is XiYouTalentStudyNetTask xiYouTalentStudyNetTask2)
			{
				if (xiYouTalentStudyNetTask2.IsNetworkError)
				{
					Debug.LogError("XiYouTalentStudyNetTask.IsNetworkError");
				}
				else if (xiYouTalentStudyNetTask2.Result == 0)
				{
					m_mainCtrl.TipCtrl.ShowOrCloseTip(p1: false, p2: false);
					StartUpdatePipeLine(null, p2: false, p3: false, p4: true, PlayTalentLearnAni);
				}
			}
		};
		xiYouTalentStudyNetTask.Start();
	}

	private void OnTalentPanelCloseButtonClick(UIControllerBase p1)
	{
		Debug.Log("XiYouRogueUITask.OnTalentPanelCloseButtonClick");
		m_mainCtrl.TipCtrl.ShowOrCloseTip(p1: false, p2: false);
	}

	private void PlayTalentLearnAni(bool p1)
	{
	}

	private bool CheckTalentUnlock(int p1)
	{
		int p2 = 0;
		if (!GameStaticVar.gamePlayer._0024yGe(p1, out p2))
		{
			ConfigDataXiyouFacultyInfo configDataXiyouFacultyInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyInfo(p1);
			if (p2 == 14582)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XiyouTalentTotalLevelRequireTip), configDataXiyouFacultyInfo.UnlockFacultyTotalLevel));
			}
			else
			{
				TipWindowUITask.ShowTipWindow((configDataXiyouFacultyInfo == null) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_FalseData) : configDataXiyouFacultyInfo.UnlockTip);
			}
			return false;
		}
		return true;
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}
}
