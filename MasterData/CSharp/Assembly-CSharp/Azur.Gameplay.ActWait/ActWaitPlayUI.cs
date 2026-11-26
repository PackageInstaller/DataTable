using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.ActWait;

public class ActWaitPlayUI : ActWaitBase
{
	private bool m_IsComplate;

	private float m_WaitTime = 10f;

	private float m_NowWaitTime;

	private bool m_IsDelay;

	private List<string> m_WaitList = new List<string>();

	private int index;

	private ActWaitUIData m_UIdata;

	public override void OnCreate()
	{
		for (int i = 0; i < ActWaitUINameManager.GetInstance().ActWaitNameList.Count; i++)
		{
			string text = ActWaitUINameManager.GetInstance().ActWaitNameList.get_Item(i);
			if (UIManager.IsPageShowed(text))
			{
				m_WaitList.Add(text);
			}
		}
		m_IsDelay = m_WaitList.Count <= 0;
		m_WaitTime = TDGameTable.QueryFloat(ConstType.TASK_END_WAIT_TIME, 10f);
		m_NeedShow = false;
		EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.StoryStart, OnStoryStart);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
		NetManager.RegisterGameNetStateEvent(EGameNetEvent.Recovery, OnRecovery);
	}

	public override void OnClear()
	{
	}

	public override void OnDestroy()
	{
		m_IsComplate = false;
		m_WaitTime = TDGameTable.QueryFloat(ConstType.TASK_END_WAIT_TIME, 10f);
		m_IsDelay = false;
		m_WaitList.Clear();
		NetManager.UnregisterGameNetStateEvent(EGameNetEvent.Recovery, OnRecovery);
		EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryStart, OnStoryStart);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
	}

	private void OnPageClosed(EUIStatus id, VarList args)
	{
		OnUITickCheck(Time.deltaTime);
	}

	public override void OnInit(ActWaitGroupData initData = null)
	{
		base.OnInit(initData);
		m_UIdata = m_GroupData as ActWaitUIData;
	}

	public override void OnRefresh(ActWaitGroupData refData = null)
	{
		base.OnRefresh(refData);
	}

	public override void OnUpdate(float deltaTime)
	{
		OnUITickCheck(deltaTime);
	}

	private void OnUITickCheck(float deltaTime)
	{
		bool flag = true;
		_ = string.Empty;
		for (int i = 0; i < ActWaitUINameManager.GetInstance().ActWaitNameList.Count; i++)
		{
			string pageName = ActWaitUINameManager.GetInstance().ActWaitNameList.get_Item(i);
			if (ActWaitHelper.CheckPageWaitOpen(pageName))
			{
				flag = false;
				break;
			}
			if (ActWaitHelper.GetUIIsHased(pageName) && !ActWaitHelper.GetUIIsClose(pageName))
			{
				flag = false;
				break;
			}
		}
		if (AzurWorld.fishingMgr.unitAdapter != null)
		{
			flag = false;
		}
		if ((m_IsDelay & flag) && m_WaitTime > 0f)
		{
			m_WaitTime -= deltaTime;
		}
		else if (!flag)
		{
			m_WaitTime = 0f;
			m_NeedShow = false;
			m_IsDelay = false;
		}
		else if (flag)
		{
			m_IsComplate = true;
			m_onCallBack?.Invoke();
		}
	}

	public override bool IsComplete()
	{
		return m_IsComplate;
	}

	private void OnStoryStart(EStoryEvent id, VarList args)
	{
		m_IsComplate = true;
		m_NeedShow = false;
	}

	private void OnRecovery(EGameNetEvent id, VarList args)
	{
		m_IsComplate = true;
	}
}
