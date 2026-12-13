using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuLinkageTransitionUITask : UITask
{
	private const string InputLockName = "TaiWuLinkageTransition";

	private static bool s_isTransitionPipelineRunning;

	private TaiWuLinkageTransitionUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TaiWuLinkageTransitionLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB72TaiWuPrefab_ABS/OB72TaiWuChangeScreenUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TaiWuLinkageTransitionLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TaiWuLinkageTransitionUIController"),
			m_ctrlName = "TaiWuLinkageTransitionUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartTransitionPipeline(UIIntent _1, Type _1, Action _1, Action _1)
	{
		if (!s_isTransitionPipelineRunning && !(_1 == null) && _1 != null && _1 != null)
		{
			s_isTransitionPipelineRunning = true;
			UIManager.Instance.GlobalUIInputEnable("TaiWuLinkageTransition", _1: false);
			string state1Name = GetStateNameByTaskName(_1.Name, 1);
			string state2Name = GetStateNameByTaskName(_1.Name, 2);
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(TaiWuLinkageTransitionUITask).Name);
			if (UIManager.Instance.StartUITask(uIIntentReturnable, _1: false, _1: false, null, (bool flag) =>
			{
				TaiWuLinkageTransitionUITask taiWuLinkageTransitionUITask = (flag ? UIUtility.FindUITaskWithType<TaiWuLinkageTransitionUITask>() : null);
				if (taiWuLinkageTransitionUITask == null)
				{
					EndTransition();
				}
				else
				{
					taiWuLinkageTransitionUITask.PlayTransitionFlow(_1, _1, _1, state1Name, state2Name);
				}
			}) == null && s_isTransitionPipelineRunning)
			{
				EndTransition();
			}
		}
	}

	public TaiWuLinkageTransitionUITask(string _1)
		: base(typeof(TaiWuLinkageTransitionUITask).Name)
	{
	}

	protected override void OnStop()
	{
		EndTransition();
		base.OnStop();
	}

	protected override void OnPause()
	{
		EndTransition();
		base.OnPause();
	}

	protected override void UpdateView()
	{
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as TaiWuLinkageTransitionUIController;
		}
	}

	private void PlayTransitionFlow(Type _1, Action _1, Action _1, string _1, string _1)
	{
		UIProcess uIProcess = ProjectUUIProcessFactory.CreateWaitUITaskLoadAllResCompletedProcess(_1, _1);
		UIProcess uIProcess2 = ProjectUUIProcessFactory.CreateActionProcess(_1);
		UIProcess uIProcess3 = ProjectUUIProcessFactory.CreateOpenUITaskProcess(_1, _1);
		UIProcess uIProcess4 = ProjectUUIProcessFactory.Serial(ProjectUUIProcessFactory.Parallel(uIProcess, m_mainCtrl.CreateTransitionStateProcess(_1)), ProjectUUIProcessFactory.Parallel(uIProcess2, uIProcess3), m_mainCtrl.CreateTransitionStateProcess(_1));
		PlayUIProcess(uIProcess4, _1: true, delegate
		{
			EndTransition();
			Stop();
		});
	}

	private static void EndTransition()
	{
		if (s_isTransitionPipelineRunning)
		{
			s_isTransitionPipelineRunning = false;
			UIManager.Instance.GlobalUIInputEnable("TaiWuLinkageTransition", _1: true);
		}
	}

	private static string GetStateNameByTaskName(string _1, int _1)
	{
		if (_1 == typeof(TaiWuUnrealSeaUITask).Name)
		{
			if (_1 != 1)
			{
				return "ButterflyClose";
			}
			return "ButterflyShow";
		}
		if (_1 == typeof(TaiWuXiShuaiMainUITask).Name)
		{
			if (_1 != 1)
			{
				return "XiShuaiClose";
			}
			return "XiShuaiShow";
		}
		return string.Empty;
	}
}
