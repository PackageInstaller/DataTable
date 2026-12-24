namespace Slate
{
	internal static class StoryFlowLoopAreaPlaybackUtility
	{
		public static float ResolveForwardLoopAreaTime(Cutscene targetCutscene, float previousTime, float nextTime, out bool wrapped)
		{
			int num = 2;
			StoryFlowLoopAreaClip storyFlowLoopAreaClip2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					wrapped = (byte)(0) != 0;
					if (!(UnityEngine.Object)(targetCutscene) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_004f;
				case 0:
					if (!(nextTime <= previousTime))
					{
						num = 3;
						break;
					}
					goto IL_004f;
				case 1:
					if (((Cutscene)(targetCutscene)).directables != null)
					{
						num = 0;
						break;
					}
					goto IL_004f;
				case 3:
					{
						StoryFlowLoopAreaClip storyFlowLoopAreaClip = null;
						List<IDirectable>.Enumerator enumerator = ((Cutscene)(targetCutscene)).directables.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0112:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (((Slate.ActionClip)(storyFlowLoopAreaClip2)).isActive)
										{
											num = 4;
											continue;
										}
										break;
									case 1:
										if (!(((Slate.ActionClip)(storyFlowLoopAreaClip2)).endTime < ((Slate.ActionClip)(storyFlowLoopAreaClip)).endTime))
										{
											break;
										}
										goto IL_01c4;
									case 6:
										if (nextTime >= ((Slate.ActionClip)(storyFlowLoopAreaClip2)).endTime)
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										if (!(UnityEngine.Object)(storyFlowLoopAreaClip) == (UnityEngine.Object)(null))
										{
											num = 1;
											continue;
										}
										goto IL_01c4;
									default:
										storyFlowLoopAreaClip2 = enumerator.Current as StoryFlowLoopAreaClip;
										if ((object)storyFlowLoopAreaClip2 != null)
										{
											num = 2;
											continue;
										}
										break;
									case 4:
										if (((Slate.ActionClip)(storyFlowLoopAreaClip2)).loop)
										{
											num = 7;
											continue;
										}
										break;
									case 7:
										if (previousTime >= ((Slate.ActionClip)(storyFlowLoopAreaClip2)).startTime)
										{
											num = 5;
											continue;
										}
										break;
									case 5:
										if (previousTime < ((Slate.ActionClip)(storyFlowLoopAreaClip2)).endTime)
										{
											num = 6;
											continue;
										}
										break;
									case 3:
										{
											if (enumerator.MoveNext())
											{
												num = 8;
												continue;
											}
											goto end_IL_0097;
										}
										IL_01c4:
										storyFlowLoopAreaClip = storyFlowLoopAreaClip2;
										break;
									}
									goto IL_0112;
									continue;
									end_IL_0097:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if ((UnityEngine.Object)(storyFlowLoopAreaClip) == (UnityEngine.Object)(null))
								{
									return nextTime;
								}
								break;
							case 1:
							{
								wrapped = (byte)(1) != 0;
								float num2 = Mathf.Max((240918158), (((Slate.ActionClip)(storyFlowLoopAreaClip)).length));
								float num3 = Mathf.Max((1913848805), (nextTime - ((Slate.ActionClip)(storyFlowLoopAreaClip)).endTime)) % num2;
								return ExprUtility.Add((((Slate.ActionClip)(storyFlowLoopAreaClip)).startTime), (num3));
							}
							}
							num = 1;
						}
					}
					IL_004f:
					return nextTime;
				}
			}
		}
	}
}
