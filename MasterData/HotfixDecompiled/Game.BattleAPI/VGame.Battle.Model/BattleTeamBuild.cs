namespace VGame.Battle.Model
{
	public sealed class BattleTeamBuild
	{
		private TeamAttrBuildReult attr;

		private bool attrReady;

		public BattleBuildConf Conf { get; }

		public TeamSaveData DataSource { get; }

		public TeamExtraBuildData Extra { get; }

		internal BattleBuildConf Source { get; }

		internal BattleTeamBuild(BattleBuildConf source, TeamSaveData dataSource, TeamExtraBuildData extra)
		{
			Source = source;
			DataSource = dataSource;
			Conf = ((BattleBuildConf)(source)).CloneWithSource((TeamSaveData)(dataSource));
			BattleTeamBuild.DetachSharedConf((BattleBuildConf)(((BattleTeamBuild)(this)).Conf));
			Extra = BattleTeamBuild.CopyExtra((TeamExtraBuildData)(extra));
		}

		public TeamSaveData CopyDataSource()
		{
			int num = 1;
			TeamSaveData teamSaveData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return null;
				case 0:
					return ((TeamSaveData)(teamSaveData)).Clone();
				}
				TeamSaveData teamSaveData2 = ((BattleTeamBuild)(this)).DataSource;
				if (teamSaveData2 == null)
				{
					teamSaveData = teamSaveData2;
					num = 2;
				}
				else
				{
					teamSaveData = teamSaveData2;
					num = 0;
				}
			}
		}

		public TeamAttrBuildReult GetAttr(TeamPresetComponent preset)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					return attr;
				case 2:
					if (!BattleTeamBuild.HasNull((List<BattleCharacterConf>)(((BattleTeamBuild)(this)).Conf.BackUpCharacterConfs)))
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					attrReady = (byte)(1) != 0;
					if (!BattleTeamBuild.HasNull((List<BattleCharacterConf>)(((BattleTeamBuild)(this)).Conf.CharacterConfs)))
					{
						num = 2;
						continue;
					}
					break;
				default:
					num = ((attrReady || preset == null) ? 0 : 3);
					continue;
				case 1:
				{
					BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
					try
					{
						switch (0)
						{
						default:
							attr = ((TeamPresetComponent)(preset)).GetAttrData((BattleBuildConf)(((BattleTeamBuild)(this)).Conf));
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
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
				_ => attr, 
			};
		}

		private static bool HasNull(List<BattleCharacterConf> confs)
		{
			int num = ((confs != null) ? 1 : 6);
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(1) != 0;
				case 3:
					num = ((num2 >= confs.Count) ? 5 : 4);
					break;
				case 2:
					return (byte)(1) != 0;
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_002c;
				case 1:
					num2 = 0;
					goto IL_002c;
				case 4:
					num = ((confs[num2] == null) ? 2 : 0);
					break;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_002c:
					num = 3;
					break;
				}
			}
		}

		private static void DetachSharedConf(BattleBuildConf conf)
		{
			if (conf != null)
			{
				switch (0)
				{
				}
				conf.CharacterConfs = BattleTeamBuild.CopyCharacters((List<BattleCharacterConf>)(conf.CharacterConfs));
				conf.BackUpCharacterConfs = BattleTeamBuild.CopyCharacters((List<BattleCharacterConf>)(conf.BackUpCharacterConfs));
				conf.TeamPSkillConfs = BattleTeamBuild.CopyList<BattleElementConf>((List<BattleElementConf>)(conf.TeamPSkillConfs));
				conf.FeatureList = BattleTeamBuild.CopyList<int>((List<int>)(conf.FeatureList));
				conf.Features = BattleTeamBuild.CopyFeatures((Dictionary<int, FeatureBuildConf>)(conf.Features));
				conf.TacticFeatureDic = BattleTeamBuild.CopyTacticFeatures((Dictionary<EAgainstTag, List<int>>)(conf.TacticFeatureDic));
			}
		}

		private static List<BattleCharacterConf> CopyCharacters(List<BattleCharacterConf> source)
		{
			if (source != null)
			{
				int num = 5;
				List<BattleCharacterConf> list = default;
				int num2 = default;
				BattleCharacterConf battleCharacterConf = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						list.Add(null);
						goto IL_006b;
					case 4:
						if (num2 < source.Count)
						{
							num = 2;
							break;
						}
						return list;
					case 3:
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_004a;
					default:
						list = new List<BattleCharacterConf>(source.Count);
						num2 = 0;
						goto IL_004a;
					case 2:
						battleCharacterConf = source[num2];
						num = ((battleCharacterConf != null) ? 0 : 1);
						break;
					case 0:
						{
							list.Add(new BattleCharacterConf
							{
								Info = battleCharacterConf.Info,
								ChessID = battleCharacterConf.ChessID,
								TeamCode = battleCharacterConf.TeamCode,
								SkillList = BattleTeamBuild.CopyList<BattleElementConf>((List<BattleElementConf>)(battleCharacterConf.SkillList)),
								NumericChanges = BattleTeamBuild.CopyList<(ENumericId, FP, ENumericPart, bool)>((List<(ENumericId, FP, ENumericPart, bool)>)(battleCharacterConf.NumericChanges))
							});
							goto IL_006b;
						}
						IL_006b:
						num = 3;
						break;
						IL_004a:
						num = 4;
						break;
					}
				}
			}
			return null;
		}

		private static Dictionary<int, FeatureBuildConf> CopyFeatures(Dictionary<int, FeatureBuildConf> source)
		{
			int num;
			if (source != null)
			{
				num = source.Count;
				goto IL_0062;
			}
			int num2 = 0;
			goto IL_0009;
			IL_0062:
			int capacity = num;
			num2 = 2;
			goto IL_0009;
			IL_0009:
			Dictionary<int, FeatureBuildConf> dictionary4 = default;
			FeatureBuildConf value = default;
			int num4 = default;
			Dictionary<int, FeatureBuildConf> dictionary2 = default;
			object value2 = default;
			int key2 = default;
			Dictionary<int, FeatureBuildConf> dictionary5 = default;
			while (true)
			{
				switch (num2)
				{
				case 2:
					dictionary4 = new Dictionary<int, FeatureBuildConf>(capacity);
					if (source != null)
					{
						goto IL_0026;
					}
					return dictionary4;
				case 1:
				{
					Dictionary<int, FeatureBuildConf>.Enumerator enumerator = source.GetEnumerator();
					try
					{
						while (true)
						{
							num2 = 2;
							while (true)
							{
								Dictionary<int, FeatureBuildConf> dictionary;
								int num3;
								object obj;
								switch (num2)
								{
								case 2:
									if (enumerator.MoveNext())
									{
										num2 = 4;
										continue;
									}
									return dictionary4;
								case 0:
									goto end_IL_007d;
								default:
								{
									KeyValuePair<int, FeatureBuildConf> current = enumerator.Current;
									value = current.Value;
									Dictionary<int, FeatureBuildConf> dictionary3 = dictionary4;
									int key = current.Key;
									if (value != null)
									{
										num4 = key;
										dictionary2 = dictionary3;
										num2 = 3;
									}
									else
									{
										num4 = key;
										dictionary2 = dictionary3;
										num2 = 1;
									}
									continue;
								}
								case 3:
									dictionary = dictionary2;
									num3 = num4;
									obj = new FeatureBuildConf
									{
										id = value.id,
										bVaild = value.bVaild,
										bSelected = value.bSelected
									};
									break;
								case 1:
									dictionary = dictionary2;
									num3 = num4;
									obj = null;
									break;
								}
								value2 = obj;
								key2 = num3;
								dictionary5 = dictionary;
								num2 = 0;
								continue;
								end_IL_007d:
								break;
							}
							dictionary5.Add(key2, (FeatureBuildConf)value2);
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
				break;
				IL_0026:
				num2 = 1;
			}
			num = ExprUtility.Multiply((-1691519837), (0));
			goto IL_0062;
		}

		private static Dictionary<EAgainstTag, List<int>> CopyTacticFeatures(Dictionary<EAgainstTag, List<int>> source)
		{
			int num;
			if (source == null)
			{
				num = 2;
				goto IL_0008;
			}
			int num2 = source.Count;
			goto IL_0055;
			IL_0055:
			int capacity = num2;
			num = 0;
			goto IL_0008;
			IL_0008:
			Dictionary<EAgainstTag, List<int>> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					dictionary = new Dictionary<EAgainstTag, List<int>>(capacity);
					if (source != null)
					{
						goto IL_004b;
					}
					return dictionary;
				case 1:
				{
					Dictionary<EAgainstTag, List<int>>.Enumerator enumerator = source.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return dictionary;
								}
								break;
							}
							KeyValuePair<EAgainstTag, List<int>> current = enumerator.Current;
							dictionary.Add(current.Key, BattleTeamBuild.CopyList<int>((List<int>)(current.Value)));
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
				break;
				IL_004b:
				num = 1;
			}
			num2 = 0;
			goto IL_0055;
		}

		private static TeamExtraBuildData CopyExtra(TeamExtraBuildData source)
		{
			if (source == null)
			{
				return null;
			}
			int num = 2;
			TeamExtraBuildData teamExtraBuildData8 = default;
			TeamExtraBuildData teamExtraBuildData9 = default;
			TeamExtraBuildData teamExtraBuildData6 = default;
			TeamExtraBuildData teamExtraBuildData5 = default;
			TeamExtraBuildData teamExtraBuildData19 = default;
			TeamExtraBuildData teamExtraBuildData18 = default;
			List<int> extraFeatures = default;
			TeamExtraBuildData teamExtraBuildData = default;
			TeamExtraBuildData teamExtraBuildData15 = default;
			TeamExtraBuildData teamExtraBuildData16 = default;
			int capacity2 = default;
			TeamExtraBuildData teamExtraBuildData3 = default;
			TeamExtraBuildData teamExtraBuildData4 = default;
			int capacity = default;
			while (true)
			{
				TeamExtraBuildData teamExtraBuildData10;
				TeamExtraBuildData teamExtraBuildData11;
				int num2;
				TeamExtraBuildData teamExtraBuildData14;
				TeamExtraBuildData teamExtraBuildData17;
				List<int> list;
				TeamExtraBuildData teamExtraBuildData12;
				TeamExtraBuildData teamExtraBuildData13;
				int num3;
				switch (num)
				{
				default:
				{
					TeamExtraBuildData teamExtraBuildData7 = new TeamExtraBuildData
					{
						fans = source.fans,
						teamName = source.teamName,
						teamIcon = source.teamIcon,
						rankNameTextID = source.rankNameTextID,
						rankLevel = source.rankLevel,
						score = source.score
					};
					if (source.data == null)
					{
						teamExtraBuildData8 = teamExtraBuildData7;
						teamExtraBuildData9 = teamExtraBuildData7;
						num = 3;
					}
					else
					{
						teamExtraBuildData8 = teamExtraBuildData7;
						teamExtraBuildData9 = teamExtraBuildData7;
						num = 5;
					}
					continue;
				}
				case 6:
					teamExtraBuildData10 = teamExtraBuildData6;
					teamExtraBuildData11 = teamExtraBuildData5;
					num2 = source.CellsData.Count;
					goto IL_01c7;
				case 9:
				{
					TeamExtraBuildData teamExtraBuildData20 = teamExtraBuildData19;
					teamExtraBuildData18.ExtraFeatures = extraFeatures;
					teamExtraBuildData = teamExtraBuildData20;
					if (source.data != null)
					{
						num = 0;
						continue;
					}
					break;
				}
				case 7:
					teamExtraBuildData10 = teamExtraBuildData6;
					teamExtraBuildData11 = teamExtraBuildData5;
					num2 = 0;
					goto IL_01c7;
				case 8:
					teamExtraBuildData14 = teamExtraBuildData19;
					teamExtraBuildData17 = teamExtraBuildData18;
					list = new List<int>();
					goto IL_01eb;
				case 1:
					teamExtraBuildData14 = teamExtraBuildData15;
					teamExtraBuildData16.CellsData = new Dictionary<Vector2_Int, CellBuff>(capacity2);
					teamExtraBuildData17 = teamExtraBuildData14;
					list = BattleTeamBuild.CopyList<int>((List<int>)(source.ExtraFeatures));
					if (list == null)
					{
						extraFeatures = list;
						teamExtraBuildData18 = teamExtraBuildData17;
						teamExtraBuildData19 = teamExtraBuildData14;
						num = 8;
						continue;
					}
					goto IL_01eb;
				case 3:
					teamExtraBuildData12 = teamExtraBuildData9;
					teamExtraBuildData13 = teamExtraBuildData8;
					num3 = 0;
					goto IL_0195;
				case 5:
					teamExtraBuildData12 = teamExtraBuildData9;
					teamExtraBuildData13 = teamExtraBuildData8;
					num3 = source.data.Count;
					goto IL_0195;
				case 4:
				{
					TeamExtraBuildData teamExtraBuildData2 = teamExtraBuildData3;
					teamExtraBuildData4.data = new Dictionary<int, CharacterExtraBuildData>(capacity);
					if (source.CellsData == null)
					{
						teamExtraBuildData5 = teamExtraBuildData2;
						teamExtraBuildData6 = teamExtraBuildData2;
						num = 7;
					}
					else
					{
						teamExtraBuildData5 = teamExtraBuildData2;
						teamExtraBuildData6 = teamExtraBuildData2;
						num = 6;
					}
					continue;
				}
				case 0:
					{
						Dictionary<int, CharacterExtraBuildData>.Enumerator enumerator = source.data.GetEnumerator();
						try
						{
							while (true)
							{
								IL_025d:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0212;
										}
										num = 0;
										continue;
									}
									KeyValuePair<int, CharacterExtraBuildData> current = enumerator.Current;
									teamExtraBuildData.data.Add(current.Key, BattleTeamBuild.CopyCharacterExtra((CharacterExtraBuildData)(current.Value)));
									goto IL_025d;
									continue;
									end_IL_0212:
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
					IL_0195:
					capacity = num3;
					teamExtraBuildData4 = teamExtraBuildData13;
					teamExtraBuildData3 = teamExtraBuildData12;
					num = 4;
					continue;
					IL_01c7:
					capacity2 = num2;
					teamExtraBuildData16 = teamExtraBuildData11;
					teamExtraBuildData15 = teamExtraBuildData10;
					num = 1;
					continue;
					IL_01eb:
					extraFeatures = list;
					teamExtraBuildData18 = teamExtraBuildData17;
					teamExtraBuildData19 = teamExtraBuildData14;
					num = 9;
					continue;
				}
				break;
			}
			num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (source.CellsData != null)
					{
						goto IL_02ca;
					}
					break;
				case 0:
				{
					Dictionary<Vector2_Int, CellBuff>.Enumerator enumerator2 = source.CellsData.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0304:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator2.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_02e8;
								}
								KeyValuePair<Vector2_Int, CellBuff> current2 = enumerator2.Current;
								teamExtraBuildData.CellsData.Add(current2.Key, current2.Value);
								goto IL_0304;
								continue;
								end_IL_02e8:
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
				IL_02ca:
				num = 0;
			}
			return teamExtraBuildData;
		}

		private static CharacterExtraBuildData CopyCharacterExtra(CharacterExtraBuildData source)
		{
			if (source != null)
			{
				int num = 0;
				CharacterExtraBuildData characterExtraBuildData7 = default;
				CharacterExtraBuildData characterExtraBuildData6 = default;
				CharacterExtraBuildData characterExtraBuildData2 = default;
				CharacterExtraBuildData characterExtraBuildData3 = default;
				List<Vector2_Int> extraPSkill = default;
				List<NumericData> extraNumeric = default;
				while (true)
				{
					CharacterExtraBuildData characterExtraBuildData4;
					CharacterExtraBuildData characterExtraBuildData5;
					List<Vector2_Int> list;
					CharacterExtraBuildData characterExtraBuildData8;
					CharacterExtraBuildData characterExtraBuildData9;
					List<NumericData> list2;
					switch (num)
					{
					case 2:
						characterExtraBuildData4 = characterExtraBuildData7;
						characterExtraBuildData5 = characterExtraBuildData6;
						list = new List<Vector2_Int>();
						goto IL_00dc;
					case 4:
						characterExtraBuildData8 = characterExtraBuildData2;
						characterExtraBuildData9 = characterExtraBuildData3;
						list2 = new List<NumericData>();
						goto IL_00fb;
					case 1:
						characterExtraBuildData8 = characterExtraBuildData7;
						characterExtraBuildData6.ExtraPSkill = extraPSkill;
						characterExtraBuildData9 = characterExtraBuildData8;
						list2 = BattleTeamBuild.CopyList<NumericData>((List<NumericData>)(source.ExtraNumeric));
						if (list2 == null)
						{
							extraNumeric = list2;
							characterExtraBuildData3 = characterExtraBuildData9;
							characterExtraBuildData2 = characterExtraBuildData8;
							num = 4;
							break;
						}
						goto IL_00fb;
					default:
						characterExtraBuildData4 = new CharacterExtraBuildData
						{
							ipid = source.ipid,
							OnStageState = source.OnStageState,
							StarLevel = source.StarLevel,
							Attributes = BattleTeamBuild.CopyDict<int, int>((Dictionary<int, int>)(source.Attributes))
						};
						characterExtraBuildData5 = characterExtraBuildData4;
						list = BattleTeamBuild.CopyList<Vector2_Int>((List<Vector2_Int>)(source.ExtraPSkill));
						if (list == null)
						{
							extraPSkill = list;
							characterExtraBuildData6 = characterExtraBuildData5;
							characterExtraBuildData7 = characterExtraBuildData4;
							num = 2;
							break;
						}
						goto IL_00dc;
					case 3:
						{
							CharacterExtraBuildData characterExtraBuildData = characterExtraBuildData2;
							characterExtraBuildData3.ExtraNumeric = extraNumeric;
							characterExtraBuildData.StyleList = BattleTeamBuild.CopyStyles((Dictionary<int, CharacterStyleInfo>)(source.StyleList));
							return characterExtraBuildData;
						}
						IL_00dc:
						extraPSkill = list;
						characterExtraBuildData6 = characterExtraBuildData5;
						characterExtraBuildData7 = characterExtraBuildData4;
						num = 1;
						break;
						IL_00fb:
						extraNumeric = list2;
						characterExtraBuildData3 = characterExtraBuildData9;
						characterExtraBuildData2 = characterExtraBuildData8;
						num = 3;
						break;
					}
				}
			}
			return null;
		}

		private static Dictionary<int, CharacterStyleInfo> CopyStyles(Dictionary<int, CharacterStyleInfo> source)
		{
			int num;
			if (source != null)
			{
				num = source.Count;
				goto IL_0059;
			}
			int num2 = 1;
			goto IL_0009;
			IL_0059:
			int capacity = num;
			num2 = 2;
			goto IL_0009;
			IL_0009:
			Dictionary<int, CharacterStyleInfo> dictionary3 = default;
			Dictionary<int, CharacterStyleInfo> dictionary2 = default;
			int num3 = default;
			CharacterStyleInfo characterStyleInfo = default;
			CharacterStyleInfo characterStyleInfo2 = default;
			List<int> styleID = default;
			KeyValuePair<int, CharacterStyleInfo> current = default;
			CharacterStyleInfo value = default;
			while (true)
			{
				switch (num2)
				{
				case 2:
					dictionary3 = new Dictionary<int, CharacterStyleInfo>(capacity);
					if (source != null)
					{
						goto IL_001e;
					}
					return dictionary3;
				case 0:
				{
					Dictionary<int, CharacterStyleInfo>.Enumerator enumerator = source.GetEnumerator();
					try
					{
						while (true)
						{
							num2 = 5;
							while (true)
							{
								Dictionary<int, CharacterStyleInfo> dictionary4;
								int num4;
								CharacterStyleInfo characterStyleInfo3;
								CharacterStyleInfo characterStyleInfo4;
								List<int> list;
								switch (num2)
								{
								case 3:
								{
									Dictionary<int, CharacterStyleInfo> dictionary = dictionary2;
									int key = num3;
									CharacterStyleInfo value2 = characterStyleInfo;
									characterStyleInfo2.styleID = styleID;
									dictionary.Add(key, value2);
									break;
								}
								case 1:
									dictionary4 = dictionary2;
									num4 = num3;
									characterStyleInfo3 = characterStyleInfo;
									characterStyleInfo4 = characterStyleInfo2;
									list = new List<int>();
									goto IL_0170;
								case 2:
									dictionary3.Add(current.Key, null);
									break;
								case 5:
									if (enumerator.MoveNext())
									{
										num2 = 0;
										continue;
									}
									return dictionary3;
								case 4:
									dictionary4 = dictionary3;
									num4 = current.Key;
									characterStyleInfo3 = new CharacterStyleInfo
									{
										vtypeID = value.vtypeID
									};
									characterStyleInfo4 = characterStyleInfo3;
									list = BattleTeamBuild.CopyList<int>((List<int>)(value.styleID));
									if (list == null)
									{
										styleID = list;
										characterStyleInfo2 = characterStyleInfo4;
										characterStyleInfo = characterStyleInfo3;
										num3 = num4;
										dictionary2 = dictionary4;
										num2 = 1;
										continue;
									}
									goto IL_0170;
								default:
									{
										current = enumerator.Current;
										value = current.Value;
										num2 = ((value != null) ? 4 : 2);
										continue;
									}
									IL_0170:
									styleID = list;
									characterStyleInfo2 = characterStyleInfo4;
									characterStyleInfo = characterStyleInfo3;
									num3 = num4;
									dictionary2 = dictionary4;
									num2 = 3;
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
				break;
				IL_001e:
				num2 = 0;
			}
			num = 0;
			goto IL_0059;
		}

		private static Dictionary<TKey, TValue> CopyDict<TKey, TValue>(Dictionary<TKey, TValue> source)
		{
			Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>(source?.Count ?? (0));
			if (source == null)
			{
				return dictionary;
			}
			foreach (KeyValuePair<TKey, TValue> item in source)
			{
				dictionary.Add(item.Key, item.Value);
			}
			return dictionary;
		}

		private static List<T> CopyList<T>(List<T> source)
		{
			if (source == null)
			{
				return null;
			}
			List<T> list = new List<T>(source.Count);
			for (int num = 0; num < source.Count; num = ExprUtility.Add((num), (1)))
			{
				list.Add(source[num]);
			}
			return list;
		}
	}
}
