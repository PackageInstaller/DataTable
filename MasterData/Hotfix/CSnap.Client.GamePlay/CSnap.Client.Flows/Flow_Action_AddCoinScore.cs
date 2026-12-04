using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("添加金币积分(联机)", 0)]
[Category("关卡Action/关卡")]
public class Flow_Action_AddCoinScore : Flow_Action_Base
{
	[Header("队伍ID， -1为所有队伍都加")]
	public int TeamId = -1;

	[Header("金币积分数量")]
	public int Score = 1;

	[Header("强制指定系数， 大于0时生效")]
	public float ForceParam = -1f;
}
