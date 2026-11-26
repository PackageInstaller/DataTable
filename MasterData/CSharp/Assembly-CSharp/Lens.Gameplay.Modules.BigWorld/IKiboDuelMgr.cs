using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IKiboDuelMgr
{
	bool IsInKiBoDuel();

	KiboDuelSceneData GetMapData();

	bool IsPosValid();

	void SetCurrentLevelBuff(List<int> buffList);

	void EndKiboDuel(bool isSelf);

	void RestartDuel();

	bool IsInSelfSummonArea(Vector3 pos, float colliderParm, bool isGlobal);

	ETransmitType GetTransmitType(EKiboDuelOpType opType);

	bool IsInSummonArea(ECampType campType, Vector3 pos, float colliderParm = 0f, bool isGlobal = false);

	bool HasSimpleTerrain();

	bool GetSimpleTerrainHeight(Vector3 pos, out float height);
}
