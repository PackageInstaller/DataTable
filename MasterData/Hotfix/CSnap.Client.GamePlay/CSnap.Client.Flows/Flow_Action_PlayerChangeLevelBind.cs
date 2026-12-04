using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("修改玩家绑定关系", 0)]
[Category("关卡Action/关卡")]
public class Flow_Action_PlayerChangeLevelBind : Flow_Action_Base
{
	[Header("指定玩家编号，必须大于0")]
	public BBParameter<int> PlayerIndex = 1;

	[Header("包括机器人玩家")]
	public bool IncludeRobot;

	[Header("修改方式")]
	public Flow_InteractHealthChangeType ChangeType;

	[Header("LevelUnitBindInstance表ID")]
	public int BindInstanceId;

	[Header("绑定组ID")]
	public int GroupId;

	[Header("组内编号")]
	public int IndexInGroup;

	public override string name
	{
		get
		{
			if (PlayerIndex == null)
			{
				return "ERROR！！！必须指定玩家编号！！！";
			}
			if (ChangeType == Flow_InteractHealthChangeType.Add)
			{
				return $"编号为{PlayerIndex.value}的玩家【添加】绑定 \n BindInstanceId:{BindInstanceId} 组：{GroupId} 组内编号：{IndexInGroup}";
			}
			return $"编号为{PlayerIndex.value}的玩家【移除】绑定 \n BindInstanceId:{BindInstanceId} 组：{GroupId} 组内编号：{IndexInGroup}";
		}
	}
}
