using CustomGamePlay;

namespace CSnap.Client;

public class ExtraState : FormState
{
	public ExtraState()
	{
		MonsterForm = MonsterForm.Extra;
	}

	public override void OnEnterState(bool init, EFireColliderHardness hardness)
	{
	}

	public override void OnExcute(FormStateMgr mgr, EFireColliderHardness hardness, int bodyPartID)
	{
		switch (hardness)
		{
		case EFireColliderHardness.Extra:
			mgr.TransitionState(MonsterForm.Normal, hardness);
			break;
		case EFireColliderHardness.LeftArm:
			HandleDestroyedExtraBodyPart(mgr, hardness, MonsterForm.RightArm);
			break;
		case EFireColliderHardness.RightArm:
			HandleDestroyedExtraBodyPart(mgr, hardness, MonsterForm.LeftArm);
			break;
		case EFireColliderHardness.LeftLeg:
		case EFireColliderHardness.RightLeg:
			HandleDestroyedExtraBodyPart(mgr, hardness, MonsterForm.Leg);
			break;
		}
	}

	private void HandleDestroyedExtraBodyPart(FormStateMgr mgr, EFireColliderHardness hardness, MonsterForm form)
	{
		LogicSocket.HandleDestroyedExtraBodyPart();
		mgr.TransitionState(form, hardness);
	}
}
