using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public struct EnemyDetailParam(RectTransform _rect, int _enemyId) : IParameterData
{
	public RectTransform rectTransform = _rect;

	public int enemyId = _enemyId;
}
