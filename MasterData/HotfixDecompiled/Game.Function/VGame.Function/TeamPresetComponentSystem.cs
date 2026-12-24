namespace VGame.Function
{
	[FriendOf(typeof(TeamPresetComponent))]
	[FriendOf(typeof(DetailChess))]
	[FriendOf(typeof(DetailBoard))]
	public static class TeamPresetComponentSystem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetSaveDataByNetwork>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamPresetComponent self;

			public TeamSaveData ret;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 3);
					NetworkResult<ZoneCultivateCellBoxInfoResp> networkResult = default;
					ETTask<NetworkResult<ZoneCultivateCellBoxInfoResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
						{
							ZoneCultivateCellBoxInfoResp zoneCultivateCellBoxInfoResp = ((NetworkResult<ZoneCultivateCellBoxInfoResp>*)((nint)(&networkResult)))->Data;
							((TeamSaveData)(ret)).GetDataFromServer((ZoneCultivateCellBoxInfoResp)(zoneCultivateCellBoxInfoResp));
							TeamSaveData teamSaveData = ret;
							int dataSource = 2;
							TraceRt.ViewDirect((46587610));
							teamSaveData.dataSource = (ESaveDataSource)dataSource;
							TeamSaveData teamSaveData2 = ret;
							TraceRt.ViewEnter((405746614));
							ETTask<bool> eTTask2 = ((TeamSaveData)(teamSaveData2)).Judgment((string)(""));
							TraceRt.ViewExit();
							((ETTask<bool>)(eTTask2)).Coroutine();
							break;
						}
						default:
						{
							ZoneCultivateCellBoxInfoReq zoneCultivateCellBoxInfoReq = new ZoneCultivateCellBoxInfoReq();
							eTTask = ((ETTask<NetworkResult<ZoneCultivateCellBoxInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateCellBoxInfoResp>(((uint)51388449), (IMsg)(zoneCultivateCellBoxInfoReq), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateCellBoxInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0050;
						}
						case 1:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateCellBoxInfoResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneCultivateCellBoxInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 2;
								continue;
							}
							break;
						case 3:
							eTTask = (ETTask<NetworkResult<ZoneCultivateCellBoxInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 4:
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateCellBoxInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
								return;
							}
							IL_0050:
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
		private struct <SendCellBoxTextInfoByNetwork>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public IReadOnlyCollection<string> labels;

			public TeamPresetComponent self;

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
					ETTask<NetworkResult<ZoneCultivateCellBoxTextInfoSetResp>> eTTask = default;
					NetworkResult<ZoneCultivateCellBoxTextInfoSetResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask<NetworkResult<ZoneCultivateCellBoxTextInfoSetResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0077;
						case 4:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateCellBoxTextInfoSetResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneCultivateCellBoxTextInfoSetResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 5 : 2);
							continue;
						case 2:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateCellBoxTextInfoSetResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Battle"), (ZoneClientCmd)(51388453));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("LabelCount={0}"), (labels.Count));
							ZoneCultivateCellBoxTextInfoSetReq zoneCultivateCellBoxTextInfoSetReq = new ZoneCultivateCellBoxTextInfoSetReq();
							((RepeatedField<string>)(((ZoneCultivateCellBoxTextInfoSetReq)(zoneCultivateCellBoxTextInfoSetReq)).LabelList)).AddRange((IEnumerable<string>)(labels));
							eTTask = ((ETTask<NetworkResult<ZoneCultivateCellBoxTextInfoSetResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateCellBoxTextInfoSetResp>(((uint)(51388453)), (IMsg)(zoneCultivateCellBoxTextInfoSetReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateCellBoxTextInfoSetResp>>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0077;
						}
						case 5:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0077:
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
		private struct <SendSaveDataByGloryMemoryNetwork>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TeamPresetComponent self;

			public TeamSaveData saveData;

			private GloryMemoryComponent <gloryMemory>5__2;

			private int <teamId>5__3;

			private int <slotId>5__4;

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
					int num2 = ((num != 0) ? 3 : 7);
					ETTask<bool> eTTask = default;
					EventDispatcherComponent eventDispatcherComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 11:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 10 : 5);
							continue;
						case 12:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b3;
						case 5:
							Log.LogError((string)("[GloryMemory][Network] 芯盒保存失败: teamId={0} slotId={1}"), (<teamId>5__3), (<slotId>5__4));
							flag = (byte)(0) != 0;
							break;
						case 8:
						{
							((ETTask<bool>)(eTTask)).GetResult();
							((GloryMemoryComponent)(<gloryMemory>5__2)).SyncSlotBriefFromDetail((<teamId>5__3), (<slotId>5__4));
							EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
							if (eventDispatcherComponent2 == null)
							{
								eventDispatcherComponent = eventDispatcherComponent2;
								num2 = 1;
							}
							else
							{
								eventDispatcherComponent = eventDispatcherComponent2;
								num2 = 4;
							}
							continue;
						}
						case 0:
						{
							<gloryMemory>5__2 = ((Entity)(((Entity)(self)).ClientScene())).GloryMemoryComp();
							<teamId>5__3 = ((GloryMemoryComponent)(<gloryMemory>5__2)).GetEditingCoreBoxTeamId();
							<slotId>5__4 = ((GloryMemoryComponent)(<gloryMemory>5__2)).GetEditingCoreBoxSlotId();
							CellBoxInfoMsg cellBoxInfoMsg = VGame.Function.TeamPresetComponentSystem.GetCellBoxInfoMsg((TeamSaveData)(saveData));
							eTTask = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(<gloryMemory>5__2)).NetworkComp())).RequestGloryMemoryCellBoxEdit((<teamId>5__3), (<slotId>5__4), (CellBoxInfoMsg)(cellBoxInfoMsg)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00b3;
						}
						case 4:
							((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_GloryMemorySlotDetailChanged
							{
								TeamId = <teamId>5__3,
								SlotId = <slotId>5__4
							}));
							goto case 1;
						case 10:
							eTTask = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(<gloryMemory>5__2)).NetworkComp())).RequestAndSyncGloryMemoryTeamDetail((<teamId>5__3), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_02d0;
						case 1:
							num2 = 2;
							continue;
						case 9:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02d0;
						default:
							num2 = ((num == (1)) ? 9 : 0);
							continue;
						case 2:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_00b3:
							num2 = 11;
							continue;
							IL_02d0:
							num2 = 8;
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
					<gloryMemory>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<gloryMemory>5__2 = null;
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
		private struct <SendSaveDataByNetwork>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TeamSaveData saveData;

			public TeamPresetComponent self;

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
					int num2 = ((num != 0) ? 4 : 3);
					ETTask<bool> eTTask2 = default;
					ETTask<NetworkResult<ZoneCultivateCellBoxSetResp>> eTTask = default;
					NetworkResult<ZoneCultivateCellBoxSetResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02b2;
						default:
							num2 = ((num != (1)) ? 5 : 6);
							continue;
						case 3:
							eTTask = (ETTask<NetworkResult<ZoneCultivateCellBoxSetResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02d6;
						case 0:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 8:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							eTTask2 = ((ETTask<bool>)(((TeamPresetComponent)(self)).SendCellBoxTextInfoByNetwork((IReadOnlyCollection<string>)(saveData.labels)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_02b2;
						case 5:
						{
							<log>5__2 = NetLogContext.For((string)("Battle"), (ZoneClientCmd)(51388450));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart();
							ZoneCultivateCellBoxSetReq zoneCultivateCellBoxSetReq = new ZoneCultivateCellBoxSetReq();
							((ZoneCultivateCellBoxSetReq)(zoneCultivateCellBoxSetReq)).Info = (CellBoxInfoMsg)(VGame.Function.TeamPresetComponentSystem.GetCellBoxInfoMsg((TeamSaveData)(saveData)));
							eTTask = ((ETTask<NetworkResult<ZoneCultivateCellBoxSetResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateCellBoxSetResp>(((uint)(51388450)), (IMsg)(zoneCultivateCellBoxSetReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateCellBoxSetResp>>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_02d6;
						}
						case 2:
							flag = ((ETTask<bool>)(eTTask2)).GetResult();
							break;
						case 9:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateCellBoxSetResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneCultivateCellBoxSetResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 8 : 1);
							continue;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateCellBoxSetResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							IL_02d6:
							num2 = 9;
							continue;
							IL_02b2:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SendSaveDataByPVPNetwork>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TeamSaveData saveData;

			public TeamPresetComponent self;

			private NetLogContext <log>5__2;

			private ZoneArenaSetCellBoxReq <req>5__3;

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
					int num2 = ((num == 0) ? 4 : 3);
					ETTask<NetworkResult<ZoneArenaSetCellBoxResp>> eTTask = default;
					NetworkResult<ZoneArenaSetCellBoxResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						default:
							<log>5__2 = NetLogContext.For((string)("Battle"), (ZoneClientCmd)(51408902));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart();
							<req>5__3 = new ZoneArenaSetCellBoxReq();
							((ZoneArenaSetCellBoxReq)(<req>5__3)).CellBoxTeam = (CellBoxTeamInfo)(new CellBoxTeamInfo());
							((CellBoxTeamInfo)(((ZoneArenaSetCellBoxReq)(<req>5__3)).CellBoxTeam)).Info = (CellBoxInfoMsg)(VGame.Function.TeamPresetComponentSystem.GetCellBoxInfoMsg((TeamSaveData)(saveData)));
							eTTask = ((ETTask<NetworkResult<ZoneArenaSetCellBoxResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneArenaSetCellBoxResp>(((uint)(51408902)), (IMsg)(<req>5__3), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneArenaSetCellBoxResp>>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01b7;
						case 1:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							((ETTask)(((PVPArenaComponent)(((Entity)(((Entity)(self)).ClientScene())).PVPArenaComp())).PVPTempSyncCellboxReq((CellBoxTeamInfo)(((ZoneArenaSetCellBoxReq)(<req>5__3)).CellBoxTeam)))).Coroutine();
							flag = (byte)(1) != 0;
							break;
						case 2:
							networkResult = ((ETTask<NetworkResult<ZoneArenaSetCellBoxResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneArenaSetCellBoxResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 1 : 5);
							continue;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneArenaSetCellBoxResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							eTTask = (ETTask<NetworkResult<ZoneArenaSetCellBoxResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b7;
						case 5:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							IL_01b7:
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
					<req>5__3 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
				<req>5__3 = null;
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

		[AsyncStateMachine(typeof(<GetSaveDataByNetwork>d__0))]
		public unsafe static ETTask GetSaveDataByNetwork(this TeamPresetComponent self, TeamSaveData ret)
		{
			<GetSaveDataByNetwork>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.ret = ret;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(VGame.Function.TeamPresetComponentSystem.<GetSaveDataByNetwork>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SendSaveDataByNetwork>d__1))]
		public unsafe static ETTask<bool> SendSaveDataByNetwork(this TeamPresetComponent self, TeamSaveData saveData)
		{
			<SendSaveDataByNetwork>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.saveData = saveData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(VGame.Function.TeamPresetComponentSystem.<SendSaveDataByNetwork>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SendCellBoxTextInfoByNetwork>d__2))]
		public unsafe static ETTask<bool> SendCellBoxTextInfoByNetwork(this TeamPresetComponent self, IReadOnlyCollection<string> labels)
		{
			<SendCellBoxTextInfoByNetwork>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.labels = labels;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(VGame.Function.TeamPresetComponentSystem.<SendCellBoxTextInfoByNetwork>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SendSaveDataByPVPNetwork>d__3))]
		public unsafe static ETTask<bool> SendSaveDataByPVPNetwork(this TeamPresetComponent self, TeamSaveData saveData)
		{
			<SendSaveDataByPVPNetwork>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.saveData = saveData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(VGame.Function.TeamPresetComponentSystem.<SendSaveDataByPVPNetwork>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SendSaveDataByGloryMemoryNetwork>d__4))]
		public unsafe static ETTask<bool> SendSaveDataByGloryMemoryNetwork(this TeamPresetComponent self, TeamSaveData saveData)
		{
			<SendSaveDataByGloryMemoryNetwork>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.saveData = saveData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(VGame.Function.TeamPresetComponentSystem.<SendSaveDataByGloryMemoryNetwork>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static CellBoxInfoMsg GetCellBoxInfoMsg(TeamSaveData saveData)
		{
			switch (0)
			{
			default:
			{
				CellBoxInfoMsg cellBoxInfoMsg = new CellBoxInfoMsg();
				((CellBoxInfoMsg)(cellBoxInfoMsg)).TeamName = (string)(saveData.teamName);
				((CellBoxInfoMsg)(cellBoxInfoMsg)).SelectBoardInstanceId = (saveData.boardList[saveData.selectBoardIdx].InstanceID);
				((RepeatedField<string>)(((CellBoxInfoMsg)(cellBoxInfoMsg)).LabelList)).AddRange((IEnumerable<string>)(saveData.labels));
				List<BoardInfo>.Enumerator enumerator = saveData.boardList.GetEnumerator();
				try
				{
					CellBoxBoardInfoMsg cellBoxBoardInfoMsg = default;
					CellBoxBoardCharacterInfoMsg cellBoxBoardCharacterInfoMsg = default;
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
									switch (0)
									{
									}
									BoardInfo current = enumerator.Current;
									cellBoxBoardInfoMsg = new CellBoxBoardInfoMsg();
									((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).BoardId = (current.boardID);
									((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).InstanceId = (current.InstanceID);
									((RepeatedField<int>)(((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).FeatureList)).AddRange((IEnumerable<int>)(current.FeatureList));
									((RepeatedField<int>)(((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).TacticList)).AddRange((IEnumerable<int>)(current.TacticList));
									List<Vector2_Int>.Enumerator enumerator2 = current.ReleaseList.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0192:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (enumerator2.MoveNext())
													{
														num = 0;
														continue;
													}
													goto end_IL_011c;
												}
												Vector2_Int current2 = enumerator2.Current;
												CellBoxBoardChessPostionInfoMsg cellBoxBoardChessPostionInfoMsg = new CellBoxBoardChessPostionInfoMsg();
												((CellBoxBoardChessPostionInfoMsg)(cellBoxBoardChessPostionInfoMsg)).X = (current2.x);
												((CellBoxBoardChessPostionInfoMsg)(cellBoxBoardChessPostionInfoMsg)).Y = (current2.y);
												((RepeatedField<CellBoxBoardChessPostionInfoMsg>)(((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).UnlockCellList)).Add((CellBoxBoardChessPostionInfoMsg)(cellBoxBoardChessPostionInfoMsg));
												goto IL_0192;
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
									switch (0)
									{
									}
									Dictionary<int, CharacterBuildInfo>.Enumerator enumerator3 = current.characterBuildData.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0350:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
												{
													if (!enumerator3.MoveNext())
													{
														goto end_IL_0336;
													}
													switch (0)
													{
													}
													KeyValuePair<int, CharacterBuildInfo> current3 = enumerator3.Current;
													CharacterBuildInfo value = current3.Value;
													cellBoxBoardCharacterInfoMsg = new CellBoxBoardCharacterInfoMsg();
													((RepeatedField<int>)(((CellBoxBoardCharacterInfoMsg)(cellBoxBoardCharacterInfoMsg)).SelectVtypeIdList)).AddRange((IEnumerable<int>)(value.curVTypeID));
													((CellBoxBoardCharacterInfoMsg)(cellBoxBoardCharacterInfoMsg)).IpId = (current3.Key);
													Dictionary<int, CharacterVTypeInfo>.Enumerator enumerator4 = value.vTypeList.GetEnumerator();
													try
													{
														while (true)
														{
															IL_028a:
															num = 0;
															while (true)
															{
																switch (num)
																{
																case 0:
																	if (enumerator4.MoveNext())
																	{
																		num = 1;
																		continue;
																	}
																	goto end_IL_0279;
																}
																KeyValuePair<int, CharacterVTypeInfo> current4 = enumerator4.Current;
																CharacterVTypeInfo value2 = current4.Value;
																CellBoxBoardCharacterVtypeInfoMsg cellBoxBoardCharacterVtypeInfoMsg = new CellBoxBoardCharacterVtypeInfoMsg();
																((CellBoxBoardCharacterVtypeInfoMsg)(cellBoxBoardCharacterVtypeInfoMsg)).SelectStyleId = (value2.curStyleID);
																((CellBoxBoardCharacterVtypeInfoMsg)(cellBoxBoardCharacterVtypeInfoMsg)).VtypeId = (current4.Key);
																((RepeatedField<CellBoxBoardCharacterVtypeInfoMsg>)(((CellBoxBoardCharacterInfoMsg)(cellBoxBoardCharacterInfoMsg)).VtypeList)).Add((CellBoxBoardCharacterVtypeInfoMsg)(cellBoxBoardCharacterVtypeInfoMsg));
																goto IL_028a;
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
															((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
															break;
														}
													}
													num = 0;
													continue;
												}
												}
												((RepeatedField<CellBoxBoardCharacterInfoMsg>)(((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).CharacterList)).Add((CellBoxBoardCharacterInfoMsg)(cellBoxBoardCharacterInfoMsg));
												goto IL_0350;
												continue;
												end_IL_0336:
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
									switch (0)
									{
									}
									List<ChessBoardData>.Enumerator enumerator5 = current.ChessData.GetEnumerator();
									try
									{
										while (true)
										{
											IL_03f4:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (!enumerator5.MoveNext())
													{
														goto end_IL_03e3;
													}
													num = 0;
													continue;
												}
												ChessBoardData current5 = enumerator5.Current;
												CellBoxBoardChessInfoMsg cellBoxBoardChessInfoMsg = new CellBoxBoardChessInfoMsg();
												CellBoxChessInfoMsg cellBoxChessInfoMsg = new CellBoxChessInfoMsg();
												((CellBoxChessInfoMsg)(cellBoxChessInfoMsg)).ChessId = (current5.info.id);
												((CellBoxChessInfoMsg)(cellBoxChessInfoMsg)).Level = (current5.info.level);
												((CellBoxChessInfoMsg)(cellBoxChessInfoMsg)).InstanceId = (current5.info.instanceID);
												((CellBoxBoardChessInfoMsg)(cellBoxBoardChessInfoMsg)).Info = (CellBoxChessInfoMsg)(cellBoxChessInfoMsg);
												((CellBoxBoardChessInfoMsg)(cellBoxBoardChessInfoMsg)).Idx = (current5.idx);
												((CellBoxBoardChessInfoMsg)(cellBoxBoardChessInfoMsg)).Pos = (CellBoxBoardChessPostionInfoMsg)(new CellBoxBoardChessPostionInfoMsg());
												((CellBoxBoardChessPostionInfoMsg)(((CellBoxBoardChessInfoMsg)(cellBoxBoardChessInfoMsg)).Pos)).X = (current5.pos.x);
												((CellBoxBoardChessPostionInfoMsg)(((CellBoxBoardChessInfoMsg)(cellBoxBoardChessInfoMsg)).Pos)).Y = (current5.pos.y);
												((RepeatedField<CellBoxBoardChessInfoMsg>)(((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).ChessList)).Add((CellBoxBoardChessInfoMsg)(cellBoxBoardChessInfoMsg));
												goto IL_03f4;
												continue;
												end_IL_03e3:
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
											((IDisposable)enumerator5/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									num = 1;
									continue;
								}
								return cellBoxInfoMsg;
							}
							break;
						}
						((RepeatedField<CellBoxBoardInfoMsg>)(((CellBoxInfoMsg)(cellBoxInfoMsg)).BoardList)).Add((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg));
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
}
