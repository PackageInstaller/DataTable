using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("设置PVP大小龙BOSS配置", 0)]
[Category("服务端/关卡/关卡Action")]
public class Flow_Action_SetLevelPVPBossData : Flow_Action_Base
{
	[Header("小龙事件名")]
	public string LittleEventName;

	[Header("小龙初始刷新时间(以回合开始为节点算)")]
	public float LittleBossRefreshTime;

	[Header("小龙重生间隔(以死亡为起点算，如果不希望复活则填-1)")]
	public float LittleBossRebornInterval = -1f;

	[Header("大龙事件名")]
	public string BigEventName;

	[Header("大龙初始刷新时间(以回合开始为节点算)")]
	public float BigBossRefreshTime;

	[Header("大龙重生间隔(以死亡为起点算，如果不希望复活则填-1)")]
	public readonly float BigBossRebornInterval = -1f;
}
