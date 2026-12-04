using CustomGamePlay;

namespace CSnap.Client;

public class IdleState : FormState
{
	public IdleState()
	{
		MonsterForm = MonsterForm.Normal;
	}

	public new virtual void OnEnterState(bool init, EFireColliderHardness hardness)
	{
	}

	public override void OnExcute(FormStateMgr mgr, EFireColliderHardness hardness, int bodyPartID)
	{
		MonsterForm monsterForm = MonsterForm.None;
		switch (hardness)
		{
		case EFireColliderHardness.LeftArm:
			monsterForm = MonsterForm.RightArm;
			break;
		case EFireColliderHardness.RightArm:
			monsterForm = MonsterForm.LeftArm;
			break;
		case EFireColliderHardness.LeftLeg:
		case EFireColliderHardness.RightLeg:
			monsterForm = MonsterForm.Leg;
			break;
		}
		if (monsterForm != MonsterForm.None)
		{
			mgr.TransitionState(monsterForm, hardness);
		}
		else
		{
			LogicSocket.HandleDestroyedPart(hardness, noInstantEffect: false, bodyPartID);
		}
	}
}
