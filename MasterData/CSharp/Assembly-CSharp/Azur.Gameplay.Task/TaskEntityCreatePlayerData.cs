using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.VersionCheck;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;
using XLua;

namespace Azur.Gameplay.Task;

public class TaskEntityCreatePlayerData : TaskEntityBase
{
	private bool m_isNewPlayerFullReconnect;

	private bool m_Opened;

	private bool m_HasEnteredCreatePlayer;

	private bool m_WaitStoryMaskClose;

	public override void Creat()
	{
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, IsNetConnected);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClose);
		UIManager.RegisterEvent(EUIStatus.Showed, OnPageShowed);
		base.Creat();
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
	}

	public override void Update()
	{
		base.Update();
	}

	public override void Execute()
	{
		base.Execute();
		base.RegisterLinstener(TriggerOver);
		StepOver();
	}

	public void TriggerOver()
	{
		if (VersionCheckHelper.GetGamePackageVersionType() == EVersionType.LineReview)
		{
			AzurWorld.actWaitMgr.CloseTaskMaskTemp();
			string oneRandomName = TDRandomNameTable.GetOneRandomName();
			Dictionary<string, string> t = new Dictionary<string, string>();
			LuaTable table = LuaShitManager.GetTable("L_GameStore");
			table.DoAction("setUrlData", t);
			table.DoAction<string, int, Action, Action>("reqPlayerCustomData", oneRandomName, 2, () =>
			{
				AzurWorld.actWaitMgr.RestoreTaskMask();
				if (AzurWorld.Instance.CurWorldId < 0)
				{
					AzurWorld.proxyCenter.RequestTransfer(AzurWorld.proxyCenter.defaultSceneId);
				}
			}, () =>
			{
				MJLog.LogError("[TaskExec][Condition][CreatePlayerData] 审核包创角失败");
			});
		}
		else if (StoryRuntimeHelper.IsMaskShowing())
		{
			m_WaitStoryMaskClose = true;
			StoryRuntimeHelper.FadeOutMask();
		}
		else
		{
			OpenCreatePlayer();
		}
	}

	private void OpenCreatePlayer()
	{
		m_HasEnteredCreatePlayer = true;
		m_Opened = true;
		UIManager.Open("pageMOD");
	}

	private void OnPageShowed(EUIStatus id, VarList args)
	{
		if (args.GetString(0) == "pageMOD")
		{
			AzurWorld.actWaitMgr.CloseTaskMaskTemp();
		}
	}

	private void OnPageClose(EUIStatus id, VarList args)
	{
		string text = args.GetString(0);
		if (text == "pageStoryMask" && m_WaitStoryMaskClose)
		{
			m_WaitStoryMaskClose = false;
			OpenCreatePlayer();
		}
		else if (text == "pageMOD")
		{
			m_Opened = false;
			AzurWorld.actWaitMgr.RestoreTaskMask();
		}
	}

	public override bool IsComplate()
	{
		return base.IsComplate();
	}

	public override void Complate()
	{
		base.Complate();
	}

	public override void Delete()
	{
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClose);
		UIManager.UnregisterEvent(EUIStatus.Showed, OnPageShowed);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, IsNetConnected);
		base.Delete();
	}

	private void IsNetConnected(EGameConnectStatus id, VarList args)
	{
		if ((m_Opened || m_HasEnteredCreatePlayer) && AzurWorld.playerMgr.myPlayerData.baseInfoData.isNewPlayer)
		{
			m_isNewPlayerFullReconnect = true;
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		}
	}

	private void OnCutWorldComplete(EGameFlowEvent id, VarList args)
	{
		if (m_isNewPlayerFullReconnect)
		{
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
			m_isNewPlayerFullReconnect = false;
			base.RegisterLinstener(TriggerOver);
		}
	}
}
