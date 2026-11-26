using System;
using System.Collections;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Azur.VersionCheck;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Login;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskEntityPackageDownloadComplete : TaskEntityBase
{
	private MouseControlToken m_downloadMouseRequest;

	private object m_oDownloadMouseOwner;

	public override void Creat()
	{
		base.Creat();
		GetContentData<TaskCondPackageDownloadCompleteData>();
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
	}

	public override void Execute()
	{
		base.Execute();
		CheckPackageDownload();
	}

	public override void Complate()
	{
		SendServerMsgCompelete();
		base.Complate();
	}

	public override void Delete()
	{
		ReleaseDownloadMouseControl();
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskObjectReadyRefresh, OnTaskObjectReadyRefresh);
		base.Delete();
	}

	private async void CheckPackageDownload()
	{
		try
		{
			if (await Singleton<ResCheckManager>.GetInstance().GetAllDownloadBytes() > 0)
			{
				CSUint32 data = ProtoFactory.Get<CSUint32>();
				NetManager.SendMessage(CSProtoIDType.CSProtoSetNewerFlag, data, null, isMask: false);
				UIManager.ShowOrHide("pageMainCity", showOrHide: false);
				InputManager.ForbidPlayerActions(forbid: true);
				m_oDownloadMouseOwner = new object();
				m_downloadMouseRequest = InputManager.SetCameraFollowMouse(isFollow: false, MouseControlSource.Gameplay, m_oDownloadMouseOwner);
				EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data?.SetPlayerMouseLock(isLock: false);
				CallBackHelper.RegisterOnce(CallBackHelper.Stage.DownLoadPackageComplete, OnPackageDownloaded);
				GameUpdatePatchManager.Instance.NeedFobidInput = true;
				if (!LoginMovieHelper.SetMovieLayer(15))
				{
					MJLog.LogError("[TaskExec][Condition][PackageDownloadComplete] Movie Layer SetFailed", ELogModule.Task);
				}
				if (UIManager.IsPageOpeningOrOpened("PageBlackMask"))
				{
					CoroutineManager.Start(WaitingPageMask());
				}
				else
				{
					GameUpdatePatchManager.Instance.OnOpenPackageDownload(hideBtnClose: true, restartPrologue: true, needPlayMovie: true);
				}
				AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskObjectReadyRefresh, OnTaskObjectReadyRefresh);
			}
			else
			{
				Complate();
				StepOver();
			}
		}
		catch (Exception exception)
		{
			ReleaseDownloadMouseControl();
			Debug.LogException(exception);
		}
	}

	private async void OnTaskObjectReadyRefresh(ETaskEvent id, VarList args)
	{
		try
		{
			if (await Singleton<ResCheckManager>.GetInstance().GetAllDownloadBytes() <= 0)
			{
				Complate();
				StepOver();
			}
		}
		catch (Exception)
		{
		}
	}

	private IEnumerator WaitingPageMask()
	{
		while (UIManager.GetPage("PageBlackMask").gameObject == null)
		{
			yield return null;
		}
		UIManager.GetPage("PageBlackMask").gameObject.GetComponent<Canvas>().sortingOrder = -100;
		GameUpdatePatchManager.Instance.OnOpenPackageDownload(hideBtnClose: true, restartPrologue: true, needPlayMovie: true);
		yield return null;
	}

	private void ReleaseDownloadMouseControl()
	{
		InputManager.ReleaseMouseControl(m_downloadMouseRequest);
		m_downloadMouseRequest = null;
		m_oDownloadMouseOwner = null;
	}

	public void OnPackageDownloaded()
	{
		MouseControlToken downloadMouseRequest = m_downloadMouseRequest;
		object oDownloadMouseOwner = m_oDownloadMouseOwner;
		m_downloadMouseRequest = null;
		m_oDownloadMouseOwner = null;
		try
		{
			Complate();
			StepOver();
			EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data?.SetPlayerMouseLock(isLock: true);
			InputManager.ForbidPlayerActions(forbid: false);
			InputManager.SetCameraFollowMouse(isFollow: true, MouseControlSource.Gameplay, oDownloadMouseOwner);
			InputManager.ForbidInput(fobid: false);
			GameUpdatePatchManager.Instance.NeedFobidInput = false;
			GameUpdatePatchManager.Instance.OnResetPackageDownload();
			if (!LoginMovieHelper.SetMovieLayer(5))
			{
				MJLog.LogError("[TaskExec][Condition][PackageDownloadComplete] Movie Layer SetFailed", ELogModule.Task);
			}
			LoginMovieHelper.StopLoginMovie();
			UIManager.ShowOrHide("pageMainCity", showOrHide: true);
		}
		finally
		{
			InputManager.ReleaseMouseControl(downloadMouseRequest);
		}
	}

	private void SendServerMsgCompelete()
	{
		TaskCondPackageDownloadCompleteData contentData = GetContentData<TaskCondPackageDownloadCompleteData>();
		m_taskStore.ReqDoTaskIndexStep(contentData.conditionId, -1, m_taskId, m_nodeId, index, OnTaskCompelete);
	}

	private void OnTaskCompelete(int errorcode, object msgdata)
	{
	}
}
