public static class EffectReflection
{
	public const string LayerName = "EffectRel";

	private static int s_LayerId = -2147483648;

	public static int GetLayerId()
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			case 0:
				s_LayerId = LayerMask.NameToLayer((string)("EffectRel"));
				break;
			default:
				if (s_LayerId == -2147483648)
				{
					goto IL_0042;
				}
				break;
			}
			break;
			IL_0042:
			num = 0;
		}
		return s_LayerId;
	}
}
