using System;

namespace Azur.Gameplay.WorldPlayable.FleeseChase;

public struct FleeseChaseInitData
{
	public bool debugMode;

	public string npcTag;

	public string npcLilyTag;

	public string jumpTriggerTag;

	public string onLookPrePosTag;

	public string onLookPosTag;

	public string maleOnLookPosTag;

	public string floor2TriggerTag;

	public string meetLilyTriggerTag;

	public long onLookTimelineId;

	public long maleOnLookTimelineId;

	public Action OnStartPlay;

	public Action OnRestart;

	public Action OnSuccess;

	public Action OnFail;

	public float time;

	public string hintText;

	public string stopBGMEventName;
}
