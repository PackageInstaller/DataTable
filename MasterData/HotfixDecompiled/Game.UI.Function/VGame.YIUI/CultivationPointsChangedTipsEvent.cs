namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class CultivationPointsChangedTipsEvent : AEvent<Evt_CultivationPointsChanged>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public int value;
		}

		protected unsafe override void Run(Scene scene, Evt_CultivationPointsChanged evt)
		{
			<>c__DisplayClass0_0 CS$<>8__locals6 = default;
						goto __obf_state_124_default;
			__obf_state_124_0:
				TipsAction6();
				return;
			__obf_state_124_default:
				CS$<>8__locals6 = new <>c__DisplayClass0_0();
				if (((CultivationPointsChangedTipsEvent)(this)).ShouldIgnoreTips((Scene)(scene), (((Evt_CultivationPointsChanged*)((nint)(&evt)))->CmdID)))
				{
					return;
				}
				goto __obf_state_124_1;
			__obf_state_124_1:
				CS$<>8__locals6.value = ((Evt_CultivationPointsChanged*)((nint)(&evt)))->ChangeInfo.NextPoints - ((Evt_CultivationPointsChanged*)((nint)(&evt)))->ChangeInfo.PrevPoints;
				if (CS$<>8__locals6.value == 0)
				{
					return;
				}
				goto __obf_state_124_3;
			__obf_state_124_3:
				if (!CultivationTipsHelper.TryStashStageTips((Scene)(scene), (System.Action)(new System.Action(TipsAction)), (((Evt_CultivationPointsChanged*)((nint)(&evt)))->CmdID)))
				{
					goto __obf_state_124_0;
				}
				return;


		}

		private unsafe bool ShouldIgnoreTips(Scene scene, int cmdID)
		{
			int num = 12;
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
			HashSet<IStoryTipsData> hashSet = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(91))
					{
						num = 15;
						continue;
					}
					goto IL_01e9;
				case 3:
					eScheduleStageType = ((CultivationComponent)(((Entity)(scene)).CultivationComp())).GetSwitchingTargetStage();
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)ExprUtility.Xor((597055633), (597055631)))
					{
						num = 7;
						continue;
					}
					goto IL_01e9;
				default:
					if (cmdID != 51388421)
					{
						num = 13;
						continue;
					}
					goto IL_022d;
				case 4:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(97))
					{
						num = 10;
						continue;
					}
					goto IL_01e9;
				case 7:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)ExprUtility.Add((-883016648), (883016679)))
					{
						num = 11;
						continue;
					}
					goto IL_01e9;
				case 14:
					Log.LogInfo((string)("[Cultivation] 协议 {0} 不需要弹出积分提示"), (cmdID));
					return (byte)(1) != 0;
				case 5:
					Log.LogInfo((string)("[Cultivation] 切换至阶段 {0} 不需要弹出积分提示"), (cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					hashSet = ((CultivationCacheComponent)(((CultivationComponent)(((Entity)(scene)).CultivationComp())).CacheComp())).GetNotifiedStoryTips();
					if (hashSet != null)
					{
						num = 16;
						continue;
					}
					break;
				case 13:
					if (cmdID != 51388545)
					{
						num = 0;
						continue;
					}
					goto IL_022d;
				case 2:
					if (cmdID == 51388513)
					{
						num = 8;
						continue;
					}
					break;
				case 15:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(120))
					{
						num = 4;
						continue;
					}
					goto IL_01e9;
				case 9:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(600))
					{
						goto IL_0072;
					}
					goto IL_01e9;
				case 1:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)60)
					{
						num = 6;
						continue;
					}
					goto IL_01e9;
				case 11:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(33))
					{
						num = 1;
						continue;
					}
					goto IL_01e9;
				case 0:
					if (cmdID == 51388424)
					{
						num = 3;
						continue;
					}
					goto IL_0072;
				case 10:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)520)
					{
						num = 9;
						continue;
					}
					goto IL_01e9;
				case 16:
					{
						HashSet<IStoryTipsData>.Enumerator enumerator = hashSet.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02d5:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										Log.LogInfo((string)("[Cultivation] 剧情已弹过积分提示，不再重复弹出"));
										return (byte)(1) != 0;
									case 0:
										if (((HashSet<IStoryTipsData>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_02a0;
									}
									if (((HashSet<IStoryTipsData>.Enumerator*)((nint)(&enumerator)))->Current is TPChangeTips)
									{
										num = 1;
										continue;
									}
									goto IL_02d5;
									continue;
									end_IL_02a0:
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
						break;
					}
					IL_0072:
					num = 2;
					continue;
					IL_01e9:
					num = 5;
					continue;
					IL_022d:
					num = 14;
					continue;
				}
				break;
			}
			return 0 switch
			{
				_ => (byte)(0) != 0, 
			};
		}
	}
}
