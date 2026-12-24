namespace VGame.Function.Coach
{
	[FriendOf(typeof(CoachComponent))]
	public static class CoachComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_Coach_CoachComponent_ResetSystem : ResetSystem<CoachComponent>
		{
			protected override void Reset(CoachComponent self)
			{
				CoachComponentSystem.Reset((CoachComponent)(self));
			}
		}

		[CompilerGenerated]
		private sealed class <EnumerateActivePrivileges>d__10 : IEnumerable<ActivatePrivilegeInfo>, IEnumerable, IEnumerator<ActivatePrivilegeInfo>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private ActivatePrivilegeInfo <>2__current;

			private int <>l__initialThreadId;

			private CoachComponent self;

			public CoachComponent <>3__self;

			private List<ActivatePrivilegeInfo>.Enumerator <>7__wrap1;

			ActivatePrivilegeInfo IEnumerator<ActivatePrivilegeInfo>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <EnumerateActivePrivileges>d__10(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = <>1__state;
						if (num2 != -3)
						{
							break;
						}
						goto IL_0051;
					case 0:
						{
							if (num2 == ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								goto IL_0051;
							}
							return;
						}
						IL_0051:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((CoachComponentSystem.<EnumerateActivePrivileges>d__10)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 0;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = 1;
					int num2 = default;
					while (true)
					{
						switch (num)
						{
						case 3:
							return (byte)(0) != 0;
						case 8:
							return (byte)(0) != 0;
						case 5:
						{
							ActivatePrivilegeInfo current = <>7__wrap1.Current;
							<>2__current = current;
							<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
							return (byte)(1) != 0;
						}
						default:
							num2 = <>1__state;
							num = ((num2 == 0) ? 7 : 6);
							break;
						case 7:
							<>1__state = -1;
							if (self != null)
							{
								num = 4;
								break;
							}
							goto IL_0110;
						case 10:
							num = ((!<>7__wrap1.MoveNext()) ? 2 : 5);
							break;
						case 6:
							num = ((num2 != (1)) ? 3 : 9);
							break;
						case 9:
							<>1__state = -3;
							goto IL_00b5;
						case 0:
							<>7__wrap1 = self.ActivePrivileges.GetEnumerator();
							<>1__state = -3;
							goto IL_00b5;
						case 4:
							if (self.ActivePrivileges != null)
							{
								num = 0;
								break;
							}
							goto IL_0110;
						case 2:
							{
								((CoachComponentSystem.<EnumerateActivePrivileges>d__10)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)(0) != 0;
							}
							IL_00b5:
							num = 10;
							break;
							IL_0110:
							num = 8;
							break;
						}
					}
				}
				catch
				{
					//try-fault
					switch (0)
					{
					default:
						((IDisposable)(this)).Dispose();
						break;
					}
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<ActivatePrivilegeInfo> IEnumerable<ActivatePrivilegeInfo>.GetEnumerator()
			{
				<EnumerateActivePrivileges>d__10 obj = default;
								goto __obf_state_224_default;
				__obf_state_224_0:
					obj = new <EnumerateActivePrivileges>d__10(0);
					goto IL_004a;
				__obf_state_224_3:
					<>1__state = 0;
					obj = this;
					goto IL_004a;
				__obf_state_224_1:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_224_3;
					}
					goto IL_0071;
				__obf_state_224_default:
					if (<>1__state == -2)
					{
						goto __obf_state_224_1;
					}
					goto IL_0071;
				__obf_state_224_2:
					{
						obj.self = <>3__self;
						return obj;
					}
				IL_004a:
					goto __obf_state_224_2;
				IL_0071:
					goto __obf_state_224_0;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<ActivatePrivilegeInfo>)(this)).GetEnumerator();
			}
		}

		[EntitySystem]
		private static void Reset(this CoachComponent self)
		{
		}

		public static void SyncFromLogin(this CoachComponent self, RoleLoginCoachTowerInfoMsg info)
		{
			self.CoachLevel = ((RoleLoginCoachTowerInfoMsg)(info)).CoachLv;
			self.ActivePrivileges = ServerDataConverter.ToList((IEnumerable<PlayerCoachTowerEnablePrivilegeInfo>)(((RoleLoginCoachTowerInfoMsg)(info)).PrivilegeList), (Func<PlayerCoachTowerEnablePrivilegeInfo, ActivatePrivilegeInfo>)(new Func<PlayerCoachTowerEnablePrivilegeInfo, ActivatePrivilegeInfo>(GetActivatePrivilegeInfoFromServer)));
			self.TodaySupplyTimes = ((RoleLoginCoachTowerInfoMsg)(info)).TodaySupplyTimes;
			self.LastSupplyts = ((RoleLoginCoachTowerInfoMsg)(info)).LastSupplyTs;
			self.SupplyDeliverTime = ((RoleLoginCoachTowerInfoMsg)(info)).SupplyDeliveryTime;
			((CoachComponent)(self)).SetSupplyRedDot();
			((CoachComponent)(self)).IsShowPrivilegeRedDot();
		}

		private static ActivatePrivilegeInfo GetActivatePrivilegeInfoFromServer(PlayerCoachTowerEnablePrivilegeInfo info)
		{
			return new ActivatePrivilegeInfo
			{
				PrivilegeID = ((PlayerCoachTowerEnablePrivilegeInfo)(info)).PrivilegeId,
				Effect = ((PlayerCoachTowerEnablePrivilegeInfo)(info)).Effect,
				NextEnableTs = ((PlayerCoachTowerEnablePrivilegeInfo)(info)).NextEnableTs
			};
		}

		internal static void SyncFromCoachTowerMainInfo(this CoachComponent self, ZoneCoachTowerMainInfoResp info)
		{
			switch (0)
			{
			}
			self.CoachLevel = ((ZoneCoachTowerMainInfoResp)(info)).CoachLv;
			self.TodaySupplyTimes = ((ZoneCoachTowerMainInfoResp)(info)).TodaySupplyTimes;
			self.LastSupplyts = ((ZoneCoachTowerMainInfoResp)(info)).LastSupplyTs;
			self.SupplyDeliverTime = ((ZoneCoachTowerMainInfoResp)(info)).SupplyDeliveryTime;
			self.ActivePrivileges = new List<ActivatePrivilegeInfo>();
			using (IEnumerator<ZoneCoachTowerPrivilegeInfo> enumerator = ((ZoneCoachTowerMainInfoResp)(info)).PrivilegeList.GetEnumerator())
			{
				ZoneCoachTowerPrivilegeInfo current = default;
				while (true)
				{
					IL_00fc:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						default:
							current = enumerator.Current;
							if (((ZoneCoachTowerPrivilegeInfo)(current)).IsEnable)
							{
								num = 2;
								continue;
							}
							break;
						case 2:
							self.ActivePrivileges.Add(new ActivatePrivilegeInfo
							{
								PrivilegeID = ((ZoneCoachTowerPrivilegeInfo)(current)).PrivilegeId,
								Effect = ((ZoneCoachTowerPrivilegeInfo)(current)).Effect,
								NextEnableTs = ((ZoneCoachTowerPrivilegeInfo)(current)).NextEnableTs
							});
							break;
						case 1:
							if (enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							goto end_IL_0085;
						}
						goto IL_00fc;
						continue;
						end_IL_0085:
						break;
					}
					break;
				}
			}
			switch (0)
			{
			}
			((CoachComponent)(self)).SetSupplyRedDot();
			((CoachComponent)(self)).IsShowPrivilegeRedDot();
		}

		internal static void UpdateActivePrivilege(this CoachComponent self, ZoneCoachTowerPrivilegeInfo info)
		{
			if (info == null)
			{
				return;
			}
			int num = 4;
			ActivatePrivilegeInfo activatePrivilegeInfo = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					self.ActivePrivileges.Add(activatePrivilegeInfo);
					goto IL_0285;
				case 8:
					num = ((num3 < 0) ? 7 : 12);
					break;
				case 9:
					self.ActivePrivileges = new List<ActivatePrivilegeInfo>();
					goto IL_007b;
				case 2:
					num = ((self.ActivePrivileges[num2].PrivilegeID == ((ZoneCoachTowerPrivilegeInfo)(info)).PrivilegeId) ? 18 : 16);
					break;
				case 12:
					self.ActivePrivileges[num3] = activatePrivilegeInfo;
					goto IL_0285;
				case 5:
					if (num3 >= 0)
					{
						num = 14;
						break;
					}
					goto IL_00b7;
				case 10:
					Log.LogError((string)("[Coach] 已开启特权缺少效果 privilegeId={0}"), (((ZoneCoachTowerPrivilegeInfo)(info)).PrivilegeId));
					goto IL_0285;
				case 13:
					num = (((ZoneCoachTowerPrivilegeInfo)(info)).IsEnable ? 6 : 11);
					break;
				case 3:
					num3 = -1;
					num2 = 0;
					goto IL_0149;
				default:
					if (self.ActivePrivileges == null)
					{
						num = 9;
						break;
					}
					goto IL_007b;
				case 11:
					if (num3 >= 0)
					{
						num = 1;
						break;
					}
					goto IL_0285;
				case 1:
					self.ActivePrivileges.RemoveAt(num3);
					goto IL_0285;
				case 14:
					activatePrivilegeInfo.Effect = self.ActivePrivileges[num3].Effect;
					goto IL_00b7;
				case 18:
					num3 = num2;
					goto IL_0062;
				case 15:
					num = ((activatePrivilegeInfo.Effect == null) ? 10 : 8);
					break;
				case 6:
					activatePrivilegeInfo = new ActivatePrivilegeInfo
					{
						PrivilegeID = ((ZoneCoachTowerPrivilegeInfo)(info)).PrivilegeId,
						Effect = ((ZoneCoachTowerPrivilegeInfo)(info)).Effect,
						NextEnableTs = ((ZoneCoachTowerPrivilegeInfo)(info)).NextEnableTs
					};
					if (activatePrivilegeInfo.Effect == null)
					{
						num = 5;
						break;
					}
					goto IL_00b7;
				case 16:
					num2 += 1;
					goto IL_0149;
				case 17:
					if (num2 < self.ActivePrivileges.Count)
					{
						num = 2;
						break;
					}
					goto IL_0062;
				case 0:
					{
						((CoachComponent)(self)).SetSupplyRedDot();
						((CoachComponent)(self)).IsShowPrivilegeRedDot();
						return;
					}
					IL_00b7:
					num = 15;
					break;
					IL_0062:
					num = 13;
					break;
					IL_0285:
					num = 0;
					break;
					IL_0149:
					num = 17;
					break;
					IL_007b:
					num = 3;
					break;
				}
			}
		}

		internal static void UpdateActivePrivileges(this CoachComponent self, IList<CoachPrivilegeData> privileges)
		{
			if (privileges == null)
			{
				return;
			}
			int num = 2;
			CoachPrivilegeData current = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					self.ActivePrivileges.Clear();
					goto IL_0044;
				case 1:
					self.ActivePrivileges = new List<ActivatePrivilegeInfo>();
					goto IL_0044;
				default:
					num = ((self.ActivePrivileges != null) ? 3 : 1);
					break;
				case 0:
					{
						using (IEnumerator<CoachPrivilegeData> enumerator = privileges.GetEnumerator())
						{
							while (true)
							{
								IL_00eb:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 0:
										self.ActivePrivileges.Add(new ActivatePrivilegeInfo
										{
											PrivilegeID = current.ID,
											Effect = current.Effect,
											NextEnableTs = current.NextEnableTimestamp,
											NeedCount = current.NeedCount
										});
										break;
									default:
										current = enumerator.Current;
										if (current.IsEnabled)
										{
											num = 0;
											continue;
										}
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_007c;
									}
									goto IL_00eb;
									continue;
									end_IL_007c:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						}
						((CoachComponent)(self)).SetSupplyRedDot();
						((CoachComponent)(self)).IsShowPrivilegeRedDot();
						return;
					}
					IL_0044:
					num = 0;
					break;
				}
			}
		}

		public static int ApplyProtocolCardExpGainBoost(this CoachComponent self, int baseExp)
		{
			int num2 = default;
						goto __obf_state_225_default;
			__obf_state_225_0:
				num2 = CoachComponentSystem.GetActiveProtocolCardExpGainAddPoint((CoachComponent)(self));
				if (num2 > 0)
				{
					goto __obf_state_225_1;
				}
				return baseExp;
			__obf_state_225_default:
				if (baseExp <= 0)
				{
					return baseExp;
				}
				goto __obf_state_225_0;
			__obf_state_225_1:
				return (int)((long)baseExp * (long)(10000 + num2) / 10000);


		}

		private static int GetActiveProtocolCardExpGainAddPoint(this CoachComponent self)
		{
			int num;
			if (self != null)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_0035;
			IL_0035:
			num = 4;
			goto IL_000c;
			IL_000c:
			Scene scene = default;
			long num3 = default;
			ZoneSession zoneSession = default;
			object obj2 = default;
			Cfg.Coach.ProtocolCardExpGainBoost protocolCardExpGainBoost = default;
			ActivatePrivilegeInfo current = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = null;
					goto IL_00f9;
				case 5:
				{
					Scene scene2 = ((Entity)(self)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 0;
					}
					else
					{
						scene = scene2;
						num = 7;
					}
					continue;
				}
				case 6:
					num3 = (long)((ServerTimeClock)(((ZoneSession)(zoneSession)).ServerTimeClock)).GetServerTime();
					goto IL_003e;
				case 4:
					return 0;
				case 1:
					zoneSession = (ZoneSession)obj2;
					num3 = 0;
					if (zoneSession != null)
					{
						num = 6;
						continue;
					}
					goto IL_003e;
				case 7:
					obj = ((Entity)(scene)).GetComponent<ZoneSession>();
					goto IL_00f9;
				case 2:
					{
						int num2 = ExprUtility.Multiply((-1691519837), (0));
						List<ActivatePrivilegeInfo>.Enumerator enumerator = self.ActivePrivileges.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										protocolCardExpGainBoost = ((Cfg.Coach.CoachEvaluationPrivilegeBase)(current.Effect)).ProtocolCardExpGainBoost;
										if (protocolCardExpGainBoost != null)
										{
											num = 6;
											continue;
										}
										break;
									case 6:
										if (((Cfg.Coach.ProtocolCardExpGainBoost)(protocolCardExpGainBoost)).AddPoint > 0)
										{
											num = 4;
											continue;
										}
										break;
									case 4:
										num2 += ((Cfg.Coach.ProtocolCardExpGainBoost)(protocolCardExpGainBoost)).AddPoint;
										break;
									case 8:
										if (current.NextEnableTs > num3)
										{
											break;
										}
										goto IL_01b8;
									case 7:
										if (num3 > 0)
										{
											num = 8;
											continue;
										}
										goto IL_01b8;
									case 1:
										if (current.Effect != null)
										{
											num = 3;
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
									case 0:
										if (enumerator.MoveNext())
										{
											num = 5;
											continue;
										}
										return num2;
									case 3:
										{
											if (((Cfg.Coach.CoachEvaluationPrivilegeBase)(current.Effect)).ValueCase == (Cfg.Coach.CoachEvaluationPrivilegeBase.ValueOneofCase)8)
											{
												num = 7;
												continue;
											}
											break;
										}
										IL_01b8:
										num = 2;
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
					IL_00f9:
					obj2 = obj;
					num = 1;
					continue;
					IL_003e:
					num = 2;
					continue;
				}
				if (self.ActivePrivileges == null)
				{
					break;
				}
				num = 5;
			}
			goto IL_0035;
		}

		public static int ApplyQuickChallengeTimeReduction(this CoachComponent self, int durationMinutes)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_226_default;
			__obf_state_226_default:
				if (durationMinutes > 0)
				{
					goto __obf_state_226_3;
				}
				return durationMinutes;
			__obf_state_226_2:
				num2 = durationMinutes * 60 - num3;
				if (num2 > 0)
				{
					goto __obf_state_226_0;
				}
				return durationMinutes;
			__obf_state_226_3:
				num3 = CoachComponentSystem.GetActiveQuickChallengeReduceSeconds((CoachComponent)(self));
				if (num3 <= 0)
				{
					return durationMinutes;
				}
				goto __obf_state_226_2;
			__obf_state_226_0:
				return (num2 + (0x7D30D9B4 ^ 2100353423)) / 60;


		}

		private static int GetActiveQuickChallengeReduceSeconds(this CoachComponent self)
		{
			int num;
			if (self != null)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_00d0;
			IL_00d0:
			num = 1;
			goto IL_000c;
			IL_000c:
			long num3 = default;
			ZoneSession zoneSession = default;
			Scene scene = default;
			object obj = default;
			ActivatePrivilegeInfo current = default;
			Cfg.Coach.QuickChallengeTimeReduction quickChallengeTimeReduction = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 7:
					num3 = (long)((ServerTimeClock)(((ZoneSession)(zoneSession)).ServerTimeClock)).GetServerTime();
					goto IL_00aa;
				case 3:
				{
					Scene scene2 = ((Entity)(self)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 0;
					}
					else
					{
						scene = scene2;
						num = 2;
					}
					continue;
				}
				case 0:
					obj2 = null;
					goto IL_0102;
				case 1:
					return 0;
				case 2:
					obj2 = ((Entity)(scene)).GetComponent<ZoneSession>();
					goto IL_0102;
				case 4:
					zoneSession = (ZoneSession)obj;
					num3 = 0;
					if (zoneSession != null)
					{
						num = 7;
						continue;
					}
					goto IL_00aa;
				case 6:
					{
						int num2 = 0;
						List<ActivatePrivilegeInfo>.Enumerator enumerator = self.ActivePrivileges.GetEnumerator();
						try
						{
							while (true)
							{
								num = 3;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 2;
											continue;
										}
										break;
									case 5:
										if (current.NextEnableTs > num3)
										{
											break;
										}
										goto IL_0193;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 4;
											continue;
										}
										return num2;
									case 6:
										if (((Cfg.Coach.CoachEvaluationPrivilegeBase)(current.Effect)).ValueCase == (Cfg.Coach.CoachEvaluationPrivilegeBase.ValueOneofCase)(10))
										{
											num = 0;
											continue;
										}
										break;
									case 8:
										num2 += ((Cfg.Coach.QuickChallengeTimeReduction)(quickChallengeTimeReduction)).AddPoint;
										break;
									case 2:
										if (current.Effect != null)
										{
											num = 6;
											continue;
										}
										break;
									case 7:
										quickChallengeTimeReduction = ((Cfg.Coach.CoachEvaluationPrivilegeBase)(current.Effect)).QuickChallengeTimeReduction;
										if (quickChallengeTimeReduction != null)
										{
											num = 1;
											continue;
										}
										break;
									case 0:
										if (num3 > 0)
										{
											num = 5;
											continue;
										}
										goto IL_0193;
									case 1:
										{
											if (((Cfg.Coach.QuickChallengeTimeReduction)(quickChallengeTimeReduction)).AddPoint > ExprUtility.Multiply((-1691519837), (0)))
											{
												num = 8;
												continue;
											}
											break;
										}
										IL_0193:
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
					IL_00aa:
					num = 6;
					continue;
					IL_0102:
					obj = obj2;
					num = 4;
					continue;
				}
				if (self.ActivePrivileges != null)
				{
					num = 3;
					continue;
				}
				break;
			}
			goto IL_00d0;
		}

		[IteratorStateMachine(typeof(<EnumerateActivePrivileges>d__10))]
		public static IEnumerable<ActivatePrivilegeInfo> EnumerateActivePrivileges(this CoachComponent self)
		{
			return new <EnumerateActivePrivileges>d__10(-2)
			{
				<>3__self = self
			};
		}

		public static int GetCoachLevel(this CoachComponent self)
		{
			return self.CoachLevel;
		}

		public static long GetLastSupplyTime(this CoachComponent self)
		{
			return self.LastSupplyts;
		}

		public static void SetLastSupplyTime(this CoachComponent self, long lastSupplyTs)
		{
			self.LastSupplyts = lastSupplyTs;
		}

		public static bool TryGetLastMatchResult(this CoachComponent self, out EnumFightResult result)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).GetIntAccountPref((string)("CoachLastFightResult"), (ExprUtility.Multiply((-1691519837), (0))));
					num = ((num2 == 0) ? 4 : 0);
					continue;
				case 3:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					result = (EnumFightResult)num2;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				result = (EnumFightResult)(0);
				LocalStorageComponent localStorageComponent = ((Entity)(self)).LocalStorageComp();
				int num3 = ((LocalStorageComponent)(localStorageComponent)).GetIntAccountPref((string)("CoachChallengeLevel"), (ExprUtility.Multiply((-1691519837), (0))));
				int num4 = ((LocalStorageComponent)(localStorageComponent)).GetIntAccountPref((string)("CoachMaxLevel"), (ExprUtility.Multiply((-1691519837), (0))));
				num = ((num3 >= num4) ? 2 : 3);
			}
		}

		public static void SetLastMatchResult(this CoachComponent self, EnumFightResult result)
		{
			((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).SetIntAccountPref((string)("CoachLastFightResult"), ((int)result), (string)("default"));
		}

		public static void SetMatchChallengeLevel(this CoachComponent self, int challengeLevel, int maxLevel)
		{
			((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).SetIntAccountPref((string)("CoachChallengeLevel"), (challengeLevel), (string)("default"));
			((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).SetIntAccountPref((string)("CoachMaxLevel"), (maxLevel), (string)("default"));
		}

		public static void ClearLastMatchResultCache(this CoachComponent self)
		{
			((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).DeleteAccountPref((string)("CoachLastFightResult"));
			((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).DeleteAccountPref((string)("CoachChallengeLevel"));
			((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).DeleteAccountPref((string)("CoachMaxLevel"));
		}

		public static void IsShowPrivilegeRedDot(this CoachComponent self)
		{
			int num = 3;
			List<ActivatePrivilegeInfo> list = default;
			int num6 = default;
			cfg.Coach.CCoachLevel cCoachLevel = default;
			int num7 = default;
			int num8 = default;
			int num4 = default;
			int num2 = default;
			List<cfg.Coach.CCoachPrivilege> list2 = default;
			Evt_SetRedDotCount evt_SetRedDotCount = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 2:
					num5 = list.Count;
					goto IL_02b5;
				case 7:
					num5 = 0;
					goto IL_02b5;
				case 5:
				{
					num6 = ((cfg.Coach.CCoachLevel)(cCoachLevel)).MaxPrivilegePoint;
					num7 = ((cfg.Coach.CCoachLevel)(cCoachLevel)).MaxActivateCount;
					List<ActivatePrivilegeInfo> activePrivileges = self.ActivePrivileges;
					if (activePrivileges == null)
					{
						list = activePrivileges;
						num = 7;
					}
					else
					{
						list = activePrivileges;
						num = 2;
					}
					continue;
				}
				case 9:
					cCoachLevel = ((cfg.Coach.TbCoachLevel)(((Tables)(CfgManager.tables)).TbCoachLevel)).GetOrDefault((self.CoachLevel));
					num = ((cCoachLevel == null) ? 8 : 6);
					continue;
				case 4:
					num8 = num4;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					list2 = ((cfg.Coach.TbCoachPrivilege)(((Tables)(CfgManager.tables)).TbCoachPrivilege)).DataList;
					if (num8 > 0)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
				{
					EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
					Scene scene2 = ((Entity)(self)).ClientScene();
					evt_SetRedDotCount = new Evt_SetRedDotCount
					{
						Key = (29),
						Count = ExprUtility.Multiply((-1691519837), (0))
					};
					Evt_SetRedDotCount evt_SetRedDotCount3 = evt_SetRedDotCount;
					TraceRt.ViewEnter((376023287));
					((EventSystem)(eventSystem2)).Publish((Scene)(scene2), (evt_SetRedDotCount3));
					TraceRt.ViewExit();
					return;
				}
				case 8:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(self)).ClientScene();
					evt_SetRedDotCount = new Evt_SetRedDotCount
					{
						Key = (29),
						Count = 0
					};
					Evt_SetRedDotCount evt_SetRedDotCount2 = evt_SetRedDotCount;
					TraceRt.ViewEnter((143717358));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_SetRedDotCount2));
					TraceRt.ViewExit();
					return;
				}
				default:
					if (!((FunctionUnlockComponent)(((Entity)(self)).FunctionUnlockComp())).IsSystemUnlocked((ESystemType)(ExprUtility.Add((2138361805), (-2138361779)))))
					{
						return;
					}
					num = 9;
					continue;
				case 6:
				{
					int num3 = ((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).GetIntAccountPref((string)("CoachLastShowRedPrivilegeCount"), (0));
					num = ((((cfg.Coach.CCoachLevel)(cCoachLevel)).MaxActivateCount <= num3) ? 1 : 5);
					continue;
				}
				case 0:
					{
						List<ActivatePrivilegeInfo>.Enumerator enumerator = self.ActivePrivileges.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0301:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_02dc;
										}
										num = 0;
										continue;
									}
									ActivatePrivilegeInfo current = enumerator.Current;
									cfg.Coach.CCoachPrivilege cCoachPrivilege = ((cfg.Coach.TbCoachPrivilege)(((Tables)(CfgManager.tables)).TbCoachPrivilege)).Get((current.PrivilegeID));
									num2 = ExprUtility.Add((num2), (((cfg.Coach.CCoachPrivilege)(cCoachPrivilege)).PrivilegePointCost));
									goto IL_0301;
									continue;
									end_IL_02dc:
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
					IL_02b5:
					num4 = num5;
					num = 4;
					continue;
				}
				break;
			}
			num = 2;
			int num9 = default;
			int num10 = default;
			bool flag = default;
			cfg.Coach.CCoachPrivilege current2 = default;
			bool flag2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num9 > 0)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num9 = ExprUtility.Subtract((num6), (num2));
					num10 = ExprUtility.Subtract((num7), (num8));
					flag = (byte)(0) != 0;
					if (num10 > 0)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
				{
					List<cfg.Coach.CCoachPrivilege>.Enumerator enumerator2 = list2.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0595:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (num10 > 0)
									{
										num = 1;
										continue;
									}
									break;
								default:
									if (num9 >= ((cfg.Coach.CCoachPrivilege)(current2)).PrivilegePointCost)
									{
										num = 0;
										continue;
									}
									break;
								case 3:
									if (!enumerator2.MoveNext())
									{
										goto end_IL_0553;
									}
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 2:
											goto IL_047e;
										case 1:
											goto IL_0498;
										}
										current2 = enumerator2.Current;
										if (((cfg.Coach.CCoachPrivilege)(current2)).UnlockCoachLevel > self.CoachLevel)
										{
											break;
										}
										num = 2;
										continue;
										IL_0498:
										List<ActivatePrivilegeInfo>.Enumerator enumerator = self.ActivePrivileges.GetEnumerator();
										try
										{
											while (true)
											{
												IL_04c3:
												num = 0;
												while (true)
												{
													switch (num)
													{
													case 1:
														flag2 = (byte)(1) != 0;
														goto end_IL_04ae;
													case 0:
														if (!enumerator.MoveNext())
														{
															goto end_IL_04ae;
														}
														num = 2;
														continue;
													}
													ActivatePrivilegeInfo current3 = enumerator.Current;
													if (((cfg.Coach.CCoachPrivilege)(current2)).ID == current3.PrivilegeID)
													{
														num = 1;
														continue;
													}
													goto IL_04c3;
													continue;
													end_IL_04ae:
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
										goto IL_058f;
										IL_047e:
										flag2 = (byte)(0) != 0;
										if (self.ActivePrivileges != null)
										{
											num = 1;
											continue;
										}
										goto IL_058f;
										IL_058f:
										if (flag2)
										{
											break;
										}
										goto IL_05cd;
									}
									break;
								case 1:
									{
										flag = (byte)(1) != 0;
										goto end_IL_0553;
									}
									IL_05cd:
									num = 2;
									continue;
								}
								goto IL_0595;
								continue;
								end_IL_0553:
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
			num = 3;
			EventSystem eventSystem6 = default;
			Scene scene6 = default;
			ref Evt_SetRedDotCount reference3 = default;
			EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_SetRedDotCount reference = default;
			int count = default;
			while (true)
			{
				EventSystem eventSystem5;
				Scene scene5;
				ref Evt_SetRedDotCount reference2;
				int num11;
				switch (num)
				{
				case 2:
					eventSystem5 = eventSystem6;
					scene5 = scene6;
					reference2 = ref reference3;
					num11 = 1;
					goto IL_06bc;
				case 1:
					eventSystem5 = eventSystem6;
					scene5 = scene6;
					reference2 = ref reference3;
					num11 = 0;
					goto IL_06bc;
				case 0:
					{
						EventSystem eventSystem3 = eventSystem4;
						Scene scene3 = scene4;
						reference.Count = count;
						Evt_SetRedDotCount evt_SetRedDotCount4 = evt_SetRedDotCount;
						TraceRt.ViewEnter((91688497));
						((EventSystem)(eventSystem3)).Publish((Scene)(scene3), (evt_SetRedDotCount4));
						TraceRt.ViewExit();
						return;
					}
					IL_06bc:
					count = num11;
					reference = ref reference2;
					scene4 = scene5;
					eventSystem4 = eventSystem5;
					num = 0;
					continue;
				}
				EventSystem eventSystem7 = Singleton<EventSystem>.Instance;
				Scene scene7 = ((Entity)(self)).ClientScene();
				evt_SetRedDotCount = new Evt_SetRedDotCount
				{
					Key = ExprUtility.Xor((886044102), (886044123))
				};
				if (!flag)
				{
					reference3 = ref evt_SetRedDotCount;
					scene6 = scene7;
					eventSystem6 = eventSystem7;
					num = 1;
				}
				else
				{
					reference3 = ref evt_SetRedDotCount;
					scene6 = scene7;
					eventSystem6 = eventSystem7;
					num = 2;
				}
			}
		}

		public static bool SetSupplyRedDot(this CoachComponent self)
		{
			int num = 1;
			ZoneSession zoneSession = default;
			int num5 = default;
			long num3 = default;
			ActivatePrivilegeInfo current = default;
			int num6 = default;
			Cfg.Coach.SupplyDeliveryLimitIncrease supplyDeliveryLimitIncrease = default;
			int num7 = default;
			int num8 = default;
			while (true)
			{
				long num11;
				switch (num)
				{
				case 4:
					zoneSession = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<ZoneSession>();
					num = ((zoneSession == null) ? 2 : 5);
					continue;
				case 5:
					num11 = (long)((ServerTimeClock)(((ZoneSession)(zoneSession)).ServerTimeClock)).GetServerTime();
					goto IL_0142;
				case 7:
					num5 = 0;
					if (self.ActivePrivileges != null)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((!((FunctionUnlockComponent)(((Entity)(self)).FunctionUnlockComp())).IsSystemUnlocked((ESystemType)(26))) ? 0 : 7);
					continue;
				case 3:
					if (self.ActivePrivileges.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					num11 = 0;
					goto IL_0142;
				case 6:
					{
						long num2 = num3;
						List<ActivatePrivilegeInfo>.Enumerator enumerator = self.ActivePrivileges.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0265:
								num = 2;
								while (true)
								{
									int num9;
									int num10;
									switch (num)
									{
									case 5:
										if (current.NextEnableTs > num2)
										{
											break;
										}
										goto IL_01a6;
									default:
										current = enumerator.Current;
										if (((Cfg.Coach.CoachEvaluationPrivilegeBase)(current.Effect)).ValueCase == (Cfg.Coach.CoachEvaluationPrivilegeBase.ValueOneofCase)3)
										{
											num = 1;
											continue;
										}
										break;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0169;
										}
										num = 7;
										continue;
									case 1:
										if (num2 > 0)
										{
											num = 5;
											continue;
										}
										goto IL_01a6;
									case 0:
										num9 = num6;
										num10 = ((Cfg.Coach.SupplyDeliveryLimitIncrease)(supplyDeliveryLimitIncrease)).AddPoint;
										goto IL_028d;
									case 3:
										num9 = num6;
										num10 = ExprUtility.Xor((-2097817526), (-2097817525));
										goto IL_028d;
									case 4:
										num5 = num7 + num8;
										break;
									case 6:
										{
											supplyDeliveryLimitIncrease = ((Cfg.Coach.CoachEvaluationPrivilegeBase)(current.Effect)).SupplyDeliveryLimitIncrease;
											int num4 = num5;
											if (supplyDeliveryLimitIncrease == null)
											{
												num6 = num4;
												num = 3;
											}
											else
											{
												num6 = num4;
												num = 0;
											}
											continue;
										}
										IL_028d:
										num8 = num10;
										num7 = num9;
										num = 4;
										continue;
										IL_01a6:
										num = 6;
										continue;
									}
									goto IL_0265;
									continue;
									end_IL_0169:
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
					IL_0142:
					num3 = num11;
					num = 6;
					continue;
				}
				break;
			}
			num = 1;
			while (true)
			{
				switch (num)
				{
				case 8:
				{
					EventSystem eventSystem4 = Singleton<EventSystem>.Instance;
					Scene scene4 = ((Entity)(self)).ClientScene();
					Evt_SetRedDotCount evt_SetRedDotCount4 = new Evt_SetRedDotCount
					{
						Key = ExprUtility.Xor((597055633), (597055631)),
						Count = 0
					};
					TraceRt.ViewEnter((226373075));
					((EventSystem)(eventSystem4)).Publish((Scene)(scene4), (evt_SetRedDotCount4));
					TraceRt.ViewExit();
					return (byte)(1) != 0;
				}
				case 7:
				{
					long num12 = self.LastSupplyts + self.SupplyDeliverTime;
					long num13 = (long)((ServerTimeClock)(((ZoneSession)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<ZoneSession>())).ServerTimeClock)).GetServerTime();
					num = ((num12 - num13 > 60) ? 0 : 2);
					break;
				}
				case 6:
				{
					EventSystem eventSystem5 = Singleton<EventSystem>.Instance;
					Scene scene5 = ((Entity)(self)).ClientScene();
					Evt_SetRedDotCount evt_SetRedDotCount5 = new Evt_SetRedDotCount
					{
						Key = (0x23965891 ^ 597055631),
						Count = 0
					};
					TraceRt.ViewEnter((331249334));
					((EventSystem)(eventSystem5)).Publish((Scene)(scene5), (evt_SetRedDotCount5));
					TraceRt.ViewExit();
					return (byte)(0) != 0;
				}
				case 4:
					num = ((self.LastSupplyts <= 0) ? 8 : 7);
					break;
				default:
					num = ((num5 > 0) ? 5 : 6);
					break;
				case 0:
				{
					EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
					Scene scene3 = ((Entity)(self)).ClientScene();
					Evt_SetRedDotCount evt_SetRedDotCount3 = new Evt_SetRedDotCount
					{
						Key = (0x23965891 ^ 597055631),
						Count = 0
					};
					TraceRt.ViewEnter((493147848));
					((EventSystem)(eventSystem3)).Publish((Scene)(scene3), (evt_SetRedDotCount3));
					TraceRt.ViewExit();
					return (byte)(1) != 0;
				}
				case 3:
				{
					EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
					Scene scene2 = ((Entity)(self)).ClientScene();
					Evt_SetRedDotCount evt_SetRedDotCount2 = new Evt_SetRedDotCount
					{
						Key = (0x23965891 ^ 597055631),
						Count = ExprUtility.Multiply((-1691519837), (0))
					};
					TraceRt.ViewEnter((126233882));
					((EventSystem)(eventSystem2)).Publish((Scene)(scene2), (evt_SetRedDotCount2));
					TraceRt.ViewExit();
					return (byte)(0) != 0;
				}
				case 5:
					num = ((self.TodaySupplyTimes >= num5) ? 3 : 4);
					break;
				case 2:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(self)).ClientScene();
					Evt_SetRedDotCount evt_SetRedDotCount = new Evt_SetRedDotCount
					{
						Key = (0x23965891 ^ 597055631),
						Count = (1)
					};
					TraceRt.ViewEnter((456010086));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_SetRedDotCount));
					TraceRt.ViewExit();
					return (byte)(1) != 0;
				}
				}
			}
		}

		public static CoachComponent CoachComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).SystemDomainComp())).GetComponent<CoachComponent>();
		}

		public static void AssembleDomainComponents(this CoachComponent self)
		{
			((Entity)(self)).GetOrAddComponent<CoachRunningComponent>();
		}

		public static void DisassembleDomainComponents(this CoachComponent self)
		{
			((Entity)(self)).RemoveComponent<CoachRunningComponent>();
		}

		public static void RollbackDomainComponents(this CoachComponent self)
		{
			((Entity)(self)).RemoveComponent<CoachRunningComponent>();
		}

		public static CoachNetworkComponent NetworkComp(this CoachComponent self)
		{
			return ((Entity)(self)).GetComponent<CoachNetworkComponent>();
		}

		public static CoachRunningComponent RunningComp(this CoachComponent self)
		{
			return ((Entity)(self)).GetComponent<CoachRunningComponent>();
		}

		public static CoachComponent CoachComp(this CoachNetworkComponent self)
		{
			return ((Entity)(self)).GetParent<CoachComponent>();
		}

		public static CoachRunningComponent RunningComp(this CoachNetworkComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CoachComponent>())).GetComponent<CoachRunningComponent>();
		}

		public static CoachComponent CoachComp(this CoachRunningComponent self)
		{
			return ((Entity)(self)).GetParent<CoachComponent>();
		}

		public static CoachNetworkComponent NetworkComp(this CoachRunningComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<CoachComponent>())).GetComponent<CoachNetworkComponent>();
		}
	}
}
