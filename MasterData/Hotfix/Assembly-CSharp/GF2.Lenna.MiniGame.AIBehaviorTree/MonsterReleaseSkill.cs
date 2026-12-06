using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace GF2.Lenna.MiniGame.AIBehaviorTree;

[TaskCategory("MiniShootOnly")]
public class MonsterReleaseSkill : MiniAction
{
	public SharedInt id;

	public SharedFloat waitTime;

	private MonsterCommonBase monsterBase;

	public override TaskStatus OnUpdate()
	{
		if (monsterBase == null)
		{
			monsterBase = transform.GetComponent<MonsterCommonBase>();
		}
		monsterBase.EPMHCKALLEN(id.Value);
		monsterBase.rigidbody.velocity = UnityEngine.Vector2.zero;
		monsterBase.MOFCDCGICPF();
		waitTime.Value = (float)LKPKEOCIFAI.PAGAEFFEMDD.GetDataById(id.Value).CBJMBGJMGIC;
		return TaskStatus.Success;
	}

	public override void OnBehaviorComplete()
	{
		base.OnBehaviorComplete();
		monsterBase = null;
	}
}
