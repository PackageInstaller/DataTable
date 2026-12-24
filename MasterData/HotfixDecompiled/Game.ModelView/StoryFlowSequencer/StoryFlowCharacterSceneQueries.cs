namespace StoryFlowSequencer
{
	public static class StoryFlowCharacterSceneQueries
	{
		public delegate bool ActorBySlotIdResolver(int slotId, out GameObject actor);

		public static ActorBySlotIdResolver resolveActorBySlotId;

		public static Action<GameObject, StoryFlowTransformState> applyStaticHangingsPlacement;

		public static Func<Transform> resolveLookAtCameraTransform;

		internal static bool TryGetActorBySlotId(int slotId, out GameObject actor)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return resolveActorBySlotId(slotId, out actor);
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				actor = null;
				num = ((resolveActorBySlotId == null) ? 2 : 0);
			}
		}

		internal static void ApplyStaticHangingsPlacement(GameObject actor, StoryFlowTransformState placementState)
		{
			int num = 1;
			Action<GameObject, StoryFlowTransformState> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					action(actor, placementState);
					return;
				}
				Action<GameObject, StoryFlowTransformState> action2 = applyStaticHangingsPlacement;
				if (action2 == null)
				{
					action = action2;
					num = 2;
				}
				else
				{
					action = action2;
					num = 0;
				}
			}
		}

		internal static Transform GetLookAtCameraTransform()
		{
			int num = ((resolveLookAtCameraTransform != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return resolveLookAtCameraTransform();
				case 0:
					if (!(UnityEngine.Object)(Camera.main) != (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 2:
					return ((UnityEngine.Component)(Camera.main)).transform;
				}
				num = 2;
			}
		}
	}
}
