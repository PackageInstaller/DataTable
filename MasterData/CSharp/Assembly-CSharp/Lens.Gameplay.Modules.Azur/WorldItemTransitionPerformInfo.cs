using System;
using Lens.Gameplay.Modules.Azur.CommonUnitState;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemTransitionPerformInfo
{
	public ECommonUnitStateType StateType;

	[SerializeField]
	public MonoBehaviour ItemPlayer;

	public string StateName;

	public IItemPlayer GetItemPlayer()
	{
		return ItemPlayer as IItemPlayer;
	}
}
