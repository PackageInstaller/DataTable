namespace StoryFlowSequencer
{
	public static class StoryFlowTransformUtility
	{
		public static Transform FindDirectChild(Transform parent, string childName)
		{
			int num = 1;
			int num2 = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = 0;
					goto IL_004d;
				case 6:
					if (num2 < ((Transform)(parent)).childCount)
					{
						num = 3;
						continue;
					}
					return null;
				case 3:
					transform = ((Transform)(parent)).GetChild((num2));
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					if (((UnityEngine.Object)(transform)).name == childName)
					{
						return transform;
					}
					break;
				case 0:
					if (!string.IsNullOrEmpty(childName))
					{
						num = 2;
						continue;
					}
					goto IL_00a7;
				default:
					if (!(UnityEngine.Object)(parent) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_00a7;
				case 4:
					{
						num2 += 1;
						goto IL_004d;
					}
					IL_004d:
					num = 6;
					continue;
					IL_00a7:
					return null;
				}
				num = 4;
			}
		}

		public static Transform FindChildRecursive(Transform root, string childName)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
				{
					Transform transform = ((Transform)(root)).Find((string)(childName));
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						return transform;
					}
					num = 2;
					break;
				}
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00c1;
				case 7:
					if (((UnityEngine.Object)(root)).name.Contains(childName))
					{
						return root;
					}
					return null;
				case 4:
					num = ((num2 < ((Transform)(root)).childCount) ? 3 : 7);
					break;
				case 5:
					if (!string.IsNullOrEmpty(childName))
					{
						num = 6;
						break;
					}
					goto IL_013d;
				case 3:
				{
					Transform transform2 = StoryFlowTransformUtility.FindChildRecursive((Transform)(((Transform)(root)).GetChild((num2))), (string)(childName));
					if (!(UnityEngine.Object)(transform2) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return transform2;
				}
				default:
					if (!(UnityEngine.Object)(root) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_013d;
				case 2:
					{
						num2 = 0;
						goto IL_00c1;
					}
					IL_013d:
					return null;
					IL_00c1:
					num = 4;
					break;
				}
			}
		}
	}
}
