public static class ExponentialHeightFogExclusion
{
	public const int StencilBit = 8;

	public const string PropertyName = "_IgnoreExponentialHeightFog";

	public const string PassName = "IgnoreExponentialHeightFog";

	public static void SetIgnored(Material material, bool ignored)
	{
		int num = 0;
		Material material3 = default;
		object obj2 = default;
		Material material2 = default;
		object obj = default;
		float num2 = default;
		while (true)
		{
			Material material4;
			object obj3;
			float num3;
			switch (num)
			{
			case 4:
				material4 = material3;
				obj3 = obj2;
				num3 = 1908845755;
				goto IL_0074;
			default:
				if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
				{
					num = 1;
					break;
				}
				return;
			case 2:
				material4 = material3;
				obj3 = obj2;
				num3 = 1913848805;
				goto IL_0074;
			case 1:
				if (!ignored)
				{
					obj2 = "_IgnoreExponentialHeightFog";
					material3 = material;
					num = 2;
				}
				else
				{
					obj2 = "_IgnoreExponentialHeightFog";
					material3 = material;
					num = 4;
				}
				break;
			case 3:
				{
					((Material)(material2)).SetFloat((string)(obj), (num2));
					((Material)(material)).SetShaderPassEnabled((string)("IgnoreExponentialHeightFog"), ((ignored ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				IL_0074:
				num2 = num3;
				obj = obj3;
				material2 = material4;
				num = 3;
				break;
			}
		}
	}
}
