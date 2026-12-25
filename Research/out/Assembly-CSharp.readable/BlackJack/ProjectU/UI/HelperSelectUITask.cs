using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class HelperSelectUITask : UITask
{
	private static string ParamKey_EnterType = "EnterType";

	private int m_enterType;

	private FriendHelperSelectUITask m_friendHelperSelectUITask;

	private BotGameAssistSelectUITask m_botGameAssistSelectUITask;

	protected override LayerDesc[] LayerDescArray => null;

	public event Action<CharInstanceInfo, string, int, string, bool> EventOnFriendHelperSelect;

	public event Action EventOnBotGameAssistSelect;

	public HelperSelectUITask(string p1)
		: base(typeof(HelperSelectUITask).Name)
	{
	}

	public static HelperSelectUITask StartUITask(int p1 = 0)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(HelperSelectUITask).Name);
		uIIntentCustom.SetParam(ParamKey_EnterType, p1);
		HelperSelectUITask obj = UIManager.Instance.StartUITask(uIIntentCustom) as HelperSelectUITask;
		if (obj == null)
		{
			Debug.LogError("start HelperSelectUITask failed.");
		}
		return obj;
	}

	public static void StopTask()
	{
		string name = typeof(HelperSelectUITask).Name;
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(name, p2: false);
		if (uITaskBase != null)
		{
			Debug.Log($"StopUITask task={name}");
			uITaskBase.Stop();
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		UnRegisterNetEvent();
		FriendHelperSelectUITask.StopTask();
		BotGameAssistSelectUITask.StopTask();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
	}

	protected override bool IsNeedLoadStaticRes()
	{
		return false;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			if (m_enterType == 1 && BotGameAssistUIUtil.IsFuncOpen())
			{
				StartBotGameAssistUITask();
			}
			else
			{
				StartFriendHelperUITask();
			}
		}
	}

	private void SwitchSubTask()
	{
		if (m_friendHelperSelectUITask != null && m_friendHelperSelectUITask.State == TaskState.Running)
		{
			if (BotGameAssistUIUtil.IsFuncOpen(p1: true))
			{
				m_friendHelperSelectUITask.Pause();
				StartBotGameAssistUITask();
			}
		}
		else if (m_botGameAssistSelectUITask != null && m_botGameAssistSelectUITask.State == TaskState.Running)
		{
			m_botGameAssistSelectUITask.Pause();
			StartFriendHelperUITask();
		}
		else
		{
			StartFriendHelperUITask();
		}
	}

	private void StartFriendHelperUITask()
	{
		m_friendHelperSelectUITask = FriendHelperSelectUITask.StartTask();
		m_friendHelperSelectUITask.EventOnFriendHelperSelect -= OnFriendHelperSelect;
		m_friendHelperSelectUITask.EventOnFriendHelperSelect += OnFriendHelperSelect;
		m_friendHelperSelectUITask.EventOnSwitchButtonClick -= SwitchSubTask;
		m_friendHelperSelectUITask.EventOnSwitchButtonClick += SwitchSubTask;
		m_friendHelperSelectUITask.EventOnClose -= OnSubTaskClose;
		m_friendHelperSelectUITask.EventOnClose += OnSubTaskClose;
	}

	private void StartBotGameAssistUITask()
	{
		if (!BotGameAssistUIUtil.IsFuncOpen())
		{
			StartFriendHelperUITask();
			return;
		}
		m_botGameAssistSelectUITask = BotGameAssistSelectUITask.StartUITask();
		m_botGameAssistSelectUITask.EventOnBotGameAssistSelect -= OnBotGameAssistSelect;
		m_botGameAssistSelectUITask.EventOnBotGameAssistSelect += OnBotGameAssistSelect;
		m_botGameAssistSelectUITask.EventOnSwitchButtonClick -= SwitchSubTask;
		m_botGameAssistSelectUITask.EventOnSwitchButtonClick += SwitchSubTask;
		m_botGameAssistSelectUITask.EventOnClose -= OnSubTaskClose;
		m_botGameAssistSelectUITask.EventOnClose += OnSubTaskClose;
	}

	private void OnFriendHelperSelect(CharInstanceInfo p1, string p2, int p3, string p4, bool p5)
	{
		if (EventOnFriendHelperSelect != null)
		{
			EventOnFriendHelperSelect(p1, p2, p3, p4, p5);
		}
	}

	private void OnBotGameAssistSelect()
	{
		if (EventOnBotGameAssistSelect != null)
		{
			EventOnBotGameAssistSelect();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_enterType = uIIntentCustom.GetStructParam<int>(ParamKey_EnterType);
		}
	}

	private void OnSubTaskClose()
	{
		if (m_friendHelperSelectUITask != null && m_friendHelperSelectUITask.State == TaskState.Running)
		{
			m_friendHelperSelectUITask.Pause();
		}
		if (m_botGameAssistSelectUITask != null && m_botGameAssistSelectUITask.State == TaskState.Running)
		{
			m_botGameAssistSelectUITask.Pause();
		}
		Pause();
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
