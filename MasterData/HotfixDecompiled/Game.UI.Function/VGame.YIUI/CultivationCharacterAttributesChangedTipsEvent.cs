namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class CultivationCharacterAttributesChangedTipsEvent : AEvent<Evt_CultivationCharacterAttributesChanged>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public cfg.ip_character.CIPCharacter characterCfg;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_1
		{
			public int value;

			public string attributeName;

			public <>c__DisplayClass0_0 CS$<>8__locals1;
		}

		protected unsafe override void Run(Scene scene, Evt_CultivationCharacterAttributesChanged evt)
		{
			int num = 1;
			CultivationCharacterAttributeChangeInfo current = default;
			<>c__DisplayClass0_0 obj = default;
			<>c__DisplayClass0_1 CS$<>8__locals11 = default;
			KeyValuePair<int, int> current2 = default;
			int value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((CultivationCharacterAttributesChangedTipsEvent)(this)).ShouldIgnoreTips((Scene)(scene), (((Evt_CultivationCharacterAttributesChanged*)((nint)(&evt)))->CmdID)))
					{
						return;
					}
					break;
				case 0:
				{
					List<CultivationCharacterAttributeChangeInfo>.Enumerator enumerator = ((Evt_CultivationCharacterAttributesChanged*)((nint)(&evt)))->ChangeInfos.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							}
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									obj = new <>c__DisplayClass0_0();
									obj.characterCfg = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)((CultivationCharacterAttributeChangeInfo*)((nint)(&current)))->CharacterIP));
									if (obj.characterCfg != null)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									if (!string.IsNullOrEmpty(((cfg.ip_character.CIPCharacter)(obj.characterCfg)).Name))
									{
										num = 1;
										continue;
									}
									break;
								case 1:
								{
									Dictionary<int, int>.Enumerator enumerator2 = current.NextAttributes.GetEnumerator();
									try
									{
										while (true)
										{
											IL_01d4:
											num = 4;
											while (true)
											{
												switch (num)
												{
												case 0:
													if (!CultivationTipsHelper.TryStashStageTips((Scene)(scene), (System.Action)(new System.Action(TipsAction)), (((Evt_CultivationCharacterAttributesChanged*)((nint)(&evt)))->CmdID)))
													{
														num = 5;
														continue;
													}
													break;
												case 5:
													TipsAction3();
													break;
												case 3:
													CS$<>8__locals11.attributeName = CultivationViewUtil.GetAttributeName((cfg.Cultivation.EAttributeType)(current2.Key));
													if (!string.IsNullOrEmpty(CS$<>8__locals11.attributeName))
													{
														num = 0;
														continue;
													}
													break;
												case 1:
													CS$<>8__locals11.value = current2.Value - value;
													if (CS$<>8__locals11.value != 0)
													{
														num = 3;
														continue;
													}
													break;
												default:
													current2 = enumerator2.Current;
													CS$<>8__locals11 = new <>c__DisplayClass0_1();
													CS$<>8__locals11.CS$<>8__locals1 = obj;
													if (current.PrevAttributes.TryGetValue(current2.Key, out value))
													{
														num = 1;
														continue;
													}
													break;
												case 4:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_011c;
													}
													num = 2;
													continue;
												}
												goto IL_01d4;
												continue;
												end_IL_011c:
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
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									break;
								}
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
				num = 0;
			}
		}

		private bool ShouldIgnoreTips(Scene scene, int cmdID)
		{
			int num = 7;
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)105)
					{
						num = 13;
						break;
					}
					goto IL_01cd;
				case 8:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(91))
					{
						num = 14;
						break;
					}
					goto IL_01cd;
				case 1:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)60)
					{
						num = 8;
						break;
					}
					goto IL_01cd;
				case 4:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(31))
					{
						num = 5;
						break;
					}
					goto IL_01cd;
				default:
					if (cmdID != 51388421)
					{
						num = 3;
						break;
					}
					goto IL_00ae;
				case 13:
					if (eScheduleStageType == (cfg.Cultivation.EScheduleStageType)(120))
					{
						goto IL_01cd;
					}
					goto IL_01d8;
				case 5:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(33))
					{
						num = 1;
						break;
					}
					goto IL_01cd;
				case 3:
					if (cmdID == 51388545)
					{
						goto IL_00ae;
					}
					num = 10;
					break;
				case 2:
					Log.LogInfo((string)("[Cultivation] 协议 {0} 不需要弹出属性提示"), (cmdID));
					return (byte)(1) != 0;
				case 11:
					if (cmdID == 51388424)
					{
						num = 9;
						break;
					}
					goto IL_01d8;
				case 6:
					Log.LogInfo((string)("[Cultivation] 切换至阶段 {0} 不需要弹出属性提示"), (cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType));
					return (byte)(1) != 0;
				case 10:
					num = ((cmdID != 51388546) ? 11 : 12);
					break;
				case 12:
					Log.LogInfo((string)("[Cultivation] 协议 {0} 不需要弹出属性提示"), (cmdID));
					return (byte)(1) != 0;
				case 9:
					eScheduleStageType = ((CultivationComponent)(((Entity)(scene)).CultivationComp())).GetSwitchingTargetStage();
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(0x23965891 ^ 597055631))
					{
						num = 4;
						break;
					}
					goto IL_01cd;
				case 0:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00ae:
					num = 2;
					break;
					IL_01cd:
					num = 6;
					break;
					IL_01d8:
					num = 0;
					break;
				}
			}
		}
	}
}
