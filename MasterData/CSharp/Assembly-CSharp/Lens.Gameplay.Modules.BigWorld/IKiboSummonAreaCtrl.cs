using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IKiboSummonAreaCtrl
{
	void GetSelfForwardLinePosList(List<Vector3> posList);

	void GetEnemyForwardLinePosList(List<Vector3> posList);

	bool IsInBlockArea(Vector3 pos, float radius = 0f);

	void OnExitKiBoDuel();

	void ShowSelfArea();

	bool IsInSelfArea(Vector3 pos, float radius = 0f, bool isGlobalSummon = false);

	bool IsInEnemyArea(Vector3 pos, float radius = 0f);

	void SetOccupy(Vector3 occupiedCenter, List<Vector3> vertices, bool isSelfOccupy);

	bool IsInSummonArea(ECampType campType, Vector3 pos, float radius = 0f, bool isGlobalSummon = false);
}
