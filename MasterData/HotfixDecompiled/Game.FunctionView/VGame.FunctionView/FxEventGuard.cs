namespace VGame.FunctionView
{
	internal static class FxEventGuard
	{
		public static bool IsStale(Scene scene, FxInfo fxInfo)
		{
			int num;
			if (scene != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0086;
			IL_0086:
			num = 4;
			goto IL_0008;
			IL_0008:
			Transform target = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					target = fxInfo.target;
					num = (((object)target == null) ? 0 : 1);
					continue;
				case 1:
					return (UnityEngine.Object)(target) == (UnityEngine.Object)(null);
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				if (!((Entity)(scene)).IsDisposed)
				{
					num = 3;
					continue;
				}
				break;
			}
			goto IL_0086;
		}
	}
}
