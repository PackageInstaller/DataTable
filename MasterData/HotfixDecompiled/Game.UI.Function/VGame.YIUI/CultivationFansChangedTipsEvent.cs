namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class CultivationFansChangedTipsEvent : AEvent<Evt_CultivationFansChanged>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public int value;
		}

		protected unsafe override void Run(Scene scene, Evt_CultivationFansChanged evt)
		{
			<>c__DisplayClass0_0 CS$<>8__locals6 = default;
						goto __obf_state_125_default;
			__obf_state_125_default:
				CS$<>8__locals6 = new <>c__DisplayClass0_0();
				if (((CultivationFansChangedTipsEvent)(this)).ShouldIgnoreTips((Scene)(scene), (((Evt_CultivationFansChanged*)((nint)(&evt)))->CmdID)))
				{
					return;
				}
				goto __obf_state_125_1;
			__obf_state_125_1:
				CS$<>8__locals6.value = ExprUtility.Subtract((((Evt_CultivationFansChanged*)((nint)(&evt)))->ChangeInfo.NextFans), (((Evt_CultivationFansChanged*)((nint)(&evt)))->ChangeInfo.PrevFans));
				if (CS$<>8__locals6.value != 0)
				{
					goto __obf_state_125_3;
				}
				return;
			__obf_state_125_3:
				if (!CultivationTipsHelper.TryStashStageTips((Scene)(scene), (System.Action)(new System.Action(TipsAction)), (((Evt_CultivationFansChanged*)((nint)(&evt)))->CmdID)))
				{
					goto __obf_state_125_0;
				}
				return;
			__obf_state_125_0:
				TipsAction5();
				return;


		}

		private unsafe bool ShouldIgnoreTips(Scene scene, int cmdID)
		{
			int num = 5;
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
			HashSet<IStoryTipsData> hashSet = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)60)
					{
						num = 16;
						continue;
					}
					goto IL_0157;
				case 14:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)ExprUtility.Add((-1712765078), (1712765111)))
					{
						num = 4;
						continue;
					}
					goto IL_0157;
				case 3:
					hashSet = ((CultivationCacheComponent)(((CultivationComponent)(((Entity)(scene)).CultivationComp())).CacheComp())).GetNotifiedStoryTips();
					if (hashSet != null)
					{
						num = 15;
						continue;
					}
					break;
				case 9:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(97))
					{
						num = 12;
						continue;
					}
					goto IL_0157;
				case 1:
					if (cmdID == ExprUtility.Multiply((950876331), (31859491)))
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					if (cmdID == ExprUtility.Multiply((239432683), (617694744)))
					{
						num = 7;
						continue;
					}
					goto IL_00ae;
				case 16:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(91))
					{
						num = 10;
						continue;
					}
					goto IL_0157;
				case 8:
					if (cmdID != 51388545)
					{
						num = 2;
						continue;
					}
					goto IL_013f;
				case 6:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)ExprUtility.Add((-883016648), (883016679)))
					{
						num = 14;
						continue;
					}
					goto IL_0157;
				case 12:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)520)
					{
						num = 13;
						continue;
					}
					goto IL_0157;
				default:
					if (cmdID != 51388421)
					{
						num = 8;
						continue;
					}
					goto IL_013f;
				case 11:
					Log.LogInfo((string)("[Cultivation] 切换至阶段 {0} 不需要弹出粉丝提示"), (cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType));
					return (byte)(1) != 0;
				case 10:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(120))
					{
						num = 9;
						continue;
					}
					goto IL_0157;
				case 7:
					eScheduleStageType = ((CultivationComponent)(((Entity)(scene)).CultivationComp())).GetSwitchingTargetStage();
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(0x23965891 ^ 597055631))
					{
						num = 6;
						continue;
					}
					goto IL_0157;
				case 13:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)ExprUtility.Add((1863583963), (-1863583363)))
					{
						goto IL_00ae;
					}
					goto IL_0157;
				case 0:
					Log.LogInfo((string)("[Cultivation] 协议 {0} 不需要弹出粉丝提示"), (cmdID));
					return (byte)(1) != 0;
				case 15:
					{
						HashSet<IStoryTipsData>.Enumerator enumerator = hashSet.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02e3:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!((HashSet<IStoryTipsData>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											goto end_IL_02be;
										}
										num = 1;
										continue;
									case 2:
										Log.LogInfo((string)("[Cultivation] 剧情已弹过粉丝提示，不再重复弹出"));
										return (byte)(1) != 0;
									}
									if (((HashSet<IStoryTipsData>.Enumerator*)((nint)(&enumerator)))->Current is FansChangeTips)
									{
										num = 2;
										continue;
									}
									goto IL_02e3;
									continue;
									end_IL_02be:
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
					IL_00ae:
					num = 1;
					continue;
					IL_013f:
					num = 0;
					continue;
					IL_0157:
					num = 11;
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
