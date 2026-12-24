namespace Slate
{
	internal static class StoryFlowSlateIdentityUtility
	{
		public static int ResolveCutsceneScopeId(IDirector root)
		{
			int num = ((root != null) ? 3 : 0);
			UnityEngine.Object obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				default:
					return 0;
				case 3:
					obj = ((Slate.IDirector)(root)).context;
					num = ((UnityEngine.Object)(obj) != (UnityEngine.Object)(null) ? 2 : 1);
					break;
				case 2:
					return ((UnityEngine.Object)(obj)).GetInstanceID();
				}
			}
		}

		public static int ResolveProducerId(IDirectable directable)
		{
			int num = 0;
			UnityEngine.Object obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 1:
					return ((UnityEngine.Object)(obj)).GetInstanceID();
				}
				obj = directable as UnityEngine.Object;
				num = ((!(UnityEngine.Object)(obj) != (UnityEngine.Object)(null)) ? 2 : 1);
			}
		}

		public static StoryFlowFrameSourceId CreateFrameSourceId(IDirector root, IDirectable producer, int sourceIndex)
		{
			return new StoryFlowFrameSourceId(StoryFlowSlateIdentityUtility.ResolveCutsceneScopeId((Slate.IDirector)(root)), StoryFlowSlateIdentityUtility.ResolveProducerId((Slate.IDirectable)(producer)), sourceIndex);
		}

		public static StoryFlowClipIdentity CreateClipIdentity(IDirector root, IDirectable track, IDirectable clip)
		{
			return new StoryFlowClipIdentity(StoryFlowSlateIdentityUtility.ResolveCutsceneScopeId((Slate.IDirector)(root)), StoryFlowSlateIdentityUtility.ResolveProducerId((Slate.IDirectable)(track)), StoryFlowSlateIdentityUtility.ResolveProducerId((Slate.IDirectable)(clip)));
		}

		public static StoryFlowClipIdentity CreateUncoveredRegionClipIdentity(IDirector root, IDirectable track)
		{
			return new StoryFlowClipIdentity(StoryFlowSlateIdentityUtility.ResolveCutsceneScopeId((Slate.IDirector)(root)), StoryFlowSlateIdentityUtility.ResolveProducerId((Slate.IDirectable)(track)), 0);
		}
	}
}
