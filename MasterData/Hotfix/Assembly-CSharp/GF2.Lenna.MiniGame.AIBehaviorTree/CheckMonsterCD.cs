using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace GF2.Lenna.MiniGame.AIBehaviorTree;

[TaskCategory("MiniShootOnly")]
public class CheckMonsterCD : MiniConditional
{
	public SharedInt id;

	private MonsterCommonBase monsterBase;

	public override TaskStatus OnUpdate()
	{
		if (monsterBase == null)
		{
			monsterBase = transform.GetComponent<MonsterCommonBase>();
		}
		if (monsterBase != null && monsterBase.IIINLNLIGPC(id.Value))
		{
			return TaskStatus.Success;
		}
		return TaskStatus.Failure;
	}

	public override void OnBehaviorComplete()
	{
		base.OnBehaviorComplete();
		monsterBase = null;
	}
}
