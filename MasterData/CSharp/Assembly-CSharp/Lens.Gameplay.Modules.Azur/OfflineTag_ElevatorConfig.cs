using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[ExecuteInEditMode]
[RequireComponent(typeof(WorldItemElevatorBehavior), typeof(WorldItemController))]
public class OfflineTag_ElevatorConfig : MonoBehaviour, IOfflineTag
{
	[Serializable]
	public class ElevatorFloorConfig
	{
		public int floorIndex;

		public Transform rootTransform;

		public Action<ElevatorFloorConfig> OnElevatorFloorsChangedCallback;

		private void OnElevatorFloorsChanged()
		{
			OnElevatorFloorsChangedCallback?.Invoke(this);
		}
	}
}
