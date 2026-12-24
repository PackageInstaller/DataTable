namespace StoryFlowSequencer
{
	public static class StoryFlowFaceDetailBackendProvider
	{
		public static Func<GameObject, IStoryFlowFaceDetailBackend> CreateBackendOverwrite { get; set; }

		public static IStoryFlowFaceDetailBackend CreateBackend(GameObject actor)
		{
						goto __obf_state_216_default;
			__obf_state_216_2:
				if (StoryFlowFaceDetailBackendProvider.CreateBackendOverwrite != null)
				{
					goto __obf_state_216_0;
				}
				goto IL_0022;
			__obf_state_216_default:
				if ((UnityEngine.Object)(actor) != (UnityEngine.Object)(null))
				{
					goto __obf_state_216_2;
				}
				goto IL_0022;
			__obf_state_216_0:
				{
					return StoryFlowFaceDetailBackendProvider.CreateBackendOverwrite(actor);
				}
			IL_0022:
				return null;


		}
	}
}
