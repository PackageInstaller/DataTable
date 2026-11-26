using System;
using Lens.Gameplay.Modules.Azur.CommonUnitState;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemStepStateInfo
{
	public int step;

	public bool isTransitionPerformStep;

	public string assetPath;

	public Transform contactPointTrans;

	public WorldItemLoadAssetType type;

	public WorldItemStepStateType stepStateType;

	public bool isLoad;
}
