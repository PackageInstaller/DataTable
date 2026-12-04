using System.Collections.Generic;
using IQIGame.Rendering;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Extension.Transfer;

public class DataTransferMixBehavior : PlayableBehaviour
{
	private TransferLineMixer runtimeMixer;

	private DataTransferHandle runtimeBehavior;

	private TransferRecordedValue runtimeRecordedValue;

	private bool runtimeRecorded;

	public void OnRuntimeCreated(DataTransferTrackBase track, GameObject target, IEnumerable<TimelineClip> clips)
	{
		if (!(target == null))
		{
			runtimeMixer = new TransferLineMixer(track);
			runtimeMixer.SetClips(clips);
			runtimeBehavior = new DataTransferHandle(GameRender.ToneShaderTitle, target);
		}
	}

	private void EvaluateRuntime(float time, bool deferComponentUpdates)
	{
		if (runtimeMixer == null || runtimeBehavior == null)
		{
			return;
		}
		TransferMixKey trackKey = runtimeMixer.TrackKey;
		if (runtimeBehavior.HasProperty(trackKey))
		{
			if (!runtimeRecorded)
			{
				runtimeRecordedValue = runtimeBehavior.RecordProperty(trackKey);
				runtimeRecorded = true;
			}
			TransferMixValue? transferMixValue = runtimeMixer.Evaluate(time);
			if (transferMixValue.HasValue)
			{
				runtimeBehavior.SetProperty(trackKey, transferMixValue.Value, deferComponentUpdates);
			}
		}
	}

	private void RestoreRuntime()
	{
		if (runtimeRecorded && runtimeMixer != null && runtimeBehavior != null)
		{
			TransferMixKey trackKey = runtimeMixer.TrackKey;
			if (runtimeBehavior.HasProperty(trackKey))
			{
				runtimeBehavior.RestoreProperty(trackKey, runtimeRecordedValue);
			}
			runtimeRecorded = false;
		}
	}

	private void DisposeRuntime()
	{
		RestoreRuntime();
		runtimeMixer?.Dispose();
		runtimeBehavior?.Dispose();
		runtimeMixer = null;
		runtimeBehavior = null;
		runtimeRecordedValue = default;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		EvaluateRuntime((float)playable.GetTime(), info.evaluationType == FrameData.EvaluationType.Playback);
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		RestoreRuntime();
	}

	public override void OnGraphStop(Playable playable)
	{
		RestoreRuntime();
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		DisposeRuntime();
	}
}
