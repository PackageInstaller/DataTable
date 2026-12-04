using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using UnityEngine;

namespace CSnap.Client;

public class RunningKillLogicController
{
	private float? killWindowTime = 0f;

	private uint curWindowKillNum;

	private float currentWindowTime;

	private bool bInRunningKillState;

	public void Init()
	{
		killWindowTime = (float?)MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables()
			.TbGameConst.Get(35000)?.IntData * 0.001f;
		MonoSingleton<UIViewManager>.Instance.GetMessageService()?.AddListenerCB<FPlayerKillNumInfo>(9014u, OnPlayerKillNumChange);
	}

	public void OnUpdate()
	{
		if (bInRunningKillState)
		{
			currentWindowTime -= Time.deltaTime;
			if (killWindowTime.HasValue && currentWindowTime <= 0f)
			{
				NotifyKillWindow();
			}
		}
	}

	private void NotifyKillWindow()
	{
		if (curWindowKillNum == 0)
		{
			bInRunningKillState = false;
		}
		else if (killWindowTime.HasValue)
		{
			curWindowKillNum = 0u;
			currentWindowTime = killWindowTime.Value;
		}
	}

	public void Clear()
	{
		MonoSingleton<UIViewManager>.Instance.GetMessageService()?.RemoveListenerCB<FPlayerKillNumInfo>(9014u, OnPlayerKillNumChange);
	}

	private void OnPlayerKillNumChange(FPlayerKillNumInfo info)
	{
		bInRunningKillState = true;
		curWindowKillNum = info.streakKillValue;
	}
}
