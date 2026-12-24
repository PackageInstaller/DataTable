namespace VGame.Function
{
	[FriendOf(typeof(StoryVariableComponent))]
	public static class StoryVariableComponentSystem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InitVariableFromServer>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public StoryVariableComponent self;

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
					int num2;
					if (num != 0)
					{
						num2 = 2;
						while (true)
						{
							switch (num2)
							{
							default:
							{
								EventDispatcherComponent eventDispatcherComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
								((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_StoryVariable>)(new Action<Evt_StoryVariable>(self.UpdateVariableCall)));
								((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_StoryVariable>)(new Action<Evt_StoryVariable>(self.UpdateVariableCall)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								if (((StoryVariableComponent)(self)).StoryVariables.Count > 0)
								{
									num2 = 0;
									continue;
								}
								goto IL_00e2;
							}
							case 0:
								((StoryVariableComponent)(self)).StoryVariables.Clear();
								goto IL_00e2;
							case 1:
								break;
								IL_00e2:
								num2 = 1;
								continue;
							}
							break;
						}
						List<cfg.story.GlobalStoryField>.Enumerator enumerator = ((TbGlobalStoryField)(((Tables)(CfgManager.tables)).TbGlobalStoryField)).DataList.GetEnumerator();
						try
						{
							Dictionary<GlobalStoryFieldType, StoryVariable> dictionary2 = default;
							int num3 = default;
							StoryVariable storyVariable3 = default;
							StoryVariable storyVariable2 = default;
							int variableType = default;
							StoryVariable storyVariable6 = default;
							StoryVariable storyVariable7 = default;
							int num6 = default;
							Dictionary<GlobalStoryFieldType, StoryVariable> dictionary4 = default;
							while (true)
							{
								IL_0215:
								num2 = 4;
								while (true)
								{
									Dictionary<GlobalStoryFieldType, StoryVariable> dictionary3;
									int num4;
									StoryVariable storyVariable4;
									StoryVariable storyVariable5;
									int num5;
									switch (num2)
									{
									case 1:
										dictionary3 = dictionary2;
										num4 = num3;
										storyVariable4 = storyVariable3;
										storyVariable5 = storyVariable2;
										num5 = 1;
										break;
									case 2:
										goto IL_0177;
									case 3:
										dictionary3 = dictionary2;
										num4 = num3;
										storyVariable4 = storyVariable3;
										storyVariable5 = storyVariable2;
										num5 = ExprUtility.Multiply((-1691519837), (0));
										break;
									case 4:
										if (enumerator.MoveNext())
										{
											num2 = 0;
											continue;
										}
										goto end_IL_0142;
									default:
									{
										cfg.story.GlobalStoryField current = enumerator.Current;
										Dictionary<GlobalStoryFieldType, StoryVariable> dictionary = ((StoryVariableComponent)(self)).StoryVariables;
										GlobalStoryFieldType globalStoryFieldType = ((cfg.story.GlobalStoryField)(current)).GlobalStoryVarName;
										StoryVariable storyVariable = new StoryVariable
										{
											Value = ((cfg.story.GlobalStoryField)(current)).DefaultValue
										};
										if (((cfg.story.GlobalStoryField)(current)).VariableType != cfg.dialogue.EVariableType.GLOBAL)
										{
											storyVariable2 = storyVariable;
											storyVariable3 = storyVariable;
											num3 = (int)globalStoryFieldType;
											dictionary2 = dictionary;
											num2 = 1;
										}
										else
										{
											storyVariable2 = storyVariable;
											storyVariable3 = storyVariable;
											num3 = (int)globalStoryFieldType;
											dictionary2 = dictionary;
											num2 = 3;
										}
										continue;
									}
									}
									variableType = num5;
									storyVariable6 = storyVariable5;
									storyVariable7 = storyVariable4;
									num6 = num4;
									dictionary4 = dictionary3;
									num2 = 2;
									continue;
									IL_0177:
									Dictionary<GlobalStoryFieldType, StoryVariable> dictionary5 = dictionary4;
									int key = num6;
									StoryVariable value = storyVariable7;
									storyVariable6.VariableType = (VGame.Battle.Model.EVariableType)variableType;
									dictionary5.Add((GlobalStoryFieldType)key, value);
									goto IL_0215;
									continue;
									end_IL_0142:
									break;
								}
								break;
							}
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 0:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								default:
									if (num < 0)
									{
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
						}
						num2 = 2;
					}
					else
					{
						num2 = 1;
					}
					ETTask<NetworkResult<ZoneCultivateStoryRecordFieldInfoResp>> eTTask = default;
					NetworkResult<ZoneCultivateStoryRecordFieldInfoResp> networkResult = default;
					int num7 = default;
					ZoneCultivateStoryRecordFieldInfo current2 = default;
					KeyValuePair<GlobalStoryFieldType, StoryVariable> current3 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask<NetworkResult<ZoneCultivateStoryRecordFieldInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0312;
						default:
						{
							ZoneCultivateStoryRecordFieldInfoReq zoneCultivateStoryRecordFieldInfoReq = new ZoneCultivateStoryRecordFieldInfoReq();
							((RepeatedField<int>)(((ZoneCultivateStoryRecordFieldInfoReq)(zoneCultivateStoryRecordFieldInfoReq)).FieldTypeList)).Add((ExprUtility.Multiply((-1691519837), (0))));
							((RepeatedField<int>)(((ZoneCultivateStoryRecordFieldInfoReq)(zoneCultivateStoryRecordFieldInfoReq)).FieldTypeList)).Add((1));
							ZoneCultivateStoryRecordFieldInfoReq zoneCultivateStoryRecordFieldInfoReq2 = zoneCultivateStoryRecordFieldInfoReq;
							eTTask = ((ETTask<NetworkResult<ZoneCultivateStoryRecordFieldInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateStoryRecordFieldInfoResp>(((uint)(51388514)), (IMsg)(zoneCultivateStoryRecordFieldInfoReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateStoryRecordFieldInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0312;
						}
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateStoryRecordFieldInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateStoryRecordFieldInfoResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneCultivateStoryRecordFieldInfoResp>*)((nint)(&networkResult)))->IsSuccess)
							{
								num2 = 3;
								continue;
							}
							num2 = 1;
							break;
						case 3:
							{
								IEnumerator<ZoneCultivateStoryRecordFieldInfo> enumerator2 = ((ZoneCultivateStoryRecordFieldInfoResp)(((NetworkResult<ZoneCultivateStoryRecordFieldInfoResp>*)((nint)(&networkResult)))->Data)).FieldInfoList.GetEnumerator();
								try
								{
									while (true)
									{
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											default:
												num7 += 1;
												break;
											case 0:
												if (enumerator2.MoveNext())
												{
													num2 = 0;
													goto IL_045b;
												}
												goto end_IL_0629;
											case 2:
												{
													if (num7 < ((RepeatedField<IntKV>)(((ZoneCultivateStoryRecordFieldInfo)(current2)).FieldList)).Count)
													{
														num2 = 1;
														goto IL_045b;
													}
													goto end_IL_05c3;
												}
												IL_045b:
												switch (num2)
												{
												case 1:
												{
													Dictionary<GlobalStoryFieldType, StoryVariable>.Enumerator enumerator3 = ((StoryVariableComponent)(self)).StoryVariables.GetEnumerator();
													try
													{
														while (true)
														{
															IL_0555:
															num2 = 0;
															while (true)
															{
																switch (num2)
																{
																case 0:
																	if (!enumerator3.MoveNext())
																	{
																		goto end_IL_04be;
																	}
																	num2 = 2;
																	continue;
																case 1:
																	current3.Value.Value = ((IntKV)(((RepeatedField<IntKV>)(((ZoneCultivateStoryRecordFieldInfo)(current2)).FieldList))[(num7)])).Value;
																	goto end_IL_04be;
																}
																current3 = enumerator3.Current;
																if (((IntKV)(((RepeatedField<IntKV>)(((ZoneCultivateStoryRecordFieldInfo)(current2)).FieldList))[(num7)])).Key == (int)current3.Key)
																{
																	num2 = 1;
																	continue;
																}
																goto IL_0555;
																continue;
																end_IL_04be:
																break;
															}
															break;
														}
													}
													finally
													{
														num2 = 0;
														while (true)
														{
															switch (num2)
															{
															default:
																if (num < 0)
																{
																	goto IL_058a;
																}
																break;
															case 1:
																((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
																break;
															}
															break;
															IL_058a:
															num2 = 1;
														}
													}
													num2 = 1;
													continue;
												}
												}
												current2 = enumerator2.Current;
												num7 = 0;
												break;
											}
											num2 = 2;
											continue;
											end_IL_05c3:
											break;
										}
										continue;
										end_IL_0629:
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
											enumerator2?.Dispose();
										}
										break;
									}
								}
								num2 = 0;
								break;
							}
							IL_0312:
							num2 = 0;
							continue;
						}
						break;
					}
					flag = num2 switch
					{
						1 => (byte)(0) != 0, 
						_ => (byte)(1) != 0, 
					};
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <UpdateVariable>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GlobalStoryFieldType variableName;

			public int value;

			public StoryVariableComponent self;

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
					int num2 = ((num == 0) ? 2 : 3);
					NetworkResult<ZoneCultivateStoryRecordSetFieldInfoResp> networkResult = default;
					ETTask<NetworkResult<ZoneCultivateStoryRecordSetFieldInfoResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateStoryRecordSetFieldInfoResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneCultivateStoryRecordSetFieldInfoResp>*)((nint)(&networkResult)))->IsSuccess ? 1 : 4);
							continue;
						default:
						{
							ZoneCultivateStoryRecordFieldInfo zoneCultivateStoryRecordFieldInfo = new ZoneCultivateStoryRecordFieldInfo();
							RepeatedField<IntKV> repeatedField = ((ZoneCultivateStoryRecordFieldInfo)(zoneCultivateStoryRecordFieldInfo)).FieldList;
							IntKV intKV = new IntKV();
							((IntKV)(intKV)).Key = ((int)variableName);
							((IntKV)(intKV)).Value = (value);
							((RepeatedField<IntKV>)(repeatedField)).Add((IntKV)(intKV));
							ZoneCultivateStoryRecordFieldInfo zoneCultivateStoryRecordFieldInfo2 = zoneCultivateStoryRecordFieldInfo;
							((ZoneCultivateStoryRecordFieldInfo)(zoneCultivateStoryRecordFieldInfo2)).FieldType = ((int)((StoryVariableComponent)(self)).StoryVariables[variableName].VariableType);
							ZoneCultivateStoryRecordSetFieldInfoReq zoneCultivateStoryRecordSetFieldInfoReq = new ZoneCultivateStoryRecordSetFieldInfoReq();
							((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(((ZoneCultivateStoryRecordSetFieldInfoReq)(zoneCultivateStoryRecordSetFieldInfoReq)).FieldInfoList)).Add((ZoneCultivateStoryRecordFieldInfo)(zoneCultivateStoryRecordFieldInfo2));
							ZoneCultivateStoryRecordSetFieldInfoReq zoneCultivateStoryRecordSetFieldInfoReq2 = zoneCultivateStoryRecordSetFieldInfoReq;
							Log.Info((string)(ZString.Format((string)("[Story][Variable]SendAsync Name:{0}, Value:{1}"), (GlobalStoryFieldType)((int)variableName), (value))));
							eTTask = ((ETTask<NetworkResult<ZoneCultivateStoryRecordSetFieldInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateStoryRecordSetFieldInfoResp>(((uint)51388515), (IMsg)(zoneCultivateStoryRecordSetFieldInfoReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateStoryRecordSetFieldInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0297;
						}
						case 1:
							((StoryVariableComponent)(self)).StoryVariables[variableName].Value = value;
							((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_GlobalValueChange
							{
								Key = variableName,
								Value = value
							}));
							Log.Info((string)(ZString.Format((string)("[Story][Variable]Get Resp. VariableName:{0} changed to {1}"), (GlobalStoryFieldType)((int)variableName), (value))));
							flag = (byte)(1) != 0;
							break;
						case 2:
							eTTask = (ETTask<NetworkResult<ZoneCultivateStoryRecordSetFieldInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0297;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateStoryRecordSetFieldInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							{
								Log.Error((string)(ZString.Format((string)("[Story][Variable]Get Resp fail. VariableName:{0}, error code:{1}"), (GlobalStoryFieldType)((int)variableName), (((NetworkResult<ZoneCultivateStoryRecordSetFieldInfoResp>*)((nint)(&networkResult)))->ErrorCode))));
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							IL_0297:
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <UpdateVariable>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ZoneCultivateStoryRecordFieldInfo record;

			public StoryVariableComponent self;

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
					int num2 = ((num != 0) ? 2 : 0);
					ETTask<NetworkResult<ZoneCultivateStoryRecordSetFieldInfoResp>> eTTask = default;
					NetworkResult<ZoneCultivateStoryRecordSetFieldInfoResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateStoryRecordSetFieldInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							ZoneCultivateStoryRecordSetFieldInfoReq zoneCultivateStoryRecordSetFieldInfoReq = new ZoneCultivateStoryRecordSetFieldInfoReq();
							((RepeatedField<ZoneCultivateStoryRecordFieldInfo>)(((ZoneCultivateStoryRecordSetFieldInfoReq)(zoneCultivateStoryRecordSetFieldInfoReq)).FieldInfoList)).Add((ZoneCultivateStoryRecordFieldInfo)(record));
							ZoneCultivateStoryRecordSetFieldInfoReq zoneCultivateStoryRecordSetFieldInfoReq2 = zoneCultivateStoryRecordSetFieldInfoReq;
							eTTask = ((ETTask<NetworkResult<ZoneCultivateStoryRecordSetFieldInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateStoryRecordSetFieldInfoResp>(((uint)51388515), (IMsg)(zoneCultivateStoryRecordSetFieldInfoReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateStoryRecordSetFieldInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0058;
						}
						case 3:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateStoryRecordSetFieldInfoResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneCultivateStoryRecordSetFieldInfoResp>*)((nint)(&networkResult)))->IsSuccess)
							{
								num2 = 1;
								continue;
							}
							num2 = 0;
							break;
						case 0:
							eTTask = (ETTask<NetworkResult<ZoneCultivateStoryRecordSetFieldInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0058;
						case 1:
							{
								IEnumerator<IntKV> enumerator = ((ZoneCultivateStoryRecordFieldInfo)(record)).FieldList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0265:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 0:
												if (!enumerator.MoveNext())
												{
													goto end_IL_01a2;
												}
												num2 = 1;
												continue;
											}
											IntKV current = enumerator.Current;
											GlobalStoryFieldType globalStoryFieldType = (GlobalStoryFieldType)((IntKV)(current)).Key;
											((StoryVariableComponent)(self)).StoryVariables[globalStoryFieldType].Value = ((IntKV)(current)).Value;
											((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_GlobalValueChange
											{
												Key = globalStoryFieldType,
												Value = ((IntKV)(current)).Value
											}));
											Log.Info((string)(ZString.Format((string)("[Story][Variable]Get Resp. VariableName:{0} changed to {1}"), (GlobalStoryFieldType)((int)globalStoryFieldType), (((IntKV)(current)).Value))));
											goto IL_0265;
											continue;
											end_IL_01a2:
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
								num2 = 1;
								break;
							}
							IL_0058:
							num2 = 3;
							continue;
						}
						break;
					}
					switch (num2)
					{
					default:
						flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						break;
					case 0:
						Log.Error((string)(ZString.Format((string)("[Story][Variable]Get Resp fail. error code:{1}"), (((NetworkResult<ZoneCultivateStoryRecordSetFieldInfoResp>*)((nint)(&networkResult)))->ErrorCode))));
						flag = (byte)(0) != 0;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[AsyncStateMachine(typeof(<InitVariableFromServer>d__0))]
		public unsafe static ETTask<bool> InitVariableFromServer(this StoryVariableComponent self)
		{
			<InitVariableFromServer>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryVariableComponentSystem.<InitVariableFromServer>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void UpdateVariableCall(this StoryVariableComponent self, Evt_StoryVariable evt)
		{
			((ETTask<bool>)(((StoryVariableComponent)(self)).UpdateVariable((GlobalStoryFieldType)((int)evt.Name), (evt.Value)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<UpdateVariable>d__2))]
		public unsafe static ETTask<bool> UpdateVariable(this StoryVariableComponent self, GlobalStoryFieldType variableName, int value)
		{
			<UpdateVariable>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.variableName = variableName;
			obj.value = value;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryVariableComponentSystem.<UpdateVariable>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<UpdateVariable>d__3))]
		private unsafe static ETTask<bool> UpdateVariable(this StoryVariableComponent self, ZoneCultivateStoryRecordFieldInfo record)
		{
			<UpdateVariable>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.record = record;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryVariableComponentSystem.<UpdateVariable>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void SyncFromServer(this StoryVariableComponent self, ZoneCultivateStoryRecordFieldInfo fieldInfo)
		{
			object obj;
			if (fieldInfo == null)
			{
				obj = null;
				goto IL_006a;
			}
			int num = 0;
			goto IL_0009;
			IL_0009:
			RepeatedField<IntKV> repeatedField = default;
			object obj2 = default;
			GlobalStoryFieldType globalStoryFieldType = default;
			IntKV current = default;
			StoryVariable value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					repeatedField = (RepeatedField<IntKV>)obj2;
					if (repeatedField == null)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					if (((RepeatedField<IntKV>)(repeatedField)).Count == 0)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
					using IEnumerator<IntKV> enumerator = repeatedField.GetEnumerator();
					while (true)
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								globalStoryFieldType = (GlobalStoryFieldType)((IntKV)(current)).Key;
								num = (((StoryVariableComponent)(self)).StoryVariables.TryGetValue(globalStoryFieldType, out value) ? 3 : 6);
								continue;
							case 4:
								Log.Warning((string)(ZString.Format((string)("[Story][Variable]收到未定义的黑板字段 Key:{0}，已忽略"), (((IntKV)(current)).Key))));
								break;
							case 3:
								if (value.Value != ((IntKV)(current)).Value)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								value.Value = ((IntKV)(current)).Value;
								((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_GlobalValueChange
								{
									Key = globalStoryFieldType,
									Value = ((IntKV)(current)).Value
								}));
								Log.Info((string)(ZString.Format((string)("[Story][Variable]Notify. VariableName:{0} changed to {1}"), (GlobalStoryFieldType)((int)globalStoryFieldType), (((IntKV)(current)).Value))));
								break;
							case 6:
								Log.Warning((string)(ZString.Format((string)("[Story][Variable]本地未初始化变量 Name:{0}，已忽略"), (GlobalStoryFieldType)((int)globalStoryFieldType))));
								break;
							default:
								current = enumerator.Current;
								num = (Enum.IsDefined(typeof(GlobalStoryFieldType), ((IntKV)(current)).Key) ? 0 : 4);
								continue;
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 5;
								continue;
							}
							break;
						}
					}
				}
				}
				break;
			}
			obj = ((ZoneCultivateStoryRecordFieldInfo)(fieldInfo)).FieldList;
			goto IL_006a;
			IL_006a:
			obj2 = obj;
			num = 2;
			goto IL_0009;
		}

		public static void ResetLocalVariable(this StoryVariableComponent self)
		{
			switch (0)
			{
			default:
			{
				EventDispatcherComponent eventDispatcherComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
				Dictionary<GlobalStoryFieldType, StoryVariable>.Enumerator enumerator = ((StoryVariableComponent)(self)).StoryVariables.GetEnumerator();
				try
				{
					KeyValuePair<GlobalStoryFieldType, StoryVariable> current = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (current.Value.VariableType == (VGame.Battle.Model.EVariableType)ExprUtility.Xor((-2097817526), (-2097817525)))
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
								return;
							case 2:
								current.Value.Value = ((StoryVariableComponent)(self)).GetConfigDefaultValue((GlobalStoryFieldType)((int)current.Key));
								((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_GlobalValueChange
								{
									Key = current.Key,
									Value = current.Value.Value
								}));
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

		public static int GetConfigDefaultValue(this StoryVariableComponent self, GlobalStoryFieldType variableName)
		{
			switch (0)
			{
			default:
			{
				List<cfg.story.GlobalStoryField>.Enumerator enumerator = ((TbGlobalStoryField)(((Tables)(CfgManager.tables)).TbGlobalStoryField)).DataList.GetEnumerator();
				try
				{
					cfg.story.GlobalStoryField current = default;
					while (true)
					{
						IL_0088:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0046;
								}
								num = 1;
								continue;
							case 0:
								return ((cfg.story.GlobalStoryField)(current)).DefaultValue;
							}
							current = enumerator.Current;
							if (((cfg.story.GlobalStoryField)(current)).GlobalStoryVarName == variableName)
							{
								num = 0;
								continue;
							}
							goto IL_0088;
							continue;
							end_IL_0046:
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
					Log.Error((string)(ZString.Format((string)("未找到变量名{0}"), (GlobalStoryFieldType)((int)variableName))));
					return 0;
				}
			}
			}
		}

		public static int GetVariableValue(this StoryVariableComponent self, GlobalStoryFieldType variableName)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = (((StoryVariableComponent)(self)).StoryVariables.ContainsKey(variableName) ? 1 : 2);
					break;
				case 1:
					return ((StoryVariableComponent)(self)).StoryVariables[variableName].Value;
				case 2:
					Log.Error((string)(ZString.Format((string)("未找到变量名{0}"), (GlobalStoryFieldType)((int)variableName))));
					return ExprUtility.Multiply((-1691519837), (0));
				}
			}
		}
	}
}
