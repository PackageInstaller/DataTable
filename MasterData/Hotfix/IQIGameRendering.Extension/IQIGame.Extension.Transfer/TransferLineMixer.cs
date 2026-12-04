using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Timeline;

namespace IQIGame.Extension.Transfer;

internal class TransferLineMixer : IDisposable
{
	private DataTransferTrackBase trackAsset;

	private List<TransferMixValue> trackValues;

	private Material usingMaterial;

	private List<MaterialProps> usingMaterialProperties;

	public TransferMixKey TrackKey { get; private set; }

	public float LineDuration { get; private set; }

	private bool Active => trackValues.Count > 0;

	private TransferMixValue FirstValue => trackValues.get_Item(0);

	private TransferMixValue LastValue => trackValues.get_Item(trackValues.Count - 1);

	public TransferLineMixer(DataTransferTrackBase track, string trackName = null)
	{
		trackAsset = track;
		TrackKey = track.GetMixerKey();
	}

	public bool Equal(DataTransferTrackBase track)
	{
		if (trackAsset != null)
		{
			return trackAsset == track;
		}
		return false;
	}

	public void SetClips(IEnumerable<TimelineClip> clips)
	{
		trackValues = DataTransferUtility.GetClipTrackValues(clips, out var lastEnd);
		GetUsingMaterial();
		LineDuration = lastEnd;
	}

	private void GetUsingMaterial()
	{
		if (Active)
		{
			usingMaterial = FirstValue.usingMaterial;
			usingMaterialProperties = FirstValue.materialProperties?.ToList();
		}
	}

	private (TransferMixValue? left, TransferMixValue? right) GetMixInterval(float time)
	{
		TransferMixValue? transferMixValue = null;
		TransferMixValue? item = null;
		for (int i = 0; i < trackValues.Count; i++)
		{
			TransferMixValue value = trackValues.get_Item(i);
			if (time < value.start || time > value.end)
			{
				continue;
			}
			if (!transferMixValue.HasValue)
			{
				transferMixValue = value;
				continue;
			}
			if (value.start >= transferMixValue.Value.start)
			{
				item = value;
				break;
			}
			item = transferMixValue;
			transferMixValue = value;
			break;
		}
		return (left: transferMixValue, right: item);
	}

	public TransferMixValue? Evaluate(float time)
	{
		if (!Active)
		{
			return null;
		}
		if (time < FirstValue.start)
		{
			return null;
		}
		if (time > LastValue.end)
		{
			return LastValue;
		}
		TransferMixValue? result = null;
		(TransferMixValue?, TransferMixValue?) mixInterval = GetMixInterval(time);
		if (mixInterval.Item1.HasValue)
		{
			result = mixInterval.Item1.Value;
			if (mixInterval.Item2.HasValue)
			{
				float num = mixInterval.Item1.Value.end - mixInterval.Item2.Value.start;
				if (num != 0f)
				{
					float factor = (time - mixInterval.Item2.Value.start) / num;
					result = ((!(usingMaterial == null)) ? new TransferMixValue?(TransferMixValue.Lerp(mixInterval.Item1.Value, mixInterval.Item2.Value, usingMaterial, usingMaterialProperties, factor)) : new TransferMixValue?(TransferMixValue.Lerp(mixInterval.Item1.Value, mixInterval.Item2.Value, factor)));
				}
			}
		}
		return result;
	}

	public void Dispose()
	{
		trackValues.Clear();
		usingMaterial = null;
		usingMaterialProperties = null;
		TrackKey = default;
		trackAsset = null;
	}
}
