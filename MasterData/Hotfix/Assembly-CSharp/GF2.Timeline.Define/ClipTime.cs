using System;
using UnityEngine.Timeline;

namespace GF2.Timeline.Define;

[Serializable]
public struct ClipTime
{
	public double StartTime = -1.0;

	public double EndTime = -1.0;

	public double StartFrame = -1.0;

	public double EndFrame = -1.0;

	public void DMKDBNOALCD(double CONEILLICCH, double MKLGCENPBKL, double GAOCHIINDPA)
	{
		StartTime = CONEILLICCH;
		EndTime = CONEILLICCH + MKLGCENPBKL;
		StartFrame = ClientTimelineUtils.TimeToFrame(StartTime, GAOCHIINDPA);
		EndFrame = ClientTimelineUtils.TimeToFrame(EndTime, GAOCHIINDPA);
	}

	public ClipTime(int MCABHKJINNH = -1)
	{
	}

	public bool DDEIBPCGOLB(int MCABHKJINNH)
	{
		if ((double)MCABHKJINNH >= StartFrame)
		{
			return (double)MCABHKJINNH <= EndFrame;
		}
		return false;
	}
}
