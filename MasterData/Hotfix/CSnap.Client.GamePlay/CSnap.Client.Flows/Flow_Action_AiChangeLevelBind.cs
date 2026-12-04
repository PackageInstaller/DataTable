using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("修改怪物绑定关系", 0)]
[Category("关卡Action/关卡")]
public class Flow_Action_AiChangeLevelBind : Flow_Action_Base
{
	[Header("MonsterInstance表ID， -1为不指定")]
	public int MonsInstanceId = -1;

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
				return $"EventName【{TargetEventName}】InstanceId【{MonsInstanceId}】的怪物【添加】绑定 \n BindInstance:{BindInstanceId} 组：{GroupId} 组内编号：{IndexInGroup}";
			}
			return $"EventName【{TargetEventName}】InstanceId【{MonsInstanceId}】的怪物【移除】绑定 \n BindInstance:{BindInstanceId} 组：{GroupId} 组内编号：{IndexInGroup}";
		}
	}
}
