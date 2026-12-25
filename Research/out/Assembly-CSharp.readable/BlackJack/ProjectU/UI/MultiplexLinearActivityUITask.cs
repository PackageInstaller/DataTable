using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.MLActivity;

namespace BlackJack.ProjectU.UI;

public class MultiplexLinearActivityUITask(string p1) : UITask(p1)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MLActivityLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/MiShiZhiYinUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MLActivityLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MultiplexLinearActivityUICtrl"),
			m_ctrlName = "MultiplexLinearActivityUICtrl"
		}
	};

	public MultiplexLinearActivityUICtrl m_ctrl;

	public MultiplexLinearActivityMapTask MapTask;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static MultiplexLinearActivityUITask StartTask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(MultiplexLinearActivityUITask).Name);
		return UIManager.Instance.StartUITask(p2) as MultiplexLinearActivityUITask;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_ctrl = m_uiCtrlArray[0] as MultiplexLinearActivityUICtrl;
		m_ctrl.mUITask = this;
		m_ctrl.SetButtonClickListener("m_btnBack", OnClose);
	}

	protected override void OnLoadAllResCompleted()
	{
		base.OnLoadAllResCompleted();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.UnrealSea);
		}
		return base.OnStart(p1, p2);
	}

	protected override void OnPause()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.UnrealSea);
		}
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.UnrealSea);
		}
		return base.OnResume(p1, p2);
	}

	protected override void UpdateView()
	{
		m_ctrl.Show();
	}

	private void PlayUIProcessSafe(UIProcess p1, Action<UIProcess, bool> p2 = null)
	{
		if (p1 != null)
		{
			PlayUIProcess(p1, p2: true, p2);
		}
	}

	private void OnClose(UIControllerBase p1)
	{
		MapTask.Close(() =>
		{
			UITaskBase uITaskBase = ReturnPrevUITask();
			if (uITaskBase == null)
			{
				uITaskBase = ReturnPreIntentUITask();
			}
			if (uITaskBase != null && uITaskBase.Name != "WorldMapUITask" && WorldMapUITask.Instance != null && WorldMapUITask.Instance.State == TaskState.Running)
			{
				WorldMapUITask.Instance.Pause();
			}
			if (uITaskBase == null && !CampMapTask.IsActive)
			{
				UnchartedUITask.StartTask(WorldMapUITask.Instance.CurrentIntent, SecretsTopType.SecretsTopType_DailyLimit, () =>
				{
					WorldMapUITask.Instance.Pause();
					UIManager.Instance.FindUITaskWithName(typeof(UnchartedUITask).Name)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
				});
			}
		});
	}

	private UITaskBase ReturnPreIntentUITask()
	{
		if (BattleStaticVar.PreIntent == null)
		{
			return null;
		}
		UITaskBase uITaskBase = UIManager.Instance.ReturnUITask(BattleStaticVar.PreIntent);
		if (uITaskBase == null)
		{
			uITaskBase = UIManager.Instance.StartUITask(BattleStaticVar.PreIntent);
		}
		return uITaskBase;
	}

	protected override void OnStop()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.UnrealSea);
		}
		base.OnStop();
		MapTask.Stop();
	}
}
