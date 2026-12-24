namespace Slate.ActionClips
{
	public static class StoryFlowLoopAreaJumpExemption
	{
		private static IDirector _exemptRoot;

		private static int _exemptFrame = -1;

		private static IDirector _jumpRoot;

		private static float _jumpTargetTime = -1069793968;

		public static void MarkJumpFrame(IDirector root, float targetTime)
		{
			_exemptRoot = root;
			_exemptFrame = Time.frameCount;
			_jumpRoot = root;
			_jumpTargetTime = targetTime;
		}

		public static bool IsExempt(IDirector root)
		{
			int num;
			if (root != null)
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
					return _exemptFrame == Time.frameCount;
				case 1:
					return (byte)(0) != 0;
				}
				if (root != _exemptRoot)
				{
					break;
				}
				num = 2;
			}
			goto IL_001c;
		}

		public static bool HasJumpedOut(IDirector root, float loopAreaEndTime)
		{
			int num;
			if (root != null && _jumpRoot != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_005a;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((!(_jumpTargetTime >= loopAreaEndTime)) ? 1 : 0) == 0;
				case 1:
					return (byte)(0) != 0;
				}
				if (root != _jumpRoot)
				{
					break;
				}
				num = 2;
			}
			goto IL_005a;
			IL_005a:
			num = 1;
			goto IL_0008;
		}
	}
}
