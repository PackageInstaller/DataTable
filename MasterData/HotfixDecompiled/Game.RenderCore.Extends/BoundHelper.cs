public static class BoundHelper
{
	private static readonly Vector3[] s_cachedPoints = new Vector3[8];

	public unsafe static Bounds BOUNDS(this List<Renderer> model)
	{
		Bounds result = default;
		BoundHelper.calculateBounds((List<Renderer>)(model), out *(Bounds*)((UIntPtr)(&result)));
		return result;
	}

	private unsafe static void calculateBounds(List<Renderer> models, out Bounds bounds)
	{
		int num = 3;
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 5:
				bounds = ((Renderer)(models[0])).bounds;
				num2 = 1;
				goto IL_0108;
			case 0:
				((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref bounds)))->Encapsulate((((Renderer)(models[num2])).bounds));
				goto IL_00bc;
			case 4:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0108;
			case 1:
				if (num2 < models.Count)
				{
					num = 2;
					continue;
				}
				return;
			case 2:
				if ((UnityEngine.Object)(models[num2]))
				{
					num = 0;
					continue;
				}
				goto IL_00bc;
			case 6:
				{
					if ((UnityEngine.Object)(models[0]))
					{
						num = 5;
						continue;
					}
					return;
				}
				IL_00bc:
				num = 4;
				continue;
				IL_0108:
				num = 1;
				continue;
			}
			bool flag = (byte)(0) != 0;
			bounds = default;
			if (models.Count > 0)
			{
				num = 6;
				continue;
			}
			return;
		}
	}
}
