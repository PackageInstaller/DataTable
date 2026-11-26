using System;
using System.Collections.Generic;

namespace Azur.Gameplay.WorldPlayable.TaskTrace;

[Serializable]
public struct TaskTraceInitData
{
	public float blackMaskFadeInTime;

	public float lostDistance;

	public float arriveDestDisThreshold;

	public float arriveDestDelayTime;

	public NpcAlertData npcAlertData;

	public string audioName_TraceStart;

	public bool forcePlayBgmOnReset;

	public string audioName_TraceFailed;

	public string audioName_TraceSuccess;

	public string audioName_AlertBegin;

	public string audioName_AlertEnd;

	public int startDialogue;

	public List<int> alertDialogueList;

	public int foundDialogue;

	public float weakAlertDialogueCD;

	public string traceStartMsgKey;

	public string traceFailedMsgKey;

	public float playableUpdateInterval;

	public Action initializedAct;

	public Action restartTraceAct;

	public Action tooFarDialogueBeginAct;

	public Action traceFinishAct;
}
