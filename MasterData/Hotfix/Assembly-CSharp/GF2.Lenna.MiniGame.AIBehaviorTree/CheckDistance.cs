using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace GF2.Lenna.MiniGame.AIBehaviorTree;

[TaskCategory("MiniShootOnly")]
public class CheckDistance : Conditional
{
	public SharedFloat distance;

	public SharedInt targetSkillId;

	private PJICBOBHMCJ skillData;

	public override TaskStatus OnUpdate()
	{
		if (skillData == null)
		{
			skillData = LKPKEOCIFAI.KFJCNBPKANN.GetDataById(targetSkillId.Value);
		}
		float num = (float)skillData.AAHAIKPCJNC;
		if (distance.Value <= num)
		{
			return TaskStatus.Success;
		}
		return TaskStatus.Failure;
	}

	public override void OnBehaviorComplete()
	{
		base.OnBehaviorComplete();
		skillData = null;
	}
}
