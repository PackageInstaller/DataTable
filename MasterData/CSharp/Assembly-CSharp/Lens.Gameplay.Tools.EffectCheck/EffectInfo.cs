using System;

namespace Lens.Gameplay.Tools.EffectCheck;

public class EffectInfo
{
	public long textureMemorySize = -1L;

	public long currentPixelDraw;

	public long maxPiexlDraw;

	public long currentActualPixelDraw;

	public long maxActualPiexlDraw;

	public long totalPixelDraw;

	public long actualPixelDraw;

	public double currentPixelRate;

	public double maxPixelRate;

	public int currentParticleCount;

	public int maxParticleCount;

	public int drawTimes;

	public int totalFrames;

	public double screenRatio;

	public double screenRatioAccum;

	public double screenRatioMax;

	public double screenFillRateAccum;

	public int currentDrawCall;

	public int maxDrawCall;

	public int currentTris;

	public int maxTris;

	public int currentSetPass;

	public int maxSetPass;

	public int graphicCount;

	public int canvasRendererCount;

	public int canvasCount;

	public int maskCount;

	public int rectMask2DCount;

	public bool overdrawValid;

	public string effectName = string.Empty;

	public bool isLoop;

	public double GetPixelDrawAverage()
	{
		if (drawTimes == 0)
		{
			return 0.0;
		}
		return Math.Round((float)totalPixelDraw * 1f / (float)drawTimes, 2);
	}

	public double GetPixelActualDrawAverage()
	{
		if (drawTimes == 0)
		{
			return 0.0;
		}
		return Math.Round((float)actualPixelDraw * 1f / (float)drawTimes, 2);
	}

	public double GetPixelRate()
	{
		if (totalPixelDraw == 0L)
		{
			return 0.0;
		}
		return Math.Round((float)actualPixelDraw / (float)totalPixelDraw, 2);
	}

	public void UpdateFramePixelRate()
	{
		if (currentPixelDraw == 0L)
		{
			currentPixelRate = 0.0;
		}
		else
		{
			currentPixelRate = Math.Round((double)currentActualPixelDraw / (double)currentPixelDraw, 2);
		}
		maxPixelRate = ((currentPixelRate > maxPixelRate) ? currentPixelRate : maxPixelRate);
	}

	public double GetAvgScreenRatio()
	{
		if (totalFrames == 0)
		{
			screenRatio = 0.0;
		}
		else
		{
			screenRatio = screenRatioAccum / (double)totalFrames;
		}
		return screenRatio;
	}

	public double GetAvgScreenFillRate()
	{
		if (totalFrames == 0)
		{
			return 0.0;
		}
		return screenFillRateAccum / (double)totalFrames;
	}
}
