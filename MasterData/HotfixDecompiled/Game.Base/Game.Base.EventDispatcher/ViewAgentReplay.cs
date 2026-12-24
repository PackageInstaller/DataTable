namespace Game.Base.EventDispatcher
{
	public static class ViewAgentReplay
	{
		public readonly struct Scope(object prevAgent, int prevViewId) : IDisposable
		{
			private readonly object prevAgent = prevAgent;

			private readonly int prevViewId = prevViewId;

			public void Dispose()
			{
				agent = prevAgent;
				viewId = prevViewId;
			}
		}

		private static object agent;

		private static int viewId;

		internal static int CurrentViewId => viewId;

		public static int Capture(object owner)
		{
			int num = 2;
			IViewMirrorSource viewMirrorSource = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return ((IViewMirrorSource)(viewMirrorSource)).ViewId;
				}
				viewMirrorSource = owner as IViewMirrorSource;
				num = ((viewMirrorSource == null) ? 1 : 0);
			}
		}

		public static Scope Begin(object owner, int capturedViewId)
		{
			Scope result = new Scope(agent, viewId);
			agent = owner;
			viewId = capturedViewId;
			return result;
		}

		public static bool TryGet(object owner, out int capturedViewId)
		{
			int num;
			if (owner != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					capturedViewId = viewId;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					capturedViewId = ExprUtility.Multiply((-1691519837), (0));
					return (byte)(0) != 0;
				}
				if (owner != agent)
				{
					break;
				}
				num = 2;
			}
			goto IL_001c;
		}
	}
}
