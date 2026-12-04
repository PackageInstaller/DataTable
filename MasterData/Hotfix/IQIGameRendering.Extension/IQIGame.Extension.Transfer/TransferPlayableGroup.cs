using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Timeline;

namespace IQIGame.Extension.Transfer;

internal class TransferPlayableGroup
{
	public string groupKey;

	public List<TransferLineMixer> lines;

	private readonly List<bool> completedLines = new List<bool>();

	private List<TransferRecordedValue> origVallues;

	private float startTime;

	private float time;

	public float Duration { get; private set; }

	public TransferPlayableGroup(string group)
	{
		groupKey = group;
		lines = new List<TransferLineMixer>();
		origVallues = new List<TransferRecordedValue>();
		time = 0f;
	}

	public bool Equal(string g)
	{
		return groupKey.Equals(g);
	}

	public void SetTrackLine(DataTransferTrackBase track, IEnumerable<TimelineClip> clips)
	{
		if (!TrackExist(track, out var index))
		{
			lines.Add(null);
			completedLines.Add(item: false);
			index = lines.Count - 1;
		}
		string trackName = null;
		TransferLineMixer transferLineMixer = new TransferLineMixer(track, trackName);
		transferLineMixer.SetClips(clips);
		lines.set_Item(index, transferLineMixer);
		completedLines.set_Item(index, false);
		Duration = Mathf.Max(Duration, transferLineMixer.LineDuration);
	}

	private bool TrackExist(DataTransferTrackBase trackAsset, out int index)
	{
		index = -1;
		for (int i = 0; i < lines.Count; i++)
		{
			if (lines.get_Item(i).Equal(trackAsset))
			{
				index = i;
				return true;
			}
		}
		return false;
	}

	public void Prepare(ITransferBehavior behavior)
	{
		SetTime(0f);
	}

	public void Stop(ITransferBehavior behavior, bool restore)
	{
		SetTime(0f);
		if (restore)
		{
			Restore(behavior);
		}
	}

	public bool Run(float deltaTime, float unscaledTime, ITransferBehavior behavior)
	{
		time += deltaTime;
		EvaluateAll(Mathf.Min(time, Duration), behavior, deferComponentUpdates: true);
		if (time >= Duration)
		{
			Stop(behavior, restore: false);
			return true;
		}
		return false;
	}

	public void SetTime(float t)
	{
		time = t;
		for (int i = 0; i < completedLines.Count; i++)
		{
			completedLines.set_Item(i, false);
		}
	}

	private void EvaluateAll(float time, ITransferBehavior behavior, bool deferComponentUpdates)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			if (!completedLines.get_Item(i))
			{
				TransferLineMixer transferLineMixer = lines.get_Item(i);
				EvaluateLine(transferLineMixer, Mathf.Min(time, transferLineMixer.LineDuration), behavior, deferComponentUpdates);
				completedLines.set_Item(i, time >= transferLineMixer.LineDuration);
			}
		}
	}

	private bool EvaluateLine(TransferLineMixer line, float time, ITransferBehavior behavior, bool deferComponentUpdates = false)
	{
		if (time > line.LineDuration)
		{
			return false;
		}
		if (!behavior.HasProperty(line.TrackKey))
		{
			return false;
		}
		TransferMixValue? transferMixValue = line.Evaluate(time);
		if (transferMixValue.HasValue)
		{
			if (deferComponentUpdates && behavior is DataTransferHandle dataTransferHandle)
			{
				dataTransferHandle.SetProperty(line.TrackKey, transferMixValue.Value, deferComponentUpdates: true);
			}
			else
			{
				behavior.SetProperty(line.TrackKey, transferMixValue.Value);
			}
		}
		return transferMixValue.HasValue;
	}

	public void Record(ITransferBehavior behavior)
	{
		origVallues.Clear();
		for (int i = 0; i < lines.Count; i++)
		{
			TransferRecordedValue item = behavior.RecordProperty(lines.get_Item(i).TrackKey);
			origVallues.Add(item);
		}
	}

	public void Restore(ITransferBehavior behavior)
	{
		for (int i = 0; i < origVallues.Count; i++)
		{
			TransferLineMixer transferLineMixer = lines.get_Item(i);
			if (behavior.HasProperty(transferLineMixer.TrackKey))
			{
				behavior.RestoreProperty(transferLineMixer.TrackKey, origVallues.get_Item(i));
			}
		}
	}

	public void Dispose(ITransferBehavior behavior)
	{
		Stop(behavior, restore: true);
		for (int i = 0; i < lines.Count; i++)
		{
			lines.get_Item(i).Dispose();
		}
	}
}
