namespace VGame.Mono.Graphics.EffectMaterialTemplate
{
	public class EffectMatTools
	{
		public static string assTexturePath = "Assets/Bundles/ScriptObjects/CharMatTextureConfig.asset";

		public static string featureConfigPath = "Assets/Bundles/ScriptObjects/CharMatFeatureConfig.asset";

		public static string GetRelativePath(Transform child, Transform root)
		{
			List<string> list = default;
			Transform transform = default;
						goto __obf_state_400_default;
			__obf_state_400_0:
				return string.Join("/", list.ToArray());
			__obf_state_400_3:
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_400_7;
				}
				goto IL_006f;
			__obf_state_400_1:
				list = new List<string>();
				transform = child;
				goto IL_00c5;
			__obf_state_400_5:
				if (!(UnityEngine.Object)(root) == (UnityEngine.Object)(null))
				{
					goto __obf_state_400_8;
				}
				goto IL_00f9;
			__obf_state_400_6:
				if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(root))
				{
					goto __obf_state_400_0;
				}
				return "";
			__obf_state_400_7:
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(root))
				{
					goto __obf_state_400_4;
				}
				goto IL_006f;
			__obf_state_400_default:
				if (!(UnityEngine.Object)(child) == (UnityEngine.Object)(null))
				{
					goto __obf_state_400_5;
				}
				goto IL_00f9;
			__obf_state_400_8:
				if ((UnityEngine.Object)(child) == (UnityEngine.Object)(root))
				{
					return "";
				}
				goto __obf_state_400_1;
			__obf_state_400_4:
				{
					list.Insert(0, ((UnityEngine.Object)(transform)).name);
					transform = ((Transform)(transform)).parent;
					goto IL_00c5;
				}
			IL_00f9:
				return "";
			IL_006f:
				goto __obf_state_400_6;
			IL_00c5:
				goto __obf_state_400_3;


		}
	}
}
