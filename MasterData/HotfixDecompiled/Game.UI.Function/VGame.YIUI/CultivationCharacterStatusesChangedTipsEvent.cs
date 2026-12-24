namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class CultivationCharacterStatusesChangedTipsEvent : AEvent<Evt_CultivationCharacterStatusesChanged>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public cfg.ip_character.CIPCharacter characterCfg;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_1
		{
			public string statusName;

			public string statusIcon;

			public <>c__DisplayClass0_0 CS$<>8__locals1;
		}

		protected unsafe override void Run(Scene scene, Evt_CultivationCharacterStatusesChanged evt)
		{
			switch (0)
			{
			default:
			{
				List<CultivationCharacterStatusChangeInfo>.Enumerator enumerator = ((Evt_CultivationCharacterStatusesChanged*)((nint)(&evt)))->ChangeInfos.GetEnumerator();
				try
				{
					CultivationCharacterStatusChangeInfo current = default;
					<>c__DisplayClass0_0 obj = default;
					<>c__DisplayClass0_1 CS$<>8__locals7 = default;
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								obj = new <>c__DisplayClass0_0();
								obj.characterCfg = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)((CultivationCharacterStatusChangeInfo*)((nint)(&current)))->CharacterIP));
								if (obj.characterCfg != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								if (!string.IsNullOrEmpty(((cfg.ip_character.CIPCharacter)(obj.characterCfg)).Name))
								{
									num = 0;
									continue;
								}
								break;
							case 0:
							{
								List<CultivationCharacterStatusData>.Enumerator enumerator2 = current.AddedStatuses.GetEnumerator();
								try
								{
									while (true)
									{
										IL_01e0:
										num = 2;
										while (true)
										{
											switch (num)
											{
											case 0:
												TipsAction2();
												break;
											default:
											{
												CultivationCharacterStatusData current2 = enumerator2.Current;
												CS$<>8__locals7 = new <>c__DisplayClass0_1();
												CS$<>8__locals7.CS$<>8__locals1 = obj;
												bool flag;
												(flag, CS$<>8__locals7.statusIcon, CS$<>8__locals7.statusName) = ((CultivationCharacterStatusesChangedTipsEvent)(this)).ShouldIgnoreTips((Scene)(scene), (((Evt_CultivationCharacterStatusesChanged*)((nint)(&evt)))->CmdID), (cfg.ip_character.IPCharacterEnum)((int)((CultivationCharacterStatusChangeInfo*)((nint)(&current)))->CharacterIP), (CultivationCharacterStatusData)(current2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
												if (!flag)
												{
													num = 3;
													continue;
												}
												break;
											}
											case 3:
												if (!CultivationTipsHelper.TryStashStageTips((Scene)(scene), (System.Action)(new System.Action(TipsAction)), (((Evt_CultivationCharacterStatusesChanged*)((nint)(&evt)))->CmdID)))
												{
													num = 0;
													continue;
												}
												break;
											case 2:
												if (enumerator2.MoveNext())
												{
													num = 1;
													continue;
												}
												goto end_IL_00ef;
											}
											goto IL_01e0;
											continue;
											end_IL_00ef:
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
		}

		private (bool, string, string) ShouldIgnoreTips(Scene scene, int cmdID, cfg.ip_character.IPCharacterEnum characterIP, CultivationCharacterStatusData status, bool isAdd)
		{
			int num = 0;
			cfg.Cultivation.CCultivationStatus cCultivationStatus = default;
			string text2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (((CultivationCharacterStatusesChangedTipsEvent)(this)).ShouldIgnoreTips((Scene)(scene), (cmdID), (cfg.ip_character.IPCharacterEnum)((int)characterIP), (status.ID), ((isAdd ? ((byte)1) : ((byte)0))) != 0) ? 3 : 8);
					break;
				case 8:
					cCultivationStatus = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).GetOrDefault((status.ID));
					num = ((cCultivationStatus != null) ? 7 : 9);
					break;
				case 10:
					return ((byte)(1) != 0, string.Empty, string.Empty);
				case 4:
					return ((byte)(1) != 0, string.Empty, string.Empty);
				case 9:
					return ((byte)(1) != 0, string.Empty, string.Empty);
				case 6:
					text2 = YIUIL10N.GetText((((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).NameTextID));
					num = ((!string.IsNullOrEmpty(text2)) ? 5 : 4);
					break;
				case 1:
					return ((byte)(1) != 0, string.Empty, string.Empty);
				default:
					num = (status.IsStatusVisible ? 2 : 1);
					break;
				case 3:
					return ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, string.Empty, string.Empty);
				case 7:
					text = IconUtils.GetStatusIconPath((string)(((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).Icon));
					num = ((!string.IsNullOrEmpty(text)) ? 6 : 10);
					break;
				case 5:
					return ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0, text, text2);
				}
			}
		}

		private unsafe bool ShouldIgnoreTips(Scene scene, int cmdID, cfg.ip_character.IPCharacterEnum characterIP, int statusID, bool isAdd)
		{
			int num = 2;
			HashSet<IStoryTipsData> hashSet = default;
			object obj2 = default;
			int num3 = default;
			StateChangeTips stateChangeTips = default;
			object obj4 = default;
			int num4 = default;
			object obj3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (cmdID == ExprUtility.Multiply((950876331), (31859491)))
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
							IL_0145:
							num = 5;
							while (true)
							{
								object obj;
								int num2;
								string text;
								switch (num)
								{
								case 0:
									obj = obj2;
									num2 = num3;
									text = "移除";
									goto IL_01ba;
								case 7:
									if (stateChangeTips.CharacterIP == characterIP)
									{
										num = 1;
										continue;
									}
									break;
								case 5:
									if (((HashSet<IStoryTipsData>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_008e;
								case 6:
									obj = obj2;
									num2 = num3;
									text = "获得";
									goto IL_01ba;
								case 8:
									Log.LogInfo((string)(obj4), (cfg.ip_character.IPCharacterEnum)(num4), (string)(obj3), (statusID));
									return (byte)(1) != 0;
								case 4:
									if (!isAdd)
									{
										num3 = (int)characterIP;
										obj2 = "[Cultivation] 剧情已弹过角色 {0} {1} 状态 {2} 的提示，不再重复弹出";
										num = 0;
									}
									else
									{
										num3 = (int)characterIP;
										obj2 = "[Cultivation] 剧情已弹过角色 {0} {1} 状态 {2} 的提示，不再重复弹出";
										num = 6;
									}
									continue;
								default:
									stateChangeTips = ((HashSet<IStoryTipsData>.Enumerator*)((nint)(&enumerator)))->Current as StateChangeTips;
									if (stateChangeTips != null)
									{
										num = 7;
										continue;
									}
									break;
								case 1:
									if (stateChangeTips.StateID == statusID)
									{
										num = 3;
										continue;
									}
									break;
								case 3:
									{
										if (stateChangeTips.IsAdd == isAdd)
										{
											num = 4;
											continue;
										}
										break;
									}
									IL_01ba:
									obj3 = text;
									num4 = num2;
									obj4 = obj;
									num = 8;
									continue;
								}
								goto IL_0145;
								continue;
								end_IL_008e:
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
				_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
			};
		}
	}
}
