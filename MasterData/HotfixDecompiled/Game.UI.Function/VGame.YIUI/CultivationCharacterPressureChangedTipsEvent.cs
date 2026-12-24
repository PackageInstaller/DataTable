namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class CultivationCharacterPressureChangedTipsEvent : AEvent<Evt_CultivationCharacterPressureChanged>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public int value;

			public cfg.ip_character.CIPCharacter characterCfg;
		}

		protected unsafe override void Run(Scene scene, Evt_CultivationCharacterPressureChanged evt)
		{
			int num = 0;
			<>c__DisplayClass0_0 CS$<>8__locals10 = default;
			CultivationCharacterPressureChangeInfo current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((CultivationCharacterPressureChangedTipsEvent)(this)).ShouldIgnoreTips((Scene)(scene), (((Evt_CultivationCharacterPressureChanged*)((nint)(&evt)))->CmdID)))
					{
						return;
					}
					break;
				case 1:
				{
					List<CultivationCharacterPressureChangeInfo>.Enumerator enumerator = ((Evt_CultivationCharacterPressureChanged*)((nint)(&evt)))->ChangeInfos.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 6:
									if (!string.IsNullOrEmpty(((cfg.ip_character.CIPCharacter)(CS$<>8__locals10.characterCfg)).Name))
									{
										num = 2;
										continue;
									}
									break;
								case 3:
									TipsAction4();
									break;
								case 2:
									CS$<>8__locals10.value = current.NextPressure - current.PrevPressure;
									if (CS$<>8__locals10.value != 0)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									if (!CultivationTipsHelper.TryStashStageTips((Scene)(scene), (System.Action)(new System.Action(TipsAction)), (((Evt_CultivationCharacterPressureChanged*)((nint)(&evt)))->CmdID)))
									{
										num = 3;
										continue;
									}
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 5;
										continue;
									}
									return;
								default:
									current = enumerator.Current;
									CS$<>8__locals10 = new <>c__DisplayClass0_0();
									if (!((CultivationCharacterPressureChangedTipsEvent)(this)).ShouldIgnoreTips((Scene)(scene), (((Evt_CultivationCharacterPressureChanged*)((nint)(&evt)))->CmdID), (cfg.ip_character.IPCharacterEnum)((int)((CultivationCharacterPressureChangeInfo*)((nint)(&current)))->CharacterIP)))
									{
										num = 4;
										continue;
									}
									break;
								case 4:
									CS$<>8__locals10.characterCfg = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)((CultivationCharacterPressureChangeInfo*)((nint)(&current)))->CharacterIP));
									if (CS$<>8__locals10.characterCfg != null)
									{
										num = 6;
										continue;
									}
									break;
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
				num = 1;
			}
		}

		private bool ShouldIgnoreTips(Scene scene, int cmdID)
		{
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
						goto __obf_state_126_default;
			__obf_state_126_5:
				eScheduleStageType = ((CultivationComponent)(((Entity)(scene)).CultivationComp())).GetSwitchingTargetStage();
				if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(0x23965891 ^ 597055631))
				{
					goto __obf_state_126_1;
				}
				goto IL_0180;
			__obf_state_126_11:
				if (cmdID == 51388424)
				{
					goto __obf_state_126_5;
				}
				goto IL_0196;
			__obf_state_126_6:
				if (cmdID == 51388546)
				{
					goto IL_0049;
				}
				goto __obf_state_126_11;
			__obf_state_126_12:
				if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)ExprUtility.Add((-1712765078), (1712765111)))
				{
					goto __obf_state_126_9;
				}
				goto IL_0180;
			__obf_state_126_7:
				Log.LogInfo((string)("[Cultivation] 切换至阶段 {0} 不需要弹出压力提示"), (cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType));
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			__obf_state_126_9:
				if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)60)
				{
					goto __obf_state_126_0;
				}
				goto IL_0180;
			__obf_state_126_3:
				if (eScheduleStageType == (cfg.Cultivation.EScheduleStageType)(120))
				{
					goto IL_0180;
				}
				goto IL_0196;
			__obf_state_126_0:
				if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(91))
				{
					goto __obf_state_126_10;
				}
				goto IL_0180;
			__obf_state_126_10:
				if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)105)
				{
					goto __obf_state_126_3;
				}
				goto IL_0180;
			__obf_state_126_1:
				if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(31))
				{
					goto __obf_state_126_12;
				}
				goto IL_0180;
			__obf_state_126_4:
				Log.LogInfo((string)("[Cultivation] 协议 {0} 不需要弹出压力提示"), (cmdID));
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			__obf_state_126_default:
				if (cmdID != 51388421)
				{
					goto __obf_state_126_2;
				}
				goto IL_0049;
			__obf_state_126_2:
				if (cmdID != 51388545)
				{
					goto __obf_state_126_6;
				}
				goto IL_0049;
			__obf_state_126_13:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0196:
				goto __obf_state_126_13;
			IL_0049:
				goto __obf_state_126_4;
			IL_0180:
				goto __obf_state_126_7;


		}

		private unsafe bool ShouldIgnoreTips(Scene scene, int cmdID, cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 2;
			HashSet<IStoryTipsData> hashSet = default;
			PressureChangeTips pressureChangeTips = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (cmdID == 51388513)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					hashSet = ((CultivationCacheComponent)(((CultivationComponent)(((Entity)(scene)).CultivationComp())).CacheComp())).GetNotifiedStoryTips();
					if (hashSet != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
				{
					HashSet<IStoryTipsData>.Enumerator enumerator = hashSet.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00ce:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 3:
									Log.LogInfo((string)("[Cultivation] 剧情已弹过角色 {0} 的压力提示，不再重复弹出"), (cfg.ip_character.IPCharacterEnum)((int)characterIP));
									return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								case 2:
									if (!((HashSet<IStoryTipsData>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										goto end_IL_0082;
									}
									num = 1;
									continue;
								case 0:
									if (pressureChangeTips.CharacterIP == characterIP)
									{
										num = 3;
										continue;
									}
									break;
								default:
									pressureChangeTips = ((HashSet<IStoryTipsData>.Enumerator*)((nint)(&enumerator)))->Current as PressureChangeTips;
									if (pressureChangeTips != null)
									{
										num = 0;
										continue;
									}
									break;
								}
								goto IL_00ce;
								continue;
								end_IL_0082:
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
