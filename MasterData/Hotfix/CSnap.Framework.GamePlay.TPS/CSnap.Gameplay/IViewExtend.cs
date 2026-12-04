using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Gameplay;

public interface IViewExtend
{
	Transform GetTransformSocket(string socketName);

	GameObject GetByName(string name);

	GameObject GetLogicGameObject();

	bool IsMeshLoadComplete();

	HashSet<uint> GetEnemyEntitiesInFrustum();

	void SetEnemyEntitiesInFrustum(HashSet<uint> entities);

	void AddEnemyEntitiesInFrustum(uint entityId);
}
