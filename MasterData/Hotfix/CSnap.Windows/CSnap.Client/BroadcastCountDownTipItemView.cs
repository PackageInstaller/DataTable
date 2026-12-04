using CSnap.Core;
using UnityEngine;

namespace CSnap.Client;

public class BroadcastCountDownTipItemView : BroadcastTipItemView
{
	private float _startTime;

	private float _endTime;

	private float _currentTime;

	public override void OnEnter(ModeBroadcastPanelController.TraceData traceData)
	{
		base.OnEnter(traceData);
		if (traceData != null && traceData.tbTipConfig != null)
		{
			MonoSingleton<UIViewManager>.Instance.GetWorld();
			_currentTime = (_startTime = (float)traceData.uiParam1 * 0.001f);
			_endTime = _startTime + (float)traceData.iParam1 * 0.001f;
			ulong strId = (ulong)traceData.tbTipConfig.Content.Value;
			if (text != null)
			{
				int totalSeconds = (int)Mathf.Max(0f, _endTime - _currentTime);
				text.SetText(strId, Util.SecondsToMMSS(totalSeconds));
			}
		}
	}

	public override void OnDuration(float deltaTime, ModeBroadcastPanelController.TraceData traceData)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (traceData == null || traceData.tbTipConfig == null)
		{
			return;
		}
		traceData.state = 1;
		if (text != null)
		{
			ulong strId = (ulong)traceData.tbTipConfig.Content.Value;
			float commandFrameTime = world.CommandFrameTime;
			if (commandFrameTime - _currentTime >= 1f)
			{
				_currentTime = commandFrameTime;
				int totalSeconds = (int)Mathf.Max(0f, _endTime - _currentTime);
				if (anim != null)
				{
					anim.Stop();
					anim.Play("Ani_BattleTargetLeftTimeTipsItem_In");
				}
				text.SetText(strId, Util.SecondsToMMSS(totalSeconds));
			}
		}
		if (world.CommandFrameTime >= _endTime)
		{
			traceData.state = 2;
		}
	}
}
