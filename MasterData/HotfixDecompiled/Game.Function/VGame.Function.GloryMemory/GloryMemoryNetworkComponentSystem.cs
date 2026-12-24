namespace VGame.Function.GloryMemory
{
	[FriendOf(typeof(GloryMemoryNetworkComponent))]
	public static class GloryMemoryNetworkComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_GloryMemory_GloryMemoryNetworkComponent_ResetSystem : ResetSystem<GloryMemoryNetworkComponent>
		{
			protected override void Reset(GloryMemoryNetworkComponent self)
			{
				GloryMemoryNetworkComponentSystem.Reset((GloryMemoryNetworkComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnsureBackgroundStoryAsync>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GloryMemoryNetworkComponent self;

			public int teamId;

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
					int num2 = ((num == 0) ? 3 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(self)).RequestGloryMemoryBackgroundStory((teamId)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f0;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f0;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00f0:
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
		private struct <EnsureTeamDetailAsync>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GloryMemoryNetworkComponent self;

			public int teamId;

			public bool fillVtuberChallengeFeature;

			public int vtuberIpId;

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
					int num2 = ((num != 0) ? 3 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010b;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(self)).RequestAndSyncGloryMemoryTeamDetail((teamId), ((fillVtuberChallengeFeature ? ((byte)1) : ((byte)0))) != 0, (vtuberIpId)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_010b;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_010b:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestAndConvertGloryMemoryBriefInfo>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<List<GloryMemoryTeamBriefData>> <>t__builder;

			public GloryMemoryNetworkComponent self;

			public int grade;

			public bool withTempSlot;

			public IList<int> teamIdList;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				List<GloryMemoryTeamBriefData> list;
				try
				{
					int num2 = ((num != 0) ? 5 : 4);
					ETTask<ZoneGloryMemoryBriefInfoResp> eTTask = default;
					ZoneGloryMemoryBriefInfoResp zoneGloryMemoryBriefInfoResp = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask<ZoneGloryMemoryBriefInfoResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d1;
						case 3:
							zoneGloryMemoryBriefInfoResp = ((ETTask<ZoneGloryMemoryBriefInfoResp>)(eTTask)).GetResult();
							num2 = ((zoneGloryMemoryBriefInfoResp != null) ? 2 : 0);
							continue;
						default:
							eTTask = ((ETTask<ZoneGloryMemoryBriefInfoResp>)(((GloryMemoryNetworkComponent)(self)).RequestGloryMemoryBriefInfo((grade), ((withTempSlot ? ((byte)1) : ((byte)0))) != 0, (IList<int>)(teamIdList)))).GetAwaiter();
							if (!((ETTask<ZoneGloryMemoryBriefInfoResp>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00d1;
						case 0:
							list = null;
							break;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<List<GloryMemoryTeamBriefData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<ZoneGloryMemoryBriefInfoResp>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							{
								list = GloryMemoryComponentSystem.ConvertToBriefDataList((ZoneGloryMemoryBriefInfoResp)(zoneGloryMemoryBriefInfoResp));
								break;
							}
							IL_00d1:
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
					((ETAsyncTaskMethodBuilder<List<GloryMemoryTeamBriefData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<List<GloryMemoryTeamBriefData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((List<GloryMemoryTeamBriefData>)(list));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<List<GloryMemoryTeamBriefData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestAndConvertGloryMemoryTeamDetail>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GloryMemoryTeamDetailData> <>t__builder;

			public GloryMemoryNetworkComponent self;

			public int teamId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GloryMemoryTeamDetailData gloryMemoryTeamDetailData;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ZoneGloryMemoryTeamDetailResp zoneGloryMemoryTeamDetailResp = default;
					ETTask<ZoneGloryMemoryTeamDetailResp> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							zoneGloryMemoryTeamDetailResp = ((ETTask<ZoneGloryMemoryTeamDetailResp>)(eTTask)).GetResult();
							num2 = ((zoneGloryMemoryTeamDetailResp != null) ? 1 : 2);
							continue;
						default:
							eTTask = ((ETTask<ZoneGloryMemoryTeamDetailResp>)(((GloryMemoryNetworkComponent)(self)).RequestGloryMemoryTeamDetail((teamId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0)))).GetAwaiter();
							if (!((ETTask<ZoneGloryMemoryTeamDetailResp>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0063;
						case 2:
							gloryMemoryTeamDetailData = null;
							break;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<GloryMemoryTeamDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<ZoneGloryMemoryTeamDetailResp>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask<ZoneGloryMemoryTeamDetailResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0063;
						case 1:
							{
								gloryMemoryTeamDetailData = GloryMemoryComponentSystem.ConvertToTeamDetailData((ZoneGloryMemoryTeamDetailResp)(zoneGloryMemoryTeamDetailResp));
								break;
							}
							IL_0063:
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
					((ETAsyncTaskMethodBuilder<GloryMemoryTeamDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<GloryMemoryTeamDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((GloryMemoryTeamDetailData)(gloryMemoryTeamDetailData));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<GloryMemoryTeamDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestAndSyncGloryMemoryBriefInfo>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GloryMemoryNetworkComponent self;

			public int grade;

			public bool withTempSlot;

			public IList<int> teamIdList;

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
					int num2 = ((num == 0) ? 1 : 6);
					ETTask<ZoneGloryMemoryBriefInfoResp> eTTask = default;
					GloryMemoryComponent gloryMemoryComponent = default;
					ZoneGloryMemoryBriefInfoResp zoneGloryMemoryBriefInfoResp = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask<ZoneGloryMemoryBriefInfoResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006b;
						case 0:
							gloryMemoryComponent = ((GloryMemoryNetworkComponent)(self)).GloryMemoryComp();
							((GloryMemoryComponent)(gloryMemoryComponent)).SyncFromBriefInfo((ZoneGloryMemoryBriefInfoResp)(zoneGloryMemoryBriefInfoResp));
							if (withTempSlot)
							{
								num2 = 3;
								continue;
							}
							goto IL_0097;
						default:
							eTTask = ((ETTask<ZoneGloryMemoryBriefInfoResp>)(((GloryMemoryNetworkComponent)(self)).RequestGloryMemoryBriefInfo((grade), ((withTempSlot ? ((byte)1) : ((byte)0))) != 0, (IList<int>)(teamIdList)))).GetAwaiter();
							if (!((ETTask<ZoneGloryMemoryBriefInfoResp>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_006b;
						case 7:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 3:
							((GloryMemoryComponent)(gloryMemoryComponent)).RebuildUnsaveTeamIdList();
							goto IL_0097;
						case 4:
							zoneGloryMemoryBriefInfoResp = ((ETTask<ZoneGloryMemoryBriefInfoResp>)(eTTask)).GetResult();
							num2 = ((zoneGloryMemoryBriefInfoResp != null) ? 0 : 7);
							continue;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<ZoneGloryMemoryBriefInfoResp>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							{
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_006b:
							num2 = 4;
							continue;
							IL_0097:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <RequestAndSyncGloryMemoryTeamDetail>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GloryMemoryNetworkComponent self;

			public int teamId;

			public bool fillVtuberChallengeFeature;

			public int vtuberIpId;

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
					int num2 = ((num != 0) ? 5 : 0);
					ETTask<ZoneGloryMemoryTeamDetailResp> eTTask = default;
					ZoneGloryMemoryTeamDetailResp zoneGloryMemoryTeamDetailResp = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<ZoneGloryMemoryTeamDetailResp>)(((GloryMemoryNetworkComponent)(self)).RequestGloryMemoryTeamDetail((teamId), ((fillVtuberChallengeFeature ? ((byte)1) : ((byte)0))) != 0, (vtuberIpId)))).GetAwaiter();
							if (!((ETTask<ZoneGloryMemoryTeamDetailResp>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0063;
						case 0:
							eTTask = (ETTask<ZoneGloryMemoryTeamDetailResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0063;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<ZoneGloryMemoryTeamDetailResp>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							flag = (byte)(0) != 0;
							break;
						case 3:
							zoneGloryMemoryTeamDetailResp = ((ETTask<ZoneGloryMemoryTeamDetailResp>)(eTTask)).GetResult();
							num2 = ((zoneGloryMemoryTeamDetailResp == null) ? 1 : 2);
							continue;
						case 2:
							{
								((GloryMemoryComponent)(((GloryMemoryNetworkComponent)(self)).GloryMemoryComp())).SyncFromTeamDetail((ZoneGloryMemoryTeamDetailResp)(zoneGloryMemoryTeamDetailResp));
								flag = (byte)(1) != 0;
								break;
							}
							IL_0063:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestGloryMemoryBackgroundStory>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int teamId;

			public GloryMemoryNetworkComponent self;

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
					int num2 = ((num != 0) ? 1 : 3);
					ETTask<NetworkResult<ZoneGloryMemoryBackgroundStoryResp>> eTTask = default;
					ZoneGloryMemoryBackgroundStoryResp zoneGloryMemoryBackgroundStoryResp = default;
					NetworkResult<ZoneGloryMemoryBackgroundStoryResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 3:
							eTTask = (ETTask<NetworkResult<ZoneGloryMemoryBackgroundStoryResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007d;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneGloryMemoryBackgroundStoryResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							zoneGloryMemoryBackgroundStoryResp = ((NetworkResult<ZoneGloryMemoryBackgroundStoryResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneGloryMemoryBackgroundStoryResp != null) ? 6 : 7);
							continue;
						case 4:
							networkResult = ((ETTask<NetworkResult<ZoneGloryMemoryBackgroundStoryResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneGloryMemoryBackgroundStoryResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 2 : 0);
							continue;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("GloryMemory"), (ZoneClientCmd)(51441669));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("TeamId={0}"), (teamId));
							ZoneGloryMemoryBackgroundStoryReq zoneGloryMemoryBackgroundStoryReq = new ZoneGloryMemoryBackgroundStoryReq();
							((ZoneGloryMemoryBackgroundStoryReq)(zoneGloryMemoryBackgroundStoryReq)).TeamId = (teamId);
							eTTask = ((ETTask<NetworkResult<ZoneGloryMemoryBackgroundStoryResp>>)(((GloryMemoryNetworkComponent)(self)).SendAsyncWithMock<ZoneGloryMemoryBackgroundStoryResp>(((uint)51441669), (IMsg)(zoneGloryMemoryBackgroundStoryReq)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneGloryMemoryBackgroundStoryResp>>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_007d;
						}
						case 0:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 6:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								((GloryMemoryComponent)(((GloryMemoryNetworkComponent)(self)).GloryMemoryComp())).SyncFromBackgroundStory((ZoneGloryMemoryBackgroundStoryResp)(zoneGloryMemoryBackgroundStoryResp));
								flag = (byte)(1) != 0;
								break;
							}
							IL_007d:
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
		private struct <RequestGloryMemoryBadgeCondition>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneGloryMemoryBadgeConditionResp> <>t__builder;

			public int badgeId;

			public GloryMemoryNetworkComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneGloryMemoryBadgeConditionResp zoneGloryMemoryBadgeConditionResp;
				try
				{
					int num2 = ((num != 0) ? 7 : 2);
					NetworkResult<ZoneGloryMemoryBadgeConditionResp> networkResult = default;
					ZoneGloryMemoryBadgeConditionResp zoneGloryMemoryBadgeConditionResp2 = default;
					ETTask<NetworkResult<ZoneGloryMemoryBadgeConditionResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							zoneGloryMemoryBadgeConditionResp = null;
							break;
						case 0:
							zoneGloryMemoryBadgeConditionResp2 = ((NetworkResult<ZoneGloryMemoryBadgeConditionResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneGloryMemoryBadgeConditionResp2 != null) ? 3 : 1);
							continue;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("GloryMemory"), (ZoneClientCmd)(51441668));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("BadgeId={0}"), (badgeId));
							ZoneGloryMemoryBadgeConditionReq zoneGloryMemoryBadgeConditionReq = new ZoneGloryMemoryBadgeConditionReq();
							((ZoneGloryMemoryBadgeConditionReq)(zoneGloryMemoryBadgeConditionReq)).BadgeId = (badgeId);
							eTTask = ((ETTask<NetworkResult<ZoneGloryMemoryBadgeConditionResp>>)(((GloryMemoryNetworkComponent)(self)).SendAsyncWithMock<ZoneGloryMemoryBadgeConditionResp>(((uint)51441668), (IMsg)(zoneGloryMemoryBadgeConditionReq)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneGloryMemoryBadgeConditionResp>>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_012d;
						}
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneGloryMemoryBadgeConditionResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneGloryMemoryBadgeConditionResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							networkResult = ((ETTask<NetworkResult<ZoneGloryMemoryBadgeConditionResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneGloryMemoryBadgeConditionResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 0 : 4);
							continue;
						case 2:
							eTTask = (ETTask<NetworkResult<ZoneGloryMemoryBadgeConditionResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012d;
						case 1:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							zoneGloryMemoryBadgeConditionResp = null;
							break;
						case 3:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								zoneGloryMemoryBadgeConditionResp = zoneGloryMemoryBadgeConditionResp2;
								break;
							}
							IL_012d:
							num2 = 6;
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
					((ETAsyncTaskMethodBuilder<ZoneGloryMemoryBadgeConditionResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<ZoneGloryMemoryBadgeConditionResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneGloryMemoryBadgeConditionResp)(zoneGloryMemoryBadgeConditionResp));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneGloryMemoryBadgeConditionResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestGloryMemoryBadgeEdit>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int teamId;

			public IList<int> badgeIdList;

			public GloryMemoryNetworkComponent self;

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
					int num2 = ((num == 0) ? 2 : 1);
					ETTask<NetworkResult<ZoneGloryMemoryBadgeEditResp>> eTTask = default;
					ZoneGloryMemoryBadgeEditReq zoneGloryMemoryBadgeEditReq = default;
					NetworkResult<ZoneGloryMemoryBadgeEditResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask = ((ETTask<NetworkResult<ZoneGloryMemoryBadgeEditResp>>)(((GloryMemoryNetworkComponent)(self)).SendAsyncWithMock<ZoneGloryMemoryBadgeEditResp>(((uint)51441667), (IMsg)(zoneGloryMemoryBadgeEditReq)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneGloryMemoryBadgeEditResp>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00c3;
						case 2:
							eTTask = (ETTask<NetworkResult<ZoneGloryMemoryBadgeEditResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c3;
						default:
							<log>5__2 = NetLogContext.For((string)("GloryMemory"), (ZoneClientCmd)(51441667));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("TeamId={0}"), (teamId));
							zoneGloryMemoryBadgeEditReq = new ZoneGloryMemoryBadgeEditReq();
							((ZoneGloryMemoryBadgeEditReq)(zoneGloryMemoryBadgeEditReq)).TeamId = (teamId);
							if (badgeIdList != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_0221;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneGloryMemoryBadgeEditResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							num2 = ((((NetworkResult<ZoneGloryMemoryBadgeEditResp>*)((nint)(&networkResult)))->Data == null) ? 9 : 8);
							continue;
						case 5:
							((RepeatedField<int>)(((ZoneGloryMemoryBadgeEditReq)(zoneGloryMemoryBadgeEditReq)).BadgeIdList)).AddRange((IEnumerable<int>)(badgeIdList));
							goto IL_0221;
						case 9:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 4:
							networkResult = ((ETTask<NetworkResult<ZoneGloryMemoryBadgeEditResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneGloryMemoryBadgeEditResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 0 : 7);
							continue;
						case 7:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 8:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00c3:
							num2 = 4;
							continue;
							IL_0221:
							num2 = 6;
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
		private struct <RequestGloryMemoryBriefInfo>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneGloryMemoryBriefInfoResp> <>t__builder;

			public int grade;

			public bool withTempSlot;

			public IList<int> teamIdList;

			public GloryMemoryNetworkComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneGloryMemoryBriefInfoResp zoneGloryMemoryBriefInfoResp;
				try
				{
					int num2 = ((num == 0) ? 8 : 0);
					ZoneGloryMemoryBriefInfoReq zoneGloryMemoryBriefInfoReq = default;
					NetworkResult<ZoneGloryMemoryBriefInfoResp> networkResult = default;
					ETTask<NetworkResult<ZoneGloryMemoryBriefInfoResp>> eTTask = default;
					ZoneGloryMemoryBriefInfoResp zoneGloryMemoryBriefInfoResp2 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							((RepeatedField<int>)(((ZoneGloryMemoryBriefInfoReq)(zoneGloryMemoryBriefInfoReq)).TeamIdList)).AddRange((IEnumerable<int>)(teamIdList));
							goto IL_0064;
						case 3:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							zoneGloryMemoryBriefInfoResp = null;
							break;
						case 1:
							networkResult = ((ETTask<NetworkResult<ZoneGloryMemoryBriefInfoResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneGloryMemoryBriefInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 7 : 3);
							continue;
						case 6:
							eTTask = ((ETTask<NetworkResult<ZoneGloryMemoryBriefInfoResp>>)(((GloryMemoryNetworkComponent)(self)).SendAsyncWithMock<ZoneGloryMemoryBriefInfoResp>(((uint)51441665), (IMsg)(zoneGloryMemoryBriefInfoReq)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneGloryMemoryBriefInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_010e;
						case 5:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							zoneGloryMemoryBriefInfoResp = null;
							break;
						case 7:
							zoneGloryMemoryBriefInfoResp2 = ((NetworkResult<ZoneGloryMemoryBriefInfoResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneGloryMemoryBriefInfoResp2 != null) ? 2 : 5);
							continue;
						default:
							<log>5__2 = NetLogContext.For((string)("GloryMemory"), (ZoneClientCmd)(51441665));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("Grade={0}, WithTempSlot={1}"), (grade), ((withTempSlot ? ((byte)1) : ((byte)0))) != 0);
							zoneGloryMemoryBriefInfoReq = new ZoneGloryMemoryBriefInfoReq();
							((ZoneGloryMemoryBriefInfoReq)(zoneGloryMemoryBriefInfoReq)).Grade = (grade);
							((ZoneGloryMemoryBriefInfoReq)(zoneGloryMemoryBriefInfoReq)).WithTempSlot = ((withTempSlot ? ((byte)1) : ((byte)0))) != 0;
							if (teamIdList != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0064;
						case 9:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneGloryMemoryBriefInfoResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneGloryMemoryBriefInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							eTTask = (ETTask<NetworkResult<ZoneGloryMemoryBriefInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010e;
						case 2:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								zoneGloryMemoryBriefInfoResp = zoneGloryMemoryBriefInfoResp2;
								break;
							}
							IL_0064:
							num2 = 6;
							continue;
							IL_010e:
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<ZoneGloryMemoryBriefInfoResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<ZoneGloryMemoryBriefInfoResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneGloryMemoryBriefInfoResp)(zoneGloryMemoryBriefInfoResp));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneGloryMemoryBriefInfoResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestGloryMemoryCellBoxEdit>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int teamId;

			public int slotId;

			public CellBoxInfoMsg cellBoxInfo;

			public GloryMemoryNetworkComponent self;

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
					int num2 = ((num != 0) ? 1 : 4);
					NetworkResult<ZoneGloryMemoryCellBoxEditResp> networkResult = default;
					ZoneGloryMemoryCellBoxEditReq zoneGloryMemoryCellBoxEditReq = default;
					ETTask<NetworkResult<ZoneGloryMemoryCellBoxEditResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num2 = ((((NetworkResult<ZoneGloryMemoryCellBoxEditResp>*)((nint)(&networkResult)))->Data == null) ? 6 : 7);
							continue;
						default:
							<log>5__2 = NetLogContext.For((string)("GloryMemory"), (ZoneClientCmd)(51441671));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("TeamId={0}, SlotId={1}"), (teamId), (slotId));
							zoneGloryMemoryCellBoxEditReq = new ZoneGloryMemoryCellBoxEditReq();
							((ZoneGloryMemoryCellBoxEditReq)(zoneGloryMemoryCellBoxEditReq)).TeamId = (teamId);
							((ZoneGloryMemoryCellBoxEditReq)(zoneGloryMemoryCellBoxEditReq)).SlotId = (slotId);
							if (cellBoxInfo != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_006a;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneGloryMemoryCellBoxEditResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							((ZoneGloryMemoryCellBoxEditReq)(zoneGloryMemoryCellBoxEditReq)).Info = (CellBoxInfoMsg)(cellBoxInfo);
							goto IL_006a;
						case 4:
							eTTask = (ETTask<NetworkResult<ZoneGloryMemoryCellBoxEditResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_025c;
						case 9:
							eTTask = ((ETTask<NetworkResult<ZoneGloryMemoryCellBoxEditResp>>)(((GloryMemoryNetworkComponent)(self)).SendAsyncWithMock<ZoneGloryMemoryCellBoxEditResp>(((uint)(51441671)), (IMsg)(zoneGloryMemoryCellBoxEditReq)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneGloryMemoryCellBoxEditResp>>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_025c;
						case 3:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 8:
							networkResult = ((ETTask<NetworkResult<ZoneGloryMemoryCellBoxEditResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneGloryMemoryCellBoxEditResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 3 : 2);
							continue;
						case 6:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 7:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								flag = (byte)(1) != 0;
								break;
							}
							IL_006a:
							num2 = 9;
							continue;
							IL_025c:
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
		private struct <RequestGloryMemoryChapterClaim>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int teamId;

			public int chapterId;

			public GloryMemoryNetworkComponent self;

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
					int num2 = ((num != 0) ? 7 : 1);
					ETTask<NetworkResult<ZoneGloryMemoryChapterClaimResp>> eTTask = default;
					NetworkResult<ZoneGloryMemoryChapterClaimResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneGloryMemoryChapterClaimResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 2:
							num2 = ((((NetworkResult<ZoneGloryMemoryChapterClaimResp>*)((nint)(&networkResult)))->Data == null) ? 0 : 3);
							continue;
						case 0:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("GloryMemory"), (ZoneClientCmd)(ExprUtility.Multiply((1757710003), (1078176851))));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("TeamId={0}, ChapterId={1}"), (teamId), (chapterId));
							ZoneGloryMemoryChapterClaimReq zoneGloryMemoryChapterClaimReq = new ZoneGloryMemoryChapterClaimReq();
							((ZoneGloryMemoryChapterClaimReq)(zoneGloryMemoryChapterClaimReq)).TeamId = (teamId);
							((ZoneGloryMemoryChapterClaimReq)(zoneGloryMemoryChapterClaimReq)).ChapterId = (chapterId);
							eTTask = ((ETTask<NetworkResult<ZoneGloryMemoryChapterClaimResp>>)(((GloryMemoryNetworkComponent)(self)).SendAsyncWithMock<ZoneGloryMemoryChapterClaimResp>(((uint)(51441673)), (IMsg)(zoneGloryMemoryChapterClaimReq)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneGloryMemoryChapterClaimResp>>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00ec;
						}
						case 5:
							networkResult = ((ETTask<NetworkResult<ZoneGloryMemoryChapterClaimResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneGloryMemoryChapterClaimResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 4 : 2);
							continue;
						case 1:
							eTTask = (ETTask<NetworkResult<ZoneGloryMemoryChapterClaimResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ec;
						case 3:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00ec:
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
		private struct <RequestGloryMemorySaveSlot>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int teamId;

			public ZoneGloryMemorySaveSlotReq.Types.Action action;

			public int replaceSlotShowPosition;

			public IList<int> slotByShowPosition;

			public GloryMemoryNetworkComponent self;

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
					int num2 = ((num != 0) ? 9 : 3);
					NetworkResult<ZoneGloryMemorySaveSlotResp> networkResult = default;
					ETTask<NetworkResult<ZoneGloryMemorySaveSlotResp>> eTTask = default;
					ZoneGloryMemorySaveSlotReq zoneGloryMemorySaveSlotReq = default;
					GloryMemoryComponent gloryMemoryComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 2:
							networkResult = ((ETTask<NetworkResult<ZoneGloryMemorySaveSlotResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneGloryMemorySaveSlotResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 11 : 0);
							continue;
						default:
							<log>5__2 = NetLogContext.For((string)("GloryMemory"), (ZoneClientCmd)(51441670));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("TeamId={0}, Action={1}"), (teamId), (ZoneGloryMemorySaveSlotReq.Types.Action)((int)action));
							zoneGloryMemorySaveSlotReq = new ZoneGloryMemorySaveSlotReq();
							((ZoneGloryMemorySaveSlotReq)(zoneGloryMemorySaveSlotReq)).TeamId = (teamId);
							((ZoneGloryMemorySaveSlotReq)(zoneGloryMemorySaveSlotReq)).Action = (ZoneGloryMemorySaveSlotReq.Types.Action)((int)action);
							((ZoneGloryMemorySaveSlotReq)(zoneGloryMemorySaveSlotReq)).ReplaceSlotShowPosition = (replaceSlotShowPosition);
							if (slotByShowPosition != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_0076;
						case 7:
							((RepeatedField<int>)(((ZoneGloryMemorySaveSlotReq)(zoneGloryMemorySaveSlotReq)).SlotByShowPosition)).AddRange((IEnumerable<int>)(slotByShowPosition));
							goto IL_0076;
						case 10:
							num2 = 8;
							continue;
						case 1:
						{
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							GloryMemoryComponent gloryMemoryComponent2 = ((GloryMemoryNetworkComponent)(self)).GloryMemoryComp();
							if (gloryMemoryComponent2 == null)
							{
								gloryMemoryComponent = gloryMemoryComponent2;
								num2 = 10;
							}
							else
							{
								gloryMemoryComponent = gloryMemoryComponent2;
								num2 = 12;
							}
							continue;
						}
						case 11:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 12:
							((GloryMemoryComponent)(gloryMemoryComponent)).InvalidateTeamDetail((teamId));
							goto case 10;
						case 6:
							eTTask = ((ETTask<NetworkResult<ZoneGloryMemorySaveSlotResp>>)(((GloryMemoryNetworkComponent)(self)).SendAsyncWithMock<ZoneGloryMemorySaveSlotResp>(((uint)(51441670)), (IMsg)(zoneGloryMemorySaveSlotReq)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneGloryMemorySaveSlotResp>>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_01b4;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneGloryMemorySaveSlotResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask<NetworkResult<ZoneGloryMemorySaveSlotResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b4;
						case 0:
							num2 = ((((NetworkResult<ZoneGloryMemorySaveSlotResp>*)((nint)(&networkResult)))->Data != null) ? 1 : 4);
							continue;
						case 8:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_01b4:
							num2 = 2;
							continue;
							IL_0076:
							num2 = 6;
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
		private struct <RequestGloryMemorySlotEditTags>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int teamId;

			public int slotId;

			public IList<string> tagList;

			public GloryMemoryNetworkComponent self;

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
					int num2 = ((num == 0) ? 8 : 6);
					NetworkResult<ZoneGloryMemorySlotEditResp> networkResult = default;
					ETTask<NetworkResult<ZoneGloryMemorySlotEditResp>> eTTask = default;
					ZoneGloryMemorySlotEditReq zoneGloryMemorySlotEditReq = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneGloryMemorySlotEditResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							<log>5__2 = NetLogContext.For((string)("GloryMemory"), (ZoneClientCmd)(51441672));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("TeamId={0}, SlotId={1}"), (teamId), (slotId));
							zoneGloryMemorySlotEditReq = new ZoneGloryMemorySlotEditReq();
							((ZoneGloryMemorySlotEditReq)(zoneGloryMemorySlotEditReq)).TeamId = (teamId);
							((ZoneGloryMemorySlotEditReq)(zoneGloryMemorySlotEditReq)).SlotId = (slotId);
							if (tagList != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_00b2;
						case 1:
							((RepeatedField<string>)(((ZoneGloryMemorySlotEditReq)(zoneGloryMemorySlotEditReq)).TagList)).AddRange((IEnumerable<string>)(tagList));
							goto IL_00b2;
						case 8:
							eTTask = (ETTask<NetworkResult<ZoneGloryMemorySlotEditResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0061;
						case 5:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 7:
							num2 = ((((NetworkResult<ZoneGloryMemorySlotEditResp>*)((nint)(&networkResult)))->Data != null) ? 0 : 5);
							continue;
						case 4:
							networkResult = ((ETTask<NetworkResult<ZoneGloryMemorySlotEditResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneGloryMemorySlotEditResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 7 : 2);
							continue;
						case 3:
							eTTask = ((ETTask<NetworkResult<ZoneGloryMemorySlotEditResp>>)(((GloryMemoryNetworkComponent)(self)).SendAsyncWithMock<ZoneGloryMemorySlotEditResp>(((uint)(51441672)), (IMsg)(zoneGloryMemorySlotEditReq)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneGloryMemorySlotEditResp>>)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0061;
						case 0:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00b2:
							num2 = 3;
							continue;
							IL_0061:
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
		private struct <RequestGloryMemoryTeamDetail>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneGloryMemoryTeamDetailResp> <>t__builder;

			public int teamId;

			public bool fillVtuberChallengeFeature;

			public int vtuberIpId;

			public GloryMemoryNetworkComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneGloryMemoryTeamDetailResp zoneGloryMemoryTeamDetailResp;
				try
				{
					int num2 = ((num == 0) ? 7 : 1);
					ETTask<NetworkResult<ZoneGloryMemoryTeamDetailResp>> eTTask = default;
					ZoneGloryMemoryTeamDetailResp zoneGloryMemoryTeamDetailResp2 = default;
					NetworkResult<ZoneGloryMemoryTeamDetailResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							eTTask = (ETTask<NetworkResult<ZoneGloryMemoryTeamDetailResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0159;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("GloryMemory"), (ZoneClientCmd)(51441666));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("TeamId={0}"), (teamId));
							ZoneGloryMemoryTeamDetailReq zoneGloryMemoryTeamDetailReq = new ZoneGloryMemoryTeamDetailReq();
							((ZoneGloryMemoryTeamDetailReq)(zoneGloryMemoryTeamDetailReq)).TeamId = (teamId);
							((ZoneGloryMemoryTeamDetailReq)(zoneGloryMemoryTeamDetailReq)).FillVtuberChallengeFeature = ((fillVtuberChallengeFeature ? ((byte)1) : ((byte)0))) != 0;
							((ZoneGloryMemoryTeamDetailReq)(zoneGloryMemoryTeamDetailReq)).VtuberIpId = (vtuberIpId);
							eTTask = ((ETTask<NetworkResult<ZoneGloryMemoryTeamDetailResp>>)(((GloryMemoryNetworkComponent)(self)).SendAsyncWithMock<ZoneGloryMemoryTeamDetailResp>(((uint)51441666), (IMsg)(zoneGloryMemoryTeamDetailReq)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneGloryMemoryTeamDetailResp>>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0159;
						}
						case 0:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							zoneGloryMemoryTeamDetailResp = null;
							break;
						case 2:
							zoneGloryMemoryTeamDetailResp2 = ((NetworkResult<ZoneGloryMemoryTeamDetailResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneGloryMemoryTeamDetailResp2 != null) ? 4 : 0);
							continue;
						case 6:
							networkResult = ((ETTask<NetworkResult<ZoneGloryMemoryTeamDetailResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneGloryMemoryTeamDetailResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 3 : 2);
							continue;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneGloryMemoryTeamDetailResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneGloryMemoryTeamDetailResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							zoneGloryMemoryTeamDetailResp = null;
							break;
						case 4:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								zoneGloryMemoryTeamDetailResp = zoneGloryMemoryTeamDetailResp2;
								break;
							}
							IL_0159:
							num2 = 6;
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
					((ETAsyncTaskMethodBuilder<ZoneGloryMemoryTeamDetailResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<ZoneGloryMemoryTeamDetailResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneGloryMemoryTeamDetailResp)(zoneGloryMemoryTeamDetailResp));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneGloryMemoryTeamDetailResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SendAsyncWithMock>d__16<TResp> : IAsyncStateMachine where TResp : class, IMsg
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<NetworkResult<TResp>> <>t__builder;

			public GloryMemoryNetworkComponent self;

			public uint cmdId;

			public IMsg message;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				NetworkResult<TResp> result;
				try
				{
					ETTask<NetworkResult<TResp>> awaiter;
					if (num != 0)
					{
						awaiter = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>().SendAsync<TResp>(cmdId, message, (byte)(1) != 0, -652000555, -1).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = (ETTask<NetworkResult<TResp>>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					result = awaiter.GetResult();
				}
				catch (Exception exception)
				{
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>t__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[EntitySystem]
		private static void Reset(this GloryMemoryNetworkComponent self)
		{
		}

		[AsyncStateMachine(typeof(<RequestGloryMemoryBriefInfo>d__1))]
		public unsafe static ETTask<ZoneGloryMemoryBriefInfoResp> RequestGloryMemoryBriefInfo(this GloryMemoryNetworkComponent self, int grade, bool withTempSlot, IList<int> teamIdList = null)
		{
			<RequestGloryMemoryBriefInfo>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneGloryMemoryBriefInfoResp>.Create();
			obj.self = self;
			obj.grade = grade;
			obj.withTempSlot = withTempSlot;
			obj.teamIdList = teamIdList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneGloryMemoryBriefInfoResp>*)((nint)(&obj.<>t__builder)))->Start(ref *(GloryMemoryNetworkComponentSystem.<RequestGloryMemoryBriefInfo>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ZoneGloryMemoryBriefInfoResp>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestAndSyncGloryMemoryBriefInfo>d__2))]
		public unsafe static ETTask<bool> RequestAndSyncGloryMemoryBriefInfo(this GloryMemoryNetworkComponent self, int grade, bool withTempSlot, IList<int> teamIdList = null)
		{
			<RequestAndSyncGloryMemoryBriefInfo>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.grade = grade;
			obj.withTempSlot = withTempSlot;
			obj.teamIdList = teamIdList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GloryMemoryNetworkComponentSystem.<RequestAndSyncGloryMemoryBriefInfo>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestAndConvertGloryMemoryBriefInfo>d__3))]
		public unsafe static ETTask<List<GloryMemoryTeamBriefData>> RequestAndConvertGloryMemoryBriefInfo(this GloryMemoryNetworkComponent self, int grade, bool withTempSlot, IList<int> teamIdList = null)
		{
			<RequestAndConvertGloryMemoryBriefInfo>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<List<GloryMemoryTeamBriefData>>.Create();
			obj.self = self;
			obj.grade = grade;
			obj.withTempSlot = withTempSlot;
			obj.teamIdList = teamIdList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<List<GloryMemoryTeamBriefData>>*)((nint)(&obj.<>t__builder)))->Start(ref *(GloryMemoryNetworkComponentSystem.<RequestAndConvertGloryMemoryBriefInfo>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<List<GloryMemoryTeamBriefData>>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestGloryMemoryTeamDetail>d__4))]
		public unsafe static ETTask<ZoneGloryMemoryTeamDetailResp> RequestGloryMemoryTeamDetail(this GloryMemoryNetworkComponent self, int teamId, bool fillVtuberChallengeFeature = false, int vtuberIpId = 0)
		{
			<RequestGloryMemoryTeamDetail>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneGloryMemoryTeamDetailResp>.Create();
			obj.self = self;
			obj.teamId = teamId;
			obj.fillVtuberChallengeFeature = fillVtuberChallengeFeature;
			obj.vtuberIpId = vtuberIpId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneGloryMemoryTeamDetailResp>*)((nint)(&obj.<>t__builder)))->Start(ref *(GloryMemoryNetworkComponentSystem.<RequestGloryMemoryTeamDetail>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ZoneGloryMemoryTeamDetailResp>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestAndSyncGloryMemoryTeamDetail>d__5))]
		public unsafe static ETTask<bool> RequestAndSyncGloryMemoryTeamDetail(this GloryMemoryNetworkComponent self, int teamId, bool fillVtuberChallengeFeature = false, int vtuberIpId = 0)
		{
			<RequestAndSyncGloryMemoryTeamDetail>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.teamId = teamId;
			obj.fillVtuberChallengeFeature = fillVtuberChallengeFeature;
			obj.vtuberIpId = vtuberIpId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GloryMemoryNetworkComponentSystem.<RequestAndSyncGloryMemoryTeamDetail>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestAndConvertGloryMemoryTeamDetail>d__6))]
		public unsafe static ETTask<GloryMemoryTeamDetailData> RequestAndConvertGloryMemoryTeamDetail(this GloryMemoryNetworkComponent self, int teamId)
		{
			<RequestAndConvertGloryMemoryTeamDetail>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<GloryMemoryTeamDetailData>.Create();
			obj.self = self;
			obj.teamId = teamId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<GloryMemoryTeamDetailData>*)((nint)(&obj.<>t__builder)))->Start(ref *(GloryMemoryNetworkComponentSystem.<RequestAndConvertGloryMemoryTeamDetail>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<GloryMemoryTeamDetailData>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestGloryMemoryBadgeEdit>d__7))]
		public unsafe static ETTask<bool> RequestGloryMemoryBadgeEdit(this GloryMemoryNetworkComponent self, int teamId, IList<int> badgeIdList)
		{
			<RequestGloryMemoryBadgeEdit>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.teamId = teamId;
			obj.badgeIdList = badgeIdList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GloryMemoryNetworkComponentSystem.<RequestGloryMemoryBadgeEdit>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestGloryMemoryBadgeCondition>d__8))]
		public unsafe static ETTask<ZoneGloryMemoryBadgeConditionResp> RequestGloryMemoryBadgeCondition(this GloryMemoryNetworkComponent self, int badgeId)
		{
			<RequestGloryMemoryBadgeCondition>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneGloryMemoryBadgeConditionResp>.Create();
			obj.self = self;
			obj.badgeId = badgeId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneGloryMemoryBadgeConditionResp>*)((nint)(&obj.<>t__builder)))->Start(ref *(GloryMemoryNetworkComponentSystem.<RequestGloryMemoryBadgeCondition>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ZoneGloryMemoryBadgeConditionResp>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestGloryMemoryBackgroundStory>d__9))]
		public unsafe static ETTask<bool> RequestGloryMemoryBackgroundStory(this GloryMemoryNetworkComponent self, int teamId)
		{
			<RequestGloryMemoryBackgroundStory>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.teamId = teamId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GloryMemoryNetworkComponentSystem.<RequestGloryMemoryBackgroundStory>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestGloryMemoryChapterClaim>d__10))]
		public unsafe static ETTask<bool> RequestGloryMemoryChapterClaim(this GloryMemoryNetworkComponent self, int teamId, int chapterId)
		{
			<RequestGloryMemoryChapterClaim>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.teamId = teamId;
			obj.chapterId = chapterId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GloryMemoryNetworkComponentSystem.<RequestGloryMemoryChapterClaim>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnsureBackgroundStoryAsync>d__11))]
		public unsafe static ETTask<bool> EnsureBackgroundStoryAsync(this GloryMemoryNetworkComponent self, int teamId)
		{
			<EnsureBackgroundStoryAsync>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.teamId = teamId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GloryMemoryNetworkComponentSystem.<EnsureBackgroundStoryAsync>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnsureTeamDetailAsync>d__12))]
		public unsafe static ETTask<bool> EnsureTeamDetailAsync(this GloryMemoryNetworkComponent self, int teamId, bool fillVtuberChallengeFeature = false, int vtuberIpId = 0)
		{
			<EnsureTeamDetailAsync>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.teamId = teamId;
			obj.fillVtuberChallengeFeature = fillVtuberChallengeFeature;
			obj.vtuberIpId = vtuberIpId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GloryMemoryNetworkComponentSystem.<EnsureTeamDetailAsync>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestGloryMemorySaveSlot>d__13))]
		public unsafe static ETTask<bool> RequestGloryMemorySaveSlot(this GloryMemoryNetworkComponent self, int teamId, ZoneGloryMemorySaveSlotReq.Types.Action action, int replaceSlotShowPosition, IList<int> slotByShowPosition = null)
		{
			<RequestGloryMemorySaveSlot>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.teamId = teamId;
			obj.action = action;
			obj.replaceSlotShowPosition = replaceSlotShowPosition;
			obj.slotByShowPosition = slotByShowPosition;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GloryMemoryNetworkComponentSystem.<RequestGloryMemorySaveSlot>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestGloryMemoryCellBoxEdit>d__14))]
		public unsafe static ETTask<bool> RequestGloryMemoryCellBoxEdit(this GloryMemoryNetworkComponent self, int teamId, int slotId, CellBoxInfoMsg cellBoxInfo)
		{
			<RequestGloryMemoryCellBoxEdit>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.teamId = teamId;
			obj.slotId = slotId;
			obj.cellBoxInfo = cellBoxInfo;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GloryMemoryNetworkComponentSystem.<RequestGloryMemoryCellBoxEdit>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestGloryMemorySlotEditTags>d__15))]
		public unsafe static ETTask<bool> RequestGloryMemorySlotEditTags(this GloryMemoryNetworkComponent self, int teamId, int slotId, IList<string> tagList)
		{
			<RequestGloryMemorySlotEditTags>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.teamId = teamId;
			obj.slotId = slotId;
			obj.tagList = tagList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GloryMemoryNetworkComponentSystem.<RequestGloryMemorySlotEditTags>d__15*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SendAsyncWithMock>d__16<>))]
		internal static ETTask<NetworkResult<TResp>> SendAsyncWithMock<TResp>(this GloryMemoryNetworkComponent self, uint cmdId, IMsg message) where TResp : class, IMsg
		{
			<SendAsyncWithMock>d__16<TResp> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<NetworkResult<TResp>>.Create();
			stateMachine.self = self;
			stateMachine.cmdId = cmdId;
			stateMachine.message = message;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}
	}
}
