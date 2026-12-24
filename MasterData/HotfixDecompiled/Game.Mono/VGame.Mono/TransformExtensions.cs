namespace VGame.Mono
{
	public static class TransformExtensions
	{
		public static string ToCompactString(this Transform t)
		{
			return ZString.Format((string)("Pos:[{0}, {1}, {2}], Rot:[{3}, {4}, {5}]"), (((Transform)(t)).position.x), (((Transform)(t)).position.y), (((Transform)(t)).position.z), (((Transform)(t)).eulerAngles.x), (((Transform)(t)).eulerAngles.y), (((Transform)(t)).eulerAngles.z));
		}

		public static string GetHierarchyPath(this Transform self)
		{
			string text = default;
			Transform transform = default;
						goto __obf_state_101_default;
			__obf_state_101_3:
				text = ((UnityEngine.Object)(self)).name;
				transform = ((Transform)(self)).parent;
				goto IL_0028;
			__obf_state_101_0:
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_101_2;
				}
				return text;
			__obf_state_101_2:
				text = ((UnityEngine.Object)(transform)).name + "/" + text;
				transform = ((Transform)(transform)).parent;
				goto IL_0028;
			__obf_state_101_default:
				{
					if ((UnityEngine.Object)(self) == (UnityEngine.Object)(null))
					{
						return null;
					}
					goto __obf_state_101_3;
				}
			IL_0028:
				goto __obf_state_101_0;


		}
	}
}
