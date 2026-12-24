namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	[FriendOf(typeof(BattleCommentaryVoiceComponent))]
	public static class BattleCommentaryVoiceComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_BattleCommentaryVoiceComponent_AwakeSystem : AwakeSystem<BattleCommentaryVoiceComponent>
		{
			protected override void Awake(BattleCommentaryVoiceComponent self)
			{
				BattleCommentaryVoiceComponentSystem.Awake((BattleCommentaryVoiceComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_BattleCommentaryVoiceComponent_DestroySystem : DestroySystem<BattleCommentaryVoiceComponent>
		{
			protected override void Destroy(BattleCommentaryVoiceComponent self)
			{
				BattleCommentaryVoiceComponentSystem.Destroy((BattleCommentaryVoiceComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this BattleCommentaryVoiceComponent self)
		{
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OnRoundEnd>)(new Action<Evt_OnRoundEnd>(self.OnRoundEnd)), (((byte)(0))) != 0);
		}

		[EntitySystem]
		private static void Destroy(this BattleCommentaryVoiceComponent self)
		{
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_OnRoundEnd>)(new Action<Evt_OnRoundEnd>(self.OnRoundEnd)));
		}

		public static void OnRoundEnd(this BattleCommentaryVoiceComponent self, Evt_OnRoundEnd evt)
		{
			self.CurrentRound = evt.RoundNum;
			((BattleCommentaryVoiceComponent)(self)).PlayBattleCommentaryVoice();
		}

		public static void PlayBattleCommentaryVoice(this BattleCommentaryVoiceComponent self)
		{
			int num = 12;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num4 = default;
			int num5 = default;
			CommentaryVoiceMatch commentaryVoiceMatch = default;
			int num6 = default;
			int num2 = default;
			int num3 = default;
			CDungeonConf cDungeonConf = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num4)).TeamId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00b5;
				case 6:
					num4 += 1;
					goto IL_00d9;
				case 0:
					Log.Info((string)(ZString.Format((string)("副本ID:{0}  回合{1} 未匹配上对应的解说语音"), (num5), (self.CurrentRound))));
					return;
				case 7:
					commentaryVoiceMatch = BattleCommentaryVoiceComponentSystem.FindMatchedVoiceConfig((BattleCommentaryVoiceComponent)(self), (num6), (BattleWorldSnapshot)(battleWorldSnapshot), (num2), (num3));
					num = ((commentaryVoiceMatch != null) ? 2 : 0);
					continue;
				case 13:
					if (num4 != num2)
					{
						num = 11;
						continue;
					}
					goto IL_00b5;
				case 3:
					num3 = num4;
					goto IL_0086;
				case 5:
					num5 = ((BattleWorldSnapshot)(battleWorldSnapshot)).BattleId;
					cDungeonConf = ((TbDungeonConf)(((Tables)(CfgManager.tables)).TbDungeonConf)).GetOrDefault((num5));
					if (cDungeonConf == null)
					{
						return;
					}
					num = 1;
					continue;
				case 9:
					num3 = -1;
					num4 = 0;
					goto IL_00d9;
				case 1:
					num6 = ((CDungeonConf)(cDungeonConf)).IntervalCommentary;
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId));
					if (num2 < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 9;
					continue;
				case 8:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId == 0)
					{
						return;
					}
					num = 5;
					continue;
				case 10:
					if (num3 < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 7;
					continue;
				case 4:
					if (num4 < ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount)
					{
						num = 13;
						continue;
					}
					goto IL_0086;
				case 2:
					{
						BattleCommentaryVoiceComponentSystem.PlayMatchedVoice((CommentaryVoiceMatch)(commentaryVoiceMatch), (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2))), (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num3))));
						return;
					}
					IL_00b5:
					num = 6;
					continue;
					IL_00d9:
					num = 4;
					continue;
					IL_0086:
					num = 10;
					continue;
				}
				Scene scene = ((Entity)(self)).DomainScene();
				TraceRt.ViewEnter((182429813));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				if (battleWorldSnapshot != null)
				{
					num = 8;
					continue;
				}
				return;
			}
		}

		private unsafe static CommentaryVoiceMatch FindMatchedVoiceConfig(this BattleCommentaryVoiceComponent self, int commentaryVoiceId, BattleWorldSnapshot snapshot, int myIndex, int opponentIndex)
		{
			int num = 0;
			CCommentaryVoice cCommentaryVoice = default;
			List<CommentaryVoiceMatch> list = default;
			CommentaryVoiceMatch current = default;
			while (true)
			{
				switch (num)
				{
				default:
					cCommentaryVoice = ((TbCommentaryVoice)(((Tables)(CfgManager.tables)).TbCommentaryVoice)).GetOrDefault((commentaryVoiceId));
					if (cCommentaryVoice == null)
					{
						return null;
					}
					break;
				case 1:
				{
					VGame.Core.Pool.PooledObject<List<CommentaryVoiceMatch>> pooledObject = VGame.Core.Pool.ListPool<CommentaryVoiceMatch>.Get(out *(List<CommentaryVoiceMatch>*)((UIntPtr)(&list)));
					try
					{
						switch (0)
						{
						default:
						{
							List<CommentaryVoiceMatch>.Enumerator enumerator = ((CCommentaryVoice)(cCommentaryVoice)).CommentaryVoiceMatchConditionList.GetEnumerator();
							try
							{
								while (true)
								{
									IL_014c:
									num = 4;
									while (true)
									{
										switch (num)
										{
										case 4:
											if (!enumerator.MoveNext())
											{
												goto end_IL_0098;
											}
											num = 5;
											continue;
										case 1:
											if (BattleCommentaryVoiceComponentSystem.MatchLineup((BattleWorldSnapshot)(snapshot), (myIndex), (((CommentaryVoiceMatch)(current)).SelfTeam), (CheckTeamType)((int)((CommentaryVoiceMatch)(current)).SelfTeamCheckType)))
											{
												num = 3;
												continue;
											}
											break;
										case 0:
											if (BattleCommentaryVoiceComponentSystem.MatchRound((BattleCommentaryVoiceComponent)(self), (CommentaryVoiceMatch)(current)))
											{
												num = 1;
												continue;
											}
											break;
										case 3:
											if (BattleCommentaryVoiceComponentSystem.MatchLineup((BattleWorldSnapshot)(snapshot), (opponentIndex), (((CommentaryVoiceMatch)(current)).EnemyTeam), (CheckTeamType)((int)((CommentaryVoiceMatch)(current)).EnemyTeamCheckType)))
											{
												num = 2;
												continue;
											}
											break;
										default:
											current = enumerator.Current;
											if (current != null)
											{
												num = 0;
												continue;
											}
											break;
										case 2:
											list.Add(current);
											break;
										}
										goto IL_014c;
										continue;
										end_IL_0098:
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
								_ => ((BattleCommentaryVoiceComponent)(self)).RandomWeight((List<CommentaryVoiceMatch>)(list)), 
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
				num = 1;
			}
		}

		public unsafe static CommentaryVoiceMatch RandomWeight(this BattleCommentaryVoiceComponent self, List<CommentaryVoiceMatch> commentaryVoiceMatches)
		{
			if (commentaryVoiceMatches != null)
			{
				int num = 0;
				List<int> list = default;
				int num4 = default;
				int num3 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						VGame.Core.Pool.PooledObject<List<int>> pooledObject = VGame.Core.Pool.ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
						try
						{
							switch (0)
							{
							default:
							{
								int num2 = 0;
								List<CommentaryVoiceMatch>.Enumerator enumerator = commentaryVoiceMatches.GetEnumerator();
								try
								{
									while (true)
									{
										IL_00a0:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 1:
												if (!enumerator.MoveNext())
												{
													goto end_IL_008f;
												}
												num = 0;
												continue;
											}
											CommentaryVoiceMatch current = enumerator.Current;
											num2 += ((CommentaryVoiceMatch)(current)).Weight;
											list.Add(((CommentaryVoiceMatch)(current)).Weight);
											goto IL_00a0;
											continue;
											end_IL_008f:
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
								num = 2;
								while (true)
								{
									switch (num)
									{
									default:
										num4 = UnityEngine.Random.Range((ExprUtility.Multiply((-1691519837), (0))), (num2));
										num3 = 0;
										goto IL_01af;
									case 0:
										num4 -= list[num3];
										num3 = ExprUtility.Add((num3), (1));
										goto IL_01af;
									case 1:
										num = ((num4 <= list[num3]) ? 3 : 0);
										break;
									case 3:
										{
											return commentaryVoiceMatches[num3];
										}
										IL_01af:
										num = 1;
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
					if (commentaryVoiceMatches.Count <= 0)
					{
						break;
					}
					num = 1;
				}
			}
			return null;
		}

		private static void PlayMatchedVoice(CommentaryVoiceMatch config, BattleWorldTeam myTeam, BattleWorldTeam opponentTeam)
		{
			int num = 1;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					int num2 = BattleCommentaryVoiceComponentSystem.CalcTeamHpPercent((myTeam));
					int num3 = BattleCommentaryVoiceComponentSystem.CalcTeamHpPercent((opponentTeam));
					text = BattleCommentaryVoiceComponentSystem.GetVoiceEventName((CommentaryVoiceMatch)(config), (num2), (num3));
					if (string.IsNullOrWhiteSpace(text))
					{
						return;
					}
					break;
				}
				case 0:
					((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(2), (string)(text), ((ulong)(0)), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
					return;
				}
				num = 0;
			}
		}

		private static string GetVoiceEventName(CommentaryVoiceMatch config, int myHpPercent, int opponentHpPercent)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((myHpPercent > opponentHpPercent) ? 1 : 0);
					break;
				case 0:
					num = ((myHpPercent >= opponentHpPercent) ? 3 : 2);
					break;
				case 1:
					return ((CommentaryVoiceMatch)(config)).AdvantageWwiseEventName;
				case 2:
					return ((CommentaryVoiceMatch)(config)).DisadvantageWwiseEventName;
				case 3:
					return ((CommentaryVoiceMatch)(config)).BalanceWwiseEventName;
				}
			}
		}

		private static int CalcTeamHpPercent(BattleWorldTeam team)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				case 0:
					return (int)(long)(((team.Hp) / (team.HpMax)) * ((-1148162845)));
				}
				num = ((team.HpMax) <= ((FP)(0)) ? 1 : 0);
			}
		}

		private unsafe static bool MatchLineup(BattleWorldSnapshot snapshot, int teamIndex, int[] configLineup, CheckTeamType checkTeamType)
		{
			int num;
			if (configLineup != null)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_00e9;
			IL_00e9:
			num = 9;
			goto IL_000c;
			IL_000c:
			int num6 = default;
			ref BattleWorldTeam reference = default;
			HashSet<int> hashSet = default;
			int num3 = default;
			int num5 = default;
			int num4 = default;
			int num2 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					num = ((num6 < configLineup.Length) ? 10 : 12);
					continue;
				case 12:
					return (byte)(1) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					num = (((uint)teamIndex >= (uint)((BattleWorldSnapshot)(snapshot)).TeamCount) ? 13 : 7);
					continue;
				case 3:
					num6 += 1;
					goto IL_0246;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					if (configLineup[0] != -1)
					{
						num = 5;
						continue;
					}
					goto IL_0175;
				case 8:
				{
					int num7 = BattleCommentaryVoiceComponentSystem.MemberConfig((BattleWorldSnapshot)(snapshot), in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (0));
					if (configLineup[0] != num7)
					{
						num = 0;
						continue;
					}
					goto IL_0175;
				}
				case 9:
					return configLineup != null;
				case 18:
					num = ((checkTeamType != (CheckTeamType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 2);
					continue;
				case 14:
					return (byte)(0) != 0;
				case 10:
					if (BattleCommentaryVoiceComponentSystem.MemberConfig((BattleWorldSnapshot)(snapshot), in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (num6)) != configLineup[num6])
					{
						num = 6;
						continue;
					}
					goto IL_00dd;
				case 2:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0246;
				case 11:
					if (checkTeamType != (CheckTeamType)2)
					{
						num = 8;
						continue;
					}
					goto IL_0175;
				case 6:
					if (configLineup[num6] != -1)
					{
						num = 14;
						continue;
					}
					goto IL_00dd;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					reference = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((teamIndex));
					num = ((configLineup.Length <= reference.MemberCount) ? 11 : 15);
					continue;
				case 1:
					{
						VGame.Core.Pool.PooledObject<HashSet<int>> pooledObject = VGame.Core.Pool.HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet)));
						try
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									num3 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_034f;
								case 9:
									num3 += 1;
									goto IL_034f;
								case 4:
									num5 += 1;
									goto IL_03a0;
								case 2:
									if (!((HashSet<int>)(hashSet)).Contains((num4)))
									{
										num = 1;
										break;
									}
									goto IL_04ac;
								case 6:
									if (num2 == configLineup[num4])
									{
										num = 2;
										break;
									}
									goto IL_04ac;
								case 13:
									if (configLineup[num5] == -1)
									{
										num = 7;
										break;
									}
									goto IL_03ff;
								case 8:
									if (num4 >= configLineup.Length)
									{
										goto IL_0331;
									}
									num = 6;
									break;
								case 11:
									((HashSet<int>)(hashSet)).Add((num5));
									goto IL_03f3;
								case 3:
									num5 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_03a0;
								case 12:
									num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
									goto IL_0494;
								case 7:
									if (!((HashSet<int>)(hashSet)).Contains((num5)))
									{
										num = 11;
										break;
									}
									goto IL_03ff;
								case 15:
									if (num5 < configLineup.Length)
									{
										num = 13;
										break;
									}
									goto IL_03f3;
								case 10:
									num = ((num3 < reference.MemberCount) ? 5 : 14);
									break;
								case 1:
									flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									((HashSet<int>)(hashSet)).Add((num4));
									goto IL_0331;
								case 5:
									num2 = BattleCommentaryVoiceComponentSystem.MemberConfig((BattleWorldSnapshot)(snapshot), in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (num3));
									flag = (byte)(0) != 0;
									num4 = 0;
									goto IL_0494;
								case 14:
									{
										return ((HashSet<int>)(hashSet)).Count == configLineup.Length;
									}
									IL_034f:
									num = 10;
									break;
									IL_04ac:
									num = 12;
									break;
									IL_0494:
									num = 8;
									break;
									IL_0331:
									if (!flag)
									{
										num = 3;
										break;
									}
									goto IL_03f3;
									IL_03a0:
									num = 15;
									break;
									IL_03f3:
									num = 9;
									break;
									IL_03ff:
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
					IL_0175:
					num = 18;
					continue;
					IL_0246:
					num = 16;
					continue;
					IL_00dd:
					num = 3;
					continue;
				}
				if (configLineup.Length == 0)
				{
					break;
				}
				num = 17;
			}
			goto IL_00e9;
		}

		private unsafe static int MemberConfig(BattleWorldSnapshot snapshot, in BattleWorldTeam team, int index)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 1:
					return result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num2)).ConfigId;
				}
				int num3 = ((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref team)), (index));
				num2 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((num3));
				num = ((num2 < ExprUtility.Multiply((-1691519837), (0))) ? 0 : 1);
			}
		}

		private static bool MatchRound(this BattleCommentaryVoiceComponent self, CommentaryVoiceMatch cfg)
		{
			return self.CurrentRound == ((CommentaryVoiceMatch)(cfg)).Round;
		}
	}
}
