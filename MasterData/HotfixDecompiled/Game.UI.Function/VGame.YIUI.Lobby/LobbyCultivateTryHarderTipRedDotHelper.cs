namespace VGame.YIUI.Lobby
{
	public static class LobbyCultivateTryHarderTipRedDotHelper
	{
		public const int TipsTextID = 1440013;

		private const ERedDot Key = ERedDot.LobbyCultivateTryHarderTip;

		public unsafe static bool IsActive
		{
			get
			{
				int num = 13;
				ScenarioComponent scenarioComponent = default;
				long num2 = default;
				int num3 = default;
				int num4 = default;
				Scene clientScene = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (scenarioComponent.CycleScripts == null)
						{
							goto IL_01f9;
						}
						num = 0;
						break;
					case 14:
						num2 = EnergyRecoverTimeUtil.GetDisplayEnergy();
						LobbyCultivateTryHarderTipRedDotHelper.GetFirstChapterScripts(out num3, out num4);
						num = ((!LobbyCultivateTryHarderTipRedDotHelper.NeedTryHarder((ScenarioComponent)(scenarioComponent), (num3), (num2))) ? 7 : 10);
						break;
					case 2:
						if (scenarioComponent.ScriptInfoLoaded)
						{
							num = 1;
							break;
						}
						goto IL_01f9;
					case 9:
						scenarioComponent = ((Entity)(clientScene)).ScenarioComp();
						if (scenarioComponent != null)
						{
							num = 6;
							break;
						}
						goto IL_01f9;
					case 4:
						return (byte)(0) != 0;
					case 3:
						if (((Entity)(clientScene)).IsDisposed)
						{
							goto IL_022f;
						}
						num = 5;
						break;
					case 7:
						return LobbyCultivateTryHarderTipRedDotHelper.NeedTryHarder((ScenarioComponent)(scenarioComponent), (num4), (num2));
					case 15:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 12:
						if (((TbRedDot)(((Tables)(CfgManager.tables)).TbRedDot)).GetOrDefault((ERedDot)(65)) != null)
						{
							num = 9;
							break;
						}
						goto IL_00a2;
					case 5:
						if (CfgManager.tables != null)
						{
							num = 12;
							break;
						}
						goto IL_00a2;
					default:
						clientScene = YIUIComponent.ClientScene;
						if (clientScene != null)
						{
							num = 3;
							break;
						}
						goto IL_022f;
					case 0:
						num = ((((Tables)(CfgManager.tables)).TbCultivationChapter != null) ? 14 : 8);
						break;
					case 8:
						return (byte)(0) != 0;
					case 11:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 6:
						if (!((Entity)(scenarioComponent)).IsDisposed)
						{
							num = 2;
							break;
						}
						goto IL_01f9;
					case 10:
						{
							return (byte)(1) != 0;
						}
						IL_00a2:
						num = 15;
						break;
						IL_01f9:
						num = 11;
						break;
						IL_022f:
						num = 4;
						break;
					}
				}
			}
		}

		public static void Refresh()
		{
			int num = 8;
			Scene clientScene = default;
			int num5 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				int num6;
				switch (num)
				{
				case 1:
					if (((TbRedDot)(((Tables)(CfgManager.tables)).TbRedDot)).GetOrDefault((ERedDot)(65)) == null)
					{
						return;
					}
					num = 2;
					break;
				case 3:
					if (((Entity)(clientScene)).IsDisposed)
					{
						return;
					}
					num = 7;
					break;
				case 7:
					if (((Entity)(clientScene)).GetComponent<UIRedDotComponent>() == null)
					{
						return;
					}
					num = 5;
					break;
				case 4:
					num4 = num5;
					num6 = 0;
					goto IL_0134;
				case 2:
				{
					int num7 = ExprUtility.Add((-253563510), (253563575));
					if (!LobbyCultivateTryHarderTipRedDotHelper.IsActive)
					{
						num5 = num7;
						num = 4;
					}
					else
					{
						num5 = num7;
						num = 0;
					}
					break;
				}
				default:
					clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						return;
					}
					num = 3;
					break;
				case 5:
					if (CfgManager.tables == null)
					{
						return;
					}
					num = 1;
					break;
				case 0:
					num4 = num5;
					num6 = 1;
					goto IL_0134;
				case 6:
					{
						RedDotHelper.SetCount((ERedDot)(num2), (num3));
						return;
					}
					IL_0134:
					num3 = num6;
					num2 = num4;
					num = 6;
					break;
				}
			}
		}

		public static void Dismiss()
		{
			int num = 2;
			Scene clientScene = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((Entity)(clientScene)).GetComponent<UIRedDotComponent>() == null)
					{
						return;
					}
					num = 4;
					continue;
				case 1:
					if (((Entity)(clientScene)).IsDisposed)
					{
						return;
					}
					num = 5;
					continue;
				case 3:
					RedDotHelper.SetCount((ERedDot)(ExprUtility.Add((-253563510), (253563575))), (0));
					return;
				case 0:
					if (!OneShotRedDotHelper.Dismiss((ERedDot)(65)))
					{
						num = 3;
						continue;
					}
					return;
				case 4:
					if (LobbyCultivateTryHarderTipRedDotHelper.IsActive)
					{
						num = 0;
						continue;
					}
					return;
				}
				clientScene = YIUIComponent.ClientScene;
				if (clientScene != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private static void GetFirstChapterScripts(out int firstScriptID, out int secondScriptID)
		{
			switch (0)
			{
			default:
			{
				firstScriptID = 0;
				secondScriptID = ExprUtility.Multiply((-1691519837), (0));
				int num = 2147483647;
				int num2 = 2147483647;
				List<cfg.Cultivation.CCultivationChapter>.Enumerator enumerator = ((cfg.Cultivation.TbCultivationChapter)(((Tables)(CfgManager.tables)).TbCultivationChapter)).DataList.GetEnumerator();
				try
				{
					cfg.Cultivation.CCultivationChapter current = default;
					while (true)
					{
						int num3 = 3;
						while (true)
						{
							switch (num3)
							{
							case 1:
								secondScriptID = ((cfg.Cultivation.CCultivationChapter)(current)).CultivationScriptID;
								num2 = ((cfg.Cultivation.CCultivationChapter)(current)).Order;
								break;
							case 6:
								if (((cfg.Cultivation.CCultivationChapter)(current)).CultivationScriptID != 0)
								{
									num3 = 4;
									continue;
								}
								break;
							case 0:
								secondScriptID = firstScriptID;
								num2 = num;
								firstScriptID = ((cfg.Cultivation.CCultivationChapter)(current)).CultivationScriptID;
								num = ((cfg.Cultivation.CCultivationChapter)(current)).Order;
								break;
							case 2:
								if (((cfg.Cultivation.CCultivationChapter)(current)).Order < num2)
								{
									num3 = 1;
									continue;
								}
								break;
							case 4:
								num3 = ((((cfg.Cultivation.CCultivationChapter)(current)).Order >= num) ? 2 : 0);
								continue;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num3 = 6;
									continue;
								}
								break;
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num3 = 5;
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

		private static bool NeedTryHarder(ScenarioComponent scenario, int scriptID, long energy)
		{
			int num = ((scriptID == 0) ? 1 : 10);
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 0:
					num5 = 0;
					goto IL_01aa;
				case 5:
					num5 = ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).PowerCost;
					goto IL_01aa;
				case 9:
					cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptID));
					num = ((cCultivationScript != null) ? 5 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 11:
					if (((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).ScriptStatus == (EnumCultivateScriptStatus)2)
					{
						num = 7;
						break;
					}
					goto IL_0129;
				case 3:
					num = ((((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).PassMaxDifficulty < num4) ? 9 : 8);
					break;
				case 7:
					num4 = LobbyCultivateTryHarderTipRedDotHelper.GetMaxDifficulty((scriptID));
					num = ((num4 <= 0) ? 4 : 3);
					break;
				case 6:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					cultivationCycleScriptDetailData = ((ScenarioComponent)(scenario)).GetCycleScript((scriptID));
					if (cultivationCycleScriptDetailData != null)
					{
						num = 11;
						break;
					}
					goto IL_0129;
				case 2:
					{
						int num2 = num3;
						return ((energy < num2) ? 1 : 0) == 0;
					}
					IL_01aa:
					num3 = num5;
					num = 2;
					break;
					IL_0129:
					num = 6;
					break;
				}
			}
		}

		private static int GetMaxDifficulty(int scriptID)
		{
			int num = 5;
			List<cfg.Cultivation.ScriptDifficultyItem> list = default;
			object obj = default;
			cfg.Cultivation.CCultivationScriptDifficulty cCultivationScriptDifficulty2 = default;
			cfg.Cultivation.ScriptDifficultyItem current = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					list = (List<cfg.Cultivation.ScriptDifficultyItem>)obj;
					num = ((list == null) ? 1 : 3);
					break;
				case 2:
					obj2 = ((cfg.Cultivation.CCultivationScriptDifficulty)(cCultivationScriptDifficulty2)).ScriptDifficultyItemList;
					goto IL_00ba;
				case 4:
					obj2 = null;
					goto IL_00ba;
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				default:
				{
					cfg.Cultivation.CCultivationScriptDifficulty cCultivationScriptDifficulty = ((cfg.Cultivation.TbCultivationScriptDifficulty)(((Tables)(CfgManager.tables)).TbCultivationScriptDifficulty)).GetOrDefault((scriptID));
					if (cCultivationScriptDifficulty == null)
					{
						cCultivationScriptDifficulty2 = cCultivationScriptDifficulty;
						num = 4;
					}
					else
					{
						cCultivationScriptDifficulty2 = cCultivationScriptDifficulty;
						num = 2;
					}
					break;
				}
				case 3:
					{
						int num2 = 0;
						List<cfg.Cultivation.ScriptDifficultyItem>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (((cfg.Cultivation.ScriptDifficultyItem)(current)).Difficulty > num2)
										{
											num = 2;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 1;
											continue;
										}
										break;
									case 2:
										num2 = ((cfg.Cultivation.ScriptDifficultyItem)(current)).Difficulty;
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										return num2;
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
					IL_00ba:
					obj = obj2;
					num = 0;
					break;
				}
			}
		}
	}
}
