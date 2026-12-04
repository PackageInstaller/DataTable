using CustomGamePlay;

namespace CSnap.Client;

public class LegState : FormState
{
	public LegState()
	{
		MonsterForm = MonsterForm.Leg;
	}

	public override void OnExcute(FormStateMgr mgr, EFireColliderHardness hardness, int bodyPartID)
	{
		LogicSocket.HandleDestroyedPart(hardness);
	}

	public new virtual void OnEnterState(bool init, EFireColliderHardness hardness)
	{
		base.OnEnterState(init, hardness);
		LogicSocket.SetAvatarHeight();
	}
}
