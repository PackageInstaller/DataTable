namespace VGame.YIUI.IncreaseStars
{
	[PanelEvent]
	public sealed class IncreaseStarsPanel : IncreaseStarsPanelBase, IYIUIOpen<int, int>, IYIUIOpen, IYIUIBack
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetIncreaseCharacterInfo>d__47 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<IncreaseStarsData> <>t__builder;

			public IncreaseStarsPanel <>4__this;

			public int ipId;

			private IPCharacterData <ip>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				IncreaseStarsPanel increaseStarsPanel = <>4__this;
				IncreaseStarsData increaseStarsData2;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask<NetworkResult<ZoneVtuberUpgradeAttributeResp>> eTTask = default;
					NetworkResult<ZoneVtuberUpgradeAttributeResp> networkResult = default;
					IncreaseStarsData increaseStarsData = default;
					cfg.Cultivation.ESpecialityType eSpecialityType = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask<NetworkResult<ZoneVtuberUpgradeAttributeResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_019f;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<IncreaseStarsData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
						{
							<ip>5__2 = ((CharacterComponent)(increaseStarsPanel._characterComponent)).GetUnlockedIPCharacter((cfg.ip_character.IPCharacterEnum)(ipId));
							ZoneVtuberUpgradeAttributeReq zoneVtuberUpgradeAttributeReq = new ZoneVtuberUpgradeAttributeReq();
							ZoneVtuberUpgradeAttributeInfoMsg zoneVtuberUpgradeAttributeInfoMsg = new ZoneVtuberUpgradeAttributeInfoMsg();
							((ZoneVtuberUpgradeAttributeInfoMsg)(zoneVtuberUpgradeAttributeInfoMsg)).VtuberIpId = (ipId);
							((ZoneVtuberUpgradeAttributeInfoMsg)(zoneVtuberUpgradeAttributeInfoMsg)).StarLevel = (<ip>5__2.Level + (1));
							((ZoneVtuberUpgradeAttributeReq)(zoneVtuberUpgradeAttributeReq)).IpcharacterInfo = (ZoneVtuberUpgradeAttributeInfoMsg)(zoneVtuberUpgradeAttributeInfoMsg);
							ZoneVtuberUpgradeAttributeReq zoneVtuberUpgradeAttributeReq2 = zoneVtuberUpgradeAttributeReq;
							eTTask = ((ETTask<NetworkResult<ZoneVtuberUpgradeAttributeResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneVtuberUpgradeAttributeResp>(((uint)(51404805)), (IMsg)(zoneVtuberUpgradeAttributeReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneVtuberUpgradeAttributeResp>>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_019f;
						}
						case 3:
							networkResult = ((ETTask<NetworkResult<ZoneVtuberUpgradeAttributeResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneVtuberUpgradeAttributeResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 4;
								continue;
							}
							num2 = 1;
							break;
						case 4:
							{
								increaseStarsData = new IncreaseStarsData
								{
									Lv = <ip>5__2.Level,
									IP = increaseStarsPanel._ipId
								};
								(Dictionary<int, int>, Dictionary<int, int>) tuple = ServerDataConverter.GetCharacterAttributes((Cfg.IpCharacter.UpgradeIPCharacterAttr)(((ZoneVtuberUpgradeAttributeInfoMsg)(((ZoneVtuberUpgradeAttributeResp)(((NetworkResult<ZoneVtuberUpgradeAttributeResp>*)((nint)(&networkResult)))->Data)).UpgradeInfo)).AttrInfo));
								IEnumerator enumerator = Enum.GetValues(typeof(cfg.Cultivation.ESpecialityType)).GetEnumerator();
								try
								{
									while (true)
									{
										IL_02d2:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											default:
												eSpecialityType = (cfg.Cultivation.ESpecialityType)enumerator.Current;
												num3 = tuple.Item2[(int)eSpecialityType];
												if (num3 > 0)
												{
													num2 = 1;
													continue;
												}
												break;
											case 1:
											{
												<ip>5__2.Specialities.TryGetValue((int)eSpecialityType, out var value);
												increaseStarsData.MedalDatas.Add(new IncreaseMedalData
												{
													SpecialityType = eSpecialityType,
													Lev = value,
													AfterLev = num3
												});
												break;
											}
											case 0:
												if (enumerator.MoveNext())
												{
													num2 = 2;
													continue;
												}
												goto end_IL_0240;
											}
											goto IL_02d2;
											continue;
											end_IL_0240:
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
											if (enumerator is IDisposable disposable)
											{
												disposable.Dispose();
											}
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
								switch (0)
								{
								}
								increaseStarsData.StatusDatas = IncreaseStarsPanel.CollectNextStarStatuses((Cfg.IpCharacter.UpgradeIPCharacterAttr)(((ZoneVtuberUpgradeAttributeInfoMsg)(((ZoneVtuberUpgradeAttributeResp)(((NetworkResult<ZoneVtuberUpgradeAttributeResp>*)((nint)(&networkResult)))->Data)).UpgradeInfo)).AttrInfo));
								enumerator = Enum.GetValues(typeof(cfg.Cultivation.EAttributeType)).GetEnumerator();
								try
								{
									while (true)
									{
										IL_0433:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 1:
												if (!enumerator.MoveNext())
												{
													goto end_IL_03b7;
												}
												num2 = 0;
												continue;
											}
											cfg.Cultivation.EAttributeType eAttributeType = (cfg.Cultivation.EAttributeType)enumerator.Current;
											increaseStarsData.GrowthDatas.Add(new IncreaseGrowthData
											{
												AttributeType = eAttributeType,
												OriginValue = <ip>5__2.Attributes[(int)eAttributeType],
												CurrentValue = tuple.Item1[(int)eAttributeType]
											});
											goto IL_0433;
											continue;
											end_IL_03b7:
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
										case 1:
											if (enumerator is IDisposable disposable2)
											{
												disposable2.Dispose();
											}
											break;
										default:
											if (num < 0)
											{
												num2 = 1;
												continue;
											}
											break;
										}
										break;
									}
								}
								switch (0)
								{
								}
								increaseStarsData.MaterialDatas = new List<IncreaseMaterialData>();
								IEnumerator<UpgradIPCharacterItem> enumerator2 = ((IpCharacterLevelCostInfo)(((ZoneVtuberUpgradeAttributeInfoMsg)(((ZoneVtuberUpgradeAttributeResp)(((NetworkResult<ZoneVtuberUpgradeAttributeResp>*)((nint)(&networkResult)))->Data)).UpgradeInfo)).CostInfo)).Item.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0514:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 1:
												if (enumerator2.MoveNext())
												{
													num2 = 0;
													continue;
												}
												goto end_IL_04fa;
											}
											UpgradIPCharacterItem current = enumerator2.Current;
											increaseStarsData.MaterialDatas.Add(new IncreaseMaterialData
											{
												ItemId = ((UpgradIPCharacterItem)(current)).ItemID,
												CostNum = ((UpgradIPCharacterItem)(current)).ItemNum,
												HasNum = (int)((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).GetBagItemCountByItemID((((UpgradIPCharacterItem)(current)).ItemID))
											});
											goto IL_0514;
											continue;
											end_IL_04fa:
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
											enumerator2?.Dispose();
										}
										break;
									}
								}
								num2 = 0;
								break;
							}
							IL_019f:
							num2 = 3;
							continue;
						}
						break;
					}
					increaseStarsData2 = num2 switch
					{
						1 => null, 
						_ => increaseStarsData, 
					};
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<ip>5__2 = null;
					((ETAsyncTaskMethodBuilder<IncreaseStarsData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<ip>5__2 = null;
				((ETAsyncTaskMethodBuilder<IncreaseStarsData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((IncreaseStarsData)(increaseStarsData2));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<IncreaseStarsData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public IncreaseStarsPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				IncreaseStarsPanel increaseStarsPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008f;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((UIBase)(increaseStarsPanel)).PlayByAnimEventHide())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_008f;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_008f:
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
		private struct <OnIncreaseAction>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public IncreaseStarsPanel <>4__this;

			private bool <willReachMaxLevel>5__2;

			private object <>u__1;

			private IncreaseStarsData <successData>5__3;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				IncreaseStarsPanel increaseStarsPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 1, 
						2 => 14, 
						0 => 16, 
						_ => 0, 
					};
					ETTask<IncreaseStarsData> eTTask = default;
					ETTask eTTask3 = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
						{
							string notEnoughHint = increaseStarsPanel.NotEnoughHint;
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((136857263));
							UIHelper.ShowTips((string)(notEnoughHint), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 7:
							((ETTask)(eTTask3)).GetResult();
							<successData>5__3 = null;
							goto end_IL_0037;
						case 4:
							<willReachMaxLevel>5__2 = ((increaseStarsPanel._data.Lv + (1) < 5) ? 1 : 0) == 0;
							eTTask2 = ((ETTask<bool>)(((CharacterComponent)(increaseStarsPanel._characterComponent)).UpgradeCharacter((increaseStarsPanel._ipId)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 13;
								break;
							}
							goto IL_0289;
						case 1:
							eTTask = (ETTask<IncreaseStarsData>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0087;
						case 11:
							eTTask = ((ETTask<IncreaseStarsData>)(((IncreaseStarsPanel)(increaseStarsPanel)).GetIncreaseCharacterInfo((increaseStarsPanel._ipId)))).GetAwaiter();
							if (!((ETTask<IncreaseStarsData>)(eTTask)).IsCompleted)
							{
								num2 = 9;
								break;
							}
							goto IL_0087;
						case 10:
							num = (<>1__state = 2);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 14:
							eTTask3 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_027d;
						default:
							num2 = ((increaseStarsPanel._data.Lv >= 5) ? 5 : 3);
							break;
						case 16:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0289;
						case 2:
						{
							IncreaseStarsData data = ((ETTask<IncreaseStarsData>)(eTTask)).GetResult();
							increaseStarsPanel._data = data;
							goto IL_0434;
						}
						case 15:
							<successData>5__3 = increaseStarsPanel._data;
							if (!<willReachMaxLevel>5__2)
							{
								num2 = 11;
								break;
							}
							goto IL_0434;
						case 12:
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
							eTTask3 = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<IncreaseStarsSuccessPanel, int, IncreaseStarsData, bool>((increaseStarsPanel._battleId), (IncreaseStarsData)(<successData>5__3), ((<willReachMaxLevel>5__2 ? ((byte)1) : ((byte)0))) != 0, (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask3)).IsCompleted)
							{
								num2 = 10;
								break;
							}
							goto IL_027d;
						case 5:
						{
							string limitHint = increaseStarsPanel.LimitHint;
							int num5 = 0;
							int num6 = 0;
							TraceRt.ViewEnter((ExprUtility.Add((-1903047470), (-2067211177))));
							UIHelper.ShowTips((string)(limitHint), (TipsMode)(num5), (num6));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 6:
							if (((ETTask<bool>)(eTTask2)).GetResult())
							{
								num2 = 15;
								break;
							}
							goto end_IL_0037;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 3:
							{
								num2 = (((IncreaseStarsPanel)(increaseStarsPanel)).Enough() ? 4 : 8);
								break;
							}
							IL_0087:
							num2 = 2;
							break;
							IL_0434:
							num2 = 12;
							break;
							IL_0289:
							num2 = 6;
							break;
							IL_027d:
							num2 = 7;
							break;
						}
						continue;
						end_IL_0037:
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
		private struct <OnOpen>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public IncreaseStarsPanel <>4__this;

			public int ipId;

			public int battleId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				IncreaseStarsPanel increaseStarsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 4);
					ETTask<IncreaseStarsData> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((UIBase)(increaseStarsPanel)).SetActive((((byte)(0))) != 0);
							increaseStarsPanel._ipId = ipId;
							increaseStarsPanel._battleId = battleId;
							num2 = ((((CharacterComponent)(increaseStarsPanel._characterComponent)).GetUnlockedIPCharacter((cfg.ip_character.IPCharacterEnum)(ipId)).Level < 5) ? 3 : 0);
							continue;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask<IncreaseStarsData>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0185;
						case 3:
							eTTask = ((ETTask<IncreaseStarsData>)(((IncreaseStarsPanel)(increaseStarsPanel)).GetIncreaseCharacterInfo((ipId)))).GetAwaiter();
							if (!((ETTask<IncreaseStarsData>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0185;
						case 0:
							flag = (byte)(0) != 0;
							break;
						case 5:
							{
								IncreaseStarsData data = ((ETTask<IncreaseStarsData>)(eTTask)).GetResult();
								increaseStarsPanel._data = data;
								((IncreaseStarsPanel)(increaseStarsPanel)).RefreshRender();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0185:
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
		private struct <OnOpenTween>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public IncreaseStarsPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				IncreaseStarsPanel increaseStarsPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ef;
						default:
							eTTask = ((ETTask)(((UIBase)(increaseStarsPanel)).PlayByAnimEventShow())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00ef;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ef:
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

		private IncreaseStarsData _data;

		private List<StarItem> _starsB;

		private List<StarItem> _starsC;

		private List<Item_IncreaseMedal> _medals;

		private List<Item_Attribute> _attributes;

		private List<Item_CommonItem_1_Big> _materials;

		private List<CultivationStatusBrief> _statusBriefs;

		private readonly List<UIBase> _dynamicClones = new List<UIBase>();

		private int _ipId;

		private int _battleId;

		private CharacterComponent _characterComponent;

		private const int Play_ui_system_common_lucency_pop_expansion = 30038;

		private const int Play_ui_system_upgrade_fate_enter = 30144;

		private string LimitHint = "星级已突破至上限";

		private string NotEnoughHint = "突破星级所需道具不足";

		private string NetErrorHint = "星级突破失败！！";

		private const int MaterialTitleID = 300023;

		private const int StarsTitleID = 300024;

		private const int MedalTitleID = 300025;

		private const int GrowthTitleID = 300026;

		private const int BattleStyleTitleID = 300027;

		private const int StarCountPerRow = 5;

		private const int MaxMedalCount = 8;

		private const int MaxAttributeCount = 8;

		private const int MaxMaterialCount = 8;

		private const int MaxStatusCount = 4;

		protected override void Initialize()
		{
			_starsB = new List<StarItem>();
			_starsC = new List<StarItem>();
			_medals = new List<Item_IncreaseMedal>();
			_attributes = new List<Item_Attribute>();
			_materials = new List<Item_CommonItem_1_Big>();
			_statusBriefs = new List<CultivationStatusBrief>();
			IncreaseStarsPanel.SeedExistingItems<StarItem>((List<StarItem>)(_starsB), (List<StarItem>)(((IncreaseStarsPanelBase)(this)).StarItemList), (StarItem)(((IncreaseStarsPanelBase)(this)).u_UIStarItem_B_1_1));
			IncreaseStarsPanel.SeedExistingItems<StarItem>((List<StarItem>)(_starsC), (List<StarItem>)(((IncreaseStarsPanelBase)(this)).StarItemList), (StarItem)(((IncreaseStarsPanelBase)(this)).u_UIStarItem_B_1_2));
			IncreaseStarsPanel.SeedExistingItems<Item_IncreaseMedal>((List<Item_IncreaseMedal>)(_medals), (List<Item_IncreaseMedal>)(null), (Item_IncreaseMedal)(((IncreaseStarsPanelBase)(this)).u_UIItem_IncreaseMedal));
			IncreaseStarsPanel.SeedExistingItems<Item_Attribute>((List<Item_Attribute>)(_attributes), (List<Item_Attribute>)(null), (Item_Attribute)(((IncreaseStarsPanelBase)(this)).u_UIItem_Attribute_1));
			IncreaseStarsPanel.SeedExistingItems<Item_CommonItem_1_Big>((List<Item_CommonItem_1_Big>)(_materials), (List<Item_CommonItem_1_Big>)(null), (Item_CommonItem_1_Big)(((IncreaseStarsPanelBase)(this)).u_UIItem_CommonItem_1_Big));
			IncreaseStarsPanel.SeedExistingItems<CultivationStatusBrief>((List<CultivationStatusBrief>)(_statusBriefs), (List<CultivationStatusBrief>)(null), (CultivationStatusBrief)(((IncreaseStarsPanelBase)(this)).u_UICultivationStatusBrief));
			_characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
			((Btn_Common_Big)(((IncreaseStarsPanelBase)(this)).u_UIBtn_Increase_New)).SetBtnAsyncAction((Func<ETTask>)(new Func<ETTask>(OnIncreaseAction)));
			((Btn_Common_Big)(((IncreaseStarsPanelBase)(this)).u_UIBtn_Increase_New)).SetBtnAudio((30008));
			((Btn_Common_Big)(((IncreaseStarsPanelBase)(this)).u_UIBtn_Cancel_New)).SetBtnAction((UnityAction)(new UnityAction(OnCloseAction)));
			((IncreaseStarsPanel)(this)).InitText();
		}

		protected override void OnDestroy()
		{
			((IncreaseStarsPanel)(this)).DestroyDynamicClones();
			((IncreaseStarsPanel)(this)).UnBindStatusClick();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__28))]
		public unsafe ETTask<bool> OnOpen(int ipId, int battleId)
		{
			<OnOpen>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.ipId = ipId;
			obj.battleId = battleId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((UIBase)(this)).SetActive((((byte)(1))) != 0);
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30038), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30144), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__30))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__31))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__31 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void InitText()
		{
			LimitHint = YIUIL10N.GetText((300028));
			NotEnoughHint = YIUIL10N.GetText((300029));
			NetErrorHint = YIUIL10N.GetText((ExprUtility.Add((-43483535), (43783565))));
			((TMP_Text)(((IncreaseStarsPanelBase)(this)).u_ComTxt_Stars_TitleTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((300024)));
			((TMP_Text)(((IncreaseStarsPanelBase)(this)).u_ComTxt_Marterial_TitleTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((300023)));
			((TMP_Text)(((IncreaseStarsPanelBase)(this)).u_ComTxt_Medal_TitleTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((300025)));
			((TMP_Text)(((IncreaseStarsPanelBase)(this)).u_ComTxt_Growth_TitleTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((ExprUtility.Xor((407825581), (407535447)))));
			((TMP_Text)(((IncreaseStarsPanelBase)(this)).u_ComTxt_Style_TitleTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((300027)));
		}

		[AsyncStateMachine(typeof(<OnIncreaseAction>d__33))]
		private unsafe ETTask OnIncreaseAction()
		{
			<OnIncreaseAction>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnCloseAction()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
			{
				Key = "ClickCancelIncreaseBtn"
			}));
			((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
		}

		private void SetLevStar()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= 5)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					((StarItem)(_starsB[num2])).SetStarStatus((num2 + (1)), (_data.Lv), (((byte)(0))) != 0);
					((StarItem)(_starsC[num2])).SetStarStatus((ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))))), (_data.Lv + (1)), (((byte)(0))) != 0);
					num2 += 1;
					break;
				default:
					((IncreaseStarsPanel)(this)).BuildDynamicItems<StarItem>((List<StarItem>)(_starsB), (StarItem)(((IncreaseStarsPanelBase)(this)).u_UIStarItem_B_1_1), (5));
					((IncreaseStarsPanel)(this)).BuildDynamicItems<StarItem>((List<StarItem>)(_starsC), (StarItem)(((IncreaseStarsPanelBase)(this)).u_UIStarItem_B_1_2), (5));
					num2 = 0;
					break;
				}
				num = 2;
			}
		}

		private void SetMedal()
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_575_default;
			__obf_state_575_0:
				{
					IncreaseMedalData increaseMedalData = _data.MedalDatas[num2];
					((Item_IncreaseMedalBase)(_medals[num2])).u_ComImg_BgUIButton.btnAudioId = 30040;
					((Item_IncreaseMedal)(_medals[num2])).UpdatePreview((cfg.Cultivation.ESpecialityType)((int)increaseMedalData.SpecialityType), (increaseMedalData.Lev), (increaseMedalData.AfterLev), (Action<RectTransform, string, string>)(new Action<RectTransform, string, string>(OpenTips)));
					num2 += 1;
					goto IL_00a4;
				}
			__obf_state_575_default:
				num3 = Mathf.Min((_data.MedalDatas.Count), (8));
				((GameObject)(((UnityEngine.Component)(((IncreaseStarsPanelBase)(this)).u_ComMedalRectTransform)).gameObject)).SetActive((((num3 > 0) ? ((byte)1) : ((byte)0))) != 0);
				((IncreaseStarsPanel)(this)).BuildDynamicItems<Item_IncreaseMedal>((List<Item_IncreaseMedal>)(_medals), (Item_IncreaseMedal)(((IncreaseStarsPanelBase)(this)).u_UIItem_IncreaseMedal), (num3));
				num2 = 0;
				goto IL_00a4;
			__obf_state_575_2:
				{
					if (num2 < num3)
					{
						goto __obf_state_575_0;
					}
					return;
				}
			IL_00a4:
				goto __obf_state_575_2;


		}

		private void SetAttribute()
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= num3)
					{
						return;
					}
					num = 1;
					continue;
				default:
					num3 = Mathf.Min((_data.GrowthDatas.Count), (8));
					((GameObject)(((UnityEngine.Component)(((IncreaseStarsPanelBase)(this)).u_ComGrowthRectTransform)).gameObject)).SetActive((((num3 > 0) ? ((byte)1) : ((byte)0))) != 0);
					((IncreaseStarsPanel)(this)).BuildDynamicItems<Item_Attribute>((List<Item_Attribute>)(_attributes), (Item_Attribute)(((IncreaseStarsPanelBase)(this)).u_UIItem_Attribute_1), (num3));
					num2 = 0;
					break;
				case 1:
				{
					IncreaseGrowthData increaseGrowthData = _data.GrowthDatas[num2];
					((Item_AttributeBase)(_attributes[num2])).u_ComClickUIButton.btnAudioId = 30040;
					((Item_Attribute)(_attributes[num2])).UpdatePreviewGrowth((cfg.Cultivation.EAttributeType)((int)increaseGrowthData.AttributeType), (increaseGrowthData.CurrentValue), (((IncreaseGrowthData)(increaseGrowthData)).AddValue));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				}
				num = 2;
			}
		}

		private void SetStatus()
		{
			int num = 5;
			int num7 = default;
			int num5 = default;
			int num6 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				int num2;
				switch (num)
				{
				case 0:
					((CultivationStatusBriefBase)(_statusBriefs[num7])).u_ComCultivationStatusBriefUIButton.btnAudioId = ExprUtility.Add((-646701605), (646731645));
					((CultivationStatusBrief)(_statusBriefs[num7])).SetCultivationStatusClick((Action<cfg.Cultivation.CCultivationStatus, CultivationStatusBrief>)(new Action<cfg.Cultivation.CCultivationStatus, CultivationStatusBrief>(OnStatusClick)));
					((CultivationStatusBrief)(_statusBriefs[num7])).UpdateCultivationStatus((cfg.Cultivation.CCultivationStatus)(_data.StatusDatas[num7]));
					num7 = ExprUtility.Add((num7), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00f2;
				case 1:
					num4 = 0;
					goto IL_0202;
				default:
					num = ((_data.StatusDatas == null) ? 1 : 7);
					continue;
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 6:
					if (num7 >= num5)
					{
						return;
					}
					num = 0;
					continue;
				case 3:
					num5 = num6;
					((IncreaseStarsPanel)(this)).BuildDynamicItems<CultivationStatusBrief>((List<CultivationStatusBrief>)(_statusBriefs), (CultivationStatusBrief)(((IncreaseStarsPanelBase)(this)).u_UICultivationStatusBrief), (num5));
					num7 = 0;
					goto IL_00f2;
				case 7:
					num4 = ((_data.StatusDatas.Count > 0) ? 1 : 0);
					goto IL_0202;
				case 8:
				{
					bool flag = (byte)num3 != 0;
					((GameObject)(((UnityEngine.Component)(((IncreaseStarsPanelBase)(this)).u_ComStatusRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					num = (flag ? 4 : 2);
					continue;
				}
				case 4:
					{
						num2 = Mathf.Min((_data.StatusDatas.Count), (4));
						break;
					}
					IL_00f2:
					num = 6;
					continue;
					IL_0202:
					num3 = num4;
					num = 8;
					continue;
				}
				num6 = num2;
				num = 3;
			}
		}

		private void SetStyle()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((GameObject)(((UnityEngine.Component)(((IncreaseStarsPanelBase)(this)).u_ComStyleRectTransform)).gameObject)).SetActive(((((uint)_data.StyleId > (uint)(0)) ? ((byte)1) : ((byte)0))) != 0);
					if (_data.StyleId == 0)
					{
						return;
					}
					break;
				case 1:
					((Item_StyleCardSmall_1)(((IncreaseStarsPanelBase)(this)).u_UIItem_StyleCardSmall_1)).OnUpdate((_battleId), (_data.StyleId), (((byte)(1))) != 0, (Action<int, int, string, string, string>)(null));
					return;
				}
				num = 1;
			}
		}

		private void SetMaterial()
		{
			int num = 3;
			int num3 = default;
			int num5 = default;
			int num2 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				default:
					num = ((_data.MaterialDatas != null) ? 2 : 0);
					continue;
				case 0:
					num4 = 0;
					break;
				case 4:
					num3 = num5;
					((IncreaseStarsPanel)(this)).BuildDynamicItems<Item_CommonItem_1_Big>((List<Item_CommonItem_1_Big>)(_materials), (Item_CommonItem_1_Big)(((IncreaseStarsPanelBase)(this)).u_UIItem_CommonItem_1_Big), (num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0126;
				case 2:
					num4 = Mathf.Min((_data.MaterialDatas.Count), (8));
					break;
				case 5:
					((Item_CommonItem_1_Big)(_materials[num2])).SetData((_data.MaterialDatas[num2].ItemId), (_data.MaterialDatas[num2].CostNum));
					((Item_CommonItem_1_Big)(_materials[num2])).SetClickSoundId((30040));
					num2 += 1;
					goto IL_0126;
				case 1:
					{
						if (num2 >= num3)
						{
							return;
						}
						num = 5;
						continue;
					}
					IL_0126:
					num = 1;
					continue;
				}
				num5 = num4;
				num = 4;
			}
		}

		private bool Enough()
		{
			switch (0)
			{
			default:
			{
				List<IncreaseMaterialData>.Enumerator enumerator = _data.MaterialDatas.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0068:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								return (byte)(0) != 0;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0033;
							}
							if (!((IncreaseMaterialData)(enumerator.Current)).Enough)
							{
								num = 1;
								continue;
							}
							goto IL_0068;
							continue;
							end_IL_0033:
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
					_ => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, 
				};
			}
			}
		}

		private void RefreshRender()
		{
						goto __obf_state_576_default;
			__obf_state_576_1:
				((IncreaseStarsPanel)(this)).SetLevStar();
				((IncreaseStarsPanel)(this)).SetMedal();
				((IncreaseStarsPanel)(this)).SetStatus();
				((IncreaseStarsPanel)(this)).SetAttribute();
				((IncreaseStarsPanel)(this)).SetStyle();
				((IncreaseStarsPanel)(this)).SetMaterial();
				return;
			__obf_state_576_default:
				if (_data != null)
				{
					goto __obf_state_576_1;
				}
				return;


		}

		private static void SeedExistingItems<T>(List<T> cache, List<T> generatedAll, T template) where T : UIBase
		{
			if (cache == null || template == null)
			{
				return;
			}
			cache.Clear();
			cache.Add(template);
			if (generatedAll == null || (UnityEngine.Object)(template.OwnerRectTransform) == (UnityEngine.Object)(null))
			{
				return;
			}
			Transform transform = ((Transform)(template.OwnerRectTransform)).parent;
			for (int i = 0; i < generatedAll.Count; i += 1)
			{
				T val = generatedAll[i];
				if (val != null && val != template && !(UnityEngine.Object)(val.OwnerRectTransform) == (UnityEngine.Object)(null) && (UnityEngine.Object)(((Transform)(val.OwnerRectTransform)).parent) == (UnityEngine.Object)(transform))
				{
					cache.Add(val);
				}
			}
		}

		private void BuildDynamicItems<T>(List<T> cache, T template, int count) where T : UIBase
		{
			if (cache == null || template == null)
			{
				return;
			}
			if (count < ExprUtility.Multiply((-1691519837), (0)))
			{
				count = ExprUtility.Multiply((-1691519837), (0));
			}
			while (cache.Count < count)
			{
				T val = CreateDynamicItem(template);
				if (val == null)
				{
					break;
				}
				cache.Add(val);
			}
			for (int i = 0; i < cache.Count; i += ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				GameObject gameObject = cache[i]?.OwnerGameObject;
				if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
				{
					((GameObject)(gameObject)).SetActive((((i < count) ? ((byte)1) : ((byte)0))) != 0);
				}
			}
		}

		private T CreateDynamicItem<T>(T template) where T : UIBase
		{
			if (template == null || (UnityEngine.Object)(template.OwnerGameObject) == (UnityEngine.Object)(null))
			{
				return null;
			}
			RectTransform rectTransform = ((Transform)(template.OwnerRectTransform)).parent as RectTransform;
			GameObject gameObject = UnityEngine.Object.Instantiate((GameObject)(template.OwnerGameObject), (Transform)(rectTransform), (((byte)(0))) != 0);
			((UnityEngine.Object)(gameObject)).name = (string)(((UnityEngine.Object)(template.OwnerGameObject)).name);
			T val = YIUIFactory.CreateCommon<T>(gameObject);
			if (val != null)
			{
				_dynamicClones.Add(val);
			}
			return val;
		}

		private void DestroyDynamicClones()
		{
			int num = 2;
			GameObject gameObject = default;
			object obj2 = default;
			int num2 = default;
			UIBase uIBase = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					gameObject = (GameObject)obj2;
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_005f;
				case 0:
				{
					UIBase uIBase2 = _dynamicClones[num2];
					if (uIBase2 == null)
					{
						uIBase = uIBase2;
						num = 5;
					}
					else
					{
						uIBase = uIBase2;
						num = 6;
					}
					break;
				}
				case 5:
					obj = null;
					goto IL_0119;
				case 8:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0088;
				default:
					num2 = _dynamicClones.Count - (1);
					goto IL_0088;
				case 4:
					num = ((num2 < 0) ? 7 : 0);
					break;
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(gameObject));
					goto IL_005f;
				case 6:
					obj = uIBase.OwnerGameObject;
					goto IL_0119;
				case 7:
					{
						_dynamicClones.Clear();
						return;
					}
					IL_005f:
					num = 8;
					break;
					IL_0088:
					num = 4;
					break;
					IL_0119:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<GetIncreaseCharacterInfo>d__47))]
		public unsafe ETTask<IncreaseStarsData> GetIncreaseCharacterInfo(int ipId)
		{
			<GetIncreaseCharacterInfo>d__47 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<IncreaseStarsData>.Create();
			obj.<>4__this = this;
			obj.ipId = ipId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<IncreaseStarsData>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<IncreaseStarsData>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static List<cfg.Cultivation.CCultivationStatus> CollectNextStarStatuses(Cfg.IpCharacter.UpgradeIPCharacterAttr attrInfo)
		{
			if (attrInfo != null)
			{
				switch (0)
				{
				default:
				{
					List<cfg.Cultivation.CCultivationStatus> list = new List<cfg.Cultivation.CCultivationStatus>(2);
					IncreaseStarsPanel.TryAddStatus((List<cfg.Cultivation.CCultivationStatus>)(list), (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(attrInfo)).LeaderStatus));
					IncreaseStarsPanel.TryAddStatus((List<cfg.Cultivation.CCultivationStatus>)(list), (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(attrInfo)).InitStatus));
					if (list.Count <= 0)
					{
						return null;
					}
					return list;
				}
				}
			}
			return null;
		}

		private static void TryAddStatus(List<cfg.Cultivation.CCultivationStatus> list, int statusId)
		{
			if (statusId == 0)
			{
				return;
			}
			int num = 0;
			cfg.Cultivation.CCultivationStatus cCultivationStatus = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					list.Add(cCultivationStatus);
					return;
				}
				cCultivationStatus = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).GetOrDefault((statusId));
				if (cCultivationStatus != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void UnBindStatusClick()
		{
			int num = 2;
			int num2 = default;
			CultivationStatusBrief cultivationStatusBrief2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_002a;
				case 5:
					num = 0;
					break;
				case 3:
					if (num2 < _statusBriefs.Count)
					{
						num = 1;
						break;
					}
					return;
				default:
					if (_statusBriefs == null)
					{
						return;
					}
					num = 4;
					break;
				case 0:
					num2 += 1;
					goto IL_002a;
				case 6:
					((CultivationStatusBrief)(cultivationStatusBrief2)).RemoveAllClick();
					goto case 5;
				case 1:
					{
						CultivationStatusBrief cultivationStatusBrief = _statusBriefs[num2];
						if (cultivationStatusBrief == null)
						{
							cultivationStatusBrief2 = cultivationStatusBrief;
							num = 5;
						}
						else
						{
							cultivationStatusBrief2 = cultivationStatusBrief;
							num = 6;
						}
						break;
					}
					IL_002a:
					num = 3;
					break;
				}
			}
		}

		private void OnStatusClick(cfg.Cultivation.CCultivationStatus status, CultivationStatusBrief brief)
		{
			if (status != null && brief != null)
			{
				switch (0)
				{
				}
				((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_CommonStatusTipsPanel, Panel_CommonStatusTipsPanelData>((Panel_CommonStatusTipsPanelData)(new Panel_CommonStatusTipsPanelData
				{
					statusConf = status,
					target = brief.OwnerRectTransform,
					arrow = (CommonStatusTips.ArrowDirection)2,
					offset = new Vector2(1913848805, -649406715)
				}), (EWindowOpenOption)(0)))).Coroutine();
			}
		}

		private void OpenTips(RectTransform rect, string name, string desc)
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, RectTransform, string, string>((RectTransform)(rect), (string)(desc), (string)(name), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		public void DoBackClose(PanelInfo info)
		{
		}

		public void DoBackAdd(PanelInfo info)
		{
						goto __obf_state_577_default;
			__obf_state_577_default:
				if (_data != null)
				{
					goto __obf_state_577_1;
				}
				return;
			__obf_state_577_1:
				if (_data.Lv < 5)
				{
					goto __obf_state_577_2;
				}
				return;
			__obf_state_577_2:
				((IncreaseStarsPanel)(this)).RefreshRender();
				return;


		}

		public void DoBackHome(PanelInfo info)
		{
		}
	}
}
