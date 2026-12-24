namespace Slate.ActionClips
{
	public static class StoryFlowActorIdentityResolver
	{
		private static readonly HashSet<int> LoggedFailureInstanceIds = new HashSet<int>();

		public static Func<Transform, StoryFlowActorPolymorphicIdentity> ResolveOverwrite { get; set; }

		public static StoryFlowActorPolymorphicIdentity Resolve(Transform clipTransform)
		{
			Func<Transform, StoryFlowActorPolymorphicIdentity> func = default;
			Exception ex2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					func = StoryFlowActorIdentityResolver.ResolveOverwrite;
					if (func != null)
					{
						num = 1;
						break;
					}
					goto IL_004f;
				case 1:
					if ((UnityEngine.Object)(clipTransform) == (UnityEngine.Object)(null))
					{
						goto IL_004f;
					}
					try
					{
						return 0 switch
						{
							_ => func(clipTransform), 
						};
					}
					catch (Exception ex)
					{
						num = 1;
												goto __obf_state_698_2;
						__obf_state_698_2:
							StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[PolymorphicConfig] 角色身份解析异常，已回落通用配置："), (string)(((UnityEngine.Object)(clipTransform)).name), (string)(" 异常="), (string)(ex2.Message))), (UnityEngine.Object)(clipTransform));
							goto IL_0109;
						__obf_state_698_default:
							ex2 = ex;
							if (((HashSet<int>)(LoggedFailureInstanceIds)).Add((((UnityEngine.Object)(clipTransform)).GetInstanceID())))
							{
								goto __obf_state_698_2;
							}
							goto IL_0109;
						__obf_state_698_0:
							{
								return default;
							}
						IL_0109:
							goto __obf_state_698_0;


					}
				case 0:
					{
						return default;
					}
					IL_004f:
					num = 0;
					break;
				}
			}
		}
	}
}
