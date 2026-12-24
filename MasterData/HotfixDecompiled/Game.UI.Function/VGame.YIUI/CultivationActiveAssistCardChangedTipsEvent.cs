namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class CultivationActiveAssistCardChangedTipsEvent : AEvent<Evt_CultivationActiveAssistCardChanged>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public Scene scene;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_2
		{
			public int assistCardID;

			public <>c__DisplayClass4_0 CS$<>8__locals1;

			public Func<Item_AssistCardData, bool> <>9__2;

			internal void <Run>b__1()
			{
				CultivationActiveAssistCardChangedTipsEvent.ShowAssistCardCommonTips((assistCardID));
			}

			internal bool <Run>b__2(Item_AssistCardData x)
			{
				return x.id == assistCardID;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_3
		{
			public CultivationEffectData effect;

			public <>c__DisplayClass4_2 CS$<>8__locals2;

			internal void <Run>b__3()
			{
				CultivationActiveAssistCardChangedTipsEvent.ShowPleasantVirtueModificationTips((Scene)(CS$<>8__locals2.CS$<>8__locals1.scene), (Cfg.Commoneffect.PleasantVirtueModification)(((Cfg.Commoneffect.CultivationEffectBase)(effect.Effect)).PleasantVirtueModification));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public Cfg.Commoneffect.PleasantVirtueModification effect;

			public CultivationCharacterData character;

			internal void <ShowPleasantVirtueModificationTips>b__0()
			{
				CultivationActiveAssistCardChangedTipsEvent.ShowOverpressureTips((((Cfg.Commoneffect.PleasantVirtueModification)(effect)).OverPressureStatusID), (string)(character.Name));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			public Cfg.Commoneffect.PleasantVirtueModification effect;

			internal bool <GetPleasantStory>b__0(CultivationStageLogicStoryData x)
			{
				return ((CultivationStageLogicStoryData)(x)).LogicID == ((Cfg.Commoneffect.PleasantVirtueModification)(effect)).VirtueStoryID;
			}

			internal bool <GetPleasantStory>b__1(CultivationStageLogicStoryData x)
			{
				return ((CultivationStageLogicStoryData)(x)).LogicID == ((Cfg.Commoneffect.PleasantVirtueModification)(effect)).ThanksStoryID;
			}
		}

		private const int FormatActiveAssistTextID = 300513;

		private const int FormatStatusGetTextID = 300510;

		private const int FormatStatusRemoveTextID = 300511;

		private const int FormatPressureChangeTextID = 300512;

		protected unsafe override void Run(Scene scene, Evt_CultivationActiveAssistCardChanged evt)
		{
			int num = 5;
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
			<>c__DisplayClass4_0 obj = default;
			List<int> assistCards = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)(97))
					{
						break;
					}
					goto IL_004d;
				case 4:
					eScheduleStageType = ((CultivationComponent)(((Entity)(obj.scene)).CultivationComp())).GetScheduleStage();
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)ExprUtility.Add((1441111153), (-1441110643)))
					{
						num = 2;
						continue;
					}
					goto IL_0044;
				default:
					obj = new <>c__DisplayClass4_0();
					obj.scene = scene;
					assistCards = ((Evt_CultivationActiveAssistCardChanged*)((nint)(&evt)))->ChangeInfo.AssistCards;
					if (assistCards == null)
					{
						return;
					}
					num = 4;
					continue;
				case 2:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)520)
					{
						num = 3;
						continue;
					}
					goto IL_004d;
				case 1:
					if (((Evt_CultivationActiveAssistCardChanged*)((nint)(&evt)))->CmdID == (0x2220CB85 ^ 556829335))
					{
						break;
					}
					goto IL_0044;
				case 0:
					{
						DelayedNotificationComponent delayedNotificationComponent = ((Entity)(obj.scene)).DelayedNotificationComp();
						List<int>.Enumerator enumerator = assistCards.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return;
									}
									break;
								}
								int assistCardID = enumerator.Current;
								((DelayedNotificationComponent)(delayedNotificationComponent)).Register((IDelayedNotificationData)(new CommonActionNotification(() =>
								{
									CultivationActiveAssistCardChangedTipsEvent.ShowAssistCardCommonTips((assistCardID));
								}, (ENotificationScopeType)(4), (ENotificationCategoryType)910, (ENotificationBlockType)(1), 0)));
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
					IL_0044:
					num = 0;
					continue;
					IL_004d:
					num = 1;
					continue;
				}
				break;
			}
			switch (0)
			{
			default:
			{
				CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(((Entity)(obj.scene)).CultivationComp())).ScriptComp();
				List<int>.Enumerator enumerator = assistCards.GetEnumerator();
				try
				{
					<>c__DisplayClass4_2 obj2 = default;
					Func<Item_AssistCardData, bool> func2 = default;
					object obj4 = default;
					int num3 = default;
					CultivationScriptComponent cultivationScriptComponent3 = default;
					<>c__DisplayClass4_3 obj5 = default;
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						num = 1;
						while (true)
						{
							CultivationScriptComponent cultivationScriptComponent2;
							int num2;
							object obj3;
							Func<Item_AssistCardData, bool> func;
							switch (num)
							{
							case 2:
								cultivationScriptComponent2 = cultivationScriptComponent;
								num2 = 0;
								obj3 = null;
								func = obj2.<>9__2;
								if (func == null)
								{
									func2 = func;
									obj4 = obj3;
									num3 = num2;
									cultivationScriptComponent3 = cultivationScriptComponent2;
									num = 4;
									continue;
								}
								goto IL_032c;
							default:
								obj2 = new <>c__DisplayClass4_2();
								obj2.CS$<>8__locals1 = obj;
								obj2.assistCardID = enumerator.Current;
								if (!CultivationTipsHelper.TryStashStageTips((Scene)(obj2.CS$<>8__locals1.scene), (System.Action)(new System.Action(obj2.<Run>b__1)), (((Evt_CultivationActiveAssistCardChanged*)((nint)(&evt)))->CmdID)))
								{
									num = 3;
									continue;
								}
								goto IL_024e;
							case 4:
								cultivationScriptComponent2 = cultivationScriptComponent3;
								num2 = num3;
								obj3 = obj4;
								func = (obj2.<>9__2 = obj2.<Run>b__2);
								goto IL_032c;
							case 3:
								CultivationActiveAssistCardChangedTipsEvent.ShowAssistCardCommonTips((obj2.assistCardID));
								goto IL_024e;
							case 0:
								break;
								IL_032c:
								func2 = func;
								obj4 = obj3;
								num3 = num2;
								cultivationScriptComponent3 = cultivationScriptComponent2;
								num = 0;
								continue;
								IL_024e:
								num = 2;
								continue;
							}
							break;
						}
						using IEnumerator<CultivationEffectData> enumerator2 = ((CultivationScriptComponent)(cultivationScriptComponent3)).GetActiveAssistCardEffects((((byte)num3)) != 0, (Func<CultivationEffectData, bool>)(obj4), (Func<Item_AssistCardData, bool>)(func2)).GetEnumerator();
						while (true)
						{
							IL_0408:
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									obj5 = new <>c__DisplayClass4_3();
									obj5.CS$<>8__locals2 = obj2;
									obj5.effect = enumerator2.Current;
									if (((Cfg.Commoneffect.CultivationEffectBase)(obj5.effect.Effect)).PleasantVirtueModification != null)
									{
										num = 3;
										continue;
									}
									break;
								case 3:
									if (!CultivationTipsHelper.TryStashStageTips((Scene)(obj5.CS$<>8__locals2.CS$<>8__locals1.scene), (System.Action)(new System.Action(obj5.<Run>b__3)), (((Evt_CultivationActiveAssistCardChanged*)((nint)(&evt)))->CmdID)))
									{
										num = 0;
										continue;
									}
									break;
								case 1:
									if (enumerator2.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0362;
								case 0:
									CultivationActiveAssistCardChangedTipsEvent.ShowPleasantVirtueModificationTips((Scene)(obj5.CS$<>8__locals2.CS$<>8__locals1.scene), (Cfg.Commoneffect.PleasantVirtueModification)(((Cfg.Commoneffect.CultivationEffectBase)(obj5.effect.Effect)).PleasantVirtueModification));
									break;
								}
								goto IL_0408;
								continue;
								end_IL_0362:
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
		}

		private static void ShowAssistCardCommonTips(int assistCardID)
		{
			int num = 1;
			CAssistConf cAssistConf = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!string.IsNullOrEmpty(((CAssistConf)(cAssistConf)).Name))
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					UIHelper.ShowTipsLeftTop((new LeftTopTipsArgs(ZString.Format((string)(YIUIL10N.GetText((300513))), (string)(((CAssistConf)(cAssistConf)).Name)), (ELeftTopTips)2, (ELeftTopTipsIcon)3, null, (ELeftTopTipsStatus)ExprUtility.Multiply((-1691519837), (0)), 3000, 30045, ExprUtility.Multiply((-1691519837), (0)), 0, 1000, (ELeftTopTipsRightTopIcon)(0), (ETextStyle)-1, (byte)(0) != 0)));
					return;
				}
				cAssistConf = ((TbAssistConf)(((Tables)(CfgManager.tables)).TbAssistConf)).GetOrDefault((assistCardID));
				if (cAssistConf != null)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		private static void ShowPleasantVirtueModificationTips(Scene scene, Cfg.Commoneffect.PleasantVirtueModification effect)
		{
			int num = 1;
			CultivationComponent cultivationComponent = default;
			<>c__DisplayClass6_0 obj = default;
			List<cfg.ip_character.IPCharacterEnum> list = default;
			CultivationStageLogicStoryData cultivationStageLogicStoryData = default;
			object obj3 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
				{
					CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					obj.character = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)list[0]));
					if (obj.character == null)
					{
						return;
					}
					num = 5;
					break;
				}
				case 8:
					if (list.Count == 0)
					{
						return;
					}
					num = 4;
					break;
				case 2:
					CultivationActiveAssistCardChangedTipsEvent.ShowOverpressureTips((((Cfg.Commoneffect.PleasantVirtueModification)(obj.effect)).OverPressureStatusID), (string)(obj.character.Name));
					Log.LogInfo((string)("[Cultivation] 触发美德效果，显示角色 {0} 的相关提示"), (cfg.ip_character.IPCharacterEnum)((int)obj.character.IP));
					return;
				case 6:
					num = ((!((CultivationStoryComponent)(((CultivationComponent)(cultivationComponent)).StoryComp())).IsPlayingLogicStory((((CultivationStageLogicStoryData)(cultivationStageLogicStoryData)).LogicID))) ? 7 : 2);
					break;
				case 0:
					obj2 = ((CultivationStageLogicStoryData)(cultivationStageLogicStoryData)).Characters;
					goto IL_01b2;
				case 3:
					list = (List<cfg.ip_character.IPCharacterEnum>)obj3;
					if (list == null)
					{
						return;
					}
					num = 8;
					break;
				case 5:
					if (!string.IsNullOrEmpty(obj.character.Name))
					{
						num = 6;
						break;
					}
					return;
				default:
					obj = new <>c__DisplayClass6_0();
					obj.effect = effect;
					cultivationComponent = ((Entity)(scene)).CultivationComp();
					cultivationStageLogicStoryData = CultivationActiveAssistCardChangedTipsEvent.GetPleasantStory((Scene)(scene), (Cfg.Commoneffect.PleasantVirtueModification)(obj.effect));
					if (cultivationStageLogicStoryData != null)
					{
						num = 0;
						break;
					}
					obj2 = null;
					goto IL_01b2;
				case 7:
					{
						((CultivationCacheComponent)(((CultivationComponent)(cultivationComponent)).CacheComp())).StashStoryTips((((CultivationStageLogicStoryData)(cultivationStageLogicStoryData)).LogicID), (System.Action)(new System.Action(obj.<ShowPleasantVirtueModificationTips>b__0)));
						Log.LogInfo((string)("[Cultivation] 触发美德效果，暂存角色 {0} 的相关提示，延迟到剧情 {1} 开始播放时"), (cfg.ip_character.IPCharacterEnum)((int)obj.character.IP), (((CultivationStageLogicStoryData)(cultivationStageLogicStoryData)).LogicID));
						return;
					}
					IL_01b2:
					obj3 = obj2;
					num = 3;
					break;
				}
			}
		}

		private static void ShowOverpressureTips(int overPressureStatusID, string characterName)
		{
			string text = default;
			cfg.Cultivation.CCultivationStatus cCultivationStatus = default;
			string text2 = default;
						goto __obf_state_127_default;
			__obf_state_127_3:
				text = YIUIL10N.GetText((((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).NameTextID));
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				goto __obf_state_127_2;
			__obf_state_127_default:
				cCultivationStatus = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).GetOrDefault((overPressureStatusID));
				if (cCultivationStatus == null)
				{
					return;
				}
				goto __obf_state_127_3;
			__obf_state_127_2:
				text2 = IconUtils.GetStatusIconPath((string)(((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).Icon));
				if (!string.IsNullOrEmpty(text2))
				{
					goto __obf_state_127_0;
				}
				return;
			__obf_state_127_0:
				UIHelper.ShowTipsLeftTop((new LeftTopTipsArgs(ZString.Format((string)(YIUIL10N.GetText((0x1D8660F8 ^ 495121703))), (string)(characterName), (string)(text)), (ELeftTopTips)3, (ELeftTopTipsIcon)ExprUtility.Multiply((-1691519837), (0)), text2, (ELeftTopTipsStatus)(0), 3000, 0, 0, 0, 1000, (ELeftTopTipsRightTopIcon)(1), (ETextStyle)-1, (byte)(0) != 0)));
				return;


		}

		private static CultivationStageLogicStoryData GetPleasantStory(Scene scene, Cfg.Commoneffect.PleasantVirtueModification effect)
		{
			int num = 1;
			<>c__DisplayClass8_0 obj = default;
			CultivationStoryComponent cultivationStoryComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					obj = new <>c__DisplayClass8_0();
					obj.effect = effect;
					cultivationStoryComponent = ((CultivationComponent)(((Entity)(scene)).CultivationComp())).StoryComp();
					CultivationStageLogicStoryData cultivationStageLogicStoryData = ((CultivationStoryComponent)(cultivationStoryComponent)).GetLogicStageStory((Func<CultivationStageLogicStoryData, bool>)(new Func<CultivationStageLogicStoryData, bool>(obj.<GetPleasantStory>b__0)));
					if (cultivationStageLogicStoryData != null)
					{
						return cultivationStageLogicStoryData;
					}
					break;
				}
				case 0:
					return ((CultivationStoryComponent)(cultivationStoryComponent)).GetLogicStageStory((Func<CultivationStageLogicStoryData, bool>)(new Func<CultivationStageLogicStoryData, bool>(obj.<GetPleasantStory>b__1)));
				}
				num = 0;
			}
		}
	}
}
