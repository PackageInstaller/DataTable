#define LOG_PUBLISH
using System.Collections.Generic;
using System.Text;
using CSnap.Core;

namespace CustomGamePlay;

public class AOEDataAnalysis
{
	public static AOEDataAnalysis _AoeDataAnalysis;

	public Dictionary<int, int> AoeCreateDic = new Dictionary<int, int>();

	public Dictionary<uint, int> AoeSourceBDIDDic = new Dictionary<uint, int>();

	public Dictionary<int, int> AreaDetailCheckCreateDic = new Dictionary<int, int>();

	public Dictionary<uint, int> AreaDetailCheckSourceBDIDDic = new Dictionary<uint, int>();

	private const float MAX_NUM_FRAME = 0.5f;

	private int _alarmCount;

	public int MaxOneFrameCount_AOE;

	public uint MaxCountFrame_AOE;

	public int CurFrameCount_AOE;

	public int MaxOneFrameCount_AreaDetailCheck;

	public uint MaxCountFrame_AreaDetailCheck;

	public int CurFrameCount_AreaDetailCheck;

	public void AddAoeAnalysis(World world, AOEFromParams spawnParams)
	{
		Dictionary<int, int> dictionary = ((spawnParams.CreateType == AOECreateType.Normal) ? AoeCreateDic : AreaDetailCheckCreateDic);
		Dictionary<uint, int> dictionary2 = ((spawnParams.CreateType == AOECreateType.Normal) ? AoeSourceBDIDDic : AreaDetailCheckSourceBDIDDic);
		if (spawnParams.CreateType == AOECreateType.Normal)
		{
			CurFrameCount_AOE++;
		}
		else
		{
			CurFrameCount_AreaDetailCheck++;
		}
		int aOEId = spawnParams.AOEId;
		if (dictionary.TryGetValue(aOEId, out var value))
		{
			dictionary[aOEId] = value + 1;
		}
		else
		{
			dictionary.Add(aOEId, 1);
		}
		uint bDSourceId = spawnParams.BDSource.BDSourceId;
		if (bDSourceId != 0)
		{
			if (dictionary2.TryGetValue(bDSourceId, out var value2))
			{
				dictionary2[bDSourceId] = value2 + 1;
			}
			else
			{
				dictionary2.Add(bDSourceId, 1);
			}
		}
	}

	public string GetAoeSummary()
	{
		if (AoeCreateDic == null || AoeCreateDic.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[AOE Create Summary]: ]:\n");
		stringBuilder.Append("| AOEId | CreateNum |\n");
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (var (num6, num7) in AoeCreateDic)
		{
			stringBuilder.Append($"| {num6} | {num7} |\n");
			if (num < num7)
			{
				num = num7;
				num2 = num6;
			}
			num3 += num7;
		}
		Log.Publish($"[AOE Create Summary] Total:{num3} MaxAOEId:{num2} maxTotal:{num} MaxOneFrameCount:{MaxOneFrameCount_AOE} MaxCountFrame:{MaxCountFrame_AOE}");
		return stringBuilder.ToString();
	}

	public string GetAoeSourceBDSummary()
	{
		if (AoeSourceBDIDDic == null || AoeSourceBDIDDic.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[AOE SourceBD Create Summary]:\n");
		stringBuilder.Append("| AOESourceBDId | CreateNum |\n");
		int num = 0;
		int num2 = 0;
		uint num3 = 0u;
		foreach (var (num6, num7) in AoeSourceBDIDDic)
		{
			stringBuilder.Append($"| {num6} | {num7} |\n");
			if (num < num7)
			{
				num = num7;
				num3 = num6;
			}
			num2 += num7;
		}
		Log.Publish($"[AOE Create Summary] Total:{num2} MaxAOESourceBDId:{num3} maxTotal:{num}");
		return stringBuilder.ToString();
	}

	public string GetAreaDetailCheckSummary()
	{
		if (AreaDetailCheckCreateDic == null || AreaDetailCheckCreateDic.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[AreaDetailCheck Create Summary]:\n");
		stringBuilder.Append("| AreaDetailCheckId | CreateNum |\n");
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (var (num6, num7) in AreaDetailCheckCreateDic)
		{
			stringBuilder.Append($"| {num6} | {num7} |\n");
			if (num < num7)
			{
				num = num7;
				num2 = num6;
			}
			num3 += num7;
		}
		Log.Publish($"[AreaDetailCheck Create Summary] Total:{num3} MaxAreaDetailCheckId:{num2} maxTotal:{num} MaxOneFrameCount:{MaxOneFrameCount_AreaDetailCheck} MaxCountFrame:{MaxCountFrame_AreaDetailCheck}");
		return stringBuilder.ToString();
	}

	public string GetAreaDetailCheckSourceBDSummary()
	{
		if (AreaDetailCheckSourceBDIDDic == null || AreaDetailCheckSourceBDIDDic.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[AreaDetailCheck SourceBD Create Summary]:\n");
		stringBuilder.Append("| AreaDetailCheckSourceBDId | CreateNum |\n");
		int num = 0;
		int num2 = 0;
		uint num3 = 0u;
		foreach (var (num6, num7) in AreaDetailCheckSourceBDIDDic)
		{
			stringBuilder.Append($"| {num6} | {num7} |\n");
			if (num < num7)
			{
				num = num7;
				num3 = num6;
			}
			num2 += num7;
		}
		Log.Publish($"[AreaDetailCheck Create Summary] Total:{num2} MaxAreaDetailCheckSourceBDId:{num3} maxTotal:{num}");
		return stringBuilder.ToString();
	}

	public void ResetFrameCount(World world)
	{
		if (CurFrameCount_AOE > MaxOneFrameCount_AOE)
		{
			MaxOneFrameCount_AOE = CurFrameCount_AOE;
			MaxCountFrame_AOE = world.CommandFrame;
		}
		CurFrameCount_AOE = 0;
		if (CurFrameCount_AreaDetailCheck > MaxOneFrameCount_AreaDetailCheck)
		{
			MaxOneFrameCount_AreaDetailCheck = CurFrameCount_AreaDetailCheck;
			MaxCountFrame_AreaDetailCheck = world.CommandFrame;
		}
		CurFrameCount_AreaDetailCheck = 0;
	}

	public void Clear()
	{
		_alarmCount = 0;
		AoeCreateDic.Clear();
		AoeSourceBDIDDic.Clear();
		AreaDetailCheckCreateDic.Clear();
		AreaDetailCheckSourceBDIDDic.Clear();
		MaxOneFrameCount_AOE = 0;
		MaxCountFrame_AOE = 0u;
		CurFrameCount_AOE = 0;
		MaxOneFrameCount_AreaDetailCheck = 0;
		MaxCountFrame_AreaDetailCheck = 0u;
		CurFrameCount_AreaDetailCheck = 0;
	}
}
