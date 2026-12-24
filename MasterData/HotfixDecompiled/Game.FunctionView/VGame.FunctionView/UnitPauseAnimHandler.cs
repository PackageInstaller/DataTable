namespace VGame.FunctionView
{
	public static class UnitPauseAnimHandler
	{
		public static void ApplyPauseState(this GameObjectComponent goComp, bool pause)
		{
			int num;
			if (goComp != null)
			{
				num = 1;
				goto IL_000b;
			}
			object obj = null;
			goto IL_00ec;
			IL_000b:
			CharacterAnimator characterAnimator = default;
			ref AnimancerComponent.DisableAction reference2 = default;
			ref AnimancerComponent.DisableAction reference3 = default;
			int num3 = default;
			object obj2 = default;
			while (true)
			{
				ref AnimancerComponent.DisableAction reference;
				int num2;
				switch (num)
				{
				case 4:
				{
					ref AnimancerComponent.DisableAction reference4 = ref ((AnimancerComponent)(characterAnimator)).ActionOnDisable;
					if (!pause)
					{
						reference2 = ref reference4;
						num = 6;
					}
					else
					{
						reference2 = ref reference4;
						num = 3;
					}
					continue;
				}
				case 6:
					reference = ref reference2;
					num2 = 2;
					goto IL_0110;
				case 0:
					reference3 = (AnimancerComponent.DisableAction)num3;
					((GameObjectComponent)(goComp)).OnTransformApplied = (System.Action)(new System.Action(characterAnimator.SyncExternalTransform));
					return;
				case 2:
					characterAnimator = ((GameObject)(((GameObjectComponent)(goComp)).GameObject)).GetComponent<CharacterAnimator>();
					if ((UnityEngine.Object)(characterAnimator) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					return;
				case 5:
					if ((UnityEngine.Object)(obj2) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					continue;
				case 3:
					{
						reference = ref reference2;
						num2 = 1;
						goto IL_0110;
					}
					IL_0110:
					num3 = num2;
					reference3 = ref reference;
					num = 0;
					continue;
				}
				break;
			}
			obj = ((GameObjectComponent)(goComp)).GameObject;
			goto IL_00ec;
			IL_00ec:
			obj2 = obj;
			num = 5;
			goto IL_000b;
		}
	}
}
