using CustomGamePlay;

namespace CSnap.Client;

public class NoneArmState : FormState
{
	public NoneArmState()
	{
		MonsterForm = MonsterForm.NoneArm;
	}

	public override void OnEnterState(bool init, EFireColliderHardness hardness)
	{
		if (!init)
		{
			SetMonsterForm(MonsterForm, hardness);
			return;
		}
		LogicSocket.HandleDestroyedPart(EFireColliderHardness.LeftArm, noInstantEffect: true);
		LogicSocket.HandleDestroyedPart(EFireColliderHardness.RightArm, noInstantEffect: true);
	}

	public override void OnExcute(FormStateMgr mgr, EFireColliderHardness hardness, int bodyPartID)
	{
		if (hardness == EFireColliderHardness.LeftLeg || hardness == EFireColliderHardness.RightLeg)
		{
			mgr.TransitionState(MonsterForm.Leg, hardness);
		}
	}
}
