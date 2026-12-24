namespace StoryFlowSequencer
{
	public static class StoryFlowProceduralMouthBsWriterProvider
	{
		public static Func<GameObject, IStoryFlowProceduralMouthBsWriter> WriterFactoryOverwrite { get; set; }

		public static IStoryFlowProceduralMouthBsWriter TryCreateWriter(GameObject actor)
		{
			Func<GameObject, IStoryFlowProceduralMouthBsWriter> func = default;
						goto __obf_state_227_default;
			__obf_state_227_0:
				if ((UnityEngine.Object)(actor) != (UnityEngine.Object)(null))
				{
					goto __obf_state_227_1;
				}
				goto IL_001a;
			__obf_state_227_default:
				func = StoryFlowProceduralMouthBsWriterProvider.WriterFactoryOverwrite;
				if (func != null)
				{
					goto __obf_state_227_0;
				}
				goto IL_001a;
			__obf_state_227_1:
				{
					return func(actor);
				}
			IL_001a:
				return null;


		}
	}
}
