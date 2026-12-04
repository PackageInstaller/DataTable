using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class BattleTargetLeftTimeTipsPanelController : APanelController
{
	private MonoBattleTargetLeftTimeTipsPanelController monoData;

	private float _startTime;

	private float _endTime;

	private float _currentTime;

	protected override void OnOpen()
	{
		if (Data is BroadCastTraceData broadCastTraceData)
		{
			MonoSingleton<UIViewManager>.Instance.GetWorld();
			_currentTime = (_startTime = (float)broadCastTraceData.uiParam1 * 0.001f);
			_endTime = _startTime + (float)broadCastTraceData.iParam1 * 0.001f;
			ulong strId = (ulong)broadCastTraceData.tbTipConfig.Content.Value;
			int totalSeconds = (int)Mathf.Max(0f, _endTime - _currentTime);
			monoData.txtTime.SetText(strId, Util.SecondsToMMSS(totalSeconds));
			AddUpdate();
		}
	}

	protected override void OnClose()
	{
		RemoveUpdate();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnUpdate()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!(Data is BroadCastTraceData { tbTipConfig: not null } broadCastTraceData))
		{
			return;
		}
		broadCastTraceData.state = 1;
		ulong strId = (ulong)broadCastTraceData.tbTipConfig.Content.Value;
		float commandFrameTime = world.CommandFrameTime;
		if (commandFrameTime - _currentTime >= 1f)
		{
			_currentTime = commandFrameTime;
			int totalSeconds = (int)Mathf.Max(0f, _endTime - _currentTime);
			if (Anim != null)
			{
				Anim.Stop();
				Anim.Play("Ani_BattleTargetLeftTimeTipsItem_In");
			}
			monoData.txtTime.SetText(strId, Util.SecondsToMMSS(totalSeconds));
		}
		if (world.CommandFrameTime >= _endTime)
		{
			BattleTipsController.Instance.RemoveBattleTips(broadCastTraceData.tipsConfigId);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleTargetLeftTimeTipsPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
