using BehaviorDesigner.Runtime.Tasks;

namespace GF2.Lenna.MiniGame.AIBehaviorTree;

[TaskCategory("MiniShootOnly")]
public class MonsterMove : MiniAction
{
	private MonsterCommonBase _monsterBase;

	public override void OnBehaviorRestart()
	{
	}

	public override TaskStatus OnUpdate()
	{
		if (_monsterBase == null)
		{
			_monsterBase = transform.GetComponent<MonsterCommonBase>();
		}
		_monsterBase?.FEEJPOONKEC();
		return TaskStatus.Success;
	}

	public override void OnBehaviorComplete()
	{
		base.OnBehaviorComplete();
		_monsterBase = null;
	}
}
