namespace VGame.Mono
{
	public class TransformFindHelper
	{
		private static Stack<Transform> _stack = new Stack<Transform>(512);

		public static Transform FindDeepChild(GameObject target, string childName)
		{
			int num = 5;
			Transform transform = default;
			Stack<Transform> stack = default;
			int num2 = default;
			Transform result = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					transform = stack.Pop();
					num = ((!(((UnityEngine.Object)(transform)).name == childName)) ? 3 : 6);
					break;
				case 2:
					stack.Push(((Transform)(transform)).GetChild((num2)));
					num2 += 1;
					goto IL_007c;
				case 1:
					if (num2 < ((Transform)(transform)).childCount)
					{
						num = 2;
						break;
					}
					goto IL_003c;
				case 7:
					if (stack.Count > 0)
					{
						num = 0;
						break;
					}
					goto IL_0073;
				case 6:
					result = transform;
					goto IL_0073;
				default:
					stack = _stack;
					stack.Clear();
					stack.Push(((GameObject)(target)).transform);
					result = null;
					goto IL_003c;
				case 3:
					num2 = 0;
					goto IL_007c;
				case 4:
					{
						stack.Clear();
						return result;
					}
					IL_0073:
					num = 4;
					break;
					IL_007c:
					num = 1;
					break;
					IL_003c:
					num = 7;
					break;
				}
			}
		}

		public static T FindDeepChild<T>(GameObject _target, string _childName) where T : UnityEngine.Component
		{
			Transform transform = TransformFindHelper.FindDeepChild((GameObject)(_target), (string)(_childName));
			if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
			{
				return ((UnityEngine.Component)(transform)).gameObject.GetComponent<T>();
			}
			return null;
		}
	}
}
