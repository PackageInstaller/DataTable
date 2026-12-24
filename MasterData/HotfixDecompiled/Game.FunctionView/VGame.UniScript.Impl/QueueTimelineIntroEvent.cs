namespace VGame.UniScript.Impl
{
	[Event(SceneType.Current)]
	public sealed class QueueTimelineIntroEvent : AEvent<Evt_TimelineStart>
	{
		protected override void Run(Scene scene, Evt_TimelineStart args)
		{
			switch (0)
			{
			default:
			{
				List<Game.Base.UniScript.TL.IDirectable>.Enumerator enumerator = ((Timeline)(args.Timeline)).directables.GetEnumerator();
				try
				{
					Game.Base.UniScript.TL.ActionTrack actionTrack = default;
					Clip_PlayVideo clip_PlayVideo = default;
					IBattleWorldOutput battleWorldOutput = default;
					BattleExecutionContext battleExecutionContext = default;
					while (true)
					{
						int num = 5;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (actionTrack.bConditionTrigger)
								{
									break;
								}
								goto IL_018c;
							default:
								clip_PlayVideo = enumerator.Current as Clip_PlayVideo;
								if (clip_PlayVideo != null)
								{
									num = 7;
									continue;
								}
								break;
							case 7:
								if (!(((Game.Base.UniScript.TL.ActionClip)(clip_PlayVideo)).startTime) != (FP.Zero))
								{
									num = 3;
									continue;
								}
								break;
							case 8:
								return;
							case 3:
							{
								Clip_PlayVideo clip_PlayVideo2 = clip_PlayVideo;
								TraceRt.ViewEnter((19797476));
								bool flag = ((Game.Base.UniScript.TL.ActionClip)(clip_PlayVideo2)).isActive;
								TraceRt.ViewExit();
								if (flag)
								{
									num = 10;
									continue;
								}
								break;
							}
							case 9:
								((IBattleWorldOutput)(battleWorldOutput)).BlockPresentation((IBattlePresentationBlock)(new TimelineIntroPlayback(clip_PlayVideo)));
								return;
							case 12:
							{
								BattleExecutionContext battleExecutionContext2 = ((Entity)(scene)).BattleContext();
								if (battleExecutionContext2 == null)
								{
									battleExecutionContext = battleExecutionContext2;
									num = 1;
								}
								else
								{
									battleExecutionContext = battleExecutionContext2;
									num = 0;
								}
								continue;
							}
							case 0:
							{
								IBattleWorldOutput battleWorldOutput2 = ((BattleExecutionContext)(battleExecutionContext)).World;
								if (battleWorldOutput2 == null)
								{
									battleWorldOutput = battleWorldOutput2;
									num = 8;
								}
								else
								{
									battleWorldOutput = battleWorldOutput2;
									num = 9;
								}
								continue;
							}
							case 10:
								if (!string.IsNullOrEmpty(clip_PlayVideo.VideoUrl))
								{
									num = 11;
									continue;
								}
								break;
							case 5:
								if (enumerator.MoveNext())
								{
									num = 4;
									continue;
								}
								return;
							case 1:
								return;
							case 11:
								actionTrack = ((Game.Base.UniScript.TL.ActionClip)(clip_PlayVideo)).parent as Game.Base.UniScript.TL.ActionTrack;
								if (actionTrack != null)
								{
									num = 6;
									continue;
								}
								goto IL_018c;
							case 6:
								{
									if (!actionTrack.bEvtTrigger)
									{
										num = 2;
										continue;
									}
									break;
								}
								IL_018c:
								num = 12;
								continue;
							}
							break;
						}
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
			}
			}
		}
	}
}
