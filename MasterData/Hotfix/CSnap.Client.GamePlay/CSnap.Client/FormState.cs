using CustomGamePlay;

namespace CSnap.Client;

public abstract class FormState : IFormState
{
	protected MonsterDismembermentLogicSocket LogicSocket;

	public MonsterForm MonsterForm { get; set; }

	public void SetMonsterDismembermentLogicSocket(MonsterDismembermentLogicSocket logicSocket)
	{
		LogicSocket = logicSocket;
	}

	public virtual void OnEnterState(bool init, EFireColliderHardness hardness)
	{
		if (!init)
		{
			SetMonsterForm(MonsterForm, hardness);
		}
	}

	public virtual void OnExitState()
	{
	}

	public virtual void OnExcute(FormStateMgr mgr, EFireColliderHardness hardness, int bodyPartID)
	{
	}

	public void SetMonsterForm(MonsterForm form, EFireColliderHardness hardness, int bodyPartID = 0)
	{
		LogicSocket.TransformFormState(form, hardness, bodyPartID);
	}

	public void Reset()
	{
		LogicSocket = null;
	}
}
