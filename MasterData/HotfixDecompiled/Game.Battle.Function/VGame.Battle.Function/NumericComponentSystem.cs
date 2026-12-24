namespace VGame.Battle.Function
{
	[FriendOf(typeof(NumericComponent))]
	public static class NumericComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_NumericComponent_AwakeSystem : AwakeSystem<NumericComponent>
		{
			protected override void Awake(NumericComponent self)
			{
				NumericComponentSystem.Awake((NumericComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_NumericComponent_ResetSystem : ResetSystem<NumericComponent>
		{
			protected override void Reset(NumericComponent self)
			{
				((NumericComponent)(self)).Reset();
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<NumericComponent, bool> <>9__32_0;

			internal bool <FleshTokenNumecic>b__32_0(NumericComponent x)
			{
				return ((x == null) ? 0 : 1) switch
				{
					0 => (byte)(0) != 0, 
					_ => (((Entity)(x)).IsDisposed ? 1 : 0) == 0, 
				};
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass32_0
		{
			public List<NumericComponent> targets;

			public Func<NumericComponent, bool> <>9__1;

			internal bool <FleshTokenNumecic>b__1(NumericComponent x)
			{
				return (targets.Contains(x) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
			}
		}

		[CompilerGenerated]
		private sealed class <GetTokenNumericTargets>d__33 : IEnumerable<NumericComponent>, IEnumerable, IEnumerator<NumericComponent>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private NumericComponent <>2__current;

			private int <>l__initialThreadId;

			private NumericComponent self;

			public NumericComponent <>3__self;

			private CToken conf;

			public CToken <>3__conf;

			private List<Unit>.Enumerator <>7__wrap1;

			NumericComponent IEnumerator<NumericComponent>.Current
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
			public <GetTokenNumericTargets>d__33(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = 0;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (num2 == 2)
						{
							goto IL_0042;
						}
						return;
					default:
						{
							num2 = <>1__state;
							if (num2 != -3)
							{
								break;
							}
							goto IL_0042;
						}
						IL_0042:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((NumericComponentSystem.<GetTokenNumericTargets>d__33)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 1;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = 16;
					TeamComponent teamComponent = default;
					object obj3 = default;
					Unit unit = default;
					Entity entity = default;
					TeamEntity teamEntity = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						object obj4;
						switch (num)
						{
						case 18:
						{
							Unit current = <>7__wrap1.Current;
							<>2__current = ((Entity)(current)).GetComponent<NumericComponent>();
							<>1__state = 2;
							return (byte)(1) != 0;
						}
						case 13:
							if (((CToken)(conf)).Target == (ETokenTarget)2)
							{
								num = 0;
								break;
							}
							goto IL_017e;
						case 19:
							obj = null;
							goto IL_0392;
						case 14:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 20:
							teamComponent = (TeamComponent)obj3;
							if (teamComponent == null)
							{
								obj4 = null;
								goto IL_03a0;
							}
							num = 12;
							break;
						case 11:
						{
							Entity entity2 = ((Entity)(unit)).Domain;
							if (entity2 == null)
							{
								entity = entity2;
								num = 19;
							}
							else
							{
								entity = entity2;
								num = 15;
							}
							break;
						}
						case 6:
							num = (<>7__wrap1.MoveNext() ? 18 : 5);
							break;
						case 2:
							<>2__current = self;
							<>1__state = 1;
							return (byte)(1) != 0;
						case 10:
							<>1__state = -3;
							goto IL_0235;
						case 9:
							<>1__state = -1;
							return (byte)(0) != 0;
						case 3:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 12:
							obj4 = ((TeamComponent)(teamComponent)).GetTeamByUnit((Unit)(((Unit)(unit)).RootUnit));
							goto IL_03a0;
						case 8:
							<>1__state = -1;
							unit = ((Entity)(self)).GetParent<Entity>() as Unit;
							if (!((CToken)(conf)).IsTeamToken && unit != null)
							{
								num = 7;
								break;
							}
							goto IL_0241;
						case 7:
							if (((CToken)(conf)).Target != ETokenTarget.Self)
							{
								num = 11;
								break;
							}
							goto IL_0241;
						case 17:
							teamEntity = (TeamEntity)obj2;
							num = ((teamEntity == null) ? 3 : 13);
							break;
						case 15:
							obj = ((Entity)(entity)).GetComponent<TeamComponent>();
							goto IL_0392;
						case 0:
							teamEntity = ((TeamComponent)(teamComponent)).GetOtherTeam((((TeamEntity)(teamEntity)).TeamId));
							goto IL_017e;
						case 4:
							<>7__wrap1 = ((TeamEntity)(teamEntity)).TeamMember.GetEnumerator();
							<>1__state = -3;
							goto IL_0235;
						default:
							num = <>1__state switch
							{
								2 => 10, 
								1 => 9, 
								0 => 8, 
								_ => 14, 
							};
							break;
						case 1:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 5:
							{
								((NumericComponentSystem.<GetTokenNumericTargets>d__33)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)(0) != 0;
							}
							IL_03a0:
							obj2 = obj4;
							num = 17;
							break;
							IL_017e:
							num = ((teamEntity != null) ? 4 : 1);
							break;
							IL_0241:
							num = 2;
							break;
							IL_0235:
							num = 6;
							break;
							IL_0392:
							obj3 = obj;
							num = 20;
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
			IEnumerator<NumericComponent> IEnumerable<NumericComponent>.GetEnumerator()
			{
				<GetTokenNumericTargets>d__33 obj = default;
								goto __obf_state_14_default;
				__obf_state_14_2:
					<>1__state = 0;
					obj = this;
					goto IL_009b;
				__obf_state_14_default:
					if (<>1__state == ExprUtility.Multiply((-996003215), (1729716958)))
					{
						goto __obf_state_14_0;
					}
					goto IL_0022;
				__obf_state_14_0:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_14_2;
					}
					goto IL_0022;
				__obf_state_14_3:
					obj = new <GetTokenNumericTargets>d__33(ExprUtility.Multiply((-1691519837), (0)));
					goto IL_009b;
				__obf_state_14_4:
					{
						obj.self = <>3__self;
						obj.conf = <>3__conf;
						return obj;
					}
				IL_009b:
					goto __obf_state_14_4;
				IL_0022:
					goto __obf_state_14_3;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<NumericComponent>)(this)).GetEnumerator();
			}
		}

		private static readonly int[] modifyList;

		[EntitySystem]
		private static void Awake(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00c5;
			IL_00c5:
			num = 5;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			NumericInfoArray numericInfoArray = default;
			NumericComponent numericComponent = default;
			while (true)
			{
				NumericComponent numericComponent2;
				NumericInfoArray numericInfoArray2;
				switch (num)
				{
				case 2:
					numericComponent2 = self;
					numericInfoArray2 = new NumericInfoArray(new NumericInfo[num2]);
					if (TraceRt.On)
					{
						numericInfoArray = numericInfoArray2;
						numericComponent = numericComponent2;
						num = 3;
						continue;
					}
					goto IL_00e6;
				case 3:
					numericComponent2 = numericComponent;
					numericInfoArray2 = numericInfoArray;
					TraceRt.WS((77640986));
					goto IL_00e6;
				case 0:
					num2 = 1000;
					goto IL_0084;
				case 5:
					num2 = NumericComponent.NumericIdMax;
					if (num2 < ExprUtility.Add((-2060908889), (2060908989)))
					{
						num = 0;
						continue;
					}
					goto IL_0084;
				case 1:
					{
						numericComponent.numericInfos = numericInfoArray;
						return;
					}
					IL_00e6:
					numericInfoArray = numericInfoArray2;
					numericComponent = numericComponent2;
					num = 1;
					continue;
					IL_0084:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((408531550));
			goto IL_00c5;
		}

		[EntitySystem]
		public unsafe static void Reset(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000b;
			}
			goto IL_011a;
			IL_011a:
			num = 4;
			goto IL_000b;
			IL_000b:
			HashSet<ETokenType> hashSet3 = default;
			Dictionary<ETokenType, int> dictionary2 = default;
			List<AttackModify> list = default;
			List<AttackModify> list3 = default;
			NumericComponent numericComponent = default;
			FP fP = default;
			Dictionary<ETokenType, TokenNumericBuff> dictionary = default;
			HashSet<ETokenType> hashSet = default;
			while (true)
			{
				HashSet<ETokenType> hashSet2;
				List<AttackModify> list4;
				List<AttackModify> list2;
				NumericComponent numericComponent2;
				FP fP2;
				Dictionary<ETokenType, int> dictionary4;
				Dictionary<ETokenType, TokenNumericBuff> dictionary3;
				HashSet<ETokenType> hashSet4;
				switch (num)
				{
				case 9:
					hashSet2 = hashSet3;
					TraceRt.WS((0x32867BB3 ^ 589152451));
					goto IL_024d;
				case 13:
					dictionary2.Clear();
					list4 = self.atkModifiers;
					if (TraceRt.On)
					{
						list = list4;
						num = 1;
						continue;
					}
					goto IL_0281;
				case 1:
					list4 = list;
					TraceRt.WS((166194519));
					goto IL_0281;
				case 2:
					list2 = list3;
					TraceRt.WS((206750320));
					goto IL_029b;
				case 8:
					numericComponent2 = numericComponent;
					fP2 = __TraceHelpers.W_FP((fP), (38426911));
					goto IL_02b7;
				case 7:
					dictionary4 = dictionary2;
					TraceRt.WS((32855251));
					goto IL_0267;
				case 3:
					((HashSet<ETokenType>)(hashSet3)).Clear();
					dictionary4 = self.tokenStates;
					if (TraceRt.On)
					{
						dictionary2 = dictionary4;
						num = 7;
						continue;
					}
					goto IL_0267;
				case 4:
					((NumericInfoArray*)((nint)Unsafe.AsPointer(ref self.numericInfos)))->Clear();
					dictionary3 = self.tokenModifiers;
					if (TraceRt.On)
					{
						dictionary = dictionary3;
						num = 15;
						continue;
					}
					goto IL_021c;
				case 15:
					dictionary3 = dictionary;
					TraceRt.WS((500542901));
					goto IL_021c;
				case 11:
					list3.Clear();
					((NumericComponent)(self)).ClearRandFailTime();
					numericComponent2 = self;
					fP2 = FP.Zero;
					if (TraceRt.On)
					{
						fP = fP2;
						numericComponent = numericComponent2;
						num = 8;
						continue;
					}
					goto IL_02b7;
				case 14:
					hashSet4 = hashSet;
					TraceRt.WS((ExprUtility.Add((356346732), (-126656537))));
					goto IL_0234;
				case 5:
					dictionary.Clear();
					hashSet4 = self.suppressedTokenTypes;
					if (TraceRt.On)
					{
						hashSet = hashSet4;
						num = 14;
						continue;
					}
					goto IL_0234;
				case 0:
					((HashSet<ETokenType>)(hashSet)).Clear();
					hashSet2 = self.protectedTokenTypes;
					if (TraceRt.On)
					{
						hashSet3 = hashSet2;
						num = 9;
						continue;
					}
					goto IL_024d;
				case 6:
					list.Clear();
					list2 = self.waitAddAtkModifiers;
					if (TraceRt.On)
					{
						list3 = list2;
						num = 2;
						continue;
					}
					goto IL_029b;
				case 10:
					{
						numericComponent.RoundTableSpecialDebt = fP;
						((NumericComponent)(self)).bCleared = (((byte)(1))) != 0;
						((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).CurrentScene()), (new Evt_OnNumericClear
						{
							comp = self
						}));
						return;
					}
					IL_029b:
					list3 = list2;
					num = 11;
					continue;
					IL_0234:
					hashSet = hashSet4;
					num = 0;
					continue;
					IL_024d:
					hashSet3 = hashSet2;
					num = 3;
					continue;
					IL_0281:
					list = list4;
					num = 6;
					continue;
					IL_021c:
					dictionary = dictionary3;
					num = 5;
					continue;
					IL_0267:
					dictionary2 = dictionary4;
					num = 13;
					continue;
					IL_02b7:
					fP = fP2;
					numericComponent = numericComponent2;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((244961954));
			goto IL_011a;
		}

		private unsafe static void TryAddNumeric(this NumericComponent self, ENumericId nid)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_00c8;
			IL_00c8:
			num = 0;
			goto IL_0009;
			IL_0009:
			FP defaultValue = default;
			Numeric numeric = default;
			int num2 = default;
			Func<NumericComponent, FP> func = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					defaultValue = ((Numeric)(numeric)).Default;
					goto IL_0072;
				case 4:
					numeric = ((TbNumeric)(((Tables)(CfgManager.tables)).TbNumeric)).GetOrDefault((ENumericId)((int)nid));
					num = ((numeric == null) ? 6 : 7);
					continue;
				case 0:
					num2 = (int)nid;
					if ((*(NumericInfoArray*)((nint)Unsafe.AsPointer(ref self.numericInfos)))[(num2)] != null)
					{
						return;
					}
					num = 4;
					continue;
				case 7:
					func = ((ENumericId)((int)nid)).TryGetNumericBinder();
					defaultValue = FP.Zero;
					if (((Numeric)(numeric)).Type != (ENumericType)2)
					{
						num = 3;
						continue;
					}
					if (func == null)
					{
						num = 5;
						continue;
					}
					goto IL_0072;
				case 6:
					Log.Error((string)(ZString.Concat((string)("初始化时未找到Numeric:"), (ENumericId)((int)nid))));
					return;
				case 5:
					Log.Error((string)(ZString.Concat((string)("公式值未定义公式:"), (ENumericId)((int)nid))));
					goto IL_0072;
				case 1:
					{
						NumericInfo numericInfo = new NumericInfo(((Entity)(self)).GetParent<Entity>(), num2, (int)((Numeric)(numeric)).Type, func, defaultValue, ((TbToken)(((Tables)(CfgManager.tables)).TbToken)).GetHoldCap((ENumericId)((int)nid)));
						((NumericInfoArray*)((nint)Unsafe.AsPointer(ref self.numericInfos)))->Set(((int)nid), (NumericInfo)(numericInfo));
						return;
					}
					IL_0072:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-1567424245), (-1163423709))));
			goto IL_00c8;
		}

		private static void InitNumericDict(this NumericComponent self, ENumericOwner owner)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0043;
			IL_0043:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				Tables tables = CfgManager.tables;
				IEnumerable<Numeric> enumerable = ((IEnumerable<Numeric>)(((TbNumeric)(((Tables)(tables)).TbNumeric)).DataList)).Where((Func<Numeric, bool>)((Func<Numeric, bool>)((Numeric x) =>
				{
					int num10 = 0;
					while (true)
					{
						switch (num10)
						{
						case 2:
							return ((Numeric)(x)).Owner == (ENumericOwner)3;
						default:
							num10 = ((((Numeric)(x)).Owner != owner) ? 2 : 1);
							break;
						case 1:
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						}
					}
				})));
				((NumericComponent)(self)).Reset();
				using IEnumerator<Numeric> enumerator = enumerable.GetEnumerator();
				NumericComponent numericComponent = default;
				int num5 = default;
				int num4 = default;
				Numeric current = default;
				int num2 = default;
				FP fP2 = default;
				int num8 = default;
				int num9 = default;
				NumericComponent numericComponent3 = default;
				while (true)
				{
					num = 1;
					while (true)
					{
						NumericComponent numericComponent2;
						int num6;
						int num7;
						FP fP;
						switch (num)
						{
						case 1:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 6;
							continue;
						case 4:
							numericComponent2 = numericComponent;
							num6 = num5;
							num7 = num4;
							fP = ((Numeric)(current)).Max;
							break;
						case 3:
							((NumericComponent)(self)).SetPart((ENumericId)((int)((Numeric)(current)).Id), (ENumericPart)(1), (((Numeric)(current)).Default));
							goto IL_0152;
						default:
							current = enumerator.Current;
							if (((Numeric)(current)).Type != (ENumericType)2)
							{
								num = 3;
								continue;
							}
							goto IL_0152;
						case 0:
							goto end_IL_00aa;
						case 5:
							numericComponent2 = numericComponent;
							num6 = num5;
							num7 = num4;
							fP = (num2);
							break;
						case 2:
							{
								((NumericComponent)(self)).SetPart((ENumericId)((int)((Numeric)(current)).Id), (ENumericPart)(6), (((Numeric)(current)).Min));
								num2 = ((TbToken)(((Tables)(tables)).TbToken)).GetHoldCap((ENumericId)((int)((Numeric)(current)).Id));
								ENumericId eNumericId = ((Numeric)(current)).Id;
								int num3 = 7;
								if (num2 < 0)
								{
									num4 = num3;
									num5 = (int)eNumericId;
									numericComponent = self;
									num = 4;
								}
								else
								{
									num4 = num3;
									num5 = (int)eNumericId;
									numericComponent = self;
									num = 5;
								}
								continue;
							}
							IL_0152:
							num = 2;
							continue;
						}
						fP2 = fP;
						num8 = num7;
						num9 = num6;
						numericComponent3 = numericComponent2;
						num = 0;
						continue;
						end_IL_00aa:
						break;
					}
					((NumericComponent)(numericComponent3)).SetPart((ENumericId)(num9), (ENumericPart)(num8), (fP2));
				}
			}
			}
			TraceRt.E0((394985328));
			goto IL_0043;
		}

		public static void InitDungeonNumeric(this NumericComponent self, List<NumGroup> Nums)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				((NumericComponent)(self)).BeginInitNumeric();
				List<NumGroup>.Enumerator enumerator = Nums.GetEnumerator();
				try
				{
					while (true)
					{
						IL_00b1:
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
								goto end_IL_005d;
							}
							NumGroup current = enumerator.Current;
							CChessNumericConf cChessNumericConf = ((NumGroup)(current)).Type_Ref;
							((NumericComponent)(self)).ModifyPart((ENumericId)((int)((CChessNumericConf)(cChessNumericConf)).NumericId), (ENumericPart)((int)((CChessNumericConf)(cChessNumericConf)).NumericPart), (((NumGroup)(current)).Value), (null));
							goto IL_00b1;
							continue;
							end_IL_005d:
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
				((NumericComponent)(self)).EndInitNumeric();
				return;
			}
			}
			TraceRt.E0((139287937));
			goto IL_003a;
		}

		public static void InitCharacterTemplate(this NumericComponent self, CCharacterNumeric template, BattleCharacterConf presetConf, bool bOnlyBase = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_002c;
			IL_002c:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				((NumericComponent)(self)).BeginInitNumeric();
				NumericComponentSystem.InitNumericDict((NumericComponent)(self), (ENumericOwner)(1));
				Dictionary<ENumericId, FP>.Enumerator enumerator = ((CCharacterNumeric)(template)).NumericMap.GetEnumerator();
				try
				{
					while (true)
					{
						IL_00dc:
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
								goto end_IL_0089;
							}
							KeyValuePair<ENumericId, FP> current = enumerator.Current;
							((NumericComponent)(self)).SetPart((ENumericId)((int)current.Key), (ENumericPart)(1), (current.Value));
							goto IL_00dc;
							continue;
							end_IL_0089:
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
				if (presetConf != null)
				{
					switch (0)
					{
					}
					List<(ENumericId, FP, ENumericPart, bool)>.Enumerator enumerator2 = presetConf.NumericChanges.GetEnumerator();
					try
					{
						(ENumericId, FP, ENumericPart, bool) current2 = default;
						while (true)
						{
							IL_0172:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!current2.Item4)
									{
										break;
									}
									goto IL_01b5;
								case 0:
									((NumericComponent)(self)).ModifyPart((ENumericId)((int)current2.Item1), (ENumericPart)((int)current2.Item3), (current2.Item2), (null));
									break;
								case 2:
									if (enumerator2.MoveNext())
									{
										num = 3;
										continue;
									}
									goto end_IL_0150;
								default:
									{
										current2 = enumerator2.Current;
										if (bOnlyBase)
										{
											num = 1;
											continue;
										}
										goto IL_01b5;
									}
									IL_01b5:
									num = 0;
									continue;
								}
								goto IL_0172;
								continue;
								end_IL_0150:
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
				}
				switch (0)
				{
				}
				FP fP = (TSMath.RoundToInt((((NumericComponent)(self)).GetFinalValue((ENumericId)(11)))));
				((NumericComponent)(self)).SetPart((ENumericId)(2), (ENumericPart)(7), (fP));
				((NumericComponent)(self)).SetPart((ENumericId)(2), (ENumericPart)(1), (fP));
				((NumericComponent)(self)).SetPart((ENumericId)(100), (ENumericPart)(7), (((NumericComponent)(self)).GetFinalValue((ENumericId)(98))));
				((NumericComponent)(self)).SetPart((ENumericId)(100), (ENumericPart)(1), ((ExprUtility.Multiply((-1691519837), (0)))));
				((NumericComponent)(self)).EndInitNumeric();
				return;
			}
			}
			TraceRt.E1((40594591), (bOnlyBase ? 1 : 0));
			goto IL_002c;
		}

		public unsafe static void InitArenaCharacterAttr(this NumericComponent self, IEnumerable<KeyValuePair<int, long>> numericMap, IList<(EChessNumericType type, long rawValue)> extraList)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_007d;
			IL_007d:
			num = 0;
			goto IL_0009;
			IL_0009:
			int num2 = default;
			(EChessNumericType, long) tuple = default;
			CChessNumericConf cChessNumericConf = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((NumericComponent)(self)).BeginInitNumeric();
					NumericComponentSystem.InitNumericDict((NumericComponent)(self), (ENumericOwner)(ExprUtility.Xor((-2097817526), (-2097817525))));
					if (numericMap != null)
					{
						goto IL_0074;
					}
					goto IL_0236;
				case 1:
					{
						using (IEnumerator<KeyValuePair<int, long>> enumerator = numericMap.GetEnumerator())
						{
							while (true)
							{
								IL_00bc:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0096;
										}
										num = 0;
										continue;
									}
									KeyValuePair<int, long> current = enumerator.Current;
									((NumericComponent)(self)).SetPart((ENumericId)(current.Key), (ENumericPart)(1), (FP.FromRaw((current.Value))));
									goto IL_00bc;
									continue;
									end_IL_0096:
									break;
								}
								break;
							}
						}
						goto IL_0236;
					}
					IL_0236:
					if (extraList != null)
					{
						num = 7;
						goto IL_011b;
					}
					goto IL_0272;
					IL_011b:
					while (true)
					{
						switch (num)
						{
						default:
							num2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_01f0;
						case 0:
							tuple = extraList[num2];
							cChessNumericConf = ((TbChessNumericConf)(((Tables)(CfgManager.tables)).TbChessNumericConf)).GetOrDefault((EChessNumericType)((int)tuple.Item1));
							if (cChessNumericConf != null)
							{
								num = 5;
								continue;
							}
							goto IL_015e;
						case 6:
							((NumericComponent)(self)).ModifyPart((ENumericId)((int)((CChessNumericConf)(cChessNumericConf)).NumericId), (ENumericPart)((int)((CChessNumericConf)(cChessNumericConf)).NumericPart), (FP.FromRaw((tuple.Item2))), (null));
							goto IL_015e;
						case 4:
							NumericComponentSystem.TryAddNumeric((NumericComponent)(self), (ENumericId)((int)((CChessNumericConf)(cChessNumericConf)).NumericId));
							if ((*(NumericInfoArray*)((nint)Unsafe.AsPointer(ref self.numericInfos)))[((int)((CChessNumericConf)(cChessNumericConf)).NumericId)] != null)
							{
								num = 6;
								continue;
							}
							goto IL_015e;
						case 5:
							if (((CChessNumericConf)(cChessNumericConf)).NumericId != ENumericId.None)
							{
								num = 4;
								continue;
							}
							goto IL_015e;
						case 2:
							num2 += 1;
							goto IL_01f0;
						case 3:
							break;
						case 1:
							{
								FP fP = (TSMath.RoundToInt((((NumericComponent)(self)).GetFinalValue((ENumericId)(11)))));
								((NumericComponent)(self)).SetPart((ENumericId)(2), (ENumericPart)(7), (fP));
								((NumericComponent)(self)).SetPart((ENumericId)(2), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), (fP));
								((NumericComponent)(self)).SetPart((ENumericId)(100), (ENumericPart)(7), (((NumericComponent)(self)).GetFinalValue((ENumericId)(98))));
								((NumericComponent)(self)).SetPart((ENumericId)(ExprUtility.Add((-2060908889), (2060908989))), (ENumericPart)(1), ((0)));
								((NumericComponent)(self)).EndInitNumeric();
								return;
							}
							IL_015e:
							num = 2;
							continue;
							IL_01f0:
							num = 3;
							continue;
						}
						if (num2 < extraList.Count)
						{
							num = 0;
							continue;
						}
						break;
					}
					goto IL_0272;
					IL_0272:
					num = 1;
					goto IL_011b;
				}
				break;
				IL_0074:
				num = 1;
			}
			TraceRt.E0((212093040));
			goto IL_007d;
		}

		public static void AppendCharacterNumeric(this NumericComponent self, BattleCharacterConf presetConf)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			(ENumericId, FP, ENumericPart, bool) current = default;
			while (true)
			{
				FP fP;
				switch (num)
				{
				case 1:
					((NumericComponent)(self)).BeginInitNumeric();
					if (presetConf != null)
					{
						goto IL_0024;
					}
					goto IL_0124;
				case 2:
					{
						List<(ENumericId, FP, ENumericPart, bool)>.Enumerator enumerator = presetConf.NumericChanges.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0092:
								num = 2;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (!current.Item4)
										{
											num = 1;
											continue;
										}
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_007c;
									case 1:
										((NumericComponent)(self)).ModifyPart((ENumericId)((int)current.Item1), (ENumericPart)((int)current.Item3), (current.Item2), (null));
										break;
									}
									goto IL_0092;
									continue;
									end_IL_007c:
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
						goto IL_0124;
					}
					IL_0124:
					switch (0)
					{
					}
					fP = (TSMath.RoundToInt((((NumericComponent)(self)).GetFinalValue((ENumericId)(11)))));
					((NumericComponent)(self)).SetPart((ENumericId)(2), (ENumericPart)(7), (fP));
					((NumericComponent)(self)).SetPart((ENumericId)(2), (ENumericPart)(1), (fP));
					((NumericComponent)(self)).SetPart((ENumericId)(100), (ENumericPart)(7), (((NumericComponent)(self)).GetFinalValue((ENumericId)(98))));
					((NumericComponent)(self)).SetPart((ENumericId)(ExprUtility.Add((-2060908889), (2060908989))), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), ((0)));
					((NumericComponent)(self)).EndInitNumeric();
					return;
				}
				break;
				IL_0024:
				num = 2;
			}
			TraceRt.E0((0x330274BA ^ 660389483));
			goto IL_001c;
		}

		public static void InitTeamTemplate(this NumericComponent self, int fans, int teamHpBonus, int? opponentFans = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((NumericComponent)(self)).BeginInitNumeric();
				NumericComponentSystem.InitNumericDict((NumericComponent)(self), (ENumericOwner)(2));
				((NumericComponent)(self)).SetPart((ENumericId)(92), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), ((fans)));
				((NumericComponent)(self)).SetPart((ENumericId)(80), (ENumericPart)(7), (((NumericComponent)(self)).GetFinalValue((ENumericId)(37))));
				((NumericComponent)(self)).SetPart((ENumericId)(80), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), ((0)));
				((NumericComponent)(self)).SetPart((ENumericId)(10), (ENumericPart)(2), (Formula.GetOpeningTeamHpBonus((teamHpBonus), (fans), (opponentFans))));
				((NumericComponent)(self)).SetPart((ENumericId)(ExprUtility.Xor((-2097817526), (-2097817525))), (ENumericPart)(7), (((NumericComponent)(self)).GetFinalValue((ENumericId)(10))));
				((NumericComponent)(self)).SetPart((ENumericId)(1), (ENumericPart)(1), (((NumericComponent)(self)).GetFinalValue((ENumericId)(ExprUtility.Add((-201418147), (201418157))))));
				((NumericComponent)(self)).EndInitNumeric();
				return;
			}
			TraceRt.E2((506222124), (fans), (teamHpBonus));
			goto IL_0020;
		}

		[LogTrackIgnore]
		public unsafe static FP GetFinalValue(this NumericComponent self, ENumericId key)
		{
			int num = 1;
			NumericInfo numericInfo = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return FP.Zero;
				case 2:
					return ((NumericInfo)(numericInfo)).Final;
				}
				NumericInfo numericInfo2 = (*(NumericInfoArray*)((nint)Unsafe.AsPointer(ref self.numericInfos)))[((int)key)];
				if (numericInfo2 == null)
				{
					numericInfo = numericInfo2;
					num = 0;
				}
				else
				{
					numericInfo = numericInfo2;
					num = 2;
				}
			}
		}

		[LogTrackIgnore]
		public unsafe static FP GetCurrentPercent(this NumericComponent self, int key)
		{
			int num = 1;
			NumericInfo numericInfo = default;
			while (true)
			{
				switch (num)
				{
				default:
					numericInfo = (*(NumericInfoArray*)((nint)Unsafe.AsPointer(ref self.numericInfos)))[(key)];
					if (numericInfo != null)
					{
						break;
					}
					return FP.Zero;
				case 0:
					return ((NumericInfo)(numericInfo)).CurrentPercent;
				}
				num = 0;
			}
		}

		[LogTrackIgnore]
		public static bool IsManaFull(this NumericComponent self)
		{
			return (((NumericComponent)(self)).GetCurrentPercent((100))) >= ((ExprUtility.Xor((-2097817526), (-2097817525))));
		}

		public static void Set(this NumericComponent self, ENumericId nt, FP value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_004f;
			IL_004f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((NumericComponent)(self)).SetPart((ENumericId)((int)nt), (ENumericPart)(1), (value));
				return;
			}
			int num2 = 137284348;
			long serializedValue = value._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_004f;
		}

		public static void Modify(this NumericComponent self, ENumericId nid, FP delta)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				FP fP = ((NumericComponent)(self)).GetPart((ENumericId)((int)nid), (ENumericPart)(1));
				fP = (fP) + (delta);
				((NumericComponent)(self)).Set((ENumericId)((int)nid), (fP));
				return;
			}
			}
			int num2 = 384291548;
			long serializedValue = delta._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0041;
		}

		[LogTrackIgnore]
		public unsafe static FP GetPart(this NumericComponent self, ENumericId nid, ENumericPart part)
		{
			int num = 0;
			NumericInfo numericInfo = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((NumericInfo)(numericInfo)).GetPartTotal((ENumericPart)((int)part));
				default:
					numericInfo = (*(NumericInfoArray*)((nint)Unsafe.AsPointer(ref self.numericInfos)))[((int)nid)];
					num = ((numericInfo != null) ? 1 : 2);
					break;
				case 2:
					Log.Error((string)(ZString.Format((string)("NumericInfo with key {0} not found."), (ENumericId)((int)nid))));
					return FP.Zero;
				}
			}
		}

		public static Dictionary<int, ModifierHandle> GetOrCreateDebugModifiers(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0071;
			IL_0071:
			num = 1;
			goto IL_0008;
			IL_0008:
			NumericComponent numericComponent2 = default;
			Dictionary<int, ModifierHandle> dictionary3 = default;
			Dictionary<int, ModifierHandle> dictionary = default;
			NumericComponent numericComponent = default;
			Dictionary<int, ModifierHandle> result = default;
			while (true)
			{
				NumericComponent numericComponent3;
				Dictionary<int, ModifierHandle> dictionary4;
				Dictionary<int, ModifierHandle> dictionary2;
				switch (num)
				{
				case 3:
					numericComponent3 = numericComponent2;
					dictionary4 = (dictionary3 = new Dictionary<int, ModifierHandle>());
					if (TraceRt.On)
					{
						dictionary = dictionary4;
						numericComponent = numericComponent3;
						num = 2;
						continue;
					}
					goto IL_00b6;
				case 2:
					numericComponent3 = numericComponent;
					dictionary4 = dictionary;
					TraceRt.WO((dictionary4), (496732265));
					goto IL_00b6;
				case 1:
					numericComponent2 = self;
					dictionary2 = numericComponent2.DebugModifiers;
					if (dictionary2 == null)
					{
						result = dictionary2;
						num = 3;
						continue;
					}
					goto IL_00c5;
				case 5:
					numericComponent.DebugModifiers = dictionary;
					dictionary2 = dictionary3;
					goto IL_00c5;
				case 0:
					{
						return result;
					}
					IL_00b6:
					dictionary = dictionary4;
					numericComponent = numericComponent3;
					num = 5;
					continue;
					IL_00c5:
					result = dictionary2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((329342543 ^ 0xE513A83));
			goto IL_0071;
		}

		public static void ClearDebugModifiers(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_003d;
			IL_003d:
			num = 0;
			goto IL_0008;
			IL_0008:
			Dictionary<int, ModifierHandle> dictionary3 = default;
			Dictionary<int, ModifierHandle> dictionary2 = default;
			while (true)
			{
				Dictionary<int, ModifierHandle> dictionary;
				switch (num)
				{
				case 1:
					dictionary3.Clear();
					goto case 5;
				case 0:
				{
					Dictionary<int, ModifierHandle> debugModifiers = self.DebugModifiers;
					if (debugModifiers == null)
					{
						dictionary2 = debugModifiers;
						num = 5;
					}
					else
					{
						dictionary2 = debugModifiers;
						num = 2;
					}
					continue;
				}
				case 6:
					dictionary = dictionary3;
					TraceRt.WS((132895908));
					goto IL_00c8;
				case 2:
					dictionary = dictionary2;
					if (TraceRt.On)
					{
						dictionary3 = dictionary;
						num = 6;
						continue;
					}
					goto IL_00c8;
				case 5:
					num = 3;
					continue;
				case 3:
					{
						((NumericComponent)(self)).bCleared = (((byte)(0))) != 0;
						return;
					}
					IL_00c8:
					dictionary3 = dictionary;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-1319989450), (-1272645925))));
			goto IL_003d;
		}

		public unsafe static void SetPart(this NumericComponent self, ENumericId nid, ENumericPart part, FP value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0030;
			IL_0030:
			num = 3;
			goto IL_000b;
			IL_000b:
			NumericInfo numericInfo = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((NumericInfo)(numericInfo)).SetBase((value));
					return;
				case 3:
					NumericComponentSystem.TryAddNumeric((NumericComponent)(self), (ENumericId)((int)nid));
					numericInfo = (*(NumericInfoArray*)((nint)Unsafe.AsPointer(ref self.numericInfos)))[((int)nid)];
					num = ((part == (ENumericPart)(1)) ? 1 : 2);
					continue;
				case 2:
					((NumericInfo)(numericInfo)).RestorePart(((int)part));
					((NumericInfo)(numericInfo)).AddModifier((ENumericPart)((int)part), (value), (null));
					return;
				}
				break;
			}
			int num2 = 6363999;
			long serializedValue = value._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0030;
		}

		public unsafe static ModifierHandle ForceModifyPart(this NumericComponent self, ENumericId nid, ENumericPart part, FP value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_005f;
			IL_005f:
			num = 1;
			goto IL_0008;
			IL_0008:
			NumericInfo numericInfo = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					NumericComponentSystem.TryAddNumeric((NumericComponent)(self), (ENumericId)((int)nid));
					numericInfo = (*(NumericInfoArray*)((nint)Unsafe.AsPointer(ref self.numericInfos)))[((int)nid)];
					num = ((part == (ENumericPart)(1)) ? 3 : 2);
					continue;
				case 2:
					return ((NumericInfo)(numericInfo)).AddModifier((ENumericPart)((int)part), (value), (null));
				case 3:
					return default;
				}
				break;
			}
			int num2 = 0x6066B90E ^ 2024556075;
			long serializedValue = value._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_005f;
		}

		[LogTrackIgnore]
		public static FP GetPercentValue(this NumericComponent self, ENumericId nid, FP value, EValueAddType type)
		{
			int num;
			switch (type)
			{
			default:
				return FP.Zero;
			case EValueAddType.CurPercent:
				num = 1;
				goto IL_0008;
			case EValueAddType.MaxPercent:
				num = 0;
				goto IL_0008;
			case EValueAddType.Value:
				num = 2;
				goto IL_0008;
			case EValueAddType.LostPercent:
				{
					num = 3;
					goto IL_0008;
				}
				IL_0008:
				return num switch
				{
					0 => (((NumericComponent)(self)).GetPart((ENumericId)((int)nid), (ENumericPart)(7))) * (value), 
					1 => (((NumericComponent)(self)).GetFinalValue((ENumericId)((int)nid))) * (value), 
					3 => ((((NumericComponent)(self)).GetPart((ENumericId)((int)nid), (ENumericPart)(7))) - (((NumericComponent)(self)).GetFinalValue((ENumericId)((int)nid)))) * (value), 
					_ => value, 
				};
			}
		}

		public unsafe static ModifierHandle ModifyPart(this NumericComponent self, ENumericId nid, ENumericPart part, FP delta, object owner = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000b;
			}
			goto IL_013c;
			IL_013c:
			num = 13;
			goto IL_000b;
			IL_000b:
			Numeric numeric = default;
			NumericInfo numericInfo = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					((NumericComponent)(self)).SetPart((ENumericId)((int)nid), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), ((((NumericComponent)(self)).GetFinalValue((ENumericId)((int)nid))) + ((((NumericComponent)(self)).GetFinalValue((ENumericId)((int)nid))) * (delta))));
					return default;
				case 12:
					((NumericComponent)(self)).SetPart((ENumericId)((int)nid), (ENumericPart)((int)part), ((((NumericComponent)(self)).GetPart((ENumericId)((int)nid), (ENumericPart)((int)part))) + (delta)));
					return default;
				case 1:
					num = ((((Numeric)(numeric)).Type != ENumericType.Dynamic) ? 0 : 6);
					continue;
				case 14:
					((NumericComponent)(self)).SetPart((ENumericId)((int)nid), (ENumericPart)((int)part), ((((NumericComponent)(self)).GetPart((ENumericId)((int)nid), (ENumericPart)((int)part))) + (delta)));
					return default;
				case 9:
					((NumericComponent)(self)).SetPart((ENumericId)((int)nid), (ENumericPart)(1), ((((NumericComponent)(self)).GetPart((ENumericId)((int)nid), (ENumericPart)(1))) + (delta)));
					return default;
				case 0:
					num = ((part == (ENumericPart)(1)) ? 14 : 8);
					continue;
				case 10:
					Log.Error((string)(ZString.Format((string)("数值配置未找到: {0}"), (ENumericId)((int)nid))));
					return default;
				case 3:
					Log.Error((string)(ZString.Format((string)("ModifyPart 动态值配置错误 {0} {1} delta={2}"), (ENumericId)((int)nid), (ENumericPart)((int)part), (delta))));
					return default;
				case 2:
					((NumericComponent)(self)).SetPart((ENumericId)((int)nid), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), ((((NumericComponent)(self)).GetFinalValue((ENumericId)((int)nid))) + ((((NumericComponent)(self)).GetPart((ENumericId)((int)nid), (ENumericPart)(7))) * (delta))));
					return default;
				case 6:
					switch (ExprUtility.Subtract(((int)part), (1)))
					{
					case 1:
					case 3:
						num = 9;
						break;
					case 0:
					case 5:
					case 6:
						num = 12;
						break;
					default:
						num = 3;
						break;
					case 4:
						num = 2;
						break;
					case 2:
						num = 7;
						break;
					}
					continue;
				case 4:
					Log.Error((string)(ZString.Format((string)("对象身上没有此Numeric: {0}"), (ENumericId)((int)nid))));
					return default;
				case 13:
					numericInfo = (*(NumericInfoArray*)((nint)Unsafe.AsPointer(ref self.numericInfos)))[((int)nid)];
					num = ((numericInfo != null) ? 5 : 4);
					continue;
				case 5:
					numeric = ((TbNumeric)(((Tables)(CfgManager.tables)).TbNumeric)).GetOrDefault((ENumericId)((int)nid));
					num = ((numeric == null) ? 10 : 1);
					continue;
				case 8:
					return ((NumericInfo)(numericInfo)).AddModifier((ENumericPart)((int)part), (delta), (owner));
				}
				break;
			}
			int num2 = 311018374;
			long serializedValue = delta._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_013c;
		}

		public unsafe static void RestorePart(this NumericComponent self, ENumericId nid, ENumericPart part, ModifierHandle op)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0051;
			IL_0051:
			num = 1;
			goto IL_0008;
			IL_0008:
			NumericInfo numericInfo = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					numericInfo = (*(NumericInfoArray*)((nint)Unsafe.AsPointer(ref self.numericInfos)))[((int)nid)];
					num = ((numericInfo != null) ? 3 : 0);
					continue;
				case 0:
					Log.Error((string)(ZString.Format((string)("对象身上没有此Numeric: {0}"), (ENumericId)((int)nid))));
					return;
				case 3:
					((NumericInfo)(numericInfo)).RemoveModifier((op));
					return;
				}
				break;
			}
			TraceRt.E0((29342130));
			goto IL_0051;
		}

		public unsafe static void ModifyModifier(this NumericComponent self, ModifierHandle handle, FP value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00a6;
			IL_00a6:
			num = 3;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.Error((string)(ZString.Format((string)("ModifyModifier: 越界，numericId={0}, numericInfos.Length={0}"), ((handle.NumericId)), (((NumericInfoArray*)((nint)Unsafe.AsPointer(ref self.numericInfos)))->Length))));
					return;
				case 3:
					num = ((handle.NumericId < ((NumericInfoArray*)((nint)Unsafe.AsPointer(ref self.numericInfos)))->Length) ? 2 : 1);
					continue;
				case 2:
					((NumericInfo)((*(NumericInfoArray*)((nint)Unsafe.AsPointer(ref self.numericInfos)))[(handle.NumericId)])).ModifyModifier((handle), (value));
					return;
				}
				break;
			}
			int num2 = 242144831;
			long serializedValue = value._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_00a6;
		}

		public unsafe static void RemoveModifier(this NumericComponent self, ModifierHandle handle)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0080;
			IL_0080:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 3:
					Log.Error((string)(ZString.Format((string)("ModifyModifier: 越界，numericId={0}, numericInfos.Length={0}"), ((handle.NumericId)), (((NumericInfoArray*)((nint)Unsafe.AsPointer(ref self.numericInfos)))->Length))));
					return;
				case 2:
					num = ((handle.NumericId < ((NumericInfoArray*)((nint)Unsafe.AsPointer(ref self.numericInfos)))->Length) ? 0 : 3);
					continue;
				case 0:
					((NumericInfo)((*(NumericInfoArray*)((nint)Unsafe.AsPointer(ref self.numericInfos)))[(handle.NumericId)])).RemoveModifier((handle));
					return;
				}
				break;
			}
			TraceRt.E0((481381666));
			goto IL_0080;
		}

		public unsafe static FP GetModifierValue(this NumericComponent self, ModifierHandle handle)
		{
			int num = 2;
			NumericInfo numericInfo = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					Log.Error((string)(ZString.Format((string)("GetModifierValue: 越界，numericId={0}, numericInfos.Length={1}"), ((handle.NumericId)), (((NumericInfoArray*)((nint)Unsafe.AsPointer(ref self.numericInfos)))->Length))));
					return FP.Zero;
				case 0:
					numericInfo = (*(NumericInfoArray*)((nint)Unsafe.AsPointer(ref self.numericInfos)))[(handle.NumericId)];
					if (numericInfo == null)
					{
						return FP.Zero;
					}
					num = 1;
					break;
				default:
					num = ((handle.NumericId < ((NumericInfoArray*)((nint)Unsafe.AsPointer(ref self.numericInfos)))->Length) ? 0 : 3);
					break;
				case 1:
					return ((NumericInfo)(numericInfo)).GetModifierValueByHandle((handle));
				}
			}
		}

		public static void ClearRandFailTime(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((DeterministicDictionary<EExpression, int>)(self.RandExpFTimes)).Clear();
				((DeterministicDictionary<Vector2_Int, DeterministicDictionary<int, int>>)(self.RandSkillFTimes)).Clear();
				return;
			}
			TraceRt.E0((439365366));
			goto IL_0018;
		}

		internal static void ResetOpeningRandomHistory(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_005c;
			IL_005c:
			num = 0;
			goto IL_000b;
			IL_000b:
			DeterministicDictionary<EExpression, int> deterministicDictionary2 = default;
			NumericComponent numericComponent3 = default;
			DeterministicDictionary<Vector2_Int, DeterministicDictionary<int, int>> deterministicDictionary4 = default;
			NumericComponent numericComponent5 = default;
			NumericComponent numericComponent = default;
			FP fP = default;
			while (true)
			{
				NumericComponent numericComponent2;
				DeterministicDictionary<EExpression, int> deterministicDictionary;
				NumericComponent numericComponent4;
				DeterministicDictionary<Vector2_Int, DeterministicDictionary<int, int>> deterministicDictionary3;
				NumericComponent numericComponent6;
				FP fP2;
				switch (num)
				{
				case 0:
					numericComponent2 = self;
					deterministicDictionary = new DeterministicDictionary<EExpression, int>(0);
					if (TraceRt.On)
					{
						deterministicDictionary2 = deterministicDictionary;
						numericComponent3 = numericComponent2;
						num = 7;
						continue;
					}
					goto IL_0110;
				case 1:
					numericComponent3.RandExpFTimes = deterministicDictionary2;
					numericComponent4 = self;
					deterministicDictionary3 = new DeterministicDictionary<Vector2_Int, DeterministicDictionary<int, int>>(0);
					if (TraceRt.On)
					{
						deterministicDictionary4 = deterministicDictionary3;
						numericComponent5 = numericComponent4;
						num = 2;
						continue;
					}
					goto IL_012b;
				case 4:
					numericComponent6 = numericComponent;
					fP2 = __TraceHelpers.W_FP((fP), (275720391));
					goto IL_0148;
				case 5:
					numericComponent5.RandSkillFTimes = deterministicDictionary4;
					numericComponent6 = self;
					fP2 = FP.Zero;
					if (TraceRt.On)
					{
						fP = fP2;
						numericComponent = numericComponent6;
						num = 4;
						continue;
					}
					goto IL_0148;
				case 2:
					numericComponent4 = numericComponent5;
					deterministicDictionary3 = deterministicDictionary4;
					TraceRt.WO((deterministicDictionary3), (390336725));
					goto IL_012b;
				case 7:
					numericComponent2 = numericComponent3;
					deterministicDictionary = deterministicDictionary2;
					TraceRt.WO((deterministicDictionary), (174613846));
					goto IL_0110;
				case 3:
					{
						numericComponent.RoundTableSpecialDebt = fP;
						return;
					}
					IL_0148:
					fP = fP2;
					numericComponent = numericComponent6;
					num = 3;
					continue;
					IL_0110:
					deterministicDictionary2 = deterministicDictionary;
					numericComponent3 = numericComponent2;
					num = 1;
					continue;
					IL_012b:
					deterministicDictionary4 = deterministicDictionary3;
					numericComponent5 = numericComponent4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((422640621));
			goto IL_005c;
		}

		public static int GetRandFialNum(this NumericComponent self, EExpression expression)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_003e;
			IL_003e:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 3:
					((DeterministicDictionary<EExpression, int>)(self.RandExpFTimes))[(EExpression)((int)expression)] = (0);
					goto IL_0084;
				case 0:
					if (!((DeterministicDictionary<EExpression, int>)(self.RandExpFTimes)).ContainsKey((EExpression)((int)expression)))
					{
						num = 3;
						continue;
					}
					goto IL_0084;
				case 2:
					{
						return ((DeterministicDictionary<EExpression, int>)(self.RandExpFTimes))[(EExpression)((int)expression)];
					}
					IL_0084:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((293225168));
			goto IL_003e;
		}

		public static int GetSkillRandFialNum(this NumericComponent self, int skillID, int skillLevel, int idx)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 1;
			goto IL_0008;
			IL_0008:
			Vector2_Int vector2_Int = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					vector2_Int = new Vector2_Int(skillID, skillLevel);
					if (!((DeterministicDictionary<Vector2_Int, DeterministicDictionary<int, int>>)(self.RandSkillFTimes)).ContainsKey((vector2_Int)))
					{
						num = 2;
						continue;
					}
					goto IL_006c;
				case 4:
					((DeterministicDictionary<int, int>)(((DeterministicDictionary<Vector2_Int, DeterministicDictionary<int, int>>)(self.RandSkillFTimes))[(vector2_Int)]))[(idx)] = (0);
					goto IL_0041;
				case 2:
					((DeterministicDictionary<Vector2_Int, DeterministicDictionary<int, int>>)(self.RandSkillFTimes))[(vector2_Int)] = (DeterministicDictionary<int, int>)(new DeterministicDictionary<int, int>(ExprUtility.Multiply((1057169443), (1866974592))));
					goto IL_006c;
				case 3:
					if (!((DeterministicDictionary<int, int>)(((DeterministicDictionary<Vector2_Int, DeterministicDictionary<int, int>>)(self.RandSkillFTimes))[(vector2_Int)])).ContainsKey((idx)))
					{
						num = 4;
						continue;
					}
					goto IL_0041;
				case 0:
					{
						return ((DeterministicDictionary<int, int>)(((DeterministicDictionary<Vector2_Int, DeterministicDictionary<int, int>>)(self.RandSkillFTimes))[(vector2_Int)]))[(idx)];
					}
					IL_006c:
					num = 3;
					continue;
					IL_0041:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E3((ExprUtility.Multiply((1403416943), (179185620))), (skillID), (skillLevel), (idx));
			goto IL_0031;
		}

		public static void SetRandFialNum(this NumericComponent self, EExpression expression, bool bSuccess)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0049;
			IL_0049:
			num = 2;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!((DeterministicDictionary<EExpression, int>)(self.RandExpFTimes)).ContainsKey((EExpression)((int)expression)))
					{
						num = 4;
						continue;
					}
					goto IL_0099;
				case 4:
					((DeterministicDictionary<EExpression, int>)(self.RandExpFTimes))[(EExpression)((int)expression)] = (0);
					goto IL_0099;
				case 1:
					((DeterministicDictionary<EExpression, int>)(self.RandExpFTimes))[(EExpression)((int)expression)] = (0);
					return;
				case 3:
					{
						DeterministicDictionary<EExpression, int> randExpFTimes = self.RandExpFTimes;
						int num2 = ((DeterministicDictionary<EExpression, int>)(randExpFTimes))[(EExpression)((int)expression)];
						((DeterministicDictionary<EExpression, int>)(randExpFTimes))[(EExpression)((int)expression)] = (num2 + (1));
						return;
					}
					IL_0099:
					num = (bSuccess ? 1 : 3);
					continue;
				}
				break;
			}
			TraceRt.E1((70701089), (bSuccess ? 1 : 0));
			goto IL_0049;
		}

		public static void SetSkillRandFialNum(this NumericComponent self, int skillID, int skillLevel, int idx, bool bSuccess)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_006e;
			IL_006e:
			num = 3;
			goto IL_0008;
			IL_0008:
			Vector2_Int vector2_Int = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (!((DeterministicDictionary<int, int>)(((DeterministicDictionary<Vector2_Int, DeterministicDictionary<int, int>>)(self.RandSkillFTimes))[(vector2_Int)])).ContainsKey((idx)))
					{
						num = 5;
						continue;
					}
					goto IL_00a6;
				case 0:
					((DeterministicDictionary<int, int>)(((DeterministicDictionary<Vector2_Int, DeterministicDictionary<int, int>>)(self.RandSkillFTimes))[(vector2_Int)]))[(idx)] = (0);
					return;
				case 1:
					((DeterministicDictionary<Vector2_Int, DeterministicDictionary<int, int>>)(self.RandSkillFTimes))[(vector2_Int)] = (DeterministicDictionary<int, int>)(new DeterministicDictionary<int, int>(128));
					goto IL_0052;
				case 5:
					((DeterministicDictionary<int, int>)(((DeterministicDictionary<Vector2_Int, DeterministicDictionary<int, int>>)(self.RandSkillFTimes))[(vector2_Int)]))[(idx)] = (0);
					goto IL_00a6;
				case 3:
					vector2_Int = new Vector2_Int(skillID, skillLevel);
					if (!((DeterministicDictionary<Vector2_Int, DeterministicDictionary<int, int>>)(self.RandSkillFTimes)).ContainsKey((vector2_Int)))
					{
						num = 1;
						continue;
					}
					goto IL_0052;
				case 2:
					{
						DeterministicDictionary<int, int> deterministicDictionary = ((DeterministicDictionary<Vector2_Int, DeterministicDictionary<int, int>>)(self.RandSkillFTimes))[(vector2_Int)];
						int num2 = ((DeterministicDictionary<int, int>)(deterministicDictionary))[(idx)];
						((DeterministicDictionary<int, int>)(deterministicDictionary))[(idx)] = (num2 + ExprUtility.Xor((-2097817526), (-2097817525)));
						return;
					}
					IL_00a6:
					num = ((!bSuccess) ? 2 : 0);
					continue;
					IL_0052:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E4((90061049), (skillID), (skillLevel), (idx), (bSuccess ? 1 : 0));
			goto IL_006e;
		}

		public static void InitTokenNumeric(this NumericComponent self, bool team)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<CToken>.Enumerator enumerator = ((TbToken)(((Tables)(CfgManager.tables)).TbToken)).DataList.GetEnumerator();
				try
				{
					CToken current = default;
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
									num = 3;
									continue;
								}
								return;
							default:
								current = enumerator.Current;
								if (((CToken)(current)).State == 0)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								((NumericComponent)(self)).SetPart((ENumericId)((int)((CToken)(current)).HoldNum), (ENumericPart)(6), ((ExprUtility.Multiply((-1691519837), (0)))));
								((NumericComponent)(self)).SetPart((ENumericId)((int)((CToken)(current)).HoldNum), (ENumericPart)(1), ((ExprUtility.Multiply((-1691519837), (0)))));
								((NumericComponent)(self)).SetPart((ENumericId)((int)((CToken)(current)).HoldNum), (ENumericPart)(7), (NumericComponentSystem.GetDefaultTokenMax((CToken)(current))));
								if (!team)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								((NumericComponent)(self)).SetPart((ENumericId)((int)((CToken)(current)).ActiveNum), (ENumericPart)(6), ((0)));
								((NumericComponent)(self)).SetPart((ENumericId)((int)((CToken)(current)).ActiveNum), (ENumericPart)(1), ((0)));
								((NumericComponent)(self)).SetPart((ENumericId)((int)((CToken)(current)).ActiveNum), (ENumericPart)(7), ((999)));
								((NumericComponent)(self)).SetPart((ENumericId)((int)((CToken)(current)).CostNum), (ENumericPart)(6), ((0)));
								((NumericComponent)(self)).SetPart((ENumericId)((int)((CToken)(current)).CostNum), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), ((ExprUtility.Xor((-2097817526), (-2097817525)))));
								((NumericComponent)(self)).SetPart((ENumericId)((int)((CToken)(current)).CostNum), (ENumericPart)(7), ((999)));
								((NumericComponent)(self)).FleshTokenNumecic((ETokenType)((int)((CToken)(current)).Type));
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
			TraceRt.E1((334636066), (team ? 1 : 0));
			goto IL_0041;
		}

		public unsafe static void FleshTokenNumecic(this NumericComponent self, ETokenType type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_002b;
			IL_002b:
			num = 3;
			goto IL_0009;
			IL_0009:
			TokenNumericBuff value = default;
			CToken cToken = default;
			<>c__DisplayClass32_0 obj = default;
			Dictionary<NumericComponent, List<ModifierHandle>>.KeyCollection keyCollection = default;
			Dictionary<ETokenType, TokenNumericBuff> dictionary8 = default;
			int num8 = default;
			<>c__DisplayClass32_0 obj3 = default;
			IEnumerable<NumericComponent> enumerable2 = default;
			Dictionary<ETokenType, TokenNumericBuff> dictionary5 = default;
			int num5 = default;
			TokenNumericBuff tokenNumericBuff = default;
			TokenNumericBuff tokenNumericBuff6 = default;
			TokenNumericBuff tokenNumericBuff5 = default;
			CToken cToken3 = default;
			Func<NumericComponent, bool> func3 = default;
			Func<NumericComponent, bool> func = default;
			Dictionary<NumericComponent, List<ModifierHandle>> dictionary2 = default;
			NumericComponent numericComponent2 = default;
			int num3 = default;
			FP fP2 = default;
			int num2 = default;
			NumericComponent current3 = default;
			ModifierHandle modifierHandle3 = default;
			List<ModifierHandle> value2 = default;
			List<ModifierHandle> list2 = default;
			NumericComponent numericComponent4 = default;
			Dictionary<NumericComponent, List<ModifierHandle>> dictionary4 = default;
			ModifierHandle modifierHandle2 = default;
			List<ModifierHandle> list4 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (value.Config != cToken)
					{
						num = 1;
						continue;
					}
					goto IL_01f3;
				case 3:
					obj = new <>c__DisplayClass32_0();
					cToken = ((ETokenType)((int)type)).GetTokenCfg((Entity)(((Entity)(self)).GetParent<Entity>()));
					self.tokenModifiers.TryGetValue(type, out value);
					if (value != null)
					{
						num = 0;
						continue;
					}
					goto IL_01f3;
				case 1:
					{
						Dictionary<NumericComponent, List<ModifierHandle>>.Enumerator enumerator = value.Targets.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00d0:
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
										goto end_IL_00bf;
									}
									KeyValuePair<NumericComponent, List<ModifierHandle>> current = enumerator.Current;
									NumericComponentSystem.RemoveTokenNumericModifiers((NumericComponent)(current.Key), (List<ModifierHandle>)(current.Value));
									goto IL_00d0;
									continue;
									end_IL_00bf:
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
						num = 4;
						goto IL_0149;
					}
					IL_0149:
					while (true)
					{
						Dictionary<NumericComponent, List<ModifierHandle>>.KeyCollection keyCollection2;
						Func<NumericComponent, bool> func4;
						Dictionary<ETokenType, TokenNumericBuff> dictionary7;
						int num7;
						<>c__DisplayClass32_0 obj2;
						IEnumerable<NumericComponent> enumerable;
						Func<NumericComponent, bool> func2;
						Dictionary<ETokenType, TokenNumericBuff> dictionary6;
						int num6;
						TokenNumericBuff tokenNumericBuff2;
						TokenNumericBuff tokenNumericBuff3;
						TokenNumericBuff tokenNumericBuff4;
						CToken cToken2;
						switch (num)
						{
						case 8:
							keyCollection2 = keyCollection;
							func4 = (obj.<>9__1 = obj.<FleshTokenNumecic>b__1);
							goto IL_03dd;
						case 11:
							dictionary7 = dictionary8;
							num7 = num8;
							TraceRt.WS((ExprUtility.Xor((-1457332401), (-1289579389))));
							goto IL_0351;
						case 2:
							obj2 = obj3;
							enumerable = enumerable2;
							func2 = (<>c.<>9__32_0 = (NumericComponent x) => ((x == null) ? 0 : 1) switch
							{
								0 => (byte)(0) != 0, 
								_ => (((Entity)(x)).IsDisposed ? 1 : 0) == 0, 
							});
							goto IL_03bb;
						case 7:
							dictionary6 = dictionary5;
							num6 = num5;
							tokenNumericBuff2 = tokenNumericBuff;
							TraceRt.WS((ExprUtility.Multiply((61446673), (652871358))));
							goto IL_0397;
						case 9:
						{
							TokenNumericBuff tokenNumericBuff7 = tokenNumericBuff6;
							tokenNumericBuff5.Config = cToken3;
							value = tokenNumericBuff7;
							dictionary6 = self.tokenModifiers;
							num6 = (int)type;
							tokenNumericBuff2 = value;
							if (TraceRt.On)
							{
								tokenNumericBuff = tokenNumericBuff2;
								num5 = num6;
								dictionary5 = dictionary6;
								num = 7;
								continue;
							}
							goto IL_0397;
						}
						case 5:
							tokenNumericBuff3 = tokenNumericBuff6;
							tokenNumericBuff4 = tokenNumericBuff5;
							cToken2 = cToken3;
							TraceRt.WO((cToken2), (182930507));
							goto IL_0373;
						case 10:
							tokenNumericBuff3 = new TokenNumericBuff();
							tokenNumericBuff4 = tokenNumericBuff3;
							cToken2 = cToken;
							if (TraceRt.On)
							{
								cToken3 = cToken2;
								tokenNumericBuff5 = tokenNumericBuff4;
								tokenNumericBuff6 = tokenNumericBuff3;
								num = 5;
								continue;
							}
							goto IL_0373;
						case 6:
							break;
						default:
							dictionary7 = self.tokenModifiers;
							num7 = (int)type;
							if (TraceRt.On)
							{
								num8 = num7;
								dictionary8 = dictionary7;
								num = 11;
								continue;
							}
							goto IL_0351;
						case 1:
							obj3.targets = ((IEnumerable<NumericComponent>)(((IEnumerable<NumericComponent>)(((IEnumerable<NumericComponent>)(enumerable2)).Where((Func<NumericComponent, bool>)(func3)))).Distinct())).ToList();
							keyCollection2 = value.Targets.Keys;
							func4 = obj.<>9__1;
							if (func4 == null)
							{
								func = func4;
								keyCollection = keyCollection2;
								num = 8;
								continue;
							}
							goto IL_03dd;
						case 3:
							obj2 = obj;
							enumerable = NumericComponentSystem.GetTokenNumericTargets((NumericComponent)(self), (CToken)(cToken));
							func2 = <>c.<>9__32_0;
							if (func2 == null)
							{
								func3 = func2;
								enumerable2 = enumerable;
								obj3 = obj2;
								num = 2;
								continue;
							}
							goto IL_03bb;
						case 12:
							goto IL_0330;
						case 0:
							{
								List<NumericComponent>.Enumerator enumerator2 = ((IEnumerable<NumericComponent>)(((IEnumerable<NumericComponent>)(keyCollection)).Where((Func<NumericComponent, bool>)(func)))).ToList().GetEnumerator();
								try
								{
									while (true)
									{
										IL_043a:
										num = 1;
										while (true)
										{
											Dictionary<NumericComponent, List<ModifierHandle>> dictionary;
											NumericComponent numericComponent;
											switch (num)
											{
											case 0:
												goto IL_042e;
											case 3:
												dictionary = dictionary2;
												numericComponent = numericComponent2;
												TraceRt.WS((ExprUtility.Xor((1224113779), (1248648515))));
												break;
											default:
											{
												NumericComponent current2 = enumerator2.Current;
												NumericComponentSystem.RemoveTokenNumericModifiers((NumericComponent)(current2), (List<ModifierHandle>)(value.Targets[current2]));
												dictionary = value.Targets;
												numericComponent = current2;
												if (TraceRt.On)
												{
													numericComponent2 = numericComponent;
													dictionary2 = dictionary;
													num = 3;
													continue;
												}
												break;
											}
											case 1:
												if (enumerator2.MoveNext())
												{
													num = 2;
													continue;
												}
												goto end_IL_0415;
											}
											numericComponent2 = numericComponent;
											dictionary2 = dictionary;
											num = 0;
											continue;
											IL_042e:
											dictionary2.Remove(numericComponent2);
											goto IL_043a;
											continue;
											end_IL_0415:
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
								num = 3;
								while (true)
								{
									FP fP3;
									int num4;
									switch (num)
									{
									case 0:
										if (num3 == 0)
										{
											num = 5;
											break;
										}
										fP3 = FP.Zero;
										goto IL_05c3;
									case 1:
										num4 = 1;
										goto IL_05b5;
									case 2:
										num4 = (((Unit)(((Entity)(self)).GetParent<Entity>() as Unit)).IsEffectSuppressed() ? 1 : 0);
										goto IL_05b5;
									default:
										num = ((!((HashSet<ETokenType>)(self.suppressedTokenTypes)).Contains((ETokenType)((int)type))) ? 2 : 1);
										break;
									case 5:
										fP3 = ((NumericComponent)(self)).GetFinalValue((ENumericId)((int)((CToken)(cToken)).HoldNum));
										goto IL_05c3;
									case 4:
										{
											FP fP = fP2;
											enumerator2 = obj.targets.GetEnumerator();
											try
											{
												while (true)
												{
													num = 0;
													while (true)
													{
														switch (num)
														{
														case 4:
															if (num2 >= ((CToken)(cToken)).Num.Count)
															{
																break;
															}
															num = 6;
															continue;
														default:
															num2 = ExprUtility.Multiply((-1691519837), (0));
															goto IL_0896;
														case 3:
															((NumericComponent)(current3)).ModifyModifier((modifierHandle3), ((((NumGroup)(((CToken)(cToken)).Num[num2])).Value) * (fP)));
															goto IL_0817;
														case 5:
															num2 += ExprUtility.Xor((-2097817526), (-2097817525));
															goto IL_0896;
														case 2:
															if ((*(NumericInfoArray*)((nint)Unsafe.AsPointer(ref current3.numericInfos)))[(modifierHandle3.NumericId)] != null)
															{
																num = 3;
																continue;
															}
															goto IL_0817;
														case 6:
															modifierHandle3 = value2[num2];
															if (((ModifierHandle*)((nint)(&modifierHandle3)))->IsValid)
															{
																num = 2;
																continue;
															}
															goto IL_0817;
														case 0:
															{
																if (!enumerator2.MoveNext())
																{
																	return;
																}
																num = 0;
																while (true)
																{
																	Dictionary<NumericComponent, List<ModifierHandle>> dictionary3;
																	NumericComponent numericComponent3;
																	List<ModifierHandle> list;
																	switch (num)
																	{
																	case 3:
																		value2 = new List<ModifierHandle>();
																		dictionary3 = value.Targets;
																		numericComponent3 = current3;
																		list = value2;
																		if (TraceRt.On)
																		{
																			list2 = list;
																			numericComponent4 = numericComponent3;
																			dictionary4 = dictionary3;
																			num = 2;
																			continue;
																		}
																		goto IL_067c;
																	case 2:
																		dictionary3 = dictionary4;
																		numericComponent3 = numericComponent4;
																		list = list2;
																		TraceRt.WS((530402263));
																		goto IL_067c;
																	case 1:
																		goto end_IL_05ea;
																		IL_067c:
																		list2 = list;
																		numericComponent4 = numericComponent3;
																		dictionary4 = dictionary3;
																		num = 1;
																		continue;
																	}
																	current3 = enumerator2.Current;
																	if (!value.Targets.TryGetValue(current3, out value2))
																	{
																		num = 3;
																		continue;
																	}
																	goto IL_08cd;
																	continue;
																	end_IL_05ea:
																	break;
																}
																dictionary4[numericComponent4] = list2;
																List<NumGroup>.Enumerator enumerator3 = ((CToken)(cToken)).Num.GetEnumerator();
																try
																{
																	while (true)
																	{
																		IL_075c:
																		num = 1;
																		while (true)
																		{
																			List<ModifierHandle> list3;
																			ModifierHandle modifierHandle;
																			switch (num)
																			{
																			default:
																			{
																				NumGroup current4 = enumerator3.Current;
																				CChessNumericConf cChessNumericConf = ((NumGroup)(current4)).Type_Ref;
																				list3 = value2;
																				modifierHandle = ((NumericComponent)(current3)).ModifyPart((ENumericId)((int)((CChessNumericConf)(cChessNumericConf)).NumericId), (ENumericPart)((int)((CChessNumericConf)(cChessNumericConf)).NumericPart), ((((NumGroup)(current4)).Value) * (fP)), (null));
																				if (TraceRt.On)
																				{
																					modifierHandle2 = modifierHandle;
																					list4 = list3;
																					num = 2;
																					continue;
																				}
																				break;
																			}
																			case 2:
																				list3 = list4;
																				modifierHandle = modifierHandle2;
																				TraceRt.WS((104215691));
																				break;
																			case 1:
																				if (!enumerator3.MoveNext())
																				{
																					goto end_IL_06b7;
																				}
																				num = 3;
																				continue;
																			case 0:
																				goto IL_0768;
																			}
																			modifierHandle2 = modifierHandle;
																			list4 = list3;
																			num = 0;
																			continue;
																			IL_0768:
																			list4.Add(modifierHandle2);
																			goto IL_075c;
																			continue;
																			end_IL_06b7:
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
															IL_0817:
															num = 5;
															continue;
															IL_08cd:
															num = 1;
															continue;
															IL_0896:
															num = 4;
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
													((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
													break;
												}
											}
										}
										IL_05c3:
										fP2 = fP3;
										num = 4;
										break;
										IL_05b5:
										num3 = num4;
										num = 0;
										break;
									}
								}
							}
							IL_0397:
							tokenNumericBuff = tokenNumericBuff2;
							num5 = num6;
							dictionary5 = dictionary6;
							num = 6;
							continue;
							IL_03bb:
							func3 = func2;
							enumerable2 = enumerable;
							obj3 = obj2;
							num = 1;
							continue;
							IL_0351:
							num8 = num7;
							dictionary8 = dictionary7;
							num = 12;
							continue;
							IL_0373:
							cToken3 = cToken2;
							tokenNumericBuff5 = tokenNumericBuff4;
							tokenNumericBuff6 = tokenNumericBuff3;
							num = 9;
							continue;
							IL_03dd:
							func = func4;
							keyCollection = keyCollection2;
							num = 0;
							continue;
						}
						break;
					}
					dictionary5[(ETokenType)num5] = tokenNumericBuff;
					goto IL_022c;
					IL_0330:
					dictionary8.Remove((ETokenType)num8);
					value = null;
					goto IL_01f3;
					IL_022c:
					num = 3;
					goto IL_0149;
					IL_01f3:
					if (cToken == null)
					{
						return;
					}
					if (value == null)
					{
						num = 10;
						goto IL_0149;
					}
					goto IL_022c;
				}
				break;
			}
			TraceRt.E0((236664013));
			goto IL_002b;
		}

		[IteratorStateMachine(typeof(<GetTokenNumericTargets>d__33))]
		private static IEnumerable<NumericComponent> GetTokenNumericTargets(this NumericComponent self, CToken conf)
		{
			return new <GetTokenNumericTargets>d__33(-2)
			{
				<>3__self = self,
				<>3__conf = conf
			};
		}

		private unsafe static void RemoveTokenNumericModifiers(NumericComponent target, List<ModifierHandle> modifiers)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0068;
			IL_0068:
			num = 0;
			goto IL_0008;
			IL_0008:
			ModifierHandle current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (target != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					if (((Entity)(target)).IsDisposed)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
				{
					List<ModifierHandle>.Enumerator enumerator = modifiers.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
									if ((*(NumericInfoArray*)((nint)Unsafe.AsPointer(ref target.numericInfos)))[(current.NumericId)] != null)
									{
										num = 0;
										continue;
									}
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									return;
								default:
									current = enumerator.Current;
									if (((ModifierHandle*)((nint)(&current)))->IsValid)
									{
										num = 2;
										continue;
									}
									break;
								case 0:
									((NumericComponent)(target)).RemoveModifier((current));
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
				break;
			}
			TraceRt.E0((369688377));
			goto IL_0068;
		}

		public unsafe static void ForceClearTokenHold(this NumericComponent self, ENumericId holdNum, int amount)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			NumericComponent numericComponent = default;
			int num2 = default;
			ENumericId forceClearingTokenHold = default;
			NumericInfo numericInfo = default;
			int num3 = default;
			NumericComponent numericComponent2 = default;
			while (true)
			{
				NumericComponent numericComponent4;
				int num5;
				switch (num)
				{
				case 0:
					numericComponent4 = numericComponent;
					num5 = TraceRt.WI((num2), (451733113));
					goto IL_0081;
				case 1:
					forceClearingTokenHold = self.forceClearingTokenHold;
					numericComponent4 = self;
					num5 = (int)holdNum;
					if (TraceRt.On)
					{
						num2 = num5;
						numericComponent = numericComponent4;
						num = 0;
						continue;
					}
					goto IL_0081;
				case 3:
					{
						numericComponent.forceClearingTokenHold = (ENumericId)num2;
						try
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									return;
								case 1:
									((NumericInfo)(numericInfo)).ForceReduceValue(((amount)));
									return;
								}
								NumericInfo numericInfo2 = (*(NumericInfoArray*)((nint)Unsafe.AsPointer(ref self.numericInfos)))[((int)holdNum)];
								if (numericInfo2 == null)
								{
									numericInfo = numericInfo2;
									num = 0;
								}
								else
								{
									numericInfo = numericInfo2;
									num = 1;
								}
							}
						}
						finally
						{
							num = 0;
							while (true)
							{
								NumericComponent numericComponent3;
								int num4;
								switch (num)
								{
								default:
									numericComponent3 = self;
									num4 = (int)forceClearingTokenHold;
									if (TraceRt.On)
									{
										num3 = num4;
										numericComponent2 = numericComponent3;
										num = 1;
										continue;
									}
									goto IL_0150;
								case 1:
									numericComponent3 = numericComponent2;
									num4 = TraceRt.WI((num3), (342230834));
									goto IL_0150;
								case 2:
									{
										numericComponent2.forceClearingTokenHold = (ENumericId)num3;
										break;
									}
									IL_0150:
									num3 = num4;
									numericComponent2 = numericComponent3;
									num = 2;
									continue;
								}
								break;
							}
						}
					}
					IL_0081:
					num2 = num5;
					numericComponent = numericComponent4;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((253704006), (amount));
			goto IL_0029;
		}

		public static void RefreshAllTokenNumeric(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_008f;
			IL_008f:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (self.tokenModifiers.Count <= 0)
					{
						return;
					}
					num = 4;
					continue;
				case 3:
					if (self == null)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					if (((Entity)(self)).IsDisposed)
					{
						return;
					}
					num = 0;
					continue;
				case 4:
				{
					List<ETokenType>.Enumerator enumerator = ((IEnumerable<ETokenType>)(self.tokenModifiers.Keys)).ToList().GetEnumerator();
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
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 0;
									continue;
								}
								break;
							}
							ETokenType current = enumerator.Current;
							((NumericComponent)(self)).FleshTokenNumecic((ETokenType)((int)current));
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
			TraceRt.E0((390862951));
			goto IL_008f;
		}

		internal static bool IsTokenBuffEffectSuppressed(this NumericComponent self)
		{
			int num = 1;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((Unit)(unit)).IsEffectSuppressed();
				case 3:
					num = ((((HashSet<ETokenType>)(self.suppressedTokenTypes)).Count > 0) ? 4 : 2);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					unit = ((Entity)(self)).GetParent<Entity>() as Unit;
					num = ((unit == null) ? 0 : 3);
					break;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		internal static void RefreshTokenBuffEffectFactor(this NumericComponent self, bool wasSuppressed)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_000c;
			}
			goto IL_0168;
			IL_0168:
			num = 7;
			goto IL_000c;
			IL_000c:
			NumericComponent numericComponent3 = default;
			int num5 = default;
			FP fP2 = default;
			bool flag = default;
			NumericComponent numericComponent = default;
			int num3 = default;
			TeamEntity teamEntity = default;
			Unit unit5 = default;
			Evt_PointEvent evt_PointEvent = default;
			ref Evt_PointEvent reference3 = default;
			Unit unit4 = default;
			Unit unit2 = default;
			ref Evt_PointEvent reference = default;
			int eventID = default;
			while (true)
			{
				NumericComponent numericComponent2;
				int num4;
				FP fP;
				Unit unit3;
				ref Evt_PointEvent reference2;
				int num6;
				switch (num)
				{
				case 9:
					((NumericComponent)(numericComponent3)).Set((ENumericId)(num5), (fP2));
					if (wasSuppressed != flag)
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					numericComponent2 = numericComponent;
					num4 = num3;
					fP = FP.One;
					goto IL_01f1;
				case 5:
					numericComponent2 = numericComponent;
					num4 = num3;
					fP = FP.Zero;
					goto IL_01f1;
				case 11:
					if (((TeamEntity)(teamEntity)).IsInInit())
					{
						return;
					}
					num = 4;
					continue;
				case 4:
				{
					Unit unit6 = unit5;
					evt_PointEvent = new Evt_PointEvent
					{
						Unit = unit5,
						UnitId = ((Unit)(unit5)).LogicId,
						Team = teamEntity,
						TeamId = ((TeamEntity)(teamEntity)).TeamId
					};
					if (!flag)
					{
						reference3 = ref evt_PointEvent;
						unit4 = unit6;
						num = 8;
					}
					else
					{
						reference3 = ref evt_PointEvent;
						unit4 = unit6;
						num = 12;
					}
					continue;
				}
				case 8:
					unit3 = unit4;
					reference2 = ref reference3;
					num6 = 1045;
					goto IL_0223;
				case 3:
					unit5 = ((Entity)(self)).GetParent<Entity>() as Unit;
					if (unit5 == null)
					{
						return;
					}
					num = 1;
					continue;
				case 7:
					if (!((Entity)(self)).IsDisposed)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					teamEntity = ((Entity)(unit5)).获取队伍();
					if (teamEntity == null)
					{
						return;
					}
					num = 11;
					continue;
				case 12:
					unit3 = unit4;
					reference2 = ref reference3;
					num6 = 1044;
					goto IL_0223;
				case 1:
				{
					flag = ((NumericComponent)(self)).IsTokenBuffEffectSuppressed();
					int num2 = 265;
					if (!flag)
					{
						num3 = num2;
						numericComponent = self;
						num = 0;
					}
					else
					{
						num3 = num2;
						numericComponent = self;
						num = 5;
					}
					continue;
				}
				case 6:
					{
						Unit unit = unit2;
						reference.EventID = eventID;
						((Entity)(unit)).FireBattlePoint((evt_PointEvent));
						return;
					}
					IL_01f1:
					fP2 = fP;
					num5 = num4;
					numericComponent3 = numericComponent2;
					num = 9;
					continue;
					IL_0223:
					eventID = num6;
					reference = ref reference2;
					unit2 = unit3;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E1((265122379), (wasSuppressed ? 1 : 0));
			goto IL_0168;
		}

		public static void SuppressTokenBuff(this NumericComponent self, ETokenType type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00b0;
			IL_00b0:
			num = 2;
			goto IL_000b;
			IL_000b:
			HashSet<ETokenType> hashSet2 = default;
			int num3 = default;
			bool flag = default;
			while (true)
			{
				HashSet<ETokenType> hashSet;
				int num2;
				switch (num)
				{
				case 2:
					if (((HashSet<ETokenType>)(self.protectedTokenTypes)).Contains((ETokenType)((int)type)))
					{
						return;
					}
					num = 4;
					continue;
				case 1:
					if (!((HashSet<ETokenType>)(hashSet2)).Add((ETokenType)(num3)))
					{
						return;
					}
					num = 0;
					continue;
				case 4:
					flag = ((NumericComponent)(self)).IsTokenBuffEffectSuppressed();
					hashSet = self.suppressedTokenTypes;
					num2 = (int)type;
					if (TraceRt.On)
					{
						num3 = num2;
						hashSet2 = hashSet;
						num = 3;
						continue;
					}
					goto IL_00e1;
				case 3:
					hashSet = hashSet2;
					num2 = num3;
					TraceRt.WS((91709446));
					goto IL_00e1;
				case 0:
					{
						((NumericComponent)(self)).FleshTokenNumecic((ETokenType)((int)type));
						((NumericComponent)(self)).RefreshTokenBuffEffectFactor(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00e1:
					num3 = num2;
					hashSet2 = hashSet;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((490251413));
			goto IL_00b0;
		}

		public static void UnsuppressTokenBuff(this NumericComponent self, ETokenType type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0084;
			IL_0084:
			num = 2;
			goto IL_0008;
			IL_0008:
			HashSet<ETokenType> hashSet2 = default;
			int num3 = default;
			bool flag = default;
			while (true)
			{
				HashSet<ETokenType> hashSet;
				int num2;
				switch (num)
				{
				case 0:
					if (!((HashSet<ETokenType>)(hashSet2)).Remove((ETokenType)(num3)))
					{
						return;
					}
					num = 4;
					continue;
				case 1:
					hashSet = hashSet2;
					num2 = num3;
					TraceRt.WS((4612229));
					goto IL_00ad;
				case 2:
					flag = ((NumericComponent)(self)).IsTokenBuffEffectSuppressed();
					hashSet = self.suppressedTokenTypes;
					num2 = (int)type;
					if (TraceRt.On)
					{
						num3 = num2;
						hashSet2 = hashSet;
						num = 1;
						continue;
					}
					goto IL_00ad;
				case 4:
					{
						((NumericComponent)(self)).FleshTokenNumecic((ETokenType)((int)type));
						((NumericComponent)(self)).RefreshTokenBuffEffectFactor(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00ad:
					num3 = num2;
					hashSet2 = hashSet;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((69854224));
			goto IL_0084;
		}

		public static void ProtectTokenBuff(this NumericComponent self, ETokenType type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_00d4;
			IL_00d4:
			num = 7;
			goto IL_0008;
			IL_0008:
			HashSet<ETokenType> hashSet4 = default;
			int num5 = default;
			bool flag = default;
			int num3 = default;
			HashSet<ETokenType> hashSet2 = default;
			while (true)
			{
				HashSet<ETokenType> hashSet3;
				int num4;
				HashSet<ETokenType> hashSet;
				int num2;
				switch (num)
				{
				case 2:
					hashSet3 = hashSet4;
					num4 = num5;
					TraceRt.WS((362674357));
					goto IL_011e;
				case 0:
					if (((HashSet<ETokenType>)(hashSet4)).Add((ETokenType)(num5)))
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					((NumericComponent)(self)).FleshTokenNumecic((ETokenType)((int)type));
					((NumericComponent)(self)).RefreshTokenBuffEffectFactor(((flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 3:
					flag = ((NumericComponent)(self)).IsTokenBuffEffectSuppressed();
					hashSet = self.suppressedTokenTypes;
					num2 = (int)type;
					if (TraceRt.On)
					{
						num3 = num2;
						hashSet2 = hashSet;
						num = 5;
						continue;
					}
					goto IL_013a;
				case 4:
					if (((HashSet<ETokenType>)(hashSet2)).Remove((ETokenType)(num3)))
					{
						num = 1;
						continue;
					}
					return;
				case 7:
					hashSet3 = self.protectedTokenTypes;
					num4 = (int)type;
					if (TraceRt.On)
					{
						num5 = num4;
						hashSet4 = hashSet3;
						num = 2;
						continue;
					}
					goto IL_011e;
				case 5:
					{
						hashSet = hashSet2;
						num2 = num3;
						TraceRt.WS((505595843));
						goto IL_013a;
					}
					IL_011e:
					num5 = num4;
					hashSet4 = hashSet3;
					num = 0;
					continue;
					IL_013a:
					num3 = num2;
					hashSet2 = hashSet;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((198737079));
			goto IL_00d4;
		}

		public static void UnprotectTokenBuff(this NumericComponent self, ETokenType type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_004b;
			IL_004b:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			HashSet<ETokenType> hashSet = default;
			while (true)
			{
				HashSet<ETokenType> hashSet2;
				int num3;
				switch (num)
				{
				case 0:
					hashSet2 = self.protectedTokenTypes;
					num3 = (int)type;
					if (TraceRt.On)
					{
						num2 = num3;
						hashSet = hashSet2;
						num = 1;
						continue;
					}
					goto IL_007e;
				case 1:
					hashSet2 = hashSet;
					num3 = num2;
					TraceRt.WS((264955990));
					goto IL_007e;
				case 2:
					{
						((HashSet<ETokenType>)(hashSet)).Remove((ETokenType)(num2));
						return;
					}
					IL_007e:
					num2 = num3;
					hashSet = hashSet2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((21436052));
			goto IL_004b;
		}

		public static void SetTokenState(this Entity owner, ETokenType type, int state)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_006c;
			IL_006c:
			num = 12;
			goto IL_0008;
			IL_0008:
			NumericComponent numericComponent = default;
			int num7 = default;
			Dictionary<ETokenType, int> dictionary4 = default;
			int num6 = default;
			int num4 = default;
			Dictionary<ETokenType, int> dictionary3 = default;
			NumericComponent numericComponent3 = default;
			Dictionary<ETokenType, int> dictionary = default;
			NumericComponent numericComponent2 = default;
			int num8 = default;
			while (true)
			{
				Dictionary<ETokenType, int> dictionary5;
				int num9;
				Dictionary<ETokenType, int> dictionary2;
				int num3;
				int num5;
				NumericComponent numericComponent4;
				Dictionary<ETokenType, int> dictionary6;
				int num2;
				switch (num)
				{
				case 12:
					if (owner == null)
					{
						return;
					}
					num = 7;
					continue;
				case 9:
					dictionary5 = numericComponent.tokenStates;
					num9 = (int)type;
					if (TraceRt.On)
					{
						num7 = num9;
						dictionary4 = dictionary5;
						num = 5;
						continue;
					}
					goto IL_024f;
				case 5:
					dictionary5 = dictionary4;
					num9 = num7;
					TraceRt.WS((ExprUtility.Multiply((-1657216819), (1975957378))));
					goto IL_024f;
				case 7:
					numericComponent = ((Entity)(owner)).GetComponent<NumericComponent>();
					if (numericComponent == null)
					{
						return;
					}
					num = 16;
					continue;
				case 13:
					dictionary2 = numericComponent.tokenStates;
					num3 = (int)type;
					num5 = state;
					if (TraceRt.On)
					{
						num6 = num5;
						num4 = num3;
						dictionary3 = dictionary2;
						num = 2;
						continue;
					}
					goto IL_026f;
				case 0:
					numericComponent4 = numericComponent3;
					dictionary6 = new Dictionary<ETokenType, int>();
					if (TraceRt.On)
					{
						dictionary = dictionary6;
						numericComponent2 = numericComponent4;
						num = 14;
						continue;
					}
					goto IL_0224;
				case 14:
					numericComponent4 = numericComponent2;
					dictionary6 = dictionary;
					TraceRt.WO((dictionary6), (160828589));
					goto IL_0224;
				case 16:
					numericComponent3 = numericComponent;
					if (numericComponent3.tokenStates == null)
					{
						num = 0;
						continue;
					}
					goto IL_00ae;
				case 15:
					if (num8 == state)
					{
						return;
					}
					num = ((state != 0) ? 13 : 9);
					continue;
				case 10:
				{
					if (numericComponent.tokenStates.TryGetValue(type, out var value))
					{
						num2 = value;
						goto IL_0233;
					}
					num = 4;
					continue;
				}
				case 3:
					dictionary4.Remove((ETokenType)num7);
					goto IL_020a;
				case 11:
					dictionary3[(ETokenType)num4] = num6;
					goto IL_020a;
				case 2:
					dictionary2 = dictionary3;
					num3 = num4;
					num5 = num6;
					TraceRt.WS((235071035));
					goto IL_026f;
				case 8:
					numericComponent2.tokenStates = dictionary;
					goto IL_00ae;
				case 4:
					num2 = 0;
					goto IL_0233;
				case 6:
					{
						((NumericComponent)(numericComponent)).FleshTokenNumecic((ETokenType)((int)type));
						return;
					}
					IL_020a:
					num = 6;
					continue;
					IL_0233:
					num8 = num2;
					num = 15;
					continue;
					IL_026f:
					num6 = num5;
					num4 = num3;
					dictionary3 = dictionary2;
					num = 11;
					continue;
					IL_024f:
					num7 = num9;
					dictionary4 = dictionary5;
					num = 3;
					continue;
					IL_00ae:
					num = 10;
					continue;
					IL_0224:
					dictionary = dictionary6;
					numericComponent2 = numericComponent4;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E1((414458248), (state));
			goto IL_006c;
		}

		public static Entity GetTokenHolder(this Unit unit, CToken conf)
		{
			int num = 3;
			TeamComponent teamComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					TeamComponent teamComponent2 = ((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>();
					if (teamComponent2 == null)
					{
						teamComponent = teamComponent2;
						num = 0;
					}
					else
					{
						teamComponent = teamComponent2;
						num = 1;
					}
					break;
				}
				case 0:
					return null;
				default:
					if (!((CToken)(conf)).IsTeamToken)
					{
						return unit;
					}
					num = 2;
					break;
				case 1:
					return ((TeamComponent)(teamComponent)).GetTeamByUnit((Unit)(unit));
				}
			}
		}

		private static FP GetDefaultTokenMax(CToken conf)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_00b7;
			IL_00b7:
			num = 3;
			goto IL_0008;
			IL_0008:
			Numeric numeric = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return FP.MaxValue;
				case 4:
				{
					Numeric numeric2 = ((TbNumeric)(((Tables)(CfgManager.tables)).TbNumeric)).GetOrDefault((ENumericId)((int)((CToken)(conf)).HoldNum));
					if (numeric2 == null)
					{
						numeric = numeric2;
						num = 0;
					}
					else
					{
						numeric = numeric2;
						num = 2;
					}
					continue;
				}
				case 3:
					num = ((((CToken)(conf)).Max >= 0) ? 1 : 4);
					continue;
				case 1:
					return (((CToken)(conf)).Max);
				case 2:
					return ((Numeric)(numeric)).Max;
				}
				break;
			}
			TraceRt.E0((433980959));
			goto IL_00b7;
		}

		public static void SetTokenMax(this Entity owner, ETokenType type, int max)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0053;
			IL_0053:
			num = 1;
			goto IL_000b;
			IL_000b:
			NumericComponent numericComponent = default;
			CToken cToken = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					NumericComponent numericComponent2 = ((Entity)(owner)).GetComponent<NumericComponent>();
					if (numericComponent2 == null)
					{
						numericComponent = numericComponent2;
						num = 0;
					}
					else
					{
						numericComponent = numericComponent2;
						num = 3;
					}
					continue;
				}
				case 0:
					return;
				case 3:
					((NumericComponent)(numericComponent)).SetPart((ENumericId)((int)((CToken)(cToken)).HoldNum), (ENumericPart)(7), ((TSMath.Max((ExprUtility.Multiply((-1691519837), (0))), (max)))));
					return;
				case 1:
					cToken = ((ETokenType)((int)type)).GetTokenCfg((ExprUtility.Multiply((-1691519837), (0))));
					if (cToken == null || owner == null)
					{
						return;
					}
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((190835481), (max));
			goto IL_0053;
		}

		public static void RestoreTokenMax(this Entity owner, ETokenType type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00c4;
			IL_00c4:
			num = 1;
			goto IL_000b;
			IL_000b:
			NumericComponent numericComponent = default;
			CToken cToken = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					NumericComponent numericComponent2 = ((Entity)(owner)).GetComponent<NumericComponent>();
					if (numericComponent2 == null)
					{
						numericComponent = numericComponent2;
						num = 0;
					}
					else
					{
						numericComponent = numericComponent2;
						num = 4;
					}
					continue;
				}
				case 0:
					return;
				case 4:
					((NumericComponent)(numericComponent)).SetPart((ENumericId)((int)((CToken)(cToken)).HoldNum), (ENumericPart)(7), (NumericComponentSystem.GetDefaultTokenMax((CToken)(cToken))));
					return;
				case 1:
					cToken = ((ETokenType)((int)type)).GetTokenCfg((0));
					if (cToken == null || owner == null)
					{
						return;
					}
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((0x318683 ^ 315811939));
			goto IL_00c4;
		}

		[LogTrackIgnore]
		private unsafe static void AppendModSources(ModifierList[] numericAdditiveOpDic, ref BattleModSources sources, FP value)
		{
			VGame.Battle.Model.BuffGraph buffGraph = default;
			NumericOp numericOp = default;
			int num2 = default;
			PassiveSkillInstance ownerSkill = default;
			ModifierList modifierList = default;
			int num3 = default;
						goto __obf_state_15_default;
			__obf_state_15_6:
				buffGraph = numericOp.owner as VGame.Battle.Model.BuffGraph;
				if (buffGraph != null)
				{
					goto __obf_state_15_0;
				}
				return;
			__obf_state_15_8:
				num2 = 0;
				goto IL_01dc;
			__obf_state_15_4:
				if (!((BattleModSources*)((nint)Unsafe.AsPointer(ref sources)))->Add((((PassiveSkillInstance)(ownerSkill)).skill.SourceID), (((PassiveSkillInstance)(ownerSkill)).skill.level)))
				{
					return;
				}
				goto __obf_state_15_9;
			__obf_state_15_12:
				numericOp = ((ModifierList)(modifierList)).Get((num2));
				if (numericOp.owner != null)
				{
					goto __obf_state_15_6;
				}
				goto IL_00ac;
			__obf_state_15_7:
				num3 = 0;
				goto IL_00c1;
			__obf_state_15_3:
				if (num2 >= ((ModifierList)(modifierList)).Count)
				{
					goto IL_00ac;
				}
				goto __obf_state_15_12;
			__obf_state_15_2:
				modifierList = numericAdditiveOpDic[modifyList[num3]];
				if (modifierList != null)
				{
					goto __obf_state_15_8;
				}
				goto IL_00ac;
			__obf_state_15_11:
				if (num3 < modifyList.Length)
				{
					goto __obf_state_15_2;
				}
				return;
			__obf_state_15_1:
				ownerSkill = buffGraph.buff.ownerSkill;
				if (ownerSkill == null)
				{
					return;
				}
				goto __obf_state_15_4;
			__obf_state_15_default:
				if ((value) <= ((0)) || numericAdditiveOpDic == null)
				{
					return;
				}
				goto __obf_state_15_7;
			__obf_state_15_5:
				num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_00c1;
			__obf_state_15_9:
				num2 += 1;
				goto IL_01dc;
			__obf_state_15_0:
				{
					if (buffGraph.buff != null)
					{
						goto __obf_state_15_1;
					}
					return;
				}
			IL_00c1:
				goto __obf_state_15_11;
			IL_01dc:
				goto __obf_state_15_3;
			IL_00ac:
				goto __obf_state_15_5;


		}

		public unsafe static void HealHp(this Entity entity, FP value, EValueAddType type = EValueAddType.Value, object owner = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_0053;
			IL_0053:
			num = 3;
			goto IL_0009;
			IL_0009:
			TeamEntity teamEntity = default;
			NumericComponent numericComponent = default;
			ModifierHandle modifierHandle = default;
			FP fP = default;
			Evt_HealJumpText evt_HealJumpText = default;
			NumericInfo numericInfo = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent3;
				switch (num)
				{
				case 1:
				{
					entity = ((Entity)(entity)).GetRelativeEntity((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
					teamEntity = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as TeamEntity;
					numericComponent = ((Entity)(teamEntity)).GetComponent<NumericComponent>();
					FP fP2 = ((NumericComponent)(((Entity)(entity)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(121));
					FP fP3 = (((NumericComponent)(numericComponent)).GetPercentValue((ENumericId)(ExprUtility.Xor((-2097817526), (-2097817525))), (value), (EValueAddType)((int)type))) * (fP2);
					modifierHandle = ((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(83), (ENumericPart)(2), (fP3), (owner));
					eventDispatcherComponent3 = ((Entity)(((Entity)(entity)).ClientScene())).GetComponent<EventDispatcherComponent>();
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(entity)).DomainScene()), (new Evt_PointEvent
					{
						Unit = (entity as Unit),
						Team = teamEntity,
						UnitId = ((Entity)(entity)).LogicIdOrZero(),
						TeamId = ((TeamEntity)(teamEntity)).TeamId,
						EventID = BPDef.PreHealHp,
						IsTeam = ((byte)(1) != 0)
					}));
					((Entity)(entity)).FireBattlePoint((new Evt_PointEvent
					{
						Unit = (entity as Unit),
						Team = teamEntity,
						UnitId = ((Entity)(entity)).LogicIdOrZero(),
						TeamId = ((TeamEntity)(teamEntity)).TeamId,
						EventID = BPDef.PreHealHp,
						IsTeam = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
					}));
					FP fP4 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(1));
					((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(1), (ENumericPart)(1), (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(83))), (null));
					FP value2 = (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(1))) - (fP4);
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(entity)).DomainScene()), (new Evt_PointEvent
					{
						Unit = (entity as Unit),
						Team = teamEntity,
						UnitId = ((Entity)(entity)).LogicIdOrZero(),
						TeamId = ((TeamEntity)(teamEntity)).TeamId,
						EventID = BPDef.PostHealHp,
						IsTeam = ((byte)(1) != 0)
					}));
					((Entity)(entity)).FireBattlePoint((new Evt_PointEvent
					{
						Unit = (entity as Unit),
						Team = teamEntity,
						UnitId = ((Entity)(entity)).LogicIdOrZero(),
						TeamId = ((TeamEntity)(teamEntity)).TeamId,
						EventID = BPDef.PostHealHp,
						IsTeam = ((byte)(1) != 0)
					}));
					fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(83));
					evt_HealJumpText = new Evt_HealJumpText
					{
						jumpTextType = (JumpTextType)9,
						Owner = (entity as Unit),
						Target = (entity as Unit),
						OwnerId = ((Entity)(entity)).LogicIdOrZero(),
						TargetId = ((Entity)(entity)).LogicIdOrZero(),
						Value = value2,
						ModificationIndicator = (fP) - (fP3)
					};
					NumericInfoArray numericInfoArray = ((NumericComponent)(numericComponent)).NumericInfos;
					numericInfo = (*(NumericInfoArray*)((nint)(&numericInfoArray)))[(84)];
					if (numericInfo != null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent3;
						num = 0;
						continue;
					}
					goto IL_04c4;
				}
				case 0:
					eventDispatcherComponent3 = eventDispatcherComponent2;
					NumericComponentSystem.AppendModSources((((NumericInfo)(numericInfo)).ModifierList), ref *(BattleModSources*)((UIntPtr)(&evt_HealJumpText.ModSources)), (fP));
					goto IL_04c4;
				case 3:
					if ((value) <= ((0)))
					{
						return;
					}
					num = 1;
					continue;
				case 4:
					{
						EventDispatcherComponent eventDispatcherComponent = eventDispatcherComponent2;
						((EventSystem)(Singleton<EventSystem>.Instance)).PublishPresentation((Scene)(((Entity)(entity)).DomainScene()), in *(Evt_HealJumpText*)((UIntPtr)(&evt_HealJumpText)));
						((NumericComponent)(numericComponent)).RestorePart((ENumericId)(83), (ENumericPart)(2), (modifierHandle));
						((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_HealEvent
						{
							Unit = (entity as Unit),
							Target = teamEntity
						}));
						return;
					}
					IL_04c4:
					eventDispatcherComponent2 = eventDispatcherComponent3;
					num = 4;
					continue;
				}
				break;
			}
			int num2 = 335776361;
			long serializedValue = value._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0053;
		}

		public unsafe static void HealGuard(this Unit unit, Unit healTarget, FP value, EValueAddType type = EValueAddType.Value, object owner = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_000c;
			}
			goto IL_06ee;
			IL_06ee:
			num = 10;
			goto IL_000c;
			IL_000c:
			TeamEntity teamEntity = default;
			FP fP3 = default;
			ModifierHandle modifierHandle = default;
			EventDispatcherComponent eventDispatcherComponent8 = default;
			Evt_PointEvent evt_PointEvent = default;
			ref Evt_PointEvent reference7 = default;
			Scene scene2 = default;
			EventSystem eventSystem2 = default;
			NumericComponent numericComponent10 = default;
			int num12 = default;
			int num10 = default;
			NumericComponent numericComponent7 = default;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			ref Evt_PointEvent reference6 = default;
			int teamId2 = default;
			FP fP = default;
			Evt_HealJumpText evt_HealJumpText = default;
			FP fP2 = default;
			NumericInfo numericInfo = default;
			NumericComponent numericComponent8 = default;
			int num11 = default;
			int num3 = default;
			NumericComponent numericComponent2 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			ref Evt_PointEvent reference2 = default;
			int num14 = default;
			NumericComponent numericComponent12 = default;
			EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_PointEvent reference8 = default;
			int teamId3 = default;
			int num16 = default;
			NumericComponent numericComponent14 = default;
			EventSystem eventSystem6 = default;
			Scene scene6 = default;
			ref Evt_PointEvent reference9 = default;
			int num20 = default;
			NumericComponent numericComponent17 = default;
			EventSystem eventSystem9 = default;
			Scene scene9 = default;
			ref Evt_PointEvent reference11 = default;
			int teamId4 = default;
			ref Evt_PointEvent reference4 = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			NumericComponent numericComponent4 = default;
			int num6 = default;
			int num8 = default;
			NumericComponent numericComponent5 = default;
			EventDispatcherComponent eventDispatcherComponent5 = default;
			ref Evt_PointEvent reference5 = default;
			int teamId = default;
			while (true)
			{
				int num9;
				NumericComponent numericComponent6;
				int num2;
				NumericComponent numericComponent;
				EventDispatcherComponent eventDispatcherComponent;
				ref Evt_PointEvent reference;
				int num4;
				int num21;
				NumericComponent numericComponent18;
				EventSystem eventSystem10;
				Scene scene10;
				ref Evt_PointEvent reference12;
				int num22;
				int num17;
				NumericComponent numericComponent15;
				EventSystem eventSystem7;
				Scene scene7;
				ref Evt_PointEvent reference10;
				int num18;
				int num5;
				NumericComponent numericComponent3;
				EventDispatcherComponent eventDispatcherComponent3;
				ref Evt_PointEvent reference3;
				int num7;
				switch (num)
				{
				case 16:
				{
					bool flag = (((NumericComponent)(((Entity)(healTarget)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(2))) <= ((ExprUtility.Multiply((-1691519837), (0))));
					teamEntity = ((Entity)(healTarget)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0) as TeamEntity;
					NumericComponent numericComponent9 = ((Entity)(healTarget)).GetComponent<NumericComponent>();
					FP fP4 = ((NumericComponent)(((Entity)(unit)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(ExprUtility.Add((-1668372350), (1668372471))));
					FP fP5 = ((NumericComponent)(((Entity)(healTarget)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(178));
					fP3 = (TSMath.RoundToInt((((((NumericComponent)(numericComponent9)).GetPercentValue((ENumericId)(2), (value), (EValueAddType)((int)type))) * (fP4)) * (fP5))));
					modifierHandle = ((NumericComponent)(numericComponent9)).ModifyPart((ENumericId)(ExprUtility.Multiply((968084791), (1396935756))), (ENumericPart)(2), (fP3), (owner));
					eventDispatcherComponent8 = ((Entity)(((Entity)(healTarget)).ClientScene())).GetComponent<EventDispatcherComponent>();
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(healTarget)).DomainScene();
					evt_PointEvent = new Evt_PointEvent
					{
						Unit = healTarget,
						Team = teamEntity,
						UnitId = ((Unit)(healTarget)).LogicId
					};
					if (teamEntity == null)
					{
						reference7 = ref evt_PointEvent;
						scene2 = scene;
						eventSystem2 = eventSystem;
						numericComponent10 = numericComponent9;
						num12 = (flag ? 1 : 0);
						num = 17;
					}
					else
					{
						reference7 = ref evt_PointEvent;
						scene2 = scene;
						eventSystem2 = eventSystem;
						numericComponent10 = numericComponent9;
						num12 = (flag ? 1 : 0);
						num = 3;
					}
					continue;
				}
				case 9:
				{
					num9 = num10;
					numericComponent6 = numericComponent7;
					EventDispatcherComponent eventDispatcherComponent6 = eventDispatcherComponent7;
					reference6.TeamId = teamId2;
					evt_PointEvent.EventID = BPDef.PostHealGuard;
					evt_PointEvent.IsTeam = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((EventDispatcherComponent)(eventDispatcherComponent6)).FireLogicAndViewEvent((evt_PointEvent));
					fP = ((NumericComponent)(numericComponent6)).GetFinalValue((ENumericId)(ExprUtility.Multiply((968084791), (1396935756))));
					evt_HealJumpText = new Evt_HealJumpText
					{
						jumpTextType = (JumpTextType)8,
						Owner = unit,
						Target = healTarget,
						OwnerId = ((Unit)(unit)).LogicId,
						TargetId = ((Unit)(healTarget)).LogicId,
						Value = fP2,
						ModificationIndicator = (fP) - (fP3)
					};
					NumericInfoArray numericInfoArray = ((NumericComponent)(numericComponent6)).NumericInfos;
					numericInfo = (*(NumericInfoArray*)((nint)(&numericInfoArray)))[(84)];
					if (numericInfo != null)
					{
						numericComponent8 = numericComponent6;
						num11 = num9;
						num = 6;
						continue;
					}
					goto IL_080e;
				}
				case 5:
					num2 = num3;
					numericComponent = numericComponent2;
					eventDispatcherComponent = eventDispatcherComponent2;
					reference = ref reference2;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_07e8;
				case 6:
					num9 = num11;
					numericComponent6 = numericComponent8;
					NumericComponentSystem.AppendModSources((((NumericInfo)(numericInfo)).ModifierList), ref *(BattleModSources*)((UIntPtr)(&evt_HealJumpText.ModSources)), (fP));
					goto IL_080e;
				case 11:
				{
					int num13 = num14;
					NumericComponent numericComponent11 = numericComponent12;
					EventSystem eventSystem3 = eventSystem4;
					Scene scene3 = scene4;
					reference8.TeamId = teamId3;
					evt_PointEvent.EventID = BPDef.PostHealGuard;
					evt_PointEvent.IsTeam = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((EventSystem)(eventSystem3)).Publish((Scene)(scene3), (evt_PointEvent));
					EventDispatcherComponent eventDispatcherComponent9 = eventDispatcherComponent8;
					evt_PointEvent = new Evt_PointEvent
					{
						Unit = healTarget,
						Team = teamEntity,
						UnitId = ((Unit)(healTarget)).LogicId
					};
					if (teamEntity == null)
					{
						reference2 = ref evt_PointEvent;
						eventDispatcherComponent2 = eventDispatcherComponent9;
						numericComponent2 = numericComponent11;
						num3 = num13;
						num = 5;
					}
					else
					{
						reference2 = ref evt_PointEvent;
						eventDispatcherComponent2 = eventDispatcherComponent9;
						numericComponent2 = numericComponent11;
						num3 = num13;
						num = 14;
					}
					continue;
				}
				case 7:
				{
					int num23 = num11;
					NumericComponent numericComponent19 = numericComponent8;
					((EventSystem)(Singleton<EventSystem>.Instance)).PublishPresentation((Scene)(((Entity)(unit)).DomainScene()), in *(Evt_HealJumpText*)((UIntPtr)(&evt_HealJumpText)));
					((NumericComponent)(numericComponent19)).RestorePart((ENumericId)(84), (ENumericPart)(2), (modifierHandle));
					((EventDispatcherComponent)(eventDispatcherComponent8)).FireEvent((new Evt_HealEvent
					{
						Unit = unit,
						Target = healTarget
					}));
					if (num23 != 0)
					{
						num = 8;
						continue;
					}
					return;
				}
				case 17:
					num21 = num12;
					numericComponent18 = numericComponent10;
					eventSystem10 = eventSystem2;
					scene10 = scene2;
					reference12 = ref reference7;
					num22 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0726;
				case 3:
					num21 = num12;
					numericComponent18 = numericComponent10;
					eventSystem10 = eventSystem2;
					scene10 = scene2;
					reference12 = ref reference7;
					num22 = ((TeamEntity)(teamEntity)).TeamId;
					goto IL_0726;
				case 8:
					((EventDispatcherComponent)(((Entity)(((Entity)(healTarget)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_ReviveEvent
					{
						Unit = unit,
						Target = healTarget
					}));
					return;
				case 2:
					num17 = num16;
					numericComponent15 = numericComponent14;
					eventSystem7 = eventSystem6;
					scene7 = scene6;
					reference10 = ref reference9;
					num18 = 0;
					goto IL_07a8;
				case 12:
				{
					int num19 = num20;
					NumericComponent numericComponent16 = numericComponent17;
					EventSystem eventSystem8 = eventSystem9;
					Scene scene8 = scene9;
					reference11.TeamId = teamId4;
					evt_PointEvent.EventID = BPDef.PreHealGuard;
					evt_PointEvent.IsTeam = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((EventSystem)(eventSystem8)).Publish((Scene)(scene8), (evt_PointEvent));
					EventDispatcherComponent eventDispatcherComponent11 = eventDispatcherComponent8;
					evt_PointEvent = new Evt_PointEvent
					{
						Unit = healTarget,
						Team = teamEntity,
						UnitId = ((Unit)(healTarget)).LogicId
					};
					if (teamEntity == null)
					{
						reference4 = ref evt_PointEvent;
						eventDispatcherComponent4 = eventDispatcherComponent11;
						numericComponent4 = numericComponent16;
						num6 = num19;
						num = 4;
					}
					else
					{
						reference4 = ref evt_PointEvent;
						eventDispatcherComponent4 = eventDispatcherComponent11;
						numericComponent4 = numericComponent16;
						num6 = num19;
						num = 1;
					}
					continue;
				}
				case 0:
					num17 = num16;
					numericComponent15 = numericComponent14;
					eventSystem7 = eventSystem6;
					scene7 = scene6;
					reference10 = ref reference9;
					num18 = ((TeamEntity)(teamEntity)).TeamId;
					goto IL_07a8;
				case 15:
				{
					int num15 = num8;
					NumericComponent numericComponent13 = numericComponent5;
					EventDispatcherComponent eventDispatcherComponent10 = eventDispatcherComponent5;
					reference5.TeamId = teamId;
					evt_PointEvent.EventID = BPDef.PreHealGuard;
					evt_PointEvent.IsTeam = (byte)(0) != 0;
					((EventDispatcherComponent)(eventDispatcherComponent10)).FireLogicAndViewEvent((evt_PointEvent));
					fP2 = ((NumericComponent)(numericComponent13)).GetFinalValue((ENumericId)(ExprUtility.Multiply((968084791), (1396935756))));
					((NumericComponent)(numericComponent13)).ModifyPart((ENumericId)(2), (ENumericPart)(1), (fP2), (null));
					EventSystem eventSystem5 = Singleton<EventSystem>.Instance;
					Scene scene5 = ((Entity)(healTarget)).DomainScene();
					evt_PointEvent = new Evt_PointEvent
					{
						Unit = healTarget,
						Team = teamEntity,
						UnitId = ((Unit)(healTarget)).LogicId
					};
					if (teamEntity == null)
					{
						reference9 = ref evt_PointEvent;
						scene6 = scene5;
						eventSystem6 = eventSystem5;
						numericComponent14 = numericComponent13;
						num16 = num15;
						num = 2;
					}
					else
					{
						reference9 = ref evt_PointEvent;
						scene6 = scene5;
						eventSystem6 = eventSystem5;
						numericComponent14 = numericComponent13;
						num16 = num15;
						num = 0;
					}
					continue;
				}
				case 10:
					if ((value) <= ((0)))
					{
						return;
					}
					if (healTarget == null)
					{
						healTarget = unit;
					}
					num = 16;
					continue;
				case 1:
					num5 = num6;
					numericComponent3 = numericComponent4;
					eventDispatcherComponent3 = eventDispatcherComponent4;
					reference3 = ref reference4;
					num7 = ((TeamEntity)(teamEntity)).TeamId;
					goto IL_0766;
				case 4:
					num5 = num6;
					numericComponent3 = numericComponent4;
					eventDispatcherComponent3 = eventDispatcherComponent4;
					reference3 = ref reference4;
					num7 = 0;
					goto IL_0766;
				case 14:
					{
						num2 = num3;
						numericComponent = numericComponent2;
						eventDispatcherComponent = eventDispatcherComponent2;
						reference = ref reference2;
						num4 = ((TeamEntity)(teamEntity)).TeamId;
						goto IL_07e8;
					}
					IL_0766:
					teamId = num7;
					reference5 = ref reference3;
					eventDispatcherComponent5 = eventDispatcherComponent3;
					numericComponent5 = numericComponent3;
					num8 = num5;
					num = 15;
					continue;
					IL_080e:
					numericComponent8 = numericComponent6;
					num11 = num9;
					num = 7;
					continue;
					IL_07e8:
					teamId2 = num4;
					reference6 = ref reference;
					eventDispatcherComponent7 = eventDispatcherComponent;
					numericComponent7 = numericComponent;
					num10 = num2;
					num = 9;
					continue;
					IL_07a8:
					teamId3 = num18;
					reference8 = ref reference10;
					scene4 = scene7;
					eventSystem4 = eventSystem7;
					numericComponent12 = numericComponent15;
					num14 = num17;
					num = 11;
					continue;
					IL_0726:
					teamId4 = num22;
					reference11 = ref reference12;
					scene9 = scene10;
					eventSystem9 = eventSystem10;
					numericComponent17 = numericComponent18;
					num20 = num21;
					num = 12;
					continue;
				}
				break;
			}
			int num24 = 171588430;
			long serializedValue = value._serializedValue;
			TraceRt.E1((num24), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_06ee;
		}

		public unsafe static FP CalcExpression(EExpression expression, Unit owner)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			FP result = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!((EExpression)((int)expression)).TryGetFormulaBindValue((Unit)(owner), out *(FP*)((UIntPtr)(&result))))
					{
						goto IL_004c;
					}
					return result;
				case 2:
					Log.Error((string)(ZString.Concat((EExpression)((int)expression), (string)("未找到FormulaBinder绑定公式"))));
					return (ExprUtility.Multiply((-1691519837), (0)));
				}
				break;
				IL_004c:
				num = 2;
			}
			TraceRt.E0((469843698));
			goto IL_001c;
		}

		public static bool GetSkillRandResult(int skillID, int skillLevel, int idx, FP randNum, Entity skillOwner, string testSite = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000c;
			}
			goto IL_0138;
			IL_0138:
			num = 5;
			goto IL_000c;
			IL_000c:
			bool flag = default;
			FP fP3 = default;
			FP fP4 = default;
			NumericComponent numericComponent = default;
			FP? fP2 = default;
			object obj2 = default;
			int num3 = default;
			int num2 = default;
			object obj = default;
			Entity entity = default;
			while (true)
			{
				FP fP;
				Entity entity2;
				object obj3;
				int num5;
				int num6;
				string text;
				switch (num)
				{
				case 1:
					flag = (fP3) >= (FP.One);
					goto IL_004c;
				case 4:
					fP = NumericComponentSystem.GetRandRealP((randNum));
					goto IL_0283;
				case 0:
				{
					fP3 = fP4;
					FP fP5 = ((IBattleRandomService)(((Entity)(skillOwner)).BattleRandom())).NextFP();
					int num4 = ((NumericComponent)(numericComponent)).GetSkillRandFialNum((skillID), (skillLevel), (idx));
					num4 += 1;
					flag = (fP5) <= (((num4)) * (fP3));
					if (fP2.HasValue)
					{
						num = 6;
						continue;
					}
					goto IL_004c;
				}
				case 10:
					num = ((!fP2.HasValue) ? 4 : 8);
					continue;
				case 6:
					if (!(fP3) <= (FP.Zero))
					{
						num = 11;
						continue;
					}
					goto IL_023c;
				case 11:
					if (!(fP3) >= (FP.One))
					{
						goto IL_004c;
					}
					goto IL_023c;
				case 9:
					randNum = fP2.Value;
					goto IL_01b5;
				case 5:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					numericComponent = ((Entity)(skillOwner)).GetComponent<NumericComponent>();
					entity2 = skillOwner;
					obj3 = "skill.probability";
					num5 = skillID;
					num6 = skillLevel;
					text = testSite;
					if (text == null)
					{
						obj2 = text;
						num3 = num6;
						num2 = num5;
						obj = obj3;
						entity = entity2;
						num = 2;
						continue;
					}
					goto IL_026d;
				case 2:
					entity2 = entity;
					obj3 = obj;
					num5 = num2;
					num6 = num3;
					text = "";
					goto IL_026d;
				case 7:
					fP2 = BattleTestSession.ProbabilityOverride((Entity)(entity), (string)(obj), (num2), (num3), (string)(obj2), (randNum));
					if (fP2.HasValue)
					{
						num = 9;
						continue;
					}
					goto IL_01b5;
				case 8:
					fP = NumericComponentSystem.GetTemporaryRandRealP((randNum));
					goto IL_0283;
				case 3:
					{
						((NumericComponent)(numericComponent)).SetSkillRandFialNum((skillID), (skillLevel), (idx), ((flag ? ((byte)1) : ((byte)0))) != 0);
						return flag;
					}
					IL_004c:
					num = 3;
					continue;
					IL_026d:
					obj2 = text;
					num3 = num6;
					num2 = num5;
					obj = obj3;
					entity = entity2;
					num = 7;
					continue;
					IL_01b5:
					num = 10;
					continue;
					IL_023c:
					num = 1;
					continue;
					IL_0283:
					fP4 = fP;
					num = 0;
					continue;
				}
				break;
			}
			int num7 = 387793639;
			long serializedValue = randNum._serializedValue;
			TraceRt.E4((num7), (skillID), (skillLevel), (idx), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_0138;
		}

		private static FP GetTemporaryRandRealP(FP probability)
		{
						goto __obf_state_16_default;
			__obf_state_16_1:
				{
					FP fP = (FP)(-2023107449);
					probability = ((TSMath.RoundToInt(((probability) / (fP))))) * (fP);
					if (!(probability) <= (FP.Zero))
					{
						goto __obf_state_16_4;
					}
					return FP.Zero;
				}
			__obf_state_16_4:
				if ((probability) >= (FP.One))
				{
					return FP.One;
				}
				goto __obf_state_16_3;
			__obf_state_16_2:
				if (!(probability) >= (FP.One))
				{
					goto __obf_state_16_1;
				}
				return FP.One;
			__obf_state_16_default:
				if ((probability) <= (FP.Zero))
				{
					return FP.Zero;
				}
				goto __obf_state_16_2;
			__obf_state_16_3:
				return NumericComponentSystem.GetRandRealP((probability));


		}

		public static FP GetRandRealP(FP randNum)
		{
			int num = 7;
			FP fP10 = default;
			FP fP7 = default;
			FP fP3 = default;
			FP fP5 = default;
			FP fP4 = default;
			FP fP2 = default;
			FP fP6 = default;
			int num2 = default;
			FP fP9 = default;
			FP fP8 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!(fP10) > (randNum))
					{
						fP7 = fP3;
						goto IL_0033;
					}
					num = 1;
					break;
				case 6:
				{
					fP3 = ((fP5) + (fP7)) / ((2));
					fP4 = (ExprUtility.Multiply((-1691519837), (0)));
					fP2 = (ExprUtility.Multiply((-1691519837), (0)));
					FP fP = (0);
					fP6 = (TSMath.CeilToInt((((1)) / (fP3))));
					num2 = 1;
					goto IL_0117;
				}
				case 2:
					fP9 = fP10;
					goto IL_01a0;
				case 4:
					fP10 = ((1)) / (fP4);
					if (!(TSMath.Abs(((fP10) - (fP9)))) <= (fP8))
					{
						num = 0;
						break;
					}
					return fP3;
				default:
					fP8 = (FP)(-2023107449);
					randNum = ((TSMath.RoundToInt(((randNum) / (fP8))))) * (fP8);
					fP7 = (0);
					fP9 = (0);
					fP5 = randNum;
					fP3 = (ExprUtility.Multiply((-1691519837), (0)));
					goto IL_01a0;
				case 5:
					num = (((num2)) <= (fP6) ? 3 : 4);
					break;
				case 1:
					fP5 = fP3;
					goto IL_0033;
				case 3:
					{
						FP fP = (((1)) - (fP2)) * (TSMath.Min(((1)), ((fP3) * ((num2)))));
						fP2 = (fP2) + (fP);
						fP4 = (fP4) + ((fP) * ((num2)));
						num2 += 1;
						goto IL_0117;
					}
					IL_0117:
					num = 5;
					break;
					IL_0033:
					num = 2;
					break;
					IL_01a0:
					num = 6;
					break;
				}
			}
		}

		private static NumericComponent GetExpressionTarget(EExpression expression, Unit owner)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_00f4;
			IL_00f4:
			num = 3;
			goto IL_0008;
			IL_0008:
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				NumericComponent result;
				switch (num)
				{
				case 1:
					result = ((Entity)(((BattleScriptComponent)(battleScriptComponent)).GetDirector())).GetComponent<NumericComponent>();
					goto IL_0116;
				case 4:
					result = ((Entity)(((BattleScriptComponent)(battleScriptComponent)).GetTeam((Unit)(owner)))).GetComponent<NumericComponent>();
					goto IL_0116;
				case 2:
					result = ((Entity)(owner)).GetComponent<NumericComponent>();
					goto IL_0116;
				case 3:
					{
						CExpression cExpression = ((TbExpression)(((Tables)(CfgManager.tables)).TbExpression)).Get((EExpression)((int)expression));
						battleScriptComponent = ((Entity)(((Entity)(owner)).Domain)).GetComponent<BattleScriptComponent>();
						result = null;
						switch (((CExpression)(cExpression)).RandRange)
						{
						case EExpressionRange.Golbal:
							num = 1;
							continue;
						case EExpressionRange.Character:
							num = 2;
							continue;
						case EExpressionRange.Team:
							num = 4;
							continue;
						}
						goto IL_0116;
					}
					IL_0116:
					return result;
				}
				break;
			}
			TraceRt.E0((533888172));
			goto IL_00f4;
		}

		public static FP GetRandProb(EExpression expression, Unit owner)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				FP fP = NumericComponentSystem.GetRandRealP((NumericComponentSystem.CalcExpression((EExpression)((int)expression), (Unit)(owner))));
				int num2 = ((NumericComponent)(NumericComponentSystem.GetExpressionTarget((EExpression)((int)expression), (Unit)(owner)))).GetRandFialNum((EExpression)((int)expression));
				FP fP2 = ((num2 + (1))) * (fP);
				Log.LogStateAppend((((Unit)(owner)).Id), (string)("."), (EExpression)((int)expression), (string)("=失败次数:"), (num2), (string)("; 真实概率:"), (fP2), (string)("\n"));
				return fP2;
			}
			}
			TraceRt.E0((110762269));
			goto IL_003a;
		}

		public static void SetExpressionResult(EExpression expression, Unit owner, bool success)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0039;
			IL_0039:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((NumericComponent)(NumericComponentSystem.GetExpressionTarget((EExpression)((int)expression), (Unit)(owner)))).SetRandFialNum((EExpression)((int)expression), ((success ? ((byte)1) : ((byte)0))) != 0);
				return;
			}
			TraceRt.E1((375588721), (success ? 1 : 0));
			goto IL_0039;
		}

		public static bool GetRandResult(EExpression expression, Unit owner, bool bShowLog = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_01c6;
			IL_01c6:
			num = 11;
			goto IL_000c;
			IL_000c:
			bool flag = default;
			FP fP5 = default;
			FP fP = default;
			FP? fP4 = default;
			FP fP3 = default;
			FP fP2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					flag = (fP5) >= (FP.One);
					goto IL_01ba;
				case 4:
					if (!(fP) > ((ExprUtility.Multiply((-1691519837), (0)))))
					{
						num = 0;
						continue;
					}
					goto IL_00de;
				case 7:
					if ((fP5) >= (FP.One))
					{
						goto IL_00ba;
					}
					goto IL_01ba;
				case 11:
					flag = (byte)(0) != 0;
					fP = NumericComponentSystem.CalcExpression((EExpression)((int)expression), (Unit)(owner));
					fP4 = BattleTestSession.ProbabilityOverride((Entity)(owner), (string)("expression.probability"), ((int)expression), (0), (string)(""), (fP));
					fP5 = FP.Zero;
					num = ((!fP4.HasValue) ? 3 : 12);
					continue;
				case 9:
					Log.Info((string)(ZString.Format((string)("GetRandResult {0} {1}"), (fP3), (fP2))));
					goto IL_00d2;
				case 12:
					fP = fP4.Value;
					fP5 = NumericComponentSystem.GetTemporaryRandRealP((fP));
					fP2 = ((((NumericComponent)(NumericComponentSystem.GetExpressionTarget((EExpression)((int)expression), (Unit)(owner)))).GetRandFialNum((EExpression)((int)expression)) + (1))) * (fP5);
					goto IL_01fe;
				case 5:
					if (!(fP5) <= (FP.Zero))
					{
						num = 7;
						continue;
					}
					goto IL_00ba;
				case 0:
					if (fP4.HasValue)
					{
						goto IL_00de;
					}
					goto IL_02b2;
				case 8:
					NumericComponentSystem.SetExpressionResult((EExpression)((int)expression), (Unit)(owner), ((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_02b2;
				case 2:
					fP3 = ((IBattleRandomService)(((Entity)(owner)).BattleRandom())).NextFP();
					flag = (fP3) <= (fP2);
					if (fP4.HasValue)
					{
						num = 5;
						continue;
					}
					goto IL_01ba;
				case 3:
					fP2 = NumericComponentSystem.GetRandProb((EExpression)((int)expression), (Unit)(owner));
					goto IL_01fe;
				case 10:
					{
						Log.LogStateAppend((string)("概率判定 - 面板概率 ="), (fP), (string)("  真实概率 ="), (fP2), (string)("  判定结果 ="), ((flag ? ((byte)1) : ((byte)0))) != 0, (string)("\n"));
						return flag;
					}
					IL_00ba:
					num = 1;
					continue;
					IL_02b2:
					if (bShowLog)
					{
						num = 9;
						continue;
					}
					goto IL_00d2;
					IL_01ba:
					num = 4;
					continue;
					IL_01fe:
					num = 2;
					continue;
					IL_00d2:
					num = 10;
					continue;
					IL_00de:
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E1((409350130), (bShowLog ? 1 : 0));
			goto IL_01c6;
		}

		public static void BeginInitNumeric(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0056;
			IL_0056:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			NumericComponent numericComponent = default;
			while (true)
			{
				NumericComponent numericComponent2;
				int num3;
				switch (num)
				{
				case 2:
					numericComponent2 = self;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						numericComponent = numericComponent2;
						num = 0;
						continue;
					}
					goto IL_008c;
				case 0:
					numericComponent2 = numericComponent;
					num3 = TraceRt.WI((num2), (151909360));
					goto IL_008c;
				case 1:
					{
						numericComponent.locked = (byte)num2 != 0;
						return;
					}
					IL_008c:
					num2 = num3;
					numericComponent = numericComponent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((82092691));
			goto IL_0056;
		}

		public static void EndInitNumeric(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0056;
			IL_0056:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			NumericComponent numericComponent = default;
			while (true)
			{
				NumericComponent numericComponent2;
				int num3;
				switch (num)
				{
				case 2:
					numericComponent2 = self;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						numericComponent = numericComponent2;
						num = 0;
						continue;
					}
					goto IL_0083;
				case 0:
					numericComponent2 = numericComponent;
					num3 = TraceRt.WI((num2), (234553219));
					goto IL_0083;
				case 1:
					{
						numericComponent.locked = (byte)num2 != 0;
						((NumericComponent)(self)).RefreshNumeric((((byte)(1))) != 0);
						return;
					}
					IL_0083:
					num2 = num3;
					numericComponent = numericComponent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((213471671));
			goto IL_0056;
		}

		public unsafe static void RefreshNumeric(this NumericComponent self, bool refreshAll)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_0008;
			}
			goto IL_00c3;
			IL_00c3:
			num = 9;
			goto IL_0008;
			IL_0008:
			NumericInfo numericInfo2 = default;
			NumericInfoArray.Enumerator enumerator = default;
			NumericInfo numericInfo = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					numericInfo2 = ((NumericInfoArray.Enumerator*)((nint)(&enumerator)))->Current;
					if (!refreshAll)
					{
						num = 4;
						continue;
					}
					goto IL_0151;
				case 1:
					Log.Error((string)(ZString.Format((string)("数值{0}出现循环引用，需要立即修复！"), (numericInfo.nid))));
					goto IL_018c;
				case 11:
					if (((NumericInfo)(numericInfo)).RecalculateFinal())
					{
						num = 1;
						continue;
					}
					goto IL_018c;
				case 10:
					((NumericInfo)(numericInfo2)).RecalculateFinal();
					goto IL_00b8;
				case 6:
					if (((NumericInfoArray.Enumerator*)((nint)(&enumerator)))->MoveNext())
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					numericInfo = ((NumericInfoArray.Enumerator*)((nint)(&enumerator)))->Current;
					if (!refreshAll)
					{
						num = 0;
						continue;
					}
					goto IL_00ce;
				case 0:
					if (numericInfo.nType == 2)
					{
						goto IL_00ce;
					}
					goto IL_018c;
				case 7:
					enumerator = self.numericInfos.GetEnumerator();
					goto IL_018c;
				case 4:
					if (numericInfo2.nType != 2)
					{
						goto IL_00b8;
					}
					goto IL_0151;
				case 9:
					enumerator = self.numericInfos.GetEnumerator();
					goto IL_00b8;
				case 2:
					{
						num = (((NumericInfoArray.Enumerator*)((nint)(&enumerator)))->MoveNext() ? 5 : 7);
						continue;
					}
					IL_0151:
					num = 10;
					continue;
					IL_018c:
					num = 6;
					continue;
					IL_00ce:
					num = 11;
					continue;
					IL_00b8:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((191610086), (refreshAll ? 1 : 0));
			goto IL_00c3;
		}

		public static void AddAtkModify(this NumericComponent self, ENumericId nid, ENumericPart part, FP value, List<atkFliter> atkFliter, int vaildTime, bool bVaildNow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_00e2;
			IL_00e2:
			num = 5;
			goto IL_000b;
			IL_000b:
			AttackModify attackModify6 = default;
			ModifierHandle modifierHandle2 = default;
			AttackModify attackModify10 = default;
			int num2 = default;
			AttackModify attackModify2 = default;
			List<atkFliter> list7 = default;
			List<atkFliter> list8 = default;
			List<AttackModify> list = default;
			AttackModify attackModify = default;
			AttackModify attackModify4 = default;
			FP fP2 = default;
			List<AttackModify> list3 = default;
			AttackModify attackModify8 = default;
			while (true)
			{
				AttackModify attackModify5;
				ModifierHandle modifierHandle;
				List<atkFliter> list5;
				List<atkFliter> list6;
				List<AttackModify> list4;
				AttackModify attackModify9;
				AttackModify attackModify11;
				int num3;
				AttackModify attackModify3;
				FP fP;
				List<AttackModify> list2;
				AttackModify attackModify7;
				switch (num)
				{
				case 4:
					attackModify5 = attackModify6;
					modifierHandle = modifierHandle2;
					TraceRt.WS((82377354));
					goto IL_0295;
				case 6:
					attackModify10.vaildTime = num2;
					list5 = attackModify2.atkFliter;
					list6 = atkFliter;
					if (TraceRt.On)
					{
						list7 = list6;
						list8 = list5;
						num = 11;
						continue;
					}
					goto IL_0277;
				case 2:
					list4 = list;
					attackModify9 = attackModify;
					TraceRt.WS((481683918));
					goto IL_02d1;
				case 13:
					list8.AddRange(list7);
					attackModify5 = attackModify2;
					modifierHandle = ((NumericComponent)(self)).ModifyPart((ENumericId)((int)nid), (ENumericPart)((int)part), ((0)), (null));
					if (TraceRt.On)
					{
						modifierHandle2 = modifierHandle;
						attackModify6 = attackModify5;
						num = 4;
						continue;
					}
					goto IL_0295;
				case 0:
					list4 = self.waitAddAtkModifiers;
					attackModify9 = attackModify2;
					if (TraceRt.On)
					{
						attackModify = attackModify9;
						list = list4;
						num = 2;
						continue;
					}
					goto IL_02d1;
				case 8:
					attackModify11 = attackModify10;
					num3 = TraceRt.WI((num2), (341002262));
					goto IL_0259;
				case 10:
					attackModify3 = attackModify4;
					fP = __TraceHelpers.W_FP((fP2), (210937035));
					goto IL_023d;
				case 14:
					list3.Add(attackModify8);
					return;
				case 7:
					attackModify4.value = fP2;
					attackModify11 = attackModify2;
					num3 = vaildTime;
					if (TraceRt.On)
					{
						num2 = num3;
						attackModify10 = attackModify11;
						num = 8;
						continue;
					}
					goto IL_0259;
				case 12:
					list2 = list3;
					attackModify7 = attackModify8;
					TraceRt.WS((188702106));
					goto IL_02b3;
				case 11:
					list5 = list8;
					list6 = list7;
					TraceRt.WS((314503645));
					goto IL_0277;
				case 3:
					attackModify6.handler = modifierHandle2;
					num = ((!bVaildNow) ? 0 : 1);
					continue;
				case 1:
					list2 = self.atkModifiers;
					attackModify7 = attackModify2;
					if (TraceRt.On)
					{
						attackModify8 = attackModify7;
						list3 = list2;
						num = 12;
						continue;
					}
					goto IL_02b3;
				case 5:
					attackModify2 = new AttackModify();
					attackModify3 = attackModify2;
					fP = value;
					if (TraceRt.On)
					{
						fP2 = fP;
						attackModify4 = attackModify3;
						num = 10;
						continue;
					}
					goto IL_023d;
				case 15:
					{
						list.Add(attackModify);
						return;
					}
					IL_02d1:
					attackModify = attackModify9;
					list = list4;
					num = 15;
					continue;
					IL_02b3:
					attackModify8 = attackModify7;
					list3 = list2;
					num = 14;
					continue;
					IL_0295:
					modifierHandle2 = modifierHandle;
					attackModify6 = attackModify5;
					num = 3;
					continue;
					IL_023d:
					fP2 = fP;
					attackModify4 = attackModify3;
					num = 7;
					continue;
					IL_0259:
					num2 = num3;
					attackModify10 = attackModify11;
					num = 6;
					continue;
					IL_0277:
					list7 = list6;
					list8 = list5;
					num = 13;
					continue;
				}
				break;
			}
			int num4 = ExprUtility.Xor((-2103298901), (-1723905949));
			long serializedValue = value._serializedValue;
			TraceRt.E3((num4), ((int)(serializedValue ^ (serializedValue >> 32))), (vaildTime), (bVaildNow ? 1 : 0));
			goto IL_00e2;
		}

		public static void ActiveAtkModify(this NumericComponent self, Unit target)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_002c;
			IL_002c:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				AttackComponent attackComponent = ((Entity)(((Entity)(self)).GetParent<Unit>())).GetComponent<AttackComponent>();
				List<AttackModify>.Enumerator enumerator = self.atkModifiers.GetEnumerator();
				try
				{
					AttackModify attackModify2 = default;
					int num3 = default;
					AttackModify current = default;
					atkFliter current2 = default;
					EActionTag current3 = default;
					while (true)
					{
						num = 1;
						while (true)
						{
							AttackModify attackModify;
							int num2;
							switch (num)
							{
							case 0:
								attackModify2.bUsed = (byte)num3 != 0;
								break;
							default:
								if (current.atkFliter.Count != 0)
								{
									break;
								}
								goto IL_03c7;
							case 4:
								attackModify = attackModify2;
								num2 = TraceRt.WI((num3), (240333003));
								goto IL_044f;
							case 2:
								((NumericComponent)(self)).ModifyModifier((current.handler), (current.value));
								attackModify = current;
								num2 = 1;
								if (TraceRt.On)
								{
									num3 = num2;
									attackModify2 = attackModify;
									num = 4;
									continue;
								}
								goto IL_044f;
							case 1:
								{
									if (!enumerator.MoveNext())
									{
										return;
									}
									switch (0)
									{
									}
									current = enumerator.Current;
									bool flag = (byte)(0) != 0;
									List<atkFliter>.Enumerator enumerator2 = current.atkFliter.GetEnumerator();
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
												num = 1;
												while (true)
												{
													switch (num)
													{
													default:
														current2 = enumerator2.Current;
														flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
														if (current2.ActionFliter != null)
														{
															num = 2;
															continue;
														}
														break;
													case 2:
														if (current2.ActionFliter.Count != 0)
														{
															num = 0;
															continue;
														}
														break;
													case 0:
													{
														List<EActionTag>.Enumerator enumerator3 = current2.ActionFliter.GetEnumerator();
														try
														{
															while (true)
															{
																IL_019f:
																num = 3;
																while (true)
																{
																	switch (num)
																	{
																	default:
																		current3 = enumerator3.Current;
																		if (!((AttackComponent)(attackComponent)).curActionTag.Contains(current3))
																		{
																			num = 2;
																			continue;
																		}
																		break;
																	case 3:
																		if (!enumerator3.MoveNext())
																		{
																			goto end_IL_0148;
																		}
																		num = 1;
																		continue;
																	case 2:
																		if (!((AttackComponent)(attackComponent)).curResultActionTag.Contains(current3))
																		{
																			num = 0;
																			continue;
																		}
																		break;
																	case 0:
																		flag = (byte)(0) != 0;
																		goto end_IL_0148;
																	}
																	goto IL_019f;
																	continue;
																	end_IL_0148:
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
												num = 2;
												while (true)
												{
													switch (num)
													{
													default:
														if (current2.CharacterFliter != null)
														{
															num = 1;
															continue;
														}
														break;
													case 1:
														if (current2.CharacterFliter.Count != 0)
														{
															num = 0;
															continue;
														}
														break;
													case 0:
													{
														CCharacter cCharacter = ((Unit)(target)).Config as CCharacter;
														List<ECharacterTag>.Enumerator enumerator4 = current2.CharacterFliter.GetEnumerator();
														try
														{
															while (true)
															{
																IL_02f3:
																num = 1;
																while (true)
																{
																	switch (num)
																	{
																	case 0:
																		flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
																		goto end_IL_0283;
																	case 1:
																		if (enumerator4.MoveNext())
																		{
																			num = 2;
																			continue;
																		}
																		goto end_IL_0283;
																	}
																	ECharacterTag current4 = enumerator4.Current;
																	if (!((IEnumerable<ECharacterTag>)(((CCharacter)(cCharacter)).CharacterTags)).Contains((ECharacterTag)((int)current4)))
																	{
																		num = 0;
																		continue;
																	}
																	goto IL_02f3;
																	continue;
																	end_IL_0283:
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
																((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
																break;
															}
														}
														break;
													}
													}
													break;
												}
												if (!flag)
												{
													continue;
												}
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
									if (!flag)
									{
										num = 3;
										continue;
									}
									goto IL_03c7;
								}
								IL_044f:
								num3 = num2;
								attackModify2 = attackModify;
								num = 0;
								continue;
								IL_03c7:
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
			}
			TraceRt.E0((489755986));
			goto IL_002c;
		}

		public static void CleanAtkModify(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				List<AttackModify>.Enumerator enumerator = self.atkModifiers.GetEnumerator();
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
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						AttackModify current = enumerator.Current;
						((NumericComponent)(self)).ModifyModifier((current.handler), ((0)));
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
			TraceRt.E0((147047184));
			goto IL_0020;
		}

		public static void OnOldAtkEnd(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00a5;
			IL_00a5:
			num = 14;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			AttackModify attackModify = default;
			int num3 = default;
			AttackModify attackModify2 = default;
			int num7 = default;
			List<AttackModify> list = default;
			AttackModify attackModify5 = default;
			int num6 = default;
			while (true)
			{
				AttackModify attackModify3;
				int num4;
				List<AttackModify> list2;
				int num8;
				AttackModify attackModify4;
				int num5;
				switch (num)
				{
				case 11:
					if (num2 < 0)
					{
						return;
					}
					num = 4;
					continue;
				case 13:
					attackModify3 = attackModify;
					num4 = attackModify3.vaildTime - (1);
					if (TraceRt.On)
					{
						num3 = num4;
						attackModify2 = attackModify3;
						num = 5;
						continue;
					}
					goto IL_025b;
				case 9:
					if (attackModify.vaildTime != -1)
					{
						num = 13;
						continue;
					}
					goto IL_00e6;
				case 12:
					((NumericComponent)(self)).RemoveModifier((attackModify.handler));
					list2 = self.atkModifiers;
					num8 = num2;
					if (TraceRt.On)
					{
						num7 = num8;
						list = list2;
						num = 6;
						continue;
					}
					goto IL_0278;
				case 7:
					attackModify2.vaildTime = num3;
					if (attackModify.vaildTime <= 0)
					{
						num = 12;
						continue;
					}
					goto IL_00e6;
				case 0:
					attackModify5.bUsed = (byte)num6 != 0;
					goto IL_0111;
				case 14:
					num2 = self.atkModifiers.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_009a;
				case 5:
					attackModify3 = attackModify2;
					num4 = TraceRt.WI((num3), (ExprUtility.Multiply((574459277), (937045954))));
					goto IL_025b;
				case 6:
					list2 = list;
					num8 = num7;
					TraceRt.WS((ExprUtility.Multiply((1368245627), (-1380857496))));
					goto IL_0278;
				case 8:
					attackModify4 = attackModify5;
					num5 = TraceRt.WI((num6), (503277287));
					goto IL_0296;
				case 2:
					num2 -= 1;
					goto IL_009a;
				case 10:
					list.RemoveAt(num7);
					goto IL_0111;
				case 3:
					attackModify4 = attackModify;
					num5 = 0;
					if (TraceRt.On)
					{
						num6 = num5;
						attackModify5 = attackModify4;
						num = 8;
						continue;
					}
					goto IL_0296;
				case 4:
					{
						attackModify = self.atkModifiers[num2];
						if (attackModify.bUsed)
						{
							num = 9;
							continue;
						}
						goto IL_00e6;
					}
					IL_025b:
					num3 = num4;
					attackModify2 = attackModify3;
					num = 7;
					continue;
					IL_00e6:
					num = 3;
					continue;
					IL_0296:
					num6 = num5;
					attackModify5 = attackModify4;
					num = 0;
					continue;
					IL_009a:
					num = 11;
					continue;
					IL_0111:
					num = 2;
					continue;
					IL_0278:
					num7 = num8;
					list = list2;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((265821460));
			goto IL_00a5;
		}

		public static void OnNewAtkStart(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0073;
			IL_0073:
			num = 4;
			goto IL_000b;
			IL_000b:
			List<AttackModify> list2 = default;
			List<AttackModify> list3 = default;
			List<AttackModify> list = default;
			while (true)
			{
				List<AttackModify> list5;
				List<AttackModify> list6;
				List<AttackModify> list4;
				switch (num)
				{
				case 1:
					list5 = list2;
					list6 = list3;
					TraceRt.WS((317665119));
					goto IL_00d4;
				case 3:
					list4 = list;
					TraceRt.WS((ExprUtility.Multiply((-777279685), (2074054312))));
					goto IL_00ed;
				case 4:
					list5 = self.atkModifiers;
					list6 = self.waitAddAtkModifiers;
					if (TraceRt.On)
					{
						list3 = list6;
						list2 = list5;
						num = 1;
						continue;
					}
					goto IL_00d4;
				case 0:
					list2.AddRange(list3);
					list4 = self.waitAddAtkModifiers;
					if (TraceRt.On)
					{
						list = list4;
						num = 3;
						continue;
					}
					goto IL_00ed;
				case 5:
					{
						list.Clear();
						return;
					}
					IL_00d4:
					list3 = list6;
					list2 = list5;
					num = 0;
					continue;
					IL_00ed:
					list = list4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((461009106));
			goto IL_0073;
		}

		static NumericComponentSystem()
		{
			int[] arr = new int[4];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(arr, __ldtoken(<PrivateImplementationDetails>.5B3F9EC0646608DAE43294162F92F82B97E7011A2BFA51A25FE477D18BDC6B21), 16, 201, 520859039);
			modifyList = arr;
		}
	}
}
