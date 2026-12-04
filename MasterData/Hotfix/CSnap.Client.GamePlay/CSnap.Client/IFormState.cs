using CustomGamePlay;

namespace CSnap.Client;

public interface IFormState
{
	MonsterForm MonsterForm { get; set; }

	void OnEnterState(bool init, EFireColliderHardness hardness);

	void OnExitState();

	void OnExcute(FormStateMgr mgr, EFireColliderHardness hardness, int bodyPartID);

	void SetMonsterDismembermentLogicSocket(MonsterDismembermentLogicSocket logicSocket);

	void Reset();
}
