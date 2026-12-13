using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerAddChallengeTimeUITask(string _1) : UITask(_1)
{
	private ConfigDataItemInfo m_itemInfo;

	private int m_itemCount;

	private JiuRuTowerAddChallengeTimeUIController m_mainCtrl;

	private const string ParamKey_EventOnChallengeCountAdd = "EventOnChallengeCountAdd";

	private const string ParamKey_ItemInfo = "ItemInfo";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "JiuRuTowerAddChallengeTimeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/JiuRuTa/JiuRuEnegryUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JiuRuTowerAddChallengeTimeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JiuRuTowerAddChallengeTimeUIController"),
			m_ctrlName = "JiuRuTowerAddChallengeTimeUIController"
		}
	};

	private static string TaskName = "JiuRuTowerAddChallengeTimeUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private event Action EventOnChallengeCountAdd;

	public static JiuRuTowerAddChallengeTimeUITask StartUITask(bool _1, Action _1)
	{
		ConfigDataItemInfo addChallengeTimeItem = JiuRuTowerUtil.GetAddChallengeTimeItem(_1);
		if (addChallengeTimeItem == null)
		{
			return null;
		}
		UIIntentCustom uIIntentCustom = new UIIntentCustom(TaskName);
		uIIntentCustom.SetParam("EventOnChallengeCountAdd", _1);
		uIIntentCustom.SetParam("ItemInfo", addChallengeTimeItem);
		return UIManager.Instance.StartUITask(uIIntentCustom) as JiuRuTowerAddChallengeTimeUITask;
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

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_useButton", null);
		}
		EventOnChallengeCountAdd = null;
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as JiuRuTowerAddChallengeTimeUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_useButton", OnUseItemButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_itemCount = m_playerContext.GamePlayer._0024Qtd(m_itemInfo.ID, ItemType.ItemType_Item);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_itemInfo, m_itemCount);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("JiuRuTowerAddChallengeTimeUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnUseItemButtonClick(UIControllerBase _1)
	{
		if (m_itemCount == 0)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_JiuRuLingNotEnoughTip));
			return;
		}
		ItemUseNetTask itemUseNetTask = new ItemUseNetTask(m_itemInfo.ID, m_itemInfo.ItemType, 1);
		itemUseNetTask.EventOnStop += (Task task) =>
		{
			ItemUseNetTask itemUseNetTask2 = task as ItemUseNetTask;
			if (itemUseNetTask2.Result == 0)
			{
				StringTableId stringTableId = ((m_itemInfo.FunParams.Count > 0 && m_itemInfo.FunParams.get_Item(0) == 1) ? StringTableId.StringTableId_JiuRuTowerMainTowerTip : StringTableId.StringTableId_JiuRuTowerPropertyTowerTip);
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_JiuRuTowreChallengeTimeAddTip), ConfigDataUtils._0024nGb(stringTableId)));
				OnBackButtonClick(null);
				if (EventOnChallengeCountAdd != null)
				{
					EventOnChallengeCountAdd();
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(itemUseNetTask2.Result);
			}
		};
		itemUseNetTask.Start();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			EventOnChallengeCountAdd = null;
			EventOnChallengeCountAdd += uIIntentCustom.GetClassParam<Action>("EventOnChallengeCountAdd");
			m_itemInfo = uIIntentCustom.GetClassParam<ConfigDataItemInfo>("ItemInfo");
		}
	}
}
