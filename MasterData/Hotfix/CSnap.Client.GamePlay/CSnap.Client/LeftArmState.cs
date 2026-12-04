using CustomGamePlay;

namespace CSnap.Client;

public class LeftArmState : FormState
{
	public LeftArmState()
	{
		MonsterForm = MonsterForm.LeftArm;
	}

	public override void OnExcute(FormStateMgr mgr, EFireColliderHardness hardness, int bodyPartID)
	{
		switch (hardness)
		{
		case EFireColliderHardness.LeftArm:
			mgr.TransitionState(MonsterForm.NoneArm, hardness);
			break;
		case EFireColliderHardness.LeftLeg:
		case EFireColliderHardness.RightLeg:
			mgr.TransitionState(MonsterForm.Leg, hardness);
			break;
		}
	}
}
