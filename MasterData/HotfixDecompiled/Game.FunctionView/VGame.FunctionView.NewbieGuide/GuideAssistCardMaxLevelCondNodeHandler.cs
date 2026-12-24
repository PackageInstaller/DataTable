namespace VGame.FunctionView.NewbieGuide
{
	public class GuideAssistCardMaxLevelCondNodeHandler : AGuideBoolCondNodeHandler<GuideAssistCardMaxLevelCondNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EvaluateAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideAssistCardMaxLevelCondNode node;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 8 : 7);
					object obj2 = default;
					object obj5 = default;
					object obj4 = default;
					Graph graph2 = default;
					object obj6 = default;
					bool flag = default;
					ETTask<bool> eTTask = default;
					FlowOutput flowOutput2 = default;
					FlowOutput flowOutput3 = default;
					while (true)
					{
						object obj;
						string text;
						FlowOutput flowOutput5;
						object obj3;
						switch (num2)
						{
						case 1:
							obj = obj2;
							text = "false";
							goto IL_0335;
						case 13:
						{
							object obj7 = obj5;
							object obj8 = obj4;
							GuideAssistCardMaxLevelCondNode guideAssistCardMaxLevelCondNode = node;
							TraceRt.ViewEnter((184196835));
							string text2 = ((Node)(guideAssistCardMaxLevelCondNode)).name;
							TraceRt.ViewExit();
							Log.LogInfo((string)(ZString.Format((string)(obj7), (string)(obj8), (string)(text2), (string)(node.GetType().Name))));
							Graph graph3 = ((Node)(node)).graph;
							if (graph3 == null)
							{
								graph2 = graph3;
								num2 = 15;
							}
							else
							{
								graph2 = graph3;
								num2 = 11;
							}
							continue;
						}
						case 15:
							break;
						case 9:
							flowOutput5 = node.FalseOutput;
							goto IL_02fd;
						case 3:
							flowOutput5 = node.TrueOutput;
							goto IL_02fd;
						case 12:
							obj = obj2;
							text = "true";
							goto IL_0335;
						case 5:
							num2 = ((obj6 != null) ? 10 : 6);
							continue;
						case 0:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							num2 = ((!flag) ? 9 : 3);
							continue;
						case 11:
						{
							Graph graph = graph2;
							int num3 = 0;
							TraceRt.ViewEnter((364690267));
							((Graph)(graph)).Stop((((byte)num3)) != 0);
							TraceRt.ViewExit();
							break;
						}
						case 14:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							if (!flag)
							{
								obj2 = "[新手引导] 条件节点分支({0})引脚未连接，视为执行失败停止图(success=false) 节点:{1}({2})";
								num2 = 1;
							}
							else
							{
								obj2 = "[新手引导] 条件节点分支({0})引脚未连接，视为执行失败停止图(success=false) 节点:{1}({2})";
								num2 = 12;
							}
							continue;
						case 4:
						{
							FlowOutput flowOutput4 = flowOutput2;
							TraceRt.ViewEnter((10912327));
							obj3 = ((Port)(flowOutput4)).GetFirstOutputConnection();
							TraceRt.ViewExit();
							goto IL_030b;
						}
						case 2:
							flowOutput2 = flowOutput3;
							if (flowOutput2 == null)
							{
								obj3 = null;
								goto IL_030b;
							}
							num2 = 4;
							continue;
						case 7:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015b;
						default:
							eTTask = ((ETTask<bool>)(GuideAssistCardMaxLevelCondNodeHandler.HasEquippableMaxLevelCardAsync((GuideAssistCardMaxLevelCondNode)(node)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_015b;
						case 10:
							{
								FlowOutput flowOutput = flowOutput2;
								Flow flow = this.flow;
								TraceRt.ViewEnter((518829281));
								((FlowOutput)(flowOutput)).Call((flow));
								TraceRt.ViewExit();
								break;
							}
							IL_015b:
							num2 = 0;
							continue;
							IL_0335:
							obj4 = text;
							obj5 = obj;
							num2 = 13;
							continue;
							IL_030b:
							obj6 = obj3;
							num2 = 5;
							continue;
							IL_02fd:
							flowOutput3 = flowOutput5;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HasEquippableMaxLevelCardAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GuideAssistCardMaxLevelCondNode node;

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
					int num2 = ((num != 0) ? 7 : 1);
					NetworkResult<ZoneAssistCardInfoResp> networkResult = default;
					ETTask<NetworkResult<ZoneAssistCardInfoResp>> eTTask = default;
					Scene scene2 = default;
					ZoneAssistCardInfoResp zoneAssistCardInfoResp = default;
					NetworkComponent networkComponent = default;
					object obj = default;
					object obj5 = default;
					ZoneAssistCardInfo zoneAssistCardInfo = default;
					object obj3 = default;
					ZoneAssistCardCardInfo current = default;
					while (true)
					{
						object obj2;
						object obj6;
						object obj4;
						switch (num2)
						{
						case 0:
							networkResult = ((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 11 : 5);
							continue;
						case 16:
							obj2 = ((Entity)(scene2)).GetComponent<NetworkComponent>();
							goto IL_02fb;
						case 5:
						{
							ZoneAssistCardInfoResp zoneAssistCardInfoResp2 = ((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->Data;
							if (zoneAssistCardInfoResp2 == null)
							{
								zoneAssistCardInfoResp = zoneAssistCardInfoResp2;
								num2 = 8;
							}
							else
							{
								zoneAssistCardInfoResp = zoneAssistCardInfoResp2;
								num2 = 3;
							}
							continue;
						}
						case 8:
							obj6 = null;
							goto IL_0325;
						default:
						{
							Scene scene = ((Node)(node)).ClientScene();
							if (scene == null)
							{
								scene2 = scene;
								num2 = 17;
							}
							else
							{
								scene2 = scene;
								num2 = 16;
							}
							continue;
						}
						case 6:
							networkComponent = (NetworkComponent)obj;
							num2 = ((networkComponent != null) ? 10 : 15);
							continue;
						case 3:
							obj6 = ((ZoneAssistCardInfoResp)(zoneAssistCardInfoResp)).Info;
							goto IL_0325;
						case 15:
							Log.Error((string)("[新手引导] GuideAssistCardMaxLevelCondNodeHandler: NetworkComponent 不存在"));
							flag = (byte)(0) != 0;
							break;
						case 2:
							num2 = ((obj5 == null) ? 9 : 14);
							continue;
						case 10:
						{
							ZoneAssistCardInfoReq zoneAssistCardInfoReq = new ZoneAssistCardInfoReq();
							eTTask = ((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneAssistCardInfoResp>(((uint)(51429377)), (IMsg)(zoneAssistCardInfoReq), (((byte)(0))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_0234;
						}
						case 17:
							obj2 = null;
							goto IL_02fb;
						case 1:
							eTTask = (ETTask<NetworkResult<ZoneAssistCardInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0234;
						case 4:
							obj4 = ((ZoneAssistCardInfo)(zoneAssistCardInfo)).CardList;
							goto IL_0333;
						case 11:
							Log.Error((string)(ZString.Format((string)("[新手引导] GuideAssistCardMaxLevelCondNodeHandler: 请求协议卡背包失败 ErrorCode={0}"), (((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->ErrorCode))));
							flag = (byte)(0) != 0;
							break;
						case 9:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 12:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneAssistCardInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
							zoneAssistCardInfo = (ZoneAssistCardInfo)obj3;
							if (zoneAssistCardInfo != null)
							{
								num2 = 4;
								continue;
							}
							obj4 = null;
							goto IL_0333;
						case 14:
							{
								int num3 = ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).AssistCardEquipLevel;
								IEnumerator<ZoneAssistCardCardInfo> enumerator = ((ZoneAssistCardInfo)(zoneAssistCardInfo)).CardList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_03be:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 4:
												if (((ZoneAssistCardInfo)(zoneAssistCardInfo)).EquipAssistId != null)
												{
													num2 = 2;
													continue;
												}
												goto IL_0424;
											case 3:
												flag = (byte)(1) != 0;
												goto end_IL_0032;
											case 1:
												if (!enumerator.MoveNext())
												{
													goto end_IL_037d;
												}
												num2 = 0;
												continue;
											default:
												current = enumerator.Current;
												if (((ZoneAssistCardCardInfo)(current)).Level >= num3)
												{
													num2 = 4;
													continue;
												}
												break;
											case 2:
												{
													if (((RepeatedField<int>)(((ZoneAssistCardInfo)(zoneAssistCardInfo)).EquipAssistId)).Contains((((ZoneAssistCardCardInfo)(current)).Id)))
													{
														break;
													}
													goto IL_0424;
												}
												IL_0424:
												num2 = 3;
												continue;
											}
											goto IL_03be;
											continue;
											end_IL_037d:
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
								flag = 0 switch
								{
									_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
								};
								break;
							}
							IL_02fb:
							obj = obj2;
							num2 = 6;
							continue;
							IL_0333:
							obj5 = obj4;
							num2 = 2;
							continue;
							IL_0234:
							num2 = 0;
							continue;
							IL_0325:
							obj3 = obj6;
							num2 = 13;
							continue;
							end_IL_0032:
							break;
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
				<>1__state = -2;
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

		protected override void Exec(Flow flow, GuideAssistCardMaxLevelCondNode node)
		{
			((ETTask)(((GuideAssistCardMaxLevelCondNodeHandler)(this)).EvaluateAsync((flow), (GuideAssistCardMaxLevelCondNode)(node)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<EvaluateAsync>d__1))]
		private unsafe ETTask EvaluateAsync(Flow flow, GuideAssistCardMaxLevelCondNode node)
		{
			<EvaluateAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideAssistCardMaxLevelCondNodeHandler.<EvaluateAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HasEquippableMaxLevelCardAsync>d__2))]
		private unsafe static ETTask<bool> HasEquippableMaxLevelCardAsync(GuideAssistCardMaxLevelCondNode node)
		{
			<HasEquippableMaxLevelCardAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideAssistCardMaxLevelCondNodeHandler.<HasEquippableMaxLevelCardAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
