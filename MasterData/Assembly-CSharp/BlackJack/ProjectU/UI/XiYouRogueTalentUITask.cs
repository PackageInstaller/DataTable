using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueTalentUITask(string _1) : UITask(typeof(XiYouRogueTalentUITask).Name)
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

	public static XiYouRogueTalentUITask StartUITask(UIIntent _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(XiYouRogueTalentUITask).Name);
		XiYouRogueTalentUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as XiYouRogueTalentUITask;
		if (obj == null)
		{
			Debug.LogError("start XiYouRogueTalentUITask failed.");
		}
		return obj;
	}

	public static bool HasCanStudyTalent()
	{
		int  = 0;
		foreach (ConfigDataXiyouFacultyInfo value in ConfigDataLoader.Instance.GetAllConfigDataXiyouFacultyInfo().Values)
		{
			if (GameStaticVar.gamePlayer._0024MFe(value.ID, out ))
			{
				return true;
			}
		}
		return false;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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
			m_mainCtrl.TipCtrl.ShowOrCloseTip(false, true);
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("XiYouRogueUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnDescButtonClick(UIControllerBase _1)
	{
		Debug.Log("XiYouRogueUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_XiYouTalent);
	}

	private void OnTalentItemClick(int _1)
	{
		Debug.Log("XiYouRogueUITask.OnTalentItemClick");
		if (CheckTalentUnlock(_1))
		{
			m_selectedTalentId = _1;
			m_mainCtrl.TipCtrl.UpdateTip(_1);
			m_mainCtrl.TipCtrl.ShowOrCloseTip(true, false);
		}
	}

	private void OnActiveTalentButtonClick(UIControllerBase _1)
	{
		Debug.Log("XiYouRogueUITask.OnActiveTalentButtonClick");
		if (!CheckTalentUnlock(m_selectedTalentId))
		{
			return;
		}
		int _2 = 0;
		GameStaticVar.gamePlayer._0024MFe(m_selectedTalentId, out _2);
		if (_2 != 0)
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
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
					m_mainCtrl.TipCtrl.ShowOrCloseTip(false, false);
					StartUpdatePipeLine(null, _1: false, _1: false, _1: true, PlayTalentLearnAni);
				}
			}
		};
		xiYouTalentStudyNetTask.Start();
	}

	private void OnTalentPanelCloseButtonClick(UIControllerBase _1)
	{
		Debug.Log("XiYouRogueUITask.OnTalentPanelCloseButtonClick");
		m_mainCtrl.TipCtrl.ShowOrCloseTip(false, false);
	}

	private void PlayTalentLearnAni(bool _1)
	{
	}

	private bool CheckTalentUnlock(int _1)
	{
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024NFe(_1, out _2))
		{
			ConfigDataXiyouFacultyInfo configDataXiyouFacultyInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyInfo(_1);
			if (_2 == 14582)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_XiyouTalentTotalLevelRequireTip), configDataXiyouFacultyInfo.UnlockFacultyTotalLevel));
			}
			else
			{
				TipWindowUITask.ShowTipWindow((configDataXiyouFacultyInfo == null) ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_FalseData) : configDataXiyouFacultyInfo.UnlockTip);
			}
			return false;
		}
		return true;
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}
}
