using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattleFaBaoEquipUITask(string p1) : UITask(p1)
{
	private BattleFaBaoEquipUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BattleFaBaoEquipUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/MagicTreasureDetailUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "BattleFaBaoEquipUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleFaBaoEquipUIController"),
			m_attachLayerName = "BattleFaBaoEquipUI"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BattleFaBaoEquipUITask StartTask()
	{
		UIIntentCustom p = new UIIntentCustom(typeof(BattleFaBaoEquipUITask).Name);
		if (!(UIManager.Instance.StartUITask(p, p2: true) is BattleFaBaoEquipUITask result))
		{
			Debug.LogError("start BattleFaBaoEquipUITask error! ");
			return null;
		}
		return result;
	}

	public static void StopUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(BattleFaBaoEquipUITask).Name, p2: false) is BattleFaBaoEquipUITask battleFaBaoEquipUITask)
		{
			if (!battleFaBaoEquipUITask.m_isOpeningUI)
			{
				battleFaBaoEquipUITask.Stop();
			}
			else
			{
				battleFaBaoEquipUITask.m_isNeedCloseOnPostUpdateViewEnd = true;
			}
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		UIUtility.SetLayerProperty(MainLayer, 100);
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as BattleFaBaoEquipUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_explainButton", OnExplainButtonClick);
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnCloseButtonClick);
		}
	}

	protected override void RegisterPlayerContextEvents()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnEquipButtonClick += EventOnEquipFaBaoButtonClick;
			m_mainCtrl.EventOnUnloadButtonClick += EventOnUnloadFaBaoButtonClick;
		}
	}

	protected override void UnregisterPlayerContextEvents()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnEquipButtonClick -= EventOnEquipFaBaoButtonClick;
			m_mainCtrl.EventOnUnloadButtonClick -= EventOnUnloadFaBaoButtonClick;
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.ShowAndUpdateInfo();
	}

	private void FaBaoCarrySlotEquipSuccess(int p1, int p2, bool p3)
	{
		m_mainCtrl.UpdateInfo();
		if (p3)
		{
			if (!m_playerContext.RemoveFaBaoActorInFormation(BattleStaticVar.hostTeamControllerId, p1, out var p4))
			{
				Debug.Log("RemoveFaBaoActorInFormation failed errorCode: " + p4);
				TipWindowUITask.ShowTipWindow(p4, TipWindowUITask.TipType.Normal);
			}
			return;
		}
		IFaBaoActor faBaoActor = m_playerContext.GamePlayer._0024YtD(p1);
		if (faBaoActor != null && !m_playerContext.SetFaBaoActorInFormation(BattleStaticVar.hostTeamControllerId, faBaoActor._0024BQd(), p2, out var p5))
		{
			Debug.Log("SetFaBaoActorInFormation failed errorCode: " + p5);
			TipWindowUITask.ShowTipWindow(p5, TipWindowUITask.TipType.Normal);
		}
	}

	private void OnCloseButtonClick(UIControllerBase p1)
	{
		m_mainCtrl.HidePanel(StopUITask);
	}

	private void OnExplainButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_FaBaoEquipPanel);
	}

	private void EventOnEquipFaBaoButtonClick(IFaBaoActor p1)
	{
		if (!BattleFaBaoHelper.IsHaveEmptyFaBaoSlot())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_FaBaoInstallFull);
			return;
		}
		int p2 = p1._0024qOC();
		int bestSlotId4FaBao = BattleFaBaoHelper.GetBestSlotId4FaBao();
		SendFaBaoCarrySlotEquipReq(p2, bestSlotId4FaBao, p3: false);
	}

	private void EventOnUnloadFaBaoButtonClick(IFaBaoActor p1)
	{
		if (BattleFaBaoHelper.IsFaBaoEquipped(p1))
		{
			int p2 = p1._0024qOC();
			int faBaoEquipSlotId = BattleFaBaoHelper.GetFaBaoEquipSlotId(p1);
			SendFaBaoCarrySlotEquipReq(p2, faBaoEquipSlotId, p3: true);
		}
	}

	private void SendFaBaoCarrySlotEquipReq(int p1, int p2, bool p3)
	{
		FaBaoCarrySlotEquipNetTask faBaoCarrySlotEquipNetTask = new FaBaoCarrySlotEquipNetTask(p1, p2, p3);
		faBaoCarrySlotEquipNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is FaBaoCarrySlotEquipNetTask faBaoCarrySlotEquipNetTask2))
			{
				Debug.LogError("FaBaoCarrySlotEquipNetTask == null");
			}
			else if (faBaoCarrySlotEquipNetTask2.IsNetworkError)
			{
				Debug.LogError("FaBaoCarrySlotEquipNetTask.IsNetworkError");
			}
			else if (faBaoCarrySlotEquipNetTask2.Result == 0)
			{
				FaBaoCarrySlotEquipSuccess(faBaoCarrySlotEquipNetTask2.m_faBaoId, faBaoCarrySlotEquipNetTask2.m_slotId, faBaoCarrySlotEquipNetTask2.m_isRemove);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(faBaoCarrySlotEquipNetTask2.Result, TipWindowUITask.TipType.Normal);
			}
		};
		faBaoCarrySlotEquipNetTask.Start();
	}
}
