using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemPerformInfo
{
	[SerializeField]
	public MonoBehaviour ItemPlayer;

	public string StateName;

	public IItemPlayer GetItemPlayer()
	{
		return ItemPlayer as IItemPlayer;
	}
}
