using System.Collections.Generic;
using Model;
using ProtoObject;

namespace CSnap.Client;

public class TaskRewardItemData
{
	public static E_Battle_Room_Type s_gameMode;

	public List<KeyValuePair<int, int>> ListRewardKV = new List<KeyValuePair<int, int>>();

	public string HeadIcon;

	public int TargetFontSize;

	public int TaskDescription;

	public ACTIVITY_TASK_STATE State;

	public int TaskTarget;

	public bool NeedHighLight;
}
