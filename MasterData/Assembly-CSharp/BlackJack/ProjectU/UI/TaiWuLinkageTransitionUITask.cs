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

	public static void StartTransitionPipeline(UIIntent p1, Type p2, Action p3, Action p4)
	{
		if (!s_isTransitionPipelineRunning && !(p2 == null) && p3 != null && p4 != null)
		{
			s_isTransitionPipelineRunning = true;
			UIManager.Instance.GlobalUIInputEnable("TaiWuLinkageTransition", p2: false);
			string state1Name = GetStateNameByTaskName(p2.Name, 1);
			string state2Name = GetStateNameByTaskName(p2.Name, 2);
			UIIntentReturnable p5 = new UIIntentReturnable(p1, typeof(TaiWuLinkageTransitionUITask).Name);
			if (UIManager.Instance.StartUITask(p5, p2: false, p3: false, null, (bool flag) =>
			{
				TaiWuLinkageTransitionUITask taiWuLinkageTransitionUITask = (flag ? UIUtility.FindUITaskWithType<TaiWuLinkageTransitionUITask>() : null);
				if (taiWuLinkageTransitionUITask == null)
				{
					EndTransition();
				}
				else
				{
					taiWuLinkageTransitionUITask.PlayTransitionFlow(p2, p3, p4, state1Name, state2Name);
				}
			}) == null && s_isTransitionPipelineRunning)
			{
				EndTransition();
			}
		}
	}

	public TaiWuLinkageTransitionUITask(string p1)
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

	private void PlayTransitionFlow(Type p1, Action p2, Action p3, string p4, string p5)
	{
		UIProcess uIProcess = ProjectUUIProcessFactory.CreateWaitUITaskLoadAllResCompletedProcess(p1, p3);
		UIProcess uIProcess2 = ProjectUUIProcessFactory.CreateActionProcess(p2);
		UIProcess uIProcess3 = ProjectUUIProcessFactory.CreateOpenUITaskProcess(p1, p3);
		UIProcess p6 = ProjectUUIProcessFactory.Serial(ProjectUUIProcessFactory.Parallel(uIProcess, m_mainCtrl.CreateTransitionStateProcess(p4)), ProjectUUIProcessFactory.Parallel(uIProcess2, uIProcess3), m_mainCtrl.CreateTransitionStateProcess(p5));
		PlayUIProcess(p6, p2: true, (UIProcess uIProcess4, bool flag) =>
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
			UIManager.Instance.GlobalUIInputEnable("TaiWuLinkageTransition", p2: true);
		}
	}

	private static string GetStateNameByTaskName(string p1, int p2)
	{
		if (p1 == typeof(TaiWuUnrealSeaUITask).Name)
		{
			if (p2 != 1)
			{
				return "ButterflyClose";
			}
			return "ButterflyShow";
		}
		if (p1 == typeof(TaiWuXiShuaiMainUITask).Name)
		{
			if (p2 != 1)
			{
				return "XiShuaiClose";
			}
			return "XiShuaiShow";
		}
		return string.Empty;
	}
}
