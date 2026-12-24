namespace VGame.Mono
{
	public static class PrefabSerializeUtils
	{
		private static Dictionary<string, SpriteAtlas> _spritePath2SpriteAtlasMap = new Dictionary<string, SpriteAtlas>();

		public static void InitSpriteAtlasMap()
		{
		}

		public static SpriteAtlas GetSpriteAtlas(Sprite sprite)
		{
			return null;
		}

		public static int GetNodeCount(GameObject obj)
		{
			int num = 2;
			Stack<Transform> stack = default;
			Transform transform = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					stack.Push(((Transform)(transform)).GetChild((num3)));
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00e8;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00f4;
				default:
					stack = new Stack<Transform>();
					stack.Push(((GameObject)(obj)).transform);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f4;
				case 5:
					transform = stack.Pop();
					num3 = 0;
					goto IL_00e8;
				case 1:
					num = ((num3 >= ((Transform)(transform)).childCount) ? 4 : 3);
					break;
				case 0:
					{
						if (stack.Count > 0)
						{
							num = 5;
							break;
						}
						return num2;
					}
					IL_00f4:
					num = 0;
					break;
					IL_00e8:
					num = 1;
					break;
				}
			}
		}

		public static bool NeedInstantiatedObjectCache(GameObject obj)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((PrefabSerializeUtils.GetNodeCount((GameObject)(obj)) < 100) ? 4 : 0);
					break;
				default:
					num = ((!(UnityEngine.Object)(obj) == (UnityEngine.Object)(null)) ? 3 : 1);
					break;
				case 0:
					return (byte)(1) != 0;
				}
			}
		}

		public static bool NeedInstantiatedObjectCache(UnityEngine.Component component)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 2:
					return PrefabSerializeUtils.NeedInstantiatedObjectCache((GameObject)(((UnityEngine.Component)(component)).gameObject));
				}
				num = ((!(UnityEngine.Object)(component) == (UnityEngine.Object)(null)) ? 2 : 0);
			}
		}
	}
}
