namespace VGame.Battle.Function
{
	[FriendOf(typeof(DetailChess))]
	[FriendOf(typeof(DetailBoard))]
	public static class DetailChessSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_DetailChess_VGame_Battle_Model_ChessBoardData_AwakeSystem : AwakeSystem<DetailChess, ChessBoardData>
		{
			protected override void Awake(DetailChess self, ChessBoardData chess)
			{
				DetailChessSystem.Awake((DetailChess)(self), (ChessBoardData)(chess));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_DetailChess_DestroySystem : DestroySystem<DetailChess>
		{
			protected override void Destroy(DetailChess self)
			{
				DetailChessSystem.Destroy((DetailChess)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this DetailChess self, ChessBoardData chess)
		{
			int num;
			if (TraceRt.On)
			{
				num = 21;
				goto IL_000b;
			}
			goto IL_007e;
			IL_007e:
			num = 8;
			goto IL_000b;
			IL_000b:
			DetailChess detailChess11 = default;
			Vector2_Int vector2_Int4 = default;
			Vector2_Int vector2_Int = default;
			DetailChess detailChess = default;
			List<int> list2 = default;
			DetailChess detailChess15 = default;
			int num7 = default;
			long num3 = default;
			DetailChess detailChess7 = default;
			DetailChess detailChess4 = default;
			ChessSaveInfo chessSaveInfo2 = default;
			Vector2_Int vector2_Int5 = default;
			DetailChess detailChess12 = default;
			DetailChess detailChess14 = default;
			int num6 = default;
			DetailChess detailChess2 = default;
			FP fP = default;
			CChess cChess = default;
			CRarityColor cRarityColor = default;
			int num5 = default;
			DetailChess detailChess9 = default;
			int num9 = default;
			DetailChess detailChess17 = default;
			while (true)
			{
				DetailChess detailChess10;
				Vector2_Int vector2_Int3;
				DetailChess detailChess5;
				Vector2_Int vector2_Int2;
				List<int> list;
				DetailChess detailChess6;
				long num2;
				DetailChess detailChess13;
				Vector2_Int vector2_Int6;
				DetailChess detailChess3;
				ChessSaveInfo chessSaveInfo;
				DetailChess detailChess18;
				int num10;
				DetailChess detailChess20;
				FP fP2;
				DetailChess detailChess8;
				int num4;
				DetailChess detailChess19;
				int num11;
				DetailChess detailChess16;
				int num8;
				switch (num)
				{
				case 19:
					detailChess10 = detailChess11;
					vector2_Int3 = vector2_Int4;
					TraceRt.WS((442373574));
					goto IL_05c9;
				case 14:
					detailChess5 = self;
					vector2_Int2 = new Vector2_Int(ExprUtility.Multiply((-1691519837), (0)), 0);
					if (TraceRt.On)
					{
						vector2_Int = vector2_Int2;
						detailChess = detailChess5;
						num = 15;
						continue;
					}
					goto IL_05e7;
				case 13:
					list = list2;
					TraceRt.WS((87522557));
					goto IL_0553;
				case 5:
					detailChess11.size = vector2_Int4;
					return;
				case 3:
					detailChess15.star = num7;
					detailChess6 = self;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						detailChess7 = detailChess6;
						num = 0;
						continue;
					}
					goto IL_058d;
				case 22:
					detailChess4.ChessInfo = chessSaveInfo2;
					detailChess13 = self;
					vector2_Int6 = chess.pos;
					if (TraceRt.On)
					{
						vector2_Int5 = vector2_Int6;
						detailChess12 = detailChess13;
						num = 10;
						continue;
					}
					goto IL_04fb;
				case 25:
					detailChess3 = detailChess4;
					chessSaveInfo = chessSaveInfo2;
					TraceRt.WS((106853464));
					goto IL_04dd;
				case 20:
					detailChess18 = detailChess14;
					num10 = TraceRt.WI((num6), (251833415));
					goto IL_0537;
				case 10:
					detailChess13 = detailChess12;
					vector2_Int6 = vector2_Int5;
					TraceRt.WS((201846092));
					goto IL_04fb;
				case 1:
					detailChess20 = detailChess2;
					fP2 = __TraceHelpers.W_FP((fP), (419580621));
					goto IL_04bf;
				case 8:
					detailChess20 = self;
					fP2 = (1);
					if (TraceRt.On)
					{
						fP = fP2;
						detailChess2 = detailChess20;
						num = 1;
						continue;
					}
					goto IL_04bf;
				case 18:
					detailChess7.appliedPlacementEffects = (ulong)num3;
					cChess = ((TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((DetailChess)(self)).ChessID));
					cRarityColor = ((TbRarityColor)(((Tables)(CfgManager.tables)).TbRarityColor)).GetOrDefault((ERarityType)((int)((CChess)(cChess)).Rarity));
					num = ((cChess != null) ? 24 : 14);
					continue;
				case 24:
				{
					int num12 = Math.Clamp(self.ChessInfo.level, 1, ((CChess)(cChess)).LevelList.Count);
					self.ChessInfo.level = num12;
					((DetailChess)(self)).type = (ECellType)((int)((CChess)(cChess)).Type);
					detailChess8 = self;
					num4 = Math.Clamp(((CChessLevel)(((CChess)(cChess)).LevelList[ExprUtility.Subtract((num12), (1))])).Star, 0, ((CRarityColor)(cRarityColor)).MaxStar);
					if (TraceRt.On)
					{
						num5 = num4;
						detailChess9 = detailChess8;
						num = 12;
						continue;
					}
					goto IL_05ab;
				}
				case 9:
					detailChess19 = detailChess15;
					num11 = TraceRt.WI((num7), (279759760));
					goto IL_056f;
				case 17:
					list2.Clear();
					detailChess19 = self;
					num11 = 0;
					if (TraceRt.On)
					{
						num7 = num11;
						detailChess15 = detailChess19;
						num = 9;
						continue;
					}
					goto IL_056f;
				case 15:
					detailChess5 = detailChess;
					vector2_Int2 = vector2_Int;
					TraceRt.WS((0x7DC35144 ^ 2042482735));
					goto IL_05e7;
				case 2:
					detailChess12.pos = vector2_Int5;
					detailChess16 = self;
					num8 = chess.idx;
					if (TraceRt.On)
					{
						num9 = num8;
						detailChess17 = detailChess16;
						num = 4;
						continue;
					}
					goto IL_0519;
				case 23:
					detailChess17.idx = num9;
					detailChess18 = self;
					num10 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num6 = num10;
						detailChess14 = detailChess18;
						num = 20;
						continue;
					}
					goto IL_0537;
				case 4:
					detailChess16 = detailChess17;
					num8 = TraceRt.WI((num9), (396634302));
					goto IL_0519;
				case 7:
					detailChess14.bBuff = (byte)num6 != 0;
					list = self.buffCheckedList;
					if (TraceRt.On)
					{
						list2 = list;
						num = 13;
						continue;
					}
					goto IL_0553;
				case 11:
					detailChess9.star = num5;
					detailChess10 = self;
					vector2_Int3 = new Vector2_Int(((CChess)(cChess)).SizeX, ((CChess)(cChess)).SizeY);
					if (TraceRt.On)
					{
						vector2_Int4 = vector2_Int3;
						detailChess11 = detailChess10;
						num = 19;
						continue;
					}
					goto IL_05c9;
				case 12:
					detailChess8 = detailChess9;
					num4 = TraceRt.WI((num5), (410747120));
					goto IL_05ab;
				case 0:
					detailChess6 = detailChess7;
					num2 = TraceRt.WL((num3), (20619279));
					goto IL_058d;
				case 16:
					detailChess2.NumMultiple = fP;
					((Entity)(self)).GetOrAddComponent<EventDispatcherComponent>();
					detailChess3 = self;
					chessSaveInfo = chess.info;
					if (TraceRt.On)
					{
						chessSaveInfo2 = chessSaveInfo;
						detailChess4 = detailChess3;
						num = 25;
						continue;
					}
					goto IL_04dd;
				case 6:
					{
						detailChess.size = vector2_Int;
						return;
					}
					IL_05e7:
					vector2_Int = vector2_Int2;
					detailChess = detailChess5;
					num = 6;
					continue;
					IL_04fb:
					vector2_Int5 = vector2_Int6;
					detailChess12 = detailChess13;
					num = 2;
					continue;
					IL_058d:
					num3 = num2;
					detailChess7 = detailChess6;
					num = 18;
					continue;
					IL_0519:
					num9 = num8;
					detailChess17 = detailChess16;
					num = 23;
					continue;
					IL_056f:
					num7 = num11;
					detailChess15 = detailChess19;
					num = 3;
					continue;
					IL_05ab:
					num5 = num4;
					detailChess9 = detailChess8;
					num = 11;
					continue;
					IL_0553:
					list2 = list;
					num = 17;
					continue;
					IL_05c9:
					vector2_Int4 = vector2_Int3;
					detailChess11 = detailChess10;
					num = 5;
					continue;
					IL_04bf:
					fP = fP2;
					detailChess2 = detailChess20;
					num = 16;
					continue;
					IL_0537:
					num6 = num10;
					detailChess14 = detailChess18;
					num = 7;
					continue;
					IL_04dd:
					chessSaveInfo2 = chessSaveInfo;
					detailChess4 = detailChess3;
					num = 22;
					continue;
				}
				break;
			}
			TraceRt.E0((435321405));
			goto IL_007e;
		}

		[EntitySystem]
		private static void Destroy(this DetailChess self)
		{
		}

		public static void CollectFeature(this DetailChess self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_004a;
			IL_004a:
			num = 1;
			goto IL_000c;
			IL_000c:
			int level = default;
			CChess cChess = default;
			FeatureBuildConf featureBuildConf8 = default;
			int num11 = default;
			int current = default;
			int num6 = default;
			FeatureBuildConf featureBuildConf3 = default;
			int num3 = default;
			List<int> list2 = default;
			FeatureBuildConf featureBuildConf2 = default;
			int num5 = default;
			FeatureBuildConf featureBuildConf5 = default;
			int num8 = default;
			Dictionary<int, FeatureBuildConf> dictionary2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					level = self.ChessInfo.level;
					if (cChess != null)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					if (((CChessInfo)(((CChessLevel)(((CChess)(cChess)).LevelList[level - (1)])).BaseInfo)).FeatureIds == null)
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					cChess = ((TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((DetailChess)(self)).ChessID));
					if (TeamSaveData.GetBackUpSlotType((ECellType)((int)((CChess)(cChess)).Type)) == ECellType.Feature)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
				{
					List<int>.Enumerator enumerator = ((CChessInfo)(((CChessLevel)(((CChess)(cChess)).LevelList[level - (1)])).BaseInfo)).FeatureIds.GetEnumerator();
					try
					{
						while (true)
						{
							num = 11;
							while (true)
							{
								FeatureBuildConf featureBuildConf6;
								int num9;
								FeatureBuildConf featureBuildConf7;
								int num10;
								List<int> list;
								int num2;
								Dictionary<int, FeatureBuildConf> dictionary;
								int num7;
								FeatureBuildConf featureBuildConf4;
								FeatureBuildConf featureBuildConf;
								int num4;
								switch (num)
								{
								case 5:
									featureBuildConf8.bVaild = (byte)num11 != 0;
									featureBuildConf6 = self.curBattleConf.Features[current];
									num9 = 0;
									if (TraceRt.On)
									{
										num6 = num9;
										featureBuildConf3 = featureBuildConf6;
										num = 10;
										continue;
									}
									goto IL_0428;
								case 10:
									featureBuildConf6 = featureBuildConf3;
									num9 = TraceRt.WI((num6), (148859028));
									goto IL_0428;
								case 12:
									featureBuildConf7 = featureBuildConf8;
									num10 = TraceRt.WI((num11), (118772462));
									goto IL_0408;
								case 4:
									list = self.curBattleConf.FeatureList;
									num2 = current;
									if (TraceRt.On)
									{
										num3 = num2;
										list2 = list;
										num = 0;
										continue;
									}
									goto IL_03a4;
								case 3:
									featureBuildConf2.id = num5;
									featureBuildConf7 = self.curBattleConf.Features[current];
									num10 = 0;
									if (TraceRt.On)
									{
										num11 = num10;
										featureBuildConf8 = featureBuildConf7;
										num = 12;
										continue;
									}
									goto IL_0408;
								case 9:
									list2.Add(num3);
									dictionary = self.curBattleConf.Features;
									num7 = current;
									featureBuildConf4 = new FeatureBuildConf();
									if (TraceRt.On)
									{
										featureBuildConf5 = featureBuildConf4;
										num8 = num7;
										dictionary2 = dictionary;
										num = 6;
										continue;
									}
									goto IL_03c6;
								default:
									current = enumerator.Current;
									if (((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((current)) != null && current != 0)
									{
										num = 8;
										continue;
									}
									break;
								case 0:
									list = list2;
									num2 = num3;
									TraceRt.WS((395750995));
									goto IL_03a4;
								case 7:
									dictionary2[num8] = featureBuildConf5;
									featureBuildConf = self.curBattleConf.Features[current];
									num4 = current;
									if (TraceRt.On)
									{
										num5 = num4;
										featureBuildConf2 = featureBuildConf;
										num = 13;
										continue;
									}
									goto IL_03e8;
								case 11:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								case 6:
									dictionary = dictionary2;
									num7 = num8;
									featureBuildConf4 = featureBuildConf5;
									TraceRt.WS((ExprUtility.Xor((-243797295), (-152866161))));
									goto IL_03c6;
								case 2:
									featureBuildConf3.bSelected = (byte)num6 != 0;
									break;
								case 13:
									featureBuildConf = featureBuildConf2;
									num4 = TraceRt.WI((num5), (11974505));
									goto IL_03e8;
								case 8:
									{
										if (!self.curBattleConf.Features.ContainsKey(current))
										{
											num = 4;
											continue;
										}
										break;
									}
									IL_0428:
									num6 = num9;
									featureBuildConf3 = featureBuildConf6;
									num = 2;
									continue;
									IL_03a4:
									num3 = num2;
									list2 = list;
									num = 9;
									continue;
									IL_03e8:
									num5 = num4;
									featureBuildConf2 = featureBuildConf;
									num = 3;
									continue;
									IL_0408:
									num11 = num10;
									featureBuildConf8 = featureBuildConf7;
									num = 5;
									continue;
									IL_03c6:
									featureBuildConf5 = featureBuildConf4;
									num8 = num7;
									dictionary2 = dictionary;
									num = 7;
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
			}
			TraceRt.E0((465325887));
			goto IL_004a;
		}

		public static void SetData(this DetailChess self, BattleBuildConf curBattleConf)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0063;
			IL_0063:
			num = 4;
			goto IL_0008;
			IL_0008:
			DetailChess detailChess3 = default;
			BattleBuildConf battleBuildConf2 = default;
			DetailChess detailChess = default;
			object obj = default;
			while (true)
			{
				DetailChess detailChess2;
				BattleBuildConf battleBuildConf;
				DetailChess detailChess4;
				object obj2;
				switch (num)
				{
				case 1:
					detailChess2 = detailChess3;
					battleBuildConf = battleBuildConf2;
					TraceRt.WO((battleBuildConf), (457450829));
					goto IL_00a6;
				case 3:
					detailChess4 = detailChess;
					obj2 = obj;
					TraceRt.WO((obj2), (124026912));
					goto IL_00c1;
				case 5:
					detailChess3.curBattleConf = battleBuildConf2;
					detailChess4 = self;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						detailChess = detailChess4;
						num = 3;
						continue;
					}
					goto IL_00c1;
				case 4:
					detailChess2 = self;
					battleBuildConf = curBattleConf;
					if (TraceRt.On)
					{
						battleBuildConf2 = battleBuildConf;
						detailChess3 = detailChess2;
						num = 1;
						continue;
					}
					goto IL_00a6;
				case 0:
					{
						detailChess.curCharacterData = (BattleCharacterConf)obj;
						return;
					}
					IL_00a6:
					battleBuildConf2 = battleBuildConf;
					detailChess3 = detailChess2;
					num = 5;
					continue;
					IL_00c1:
					obj = obj2;
					detailChess = detailChess4;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((514044872));
			goto IL_0063;
		}

		public static void SetChrData(this DetailChess self, BattleBuildConf curBattleConf, BattleCharacterConf conf)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_005c;
			IL_005c:
			num = 3;
			goto IL_0008;
			IL_0008:
			DetailChess detailChess2 = default;
			BattleBuildConf battleBuildConf = default;
			DetailChess detailChess = default;
			BattleCharacterConf battleCharacterConf = default;
			while (true)
			{
				DetailChess detailChess4;
				BattleBuildConf battleBuildConf2;
				DetailChess detailChess3;
				BattleCharacterConf battleCharacterConf2;
				switch (num)
				{
				case 4:
					detailChess4 = detailChess2;
					battleBuildConf2 = battleBuildConf;
					TraceRt.WO((battleBuildConf2), (ExprUtility.Xor((1691835118), (2003217899))));
					goto IL_00b5;
				case 3:
					detailChess4 = self;
					battleBuildConf2 = curBattleConf;
					if (TraceRt.On)
					{
						battleBuildConf = battleBuildConf2;
						detailChess2 = detailChess4;
						num = 4;
						continue;
					}
					goto IL_00b5;
				case 2:
					detailChess3 = detailChess;
					battleCharacterConf2 = battleCharacterConf;
					TraceRt.WO((battleCharacterConf2), (488423249));
					goto IL_00d0;
				case 0:
					detailChess2.curBattleConf = battleBuildConf;
					detailChess3 = self;
					battleCharacterConf2 = conf;
					if (TraceRt.On)
					{
						battleCharacterConf = battleCharacterConf2;
						detailChess = detailChess3;
						num = 2;
						continue;
					}
					goto IL_00d0;
				case 5:
					{
						detailChess.curCharacterData = battleCharacterConf;
						return;
					}
					IL_00d0:
					battleCharacterConf = battleCharacterConf2;
					detailChess = detailChess3;
					num = 5;
					continue;
					IL_00b5:
					battleBuildConf = battleBuildConf2;
					detailChess2 = detailChess4;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((220391143));
			goto IL_005c;
		}

		public static void BuildCharacter(this DetailChess self, TeamExtraBuildData extraData, bool bOnBoard = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 24;
				goto IL_000c;
			}
			goto IL_0451;
			IL_0451:
			num = 18;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			DetailChess detailChess8 = default;
			DetailChess detailChess = default;
			int num3 = default;
			Dictionary<int, int> dictionary2 = default;
			DetailChess detailChess9 = default;
			DetailChess detailChess4 = default;
			int num6 = default;
			DetailChess detailChess11 = default;
			int num14 = default;
			int num15 = default;
			CMercenary cMercenary = default;
			CharacterExtraBuildData characterExtraBuildData2 = default;
			Dictionary<int, int> dictionary = default;
			DetailChess detailChess5 = default;
			CChess cChess = default;
			DetailChess detailChess10 = default;
			int num13 = default;
			Dictionary<int, int> dictionary3 = default;
			DetailChess detailChess12 = default;
			int num16 = default;
			BattleBuildConf battleBuildConf2 = default;
			int num10 = default;
			NumericData current2 = default;
			CChessNumericConf cChessNumericConf = default;
			while (true)
			{
				DetailChess detailChess7;
				int num11;
				DetailChess detailChess2;
				int num4;
				DetailChess detailChess3;
				int num5;
				int num7;
				DetailChess detailChess6;
				int num8;
				BattleBuildConf battleBuildConf;
				int num9;
				switch (num)
				{
				case 10:
					if (extraData.data.ContainsKey(num2))
					{
						num = 25;
						continue;
					}
					goto IL_0469;
				case 3:
					detailChess7 = detailChess8;
					num11 = 0;
					goto IL_05de;
				case 22:
					((DetailChess)(detailChess)).perception = (num3);
					goto IL_0469;
				case 4:
					detailChess7 = detailChess8;
					num11 = dictionary2.GetValueOrDefault(0);
					goto IL_05de;
				case 2:
					detailChess2 = detailChess9;
					num4 = 0;
					goto IL_060e;
				case 6:
					detailChess3 = detailChess4;
					num5 = num6;
					num7 = 0;
					goto IL_063e;
				case 11:
					((DetailChess)(detailChess11)).AddNumericData((ENumericId)(num14), ((num15)), (ENumericPart)(1), (((byte)(1))) != 0);
					if (bOnBoard)
					{
						num = 0;
						continue;
					}
					goto IL_0481;
				case 13:
					cMercenary = ((TbMercenary)(((Tables)(CfgManager.tables)).TbMercenary)).GetOrDefault((num2));
					if (cMercenary != null)
					{
						num = 17;
						continue;
					}
					goto IL_0469;
				case 20:
				{
					((DetailChess)(self)).AddNumericData((ENumericId)(ExprUtility.Multiply((-1290144779), (160418991))), ((((DetailChess)(self)).logic)), (ENumericPart)(1), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((DetailChess)(self)).AddNumericData((ENumericId)(125), ((((DetailChess)(self)).willpower)), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((DetailChess)(self)).AddNumericData((ENumericId)(ExprUtility.Multiply((1524651679), (868063748))), ((((DetailChess)(self)).perception)), (ENumericPart)(1), (((byte)(1))) != 0);
					int num12 = ExprUtility.Multiply((1139550335), (1714057636));
					if (extraData == null)
					{
						num6 = num12;
						detailChess4 = self;
						num = 6;
					}
					else
					{
						num6 = num12;
						detailChess4 = self;
						num = 12;
					}
					continue;
				}
				case 25:
				{
					characterExtraBuildData2 = extraData.data[num2];
					Dictionary<int, int> attributes = characterExtraBuildData2.Attributes;
					if (attributes == null)
					{
						dictionary = attributes;
						detailChess5 = self;
						num = 5;
					}
					else
					{
						dictionary = attributes;
						detailChess5 = self;
						num = 23;
					}
					continue;
				}
				case 18:
					cChess = ((TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((DetailChess)(self)).ChessID));
					if (cChess != null)
					{
						num = 15;
						continue;
					}
					return;
				case 1:
				{
					((DetailChess)(detailChess10)).willpower = (num13);
					Dictionary<int, int> attributes3 = characterExtraBuildData2.Attributes;
					if (attributes3 == null)
					{
						dictionary3 = attributes3;
						detailChess9 = self;
						num = 2;
					}
					else
					{
						dictionary3 = attributes3;
						detailChess9 = self;
						num = 8;
					}
					continue;
				}
				case 7:
				{
					((DetailChess)(detailChess12)).logic = (num16);
					Dictionary<int, int> attributes2 = characterExtraBuildData2.Attributes;
					if (attributes2 == null)
					{
						dictionary2 = attributes2;
						detailChess8 = self;
						num = 3;
					}
					else
					{
						dictionary2 = attributes2;
						detailChess8 = self;
						num = 4;
					}
					continue;
				}
				case 5:
					detailChess6 = detailChess5;
					num8 = 0;
					goto IL_05ae;
				case 14:
					if (((DetailChess)(self)).type == (ECellType)(1))
					{
						if (extraData != null)
						{
							num = 19;
							continue;
						}
					}
					else
					{
						switch (0)
						{
						}
						List<CPSkillInfo>.Enumerator enumerator3 = ((CMercenary)(((TbMercenary)(((Tables)(CfgManager.tables)).TbMercenary)).GetOrDefault((num2)))).OtherPSkill.GetEnumerator();
						try
						{
							while (true)
							{
								IL_093f:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator3.MoveNext())
										{
											goto end_IL_08c5;
										}
										num = 0;
										continue;
									}
									CPSkillInfo current3 = enumerator3.Current;
									((DetailChess)(self)).AddSkill((((CPSkillInfo)(current3)).ID), (((CPSkillInfo)(current3)).Level), (IBlackboard)(null), (EAgainstTag)(ExprUtility.Multiply((-1691519837), (0))), (EPSkillSourceType)(7), (0));
									goto IL_093f;
									continue;
									end_IL_08c5:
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
								((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					goto IL_098e;
				case 8:
					detailChess2 = detailChess9;
					num4 = dictionary3.GetValueOrDefault(2);
					goto IL_060e;
				case 21:
					battleBuildConf = battleBuildConf2;
					num9 = TraceRt.WI((num10), (ExprUtility.Xor((-2054358123), (-1745769449))));
					goto IL_0660;
				case 15:
					num2 = ((CChessInfo)(((CChessLevel)(((CChess)(cChess)).LevelList[0])).BaseInfo)).CharacterID;
					((DetailChess)(self)).logic = (0);
					((DetailChess)(self)).willpower = (0);
					((DetailChess)(self)).perception = (0);
					if (((DetailChess)(self)).type != (ECellType)(1))
					{
						num = 13;
						continue;
					}
					if (extraData != null)
					{
						num = 10;
						continue;
					}
					goto IL_0469;
				case 16:
					battleBuildConf2.TotalCost = num10;
					goto IL_0481;
				case 0:
					battleBuildConf = self.curBattleConf;
					num9 = battleBuildConf.TotalCost + ((DetailChess)(self)).logic;
					if (TraceRt.On)
					{
						num10 = num9;
						battleBuildConf2 = battleBuildConf;
						num = 21;
						continue;
					}
					goto IL_0660;
				case 23:
					detailChess6 = detailChess5;
					num8 = dictionary.GetValueOrDefault(1);
					goto IL_05ae;
				case 19:
					if (extraData.data.ContainsKey(num2))
					{
						num = 9;
						continue;
					}
					goto IL_098e;
				case 12:
					detailChess3 = detailChess4;
					num5 = num6;
					num7 = extraData.fans;
					goto IL_063e;
				case 17:
					((DetailChess)(self)).logic = (((CMercenary)(cMercenary)).Logic);
					((DetailChess)(self)).willpower = (((CMercenary)(cMercenary)).Willpower);
					((DetailChess)(self)).perception = (((CMercenary)(cMercenary)).Perception);
					goto IL_0469;
				case 9:
					{
						CharacterExtraBuildData characterExtraBuildData = extraData.data[num2];
						List<Vector2_Int>.Enumerator enumerator = characterExtraBuildData.ExtraPSkill.GetEnumerator();
						try
						{
							while (true)
							{
								IL_06af:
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
										goto end_IL_0695;
									}
									Vector2_Int current = enumerator.Current;
									((DetailChess)(self)).AddSkill((current.x), (current.y), (IBlackboard)(null), (EAgainstTag)(0), (EPSkillSourceType)(7), (0));
									goto IL_06af;
									continue;
									end_IL_0695:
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
						switch (0)
						{
						}
						List<NumericData>.Enumerator enumerator2 = characterExtraBuildData.ExtraNumeric.GetEnumerator();
						try
						{
							while (true)
							{
								IL_07cc:
								num = 2;
								while (true)
								{
									switch (num)
									{
									default:
										current2 = enumerator2.Current;
										cChessNumericConf = ((TbChessNumericConf)(((Tables)(CfgManager.tables)).TbChessNumericConf)).GetOrDefault((EChessNumericType)((int)current2.Type));
										if (cChessNumericConf != null)
										{
											num = 0;
											continue;
										}
										break;
									case 2:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_0769;
										}
										num = 1;
										continue;
									case 0:
										if (((CChessNumericConf)(cChessNumericConf)).NumericId != ENumericId.None)
										{
											num = 3;
											continue;
										}
										break;
									case 3:
										((DetailChess)(self)).AddNumericData((ENumericId)((int)((CChessNumericConf)(cChessNumericConf)).NumericId), (current2.Value), (ENumericPart)((int)((CChessNumericConf)(cChessNumericConf)).NumericPart), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
										break;
									}
									goto IL_07cc;
									continue;
									end_IL_0769:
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
						goto IL_098e;
					}
					IL_060e:
					num3 = num4;
					detailChess = detailChess2;
					num = 22;
					continue;
					IL_0660:
					num10 = num9;
					battleBuildConf2 = battleBuildConf;
					num = 16;
					continue;
					IL_05de:
					num13 = num11;
					detailChess10 = detailChess7;
					num = 1;
					continue;
					IL_098e:
					if (bOnBoard)
					{
						switch (0)
						{
						}
						((DetailChess)(self)).BuildBuffCell();
					}
					return;
					IL_0469:
					num = 20;
					continue;
					IL_05ae:
					num16 = num8;
					detailChess12 = detailChess6;
					num = 7;
					continue;
					IL_0481:
					num = 14;
					continue;
					IL_063e:
					num15 = num7;
					num14 = num5;
					detailChess11 = detailChess3;
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Xor((-1235967844), (-1341769089))), (bOnBoard ? 1 : 0));
			goto IL_0451;
		}

		public unsafe static void BuildBuffCell(this DetailChess self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_003d;
			IL_003d:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				List<ECellBuff> list = default;
				PooledObject<List<ECellBuff>> pooledObject = ListPool<ECellBuff>.Get(out *(List<ECellBuff>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						((DetailChess)(self)).GetCellBuff((List<ECellBuff>)(list));
						bool flag = TeamSaveData.GetBackUpSlotType((ECellType)((int)((CChess)(((TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((DetailChess)(self)).ChessID)))).Type)) == (ECellType)(1);
						List<ECellBuff>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							CCellBuff cCellBuff = default;
							BoardStarTrace boardStarTrace = default;
							ECellBuff current2 = default;
							BoardStarTrace.SourceScope? sourceScope2 = default;
							while (true)
							{
								IL_035d:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0335;
										}
										num = 2;
										while (true)
										{
											BoardStarTrace.SourceScope? sourceScope3;
											switch (num)
											{
											case 0:
												if (((CCellBuff)(cCellBuff)).BuffCellAction.Count > 0)
												{
													num = 7;
													continue;
												}
												goto end_IL_00db;
											case 7:
											{
												BoardStarTrace starTrace = self.curBattleConf.StarTrace;
												if (starTrace == null)
												{
													boardStarTrace = starTrace;
													num = 1;
												}
												else
												{
													boardStarTrace = starTrace;
													num = 4;
												}
												continue;
											}
											case 1:
												sourceScope3 = null;
												break;
											case 3:
												((DetailChess)(self)).CollectFeature();
												goto IL_0152;
											case 4:
												sourceScope3 = ((BoardStarTrace)(boardStarTrace)).BeginSource((StarSourceKind)(2), ((int)current2), (default));
												break;
											case 5:
												if (((CCellBuff)(cCellBuff)).BAddFeature)
												{
													num = 3;
													continue;
												}
												goto IL_0152;
											default:
												current2 = enumerator.Current;
												cCellBuff = ((TbCellBuff)(((Tables)(CfgManager.tables)).TbCellBuff)).GetOrDefault((ECellBuff)((int)current2));
												if (!flag)
												{
													num = 5;
													continue;
												}
												goto end_IL_00db;
											case 6:
												{
													BoardStarTrace.SourceScope? sourceScope = sourceScope2;
													try
													{
														switch (0)
														{
														default:
														{
															List<CActionTask>.Enumerator enumerator2 = ((CCellBuff)(cCellBuff)).BuffCellAction.GetEnumerator();
															try
															{
																while (true)
																{
																	IL_027b:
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
																			goto end_IL_0268;
																		}
																		CActionTask current = enumerator2.Current;
																		TaskExtension.ExecuteActionTask((IUniAgent)(self), (CActionTask)(current));
																		goto IL_027b;
																		continue;
																		end_IL_0268:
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
													}
													finally
													{
														num = 0;
														while (true)
														{
															switch (num)
															{
															default:
																if (sourceScope.HasValue)
																{
																	goto IL_0324;
																}
																break;
															case 1:
																((IDisposable)sourceScope.GetValueOrDefault()/*cast due to constrained. prefix*/).Dispose();
																break;
															}
															break;
															IL_0324:
															num = 1;
														}
													}
													goto end_IL_00db;
												}
												IL_0152:
												num = 0;
												continue;
											}
											sourceScope2 = sourceScope3;
											num = 6;
											continue;
											end_IL_00db:
											break;
										}
										num = 1;
										continue;
									}
									((DetailChess)(self)).AddBuffCnt((ECellBuff)((int)current2), ((flag ? ((byte)1) : ((byte)0))) != 0);
									goto IL_035d;
									continue;
									end_IL_0335:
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
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								((DetailChess)(self)).AddBuffCnt((ECellBuff)(1275490744 ^ 0x4C07F727), ((flag ? ((byte)1) : ((byte)0))) != 0);
								num = ((list.Count != 0) ? 2 : 0);
								break;
							case 2:
								((DetailChess)(self)).AddBuffCnt((ECellBuff)(100000), ((flag ? ((byte)1) : ((byte)0))) != 0);
								return;
							case 0:
								((DetailChess)(self)).AddBuffCnt((ECellBuff)(0), ((flag ? ((byte)1) : ((byte)0))) != 0);
								return;
							}
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
			TraceRt.E0((147017438));
			goto IL_003d;
		}

		public static void AddBuffCnt(this DetailChess self, ECellBuff cellType, bool bCharacter)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_0263;
			IL_0263:
			num = 1;
			goto IL_000b;
			IL_000b:
			Dictionary<ECellBuff, int> dictionary8 = default;
			int num16 = default;
			int num18 = default;
			Dictionary<ECellBuff, int> dictionary = default;
			int num2 = default;
			int num3 = default;
			Dictionary<ECellBuff, int> dictionary3 = default;
			int num5 = default;
			int num7 = default;
			int num14 = default;
			int num12 = default;
			Dictionary<ECellBuff, int> dictionary6 = default;
			while (true)
			{
				Dictionary<ECellBuff, int> dictionary4;
				int num9;
				int num10;
				Dictionary<ECellBuff, int> dictionary7;
				int num15;
				int num17;
				Dictionary<ECellBuff, int> dictionary5;
				int num11;
				int num13;
				Dictionary<ECellBuff, int> dictionary2;
				int num4;
				int num6;
				switch (num)
				{
				case 1:
					num = (bCharacter ? 13 : 4);
					continue;
				case 11:
					dictionary8[(ECellBuff)num16] = num18;
					goto IL_00c7;
				case 4:
					if (!self.curBattleConf.BuffChessCnt.ContainsKey(cellType))
					{
						num = 0;
						continue;
					}
					goto IL_00d2;
				case 3:
					dictionary4 = dictionary;
					num9 = num2;
					num10 = num3;
					TraceRt.WS((66323986));
					goto IL_02e3;
				case 7:
					dictionary3[(ECellBuff)num5] = num7;
					goto IL_00d2;
				case 13:
					if (!self.curBattleConf.BuffCharacterCnt.ContainsKey(cellType))
					{
						num = 12;
						continue;
					}
					goto IL_00c7;
				case 12:
					dictionary7 = self.curBattleConf.BuffCharacterCnt;
					num15 = (int)cellType;
					num17 = 0;
					if (TraceRt.On)
					{
						num18 = num17;
						num16 = num15;
						dictionary8 = dictionary7;
						num = 15;
						continue;
					}
					goto IL_02c1;
				case 15:
					dictionary7 = dictionary8;
					num15 = num16;
					num17 = num18;
					TraceRt.WS((ExprUtility.Multiply((15027227), (-1345981021))));
					goto IL_02c1;
				case 9:
				{
					dictionary5 = self.curBattleConf.BuffChessCnt;
					ECellBuff eCellBuff = cellType;
					int num8 = dictionary5[eCellBuff];
					num11 = (int)eCellBuff;
					num13 = ExprUtility.Add((num8), (ExprUtility.Xor((-2097817526), (-2097817525))));
					if (TraceRt.On)
					{
						num14 = num13;
						num12 = num11;
						dictionary6 = dictionary5;
						num = 2;
						continue;
					}
					goto IL_029f;
				}
				case 14:
					dictionary6[(ECellBuff)num12] = num14;
					return;
				case 0:
					dictionary2 = self.curBattleConf.BuffChessCnt;
					num4 = (int)cellType;
					num6 = 0;
					if (TraceRt.On)
					{
						num7 = num6;
						num5 = num4;
						dictionary3 = dictionary2;
						num = 10;
						continue;
					}
					goto IL_027e;
				case 2:
					dictionary5 = dictionary6;
					num11 = num12;
					num13 = num14;
					TraceRt.WS((ExprUtility.Add((-1908013913), (1958332861))));
					goto IL_029f;
				case 5:
				{
					dictionary4 = self.curBattleConf.BuffCharacterCnt;
					ECellBuff eCellBuff = cellType;
					int num8 = dictionary4[eCellBuff];
					num9 = (int)eCellBuff;
					num10 = num8 + (1);
					if (TraceRt.On)
					{
						num3 = num10;
						num2 = num9;
						dictionary = dictionary4;
						num = 3;
						continue;
					}
					goto IL_02e3;
				}
				case 10:
					dictionary2 = dictionary3;
					num4 = num5;
					num6 = num7;
					TraceRt.WS((54867037));
					goto IL_027e;
				case 6:
					{
						dictionary[(ECellBuff)num2] = num3;
						return;
					}
					IL_027e:
					num7 = num6;
					num5 = num4;
					dictionary3 = dictionary2;
					num = 7;
					continue;
					IL_00d2:
					num = 9;
					continue;
					IL_029f:
					num14 = num13;
					num12 = num11;
					dictionary6 = dictionary5;
					num = 14;
					continue;
					IL_02c1:
					num18 = num17;
					num16 = num15;
					dictionary8 = dictionary7;
					num = 11;
					continue;
					IL_00c7:
					num = 5;
					continue;
					IL_02e3:
					num3 = num10;
					num2 = num9;
					dictionary = dictionary4;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E1((417631133), (bCharacter ? 1 : 0));
			goto IL_0263;
		}

		public static int CalcAndAddStar(this DetailChess self, CChessBuffEffect buffConf, int effectIndex = -1)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0084;
			IL_0084:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((DetailChess)(self)).AddStar((((CChessBuffEffect)(buffConf)).PowerStar), (EChessCheckRange)((int)((CChessBuffEffect)(buffConf)).BuffRange), (EChessTag)((int)((CChessBuffEffect)(buffConf)).BuffConditionTag), (effectIndex));
					return ((CChessBuffEffect)(buffConf)).PowerStar;
				case 0:
					num = ((!(((CChessBuffEffect)(buffConf)).IntervalBuffValue) == ((ExprUtility.Multiply((-1691519837), (0))))) ? 2 : 1);
					continue;
				case 2:
				{
					int num2 = TSMath.FloorToInt((((((DetailChess)(self)).GetMaxCharacterAttr((EAttributeType)((int)((CChessBuffEffect)(buffConf)).IntervalBuffNumeric), (EChessCheckRange)((int)((CChessBuffEffect)(buffConf)).IntervalBuffCheckRange)).GetValueOrDefault())) / (((CChessBuffEffect)(buffConf)).IntervalBuffValue))) * ((CChessBuffEffect)(buffConf)).PowerStar;
					((DetailChess)(self)).AddStar((num2), (EChessCheckRange)((int)((CChessBuffEffect)(buffConf)).BuffRange), (EChessTag)((int)((CChessBuffEffect)(buffConf)).BuffConditionTag), (effectIndex));
					return num2;
				}
				}
				break;
			}
			TraceRt.E1((420900524), (effectIndex));
			goto IL_0084;
		}

		public unsafe static int? GetMaxCharacterAttr(this DetailChess self, EAttributeType attribute, EChessCheckRange range)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0023;
			IL_0023:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				int? num2 = null;
				List<DetailChess> list = default;
				PooledObject<List<DetailChess>> pooledObject = ListPool<DetailChess>.Get(out *(List<DetailChess>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						((DetailBoard)(((Entity)(self)).GetParent<DetailBoard>())).GetChessInRange((DetailChess)(self), (EChessCheckRange)((int)range), (List<DetailChess>)(list));
						List<DetailChess>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							DetailChess current = default;
							while (true)
							{
								IL_01c3:
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 5:
										if (range == (EChessCheckRange)3)
										{
											num = 1;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (((DetailChess)(current)).type != (ECellType)(1))
										{
											num = 5;
											continue;
										}
										goto IL_00d5;
									case 2:
										num2 = Math.Max(((DetailChess)(current)).logic, num2.GetValueOrDefault());
										break;
									case 1:
										if (((DetailChess)(current)).type != (ECellType)6)
										{
											break;
										}
										goto IL_00d5;
									case 3:
										num2 = Math.Max(((DetailChess)(current)).willpower, num2.GetValueOrDefault());
										break;
									case 0:
										num2 = Math.Max(((DetailChess)(current)).perception, num2.GetValueOrDefault());
										break;
									case 4:
										{
											if (!enumerator.MoveNext())
											{
												goto end_IL_00a7;
											}
											num = 6;
											continue;
										}
										IL_00d5:
										switch (attribute)
										{
										case EAttributeType.Perception:
											num = 0;
											continue;
										case EAttributeType.Logic:
											num = 2;
											continue;
										case EAttributeType.Willpower:
											num = 3;
											continue;
										}
										break;
									}
									goto IL_01c3;
									continue;
									end_IL_00a7:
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
						return 0 switch
						{
							_ => num2, 
						};
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
			TraceRt.E0((410987710));
			goto IL_0023;
		}

		public unsafe static void AddStar(this DetailChess self, int addValue, EChessCheckRange buffRange = EChessCheckRange.Self, EChessTag ConditionTag = EChessTag.AllTag, int effectIndex = -1)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0023;
			IL_0023:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				List<DetailChess> list = default;
				PooledObject<List<DetailChess>> pooledObject = ListPool<DetailChess>.Get(out *(List<DetailChess>*)((UIntPtr)(&list)));
				try
				{
					num = 1;
					BattleBuildConf battleBuildConf = default;
					DetailBoard detailBoard5 = default;
					List<DetailChess> list2 = default;
					DetailChess detailChess5 = default;
					DetailBoard detailBoard2 = default;
					BoardStarTrace boardStarTrace5 = default;
					object obj = default;
					DetailChess detailChess4 = default;
					int num10 = default;
					DetailChess current = default;
					int star = default;
					long num8 = default;
					DetailChess detailChess2 = default;
					CChess cChess = default;
					BoardStarTrace boardStarTrace3 = default;
					long num5 = default;
					BoardStarTrace boardStarTrace = default;
					long num2 = default;
					int num3 = default;
					while (true)
					{
						DetailBoard detailBoard3;
						object obj2;
						List<DetailChess> list3;
						DetailChess detailChess6;
						switch (num)
						{
						default:
						{
							DetailBoard detailBoard4 = ((Entity)(self)).GetParent<DetailBoard>();
							BattleBuildConf curBattleConf = self.curBattleConf;
							if (curBattleConf == null)
							{
								battleBuildConf = curBattleConf;
								detailBoard5 = detailBoard4;
								num = 3;
							}
							else
							{
								battleBuildConf = curBattleConf;
								detailBoard5 = detailBoard4;
								num = 0;
							}
							break;
						}
						case 0:
							detailBoard3 = detailBoard5;
							obj2 = battleBuildConf.StarTrace;
							goto IL_0151;
						case 3:
							detailBoard3 = detailBoard5;
							obj2 = null;
							goto IL_0151;
						case 6:
							list3 = list2;
							detailChess6 = detailChess5;
							TraceRt.WS((1967818306 ^ 0x74AEAF7B));
							goto IL_0171;
						case 7:
							list3 = list;
							detailChess6 = self;
							if (TraceRt.On)
							{
								detailChess5 = detailChess6;
								list2 = list3;
								num = 6;
								break;
							}
							goto IL_0171;
						case 2:
						{
							DetailBoard detailBoard = detailBoard2;
							boardStarTrace5 = (BoardStarTrace)obj;
							((DetailBoard)(detailBoard)).GetChessInRange((DetailChess)(self), (EChessCheckRange)((int)buffRange), (List<DetailChess>)(list));
							if (!list.Contains(self))
							{
								num = 7;
								break;
							}
							goto IL_00fd;
						}
						case 4:
							list2.Add(detailChess5);
							goto IL_00fd;
						case 5:
							{
								List<DetailChess>.Enumerator enumerator = list.GetEnumerator();
								try
								{
									while (true)
									{
										num = 5;
										while (true)
										{
											DetailChess detailChess3;
											int num9;
											DetailChess detailChess;
											long num7;
											BoardStarTrace boardStarTrace2;
											long num4;
											int num6;
											switch (num)
											{
											case 10:
												detailChess4.star = num10;
												if (boardStarTrace5 != null)
												{
													num = 13;
													continue;
												}
												goto IL_020a;
											case 12:
												if (current.star > star)
												{
													num = 15;
													continue;
												}
												break;
											case 5:
												if (enumerator.MoveNext())
												{
													num = 0;
													continue;
												}
												return;
											case 8:
												if (effectIndex < 64)
												{
													num = 7;
													continue;
												}
												break;
											case 2:
												detailChess3 = detailChess4;
												num9 = TraceRt.WI((num10), (457519888));
												goto IL_0466;
											case 7:
												detailChess = self;
												num7 = (long)detailChess.appliedPlacementEffects | ((long)ExprUtility.Xor((-2097817526), (-2097817525)) << (effectIndex & (63)));
												if (TraceRt.On)
												{
													num8 = num7;
													detailChess2 = detailChess;
													num = 3;
													continue;
												}
												goto IL_04b8;
											default:
												current = enumerator.Current;
												cChess = ((TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((DetailChess)(current)).ChessID));
												if (TeamSaveData.GetBackUpSlotType((ECellType)((int)((CChess)(cChess)).Type)) != ECellType.Feature)
												{
													break;
												}
												if (ConditionTag != EChessTag.AllTag)
												{
													num = 4;
													continue;
												}
												goto IL_0279;
											case 14:
												boardStarTrace2 = boardStarTrace3;
												num4 = num5;
												num6 = addValue;
												goto IL_0496;
											case 13:
											{
												BoardStarTrace boardStarTrace4 = boardStarTrace5;
												long num11 = ((Entity)(current)).Id;
												if (addValue <= 0)
												{
													num5 = num11;
													boardStarTrace3 = boardStarTrace4;
													num = 6;
												}
												else
												{
													num5 = num11;
													boardStarTrace3 = boardStarTrace4;
													num = 14;
												}
												continue;
											}
											case 9:
											{
												CRarityColor cRarityColor = ((TbRarityColor)(((Tables)(CfgManager.tables)).TbRarityColor)).GetOrDefault((ERarityType)((int)((CChess)(cChess)).Rarity));
												star = current.star;
												detailChess3 = current;
												num9 = Math.Clamp(ExprUtility.Add((star), (addValue)), 0, ((CRarityColor)(cRarityColor)).MaxStar);
												if (TraceRt.On)
												{
													num10 = num9;
													detailChess4 = detailChess3;
													num = 2;
													continue;
												}
												goto IL_0466;
											}
											case 1:
												detailChess2.appliedPlacementEffects = (ulong)num8;
												break;
											case 15:
												if (effectIndex >= 0)
												{
													num = 8;
													continue;
												}
												break;
											case 3:
												detailChess = detailChess2;
												num7 = TraceRt.WL((num8), (172740721));
												goto IL_04b8;
											case 6:
												boardStarTrace2 = boardStarTrace3;
												num4 = num5;
												num6 = current.star - star;
												goto IL_0496;
											case 4:
												if (!((DetailChess)(current)).HasTag((EChessTag)((int)ConditionTag)))
												{
													break;
												}
												goto IL_0279;
											case 11:
												{
													((BoardStarTrace)(boardStarTrace)).RecordDelta((num2), (num3));
													goto IL_020a;
												}
												IL_0466:
												num10 = num9;
												detailChess4 = detailChess3;
												num = 10;
												continue;
												IL_020a:
												num = 12;
												continue;
												IL_0496:
												num3 = num6;
												num2 = num4;
												boardStarTrace = boardStarTrace2;
												num = 11;
												continue;
												IL_0279:
												num = 9;
												continue;
												IL_04b8:
												num8 = num7;
												detailChess2 = detailChess;
												num = 1;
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
							IL_0151:
							obj = obj2;
							detailBoard2 = detailBoard3;
							num = 2;
							break;
							IL_00fd:
							num = 5;
							break;
							IL_0171:
							detailChess5 = detailChess6;
							list2 = list3;
							num = 4;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
			TraceRt.E2((71908228), (addValue), (effectIndex));
			goto IL_0023;
		}

		public static ChessBuildResult GetBuildResult(this DetailChess self)
		{
			ChessBuildResult result = default;
			result.chess = self.ChessInfo;
			result.star = self.star;
			result.bBuff = self.bBuff;
			return result;
		}

		public static void SetNumericData(this DetailChess self, CChessInfo chessInfo, int star, FP NumMultiple)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0050;
			IL_0050:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				using IEnumerator<ChessNumGroup> enumerator = ((CChessInfo)(chessInfo)).AllEnableNum().GetEnumerator();
				CChessNumericConf cChessNumericConf = default;
				ChessNumGroup current = default;
				while (true)
				{
					num = 1;
					while (true)
					{
						switch (num)
						{
						case 2:
							if (((CChessNumericConf)(cChessNumericConf)).NumericId != ENumericId.None)
							{
								num = 0;
								continue;
							}
							break;
						default:
							current = enumerator.Current;
							cChessNumericConf = ((ChessNumGroup)(current)).Type_Ref;
							if (cChessNumericConf != null)
							{
								num = 2;
								continue;
							}
							break;
						case 0:
							((DetailChess)(self)).AddNumericData((ENumericId)((int)((CChessNumericConf)(cChessNumericConf)).NumericId), (((((ChessNumGroup)(current)).BaseValue) + ((((ChessNumGroup)(current)).AddValue) * ((star)))) * (NumMultiple)), (ENumericPart)((int)((CChessNumericConf)(cChessNumericConf)).NumericPart), (((byte)(0))) != 0);
							break;
						case 1:
							if (enumerator.MoveNext())
							{
								num = 3;
								continue;
							}
							return;
						}
						break;
					}
				}
			}
			}
			int num2 = 58284143;
			long serializedValue = NumMultiple._serializedValue;
			TraceRt.E2((num2), (star), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0050;
		}

		public static void SetNumericData(this DetailChess self, CFeature feature)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_0043;
			IL_0043:
			num = 0;
			goto IL_000c;
			IL_000c:
			int num3 = default;
			CChessNumericConf cChessNumericConf = default;
			NumGroup current = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 4:
					num4 = 1;
					goto IL_00a9;
				case 2:
					num4 = ExprUtility.Divide((self.curBattleConf.TotalStar), (((CFeature)(feature)).NumericStarInterval));
					goto IL_00a9;
				case 0:
					num = ((((CFeature)(feature)).NumericStarInterval != 0) ? 2 : 4);
					continue;
				case 3:
					{
						int num2 = num3;
						List<NumGroup>.Enumerator enumerator = ((CFeature)(feature)).Num.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (((CChessNumericConf)(cChessNumericConf)).NumericId != ENumericId.None)
										{
											num = 2;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										cChessNumericConf = ((NumGroup)(current)).Type_Ref;
										if (cChessNumericConf != null)
										{
											num = 3;
											continue;
										}
										break;
									case 2:
										((DetailChess)(self)).AddNumericData((ENumericId)((int)((CChessNumericConf)(cChessNumericConf)).NumericId), ((((NumGroup)(current)).Value) * ((num2))), (ENumericPart)((int)((CChessNumericConf)(cChessNumericConf)).NumericPart), (((byte)(0))) != 0);
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										return;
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
					IL_00a9:
					num3 = num4;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((428981299));
			goto IL_0043;
		}

		public static void AddNumericData(this DetailChess self, ENumericId nid, FP value, ENumericPart part, bool bBase = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			List<(ENumericId, FP, ENumericPart, bool)> list = default;
			(ENumericId, FP, ENumericPart, bool) tuple = default;
			while (true)
			{
				List<(ENumericId, FP, ENumericPart, bool)> list2;
				(ENumericId, FP, ENumericPart, bool) valueTuple;
				switch (num)
				{
				case 2:
					list2 = list;
					valueTuple = tuple;
					TraceRt.WS((262827060));
					goto IL_00a6;
				case 3:
					list2 = self.curCharacterData.NumericChanges;
					valueTuple = (nid, value, part, bBase);
					if (TraceRt.On)
					{
						tuple = valueTuple;
						list = list2;
						num = 2;
						continue;
					}
					goto IL_00a6;
				case 1:
					{
						list.Add(tuple);
						return;
					}
					IL_00a6:
					tuple = valueTuple;
					list = list2;
					num = 1;
					continue;
				}
				break;
			}
			int num2 = 248500463;
			long serializedValue = value._serializedValue;
			TraceRt.E2((num2), ((int)(serializedValue ^ (serializedValue >> 32))), (bBase ? 1 : 0));
			goto IL_0020;
		}

		public static void ClearData(this DetailChess self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0071;
			IL_0071:
			num = 2;
			goto IL_0008;
			IL_0008:
			DetailChess detailChess3 = default;
			object obj3 = default;
			object obj = default;
			DetailChess detailChess = default;
			while (true)
			{
				DetailChess detailChess2;
				object obj2;
				DetailChess detailChess4;
				object obj4;
				switch (num)
				{
				case 5:
					detailChess2 = detailChess3;
					obj2 = obj3;
					TraceRt.WO((obj2), (209685858));
					goto IL_00b8;
				case 4:
					detailChess3.curCharacterData = (BattleCharacterConf)obj3;
					detailChess4 = self;
					obj4 = null;
					if (TraceRt.On)
					{
						obj = obj4;
						detailChess = detailChess4;
						num = 0;
						continue;
					}
					goto IL_00d3;
				case 0:
					detailChess4 = detailChess;
					obj4 = obj;
					TraceRt.WO((obj4), (410513228));
					goto IL_00d3;
				case 2:
					detailChess2 = self;
					obj2 = null;
					if (TraceRt.On)
					{
						obj3 = obj2;
						detailChess3 = detailChess2;
						num = 5;
						continue;
					}
					goto IL_00b8;
				case 1:
					{
						detailChess.curBattleConf = (BattleBuildConf)obj;
						return;
					}
					IL_00b8:
					obj3 = obj2;
					detailChess3 = detailChess2;
					num = 4;
					continue;
					IL_00d3:
					obj = obj4;
					detailChess = detailChess4;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((424920406));
			goto IL_0071;
		}

		public static bool FreshStarNum(this DetailChess self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_007f;
			IL_007f:
			num = 3;
			goto IL_000c;
			IL_000c:
			bool result = default;
			CChess cChess = default;
			BoardStarTrace boardStarTrace = default;
			List<int> list = default;
			int num3 = default;
			CChessBuffEffect current = default;
			BattleBuildConf battleBuildConf = default;
			List<CConditionTask> list3 = default;
			BoardStarTrace.SourceScope? sourceScope2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 3:
					result = (byte)(0) != 0;
					cChess = ((TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((DetailChess)(self)).ChessID));
					num = ((cChess == null) ? 2 : 1);
					continue;
				case 1:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					List<CChessBuffEffect>.Enumerator enumerator = ((CChess)(cChess)).BuffEffectList.GetEnumerator();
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
										num = 8;
										while (true)
										{
											BoardStarTrace.SourceScope? sourceScope3;
											List<int> list2;
											int num4;
											bool flag;
											switch (num)
											{
											case 3:
												sourceScope3 = ((BoardStarTrace)(boardStarTrace)).BeginSource((StarSourceKind)(0), (((DetailChess)(self)).ChessID), (self.pos));
												break;
											case 1:
												list2 = list;
												num4 = num3;
												TraceRt.WS((ExprUtility.Add((-1770921647), (-2118438771))));
												goto IL_0287;
											default:
												current = enumerator.Current;
												if (!self.buffCheckedList.Contains(num2))
												{
													num = 7;
													continue;
												}
												goto end_IL_00e6;
											case 5:
											{
												list.Add(num3);
												result = (byte)(1) != 0;
												BattleBuildConf curBattleConf = self.curBattleConf;
												if (curBattleConf == null)
												{
													battleBuildConf = curBattleConf;
													num = 9;
												}
												else
												{
													battleBuildConf = curBattleConf;
													num = 0;
												}
												continue;
											}
											case 4:
												list2 = self.buffCheckedList;
												num4 = num2;
												if (TraceRt.On)
												{
													num3 = num4;
													list = list2;
													num = 1;
													continue;
												}
												goto IL_0287;
											case 7:
												list3 = ((CChessBuffEffect)(current)).BuffConditionList;
												flag = (byte)(1) != 0;
												if (list3.Count != 0)
												{
													num = 10;
													continue;
												}
												goto IL_0247;
											case 10:
												flag = BattleConditionEvaluator.EvaulteConditionTaskList((IUniAgent)(self), (List<CConditionTask>)(list3));
												goto IL_0247;
											case 2:
												sourceScope3 = null;
												break;
											case 9:
												sourceScope3 = null;
												break;
											case 0:
											{
												BoardStarTrace starTrace = battleBuildConf.StarTrace;
												if (starTrace == null)
												{
													boardStarTrace = starTrace;
													num = 2;
												}
												else
												{
													boardStarTrace = starTrace;
													num = 3;
												}
												continue;
											}
											case 6:
												{
													BoardStarTrace.SourceScope? sourceScope = sourceScope2;
													try
													{
														switch (0)
														{
														default:
															((DetailChess)(self)).CalcAndAddStar((CChessBuffEffect)(current), (num2));
															break;
														}
													}
													finally
													{
														num = 1;
														while (true)
														{
															switch (num)
															{
															case 0:
																((IDisposable)sourceScope.GetValueOrDefault()/*cast due to constrained. prefix*/).Dispose();
																break;
															default:
																if (sourceScope.HasValue)
																{
																	num = 0;
																	continue;
																}
																break;
															}
															break;
														}
													}
													goto end_IL_00e6;
												}
												IL_0287:
												num3 = num4;
												list = list2;
												num = 5;
												continue;
												IL_0247:
												if (flag)
												{
													num = 4;
													continue;
												}
												goto end_IL_00e6;
											}
											sourceScope2 = sourceScope3;
											num = 6;
											continue;
											end_IL_00e6:
											break;
										}
										num = 0;
										continue;
									}
									return result;
								}
								break;
							}
							num2 = ExprUtility.Add((num2), (1));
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
			}
			TraceRt.E0((0x608A9D82 ^ 1885064955));
			goto IL_007f;
		}

		public unsafe static void CalcCharacterNumericSkill(this DetailChess self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_00b5;
			IL_00b5:
			num = 4;
			goto IL_0009;
			IL_0009:
			int num6 = default;
			int[] array = default;
			CCharacterStyle cCharacterStyle = default;
			List<CNumericSkill> list = default;
			CNumericSkill current = default;
			bool flag2 = default;
			int num5 = default;
			bool flag = default;
			int num3 = default;
			CChessNumericConf cChessNumericConf = default;
			FP fP = default;
			NumGroup current3 = default;
			DetailChess current2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num6 < array.Length)
					{
						num = 1;
						continue;
					}
					goto IL_0040;
				case 4:
					cCharacterStyle = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((self.curCharacterData.Info.VTypeID), (self.curCharacterData.Info.StyleID));
					if (cCharacterStyle != null)
					{
						num = 2;
						continue;
					}
					goto IL_0040;
				case 1:
				{
					int num7 = array[num6];
					((DetailChess)(self)).AddSkill((num7), (1), (IBlackboard)(null), (EAgainstTag)(ExprUtility.Multiply((-1691519837), (0))), (EPSkillSourceType)(6), (self.curCharacterData.Info.StyleID));
					num6 += 1;
					goto IL_00a9;
				}
				case 2:
					array = ((CCharacterStyle)(cCharacterStyle)).DefaultPSkillID;
					num6 = 0;
					goto IL_00a9;
				case 3:
					{
						DetailBoard detailBoard = ((Entity)(self)).GetParent<DetailBoard>();
						TeamPresetComponent teamPresetComponent = ((Entity)(detailBoard)).GetParent<TeamPresetComponent>();
						PooledObject<List<CNumericSkill>> pooledObject = ListPool<CNumericSkill>.Get(out *(List<CNumericSkill>*)((UIntPtr)(&list)));
						try
						{
							switch (0)
							{
							default:
							{
								((TeamPresetComponent)(teamPresetComponent)).GetUnlockedNumericSkills((self.curCharacterData.Info.VTypeID), (self.curCharacterData.Info.StyleID), (((DetailChess)(self)).willpower), (List<CNumericSkill>)(list));
								List<CNumericSkill>.Enumerator enumerator = list.GetEnumerator();
								try
								{
									while (true)
									{
										num = 0;
										while (true)
										{
											switch (num)
											{
											default:
												if (((CNumericSkill)(current)).PSkillID != 0)
												{
													num = 2;
													continue;
												}
												break;
											case 0:
												if (!enumerator.MoveNext())
												{
													return;
												}
												num = 5;
												while (true)
												{
													int num4;
													switch (num)
													{
													default:
														current = enumerator.Current;
														flag2 = ((CNumericSkill)(current)).NumOtherCoreboxCharacters;
														if (flag2)
														{
															num = 1;
															continue;
														}
														goto IL_0273;
													case 2:
														num5 = ((CNumericSkill)(current)).NumericStarInterval;
														flag = num5 == 0;
														num = (flag ? 4 : 3);
														continue;
													case 1:
														if (!detailBoard.ChessData.Contains(self))
														{
															break;
														}
														goto IL_0273;
													case 4:
														num4 = 1;
														goto IL_02af;
													case 3:
														num4 = self.curBattleConf.TotalStar / num5;
														goto IL_02af;
													case 0:
														{
															int num2 = num3;
															List<NumGroup>.Enumerator enumerator2 = ((CNumericSkill)(current)).Num.GetEnumerator();
															try
															{
																while (true)
																{
																	switch (0)
																	{
																	default:
																		if (!enumerator2.MoveNext())
																		{
																			break;
																		}
																		num = 0;
																		while (true)
																		{
																			switch (num)
																			{
																			case 4:
																				((DetailChess)(self)).AddNumericData((ENumericId)((int)((CChessNumericConf)(cChessNumericConf)).NumericId), (fP), (ENumericPart)((int)((CChessNumericConf)(cChessNumericConf)).NumericPart), ((flag ? ((byte)1) : ((byte)0))) != 0);
																				break;
																			case 1:
																				fP = (((NumGroup)(current3)).Value) * ((num2));
																				num = ((!flag2) ? 4 : 3);
																				continue;
																			default:
																				current3 = enumerator2.Current;
																				cChessNumericConf = ((NumGroup)(current3)).Type_Ref;
																				if (cChessNumericConf != null)
																				{
																					num = 2;
																					continue;
																				}
																				break;
																			case 2:
																				if (((CChessNumericConf)(cChessNumericConf)).NumericId != ENumericId.None)
																				{
																					num = 1;
																					continue;
																				}
																				break;
																			case 3:
																			{
																				List<DetailChess>.Enumerator enumerator3 = detailBoard.ChessData.GetEnumerator();
																				try
																				{
																					while (true)
																					{
																						IL_043b:
																						num = 3;
																						while (true)
																						{
																							switch (num)
																							{
																							case 3:
																								if (!enumerator3.MoveNext())
																								{
																									goto end_IL_03dd;
																								}
																								num = 0;
																								continue;
																							case 1:
																								if (TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(current2)).type)) == (ECellType)(1))
																								{
																									num = 2;
																									continue;
																								}
																								break;
																							case 2:
																								((DetailChess)(current2)).AddNumericData((ENumericId)((int)((CChessNumericConf)(cChessNumericConf)).NumericId), (fP), (ENumericPart)((int)((CChessNumericConf)(cChessNumericConf)).NumericPart), ((flag ? ((byte)1) : ((byte)0))) != 0);
																								break;
																							default:
																								current2 = enumerator3.Current;
																								if (current2 != self)
																								{
																									num = 1;
																									continue;
																								}
																								break;
																							}
																							goto IL_043b;
																							continue;
																							end_IL_03dd:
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
																						((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
																						break;
																					}
																				}
																				break;
																			}
																			}
																			break;
																		}
																		continue;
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
														IL_02af:
														num3 = num4;
														num = 0;
														continue;
														IL_0273:
														num = 2;
														continue;
													}
													break;
												}
												num = 1;
												continue;
											case 2:
												((DetailChess)(self)).AddSkill((((CNumericSkill)(current)).PSkillID), (((CNumericSkill)(current)).PSkillLevel), (IBlackboard)(null), (EAgainstTag)(0), (EPSkillSourceType)(3), (((CNumericSkill)(current)).Id));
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
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_00a9:
					num = 5;
					continue;
					IL_0040:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((526220007));
			goto IL_00b5;
		}

		public static void SetNumMultiple(this DetailChess self, FP num)
		{
			int num2;
			if (TraceRt.On)
			{
				num2 = 1;
				goto IL_0008;
			}
			goto IL_008f;
			IL_008f:
			num2 = 2;
			goto IL_0008;
			IL_0008:
			DetailChess detailChess = default;
			FP fP = default;
			while (true)
			{
				DetailChess detailChess2;
				FP fP2;
				switch (num2)
				{
				case 3:
					detailChess2 = detailChess;
					fP2 = __TraceHelpers.W_FP((fP), (314067701));
					goto IL_00a7;
				case 2:
					detailChess2 = self;
					fP2 = (detailChess2.NumMultiple) * (num);
					if (TraceRt.On)
					{
						fP = fP2;
						detailChess = detailChess2;
						num2 = 3;
						continue;
					}
					goto IL_00a7;
				case 0:
					{
						detailChess.NumMultiple = fP;
						return;
					}
					IL_00a7:
					fP = fP2;
					detailChess = detailChess2;
					num2 = 0;
					continue;
				}
				break;
			}
			int num3 = 107671612;
			long serializedValue = num._serializedValue;
			TraceRt.E1((num3), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_008f;
		}

		public static void BuildNormal(this DetailChess self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((DetailChess)(self)).BuildBuffCell();
				return;
			}
			TraceRt.E0((449797412));
			goto IL_002f;
		}

		public unsafe static void BuildNumeric(this DetailChess self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_003e;
			IL_003e:
			num = 2;
			goto IL_0009;
			IL_0009:
			CChess cChess = default;
			List<DetailChess> list = default;
			DetailChess current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					cChess = ((TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((DetailChess)(self)).ChessID));
					if (cChess != null)
					{
						goto IL_0083;
					}
					return;
				case 0:
				{
					PooledObject<List<DetailChess>> pooledObject = ListPool<DetailChess>.Get(out *(List<DetailChess>*)((UIntPtr)(&list)));
					try
					{
						switch (0)
						{
						default:
						{
							((DetailBoard)(((Entity)(self)).GetParent<DetailBoard>())).GetAllLinkedChess((DetailChess)(self), (List<DetailChess>)(list));
							int level = self.ChessInfo.level;
							(ExprUtility.Multiply((-1691519837), (0)));
							List<DetailChess>.Enumerator enumerator = list.GetEnumerator();
							try
							{
								while (true)
								{
									num = 2;
									while (true)
									{
										switch (num)
										{
										case 0:
											((DetailChess)(current)).SetNumericData((CChessInfo)(((CChessLevel)(((CChess)(cChess)).LevelList[level - (1)])).BaseInfo), (self.curBattleConf.TotalStar), (self.NumMultiple));
											break;
										default:
											current = enumerator.Current;
											if (TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(current)).type)) == (ECellType)(1))
											{
												num = 0;
												continue;
											}
											break;
										case 2:
											if (!enumerator.MoveNext())
											{
												return;
											}
											num = 1;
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
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				break;
				IL_0083:
				num = 0;
			}
			TraceRt.E0((141794000));
			goto IL_003e;
		}

		public static void AddSkill(this DetailChess self, int skillID, int level, IBlackboard extraArgs, EAgainstTag againstTag = EAgainstTag.Nan, EPSkillSourceType type = EPSkillSourceType.Chess, int srcID = 0)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_003e;
			IL_003e:
			num = 6;
			goto IL_000c;
			IL_000c:
			PassiveSkillInfo newSkill = default;
			CChess cChess = default;
			PassiveSkill passiveSkill = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					newSkill.tacticType = againstTag;
					newSkill.skillID = skillID;
					newSkill.level = level;
					newSkill.sourceType = type;
					newSkill.SourceID = srcID;
					newSkill.rarity = (ERarityType)(0);
					cChess = ((DetailChess)(self)).GetCfg();
					if (cChess != null)
					{
						num = 0;
						continue;
					}
					goto IL_0035;
				case 6:
				{
					BattleElementConf battleElementConf = null;
					passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((skillID), (level));
					if (passiveSkill != null)
					{
						num = 7;
						continue;
					}
					return;
				}
				case 2:
					if (self.curCharacterData != null)
					{
						num = 5;
						continue;
					}
					return;
				case 0:
					newSkill.rarity = ((CChess)(cChess)).Rarity;
					goto IL_0035;
				case 1:
				{
					BattleElementConf battleElementConf = new BattleElementConf(extraArgs, newSkill, passiveSkill, (self.curBattleConf.TotalCost));
					((BattleBuildConf)(self.curBattleConf)).TryAddSkill((BattleElementConf)(battleElementConf));
					return;
				}
				case 5:
				{
					BattleElementConf battleElementConf = new BattleElementConf(extraArgs, newSkill, passiveSkill, (self.curBattleConf.TotalCost));
					((BattleCharacterConf)(self.curCharacterData)).TryAddSkill((BattleElementConf)(battleElementConf));
					return;
				}
				case 4:
					{
						num = ((((PassiveSkill)(passiveSkill)).Type != (EPSkillType)2) ? 1 : 2);
						continue;
					}
					IL_0035:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E3((0x786DEA5D ^ 2057738839), (skillID), (level), (srcID));
			goto IL_003e;
		}

		public static CChess GetCfg(this DetailChess self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((DetailChess)(self)).ChessID));
			}
			TraceRt.E0((393026181));
			goto IL_0029;
		}

		public static bool HasTag(this DetailChess self, EChessTag tag)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<CChessTag>.Enumerator enumerator = ((CChess)(((DetailChess)(self)).GetCfg())).Tags.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0090:
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_006c;
							}
							if (((CChessTag)(enumerator.Current)).Tag == tag)
							{
								num = 1;
								continue;
							}
							goto IL_0090;
							continue;
							end_IL_006c:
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
				return 0 switch
				{
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
			}
			TraceRt.E0((214638450));
			goto IL_0040;
		}

		public static bool IsOnBuffCell(this DetailChess self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0037;
			IL_0037:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((DetailBoard)(((Entity)(self)).GetParent<DetailBoard>())).HasBuffCellInRange((self.pos), (self.size), (ECellBuff)(100000));
			}
			TraceRt.E0((358164089));
			goto IL_0037;
		}

		public static bool CheckBoardArea(this DetailChess self, EBoardArea area)
		{
			int num = 6;
			bool flag2 = default;
			bool flag = default;
			DetailBoard detailBoard = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				int num4;
				int num5;
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Or((flag2 ? 1 : 0), (flag ? 1 : 0)) != 0;
				case 8:
					num4 = ((self.pos.x + self.size.x == detailBoard.size.x) ? 1 : 0);
					goto IL_0290;
				case 14:
					return (byte)(0) != 0;
				default:
					detailBoard = ((Entity)(self)).GetParent<DetailBoard>();
					num = ((self.pos.x == 0) ? 5 : 8);
					break;
				case 5:
					num4 = 1;
					goto IL_0290;
				case 7:
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_029d;
				case 13:
					return (byte)(1) != 0;
				case 0:
					num5 = ((ExprUtility.Add((self.pos.y), (self.size.y)) == detailBoard.size.y) ? 1 : 0);
					goto IL_029d;
				case 11:
					flag2 = (byte)num3 != 0;
					num = ((self.pos.y != 0) ? 0 : 7);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((self.pos.x + self.pos.x + self.size.x != detailBoard.size.x) ? 10 : 9);
					break;
				case 15:
					return (byte)ExprUtility.And((flag2 ? 1 : 0), (flag ? 1 : 0)) != 0;
				case 9:
					return ExprUtility.Add((self.pos.y + self.pos.y), (self.size.y)) == detailBoard.size.y;
				case 4:
					return (flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 12:
					flag = (byte)num2 != 0;
					num = area switch
					{
						EBoardArea.NoEdge => (!flag2) ? 4 : 14, 
						EBoardArea.Corner => 15, 
						EBoardArea.Center => 2, 
						EBoardArea.Edge => 3, 
						EBoardArea.AllBoard => 13, 
						_ => 1, 
					};
					break;
				case 1:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0290:
					num3 = num4;
					num = 11;
					break;
					IL_029d:
					num2 = num5;
					num = 12;
					break;
				}
			}
		}

		public static bool CheckIpid(this DetailChess self, IPCharacterEnum ipid)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((self.curCharacterData.Info.ipid == ipid) ? 2 : 3);
					break;
				case 2:
					return (byte)(1) != 0;
				default:
					num = ((((DetailChess)(self)).type != (ECellType)(1)) ? 4 : 1);
					break;
				case 3:
					return ipid == (IPCharacterEnum)-1;
				case 4:
					return (byte)(0) != 0;
				}
			}
		}

		public static IPCharacterEnum GetIpid(this DetailChess self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return self.curCharacterData.Info.ipid;
				case 0:
					return (IPCharacterEnum)(0);
				}
				num = ((((DetailChess)(self)).type != (ECellType)(1)) ? 0 : 2);
			}
		}

		public static bool HasCellBuff(this DetailChess self, ECellBuff buff)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((DetailBoard)(((Entity)(self)).GetParent<DetailBoard>())).HasBuffCellInRange((self.pos), (self.size), (ECellBuff)((int)buff));
			}
			TraceRt.E0((436082216));
			goto IL_0031;
		}

		public static void GetCellBuff(this DetailChess self, List<ECellBuff> ret)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((DetailBoard)(((Entity)(self)).GetParent<DetailBoard>())).GetCellBuffInRange((List<ECellBuff>)(ret), (self.pos), (self.size));
				return;
			}
			TraceRt.E0((ExprUtility.Add((2087610355), (-1759564355))));
			goto IL_0021;
		}

		public static bool HasAnyTag(this DetailChess self, List<EChessTag> tags)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_006d;
			IL_006d:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((tags != null) ? 1 : 2);
					continue;
				case 1:
				{
					List<EChessTag>.Enumerator enumerator = tags.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00b4:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0084;
									}
									num = 2;
									continue;
								case 1:
									return (byte)(1) != 0;
								}
								EChessTag current = enumerator.Current;
								if (((DetailChess)(self)).HasTag((EChessTag)((int)current)))
								{
									num = 1;
									continue;
								}
								goto IL_00b4;
								continue;
								end_IL_0084:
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
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
				}
				break;
			}
			TraceRt.E0((501813906));
			goto IL_006d;
		}

		public static bool HasAllTag(this DetailChess self, List<EChessTag> tags)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_005b;
			IL_005b:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 3:
					num = ((tags == null) ? 0 : 1);
					continue;
				case 1:
				{
					List<EChessTag>.Enumerator enumerator = tags.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0099:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_007b;
								case 0:
									return (byte)(0) != 0;
								}
								EChessTag current = enumerator.Current;
								if (!((DetailChess)(self)).HasTag((EChessTag)((int)current)))
								{
									num = 0;
									continue;
								}
								goto IL_0099;
								continue;
								end_IL_007b:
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
					return 0 switch
					{
						_ => (byte)(1) != 0, 
					};
				}
				}
				break;
			}
			TraceRt.E0((475780111));
			goto IL_005b;
		}
	}
}
