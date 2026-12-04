using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("复合机关-修改子物体绑定关系", 0)]
[Category("关卡Action/复合机关")]
public class Flow_Action_OrganChangeChildBind : Flow_SelfAction_Base
{
	[Header("子物体编号")]
	public int ChildIndex;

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
			if (ChangeType == Flow_InteractHealthChangeType.Add)
			{
				return $"编号【{ChildIndex}】的子物体【添加】绑定 \n BindInstanceId:{BindInstanceId} 组：{GroupId} 组内编号：{IndexInGroup}";
			}
			return $"编号【{ChildIndex}】的子物体【移除】绑定 \n BindInstanceId:{BindInstanceId} 组：{GroupId} 组内编号：{IndexInGroup}";
		}
	}
}
