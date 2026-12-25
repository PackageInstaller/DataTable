using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class HotSpringRecordUITask(string p1) : UITask("HotSpringRecordUITask")
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HotSpringRecordUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFestival2025Prefab_ABS/SpringFestival2025RecordUIPrefab.prefab",
			m_index = 0,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "HotSpringRecordUIController",
			m_attachPath = "./",
			m_attachLayerName = "HotSpringRecordUILayer",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HotSpringRecordUIController")
		}
	};

	public const string TaskName = "HotSpringRecordUITask";

	public const string ParamKey4RoleID = "RoleID";

	public const string ParamKey4OnClose = "ParamKey4OnClose";

	private HotSpringRecordUIController m_mainUICtrl;

	private int m_roleID;

	private Action m_onClose;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HotSpringRecordUITask StartUITask(int p1, UIIntent p2 = null, Action p3 = null, Action<bool> p4 = null, Action p5 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, "HotSpringRecordUITask");
		uIIntentReturnable.SetParam("RoleID", p1);
		uIIntentReturnable.SetParam("ParamKey4OnClose", p5);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3, p4) is HotSpringRecordUITask result))
		{
			Debug.LogError("start HotSpringRecordUITask failure");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnPause()
	{
		UnRegisterEvent();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		RegisterEvent();
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		UnRegisterEvent();
		base.OnStop();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0 && m_uiCtrlArray[0] != null)
		{
			m_mainUICtrl = m_uiCtrlArray[0] as HotSpringRecordUIController;
		}
		RegisterEvent();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainUICtrl.CreateUIProcess());
		}
		HotSpringRoleInfo hotSpringRoleInfo = m_playerContext.GamePlayer._0024gYd(m_roleID);
		if (hotSpringRoleInfo == null)
		{
			hotSpringRoleInfo = new HotSpringRoleInfo
			{
				RoleId = m_roleID
			};
		}
		m_mainUICtrl.UpdateView(hotSpringRoleInfo);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_roleID = uIIntentCustom.GetStructParam<int>("RoleID");
			m_onClose = uIIntentCustom.GetClassParam<Action>("ParamKey4OnClose");
		}
	}

	private void RegisterEvent()
	{
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.SetButtonClickListener("m_closeButton", OnCloseBtnClicked);
			m_mainUICtrl.SetButtonClickListener("m_closeBGButton", OnCloseBtnClicked);
			m_mainUICtrl.SetButtonClickListener("m_closeBGButton1", OnCloseBtnClicked);
			m_mainUICtrl.EventOnRewardBoxClick += OnBoxButtonClick;
		}
	}

	private void UnRegisterEvent()
	{
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.SetButtonClickListener("m_closeButton", null);
			m_mainUICtrl.SetButtonClickListener("m_closeBGButton", null);
			m_mainUICtrl.SetButtonClickListener("m_closeBGButton1", null);
			m_mainUICtrl.EventOnRewardBoxClick -= OnBoxButtonClick;
		}
	}

	private void OnCloseBtnClicked(UIControllerBase p1)
	{
		PlayUIProcess(m_mainUICtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			if (m_onClose != null)
			{
				m_onClose();
			}
		});
	}

	private void OnBoxButtonClick(int p1, int p2)
	{
		HotSpringGetRoleFeelingRewardNetwork hotSpringGetRoleFeelingRewardNetwork = new HotSpringGetRoleFeelingRewardNetwork(p1, p2);
		hotSpringGetRoleFeelingRewardNetwork.Start();
		hotSpringGetRoleFeelingRewardNetwork.EventOnStop += (Task task) =>
		{
			HotSpringGetRoleFeelingRewardNetwork hotSpringGetRoleFeelingRewardNetwork2 = task as HotSpringGetRoleFeelingRewardNetwork;
			if (hotSpringGetRoleFeelingRewardNetwork2 != null && hotSpringGetRoleFeelingRewardNetwork2.Result == 0)
			{
				ShowRewardUITask.StartUITask(hotSpringGetRoleFeelingRewardNetwork2.Rewards, p2: false, () =>
				{
					HotSpringGameUtil.UpdateRedPoint();
					m_mainUICtrl.UpdateRedPoint();
					Singleton<EventManager>.Instance._0024bOb(EventID.HotSpringGameRewardUpgrade);
				});
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(hotSpringGetRoleFeelingRewardNetwork2.Result);
			}
		};
	}
}
