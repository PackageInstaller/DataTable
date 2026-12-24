namespace VGame.Function
{
	[FriendOf(typeof(PVPArenaComponent))]
	public static class PVPPeakComponentSystem
	{
		public class PVPPeakComponentAwakeSystem : AwakeSystem<PVPPeakComponent>
		{
			protected override void Awake(PVPPeakComponent self)
			{
				Log.Info((string)("[PeakPVP] Awake"));
			}
		}

		public class PVPPeakComponentDestroySystem : DestroySystem<PVPPeakComponent>
		{
			protected override void Destroy(PVPPeakComponent self)
			{
				Log.Info((string)("[PeakPVP] Destroy"));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SetGloryMemory>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVPPeakComponent self;

			public int teamId;

			public int slot;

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
					int num2 = ((num == 0) ? 1 : 5);
					ETTask<NetworkResult<ZoneLadderSetGloryMemoryResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
						{
							NetworkResult<ZoneLadderSetGloryMemoryResp> networkResult = ((ETTask<NetworkResult<ZoneLadderSetGloryMemoryResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneLadderSetGloryMemoryResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 4 : 0);
							continue;
						}
						default:
						{
							PVPArenaComponent pVPArenaComponent = ((Entity)(self)).GetParent<PVPArenaComponent>();
							Log.Info((string)(ZString.Format((string)("[PeakPVP] SetGloryMemory id={0} slot={1}"), (teamId), (slot))));
							ZoneLadderSetGloryMemoryReq zoneLadderSetGloryMemoryReq = new ZoneLadderSetGloryMemoryReq();
							((ZoneLadderSetGloryMemoryReq)(zoneLadderSetGloryMemoryReq)).TeamId = (teamId);
							((ZoneLadderSetGloryMemoryReq)(zoneLadderSetGloryMemoryReq)).SlotId = (slot);
							ZoneLadderSetGloryMemoryReq zoneLadderSetGloryMemoryReq2 = zoneLadderSetGloryMemoryReq;
							eTTask = ((ETTask<NetworkResult<ZoneLadderSetGloryMemoryResp>>)(((NetworkComponent)(((Entity)(((Entity)(pVPArenaComponent)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneLadderSetGloryMemoryResp>(((uint)(51462145)), (IMsg)(zoneLadderSetGloryMemoryReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneLadderSetGloryMemoryResp>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_018a;
						}
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneLadderSetGloryMemoryResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							flag = (byte)(1) != 0;
							break;
						case 1:
							eTTask = (ETTask<NetworkResult<ZoneLadderSetGloryMemoryResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018a;
						case 4:
							{
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							IL_018a:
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

		public static void NotifyEntryReady(this PVPPeakComponent self)
		{
			PVPPeakComponentSystem.PublishEvent<PVPPeakEntryReadyEvent>((PVPPeakComponent)(self), (new PVPPeakEntryReadyEvent
			{
				RankScore = ((PVPPeakComponent)(self)).RankScore,
				RankTier = ((PVPPeakComponent)(self)).RankTier,
				SeasonId = ((PVPPeakComponent)(self)).SeasonId
			}));
		}

		public static void SelectTeam(this PVPPeakComponent self, List<int> teamCharacterIds)
		{
			int num = 3;
			object obj3 = default;
			object obj = default;
			int num2 = default;
			List<int> list = default;
			PVPPeakComponent pVPPeakComponent = default;
			while (true)
			{
				object obj2;
				int num3;
				PVPPeakComponent pVPPeakComponent2;
				List<int> list2;
				switch (num)
				{
				case 2:
					obj2 = obj3;
					num3 = 0;
					goto IL_008e;
				default:
					if (teamCharacterIds == null)
					{
						obj3 = "[PeakPVP] SelectTeam count={0}";
						num = 2;
					}
					else
					{
						obj3 = "[PeakPVP] SelectTeam count={0}";
						num = 0;
					}
					break;
				case 0:
					obj2 = obj3;
					num3 = teamCharacterIds.Count;
					goto IL_008e;
				case 4:
					Log.Info((string)(ZString.Format((string)(obj), (num2))));
					pVPPeakComponent2 = self;
					list2 = teamCharacterIds;
					if (list2 == null)
					{
						list = list2;
						pVPPeakComponent = pVPPeakComponent2;
						num = 5;
						break;
					}
					goto IL_00ab;
				case 5:
					pVPPeakComponent2 = pVPPeakComponent;
					list2 = new List<int>();
					goto IL_00ab;
				case 1:
					{
						((PVPPeakComponent)(pVPPeakComponent)).SelectedTeamCharacterIds = (List<int>)(list);
						PVPPeakComponentSystem.PublishEvent<PVPPeakTeamSelectedEvent>((PVPPeakComponent)(self), (new PVPPeakTeamSelectedEvent
						{
							TeamCharacterIds = ((PVPPeakComponent)(self)).SelectedTeamCharacterIds
						}));
						return;
					}
					IL_008e:
					num2 = num3;
					obj = obj2;
					num = 4;
					break;
					IL_00ab:
					list = list2;
					pVPPeakComponent = pVPPeakComponent2;
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<SetGloryMemory>d__4))]
		public unsafe static ETTask<bool> SetGloryMemory(this PVPPeakComponent self, int teamId, int slot)
		{
			<SetGloryMemory>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.teamId = teamId;
			obj.slot = slot;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPPeakComponentSystem.<SetGloryMemory>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void OnRankUpdated(this PVPPeakComponent self, int oldScore, int newScore, int rankTier, bool isPromoted, bool isDemoted)
		{
			((PVPPeakComponent)(self)).RankScore = (newScore);
			((PVPPeakComponent)(self)).RankTier = (rankTier);
			Log.Info((string)(ZString.Format((string)("[PeakPVP] RankUpdated {0}→{1} tier={2}"), (oldScore), (newScore), (rankTier))));
			PVPPeakComponentSystem.PublishEvent<PVPPeakRankUpdatedEvent>((PVPPeakComponent)(self), (new PVPPeakRankUpdatedEvent
			{
				OldScore = oldScore,
				NewScore = newScore,
				RankTier = rankTier,
				IsPromoted = isPromoted,
				IsDemoted = isDemoted
			}));
		}

		private static void PublishEvent<T>(this PVPPeakComponent self, T evt) where T : struct
		{
			PVPArenaComponent pVPArenaComponent = ((Entity)(self)).GetParent<PVPArenaComponent>();
			EventSystem eventSystem = Singleton<EventSystem>.Instance;
			Scene scene = ((Entity)(pVPArenaComponent)).ClientScene();
			TraceRt.ViewEnter((8232568));
			eventSystem.Publish(scene, evt);
			TraceRt.ViewExit();
		}
	}
}
