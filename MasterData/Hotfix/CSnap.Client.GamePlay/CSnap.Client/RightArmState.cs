using CustomGamePlay;

namespace CSnap.Client;

public class RightArmState : FormState
{
	public RightArmState()
	{
		MonsterForm = MonsterForm.RightArm;
	}

	public override void OnExcute(FormStateMgr mgr, EFireColliderHardness hardness, int bodyPartID)
	{
		switch (hardness)
		{
		case EFireColliderHardness.RightArm:
			mgr.TransitionState(MonsterForm.NoneArm, hardness);
			break;
		case EFireColliderHardness.LeftLeg:
		case EFireColliderHardness.RightLeg:
			mgr.TransitionState(MonsterForm.Leg, hardness);
			break;
		}
	}
}
