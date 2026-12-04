#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CSnap.Core;

namespace CustomGamePlay;

public class PassiveDataAnalysis
{
	public const int MaxTriggerTimes = 250;

	public const int MaxTriggerOnePassive = 90;

	public int OneFrameTriggerTimes = 100;

	public int OneFrameTriggerMaxTimes = 100;

	public uint curFrameCache;

	private Dictionary<int, int> PassiveIDOneFrameCreateTypeDic;

	private Dictionary<int, PassiveTriggerRecord> PassiveIDTriggerDict = new Dictionary<int, PassiveTriggerRecord>();

	public static int[] WhiteList = new int[3] { 90302001, 90302002, 90302003 };

	private string PassiveOneFrameCreateTypeDicToString()
	{
		if (PassiveIDOneFrameCreateTypeDic == null || PassiveIDOneFrameCreateTypeDic.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder("[PassiveIDOneFrameCreateTypeDic]:");
		foreach (KeyValuePair<int, int> item in PassiveIDOneFrameCreateTypeDic)
		{
			int key = item.Key;
			int value = item.Value;
			stringBuilder.Append($"[{key}:{value}] |");
		}
		return stringBuilder.ToString();
	}

	public string OneFrameToString()
	{
		return $"[PassiveDataAnalysis]: OneFrame trigger {OneFrameTriggerMaxTimes} at:{curFrameCache}  -|- PassiveCreate: -|- {PassiveOneFrameCreateTypeDicToString()}";
	}

	public void PassiveOneFrameCreate2Analysis(World world, PassiveFromParams fromParams)
	{
		if (PassiveIDOneFrameCreateTypeDic == null)
		{
			PassiveIDOneFrameCreateTypeDic = new Dictionary<int, int>();
		}
		if (curFrameCache != world.CommandFrame && PassiveIDOneFrameCreateTypeDic.Count > 0)
		{
			PassiveIDOneFrameCreateTypeDic.Clear();
			curFrameCache = world.CommandFrame;
		}
		if (!PassiveIDOneFrameCreateTypeDic.ContainsKey(fromParams.PassiveID))
		{
			PassiveIDOneFrameCreateTypeDic.Add(fromParams.PassiveID, 0);
		}
		PassiveIDOneFrameCreateTypeDic[fromParams.PassiveID]++;
	}

	public void Clear()
	{
		curFrameCache = 0u;
		OneFrameTriggerTimes = 0;
		OneFrameTriggerMaxTimes = 0;
		PassiveIDOneFrameCreateTypeDic?.Clear();
	}

	public void ResetCurFrameTriggerTimes()
	{
		foreach (KeyValuePair<int, PassiveTriggerRecord> item in PassiveIDTriggerDict)
		{
			item.Deconstruct(out var _, out var value);
			value.CurFrameTriggerNum = 0;
		}
	}

	public void PassiveTriggerAnalyze(World world, int passiveID)
	{
		if (!PassiveIDTriggerDict.TryGetValue(passiveID, out PassiveTriggerRecord value))
		{
			value = CommonObjectPool.Instance().GetOneObject<PassiveTriggerRecord>();
			PassiveIDTriggerDict.Add(passiveID, value);
		}
		value.CurFrameTriggerNum++;
		value.TotalTriggerNum++;
		if (value.CurFrameTriggerNum > value.MaxTriggerNumOneFrame)
		{
			value.MaxTriggerNumOneFrame = value.CurFrameTriggerNum;
			value.MaxTriggerFrame = world.CommandFrame;
		}
		if (!Enumerable.Contains(WhiteList, passiveID) && value.CurFrameTriggerNum > 90 && !NetUtils.IsNetCongested(world))
		{
			Log.Error($"[Passive][exception][One Passive Trigger]:Passive {passiveID} Trigger Times Over {90} Per Frame, Please Check whether has Logic Loop!!!!!!!!!!!");
		}
	}

	public string GetPassiveTriggerSummary()
	{
		if (PassiveIDTriggerDict == null || PassiveIDTriggerDict.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[Passive trigger Summary]: ]:\n");
		stringBuilder.Append("| PassiveID | MaxTriggerNumOneFrame | MaxTriggerFrame | TotalTriggerNum |\n");
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		foreach (var (num6, passiveTriggerRecord2) in PassiveIDTriggerDict)
		{
			stringBuilder.Append($"| {num6} | {passiveTriggerRecord2.MaxTriggerNumOneFrame} | {passiveTriggerRecord2.MaxTriggerFrame} | {passiveTriggerRecord2.TotalTriggerNum} |\n");
			if (num < passiveTriggerRecord2.TotalTriggerNum)
			{
				num = passiveTriggerRecord2.TotalTriggerNum;
				num2 = num6;
			}
			if (num3 < passiveTriggerRecord2.MaxTriggerNumOneFrame)
			{
				num3 = passiveTriggerRecord2.MaxTriggerNumOneFrame;
				num4 = num6;
			}
		}
		Log.Publish($"[Passive trigger Summary] MaxOneFrame:{OneFrameTriggerMaxTimes} maxTotal:{num} maxPassiveId:{num2}, maxOneFrame:{num3} maxOneFramePassiveId:{num4}");
		return stringBuilder.ToString();
	}
}
