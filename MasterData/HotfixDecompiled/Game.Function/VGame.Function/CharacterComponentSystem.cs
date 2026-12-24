namespace VGame.Function
{
	[FriendOf(typeof(CharacterComponent))]
	public static class CharacterComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_Biz_Character_CharacterComponent_AwakeSystem : AwakeSystem<CharacterComponent>
		{
			protected override void Awake(CharacterComponent self)
			{
				CharacterComponentSystem.Awake((CharacterComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Model_Biz_Character_CharacterComponent_ResetSystem : ResetSystem<CharacterComponent>
		{
			protected override void Reset(CharacterComponent self)
			{
				CharacterComponentSystem.Reset((CharacterComponent)(self));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass22_0
		{
			public cfg.ip_character.CIPCharacter character;

			internal bool <GetFullIPCharacters>b__0(IPCharacterData x)
			{
				return x.IP == ((cfg.ip_character.CIPCharacter)(character)).Id;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass23_0
		{
			public int ipid;

			internal bool <GetBattleCharacterData>b__0(IPCharacterData x)
			{
				return ((x != null) ? 0 : 1) switch
				{
					1 => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
					_ => x.IP == (cfg.ip_character.IPCharacterEnum)ipid, 
				};
			}
		}

		[CompilerGenerated]
		private sealed class <GetIPCharacters>d__13 : IEnumerable<IPCharacterData>, IEnumerable, IEnumerator<IPCharacterData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private IPCharacterData <>2__current;

			private int <>l__initialThreadId;

			private CharacterComponent self;

			public CharacterComponent <>3__self;

			private Func<IPCharacterData, bool> predicate;

			public Func<IPCharacterData, bool> <>3__predicate;

			private List<IPCharacterData>.Enumerator <>7__wrap1;

			IPCharacterData IEnumerator<IPCharacterData>.Current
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
			public <GetIPCharacters>d__13(int <>1__state)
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
						if (num2 == ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							goto IL_0051;
						}
						return;
					default:
						{
							num2 = <>1__state;
							if (num2 != -3)
							{
								break;
							}
							goto IL_0051;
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
								((CharacterComponentSystem.<GetIPCharacters>d__13)(this)).<>m__Finally1();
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
					int num = 6;
					int num2 = default;
					IPCharacterData current = default;
					while (true)
					{
						switch (num)
						{
						default:
							num2 = <>1__state;
							num = ((num2 == 0) ? 7 : 10);
							break;
						case 9:
							<>1__state = -3;
							goto IL_012d;
						case 1:
							num = (<>7__wrap1.MoveNext() ? 3 : 0);
							break;
						case 2:
							<>2__current = current;
							<>1__state = 1;
							return (byte)(1) != 0;
						case 3:
							current = <>7__wrap1.Current;
							if (predicate != null)
							{
								num = 4;
								break;
							}
							goto IL_00c0;
						case 10:
							num = ((num2 != (1)) ? 8 : 9);
							break;
						case 7:
							<>1__state = -1;
							num = ((self.IPCharacters == null) ? 5 : 11);
							break;
						case 5:
							return (byte)(0) != 0;
						case 8:
							return (byte)(0) != 0;
						case 11:
							<>7__wrap1 = self.IPCharacters.GetEnumerator();
							<>1__state = -3;
							goto IL_012d;
						case 4:
							if (predicate(current))
							{
								goto IL_00c0;
							}
							goto IL_012d;
						case 0:
							{
								((CharacterComponentSystem.<GetIPCharacters>d__13)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							}
							IL_012d:
							num = 1;
							break;
							IL_00c0:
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
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<IPCharacterData> IEnumerable<IPCharacterData>.GetEnumerator()
			{
				<GetIPCharacters>d__13 obj = default;
								goto __obf_state_21_default;
				__obf_state_21_1:
					<>1__state = 0;
					obj = this;
					goto IL_0098;
				__obf_state_21_default:
					if (<>1__state == ExprUtility.Multiply((-996003215), (1729716958)))
					{
						goto __obf_state_21_3;
					}
					goto IL_005d;
				__obf_state_21_0:
					obj = new <GetIPCharacters>d__13(ExprUtility.Multiply((-1691519837), (0)));
					goto IL_0098;
				__obf_state_21_3:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_21_1;
					}
					goto IL_005d;
				__obf_state_21_4:
					{
						obj.self = <>3__self;
						obj.predicate = <>3__predicate;
						return obj;
					}
				IL_0098:
					goto __obf_state_21_4;
				IL_005d:
					goto __obf_state_21_0;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<IPCharacterData>)(this)).GetEnumerator();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetUnlockIPCharactersCost>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterComponent self;

			public List<(int, int)> common;

			public List<(int, int)> special;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 7);
					ETTask<NetworkResult<ZoneVtuberUnlockedInfoResp>> eTTask = default;
					int num3 = default;
					NetworkResult<ZoneVtuberUnlockedInfoResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							if (special == null)
							{
								goto IL_01c3;
							}
							num2 = 6;
							continue;
						case 7:
							eTTask = (ETTask<NetworkResult<ZoneVtuberUnlockedInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b2;
						case 0:
							common.Clear();
							special.Clear();
							if (num3 >= ((RepeatedField<CUnlockIPCharacterCost>)(((ZoneVtuberUnlockedInfoResp)(((NetworkResult<ZoneVtuberUnlockedInfoResp>*)((nint)(&networkResult)))->Data)).LockedList)).Count)
							{
								break;
							}
							num2 = 1;
							continue;
						case 6:
							if (((NetworkResult<ZoneVtuberUnlockedInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 0;
								continue;
							}
							switch (0)
							{
							default:
								Log.Error((string)("协议错误"));
								break;
							}
							break;
						case 3:
							Log.Error((string)("待填充列表为空!!!"));
							break;
						case 4:
							networkResult = ((ETTask<NetworkResult<ZoneVtuberUnlockedInfoResp>>)(eTTask)).GetResult();
							num3 = ((CharacterComponent)(self)).GetUnlockedIPCharacterCount();
							if (common != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_01c3;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneVtuberUnlockedInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							ZoneVtuberUnlockedInfoReq zoneVtuberUnlockedInfoReq = new ZoneVtuberUnlockedInfoReq();
							eTTask = ((ETTask<NetworkResult<ZoneVtuberUnlockedInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneVtuberUnlockedInfoResp>(((uint)(51404802)), (IMsg)(zoneVtuberUnlockedInfoReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneVtuberUnlockedInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_01b2;
						}
						case 1:
							{
								IEnumerator<UnlockIPCharacterItem> enumerator = ((CUnlockIPCharacterCost)(((RepeatedField<CUnlockIPCharacterCost>)(((ZoneVtuberUnlockedInfoResp)(((NetworkResult<ZoneVtuberUnlockedInfoResp>*)((nint)(&networkResult)))->Data)).LockedList))[(num3)])).SpecialUnlockCost.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0295:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 0:
												if (enumerator.MoveNext())
												{
													num2 = 1;
													continue;
												}
												goto end_IL_0279;
											}
											UnlockIPCharacterItem current = enumerator.Current;
											special.Add((((UnlockIPCharacterItem)(current)).ItemID, ((UnlockIPCharacterItem)(current)).ItemNums));
											goto IL_0295;
											continue;
											end_IL_0279:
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
										if (num < ExprUtility.Multiply((-1691519837), (0)))
										{
											enumerator?.Dispose();
										}
										break;
									}
								}
								switch (0)
								{
								default:
									enumerator = ((CUnlockIPCharacterCost)(((RepeatedField<CUnlockIPCharacterCost>)(((ZoneVtuberUnlockedInfoResp)(((NetworkResult<ZoneVtuberUnlockedInfoResp>*)((nint)(&networkResult)))->Data)).LockedList))[(num3)])).UnlockCost.GetEnumerator();
									try
									{
										while (true)
										{
											IL_03d6:
											num2 = 1;
											while (true)
											{
												switch (num2)
												{
												case 1:
													if (!enumerator.MoveNext())
													{
														goto end_IL_037c;
													}
													num2 = 0;
													continue;
												}
												UnlockIPCharacterItem current2 = enumerator.Current;
												common.Add((((UnlockIPCharacterItem)(current2)).ItemID, ((UnlockIPCharacterItem)(current2)).ItemNums));
												goto IL_03d6;
												continue;
												end_IL_037c:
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
											if (num < 0)
											{
												enumerator?.Dispose();
											}
											break;
										}
									}
									break;
								}
								break;
							}
							IL_01c3:
							num2 = 3;
							continue;
							IL_01b2:
							num2 = 4;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[CompilerGenerated]
		private sealed class <GetUnlockedIPCharacters>d__20 : IEnumerable<IPCharacterData>, IEnumerable, IEnumerator<IPCharacterData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private IPCharacterData <>2__current;

			private int <>l__initialThreadId;

			private CharacterComponent self;

			public CharacterComponent <>3__self;

			private Func<IPCharacterData, bool> predicate;

			public Func<IPCharacterData, bool> <>3__predicate;

			private List<IPCharacterData>.Enumerator <>7__wrap1;

			IPCharacterData IEnumerator<IPCharacterData>.Current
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
			public <GetUnlockedIPCharacters>d__20(int <>1__state)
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
					default:
						num2 = <>1__state;
						if (num2 != -3)
						{
							break;
						}
						goto IL_0048;
					case 1:
						{
							if (num2 == (1))
							{
								goto IL_0048;
							}
							return;
						}
						IL_0048:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((CharacterComponentSystem.<GetUnlockedIPCharacters>d__20)(this)).<>m__Finally1();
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
					int num = 0;
					IPCharacterData current = default;
					int num2 = default;
					while (true)
					{
						switch (num)
						{
						case 8:
							if (!predicate(current))
							{
								goto IL_00a8;
							}
							goto IL_00fe;
						case 6:
							<>1__state = -3;
							goto IL_00a8;
						case 9:
							num = ((num2 != (1)) ? 5 : 6);
							break;
						case 12:
							<>7__wrap1 = self.IPCharacters.GetEnumerator();
							<>1__state = -3;
							goto IL_00a8;
						case 10:
							num = ((!<>7__wrap1.MoveNext()) ? 1 : 3);
							break;
						case 2:
							<>1__state = -1;
							num = ((self.IPCharacters != null) ? 12 : 11);
							break;
						case 5:
							return (byte)(0) != 0;
						case 4:
							if (predicate != null)
							{
								num = 8;
								break;
							}
							goto IL_00fe;
						case 7:
							<>2__current = current;
							<>1__state = 1;
							return (byte)(1) != 0;
						default:
							num2 = <>1__state;
							num = ((num2 == 0) ? 2 : 9);
							break;
						case 3:
							current = <>7__wrap1.Current;
							if (current.Unlocked)
							{
								num = 4;
								break;
							}
							goto IL_00a8;
						case 11:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 1:
							{
								((CharacterComponentSystem.<GetUnlockedIPCharacters>d__20)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)(0) != 0;
							}
							IL_00fe:
							num = 7;
							break;
							IL_00a8:
							num = 10;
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
			IEnumerator<IPCharacterData> IEnumerable<IPCharacterData>.GetEnumerator()
			{
				<GetUnlockedIPCharacters>d__20 obj = default;
								goto __obf_state_22_default;
				__obf_state_22_default:
					if (<>1__state == -2)
					{
						goto __obf_state_22_1;
					}
					goto IL_0054;
				__obf_state_22_0:
					<>1__state = 0;
					obj = this;
					goto IL_007b;
				__obf_state_22_1:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_22_0;
					}
					goto IL_0054;
				__obf_state_22_2:
					obj = new <GetUnlockedIPCharacters>d__20(0);
					goto IL_007b;
				__obf_state_22_4:
					{
						obj.self = <>3__self;
						obj.predicate = <>3__predicate;
						return obj;
					}
				IL_0054:
					goto __obf_state_22_2;
				IL_007b:
					goto __obf_state_22_4;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<IPCharacterData>)(this)).GetEnumerator();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCharacterDetailInfo>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public cfg.ip_character.IPCharacterEnum ipCharacterEnum;

			public CharacterComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 5 : 2);
					NetworkResult<ZoneVtuberIPCharacterInfoResp> networkResult = default;
					ETTask<NetworkResult<ZoneVtuberIPCharacterInfoResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							networkResult = ((ETTask<NetworkResult<ZoneVtuberIPCharacterInfoResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneVtuberIPCharacterInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 1 : 0);
							continue;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Character"), (ZoneClientCmd)(51404808));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("IpId={0}"), ((int)ipCharacterEnum));
							ZoneVtuberIPCharacterInfoReq zoneVtuberIPCharacterInfoReq = new ZoneVtuberIPCharacterInfoReq();
							((ZoneVtuberIPCharacterInfoReq)(zoneVtuberIPCharacterInfoReq)).VtuberIpId = ((int)ipCharacterEnum);
							ZoneVtuberIPCharacterInfoReq zoneVtuberIPCharacterInfoReq2 = zoneVtuberIPCharacterInfoReq;
							eTTask = ((ETTask<NetworkResult<ZoneVtuberIPCharacterInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneVtuberIPCharacterInfoResp>(((uint)51404808), (IMsg)(zoneVtuberIPCharacterInfoReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneVtuberIPCharacterInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_007a;
						}
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneVtuberIPCharacterInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							((VideoManager)(VideoManager.Instance)).RecordVideoSecretKey((VideoSecretKeyInfoMsg)(((ZoneVtuberIPCharacterInfoResp)(((NetworkResult<ZoneVtuberIPCharacterInfoResp>*)((nint)(&networkResult)))->Data)).VideoKeyInfo), (string)("ZoneCsVtuberIpcharacterInfo"));
							((CharacterComponent)(self)).SetIPCharacter((IPCharacterData)(ServerDataConverter.GetIPCharacterData((PlayerVtuberIpCharacterInfoMsg)(((ZoneVtuberIPCharacterInfoResp)(((NetworkResult<ZoneVtuberIPCharacterInfoResp>*)((nint)(&networkResult)))->Data)).IpcharacterInfo))));
							flag = (byte)(1) != 0;
							break;
						case 2:
							eTTask = (ETTask<NetworkResult<ZoneVtuberIPCharacterInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007a;
						case 0:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
								flag = (byte)(0) != 0;
								break;
							}
							IL_007a:
							num2 = 3;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCharacterDetailInfoList>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public List<int> ipList;

			public CharacterComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask<NetworkResult<ZoneVtuberIPCharacterListInfoResp>> eTTask = default;
					NetworkResult<ZoneVtuberIPCharacterListInfoResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask<NetworkResult<ZoneVtuberIPCharacterListInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005e;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneVtuberIPCharacterListInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							networkResult = ((ETTask<NetworkResult<ZoneVtuberIPCharacterListInfoResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneVtuberIPCharacterListInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 4;
								continue;
							}
							num2 = 1;
							break;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Character"), (ZoneClientCmd)(51404814));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("Count={0}"), (ipList.Count));
							ZoneVtuberIPCharacterListInfoReq zoneVtuberIPCharacterListInfoReq = new ZoneVtuberIPCharacterListInfoReq();
							((RepeatedField<int>)(((ZoneVtuberIPCharacterListInfoReq)(zoneVtuberIPCharacterListInfoReq)).VtuberIpIdList)).AddRange((IEnumerable<int>)(ipList));
							eTTask = ((ETTask<NetworkResult<ZoneVtuberIPCharacterListInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneVtuberIPCharacterListInfoResp>(((uint)51404814), (IMsg)(zoneVtuberIPCharacterListInfoReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneVtuberIPCharacterListInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_005e;
						}
						case 4:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								((VideoManager)(VideoManager.Instance)).RecordVideoSecretKey((VideoSecretKeyInfoMsg)(((ZoneVtuberIPCharacterListInfoResp)(((NetworkResult<ZoneVtuberIPCharacterListInfoResp>*)((nint)(&networkResult)))->Data)).VideoKeyInfo), (string)("ZoneCsVtuberIpcharacterListInfo"));
								IEnumerator<PlayerVtuberIpCharacterInfoMsg> enumerator = ((ZoneVtuberIPCharacterListInfoResp)(((NetworkResult<ZoneVtuberIPCharacterListInfoResp>*)((nint)(&networkResult)))->Data)).IpcharacterInfoList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_025c:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 1:
												if (!enumerator.MoveNext())
												{
													goto end_IL_0224;
												}
												num2 = 0;
												continue;
											}
											PlayerVtuberIpCharacterInfoMsg current = enumerator.Current;
											((CharacterComponent)(self)).SetIPCharacter((IPCharacterData)(ServerDataConverter.GetIPCharacterData((PlayerVtuberIpCharacterInfoMsg)(current))));
											goto IL_025c;
											continue;
											end_IL_0224:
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
										if (num < ExprUtility.Multiply((-1691519837), (0)))
										{
											enumerator?.Dispose();
										}
										break;
									}
								}
								num2 = 0;
								break;
							}
							IL_005e:
							num2 = 0;
							continue;
						}
						break;
					}
					switch (num2)
					{
					default:
						flag = (byte)(1) != 0;
						break;
					case 1:
						((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
						flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCharacterFullLevelInfo>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<CharacterFullLevelInfo> <>t__builder;

			public cfg.ip_character.IPCharacterEnum ipCharacterEnum;

			public int level;

			public CharacterComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterFullLevelInfo characterFullLevelInfo;
				try
				{
					int num2 = ((num == 0) ? 4 : 0);
					NetworkResult<ZoneVtuberUpgradeAttributeResp> networkResult = default;
					ETTask<NetworkResult<ZoneVtuberUpgradeAttributeResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
						{
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							Dictionary<int, int> fullLevelAttributes = new Dictionary<int, int>
							{
								{
									0,
									((Cfg.IpCharacter.UpgradeIPCharacterAttr)(((ZoneVtuberUpgradeAttributeInfoMsg)(((ZoneVtuberUpgradeAttributeResp)(((NetworkResult<ZoneVtuberUpgradeAttributeResp>*)((nint)(&networkResult)))->Data)).UpgradeInfo)).AttrInfo)).BasicWillPower
								},
								{
									1,
									((Cfg.IpCharacter.UpgradeIPCharacterAttr)(((ZoneVtuberUpgradeAttributeInfoMsg)(((ZoneVtuberUpgradeAttributeResp)(((NetworkResult<ZoneVtuberUpgradeAttributeResp>*)((nint)(&networkResult)))->Data)).UpgradeInfo)).AttrInfo)).BasicLogic
								},
								{
									2,
									((Cfg.IpCharacter.UpgradeIPCharacterAttr)(((ZoneVtuberUpgradeAttributeInfoMsg)(((ZoneVtuberUpgradeAttributeResp)(((NetworkResult<ZoneVtuberUpgradeAttributeResp>*)((nint)(&networkResult)))->Data)).UpgradeInfo)).AttrInfo)).BasicPerception
								}
							};
							Dictionary<int, int> fullLevelSpecialities = new Dictionary<int, int>
							{
								{
									0,
									((Cfg.IpCharacter.UpgradeIPCharacterAttr)(((ZoneVtuberUpgradeAttributeInfoMsg)(((ZoneVtuberUpgradeAttributeResp)(((NetworkResult<ZoneVtuberUpgradeAttributeResp>*)((nint)(&networkResult)))->Data)).UpgradeInfo)).AttrInfo)).BasicSingLevel
								},
								{
									1,
									((Cfg.IpCharacter.UpgradeIPCharacterAttr)(((ZoneVtuberUpgradeAttributeInfoMsg)(((ZoneVtuberUpgradeAttributeResp)(((NetworkResult<ZoneVtuberUpgradeAttributeResp>*)((nint)(&networkResult)))->Data)).UpgradeInfo)).AttrInfo)).BasicDanceLevel
								},
								{
									2,
									((Cfg.IpCharacter.UpgradeIPCharacterAttr)(((ZoneVtuberUpgradeAttributeInfoMsg)(((ZoneVtuberUpgradeAttributeResp)(((NetworkResult<ZoneVtuberUpgradeAttributeResp>*)((nint)(&networkResult)))->Data)).UpgradeInfo)).AttrInfo)).BasicGameLevel
								},
								{
									3,
									((Cfg.IpCharacter.UpgradeIPCharacterAttr)(((ZoneVtuberUpgradeAttributeInfoMsg)(((ZoneVtuberUpgradeAttributeResp)(((NetworkResult<ZoneVtuberUpgradeAttributeResp>*)((nint)(&networkResult)))->Data)).UpgradeInfo)).AttrInfo)).BasicTalkLevel
								}
							};
							characterFullLevelInfo = new CharacterFullLevelInfo
							{
								FullLevelAttributes = fullLevelAttributes,
								FullLevelSpecialities = fullLevelSpecialities,
								FullLevelLeaderStatusID = ((ZoneVtuberUpgradeAttributeInfoMsg)(((ZoneVtuberUpgradeAttributeResp)(((NetworkResult<ZoneVtuberUpgradeAttributeResp>*)((nint)(&networkResult)))->Data)).UpgradeInfo)).MaxLeaderStatusId
							};
							break;
						}
						case 2:
							networkResult = ((ETTask<NetworkResult<ZoneVtuberUpgradeAttributeResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneVtuberUpgradeAttributeResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 5 : 1);
							continue;
						case 4:
							eTTask = (ETTask<NetworkResult<ZoneVtuberUpgradeAttributeResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02aa;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<CharacterFullLevelInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneVtuberUpgradeAttributeResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Character"), (ZoneClientCmd)(51404805));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("IpId={0}, StarLevel={1}"), ((int)ipCharacterEnum), (level));
							ZoneVtuberUpgradeAttributeReq zoneVtuberUpgradeAttributeReq = new ZoneVtuberUpgradeAttributeReq();
							ZoneVtuberUpgradeAttributeInfoMsg zoneVtuberUpgradeAttributeInfoMsg = new ZoneVtuberUpgradeAttributeInfoMsg();
							((ZoneVtuberUpgradeAttributeInfoMsg)(zoneVtuberUpgradeAttributeInfoMsg)).VtuberIpId = ((int)ipCharacterEnum);
							((ZoneVtuberUpgradeAttributeInfoMsg)(zoneVtuberUpgradeAttributeInfoMsg)).StarLevel = (level);
							((ZoneVtuberUpgradeAttributeReq)(zoneVtuberUpgradeAttributeReq)).IpcharacterInfo = (ZoneVtuberUpgradeAttributeInfoMsg)(zoneVtuberUpgradeAttributeInfoMsg);
							ZoneVtuberUpgradeAttributeReq zoneVtuberUpgradeAttributeReq2 = zoneVtuberUpgradeAttributeReq;
							eTTask = ((ETTask<NetworkResult<ZoneVtuberUpgradeAttributeResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneVtuberUpgradeAttributeResp>(((uint)(51404805)), (IMsg)(zoneVtuberUpgradeAttributeReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneVtuberUpgradeAttributeResp>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_02aa;
						}
						case 1:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
								characterFullLevelInfo = null;
								break;
							}
							IL_02aa:
							num2 = 2;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<CharacterFullLevelInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<CharacterFullLevelInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((CharacterFullLevelInfo)(characterFullLevelInfo));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<CharacterFullLevelInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <UnlockCharacter>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<(bool, int)> <>t__builder;

			public int ipId;

			public int unlockType;

			public CharacterComponent self;

			public NetworkReceiveErrorHandle errCallback;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				(bool, int) tuple;
				try
				{
					int num2 = ((num != 0) ? 4 : 7);
					ETTask<NetworkResult<ZoneVtuberIPCharacterUnlockResp>> eTTask = default;
					NetworkResult<ZoneVtuberIPCharacterUnlockResp> networkResult = default;
					ZoneVtuberIPCharacterUnlockResp zoneVtuberIPCharacterUnlockResp = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<(bool, int)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneVtuberIPCharacterUnlockResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							networkResult = ((ETTask<NetworkResult<ZoneVtuberIPCharacterUnlockResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneVtuberIPCharacterUnlockResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 1 : 6);
							continue;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Character"), (ZoneClientCmd)(51404803));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("IpId={0}, UnlockType={1}"), (ipId), (unlockType));
							ZoneVtuberIPCharacterUnlockReq zoneVtuberIPCharacterUnlockReq = new ZoneVtuberIPCharacterUnlockReq();
							((ZoneVtuberIPCharacterUnlockReq)(zoneVtuberIPCharacterUnlockReq)).VtuberIpId = (ipId);
							((ZoneVtuberIPCharacterUnlockReq)(zoneVtuberIPCharacterUnlockReq)).UnlockType = (unlockType);
							ZoneVtuberIPCharacterUnlockReq zoneVtuberIPCharacterUnlockReq2 = zoneVtuberIPCharacterUnlockReq;
							eTTask = ((ETTask<NetworkResult<ZoneVtuberIPCharacterUnlockResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneVtuberIPCharacterUnlockResp>(((uint)(51404803)), (IMsg)(zoneVtuberIPCharacterUnlockReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(errCallback)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneVtuberIPCharacterUnlockResp>>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0285;
						}
						case 7:
							eTTask = (ETTask<NetworkResult<ZoneVtuberIPCharacterUnlockResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0285;
						case 1:
							zoneVtuberIPCharacterUnlockResp = ((NetworkResult<ZoneVtuberIPCharacterUnlockResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneVtuberIPCharacterUnlockResp == null) ? 2 : 3);
							continue;
						case 6:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							tuple = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 0);
							break;
						case 2:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							tuple = ((byte)(0) != 0, 0);
							break;
						case 3:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								((VideoManager)(VideoManager.Instance)).RecordVideoSecretKey((VideoSecretKeyInfoMsg)(((ZoneVtuberIPCharacterUnlockResp)(((NetworkResult<ZoneVtuberIPCharacterUnlockResp>*)((nint)(&networkResult)))->Data)).VideoKeyInfo), (string)("ZoneCsVtuberIpcharacterUnlock"));
								((CharacterComponent)(self)).SetIPCharacter((IPCharacterData)(ServerDataConverter.GetIPCharacterData((PlayerVtuberIpCharacterInfoMsg)(((ZoneVtuberIPCharacterUnlockResp)(((NetworkResult<ZoneVtuberIPCharacterUnlockResp>*)((nint)(&networkResult)))->Data)).IpcharacterInfo))));
								((CharacterComponent)(self)).SetLastUnlockPeriodCycle((cfg.ip_character.IPCharacterEnum)(ipId));
								tuple = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, ((ZoneVtuberIPCharacterUnlockResp)(zoneVtuberIPCharacterUnlockResp)).PlayPlotId);
								break;
							}
							IL_0285:
							num2 = 5;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<(bool, int)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<(bool, int)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((tuple));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<(bool, int)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <UpgradeCharacter>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int ipId;

			public CharacterComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 4 : 0);
					ETTask<NetworkResult<ZoneVtuberIPCharacterUpgradeResp>> eTTask = default;
					NetworkResult<ZoneVtuberIPCharacterUpgradeResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneVtuberIPCharacterUpgradeResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask<NetworkResult<ZoneVtuberIPCharacterUpgradeResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0054;
						case 1:
							networkResult = ((ETTask<NetworkResult<ZoneVtuberIPCharacterUpgradeResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneVtuberIPCharacterUpgradeResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 2 : 5);
							continue;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Character"), (ZoneClientCmd)(0x50FDA647 ^ 1408091715));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("IpId={0}"), (ipId));
							ZoneVtuberIPCharacterUpgradeReq zoneVtuberIPCharacterUpgradeReq = new ZoneVtuberIPCharacterUpgradeReq();
							((ZoneVtuberIPCharacterUpgradeReq)(zoneVtuberIPCharacterUpgradeReq)).VtuberIpId = (ipId);
							ZoneVtuberIPCharacterUpgradeReq zoneVtuberIPCharacterUpgradeReq2 = zoneVtuberIPCharacterUpgradeReq;
							eTTask = ((ETTask<NetworkResult<ZoneVtuberIPCharacterUpgradeResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneVtuberIPCharacterUpgradeResp>(((uint)(0x50FDA647 ^ 1408091715)), (IMsg)(zoneVtuberIPCharacterUpgradeReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneVtuberIPCharacterUpgradeResp>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0054;
						}
						case 5:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							((VideoManager)(VideoManager.Instance)).RecordVideoSecretKey((VideoSecretKeyInfoMsg)(((ZoneVtuberIPCharacterUpgradeResp)(((NetworkResult<ZoneVtuberIPCharacterUpgradeResp>*)((nint)(&networkResult)))->Data)).VideoKeyInfo), (string)("ZoneCsVtuberIpcharacterUpgrade"));
							((CharacterComponent)(self)).SetIPCharacter((IPCharacterData)(ServerDataConverter.GetIPCharacterData((PlayerVtuberIpCharacterInfoMsg)(((ZoneVtuberIPCharacterUpgradeInfo)(((ZoneVtuberIPCharacterUpgradeResp)(((NetworkResult<ZoneVtuberIPCharacterUpgradeResp>*)((nint)(&networkResult)))->Data)).UpgradeInfo)).IpcharacterInfo))));
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 2:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
								flag = (byte)(0) != 0;
								break;
							}
							IL_0054:
							num2 = 1;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[EntitySystem]
		private static void Awake(this CharacterComponent self)
		{
			self.IPCharacters = new List<IPCharacterData>();
		}

		[EntitySystem]
		private static void Reset(this CharacterComponent self)
		{
			CharacterComponent characterComponent = default;
						goto __obf_state_23_default;
			__obf_state_23_default:
				characterComponent = self;
				if (characterComponent.IPCharacters == null)
				{
					goto __obf_state_23_1;
				}
				goto IL_0043;
			__obf_state_23_1:
				characterComponent.IPCharacters = new List<IPCharacterData>();
				goto IL_0043;
			__obf_state_23_0:
				{
					self.IPCharacters.Clear();
					self.LastUnlockPeriodCycle = ExprUtility.Multiply((-1691519837), (0));
					return;
				}
			IL_0043:
				goto __obf_state_23_0;


		}

		public static void SyncFromLogin(this CharacterComponent self, RoleLoginVtuberInfoMsg info)
		{
			int num = 3;
			CharacterComponent characterComponent3 = default;
			CharacterComponent characterComponent = default;
			object obj = default;
			while (true)
			{
				CharacterComponent characterComponent2;
				object obj2;
				switch (num)
				{
				case 0:
					characterComponent2 = characterComponent3;
					obj2 = ((RoleLoginVtuberInfoMsg)(info)).IpCharacterBriefList;
					goto IL_0050;
				case 1:
					characterComponent2 = characterComponent3;
					obj2 = null;
					goto IL_0050;
				case 2:
					{
						characterComponent.IPCharacters = ServerDataConverter.ToList((IEnumerable<PlayerVtuberIpCharacterBriefInfoMsg>)(obj), (Func<PlayerVtuberIpCharacterBriefInfoMsg, IPCharacterData>)(new Func<PlayerVtuberIpCharacterBriefInfoMsg, IPCharacterData>(ServerDataConverter.GetIPCharacterData)));
						((CharacterComponent)(self)).RefreshLastUnlockPeriodCycle();
						return;
					}
					IL_0050:
					obj = obj2;
					characterComponent = characterComponent2;
					num = 2;
					continue;
				}
				if (info == null)
				{
					characterComponent3 = self;
					num = 1;
				}
				else
				{
					characterComponent3 = self;
					num = 0;
				}
			}
		}

		public static bool HasIPCharacterList(this CharacterComponent self)
		{
			return self.IPCharacters != null;
		}

		public static int GetCharacterInWhichPeriodCycle(cfg.ip_character.IPCharacterEnum character)
		{
			int num = 2;
			cfg.ip_character.TBIPCharacterCycle tBIPCharacterCycle = default;
			cfg.ip_character.CIPCharacterCycle current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				default:
					tBIPCharacterCycle = ((Tables)(CfgManager.tables)).TBIPCharacterCycle;
					if (tBIPCharacterCycle != null)
					{
						num = 0;
						break;
					}
					goto IL_0046;
				case 0:
					if (((cfg.ip_character.TBIPCharacterCycle)(tBIPCharacterCycle)).DataList != null)
					{
						num = 3;
						break;
					}
					goto IL_0046;
				case 3:
					{
						List<cfg.ip_character.CIPCharacterCycle>.Enumerator enumerator = ((cfg.ip_character.TBIPCharacterCycle)(tBIPCharacterCycle)).DataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_011a:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 4:
										if (((cfg.ip_character.CIPCharacterCycle)(current)).Ipid.IndexOf(character) >= ExprUtility.Multiply((-1691519837), (0)))
										{
											num = 3;
											continue;
										}
										break;
									case 2:
										if (((cfg.ip_character.CIPCharacterCycle)(current)).Ipid != null)
										{
											num = 4;
											continue;
										}
										break;
									case 3:
										return ((cfg.ip_character.CIPCharacterCycle)(current)).Id;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 2;
											continue;
										}
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0093;
									}
									goto IL_011a;
									continue;
									end_IL_0093:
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
							_ => ExprUtility.Multiply((-1691519837), (0)), 
						};
					}
					IL_0046:
					num = 1;
					break;
				}
			}
		}

		public static List<cfg.ip_character.IPCharacterEnum> GetPeriodCycleCharacterList(int periodId)
		{
			int num = 3;
			cfg.ip_character.TBIPCharacterCycle tBIPCharacterCycle = default;
			cfg.ip_character.CIPCharacterCycle cIPCharacterCycle = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					obj = ((cfg.ip_character.TBIPCharacterCycle)(tBIPCharacterCycle)).GetOrDefault((periodId));
					goto IL_00c3;
				case 2:
					if (((cfg.ip_character.CIPCharacterCycle)(cIPCharacterCycle)).Ipid.Count == 0)
					{
						goto IL_009e;
					}
					num = 6;
					continue;
				case 0:
					if (((cfg.ip_character.CIPCharacterCycle)(cIPCharacterCycle)).Ipid != null)
					{
						num = 2;
						continue;
					}
					goto IL_009e;
				case 5:
					cIPCharacterCycle = (cfg.ip_character.CIPCharacterCycle)obj2;
					if (cIPCharacterCycle != null)
					{
						num = 0;
						continue;
					}
					goto IL_009e;
				case 4:
					obj = null;
					goto IL_00c3;
				case 6:
					{
						return ((cfg.ip_character.CIPCharacterCycle)(cIPCharacterCycle)).Ipid;
					}
					IL_009e:
					return null;
					IL_00c3:
					obj2 = obj;
					num = 5;
					continue;
				}
				cfg.ip_character.TBIPCharacterCycle tBIPCharacterCycle2 = ((Tables)(CfgManager.tables)).TBIPCharacterCycle;
				if (tBIPCharacterCycle2 == null)
				{
					tBIPCharacterCycle = tBIPCharacterCycle2;
					num = 4;
				}
				else
				{
					tBIPCharacterCycle = tBIPCharacterCycle2;
					num = 1;
				}
			}
		}

		public static void SetLastUnlockPeriodCycle(this CharacterComponent self, cfg.ip_character.IPCharacterEnum character)
		{
			self.LastUnlockPeriodCycle = CharacterComponentSystem.GetCharacterInWhichPeriodCycle((cfg.ip_character.IPCharacterEnum)((int)character));
		}

		public static void RefreshLastUnlockPeriodCycle(this CharacterComponent self)
		{
			int num = 3;
			IPCharacterData iPCharacterData = default;
			List<IPCharacterData> iPCharacters = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					self.LastUnlockPeriodCycle = CharacterComponentSystem.GetCharacterInWhichPeriodCycle((cfg.ip_character.IPCharacterEnum)((int)iPCharacterData.IP));
					return;
				default:
					self.LastUnlockPeriodCycle = 0;
					iPCharacters = self.IPCharacters;
					if (iPCharacters == null)
					{
						return;
					}
					num = 4;
					continue;
				case 6:
					if (iPCharacterData.Unlocked)
					{
						num = 2;
						continue;
					}
					goto IL_00a7;
				case 4:
					if (iPCharacters.Count == 0)
					{
						return;
					}
					num = 7;
					continue;
				case 5:
					iPCharacterData = iPCharacters[num2];
					if (iPCharacterData != null)
					{
						num = 6;
						continue;
					}
					goto IL_00a7;
				case 1:
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				case 7:
					num2 = iPCharacters.Count - (1);
					break;
				case 0:
					{
						if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 5;
							continue;
						}
						return;
					}
					IL_00a7:
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		public static void SyncFromCultivateScriptComplete(this CharacterComponent self, RepeatedField<CellBoxCharacterUpdateInfoMsg> characterInfos)
		{
			if (characterInfos == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				using IEnumerator<CellBoxCharacterUpdateInfoMsg> enumerator = characterInfos.GetEnumerator();
				CellBoxCharacterUpdateInfoMsg current = default;
				IPCharacterData iPCharacterData = default;
				while (true)
				{
					int num = 2;
					while (true)
					{
						switch (num)
						{
						default:
							current = enumerator.Current;
							iPCharacterData = ((CharacterComponent)(self)).GetUnlockedIPCharacter((cfg.ip_character.IPCharacterEnum)(((CellBoxCharacterUpdateInfoMsg)(current)).IpId));
							if (iPCharacterData != null)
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
						case 0:
							iPCharacterData.FavorLevel = CultivationUtil.GetLevelByFavorValue((((CellBoxCharacterUpdateInfoMsg)(current)).Favorability));
							break;
						}
						break;
					}
				}
			}
			}
		}

		public static void SetIPCharacter(this CharacterComponent self, IPCharacterData characterData)
		{
			int num = ((characterData == null) ? 0 : 4);
			int num2 = default;
			List<IPCharacterData> list3 = default;
			List<IPCharacterData> list2 = default;
			bool flag = default;
			CharacterComponent characterComponent = default;
			while (true)
			{
				List<IPCharacterData> list;
				switch (num)
				{
				case 7:
					if (num2 < list3.Count)
					{
						num = 3;
						break;
					}
					goto IL_0039;
				case 3:
					num = ((list3[num2].IP != characterData.IP) ? 1 : 2);
					break;
				default:
					Log.LogError((string)("[Character] 待设置角色数据为空"));
					return;
				case 8:
					list3 = list2;
					flag = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0044;
				case 2:
					list3[num2] = characterData;
					flag = (byte)(1) != 0;
					goto IL_0039;
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0044;
				case 5:
					list = (characterComponent.IPCharacters = new List<IPCharacterData>());
					goto IL_0158;
				case 4:
					characterComponent = self;
					list = characterComponent.IPCharacters;
					if (list == null)
					{
						list2 = list;
						num = 5;
						break;
					}
					goto IL_0158;
				case 6:
					{
						self.IPCharacters.Add(characterData);
						return;
					}
					IL_0039:
					if (flag)
					{
						return;
					}
					num = 6;
					break;
					IL_0158:
					list2 = list;
					num = 8;
					break;
					IL_0044:
					num = 7;
					break;
				}
			}
		}

		public static int GetTotalCharacterCount(this CharacterComponent self)
		{
			int num = 0;
			List<IPCharacterData> list = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return list.Count;
				}
				List<IPCharacterData> iPCharacters = self.IPCharacters;
				if (iPCharacters == null)
				{
					list = iPCharacters;
					num = 1;
				}
				else
				{
					list = iPCharacters;
					num = 2;
				}
			}
		}

		public static int GetCharacterCount(this CharacterComponent self, Func<IPCharacterData, bool> predicate = null)
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				using IEnumerator<IPCharacterData> enumerator = CharacterComponentSystem.GetIPCharacters((CharacterComponent)(self), (Func<IPCharacterData, bool>)(predicate)).GetEnumerator();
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
					_ = enumerator.Current;
					num = ExprUtility.Add((num), (1));
				}
			}
			}
		}

		public static IPCharacterData GetIPCharacter(this CharacterComponent self, Func<IPCharacterData, bool> predicate = null)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<IPCharacterData> enumerator = CharacterComponentSystem.GetIPCharacters((CharacterComponent)(self), (Func<IPCharacterData, bool>)(predicate)).GetEnumerator())
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						default:
							return enumerator.Current;
						case 1:
							if (enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				return null;
			}
			}
		}

		[IteratorStateMachine(typeof(<GetIPCharacters>d__13))]
		private static IEnumerable<IPCharacterData> GetIPCharacters(this CharacterComponent self, Func<IPCharacterData, bool> predicate = null)
		{
			return new <GetIPCharacters>d__13(-2)
			{
				<>3__self = self,
				<>3__predicate = predicate
			};
		}

		public static IPCharacterData GetUnlockedIPCharacter(this CharacterComponent self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			return ((CharacterComponent)(self)).GetUnlockedIPCharacter((Func<IPCharacterData, bool>)((Func<IPCharacterData, bool>)((IPCharacterData x) => x.IP == characterIP)));
		}

		public static bool IsIPCharacterUnlocked(this CharacterComponent self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 1;
			IPCharacterData iPCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					return iPCharacterData.Unlocked;
				}
				iPCharacterData = ((CharacterComponent)(self)).GetIPCharacter((Func<IPCharacterData, bool>)((Func<IPCharacterData, bool>)((IPCharacterData x) => ((x != null) ? 1 : 0) switch
				{
					0 => (byte)(0) != 0, 
					_ => x.IP == characterIP, 
				})));
				num = ((iPCharacterData == null) ? 0 : 2);
			}
		}

		public static IPCharacterData GetUnlockedIPCharacter(this CharacterComponent self, Func<IPCharacterData, bool> predicate = null)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<IPCharacterData> enumerator = ((CharacterComponent)(self)).GetUnlockedIPCharacters((Func<IPCharacterData, bool>)(predicate)).GetEnumerator())
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							return enumerator.Current;
						case 0:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				return null;
			}
			}
		}

		public static bool HasFavorRewardCanClaim(this IPCharacterData ipData)
		{
			return ((ipData == null) ? 0 : 1) switch
			{
				1 => ipData.RedPoint, 
				_ => (byte)(0) != 0, 
			};
		}

		public static bool HasAnyUnlockedFavorRewardCanClaim(this CharacterComponent self)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<IPCharacterData> enumerator = ((CharacterComponent)(self)).GetUnlockedIPCharacters((Func<IPCharacterData, bool>)(null)).GetEnumerator())
				{
					while (true)
					{
						IL_0081:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0034;
								}
								num = 1;
								continue;
							case 2:
								return (byte)(1) != 0;
							}
							if (enumerator.Current.RedPoint)
							{
								num = 2;
								continue;
							}
							goto IL_0081;
							continue;
							end_IL_0034:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		public static bool HasOtherUnlockedFavorRewardCanClaim(this CharacterComponent self, cfg.ip_character.IPCharacterEnum current)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<IPCharacterData> enumerator = ((CharacterComponent)(self)).GetUnlockedIPCharacters((Func<IPCharacterData, bool>)(null)).GetEnumerator())
				{
					IPCharacterData current2 = default;
					while (true)
					{
						IL_008a:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0034;
								}
								num = 0;
								continue;
							default:
								current2 = enumerator.Current;
								if (current2.IP != current)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								if (current2.RedPoint)
								{
									num = 3;
									continue;
								}
								break;
							case 3:
								return (byte)(1) != 0;
							}
							goto IL_008a;
							continue;
							end_IL_0034:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
			}
		}

		[IteratorStateMachine(typeof(<GetUnlockedIPCharacters>d__20))]
		public static IEnumerable<IPCharacterData> GetUnlockedIPCharacters(this CharacterComponent self, Func<IPCharacterData, bool> predicate = null)
		{
			return new <GetUnlockedIPCharacters>d__20(-2)
			{
				<>3__self = self,
				<>3__predicate = predicate
			};
		}

		public static void GetUnlockedIPCharacters(this CharacterComponent self, List<IPCharacterData> characterList, Func<IPCharacterData, bool> predicate = null)
		{
			switch ((characterList == null) ? 1 : 0)
			{
			default:
				Log.LogError((string)("[Character] 待填充的角色列表为空"));
				break;
			case 0:
				characterList.Clear();
				characterList.AddRange(((CharacterComponent)(self)).GetUnlockedIPCharacters((Func<IPCharacterData, bool>)(predicate)));
				break;
			}
		}

		public unsafe static List<IPCharacterData> GetFullIPCharacters(this CharacterComponent self)
		{
			switch (0)
			{
			default:
			{
				List<IPCharacterData> list = new List<IPCharacterData>();
				Dictionary<int, bool> dictionary = default;
				PooledObject<Dictionary<int, bool>> pooledObject = DictionaryPool<int, bool>.Get(out *(Dictionary<int, bool>*)((UIntPtr)(&dictionary)));
				try
				{
					switch (0)
					{
					default:
					{
						using (IEnumerator<IPCharacterData> enumerator = ((CharacterComponent)(self)).GetUnlockedIPCharacters((Func<IPCharacterData, bool>)(null)).GetEnumerator())
						{
							while (true)
							{
								IL_00b8:
								int num = 1;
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
										goto end_IL_0068;
									}
									IPCharacterData current = enumerator.Current;
									dictionary[(int)current.IP] = (byte)(1) != 0;
									list.Add(current);
									goto IL_00b8;
									continue;
									end_IL_0068:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						default:
						{
							List<cfg.ip_character.CIPCharacter>.Enumerator enumerator2 = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).DataList.GetEnumerator();
							try
							{
								<>c__DisplayClass22_0 obj = default;
								while (true)
								{
									IL_0197:
									int num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_011c;
											}
											num = 2;
											continue;
										case 1:
											list.Add(((CharacterComponent)(self)).GetIPCharacter((Func<IPCharacterData, bool>)(new Func<IPCharacterData, bool>(obj.<GetFullIPCharacters>b__0))));
											break;
										default:
											obj = new <>c__DisplayClass22_0();
											obj.character = enumerator2.Current;
											if (!dictionary.ContainsKey((int)((cfg.ip_character.CIPCharacter)(obj.character)).Id))
											{
												num = 1;
												continue;
											}
											break;
										}
										goto IL_0197;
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
							return 0 switch
							{
								_ => list, 
							};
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
		}

		public static BattleCharacterData GetBattleCharacterData(this CharacterComponent self, int vType)
		{
			int num = 5;
			<>c__DisplayClass23_0 obj = default;
			CCharacter cCharacter = default;
			IPCharacterData iPCharacterData = default;
			BattleCharacterData current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					obj.ipid = (int)((CCharacter)(cCharacter)).IpId;
					iPCharacterData = ((CharacterComponent)(self)).GetIPCharacter((Func<IPCharacterData, bool>)(new Func<IPCharacterData, bool>(obj.<GetBattleCharacterData>b__0)));
					if (iPCharacterData != null)
					{
						num = 4;
						break;
					}
					goto IL_0074;
				case 2:
					Log.Warning((string)(ZString.Format((string)("[CharacterComponent] 局外角色数据不存在或未拉取详情, ipid: {0}, vType: {1}"), (obj.ipid), (vType))));
					return null;
				case 0:
					Log.Warning((string)(ZString.Format((string)("[CharacterComponent] 角色配置不存在, vType: {0}"), (vType))));
					return null;
				case 4:
					if (iPCharacterData.BattleCharacters != null)
					{
						num = 3;
						break;
					}
					goto IL_0074;
				default:
					obj = new <>c__DisplayClass23_0();
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((vType));
					num = ((cCharacter == null) ? 0 : 1);
					break;
				case 3:
					{
						List<BattleCharacterData>.Enumerator enumerator = iPCharacterData.BattleCharacters.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0170:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0120;
										}
										num = 0;
										continue;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 2;
											continue;
										}
										break;
									case 1:
										return current;
									case 2:
										if (current.CharacterID == vType)
										{
											num = 1;
											continue;
										}
										break;
									}
									goto IL_0170;
									continue;
									end_IL_0120:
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
						default:
							Log.Warning((string)(ZString.Format((string)("[CharacterComponent] 局外武戏角色数据不存在, ipid: {0}, vType: {1}"), (obj.ipid), (vType))));
							return null;
						}
					}
					IL_0074:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<UnlockCharacter>d__24))]
		public unsafe static ETTask<(bool, int)> UnlockCharacter(this CharacterComponent self, int ipId, int unlockType, NetworkReceiveErrorHandle errCallback)
		{
			<UnlockCharacter>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<(bool, int)>.Create();
			obj.self = self;
			obj.ipId = ipId;
			obj.unlockType = unlockType;
			obj.errCallback = errCallback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<(bool, int)>*)((nint)(&obj.<>t__builder)))->Start(ref *(CharacterComponentSystem.<UnlockCharacter>d__24*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<(bool, int)>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<UpgradeCharacter>d__25))]
		public unsafe static ETTask<bool> UpgradeCharacter(this CharacterComponent self, int ipId)
		{
			<UpgradeCharacter>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.ipId = ipId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CharacterComponentSystem.<UpgradeCharacter>d__25*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static int GetUnlockedIPCharacterCount(this CharacterComponent self)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num = ((self.IPCharacters != null) ? 2 : 0);
					break;
				case 0:
					return 0;
				case 2:
				{
					List<IPCharacterData>.Enumerator enumerator = self.IPCharacters.GetEnumerator();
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
									if (enumerator.Current.Unlocked)
									{
										num = 2;
										continue;
									}
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return num2;
								case 2:
									num2 += 1;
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
		}

		[AsyncStateMachine(typeof(<GetUnlockIPCharactersCost>d__27))]
		public unsafe static ETTask GetUnlockIPCharactersCost(this CharacterComponent self, List<(int, int)> common, List<(int, int)> special)
		{
			<GetUnlockIPCharactersCost>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.common = common;
			obj.special = special;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CharacterComponentSystem.<GetUnlockIPCharactersCost>d__27*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCharacterDetailInfoList>d__28))]
		public unsafe static ETTask<bool> RequestCharacterDetailInfoList(this CharacterComponent self, List<int> ipList)
		{
			<RequestCharacterDetailInfoList>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.ipList = ipList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CharacterComponentSystem.<RequestCharacterDetailInfoList>d__28*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCharacterDetailInfo>d__29))]
		public unsafe static ETTask<bool> RequestCharacterDetailInfo(this CharacterComponent self, cfg.ip_character.IPCharacterEnum ipCharacterEnum)
		{
			<RequestCharacterDetailInfo>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.ipCharacterEnum = ipCharacterEnum;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CharacterComponentSystem.<RequestCharacterDetailInfo>d__29*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCharacterFullLevelInfo>d__30))]
		public unsafe static ETTask<CharacterFullLevelInfo> RequestCharacterFullLevelInfo(this CharacterComponent self, cfg.ip_character.IPCharacterEnum ipCharacterEnum, int level)
		{
			<RequestCharacterFullLevelInfo>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<CharacterFullLevelInfo>.Create();
			obj.self = self;
			obj.ipCharacterEnum = ipCharacterEnum;
			obj.level = level;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<CharacterFullLevelInfo>*)((nint)(&obj.<>t__builder)))->Start(ref *(CharacterComponentSystem.<RequestCharacterFullLevelInfo>d__30*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<CharacterFullLevelInfo>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static CharacterComponent CharacterComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).SystemDomainComp())).GetComponent<CharacterComponent>();
		}

		public static void AssembleDomainComponents(this CharacterComponent self)
		{
		}

		public static void DisassembleDomainComponents(this CharacterComponent self)
		{
		}
	}
}
