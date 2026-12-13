using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class XuanYuanEventChoiceEventUITask(string _1) : UITask("XuanYuanEventChoiceEventUITask")
{
	private XuanYuanEventChoiceEventUIController m_mainCtrl;

	private UIProcess m_tmpProcess;

	private LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "XuanYuanEventChoiceEventUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/XuanYuanEventUIPrefab.prefab"
		}
	};

	private UIControllerDesc[] m_ctrls = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XuanYuanEventChoiceEventUILayer",
			m_attachPath = "./",
			m_ctrlName = "XuanYuanEventChoiceEventUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XuanYuanEventChoiceEventUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrls;

	public static void StartTask(int _1, int _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, "XuanYuanEventChoiceEventUITask");
		uIIntentReturnable.SetParam("eventid", _1);
		uIIntentReturnable.SetParam("towerid", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as XuanYuanEventChoiceEventUIController;
		m_mainCtrl.EventOnSelectBranch += OnEventSelectBranch;
	}

	protected override void UpdateView()
	{
		if (m_tmpProcess != null)
		{
			m_tmpProcess.Stop(UIProcess.StopOption.Cancel);
		}
		UIIntentReturnable obj = m_currIntent as UIIntentReturnable;
		int structParam = obj.GetStructParam<int>("eventid");
		int structParam2 = obj.GetStructParam<int>("towerid");
		m_mainCtrl.UpdateEvent(structParam2, structParam);
	}

	private void OnEventSelectBranch(int _1)
	{
		CloseTask();
		UIIntentReturnable obj = m_currIntent as UIIntentReturnable;
		_ = GameManager.Instance.PlayerContext;
		int structParam = obj.GetStructParam<int>("towerid");
		int structParam2 = obj.GetStructParam<int>("eventid");
		ClimbCompletedWayPointEventReqOnChooseEventNetTask climbCompletedWayPointEventReqOnChooseEventNetTask = new ClimbCompletedWayPointEventReqOnChooseEventNetTask(structParam, structParam2, new ClimbTowerChooseEventParam
		{
			OptionIndex = _1
		});
		climbCompletedWayPointEventReqOnChooseEventNetTask.EventOnStop += WayPointEventReqOnChooseEventAck;
		climbCompletedWayPointEventReqOnChooseEventNetTask.Start();
	}

	private void WayPointEventReqOnChooseEventAck(Task _1)
	{
		ClimbCompletedWayPointEventReqOnChooseEventNetTask climbCompletedWayPointEventReqOnChooseEventNetTask = _1 as ClimbCompletedWayPointEventReqOnChooseEventNetTask;
		XuanYuanSwordTowerEvents.WayPointEventReqAckImp(climbCompletedWayPointEventReqOnChooseEventNetTask.Result, climbCompletedWayPointEventReqOnChooseEventNetTask.m_towerId, climbCompletedWayPointEventReqOnChooseEventNetTask.m_eventId, climbCompletedWayPointEventReqOnChooseEventNetTask.m_eventResult);
	}

	private void CloseTask()
	{
		m_tmpProcess = m_mainCtrl.CreateUIProcess();
		PlayUIProcess(m_tmpProcess, _1: true, (UIProcess uIProcess, bool flag) =>
		{
			m_tmpProcess = null;
			if (flag)
			{
				Pause();
			}
		});
	}
}
