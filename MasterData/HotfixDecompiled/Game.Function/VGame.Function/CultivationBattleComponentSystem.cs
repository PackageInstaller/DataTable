namespace VGame.Function
{
	[FriendOf(typeof(CultivationBattleComponent))]
	public static class CultivationBattleComponentSystem
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CultivationCharacterDungeonData, int> <>9__0_0;

			internal int <SyncFromCultivateInfo>b__0_0(CultivationCharacterDungeonData x)
			{
				return (int)x.CharacterIP;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <>c__DisplayClass6_0
		{
			public CultivationScriptComponent schedule;
		}

		[CompilerGenerated]
		private sealed class <GetCurrentCoreBoxCharacters>d__6 : IEnumerable<cfg.ip_character.IPCharacterEnum>, IEnumerable, IEnumerator<cfg.ip_character.IPCharacterEnum>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private cfg.ip_character.IPCharacterEnum <>2__current;

			private int <>l__initialThreadId;

			private CultivationBattleComponent self;

			public CultivationBattleComponent <>3__self;

			private <>c__DisplayClass6_0 <>8__1;

			private PooledObject<Dictionary<int, ChessSaveInfo>> <__characterChessDic>5__2;

			private Dictionary<int, ChessSaveInfo>.Enumerator <>7__wrap2;

			cfg.ip_character.IPCharacterEnum IEnumerator<cfg.ip_character.IPCharacterEnum>.Current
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
			public <GetCurrentCoreBoxCharacters>d__6(int <>1__state)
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
						if ((uint)ExprUtility.Subtract((num2), (-4)) > (uint)(1))
						{
							break;
						}
						goto IL_006f;
					case 0:
						{
							if (num2 == ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								goto IL_006f;
							}
							return;
						}
						IL_006f:
						try
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (num2 != (1))
									{
										return;
									}
									break;
								default:
									if (num2 != -4)
									{
										goto IL_008f;
									}
									break;
								}
								break;
								IL_008f:
								num = 0;
							}
							try
							{
								return;
							}
							finally
							{
								switch (0)
								{
								default:
									((CultivationBattleComponentSystem.<GetCurrentCoreBoxCharacters>d__6)(this)).<>m__Finally2();
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((CultivationBattleComponentSystem.<GetCurrentCoreBoxCharacters>d__6)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 0;
				}
			}

			private unsafe bool MoveNext()
			{
				try
				{
					int num = 8;
					Dictionary<int, ChessSaveInfo> dictionary = default;
					TeamSaveData teamSaveData = default;
					int num2 = default;
					while (true)
					{
						switch (num)
						{
						case 0:
							((CultivationBattleComponentSystem.<GetCurrentCoreBoxCharacters>d__6)(this)).<>m__Finally2();
							<>7__wrap2 = default;
							((CultivationBattleComponentSystem.<GetCurrentCoreBoxCharacters>d__6)(this)).<>m__Finally1();
							<__characterChessDic>5__2 = default;
							goto IL_01df;
						case 4:
						{
							<__characterChessDic>5__2 = DictionaryPool<int, ChessSaveInfo>.Get(out *(Dictionary<int, ChessSaveInfo>*)((UIntPtr)(&dictionary)));
							<>1__state = -3;
							TeamSaveData teamSaveData2 = teamSaveData;
							int selectBoardIdx = teamSaveData.selectBoardIdx;
							Dictionary<int, ChessSaveInfo> dictionary2 = dictionary;
							TraceRt.ViewEnter((520011223 ^ 0x14774B23));
							((TeamSaveData)(teamSaveData2)).GetAllCharacterChessOnBoard((selectBoardIdx), (Dictionary<int, ChessSaveInfo>)(dictionary2));
							TraceRt.ViewExit();
							<>7__wrap2 = dictionary.GetEnumerator();
							<>1__state = -4;
							goto IL_003b;
						}
						case 7:
							<>1__state = -4;
							goto IL_003b;
						case 1:
						{
							<>1__state = -1;
							teamSaveData = ((DungeonComponent)(((Entity)(self)).DungeonComp())).GetTeamSaveData((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							CultivationComponent cultivationComponent = ((CultivationBattleComponent)(self)).CultivationComp();
							<>8__1.schedule = ((CultivationComponent)(cultivationComponent)).ScriptComp();
							if (teamSaveData != null)
							{
								num = 4;
								break;
							}
							goto IL_01df;
						}
						case 9:
							<>2__current = TransformBattleID((<>7__wrap2.Current.Value.id), ref <>8__1);
							<>1__state = 1;
							return (byte)(1) != 0;
						case 6:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						default:
							num2 = <>1__state;
							num = ((num2 != 0) ? 3 : 1);
							break;
						case 3:
							num = ((num2 == (1)) ? 7 : 6);
							break;
						case 2:
							num = ((!<>7__wrap2.MoveNext()) ? 0 : 9);
							break;
						case 5:
							{
								return (byte)(0) != 0;
							}
							IL_01df:
							num = 5;
							break;
							IL_003b:
							num = 2;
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
				((IDisposable)<__characterChessDic>5__2/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally2()
			{
				<>1__state = -3;
				((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<cfg.ip_character.IPCharacterEnum> IEnumerable<cfg.ip_character.IPCharacterEnum>.GetEnumerator()
			{
				<GetCurrentCoreBoxCharacters>d__6 obj = default;
								goto __obf_state_44_default;
				__obf_state_44_2:
					obj = new <GetCurrentCoreBoxCharacters>d__6(0);
					goto IL_006a;
				__obf_state_44_default:
					if (<>1__state == -2)
					{
						goto __obf_state_44_1;
					}
					goto IL_002a;
				__obf_state_44_3:
					<>1__state = ExprUtility.Multiply((-1691519837), (0));
					obj = this;
					goto IL_006a;
				__obf_state_44_1:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_44_3;
					}
					goto IL_002a;
				__obf_state_44_0:
					{
						obj.self = <>3__self;
						return obj;
					}
				IL_006a:
					goto __obf_state_44_0;
				IL_002a:
					goto __obf_state_44_2;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<cfg.ip_character.IPCharacterEnum>)(this)).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetNextMatchEnemyCharacters>d__5 : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private int <>2__current;

			private int <>l__initialThreadId;

			private CultivationBattleComponent self;

			public CultivationBattleComponent <>3__self;

			private TeamSaveData <enemyTeam>5__2;

			private PooledObject<List<cfg.ip_character.IPCharacterEnum>> <__characters>5__3;

			private List<cfg.ip_character.IPCharacterEnum>.Enumerator <>7__wrap3;

			int IEnumerator<int>.Current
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
			public <GetNextMatchEnemyCharacters>d__5(int <>1__state)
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
					case 0:
						if (num2 == (1))
						{
							goto IL_005d;
						}
						return;
					default:
						{
							num2 = <>1__state;
							if ((uint)(num2 - -4) > (uint)(1))
							{
								break;
							}
							goto IL_005d;
						}
						IL_005d:
						try
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (num2 != (1))
									{
										return;
									}
									break;
								default:
									if (num2 != ExprUtility.Multiply((907275039), (-252658556)))
									{
										goto IL_0073;
									}
									break;
								}
								break;
								IL_0073:
								num = 0;
							}
							try
							{
								return;
							}
							finally
							{
								switch (0)
								{
								default:
									((CultivationBattleComponentSystem.<GetNextMatchEnemyCharacters>d__5)(this)).<>m__Finally2();
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((CultivationBattleComponentSystem.<GetNextMatchEnemyCharacters>d__5)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 0;
				}
			}

			private unsafe bool MoveNext()
			{
				bool result;
				try
				{
					int num = 7;
					int num3 = default;
					List<cfg.ip_character.IPCharacterEnum> list = default;
					while (true)
					{
						switch (num)
						{
						case 2:
							<>1__state = -4;
							goto IL_00ba;
						case 9:
						{
							<>1__state = -1;
							DungeonComponent dungeonComponent = ((Entity)(self)).DungeonComp();
							<enemyTeam>5__2 = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)(0))) != 0);
							num = ((<enemyTeam>5__2 == null) ? 1 : 4);
							continue;
						}
						default:
							num3 = <>1__state;
							num = ((num3 == 0) ? 9 : 5);
							continue;
						case 5:
							num = ((num3 == (1)) ? 2 : 0);
							continue;
						case 8:
							num = (<>7__wrap3.MoveNext() ? 3 : 6);
							continue;
						case 1:
							result = (byte)(0) != 0;
							break;
						case 3:
						{
							cfg.ip_character.IPCharacterEnum current = <>7__wrap3.Current;
							int num2 = ((TeamSaveData)(<enemyTeam>5__2)).GetCharacterCurVtype((cfg.ip_character.IPCharacterEnum)((int)current), (<enemyTeam>5__2.selectBoardIdx), (ExprUtility.Multiply((-1691519837), (0))));
							<>2__current = num2;
							<>1__state = 1;
							result = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						}
						case 4:
						{
							<__characters>5__3 = ListPool<cfg.ip_character.IPCharacterEnum>.Get(out *(List<cfg.ip_character.IPCharacterEnum>*)((UIntPtr)(&list)));
							<>1__state = -3;
							TeamSaveData teamSaveData = <enemyTeam>5__2;
							List<cfg.ip_character.IPCharacterEnum> list2 = list;
							TraceRt.ViewEnter((221170781));
							((TeamSaveData)(teamSaveData)).GetAllCharacterChessList((List<cfg.ip_character.IPCharacterEnum>)(list2));
							TraceRt.ViewExit();
							<>7__wrap3 = list.GetEnumerator();
							<>1__state = ExprUtility.Multiply((907275039), (-252658556));
							goto IL_00ba;
						}
						case 0:
							result = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 6:
							{
								((CultivationBattleComponentSystem.<GetNextMatchEnemyCharacters>d__5)(this)).<>m__Finally2();
								<>7__wrap3 = default;
								result = (byte)(0) != 0;
								((CultivationBattleComponentSystem.<GetNextMatchEnemyCharacters>d__5)(this)).<>m__Finally1();
								break;
							}
							IL_00ba:
							num = 8;
							continue;
						}
						break;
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
				return result;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<__characters>5__3/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally2()
			{
				<>1__state = -3;
				((IDisposable)<>7__wrap3/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<int> IEnumerable<int>.GetEnumerator()
			{
				<GetNextMatchEnemyCharacters>d__5 obj = default;
								goto __obf_state_45_default;
				__obf_state_45_2:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_45_0;
					}
					goto IL_0054;
				__obf_state_45_4:
					obj = new <GetNextMatchEnemyCharacters>d__5(0);
					goto IL_0039;
				__obf_state_45_default:
					if (<>1__state == ExprUtility.Multiply((-996003215), (1729716958)))
					{
						goto __obf_state_45_2;
					}
					goto IL_0054;
				__obf_state_45_0:
					<>1__state = ExprUtility.Multiply((-1691519837), (0));
					obj = this;
					goto IL_0039;
				__obf_state_45_3:
					{
						obj.self = <>3__self;
						return obj;
					}
				IL_0054:
					goto __obf_state_45_4;
				IL_0039:
					goto __obf_state_45_3;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<int>)(this)).GetEnumerator();
			}
		}

		internal static void SyncFromCultivateInfo(this CultivationBattleComponent self, ZoneCultivateInfo info)
		{
			int num = 29;
			DungeonComponent dungeonComponent39 = default;
			DungeonComponent dungeonComponent38 = default;
			DungeonTeamData dungeonTeamData25 = default;
			DungeonTeamData dungeonTeamData24 = default;
			CellBoxTeamInfo cellBoxTeamInfo6 = default;
			int num6 = default;
			int num9 = default;
			ZoneCultivateDungeonInfo zoneCultivateDungeonInfo4 = default;
			DungeonComponent dungeonComponent2 = default;
			DungeonComponent dungeonComponent4 = default;
			CultivationDayDungeonData cultivationDayDungeonData2 = default;
			CultivationDayDungeonData cultivationDayDungeonData4 = default;
			IEnumerable<CultivationCharacterData> enumerable = default;
			Func<CultivationCharacterData, CultivationCharacterDungeonData> func = default;
			int num5 = default;
			int num10 = default;
			ZoneCultivateDungeonInfo zoneCultivateDungeonInfo6 = default;
			DungeonComponent dungeonComponent30 = default;
			int retryTimesUsed = default;
			int retryTimesLimit = default;
			DungeonComponent dungeonComponent19 = default;
			DungeonComponent dungeonComponent21 = default;
			DungeonTeamData dungeonTeamData13 = default;
			DungeonTeamData dungeonTeamData14 = default;
			object obj4 = default;
			ZoneCultivateExplosionPointInfo zoneCultivateExplosionPointInfo2 = default;
			DungeonComponent dungeonComponent22 = default;
			DungeonComponent dungeonComponent23 = default;
			DungeonComponent dungeonComponent47 = default;
			DungeonComponent dungeonComponent46 = default;
			DungeonTeamData dungeonTeamData29 = default;
			DungeonTeamData dungeonTeamData28 = default;
			object obj10 = default;
			CellBoxTeamInfo cellBoxTeamInfo7 = default;
			DungeonTeamData dungeonTeamData4 = default;
			DungeonTeamData dungeonTeamData2 = default;
			DungeonComponent dungeonComponent8 = default;
			DungeonComponent dungeonComponent6 = default;
			int matchScheduleID = default;
			cfg.Cultivation.EScheduleType matchScheduleType = default;
			CultivationArchiveComponent cultivationArchiveComponent = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			Func<CultivationCharacterDungeonData, int> func2 = default;
			ZoneCultivateDungeonInfo zoneCultivateDungeonInfo2 = default;
			DungeonComponent dungeonComponent25 = default;
			DungeonComponent dungeonComponent27 = default;
			DungeonTeamData dungeonTeamData16 = default;
			DungeonTeamData dungeonTeamData18 = default;
			DungeonComponent dungeonComponent11 = default;
			DungeonComponent dungeonComponent10 = default;
			DungeonTeamData dungeonTeamData7 = default;
			DungeonTeamData dungeonTeamData6 = default;
			CellBoxTeamInfo cellBoxTeamInfo2 = default;
			DungeonComponent dungeonComponent42 = default;
			DungeonComponent dungeonComponent43 = default;
			object obj8 = default;
			CultivationCalendarDateData cultivationCalendarDateData = default;
			int matchLeftDay = default;
			DungeonComponent dungeonComponent29 = default;
			DungeonComponent dungeonComponent35 = default;
			DungeonComponent dungeonComponent37 = default;
			DungeonTeamData dungeonTeamData21 = default;
			DungeonTeamData dungeonTeamData22 = default;
			object obj6 = default;
			DungeonComponent dungeonComponent14 = default;
			DungeonComponent dungeonComponent12 = default;
			DungeonTeamData dungeonTeamData10 = default;
			DungeonTeamData dungeonTeamData8 = default;
			object obj2 = default;
			CellBoxTeamInfo cellBoxTeamInfo3 = default;
			int num4 = default;
			while (true)
			{
				DungeonComponent dungeonComponent15;
				DungeonComponent dungeonComponent13;
				DungeonTeamData dungeonTeamData11;
				DungeonTeamData dungeonTeamData9;
				object obj3;
				DungeonComponent dungeonComponent16;
				DungeonComponent dungeonComponent17;
				CultivationDayDungeonData cultivationDayDungeonData5;
				CultivationDayDungeonData cultivationDayDungeonData6;
				IEnumerable<CultivationCharacterData> enumerable2;
				Func<CultivationCharacterData, CultivationCharacterDungeonData> func3;
				Func<CultivationCharacterDungeonData, int> func4;
				int num2;
				DungeonComponent dungeonComponent28;
				int num7;
				DungeonComponent dungeonComponent24;
				DungeonComponent dungeonComponent26;
				DungeonTeamData dungeonTeamData15;
				DungeonTeamData dungeonTeamData17;
				object obj5;
				DungeonComponent dungeonComponent5;
				DungeonComponent dungeonComponent7;
				DungeonTeamData dungeonTeamData;
				DungeonTeamData dungeonTeamData3;
				object obj;
				DungeonComponent dungeonComponent40;
				DungeonComponent dungeonComponent41;
				object obj7;
				int num8;
				DungeonComponent dungeonComponent44;
				DungeonComponent dungeonComponent45;
				DungeonTeamData dungeonTeamData26;
				DungeonTeamData dungeonTeamData27;
				object obj9;
				DungeonComponent dungeonComponent31;
				switch (num)
				{
				case 5:
					dungeonComponent15 = dungeonComponent39;
					dungeonComponent13 = dungeonComponent38;
					dungeonTeamData11 = dungeonTeamData25;
					dungeonTeamData9 = dungeonTeamData24;
					obj3 = ((CellBoxTeamInfo)(cellBoxTeamInfo6)).Info;
					goto IL_064e;
				case 10:
				{
					num6 = num9;
					ZoneCultivateDungeonInfo zoneCultivateDungeonInfo3 = ((ZoneCultivateInfo)(info)).DungeonInfo;
					if (zoneCultivateDungeonInfo3 == null)
					{
						zoneCultivateDungeonInfo4 = zoneCultivateDungeonInfo3;
						num = 9;
					}
					else
					{
						zoneCultivateDungeonInfo4 = zoneCultivateDungeonInfo3;
						num = 28;
					}
					break;
				}
				case 18:
					dungeonComponent16 = dungeonComponent2;
					dungeonComponent17 = dungeonComponent4;
					cultivationDayDungeonData5 = cultivationDayDungeonData2;
					cultivationDayDungeonData6 = cultivationDayDungeonData4;
					enumerable2 = enumerable;
					func3 = func;
					func4 = (<>c.<>9__0_0 = (CultivationCharacterDungeonData x) => (int)x.CharacterIP);
					goto IL_072e;
				case 12:
				{
					num5 = num10;
					ZoneCultivateDungeonInfo zoneCultivateDungeonInfo5 = ((ZoneCultivateInfo)(info)).DungeonInfo;
					if (zoneCultivateDungeonInfo5 == null)
					{
						zoneCultivateDungeonInfo6 = zoneCultivateDungeonInfo5;
						num = 24;
					}
					else
					{
						zoneCultivateDungeonInfo6 = zoneCultivateDungeonInfo5;
						num = 1;
					}
					break;
				}
				case 28:
					num2 = ((ZoneCultivateDungeonInfo)(zoneCultivateDungeonInfo4)).LevelId;
					goto IL_0590;
				case 17:
					dungeonComponent28 = dungeonComponent30;
					retryTimesUsed = ((ZoneCultivateBattleSimpleInfo)(((ZoneCultivateInfo)(info)).BattleSimpleInfo)).RetryTimesUsed;
					retryTimesLimit = ((ZoneCultivateBattleSimpleInfo)(((ZoneCultivateInfo)(info)).BattleSimpleInfo)).RetryTimesLimit;
					goto IL_0706;
				case 22:
				{
					DungeonComponent dungeonComponent18 = dungeonComponent19;
					DungeonComponent dungeonComponent20 = dungeonComponent21;
					DungeonTeamData dungeonTeamData12 = dungeonTeamData13;
					dungeonTeamData14.ExtraBuildData = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(obj4));
					((DungeonComponent)(dungeonComponent20)).SetDungeonTeamData((DungeonTeamData)(dungeonTeamData12), (((byte)(0))) != 0);
					ZoneCultivateExplosionPointInfo zoneCultivateExplosionPointInfo = ((ZoneCultivateInfo)(info)).ExplosionPointInfo;
					if (zoneCultivateExplosionPointInfo == null)
					{
						zoneCultivateExplosionPointInfo2 = zoneCultivateExplosionPointInfo;
						dungeonComponent22 = dungeonComponent18;
						dungeonComponent23 = dungeonComponent18;
						num = 13;
					}
					else
					{
						zoneCultivateExplosionPointInfo2 = zoneCultivateExplosionPointInfo;
						dungeonComponent22 = dungeonComponent18;
						dungeonComponent23 = dungeonComponent18;
						num = 30;
					}
					break;
				}
				case 3:
				{
					DungeonComponent dungeonComponent48 = dungeonComponent47;
					DungeonComponent dungeonComponent49 = dungeonComponent46;
					DungeonTeamData dungeonTeamData30 = dungeonTeamData29;
					dungeonTeamData28.SaveData = ServerDataConverter.GetTeamSaveData((CellBoxInfoMsg)(obj10), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ESaveDataSource)(2));
					CellBoxTeamInfo cellBoxTeamInfo8 = ((ZoneCultivateInfo)(info)).BattlePlayerInfo;
					if (cellBoxTeamInfo8 == null)
					{
						cellBoxTeamInfo7 = cellBoxTeamInfo8;
						dungeonTeamData4 = dungeonTeamData30;
						dungeonTeamData2 = dungeonTeamData30;
						dungeonComponent8 = dungeonComponent49;
						dungeonComponent6 = dungeonComponent48;
						num = 19;
					}
					else
					{
						cellBoxTeamInfo7 = cellBoxTeamInfo8;
						dungeonTeamData4 = dungeonTeamData30;
						dungeonTeamData2 = dungeonTeamData30;
						dungeonComponent8 = dungeonComponent49;
						dungeonComponent6 = dungeonComponent48;
						num = 0;
					}
					break;
				}
				case 20:
				{
					dungeonComponent16 = dungeonComponent30;
					dungeonComponent17 = dungeonComponent16;
					cultivationDayDungeonData5 = new CultivationDayDungeonData
					{
						MatchScheduleID = matchScheduleID,
						MatchScheduleType = matchScheduleType
					};
					CultivationDayDungeonData cultivationDayDungeonData7 = cultivationDayDungeonData5;
					bool flag = ((CultivationArchiveComponent)(cultivationArchiveComponent)).IsAllMatchConditionAchieved();
					TraceRt.ViewEnter((200483885));
					((CultivationDayDungeonData)(cultivationDayDungeonData7)).IsAllMatchConditionAchieved = ((flag ? ((byte)1) : ((byte)0))) != 0;
					TraceRt.ViewExit();
					cultivationDayDungeonData6 = cultivationDayDungeonData5;
					enumerable2 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)(null));
					func3 = GetCultivationCharacterDungeonData;
					func4 = <>c.<>9__0_0;
					if (func4 == null)
					{
						func2 = func4;
						func = func3;
						enumerable = enumerable2;
						cultivationDayDungeonData4 = cultivationDayDungeonData6;
						cultivationDayDungeonData2 = cultivationDayDungeonData5;
						dungeonComponent4 = dungeonComponent17;
						dungeonComponent2 = dungeonComponent16;
						num = 18;
						break;
					}
					goto IL_072e;
				}
				case 26:
					num7 = ((ZoneCultivateDungeonInfo)(zoneCultivateDungeonInfo2)).DungeonId;
					goto IL_053c;
				case 6:
					dungeonComponent24 = dungeonComponent25;
					dungeonComponent26 = dungeonComponent27;
					dungeonTeamData15 = dungeonTeamData16;
					dungeonTeamData17 = dungeonTeamData18;
					obj5 = null;
					goto IL_0690;
				case 0:
					dungeonComponent5 = dungeonComponent6;
					dungeonComponent7 = dungeonComponent8;
					dungeonTeamData = dungeonTeamData2;
					dungeonTeamData3 = dungeonTeamData4;
					obj = ((CellBoxTeamInfo)(cellBoxTeamInfo7)).TeamExtraBuildData;
					goto IL_060c;
				case 30:
					dungeonComponent40 = dungeonComponent23;
					dungeonComponent41 = dungeonComponent22;
					obj7 = ((ZoneCultivateExplosionPointInfo)(zoneCultivateExplosionPointInfo2)).ExplosionPointList;
					goto IL_06ca;
				case 1:
					num8 = ((ZoneCultivateDungeonInfo)(zoneCultivateDungeonInfo6)).DungeonType;
					goto IL_0566;
				case 25:
					dungeonComponent44 = dungeonComponent11;
					dungeonComponent45 = dungeonComponent10;
					dungeonTeamData26 = dungeonTeamData7;
					dungeonTeamData27 = dungeonTeamData6;
					obj9 = ((CellBoxTeamInfo)(cellBoxTeamInfo2)).Info;
					goto IL_05ca;
				case 11:
					dungeonComponent44 = dungeonComponent11;
					dungeonComponent45 = dungeonComponent10;
					dungeonTeamData26 = dungeonTeamData7;
					dungeonTeamData27 = dungeonTeamData6;
					obj9 = null;
					goto IL_05ca;
				case 21:
					dungeonComponent15 = dungeonComponent39;
					dungeonComponent13 = dungeonComponent38;
					dungeonTeamData11 = dungeonTeamData25;
					dungeonTeamData9 = dungeonTeamData24;
					obj3 = null;
					goto IL_064e;
				case 15:
					dungeonComponent31 = dungeonComponent42;
					((DungeonComponent)(dungeonComponent43)).SetExplosionData((List<DungeonExplosionData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivateExplosionPointDetailInfo>)(obj8), (Func<ZoneCultivateExplosionPointDetailInfo, DungeonExplosionData>)(new Func<ZoneCultivateExplosionPointDetailInfo, DungeonExplosionData>(ServerDataConverter.GetExplosionData)))));
					matchScheduleID = 0;
					matchScheduleType = (cfg.Cultivation.EScheduleType)(1);
					(cultivationCalendarDateData, matchLeftDay) = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetNextMatchCalendarDate();
					if (cultivationCalendarDateData != null)
					{
						dungeonComponent29 = dungeonComponent31;
						num = 7;
						break;
					}
					goto IL_06ea;
				case 13:
					dungeonComponent40 = dungeonComponent23;
					dungeonComponent41 = dungeonComponent22;
					obj7 = null;
					goto IL_06ca;
				case 4:
				{
					DungeonComponent dungeonComponent34 = dungeonComponent35;
					DungeonComponent dungeonComponent36 = dungeonComponent37;
					DungeonTeamData dungeonTeamData20 = dungeonTeamData21;
					dungeonTeamData22.ExtraBuildData = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(obj6));
					((DungeonComponent)(dungeonComponent36)).SetDungeonTeamData((DungeonTeamData)(dungeonTeamData20), (((byte)(1))) != 0);
					DungeonTeamData dungeonTeamData23 = new DungeonTeamData();
					CellBoxTeamInfo cellBoxTeamInfo5 = ((ZoneCultivateInfo)(info)).BattleOpponentInfo;
					if (cellBoxTeamInfo5 == null)
					{
						cellBoxTeamInfo6 = cellBoxTeamInfo5;
						dungeonTeamData24 = dungeonTeamData23;
						dungeonTeamData25 = dungeonTeamData23;
						dungeonComponent38 = dungeonComponent34;
						dungeonComponent39 = dungeonComponent34;
						num = 21;
					}
					else
					{
						cellBoxTeamInfo6 = cellBoxTeamInfo5;
						dungeonTeamData24 = dungeonTeamData23;
						dungeonTeamData25 = dungeonTeamData23;
						dungeonComponent38 = dungeonComponent34;
						dungeonComponent39 = dungeonComponent34;
						num = 5;
					}
					break;
				}
				case 14:
				{
					DungeonComponent dungeonComponent32 = dungeonComponent14;
					DungeonComponent dungeonComponent33 = dungeonComponent12;
					DungeonTeamData dungeonTeamData19 = dungeonTeamData10;
					dungeonTeamData8.SaveData = ServerDataConverter.GetTeamSaveData((CellBoxInfoMsg)(obj2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ESaveDataSource)(2));
					CellBoxTeamInfo cellBoxTeamInfo4 = ((ZoneCultivateInfo)(info)).BattleOpponentInfo;
					if (cellBoxTeamInfo4 == null)
					{
						cellBoxTeamInfo3 = cellBoxTeamInfo4;
						dungeonTeamData18 = dungeonTeamData19;
						dungeonTeamData16 = dungeonTeamData19;
						dungeonComponent27 = dungeonComponent33;
						dungeonComponent25 = dungeonComponent32;
						num = 6;
					}
					else
					{
						cellBoxTeamInfo3 = cellBoxTeamInfo4;
						dungeonTeamData18 = dungeonTeamData19;
						dungeonTeamData16 = dungeonTeamData19;
						dungeonComponent27 = dungeonComponent33;
						dungeonComponent25 = dungeonComponent32;
						num = 8;
					}
					break;
				}
				case 7:
					dungeonComponent31 = dungeonComponent29;
					matchScheduleID = cultivationCalendarDateData.ScheduleID;
					matchScheduleType = cultivationCalendarDateData.ScheduleType;
					goto IL_06ea;
				case 23:
					dungeonComponent28 = dungeonComponent29;
					retryTimesUsed = 0;
					retryTimesLimit = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneCultivateInfo)(info)).BattleSimpleInfo != null)
					{
						dungeonComponent30 = dungeonComponent28;
						num = 17;
						break;
					}
					goto IL_0706;
				case 24:
					num8 = 0;
					goto IL_0566;
				case 27:
					num7 = 0;
					goto IL_053c;
				case 8:
					dungeonComponent24 = dungeonComponent25;
					dungeonComponent26 = dungeonComponent27;
					dungeonTeamData15 = dungeonTeamData16;
					dungeonTeamData17 = dungeonTeamData18;
					obj5 = ((CellBoxTeamInfo)(cellBoxTeamInfo3)).TeamExtraBuildData;
					goto IL_0690;
				default:
				{
					ZoneCultivateDungeonInfo zoneCultivateDungeonInfo = ((ZoneCultivateInfo)(info)).DungeonInfo;
					if (zoneCultivateDungeonInfo == null)
					{
						zoneCultivateDungeonInfo2 = zoneCultivateDungeonInfo;
						num = 27;
					}
					else
					{
						zoneCultivateDungeonInfo2 = zoneCultivateDungeonInfo;
						num = 26;
					}
					break;
				}
				case 16:
				{
					int num3 = num4;
					cultivationScriptComponent = ((CultivationBattleComponent)(self)).ScriptComp();
					cultivationArchiveComponent = ((CultivationBattleComponent)(self)).ArchiveComp();
					DungeonComponent dungeonComponent9 = ((Entity)(self)).DungeonComp();
					((DungeonComponent)(dungeonComponent9)).SetDungeonBasicData((num5), (EDungeonType)(num6), (num3));
					DungeonTeamData dungeonTeamData5 = new DungeonTeamData();
					CellBoxTeamInfo cellBoxTeamInfo = ((ZoneCultivateInfo)(info)).BattlePlayerInfo;
					if (cellBoxTeamInfo == null)
					{
						cellBoxTeamInfo2 = cellBoxTeamInfo;
						dungeonTeamData6 = dungeonTeamData5;
						dungeonTeamData7 = dungeonTeamData5;
						dungeonComponent10 = dungeonComponent9;
						dungeonComponent11 = dungeonComponent9;
						num = 11;
					}
					else
					{
						cellBoxTeamInfo2 = cellBoxTeamInfo;
						dungeonTeamData6 = dungeonTeamData5;
						dungeonTeamData7 = dungeonTeamData5;
						dungeonComponent10 = dungeonComponent9;
						dungeonComponent11 = dungeonComponent9;
						num = 25;
					}
					break;
				}
				case 9:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0590;
				case 19:
					dungeonComponent5 = dungeonComponent6;
					dungeonComponent7 = dungeonComponent8;
					dungeonTeamData = dungeonTeamData2;
					dungeonTeamData3 = dungeonTeamData4;
					obj = null;
					goto IL_060c;
				case 2:
					{
						DungeonComponent dungeonComponent = dungeonComponent2;
						DungeonComponent dungeonComponent3 = dungeonComponent4;
						CultivationDayDungeonData cultivationDayDungeonData = cultivationDayDungeonData2;
						CultivationDayDungeonData cultivationDayDungeonData3 = cultivationDayDungeonData4;
						Dictionary<int, CultivationCharacterDungeonData> dictionary = ServerDataConverter.ToMap((IEnumerable<CultivationCharacterData>)(enumerable), (Func<CultivationCharacterData, CultivationCharacterDungeonData>)(func), (Func<CultivationCharacterDungeonData, int>)(func2));
						TraceRt.ViewEnter((80971742));
						((CultivationDayDungeonData)(cultivationDayDungeonData3)).Characters = (Dictionary<int, CultivationCharacterDungeonData>)(dictionary);
						TraceRt.ViewExit();
						cultivationDayDungeonData.MatchLeftDay = matchLeftDay;
						cultivationDayDungeonData.RetryTimesUsed = retryTimesUsed;
						cultivationDayDungeonData.RetryTimesLimit = retryTimesLimit;
						((DungeonComponent)(dungeonComponent3)).SetCultivationDayDungeonData((CultivationDayDungeonData)(cultivationDayDungeonData));
						((DungeonComponent)(dungeonComponent)).SetEnemyInfoUnlockStatus((EBattleIntelType)(((ZoneCultivateInfo)(info)).PreviewOpponentMask), (((byte)(1))) != 0);
						return;
					}
					IL_064e:
					obj2 = obj3;
					dungeonTeamData8 = dungeonTeamData9;
					dungeonTeamData10 = dungeonTeamData11;
					dungeonComponent12 = dungeonComponent13;
					dungeonComponent14 = dungeonComponent15;
					num = 14;
					break;
					IL_072e:
					func2 = func4;
					func = func3;
					enumerable = enumerable2;
					cultivationDayDungeonData4 = cultivationDayDungeonData6;
					cultivationDayDungeonData2 = cultivationDayDungeonData5;
					dungeonComponent4 = dungeonComponent17;
					dungeonComponent2 = dungeonComponent16;
					num = 2;
					break;
					IL_0706:
					dungeonComponent30 = dungeonComponent28;
					num = 20;
					break;
					IL_0590:
					num4 = num2;
					num = 16;
					break;
					IL_06ea:
					dungeonComponent29 = dungeonComponent31;
					num = 23;
					break;
					IL_05ca:
					obj10 = obj9;
					dungeonTeamData28 = dungeonTeamData27;
					dungeonTeamData29 = dungeonTeamData26;
					dungeonComponent46 = dungeonComponent45;
					dungeonComponent47 = dungeonComponent44;
					num = 3;
					break;
					IL_0566:
					num9 = num8;
					num = 10;
					break;
					IL_06ca:
					obj8 = obj7;
					dungeonComponent43 = dungeonComponent41;
					dungeonComponent42 = dungeonComponent40;
					num = 15;
					break;
					IL_060c:
					obj6 = obj;
					dungeonTeamData22 = dungeonTeamData3;
					dungeonTeamData21 = dungeonTeamData;
					dungeonComponent37 = dungeonComponent7;
					dungeonComponent35 = dungeonComponent5;
					num = 4;
					break;
					IL_0690:
					obj4 = obj5;
					dungeonTeamData14 = dungeonTeamData17;
					dungeonTeamData13 = dungeonTeamData15;
					dungeonComponent21 = dungeonComponent26;
					dungeonComponent19 = dungeonComponent24;
					num = 22;
					break;
					IL_053c:
					num10 = num7;
					num = 12;
					break;
				}
			}
		}

		public static CultivationCharacterDungeonData GetCultivationCharacterDungeonData(CultivationCharacterData characterData)
		{
			CultivationCharacterDungeonData cultivationCharacterDungeonData = new CultivationCharacterDungeonData
			{
				CharacterIP = characterData.IP,
				Statuses = CultivationBattleComponentSystem.GetCultivationStatusDungeonData((List<CultivationCharacterStatusData>)(characterData.Statuses)),
				RelationToCharacters = CultivationBattleComponentSystem.GetRelationToCharacters((Dictionary<int, CultivationCharacterRelationData>)(characterData.RelationToCharacters))
			};
			CultivationBattleComponentSystem.UpdateStandbyState((CultivationCharacterDungeonData)(cultivationCharacterDungeonData), (CultivationCharacterData)(characterData));
			return cultivationCharacterDungeonData;
		}

		internal static void UpdateStandbyState(CultivationCharacterDungeonData data, CultivationCharacterData character)
		{
			int num = 5;
			CultivationCharacterDungeonData cultivationCharacterDungeonData5 = default;
			CultivationCharacterStatusData cultivationCharacterStatusData = default;
			CultivationCharacterDungeonData cultivationCharacterDungeonData6 = default;
			CultivationCharacterDungeonData cultivationCharacterDungeonData3 = default;
			int value = default;
			CultivationCharacterDungeonData cultivationCharacterDungeonData = default;
			int? uncooperativeDays = default;
			while (true)
			{
				CultivationCharacterDungeonData cultivationCharacterDungeonData2;
				int? num2;
				CultivationCharacterDungeonData cultivationCharacterDungeonData7;
				CultivationCharacterDungeonData cultivationCharacterDungeonData8;
				int num3;
				switch (num)
				{
				case 6:
					cultivationCharacterDungeonData2 = cultivationCharacterDungeonData5;
					num2 = null;
					goto IL_0119;
				default:
					data.LeftTeam = (((CultivationCharacterData)(character)).IsVisible() ? 1 : 0) == 0;
					cultivationCharacterStatusData = ((CultivationCharacterData)(character)).GetStatus((ExprUtility.Xor((173231907), (173032099))));
					cultivationCharacterDungeonData7 = data;
					if (cultivationCharacterStatusData != null)
					{
						cultivationCharacterDungeonData5 = cultivationCharacterDungeonData7;
						num = 3;
						break;
					}
					goto IL_00d8;
				case 3:
					cultivationCharacterDungeonData7 = cultivationCharacterDungeonData5;
					if (!cultivationCharacterStatusData.IsStatusVisible)
					{
						goto IL_00d8;
					}
					cultivationCharacterDungeonData5 = cultivationCharacterDungeonData7;
					num = 4;
					break;
				case 1:
					cultivationCharacterDungeonData8 = cultivationCharacterDungeonData6;
					num3 = cultivationCharacterStatusData.RemainingDays;
					goto IL_010a;
				case 7:
					cultivationCharacterDungeonData8 = cultivationCharacterDungeonData6;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_010a;
				case 4:
				{
					CultivationCharacterDungeonData cultivationCharacterDungeonData4 = cultivationCharacterDungeonData5;
					if (!cultivationCharacterStatusData.IsDurationVisible)
					{
						cultivationCharacterDungeonData6 = cultivationCharacterDungeonData4;
						num = 7;
					}
					else
					{
						cultivationCharacterDungeonData6 = cultivationCharacterDungeonData4;
						num = 1;
					}
					break;
				}
				case 2:
					cultivationCharacterDungeonData2 = cultivationCharacterDungeonData3;
					num2 = value;
					goto IL_0119;
				case 0:
					{
						cultivationCharacterDungeonData.UncooperativeDays = uncooperativeDays;
						return;
					}
					IL_0119:
					uncooperativeDays = num2;
					cultivationCharacterDungeonData = cultivationCharacterDungeonData2;
					num = 0;
					break;
					IL_00d8:
					cultivationCharacterDungeonData5 = cultivationCharacterDungeonData7;
					num = 6;
					break;
					IL_010a:
					value = num3;
					cultivationCharacterDungeonData3 = cultivationCharacterDungeonData8;
					num = 2;
					break;
				}
			}
		}

		internal static List<CultivationStatusDungeonData> GetCultivationStatusDungeonData(List<CultivationCharacterStatusData> statuses)
		{
			if (statuses == null)
			{
				return new List<CultivationStatusDungeonData>();
			}
			switch (0)
			{
			default:
			{
				List<CultivationStatusDungeonData> list = new List<CultivationStatusDungeonData>();
				List<CultivationCharacterStatusData>.Enumerator enumerator = statuses.GetEnumerator();
				try
				{
					CultivationEffectBase effect = default;
					cfg.common.Text text = default;
					string text2 = default;
					PassiveSkill passiveSkill = default;
					CultivationEffectBase.ValueOneofCase valueOneofCase = default;
					while (true)
					{
						switch (0)
						{
						}
						if (enumerator.MoveNext())
						{
							switch (0)
							{
							}
							CultivationCharacterStatusData current = enumerator.Current;
							List<CultivationEffectData>.Enumerator enumerator2 = current.EffectList.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0298:
									int num = 4;
									while (true)
									{
										switch (num)
										{
										default:
											effect = enumerator2.Current.Effect;
											if (effect != null)
											{
												num = 11;
												continue;
											}
											break;
										case 9:
											text = ((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((((AddNumericSkill)(((CultivationEffectBase)(effect)).AddNumericSkill)).DescTextID));
											if (text != null)
											{
												num = 10;
												continue;
											}
											goto IL_0149;
										case 7:
											if (((CultivationEffectBase)(effect)).AddNumericSkill != null)
											{
												num = 9;
												continue;
											}
											goto IL_0149;
										case 0:
											text2 = ((PassiveSkill)(passiveSkill)).Desc;
											goto IL_0149;
										case 11:
											text2 = string.Empty;
											valueOneofCase = ((CultivationEffectBase)(effect)).ValueCase;
											num = ((valueOneofCase != (CultivationEffectBase.ValueOneofCase)16) ? 6 : 8);
											continue;
										case 5:
											passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((BattleSkill)(((CultivationEffectBase)(effect)).BattleSkill)).SkillId), (((BattleSkill)(((CultivationEffectBase)(effect)).BattleSkill)).Level));
											if (passiveSkill != null)
											{
												num = 0;
												continue;
											}
											goto IL_0149;
										case 3:
											if (!string.IsNullOrEmpty(text2))
											{
												num = 1;
												continue;
											}
											break;
										case 6:
											if (valueOneofCase != (CultivationEffectBase.ValueOneofCase)17)
											{
												goto IL_0149;
											}
											num = 7;
											continue;
										case 4:
											if (enumerator2.MoveNext())
											{
												num = 2;
												continue;
											}
											goto end_IL_007b;
										case 10:
											text2 = ((cfg.common.Text)(text)).Zh;
											goto IL_0149;
										case 1:
											list.Add(new CultivationStatusDungeonData
											{
												StatusID = current.ID,
												Description = text2
											});
											break;
										case 8:
											{
												if (((CultivationEffectBase)(effect)).BattleSkill != null)
												{
													num = 5;
													continue;
												}
												goto IL_0149;
											}
											IL_0149:
											num = 3;
											continue;
										}
										goto IL_0298;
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
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							continue;
						}
						return list;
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

		internal static Dictionary<int, cfg.Cultivation.ERelationGradeType> GetRelationToCharacters(Dictionary<int, CultivationCharacterRelationData> relationToCharacters)
		{
			if (relationToCharacters != null)
			{
				switch (0)
				{
				default:
				{
					Dictionary<int, cfg.Cultivation.ERelationGradeType> dictionary = new Dictionary<int, cfg.Cultivation.ERelationGradeType>();
					Dictionary<int, CultivationCharacterRelationData>.Enumerator enumerator = relationToCharacters.GetEnumerator();
					try
					{
						while (true)
						{
							int num = 0;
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
							KeyValuePair<int, CultivationCharacterRelationData> current = enumerator.Current;
							dictionary[current.Key] = current.Value.RelationGrade;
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
			return new Dictionary<int, cfg.Cultivation.ERelationGradeType>();
		}

		[IteratorStateMachine(typeof(<GetNextMatchEnemyCharacters>d__5))]
		public static IEnumerable<int> GetNextMatchEnemyCharacters(this CultivationBattleComponent self)
		{
			return new <GetNextMatchEnemyCharacters>d__5(-2)
			{
				<>3__self = self
			};
		}

		[IteratorStateMachine(typeof(<GetCurrentCoreBoxCharacters>d__6))]
		public static IEnumerable<cfg.ip_character.IPCharacterEnum> GetCurrentCoreBoxCharacters(this CultivationBattleComponent self)
		{
			return new <GetCurrentCoreBoxCharacters>d__6(ExprUtility.Multiply((-996003215), (1729716958)))
			{
				<>3__self = self
			};
		}

		public static int GetCurrentCoreBoxCostLogic(this CultivationBattleComponent self)
		{
			DungeonComponent dungeonComponent = ((Entity)(self)).DungeonComp();
			TeamPresetComponent teamPresetComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<TeamPresetComponent>();
			BattleBuildConf battleBuildConf = new BattleBuildConf();
			TeamSaveData teamSaveData = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = ((DungeonComponent)(dungeonComponent)).GetTeamExtraBuildData((((byte)(1))) != 0);
			TraceRt.ViewEnter((185413056));
			((TeamPresetComponent)(teamPresetComponent)).Build((BattleBuildConf)(battleBuildConf), (TeamSaveData)(teamSaveData), (BoardData)(null), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (List<ChessBuildResult>)(null));
			TraceRt.ViewExit();
			Log.Info((string)("curBattleConf.TotalPerception: {curBattleConf.TotalPerception}"));
			return battleBuildConf.Cost;
		}

		public static (int stars, int addedStars) GetCoreBoxStarPreview(this CultivationBattleComponent self, bool includeSchedule)
		{
			int num = 9;
			DungeonComponent dungeonComponent = default;
			TeamPresetComponent teamPresetComponent2 = default;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = default;
			TeamSaveData teamSaveData3 = default;
			TeamSaveData teamSaveData2 = default;
			int num6 = default;
			object obj2 = default;
			CultivationCharacterData current = default;
			VGame.Battle.Model.CharacterExtraBuildData value = default;
			int key = default;
			int num4 = default;
			VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData = default;
			int num7 = default;
			int item = default;
			int item2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
					obj = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)(1))) != 0);
					goto IL_01f2;
				case 3:
					teamPresetComponent2 = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<TeamPresetComponent>();
					num = ((teamPresetComponent2 != null) ? 1 : 2);
					break;
				case 1:
				{
					teamExtraBuildData = CultivationBattleComponentSystem.CopyCoreBoxBuildData((VGame.Battle.Model.TeamExtraBuildData)(((DungeonComponent)(dungeonComponent)).GetTeamExtraBuildData((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)));
					TeamSaveData teamSaveData4 = teamSaveData3;
					TraceRt.ViewEnter((284391541));
					TeamSaveData teamSaveData5 = ((TeamSaveData)(teamSaveData4)).Clone();
					TraceRt.ViewExit();
					teamSaveData2 = teamSaveData5;
					TeamPresetComponent teamPresetComponent3 = teamPresetComponent2;
					TeamSaveData teamSaveData6 = teamSaveData2;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData3 = teamExtraBuildData;
					TraceRt.ViewEnter((28727404));
					int num11 = ((TeamPresetComponent)(teamPresetComponent3)).GetStarCnt((TeamSaveData)(teamSaveData6), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData3));
					TraceRt.ViewExit();
					num6 = num11;
					num = ((!includeSchedule) ? 7 : 4);
					break;
				}
				case 0:
					teamSaveData3 = (TeamSaveData)obj2;
					if (teamSaveData3 != null)
					{
						num = 8;
						break;
					}
					goto IL_007d;
				default:
					dungeonComponent = ((Entity)(self)).DungeonComp();
					if (dungeonComponent != null)
					{
						num = 6;
						break;
					}
					obj = null;
					goto IL_01f2;
				case 5:
					return (stars: 0, addedStars: 0);
				case 8:
					if (((TeamSaveData)(teamSaveData3)).GetCurBoardID() != 0)
					{
						num = 3;
						break;
					}
					goto IL_007d;
				case 2:
					return (stars: ExprUtility.Multiply((-1691519837), (0)), addedStars: 0);
				case 7:
					return (stars: num6, addedStars: ExprUtility.Multiply((-1691519837), (0)));
				case 4:
					{
						CultivationScheduleComponent cultivationScheduleComponent = ((CultivationBattleComponent)(self)).ScheduleComp();
						bool flag = (byte)(0) != 0;
						using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(((CultivationBattleComponent)(self)).ScriptComp())).GetDayCharacters().GetEnumerator())
						{
							while (true)
							{
								switch (0)
								{
								default:
									if (!enumerator.MoveNext())
									{
										break;
									}
									num = 0;
									while (true)
									{
										switch (num)
										{
										default:
											current = enumerator.Current;
											if (teamExtraBuildData.data.TryGetValue((int)current.IP, out value))
											{
												goto IL_0279;
											}
											break;
										case 1:
										{
											Dictionary<int, int>.Enumerator enumerator2 = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetScheduledAttributeRewards((CultivationCharacterData)(current)).GetEnumerator();
											try
											{
												while (true)
												{
													IL_02dd:
													num = 0;
													while (true)
													{
														switch (num)
														{
														case 3:
															value.Attributes[key] = value.Attributes.GetValueOrDefault(key) + num4;
															flag = (byte)(1) != 0;
															break;
														case 4:
														{
															VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData2 = characterExtraBuildData;
															Dictionary<int, int> attributes = new Dictionary<int, int>();
															TraceRt.ViewDirect((360834626));
															characterExtraBuildData2.Attributes = attributes;
															goto IL_0314;
														}
														case 0:
															if (!enumerator2.MoveNext())
															{
																goto end_IL_02a9;
															}
															num = 1;
															continue;
														default:
															(key, num4) = enumerator2.Current;
															if (num4 != 0)
															{
																num = 2;
																continue;
															}
															break;
														case 2:
															{
																characterExtraBuildData = value;
																if (characterExtraBuildData.Attributes == null)
																{
																	num = 4;
																	continue;
																}
																goto IL_0314;
															}
															IL_0314:
															num = 3;
															continue;
														}
														goto IL_02dd;
														continue;
														end_IL_02a9:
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
										IL_0279:
										num = 1;
									}
									continue;
								}
								break;
							}
						}
						num = 3;
						while (true)
						{
							int num8;
							int num9;
							switch (num)
							{
							case 1:
								num8 = num7;
								num9 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_04a6;
							case 0:
							{
								num8 = num7;
								TeamPresetComponent teamPresetComponent = teamPresetComponent2;
								TeamSaveData teamSaveData = teamSaveData2;
								VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData2 = teamExtraBuildData;
								TraceRt.ViewEnter((ExprUtility.Xor((-255288295), (-530908801))));
								int num10 = ((TeamPresetComponent)(teamPresetComponent)).GetStarCnt((TeamSaveData)(teamSaveData), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData2));
								TraceRt.ViewExit();
								num9 = ExprUtility.Subtract((num10), (num6));
								goto IL_04a6;
							}
							default:
							{
								int num5 = num6;
								if (!flag)
								{
									num7 = num5;
									num = 1;
								}
								else
								{
									num7 = num5;
									num = 0;
								}
								break;
							}
							case 2:
								{
									return (stars: item, addedStars: item2);
								}
								IL_04a6:
								item2 = num9;
								item = num8;
								num = 2;
								break;
							}
						}
					}
					IL_007d:
					num = 5;
					break;
					IL_01f2:
					obj2 = obj;
					num = 0;
					break;
				}
			}
		}

		public static int GetCoreBoxStarsForSettlement(this CultivationBattleComponent self, CultivationDaySettlementStepResultData result)
		{
			int num = 4;
			TeamSaveData teamSaveData2 = default;
			object obj = default;
			DungeonComponent dungeonComponent = default;
			VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData = default;
			int key3 = default;
			CultivationDaySettlementCharacterResultData cultivationDaySettlementCharacterResultData = default;
			VGame.Battle.Model.CharacterExtraBuildData value3 = default;
			TeamPresetComponent teamPresetComponent2 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					if (((TeamSaveData)(teamSaveData2)).GetCurBoardID() == 0)
					{
						goto IL_0040;
					}
					num = 5;
					break;
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 1:
					teamSaveData2 = (TeamSaveData)obj;
					if (teamSaveData2 != null)
					{
						num = 3;
						break;
					}
					goto IL_0040;
				default:
					dungeonComponent = ((Entity)(self)).DungeonComp();
					if (dungeonComponent != null)
					{
						num = 2;
						break;
					}
					obj2 = null;
					goto IL_00b3;
				case 2:
					obj2 = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)(1))) != 0);
					goto IL_00b3;
				case 5:
					{
						VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = CultivationBattleComponentSystem.CopyCoreBoxBuildData((VGame.Battle.Model.TeamExtraBuildData)(((DungeonComponent)(dungeonComponent)).GetTeamExtraBuildData((((byte)(1))) != 0)));
						Dictionary<int, CultivationDaySettlementCharacterResultData>.Enumerator enumerator = result.CharacterResults.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								default:
									if (!enumerator.MoveNext())
									{
										break;
									}
									num = 3;
									while (true)
									{
										int key;
										switch (num)
										{
										case 4:
										{
											VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData2 = characterExtraBuildData;
											Dictionary<int, int> attributes = new Dictionary<int, int>();
											TraceRt.ViewDirect((308202938));
											characterExtraBuildData2.Attributes = attributes;
											goto IL_01b9;
										}
										default:
										{
											enumerator.Current.Deconstruct(out key, out var value4);
											key3 = key;
											cultivationDaySettlementCharacterResultData = value4;
											if (cultivationDaySettlementCharacterResultData.Attributes != null)
											{
												num = 2;
												continue;
											}
											break;
										}
										case 2:
											if (teamExtraBuildData.data.TryGetValue(key3, out value3))
											{
												num = 1;
												continue;
											}
											break;
										case 1:
											characterExtraBuildData = value3;
											if (characterExtraBuildData.Attributes == null)
											{
												num = 4;
												continue;
											}
											goto IL_01b9;
										case 0:
											{
												Dictionary<int, int>.Enumerator enumerator2 = cultivationDaySettlementCharacterResultData.Attributes.GetEnumerator();
												try
												{
													while (true)
													{
														IL_01ed:
														num = 0;
														while (true)
														{
															switch (num)
															{
															case 0:
																if (!enumerator2.MoveNext())
																{
																	goto end_IL_01dc;
																}
																num = 1;
																continue;
															}
															enumerator2.Current.Deconstruct(out key, out var value);
															int key2 = key;
															int value2 = value;
															value3.Attributes[key2] = value2;
															goto IL_01ed;
															continue;
															end_IL_01dc:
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
											IL_01b9:
											num = 0;
											continue;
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
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								return ExprUtility.Multiply((-1691519837), (0));
							default:
								teamPresetComponent2 = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<TeamPresetComponent>();
								num = ((teamPresetComponent2 != null) ? 2 : 0);
								break;
							case 2:
							{
								TeamPresetComponent teamPresetComponent = teamPresetComponent2;
								TeamSaveData teamSaveData = teamSaveData2;
								TraceRt.ViewEnter((498462398));
								TeamSaveData teamSaveData3 = ((TeamSaveData)(teamSaveData)).Clone();
								TraceRt.ViewExit();
								TraceRt.ViewEnter((369519002));
								int result2 = ((TeamPresetComponent)(teamPresetComponent)).GetStarCnt((TeamSaveData)(teamSaveData3), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData));
								TraceRt.ViewExit();
								return result2;
							}
							}
						}
					}
					IL_0040:
					num = 0;
					break;
					IL_00b3:
					obj = obj2;
					num = 1;
					break;
				}
			}
		}

		private unsafe static VGame.Battle.Model.TeamExtraBuildData CopyCoreBoxBuildData(VGame.Battle.Model.TeamExtraBuildData data)
		{
			if (data != null)
			{
				return 0 switch
				{
					_ => MemoryPackSerializer.Deserialize<VGame.Battle.Model.TeamExtraBuildData>((MemoryPackSerializer.Serialize(in *(VGame.Battle.Model.TeamExtraBuildData?*)((UIntPtr)(&data)), (MemoryPackSerializerOptions?)(null))), (MemoryPackSerializerOptions?)(null)), 
				};
			}
			return new VGame.Battle.Model.TeamExtraBuildData();
		}

		public static int GetCurrentCoreBoxAllAttributes(this CultivationBattleComponent self, cfg.Cultivation.EAttributeType attributeType)
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				DungeonComponent dungeonComponent = ((Entity)(self)).DungeonComp();
				using IEnumerator<cfg.ip_character.IPCharacterEnum> enumerator = ((CultivationBattleComponent)(self)).GetCurrentCoreBoxCharacters().GetEnumerator();
				while (true)
				{
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (enumerator.MoveNext())
							{
								num2 = 0;
								continue;
							}
							return num;
						}
						break;
					}
					cfg.ip_character.IPCharacterEnum current = enumerator.Current;
					num += ((DungeonComponent)(dungeonComponent)).GetCharacterAttribute((cfg.ip_character.IPCharacterEnum)((int)current), (cfg.Cultivation.EAttributeType)((int)attributeType), (((byte)(1))) != 0);
				}
			}
			}
		}

		public static int GetTargetAllAttributes(this CultivationBattleComponent self, cfg.Cultivation.EAttributeType attributeType, bool visibleCharactersOnly = false)
		{
			int num = 1;
			CultivationScriptComponent cultivationScriptComponent = default;
			DungeonComponent dungeonComponent = default;
			int num2 = default;
			IEnumerable<CultivationCharacterData> enumerable = default;
			while (true)
			{
				IEnumerable<CultivationCharacterData> enumerable2;
				switch (num)
				{
				case 3:
					enumerable2 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetVisibleCharacters();
					goto IL_0088;
				default:
					cultivationScriptComponent = ((CultivationBattleComponent)(self)).ScriptComp();
					dungeonComponent = ((Entity)(self)).DungeonComp();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num = ((!visibleCharactersOnly) ? 0 : 3);
					break;
				case 0:
					enumerable2 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)(null));
					goto IL_0088;
				case 2:
					{
						using IEnumerator<CultivationCharacterData> enumerator = enumerable.GetEnumerator();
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
									return num2;
								}
								break;
							}
							CultivationCharacterData current = enumerator.Current;
							num2 = ExprUtility.Add((num2), (((DungeonComponent)(dungeonComponent)).GetCharacterAttribute((cfg.ip_character.IPCharacterEnum)((int)current.IP), (cfg.Cultivation.EAttributeType)((int)attributeType), (((byte)(1))) != 0)));
						}
					}
					IL_0088:
					enumerable = enumerable2;
					num = 2;
					break;
				}
			}
		}

		public static (int before, int after, bool hasNext, int remainToNext) GetCurrentCoreBoxCellPreviewMax(this CultivationBattleComponent self, int addPerception)
		{
			int num = 2;
			TeamSaveData teamSaveData = default;
			DungeonComponent dungeonComponent = default;
			BoardData boardData = default;
			while (true)
			{
				switch (num)
				{
				case 6:
				{
					TeamSaveData teamSaveData2 = teamSaveData;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = ((DungeonComponent)(dungeonComponent)).GetTeamExtraBuildData((((byte)(1))) != 0);
					TraceRt.ViewEnter((352866614));
					BoardData boardData2 = ((TeamSaveData)(teamSaveData2)).GetCurBoardData((VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (BoardData)(null));
					TraceRt.ViewExit();
					boardData = boardData2;
					num = ((boardData != null) ? 3 : 0);
					break;
				}
				case 0:
					return (before: 0, after: 0, hasNext: (byte)(0) != 0, remainToNext: -1);
				default:
					dungeonComponent = ((Entity)(self)).DungeonComp();
					num = ((dungeonComponent != null) ? 1 : 4);
					break;
				case 1:
					teamSaveData = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)(1))) != 0);
					num = ((teamSaveData == null) ? 5 : 6);
					break;
				case 5:
					return (before: 0, after: 0, hasNext: (byte)(0) != 0, remainToNext: -1);
				case 4:
					return (before: ExprUtility.Multiply((-1691519837), (0)), after: 0, hasNext: (byte)(0) != 0, remainToNext: -1);
				case 3:
				{
					int num2 = ((CultivationBattleComponent)(self)).GetTargetAllAttributes((cfg.Cultivation.EAttributeType)(2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					int num3 = ExprUtility.Add((num2), (addPerception));
					int item = ((BoardData)(boardData)).GetMaxCellCnt((num2));
					int item2 = ((BoardData)(boardData)).GetMaxCellCnt((num3));
					int num4 = CultivationBattleComponentSystem.GetRemainPerceptionToNextCell((BoardData)(boardData), (num3));
					bool item3 = ((num4 < 0) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					return (before: item, after: item2, hasNext: item3, remainToNext: num4);
				}
				}
			}
		}

		private static int GetRemainPerceptionToNextCell(BoardData boardData, int perception)
		{
			int num = 0;
			cfg.Board.CBoard cBoard = default;
			cfg.Board.CBoardUnlock cBoardUnlock = default;
			int current = default;
			while (true)
			{
				switch (num)
				{
				default:
					cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((boardData.BoardID));
					if (cBoard == null)
					{
						return -1;
					}
					num = 3;
					break;
				case 3:
					cBoardUnlock = ((cfg.Board.TbBoardUnlock)(((Tables)(CfgManager.tables)).TbBoardUnlock)).GetOrDefault((((cfg.Board.CBoard)(cBoard)).UnlockID));
					if (cBoardUnlock != null)
					{
						num = 1;
						break;
					}
					goto IL_005a;
				case 4:
					if (((BoardData)(boardData)).GetMaxCellCnt((perception)) < ((BoardData)(boardData)).GetCellCnt())
					{
						num = 2;
						break;
					}
					return -1;
				case 1:
					if (((cfg.Board.CBoardUnlock)(cBoardUnlock)).NeedPerception != null)
					{
						num = 4;
						break;
					}
					goto IL_005a;
				case 2:
					{
						int num2 = 2147483647;
						List<int>.Enumerator enumerator = ((cfg.Board.CBoardUnlock)(cBoardUnlock)).NeedPerception.GetEnumerator();
						try
						{
							while (true)
							{
								IL_015a:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (current < num2)
										{
											num2 = current;
										}
										break;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0121;
										}
										num = 1;
										continue;
									default:
										current = enumerator.Current;
										if (current > perception)
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_015a;
									continue;
									end_IL_0121:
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
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (num2 == 2147483647)
								{
									return -1;
								}
								break;
							case 1:
								return num2 - perception;
							}
							num = 1;
						}
					}
					IL_005a:
					return -1;
				}
			}
		}

		public static int GetCurrentCoreBoxUnlockCellCount(this CultivationBattleComponent self)
		{
			int num = 5;
			TeamSaveData teamSaveData2 = default;
			DungeonComponent dungeonComponent = default;
			int num2 = default;
			BoardData boardData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 6:
					teamSaveData2 = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)(1))) != 0);
					num = ((teamSaveData2 != null) ? 4 : 7);
					continue;
				case 7:
					return 0;
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 0:
					num2 = ((BoardData)(boardData)).GetFreeCellCnt();
					if (boardData.ReleaseList != null)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
				{
					TeamSaveData teamSaveData = teamSaveData2;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = ((DungeonComponent)(dungeonComponent)).GetTeamExtraBuildData((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					TraceRt.ViewEnter((520167462));
					BoardData boardData2 = ((TeamSaveData)(teamSaveData)).GetCurBoardData((VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (BoardData)(null));
					TraceRt.ViewExit();
					boardData = boardData2;
					num = ((boardData == null) ? 2 : 0);
					continue;
				}
				case 3:
					num2 = ExprUtility.Add((num2), (boardData.ReleaseList.Count));
					break;
				default:
					dungeonComponent = ((Entity)(self)).DungeonComp();
					num = ((dungeonComponent != null) ? 6 : 1);
					continue;
				}
				break;
			}
			return num2;
		}

		public static int GetCurrentCoreBoxMaxCellCnt(this CultivationBattleComponent self, int totalPerception)
		{
			int num = 5;
			TeamSaveData teamSaveData2 = default;
			DungeonComponent dungeonComponent = default;
			BoardData boardData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 3:
				{
					TeamSaveData teamSaveData = teamSaveData2;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = ((DungeonComponent)(dungeonComponent)).GetTeamExtraBuildData((((byte)(1))) != 0);
					TraceRt.ViewEnter((417974568));
					BoardData boardData2 = ((TeamSaveData)(teamSaveData)).GetCurBoardData((VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (BoardData)(null));
					TraceRt.ViewExit();
					boardData = boardData2;
					num = ((boardData == null) ? 4 : 6);
					break;
				}
				case 0:
					teamSaveData2 = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)(1))) != 0);
					num = ((teamSaveData2 == null) ? 2 : 3);
					break;
				case 4:
					return 0;
				default:
					dungeonComponent = ((Entity)(self)).DungeonComp();
					num = ((dungeonComponent != null) ? 0 : 1);
					break;
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 6:
					return ((BoardData)(boardData)).GetMaxCellCnt((totalPerception));
				}
			}
		}

		public static void GetCharacterUnlockedNumericSkills(this CultivationBattleComponent self, cfg.ip_character.IPCharacterEnum ip, int willpower, List<CNumericSkill> ret)
		{
			int num3 = default;
			DungeonComponent dungeonComponent = default;
			TeamSaveData teamSaveData = default;
						goto __obf_state_46_default;
			__obf_state_46_1:
				num3 = ((DungeonComponent)(dungeonComponent)).GetVtypeByIPCharacterEnum((cfg.ip_character.IPCharacterEnum)((int)ip));
				if (num3 == -1)
				{
					return;
				}
				goto __obf_state_46_3;
			__obf_state_46_default:
				ret.Clear();
				dungeonComponent = ((Entity)(self)).DungeonComp();
				if (dungeonComponent == null)
				{
					return;
				}
				goto __obf_state_46_0;
			__obf_state_46_0:
				teamSaveData = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)(1))) != 0);
				if (teamSaveData != null)
				{
					goto __obf_state_46_1;
				}
				return;
			__obf_state_46_3:
				{
					int num2 = ((TeamSaveData)(teamSaveData)).GetCharacterCurStyle((num3), (teamSaveData.selectBoardIdx));
					TeamPresetComponent teamPresetComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<TeamPresetComponent>();
					int num4 = num3;
					TraceRt.ViewEnter((724331954 ^ 0x31F9D0BB));
					BattleAPI.GetUnlockedNumericSkills((TeamPresetComponent)(teamPresetComponent), (num4), (num2), (willpower), (List<CNumericSkill>)(ret));
					TraceRt.ViewExit();
					return;
				}


		}
	}
}
