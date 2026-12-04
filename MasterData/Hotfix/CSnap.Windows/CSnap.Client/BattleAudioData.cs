using UnityEngine;
using cfg.client;

namespace CSnap.Client;

public struct BattleAudioData
{
	public int audioCfgId;

	public float delayStartTimeStamp;

	public int priority;

	public BattleAudioData(AudioConfig audioCfg)
	{
		audioCfgId = audioCfg.Id;
		priority = audioCfg.Priority;
		delayStartTimeStamp = Time.realtimeSinceStartup;
		if (audioCfg.DelayPlayTime > 0)
		{
			delayStartTimeStamp += (float)audioCfg.DelayPlayTime / 1000f;
		}
	}
}
