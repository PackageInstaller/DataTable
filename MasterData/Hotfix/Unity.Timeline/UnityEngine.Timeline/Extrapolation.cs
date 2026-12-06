using System;

namespace UnityEngine.Timeline;

internal static class Extrapolation
{
	internal static readonly double kMinExtrapolationTime = TimeUtility.kTimeEpsilon * 1000.0;

	internal static void CalculateExtrapolationTimes(this TrackAsset asset)
	{
		TimelineClip[] clips = asset.clips;
		if (clips == null || clips.Length == 0 || !clips[0].SupportsExtrapolation())
		{
			return;
		}
		TimelineClip[] array = SortClipsByStartTime(clips);
		if (array.Length == 0)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			double num = double.PositiveInfinity;
			for (int j = 0; j < array.Length; j++)
			{
				if (i != j)
				{
					double num2 = array[j].start - array[i].end;
					if (num2 >= 0.0 - TimeUtility.kTimeEpsilon && num2 < num)
					{
						num = Math.Min(num, num2);
					}
					if (array[j].start <= array[i].end && array[j].end > array[i].end)
					{
						num = 0.0;
					}
				}
			}
			num = ((num <= kMinExtrapolationTime) ? 0.0 : num);
			array[i].SetPostExtrapolationTime(num);
		}
		array[0].SetPreExtrapolationTime(Math.Max(0.0, array[0].start));
		for (int k = 1; k < array.Length; k++)
		{
			double num3 = 0.0;
			int num4 = -1;
			for (int l = 0; l < k; l++)
			{
				if (array[l].end > array[k].start)
				{
					num4 = -1;
					num3 = 0.0;
					break;
				}
				double num5 = array[k].start - array[l].end;
				if (num4 == -1 || num5 < num3)
				{
					num3 = num5;
					num4 = l;
				}
			}
			if (num4 >= 0 && array[num4].postExtrapolationMode != TimelineClip.ClipExtrapolation.None)
			{
				num3 = 0.0;
			}
			num3 = ((num3 <= kMinExtrapolationTime) ? 0.0 : num3);
			array[k].SetPreExtrapolationTime(num3);
		}
	}

	private static TimelineClip[] SortClipsByStartTime(TimelineClip[] clips)
	{
		TimelineClip[] array = new TimelineClip[clips.Length];
		Array.Copy(clips, array, clips.Length);
		Array.Sort(array, (TimelineClip clip1, TimelineClip clip2) =>
		{
			//IL_0003: Invalid comparison between Unknown and I4
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ != checked((int)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_000b: Stack underflow*/+ /*Error near IL_000b: Stack underflow*/;
			/*Error near IL_000b: Read out of bounds.*/;
		});
		return array;
	}
}
