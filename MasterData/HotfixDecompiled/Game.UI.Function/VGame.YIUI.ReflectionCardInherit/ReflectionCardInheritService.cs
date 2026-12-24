namespace VGame.YIUI.ReflectionCardInherit
{
	public static class ReflectionCardInheritService
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static NetworkErrorHandle <>9__9_0;

			public static NetworkReceiveErrorHandle <>9__9_1;

			internal void <UnlockBagAsync>b__9_0(NET_ERROR_TYPE _)
			{
			}

			internal void <UnlockBagAsync>b__9_1(string _, int __)
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadBagsAsync>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<List<ReflectionBagData>> <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				List<ReflectionBagData> list;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num != 0) ? 7 : 2);
							List<ReflectionBagData> list2 = default;
							ETTask<List<ReflectionBagData>> eTTask = default;
							int num6 = default;
							object obj3 = default;
							NetworkComponent networkComponent = default;
							object obj5 = default;
							Scene scene = default;
							object obj = default;
							int num3 = default;
							int num4 = default;
							while (true)
							{
								object obj4;
								object obj2;
								int num5;
								int num7;
								switch (num2)
								{
								case 5:
								{
									list2 = ((ETTask<List<ReflectionBagData>>)(eTTask)).GetResult();
									bool flag = list2 != null;
									if (list2 == null)
									{
										num6 = (flag ? 1 : 0);
										obj3 = "[CultivationInherit][Network] 背包信息请求结束 Success={0} BagCount={1}";
										num2 = 1;
									}
									else
									{
										num6 = (flag ? 1 : 0);
										obj3 = "[CultivationInherit][Network] 背包信息请求结束 Success={0} BagCount={1}";
										num2 = 9;
									}
									continue;
								}
								case 6:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<List<ReflectionBagData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 2:
									eTTask = (ETTask<List<ReflectionBagData>>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_01ca;
								case 11:
									networkComponent = (NetworkComponent)obj5;
									num2 = ((networkComponent == null) ? 0 : 8);
									continue;
								case 8:
									eTTask = ((ETTask<List<ReflectionBagData>>)(ReflectionCardInheritService.RequestBagsAsync((NetworkComponent)(networkComponent)))).GetAwaiter();
									if (!((ETTask<List<ReflectionBagData>>)(eTTask)).IsCompleted)
									{
										num2 = 6;
										continue;
									}
									goto IL_01ca;
								default:
								{
									Log.Info((string)("[CultivationInherit][Network] 开始请求背包信息 Command=ZoneCsChessBagInfo"));
									Scene scene2 = SceneUtil.FirstClientScene();
									if (scene2 == null)
									{
										scene = scene2;
										num2 = 3;
									}
									else
									{
										scene = scene2;
										num2 = 10;
									}
									continue;
								}
								case 10:
									obj4 = ((Entity)(scene)).GetComponent<NetworkComponent>();
									goto IL_0218;
								case 0:
									Log.Error((string)("[CultivationInherit][Network] 请求背包信息失败 NetworkComponent为空"));
									list = null;
									break;
								case 1:
									obj2 = obj3;
									num5 = num6;
									num7 = 0;
									goto IL_0246;
								case 3:
									obj4 = null;
									goto IL_0218;
								case 9:
									obj2 = obj3;
									num5 = num6;
									num7 = list2.Count;
									goto IL_0246;
								case 4:
									{
										Log.Info((string)(ZString.Format((string)(obj), (((byte)num3)) != 0, (num4))));
										list = list2;
										break;
									}
									IL_0246:
									num4 = num7;
									num3 = num5;
									obj = obj2;
									num2 = 4;
									continue;
									IL_0218:
									obj5 = obj4;
									num2 = 11;
									continue;
									IL_01ca:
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
							default:
							{
								Exception ex2 = ex;
								Log.Error((string)(ZString.Format((string)("[CultivationInherit][Network] 请求背包信息异常 Command=ZoneCsChessBagInfo Exception={0}"), (Exception)(ex2))));
								list = null;
								break;
							}
							}
						}
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<List<ReflectionBagData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<List<ReflectionBagData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((List<ReflectionBagData>)(list));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<List<ReflectionBagData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ReloadBagAsync>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ReflectionBagData> <>t__builder;

			public int bagID;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionBagData reflectionBagData;
				try
				{
					int num2 = ((num != 0) ? 2 : 5);
					ETTask<List<ReflectionBagData>> eTTask = default;
					object obj3 = default;
					int num9 = default;
					int num10 = default;
					ReflectionBagData reflectionBagData2 = default;
					object obj = default;
					int num3 = default;
					int num4 = default;
					int num5 = default;
					while (true)
					{
						object obj2;
						int num8;
						int num7;
						int num6;
						switch (num2)
						{
						case 5:
							eTTask = (ETTask<List<ReflectionBagData>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0058;
						case 0:
							obj2 = obj3;
							num8 = num9;
							num7 = num10;
							num6 = reflectionBagData2.State;
							goto IL_01a5;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ReflectionBagData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
						{
							reflectionBagData2 = ReflectionCardInheritService.FindBag((List<ReflectionBagData>)(((ETTask<List<ReflectionBagData>>)(eTTask)).GetResult()), (bagID));
							int num11 = bagID;
							bool flag = reflectionBagData2 != null;
							if (reflectionBagData2 == null)
							{
								num10 = (flag ? 1 : 0);
								num9 = num11;
								obj3 = "[CultivationInherit][Network] 补查解锁背包结束 BagID={0} Success={1} State={2}";
								num2 = 3;
							}
							else
							{
								num10 = (flag ? 1 : 0);
								num9 = num11;
								obj3 = "[CultivationInherit][Network] 补查解锁背包结束 BagID={0} Success={1} State={2}";
								num2 = 0;
							}
							continue;
						}
						case 3:
							obj2 = obj3;
							num8 = num9;
							num7 = num10;
							num6 = -1;
							goto IL_01a5;
						default:
							Log.Info((string)(ZString.Format((string)("[CultivationInherit][Network] 开始补查解锁背包 BagID={0}"), (bagID))));
							eTTask = ((ETTask<List<ReflectionBagData>>)(ReflectionCardInheritService.LoadBagsAsync())).GetAwaiter();
							if (!((ETTask<List<ReflectionBagData>>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0058;
						case 6:
							{
								Log.Info((string)(ZString.Format((string)(obj), (num3), (((byte)num4)) != 0, (num5))));
								reflectionBagData = reflectionBagData2;
								break;
							}
							IL_01a5:
							num5 = num6;
							num4 = num7;
							num3 = num8;
							obj = obj2;
							num2 = 6;
							continue;
							IL_0058:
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
					((ETAsyncTaskMethodBuilder<ReflectionBagData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<ReflectionBagData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ReflectionBagData)(reflectionBagData));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ReflectionBagData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestBagsAsync>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<List<ReflectionBagData>> <>t__builder;

			public NetworkComponent network;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				List<ReflectionBagData> list;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					NetworkResult<ZoneChessBagInfoResp> networkResult = default;
					ETTask<NetworkResult<ZoneChessBagInfoResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							Log.Error((string)(ZString.Format((string)("[CultivationInherit][Network] 背包信息回包无效 IsCompleteSuccess={0}"), ((((NetworkResult<ZoneChessBagInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? ((byte)1) : ((byte)0))) != 0)));
							list = null;
							break;
						default:
							eTTask = ((ETTask<NetworkResult<ZoneChessBagInfoResp>>)(((NetworkComponent)(network)).SendAsync<ZoneChessBagInfoResp>(((uint)(51425281)), (IMsg)(new ZoneChessBagInfoReq()), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneChessBagInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0175;
						case 0:
							eTTask = (ETTask<NetworkResult<ZoneChessBagInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0175;
						case 4:
							if (((ZoneChessBagInfoResp)(((NetworkResult<ZoneChessBagInfoResp>*)((nint)(&networkResult)))->Data)).Info != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_00e5;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<List<ReflectionBagData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							networkResult = ((ETTask<NetworkResult<ZoneChessBagInfoResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneChessBagInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 5;
								continue;
							}
							goto IL_00e5;
						case 5:
							if (((NetworkResult<ZoneChessBagInfoResp>*)((nint)(&networkResult)))->Data != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_00e5;
						case 3:
							{
								list = ServerDataConverter.GetReflectionBagDataList((RepeatedField<ZoneChessBagBagInfo>)(((ZoneChessBagInfo)(((ZoneChessBagInfoResp)(((NetworkResult<ZoneChessBagInfoResp>*)((nint)(&networkResult)))->Data)).Info)).BagList), (5));
								break;
							}
							IL_00e5:
							num2 = 6;
							continue;
							IL_0175:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<List<ReflectionBagData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<List<ReflectionBagData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((List<ReflectionBagData>)(list));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<List<ReflectionBagData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SubmitAsync>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationInheritSourceData source;

			public bool giveUp;

			public List<CultivateInheritResultData> results;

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
					int num2 = 3;
					ETTask<bool> eTTask = default;
					ScenarioComponent scenarioComponent = default;
					int num10 = default;
					object obj4 = default;
					Scene scene = default;
					CultivationComponent cultivationComponent2 = default;
					ScenarioComponent scenarioComponent4 = default;
					int num15 = default;
					ScenarioComponent scenarioComponent3 = default;
					bool flag5 = default;
					CultivationNetworkComponent cultivationNetworkComponent = default;
					object obj2 = default;
					object obj7 = default;
					int num17 = default;
					int num16 = default;
					bool flag2 = default;
					object obj3 = default;
					int num9 = default;
					int num8 = default;
					int num7 = default;
					List<CultivateInheritResultData> list2 = default;
					List<CultivateInheritResultData> list4 = default;
					object obj5 = default;
					int num11 = default;
					int num12 = default;
					int num13 = default;
					object obj = default;
					int num3 = default;
					int num4 = default;
					int num5 = default;
					int num6 = default;
					Exception ex2 = default;
					List<CultivateInheritResultData> list5 = default;
					int num31 = default;
					int num29 = default;
					object obj13 = default;
					object obj11 = default;
					int num25 = default;
					int num26 = default;
					int num27 = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if (source != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0061;
						case 0:
							if (!giveUp)
							{
								num2 = 4;
								continue;
							}
							break;
						case 4:
							if (results != null)
							{
								break;
							}
							goto IL_0061;
						case 1:
							Log.Error((string)(ZString.Format((string)("[CultivationInherit][Network] 提交参数无效 SourceNull={0} GiveUp={1} ResultsNull={2}"), (((source == null) ? ((byte)1) : ((byte)0))) != 0, ((giveUp ? ((byte)1) : ((byte)0))) != 0, (((results == null) ? ((byte)1) : ((byte)0))) != 0)));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto end_IL_002b;
						default:
							{
								if ((uint)num > (uint)2)
								{
									num2 = 2;
									continue;
								}
								break;
							}
							IL_0061:
							num2 = 1;
							continue;
						}
						try
						{
							num2 = num switch
							{
								0 => 10, 
								1 => 16, 
								2 => 14, 
								_ => 1, 
							};
							while (true)
							{
								object obj8;
								object obj9;
								int num18;
								int num19;
								int num20;
								object obj10;
								int num21;
								int num22;
								int num23;
								int num24;
								ScenarioComponent scenarioComponent2;
								int num14;
								object obj6;
								switch (num2)
								{
								case 20:
									eTTask = ((ETTask<bool>)(((ScenarioComponent)(scenarioComponent)).RequestCultivateCommissionConfirm((num10), (List<CultivateInheritResultData>)(obj4)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask)).IsCompleted)
									{
										num2 = 22;
										continue;
									}
									goto IL_033a;
								case 14:
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_052e;
								case 8:
								{
									CultivationComponent cultivationComponent = ((Entity)(scene)).CultivationComp();
									if (cultivationComponent == null)
									{
										cultivationComponent2 = cultivationComponent;
										num2 = 27;
									}
									else
									{
										cultivationComponent2 = cultivationComponent;
										num2 = 26;
									}
									continue;
								}
								case 11:
									Log.Error((string)(ZString.Format((string)("[CultivationInherit][Network] 委托提交失败 Scenario为空 CommissionScriptID={0}"), (source.CommissionScriptID))));
									flag = (byte)(0) != 0;
									break;
								case 24:
									Log.Error((string)("[CultivationInherit][Network] 普通提交失败 CultivationNetwork为空"));
									flag = (byte)(0) != 0;
									break;
								case 23:
								{
									ScenarioComponent scenarioComponent5 = scenarioComponent4;
									int commissionScriptID3 = source.CommissionScriptID;
									if (!giveUp)
									{
										num15 = commissionScriptID3;
										scenarioComponent3 = scenarioComponent5;
										num2 = 9;
									}
									else
									{
										num15 = commissionScriptID3;
										scenarioComponent3 = scenarioComponent5;
										num2 = 21;
									}
									continue;
								}
								case 32:
									flag5 = ((ETTask<bool>)(eTTask)).GetResult();
									goto IL_058e;
								case 19:
									eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(cultivationNetworkComponent)).RequestCultivateSaveChessCard((List<CultivateInheritResultData>)(results), (ECultivateGiveUpSaveChessType)(0)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask)).IsCompleted)
									{
										num2 = 30;
										continue;
									}
									goto IL_052e;
								case 18:
									flag5 = ((ETTask<bool>)(eTTask)).GetResult();
									goto IL_058e;
								case 33:
									cultivationNetworkComponent = (CultivationNetworkComponent)obj2;
									num2 = ((cultivationNetworkComponent != null) ? 13 : 24);
									continue;
								case 22:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 15:
									num2 = ((source.CommissionScriptID > 0) ? 2 : 8);
									continue;
								case 26:
									obj8 = ((CultivationComponent)(cultivationComponent2)).NetworkComp();
									goto IL_075e;
								case 0:
									obj9 = obj7;
									num18 = num17;
									num19 = num16;
									num20 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_06fc;
								case 7:
									eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(cultivationNetworkComponent)).RequestCultivateSaveChessCard((List<CultivateInheritResultData>)(null), (ECultivateGiveUpSaveChessType)(2)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask)).IsCompleted)
									{
										num2 = 29;
										continue;
									}
									goto IL_06ac;
								case 6:
									flag2 = ((ETTask<bool>)(eTTask)).GetResult();
									goto IL_06a0;
								case 31:
									obj10 = obj3;
									num21 = num9;
									num22 = num8;
									num23 = num7;
									num24 = 0;
									goto IL_0798;
								case 2:
									scenarioComponent4 = ((Entity)(scene)).ScenarioComp();
									num2 = ((scenarioComponent4 != null) ? 23 : 11);
									continue;
								case 3:
									Log.Error((string)("[CultivationInherit][Network] 提交失败 ClientScene为空"));
									flag = (byte)(0) != 0;
									break;
								case 30:
									num = (<>1__state = 2);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 25:
									obj10 = obj3;
									num21 = num9;
									num22 = num8;
									num23 = num7;
									num24 = list2.Count;
									goto IL_0798;
								case 10:
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_033a;
								case 21:
									scenarioComponent2 = scenarioComponent3;
									num14 = num15;
									obj6 = null;
									goto IL_0730;
								case 12:
									obj9 = obj7;
									num18 = num17;
									num19 = num16;
									num20 = list4.Count;
									goto IL_06fc;
								case 27:
									obj8 = null;
									goto IL_075e;
								default:
								{
									bool flag6 = giveUp;
									int commissionScriptID2 = source.CommissionScriptID;
									List<CultivateInheritResultData> list3 = results;
									if (list3 == null)
									{
										list4 = list3;
										num16 = commissionScriptID2;
										num17 = (flag6 ? 1 : 0);
										obj7 = "[CultivationInherit][Network] 开始提交 GiveUp={0} CommissionScriptID={1} ResultBagCount={2}";
										num2 = 0;
									}
									else
									{
										list4 = list3;
										num16 = commissionScriptID2;
										num17 = (flag6 ? 1 : 0);
										obj7 = "[CultivationInherit][Network] 开始提交 GiveUp={0} CommissionScriptID={1} ResultBagCount={2}";
										num2 = 12;
									}
									continue;
								}
								case 9:
									scenarioComponent2 = scenarioComponent3;
									num14 = num15;
									obj6 = results;
									goto IL_0730;
								case 28:
									Log.Info((string)(ZString.Format((string)(obj5), (((byte)num11)) != 0, (num12), (num13))));
									scene = SceneUtil.FirstClientScene();
									num2 = ((scene == null) ? 3 : 15);
									continue;
								case 16:
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_06ac;
								case 17:
									flag2 = flag5;
									((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
									{
										Key = "GuideCompleteKey_InheritCardCompleted"
									}));
									goto IL_06a0;
								case 5:
								{
									bool flag3 = flag2;
									bool flag4 = giveUp;
									int commissionScriptID = source.CommissionScriptID;
									List<CultivateInheritResultData> list = results;
									if (list == null)
									{
										list2 = list;
										num7 = commissionScriptID;
										num8 = (flag4 ? 1 : 0);
										num9 = (flag3 ? 1 : 0);
										obj3 = "[CultivationInherit][Network] 提交结束 Success={0} GiveUp={1} CommissionScriptID={2} ResultBagCount={3}";
										num2 = 31;
									}
									else
									{
										list2 = list;
										num7 = commissionScriptID;
										num8 = (flag4 ? 1 : 0);
										num9 = (flag3 ? 1 : 0);
										obj3 = "[CultivationInherit][Network] 提交结束 Success={0} GiveUp={1} CommissionScriptID={2} ResultBagCount={3}";
										num2 = 25;
									}
									continue;
								}
								case 29:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 13:
									num2 = (giveUp ? 7 : 19);
									continue;
								case 4:
									{
										Log.Info((string)(ZString.Format((string)(obj), (((byte)num3)) != 0, (((byte)num4)) != 0, (num5), (num6))));
										flag = flag2;
										break;
									}
									IL_033a:
									num2 = 6;
									continue;
									IL_058e:
									num2 = 17;
									continue;
									IL_0730:
									obj4 = obj6;
									num10 = num14;
									scenarioComponent = scenarioComponent2;
									num2 = 20;
									continue;
									IL_0798:
									num6 = num24;
									num5 = num23;
									num4 = num22;
									num3 = num21;
									obj = obj10;
									num2 = 4;
									continue;
									IL_06a0:
									num2 = 5;
									continue;
									IL_052e:
									num2 = 18;
									continue;
									IL_06ac:
									num2 = 32;
									continue;
									IL_06fc:
									num13 = num20;
									num12 = num19;
									num11 = num18;
									obj5 = obj9;
									num2 = 28;
									continue;
									IL_075e:
									obj2 = obj8;
									num2 = 33;
									continue;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							num2 = 1;
							while (true)
							{
								object obj12;
								int num28;
								int num30;
								int num32;
								switch (num2)
								{
								default:
								{
									ex2 = ex;
									bool flag7 = giveUp;
									int commissionScriptID4 = source.CommissionScriptID;
									List<CultivateInheritResultData> list6 = results;
									if (list6 == null)
									{
										list5 = list6;
										num31 = commissionScriptID4;
										num29 = (flag7 ? 1 : 0);
										obj13 = "[CultivationInherit][Network] 提交异常 GiveUp={0} CommissionScriptID={1} ResultBagCount={2} Exception={3}";
										num2 = 3;
									}
									else
									{
										list5 = list6;
										num31 = commissionScriptID4;
										num29 = (flag7 ? 1 : 0);
										obj13 = "[CultivationInherit][Network] 提交异常 GiveUp={0} CommissionScriptID={1} ResultBagCount={2} Exception={3}";
										num2 = 2;
									}
									continue;
								}
								case 2:
									obj12 = obj13;
									num28 = num29;
									num30 = num31;
									num32 = list5.Count;
									goto IL_086f;
								case 3:
									obj12 = obj13;
									num28 = num29;
									num30 = num31;
									num32 = 0;
									goto IL_086f;
								case 0:
									{
										Log.Error((string)(ZString.Format((string)(obj11), (((byte)num25)) != 0, (num26), (num27), (Exception)(ex2))));
										flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										break;
									}
									IL_086f:
									num27 = num32;
									num26 = num30;
									num25 = num28;
									obj11 = obj12;
									num2 = 0;
									continue;
								}
								break;
							}
						}
						break;
						continue;
						end_IL_002b:
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <UnlockBagAsync>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ReflectionInheritUnlockResult> <>t__builder;

			public int bagID;

			private ReflectionInheritUnlockResult <result>5__2;

			private NetworkComponent <network>5__3;

			private object <>u__1;

			private ReflectionInheritUnlockResult <>7__wrap3;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionInheritUnlockResult reflectionInheritUnlockResult;
				try
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)num > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								goto IL_003c;
							}
							break;
						case 1:
							<result>5__2 = new ReflectionInheritUnlockResult();
							break;
						}
						break;
						IL_003c:
						num2 = 1;
					}
					try
					{
						num2 = ((num == 0) ? 12 : 2);
						ETTask<List<ReflectionBagData>> eTTask = default;
						Scene scene = default;
						ref <UnlockBagAsync>d__9 reference = default;
						NetworkResult<ZoneChessBagUnlockResp> networkResult = default;
						ETTask<NetworkResult<ZoneChessBagUnlockResp>> eTTask2 = default;
						NetworkComponent networkComponent4 = default;
						int num18 = default;
						ZoneChessBagUnlockReq zoneChessBagUnlockReq6 = default;
						int num17 = default;
						double num16 = default;
						int num15 = default;
						NetworkErrorHandle networkErrorHandle4 = default;
						NetworkReceiveErrorHandle networkReceiveErrorHandle2 = default;
						ref <UnlockBagAsync>d__9 reference3 = default;
						object obj2 = default;
						NetworkComponent networkComponent2 = default;
						int num4 = default;
						ZoneChessBagUnlockReq zoneChessBagUnlockReq2 = default;
						int num6 = default;
						double num8 = default;
						int num10 = default;
						NetworkErrorHandle networkErrorHandle2 = default;
						while (true)
						{
							ref <UnlockBagAsync>d__9 reference2;
							object obj;
							NetworkComponent networkComponent3;
							int num11;
							ZoneChessBagUnlockReq zoneChessBagUnlockReq5;
							int num12;
							double num13;
							int num14;
							NetworkErrorHandle networkErrorHandle3;
							NetworkReceiveErrorHandle networkReceiveErrorHandle;
							NetworkComponent networkComponent;
							int num3;
							ZoneChessBagUnlockReq zoneChessBagUnlockReq;
							int num5;
							double num7;
							int num9;
							NetworkErrorHandle networkErrorHandle;
							switch (num2)
							{
							case 18:
								eTTask = (ETTask<List<ReflectionBagData>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0465;
							case 8:
								Log.Info((string)(ZString.Format((string)("[CultivationInherit][Network] 开始解锁背包 Command=ZoneCsChessBagUnlock BagID={0}"), (bagID))));
								scene = SceneUtil.FirstClientScene();
								if (scene == null)
								{
									reference = ref this;
									num2 = 4;
								}
								else
								{
									reference = ref this;
									num2 = 3;
								}
								continue;
							case 13:
								Log.Error((string)(ZString.Format((string)("[CultivationInherit][Network] 解锁背包回包失败 BagID={0} IsCompleteSuccess={1}"), (bagID), ((((NetworkResult<ZoneChessBagUnlockResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? ((byte)1) : ((byte)0))) != 0)));
								reflectionInheritUnlockResult = <result>5__2;
								goto end_IL_0024;
							case 6:
								networkResult = ((ETTask<NetworkResult<ZoneChessBagUnlockResp>>)(eTTask2)).GetResult();
								num2 = (((NetworkResult<ZoneChessBagUnlockResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 0 : 13);
								continue;
							case 12:
								eTTask2 = (ETTask<NetworkResult<ZoneChessBagUnlockResp>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0221;
							case 1:
								eTTask2 = ((ETTask<NetworkResult<ZoneChessBagUnlockResp>>)(((NetworkComponent)(networkComponent4)).SendAsync<ZoneChessBagUnlockResp>(((uint)num18), (IMsg)(zoneChessBagUnlockReq6), (((byte)num17)) != 0, (num16), (num15), (NetworkErrorHandle)(networkErrorHandle4), (NetworkReceiveErrorHandle)(networkReceiveErrorHandle2)))).GetAwaiter();
								if (!((ETTask<NetworkResult<ZoneChessBagUnlockResp>>)(eTTask2)).IsCompleted)
								{
									num2 = 15;
									continue;
								}
								goto IL_0221;
							case 0:
								<result>5__2.Unlocked = (byte)(1) != 0;
								<>7__wrap3 = <result>5__2;
								eTTask = ((ETTask<List<ReflectionBagData>>)(ReflectionCardInheritService.RequestBagsAsync((NetworkComponent)(<network>5__3)))).GetAwaiter();
								if (!((ETTask<List<ReflectionBagData>>)(eTTask)).IsCompleted)
								{
									num2 = 7;
									continue;
								}
								goto IL_0465;
							case 16:
								Log.Error((string)(ZString.Format((string)("[CultivationInherit][Network] 解锁背包失败 NetworkComponent为空 BagID={0}"), (bagID))));
								reflectionInheritUnlockResult = <result>5__2;
								goto end_IL_0024;
							case 3:
								reference2 = ref reference;
								obj = ((Entity)(scene)).GetComponent<NetworkComponent>();
								goto IL_048d;
							case 14:
								networkComponent3 = networkComponent4;
								num11 = num18;
								zoneChessBagUnlockReq5 = zoneChessBagUnlockReq6;
								num12 = num17;
								num13 = num16;
								num14 = num15;
								networkErrorHandle3 = networkErrorHandle4;
								networkReceiveErrorHandle = (<>c.<>9__9_1 = (string _, int __) =>
								{
								});
								goto IL_04ed;
							case 17:
								reference3.<network>5__3 = (NetworkComponent)obj2;
								num2 = ((<network>5__3 == null) ? 16 : 5);
								continue;
							default:
								num2 = ((num != (1)) ? 8 : 18);
								continue;
							case 11:
								networkComponent3 = networkComponent2;
								num11 = num4;
								zoneChessBagUnlockReq5 = zoneChessBagUnlockReq2;
								num12 = num6;
								num13 = num8;
								num14 = num10;
								networkErrorHandle3 = networkErrorHandle2;
								networkReceiveErrorHandle = <>c.<>9__9_1;
								if (networkReceiveErrorHandle == null)
								{
									networkReceiveErrorHandle2 = networkReceiveErrorHandle;
									networkErrorHandle4 = networkErrorHandle3;
									num15 = num14;
									num16 = num13;
									num17 = num12;
									zoneChessBagUnlockReq6 = zoneChessBagUnlockReq5;
									num18 = num11;
									networkComponent4 = networkComponent3;
									num2 = 14;
									continue;
								}
								goto IL_04ed;
							case 15:
								num = (<>1__state = 0);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder<ReflectionInheritUnlockResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
								return;
							case 7:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<ReflectionInheritUnlockResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 4:
								reference2 = ref reference;
								obj = null;
								goto IL_048d;
							case 5:
							{
								ZoneChessBagUnlockReq zoneChessBagUnlockReq3 = new ZoneChessBagUnlockReq();
								((ZoneChessBagUnlockReq)(zoneChessBagUnlockReq3)).BagSlot = (bagID);
								ZoneChessBagUnlockReq zoneChessBagUnlockReq4 = zoneChessBagUnlockReq3;
								networkComponent = <network>5__3;
								num3 = ExprUtility.Multiply((662195989), (-1416691590));
								zoneChessBagUnlockReq = zoneChessBagUnlockReq4;
								num5 = 0;
								num7 = -652000555;
								num9 = -1;
								networkErrorHandle = <>c.<>9__9_0;
								if (networkErrorHandle == null)
								{
									networkErrorHandle2 = networkErrorHandle;
									num10 = num9;
									num8 = num7;
									num6 = num5;
									zoneChessBagUnlockReq2 = zoneChessBagUnlockReq;
									num4 = num3;
									networkComponent2 = networkComponent;
									num2 = 10;
									continue;
								}
								goto IL_04b7;
							}
							case 10:
								networkComponent = networkComponent2;
								num3 = num4;
								zoneChessBagUnlockReq = zoneChessBagUnlockReq2;
								num5 = num6;
								num7 = num8;
								num9 = num10;
								networkErrorHandle = (<>c.<>9__9_0 = (NET_ERROR_TYPE _) =>
								{
								});
								goto IL_04b7;
							case 9:
								{
									List<ReflectionBagData> list = ((ETTask<List<ReflectionBagData>>)(eTTask)).GetResult();
									<>7__wrap3.Bag = ReflectionCardInheritService.FindBag((List<ReflectionBagData>)(list), (bagID));
									<>7__wrap3 = null;
									Log.Info((string)(ZString.Format((string)("[CultivationInherit][Network] 解锁背包结束 BagID={0} Unlocked={1} BagRefreshSuccess={2}"), (bagID), ((<result>5__2.Unlocked ? ((byte)1) : ((byte)0))) != 0, (((<result>5__2.Bag != null) ? ((byte)1) : ((byte)0))) != 0)));
									<network>5__3 = null;
									break;
								}
								IL_04b7:
								networkErrorHandle2 = networkErrorHandle;
								num10 = num9;
								num8 = num7;
								num6 = num5;
								zoneChessBagUnlockReq2 = zoneChessBagUnlockReq;
								num4 = num3;
								networkComponent2 = networkComponent;
								num2 = 11;
								continue;
								IL_0221:
								num2 = 6;
								continue;
								IL_0465:
								num2 = 9;
								continue;
								IL_04ed:
								networkReceiveErrorHandle2 = networkReceiveErrorHandle;
								networkErrorHandle4 = networkErrorHandle3;
								num15 = num14;
								num16 = num13;
								num17 = num12;
								zoneChessBagUnlockReq6 = zoneChessBagUnlockReq5;
								num18 = num11;
								networkComponent4 = networkComponent3;
								num2 = 1;
								continue;
								IL_048d:
								obj2 = obj;
								reference3 = ref reference2;
								num2 = 17;
								continue;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							Log.Error((string)(ZString.Format((string)("[CultivationInherit][Network] 解锁背包异常 BagID={0} Unlocked={1} Exception={2}"), (bagID), ((<result>5__2.Unlocked ? ((byte)1) : ((byte)0))) != 0, (Exception)(ex2))));
							break;
						}
						}
					}
					reflectionInheritUnlockResult = 0 switch
					{
						_ => <result>5__2, 
					};
					end_IL_0024:;
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					<result>5__2 = null;
					((ETAsyncTaskMethodBuilder<ReflectionInheritUnlockResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<result>5__2 = null;
				((ETAsyncTaskMethodBuilder<ReflectionInheritUnlockResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ReflectionInheritUnlockResult)(reflectionInheritUnlockResult));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ReflectionInheritUnlockResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const string CacheKeySuffix = "ReflectionInherit_MVC_Save_Data";

		private const string LegacyCacheKeySuffix = "Inherit_Save_Data";

		private static readonly Dictionary<ulong, ReflectionInheritController> ActiveControllers = new Dictionary<ulong, ReflectionInheritController>();

		public static string GetCacheKey(ulong gid)
		{
			return ZString.Concat((gid), (string)("ReflectionInherit_MVC_Save_Data"));
		}

		public static void RegisterController(ulong gid, ReflectionInheritController controller)
		{
			if (gid != 0L && controller != null)
			{
				switch (0)
				{
				}
				ActiveControllers[gid] = controller;
			}
		}

		public static void UnregisterController(ulong gid, ReflectionInheritController controller)
		{
			if (gid == 0L)
			{
				return;
			}
			ReflectionInheritController value = default;
						goto __obf_state_280_default;
			__obf_state_280_1:
				if (value == controller)
				{
					goto __obf_state_280_0;
				}
				return;
			__obf_state_280_default:
				if (ActiveControllers.TryGetValue(gid, out value))
				{
					goto __obf_state_280_1;
				}
				return;
			__obf_state_280_0:
				ActiveControllers.Remove(gid);
				return;


		}

		internal static void SaveOnApplicationPause(ulong gid)
		{
			ReflectionInheritController value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (ActiveControllers.TryGetValue(gid, out value))
					{
						break;
					}
					return;
				case 0:
					((ReflectionInheritController)(value)).SaveOnApplicationPause();
					return;
				}
				num = 0;
			}
		}

		public static void CompleteInherit(ulong gid, string reason = "外部确认继承结束")
		{
			int num = ((gid != 0L) ? 2 : 3);
			ReflectionInheritController value = default;
						goto __obf_state_281_1;
			__obf_state_281_2:
				if (ActiveControllers.TryGetValue(gid, out value))
				{
					goto __obf_state_281_0;
				}
				goto IL_0084;
			__obf_state_281_default:
				Log.Error((string)(ZString.Format((string)("[CultivationInherit][Complete] 外部收束失败 GID={0} Reason={1}"), (gid), (string)(reason))));
				return;
			__obf_state_281_0:
				ActiveControllers.Remove(gid);
				((ReflectionInheritController)(value)).MarkCompleted((string)(reason));
				goto IL_0084;
			__obf_state_281_1:
				{
					string text = ReflectionCardInheritService.GetCacheKey((gid));
					string text2 = ZString.Concat((gid), (string)("Inherit_Save_Data"));
					PlayerPrefs.DeleteKey((string)(text));
					PlayerPrefs.DeleteKey((string)(text2));
					PlayerPrefs.Save();
					Log.Info((string)(ZString.Format((string)("[CultivationInherit][Complete] 外部收束完成 GID={0} Reason={1} CacheKey={2} LegacyKey={3}"), (gid), (string)(reason), (string)(text), (string)(text2))));
					return;
				}
			IL_0084:
				goto __obf_state_281_1;


		}

		[AsyncStateMachine(typeof(<LoadBagsAsync>d__8))]
		public unsafe static ETTask<List<ReflectionBagData>> LoadBagsAsync()
		{
			<LoadBagsAsync>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<List<ReflectionBagData>>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<List<ReflectionBagData>>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<List<ReflectionBagData>>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<UnlockBagAsync>d__9))]
		public unsafe static ETTask<ReflectionInheritUnlockResult> UnlockBagAsync(int bagID)
		{
			<UnlockBagAsync>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ReflectionInheritUnlockResult>.Create();
			obj.bagID = bagID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ReflectionInheritUnlockResult>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<ReflectionInheritUnlockResult>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ReloadBagAsync>d__10))]
		public unsafe static ETTask<ReflectionBagData> ReloadBagAsync(int bagID)
		{
			<ReloadBagAsync>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ReflectionBagData>.Create();
			obj.bagID = bagID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ReflectionBagData>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<ReflectionBagData>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static ReflectionBagData FindBag(List<ReflectionBagData> bags, int bagID)
		{
			if (bags != null)
			{
				switch (0)
				{
				default:
				{
					List<ReflectionBagData>.Enumerator enumerator = bags.GetEnumerator();
					try
					{
						ReflectionBagData current = default;
						while (true)
						{
							IL_0072:
							int num = 1;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (current.BagID == bagID)
									{
										num = 2;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 3;
										continue;
									}
									break;
								case 2:
									return current;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0032;
								}
								goto IL_0072;
								continue;
								end_IL_0032:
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
					return null;
				}
				}
			}
			return null;
		}

		[AsyncStateMachine(typeof(<SubmitAsync>d__12))]
		public unsafe static ETTask<bool> SubmitAsync(CultivationInheritSourceData source, List<CultivateInheritResultData> results, bool giveUp)
		{
			<SubmitAsync>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.source = source;
			obj.results = results;
			obj.giveUp = giveUp;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestBagsAsync>d__13))]
		private unsafe static ETTask<List<ReflectionBagData>> RequestBagsAsync(NetworkComponent network)
		{
			<RequestBagsAsync>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<List<ReflectionBagData>>.Create();
			obj.network = network;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<List<ReflectionBagData>>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<List<ReflectionBagData>>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
