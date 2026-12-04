using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("获取当前玩家数量", 0)]
[Category("关卡Action/关卡")]
public class Flow_Action_GetCurPlayerCount : Flow_Action_Base
{
	[Header("包括机器人玩家")]
	public bool IncludeRobot;

	[Header("保存到变量")]
	[BlackboardOnly]
	public BBParameter<int> TargetParam;

	public override string name
	{
		get
		{
			if (TargetParam == null)
			{
				return "ERROR!!! 没有设置目标变量！！！";
			}
			return $"将当前玩家数量保存至变量【{TargetParam.name}】 \n 包括机器人玩家：【{IncludeRobot}】";
		}
	}
}
