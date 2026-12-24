namespace StoryFlowSys
{
	public static class StoryPoseBaseResolver
	{
		public delegate bool TryResolve(Transform target, out StoryPoseBase poseBase);

		public static TryResolve Resolver;

		public static bool TryGet(Transform target, out StoryPoseBase poseBase)
		{
			TryResolve resolver = default;
					goto __obf_state_5_default;
			__obf_state_5_3:
				return (byte)(0) != 0;
			__obf_state_5_1:
				if (!(UnityEngine.Object)(target) == (UnityEngine.Object)(null))
				{
					goto __obf_state_5_0;
				}
				goto IL_0042;
			__obf_state_5_default:
				poseBase = default;
				resolver = Resolver;
				if (resolver != null)
				{
					goto __obf_state_5_1;
				}
				goto IL_0042;
			__obf_state_5_0:
				{
					return resolver(target, out poseBase);
				}
			IL_0042:
				goto __obf_state_5_3;


		}
	}
}
