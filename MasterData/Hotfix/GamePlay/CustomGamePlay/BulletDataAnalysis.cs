#define LOG_PUBLISH
using System.Collections.Generic;
using System.Text;
using CSnap.Core;

namespace CustomGamePlay;

public class BulletDataAnalysis
{
	public static BulletDataAnalysis _BulletDataAnalysis;

	public Dictionary<int, int> BulletCreateDic = new Dictionary<int, int>();

	public Dictionary<uint, int> BulletSourceBDIDDic = new Dictionary<uint, int>();

	private const float MAX_NUM_FRAME = 0.5f;

	private int _alarmCount;

	public int MaxOneFrameCount;

	public uint MaxCountFrame;

	public int CurFrameCount;

	public void AddBulletAnalysis(World world, BulletSpawnParameter spawnParams)
	{
		if (BulletCreateDic == null)
		{
			BulletCreateDic = new Dictionary<int, int>();
		}
		if (BulletSourceBDIDDic == null)
		{
			BulletSourceBDIDDic = new Dictionary<uint, int>();
		}
		CurFrameCount++;
		int bulletId = spawnParams.paramStruct.BulletId;
		if (BulletCreateDic.TryGetValue(bulletId, out var value))
		{
			BulletCreateDic[bulletId] = value + 1;
		}
		else
		{
			BulletCreateDic.Add(bulletId, 1);
		}
		uint bDSourceId = spawnParams.paramStruct.DynamicParam.BDSource.BDSourceId;
		if (bDSourceId != 0)
		{
			if (BulletSourceBDIDDic.TryGetValue(bDSourceId, out var value2))
			{
				BulletSourceBDIDDic[bDSourceId] = value2 + 1;
			}
			else
			{
				BulletSourceBDIDDic.Add(bDSourceId, 1);
			}
		}
	}

	public string GetBulletSummary()
	{
		if (BulletCreateDic == null || BulletCreateDic.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[Bullet Create Summary]: ]:\n");
		stringBuilder.Append("| BulletId | CreateNum |\n");
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (var (num6, num7) in BulletCreateDic)
		{
			stringBuilder.Append($"| {num6} | {num7} |\n");
			if (num < num7)
			{
				num = num7;
				num2 = num6;
			}
			num3 += num7;
		}
		Log.Publish($"[Bullet Create Summary] Total:{num3} MaxBulletId:{num2} maxTotal:{num} MaxOneFrameCount:{MaxOneFrameCount} MaxCountFrame:{MaxCountFrame}");
		return stringBuilder.ToString();
	}

	public string GetBulletSourceBDSummary()
	{
		if (BulletSourceBDIDDic == null || BulletSourceBDIDDic.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[Bullet SourceBD Create Summary]: ]:\n");
		stringBuilder.Append("| BulletSourceBDId | CreateNum |\n");
		int num = 0;
		int num2 = 0;
		uint num3 = 0u;
		foreach (var (num6, num7) in BulletSourceBDIDDic)
		{
			stringBuilder.Append($"| {num6} | {num7} |\n");
			if (num < num7)
			{
				num = num7;
				num3 = num6;
			}
			num2 += num7;
		}
		Log.Publish($"[Bullet Create Summary] Total:{num2} MaxBulletSourceBDId:{num3} maxTotal:{num}");
		return stringBuilder.ToString();
	}

	public void ResetFrameCount(World world)
	{
		if (CurFrameCount > MaxOneFrameCount)
		{
			MaxOneFrameCount = CurFrameCount;
			MaxCountFrame = world.CommandFrame;
		}
		CurFrameCount = 0;
	}

	public void Clear()
	{
		_alarmCount = 0;
		BulletCreateDic.Clear();
		BulletSourceBDIDDic.Clear();
		MaxOneFrameCount = 0;
		MaxCountFrame = 0u;
		CurFrameCount = 0;
	}
}
