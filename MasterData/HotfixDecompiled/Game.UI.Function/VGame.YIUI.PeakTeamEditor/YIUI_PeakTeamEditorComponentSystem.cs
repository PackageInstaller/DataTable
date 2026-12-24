namespace VGame.YIUI.PeakTeamEditor
{
	[FriendOf(typeof(YIUI_PeakTeamEditorComponent))]
	public static class YIUI_PeakTeamEditorComponentSystem
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass44_0
		{
			public int slotKey;

			internal bool <FindSlotDetailByKey>b__0(GloryMemorySlotDetailData s)
			{
				return s.ThirdKey == slotKey;
			}

			internal bool <FindSlotDetailByKey>b__1(GloryMemorySlotDetailData s)
			{
				return s.ShowPosition == slotKey;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass45_0
		{
			public int prefTeamId;

			public int prefSlotId;

			internal bool <TryPickDefaultTeam>b__0(GloryMemoryTeamBriefData t)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return YIUI_PeakTeamEditorComponentSystem.HasSlot((GloryMemoryTeamBriefData)(t));
					case 2:
						return (byte)(0) != 0;
					}
					num = ((t.TeamId == prefTeamId) ? 0 : 2);
				}
			}

			internal bool <TryPickDefaultTeam>b__1(GloryMemorySlotBriefData s)
			{
				return s.SlotId == prefSlotId;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ApplyConfirmedTeamAsync>d__41 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public YIUI_PeakTeamEditorComponent self;

			public int teamId;

			public int slotId;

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
					int num2 = ((num == 0) ? 4 : 1);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							self.TeamID = teamId;
							self.SlotID = slotId;
							eTTask = ((ETTask<bool>)(((YIUI_PeakTeamEditorComponent)(self)).ApplySelectedTeamToDungeon((teamId), (slotId)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_020e;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ce;
						case 9:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 7 : 6);
							continue;
						default:
							num2 = ((num == (1)) ? 8 : 0);
							continue;
						case 6:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_020e;
						case 0:
							eTTask = ((ETTask<bool>)(YIUI_PeakTeamEditorComponentSystem.SyncSelectedTeamToRoomIfNeeded((YIUI_PeakTeamEditorComponent)(self), (teamId), (slotId)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00ce;
						case 3:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_020e:
							num2 = 3;
							continue;
							IL_00ce:
							num2 = 9;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ApplySelectedTeamToDungeon>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public YIUI_PeakTeamEditorComponent self;

			public int teamId;

			public int slotId;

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
					int num2 = ((num != 0) ? 3 : 10);
					GloryMemorySlotDetailData gloryMemorySlotDetailData = default;
					Scene scene = default;
					DungeonComponent dungeonComponent = default;
					object obj = default;
					ETTask<GloryMemorySlotDetailData> eTTask = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 7:
							obj2 = null;
							goto IL_020b;
						case 1:
							if (gloryMemorySlotDetailData.CellBox == null)
							{
								goto IL_00cc;
							}
							num2 = 2;
							continue;
						case 2:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								num2 = 7;
							}
							else
							{
								scene = clientScene;
								num2 = 11;
							}
							continue;
						}
						case 9:
							dungeonComponent = (DungeonComponent)obj;
							num2 = ((dungeonComponent != null) ? 8 : 6);
							continue;
						case 6:
							flag = (byte)(0) != 0;
							break;
						case 4:
							gloryMemorySlotDetailData = ((ETTask<GloryMemorySlotDetailData>)(eTTask)).GetResult();
							if (gloryMemorySlotDetailData != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_00cc;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							eTTask = (ETTask<GloryMemorySlotDetailData>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010b;
						case 5:
							flag = (byte)(0) != 0;
							break;
						case 11:
							obj2 = ((Entity)(scene)).DungeonComp();
							goto IL_020b;
						default:
							eTTask = ((ETTask<GloryMemorySlotDetailData>)(YIUI_PeakTeamEditorComponentSystem.GetTeamSlotDetailInfo((YIUI_PeakTeamEditorComponent)(self), (teamId), (slotId), (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask<GloryMemorySlotDetailData>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_010b;
						case 8:
							{
								((DungeonComponent)(dungeonComponent)).SetDungeonTeamData((DungeonTeamData)(new DungeonTeamData
								{
									SaveData = ServerDataConverter.GetTeamSaveData((CellBoxInfoMsg)(((CellBoxTeamInfo)(gloryMemorySlotDetailData.CellBox)).Info), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ESaveDataSource)(2)),
									ExtraBuildData = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(((CellBoxTeamInfo)(gloryMemorySlotDetailData.CellBox)).TeamExtraBuildData))
								}), (((byte)(1))) != 0);
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_020b:
							obj = obj2;
							num2 = 9;
							continue;
							IL_010b:
							num2 = 4;
							continue;
							IL_00cc:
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
		private struct <EnsureBalanceAsync>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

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
					int num2 = ((num == 0) ? 3 : 7);
					ETTask<bool> eTTask = default;
					PVPArenaComponent pVPArenaComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((ETTask<bool>)(eTTask)).GetResult();
							goto IL_016c;
						default:
							pVPArenaComponent = YIUI_PeakTeamEditorComponentSystem.Arena();
							if (pVPArenaComponent != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_00c0;
						case 6:
							eTTask = ((ETTask<bool>)(((PVPArenaComponent)(pVPArenaComponent)).TrySwitchPhase((EPVPArenaPhase)(5)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_014f;
						case 8:
							if (pVPArenaComponent.CurrentPhase == EPVPArenaPhase.None)
							{
								num2 = 6;
								continue;
							}
							goto IL_016c;
						case 5:
							if (((PVPArenaComponent)(pVPArenaComponent)).TeamSaveData == null)
							{
								goto IL_00c0;
							}
							num2 = 8;
							continue;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							flag = (byte)(0) != 0;
							break;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014f;
						case 2:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_016c:
							num2 = 2;
							continue;
							IL_00c0:
							num2 = 4;
							continue;
							IL_014f:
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
		private struct <EnsureDefaultGloryMemoryAsync>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public YIUI_PeakTeamEditorComponent self;

			private int <teamId>5__2;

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
					int num2 = ((num == 0) ? 1 : 10);
					ETTask<bool> eTTask = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							eTTask = ((ETTask<bool>)(((YIUI_PeakTeamEditorComponent)(self)).LoadTeamBriefInfoAsync())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_02b7;
						case 5:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0125;
						case 6:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 8 : 7);
							continue;
						case 7:
							flag = (byte)(0) != 0;
							break;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 9 : 5);
							continue;
						case 12:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 11 : 2);
							continue;
						case 0:
							flag = (byte)(1) != 0;
							break;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							flag = (byte)(0) != 0;
							break;
						case 11:
							num2 = ((!YIUI_PeakTeamEditorComponentSystem.TryPickDefaultTeam((List<GloryMemoryTeamBriefData>)(YIUI_PeakTeamEditorComponentSystem.GetGloryMemoryBriefList()), out <teamId>5__2, out num3)) ? 0 : 13);
							continue;
						case 13:
							eTTask = ((ETTask<bool>)(YIUI_PeakTeamEditorComponentSystem.ApplyConfirmedTeamAsync((YIUI_PeakTeamEditorComponent)(self), (<teamId>5__2), (num3)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0125;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02b7;
						case 8:
							{
								UnityEngine.Debug.Log(($"EnsureDefaultGloryMemoryAsync {<teamId>5__2}"));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0125:
							num2 = 6;
							continue;
							IL_02b7:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnsureLadderAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					PVPArenaComponent pVPArenaComponent = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							pVPArenaComponent = YIUI_PeakTeamEditorComponentSystem.Arena();
							if (pVPArenaComponent == null)
							{
								break;
							}
							num2 = 1;
							continue;
						case 1:
							if (pVPArenaComponent.CurrentPhase != (EPVPArenaPhase)ExprUtility.Xor((-2121671537), (-2121671549)))
							{
								num2 = 5;
								continue;
							}
							break;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cd;
						case 5:
							eTTask = ((ETTask)(((PVPArenaComponent)(pVPArenaComponent)).SwitchPhase((EPVPArenaPhase)(ExprUtility.Xor((-2121671537), (-2121671549)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00cd;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00cd:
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
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <EnsureRoomAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public YIUI_PeakTeamEditorComponent self;

			private PVPArenaComponent <arena>5__2;

			private PVPInviteComponent <invite>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 0);
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					bool flag2 = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							<arena>5__2 = YIUI_PeakTeamEditorComponentSystem.Arena();
							if (<arena>5__2 == null)
							{
								goto end_IL_0030;
							}
							num2 = 4;
							continue;
						case 4:
							if (<arena>5__2.CurrentPhase != (EPVPArenaPhase)(11))
							{
								num2 = 7;
								continue;
							}
							goto IL_01d8;
						case 8:
							self.RoomCreating = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						default:
							if ((uint)ExprUtility.Subtract((num), (1)) > (uint)3)
							{
								num2 = 9;
								continue;
							}
							break;
						case 1:
							if (self.RoomCreating)
							{
								goto end_IL_0030;
							}
							num2 = 8;
							continue;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto IL_01d8;
						case 7:
							eTTask = ((ETTask)(((PVPArenaComponent)(<arena>5__2)).SwitchPhase((EPVPArenaPhase)(11)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00cd;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cd;
						case 6:
							{
								<invite>5__3 = ((PVPArenaComponent)(<arena>5__2)).InviteComp();
								if (<invite>5__3 != null)
								{
									num2 = 1;
									continue;
								}
								goto end_IL_0030;
							}
							IL_00cd:
							num2 = 2;
							continue;
							IL_01d8:
							num2 = 6;
							continue;
						}
						try
						{
							num2 = 6;
							while (true)
							{
								bool flag;
								switch (num2)
								{
								case 7:
									num = (<>1__state = 1);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 17:
									eTTask2 = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_048f;
								default:
									num2 = (num - (1)) switch
									{
										2 => 12, 
										0 => 17, 
										1 => 14, 
										3 => 1, 
										_ => 20, 
									};
									continue;
								case 1:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_02e2;
								case 15:
									eTTask2 = ((ETTask<bool>)(((PVPInviteComponent)(<invite>5__3)).RequestRoomInfo())).GetAwaiter();
									if (!((ETTask<bool>)(eTTask2)).IsCompleted)
									{
										num2 = 7;
										continue;
									}
									goto IL_048f;
								case 5:
									flag2 = (byte)(0) != 0;
									if (((PVPInviteComponent)(<invite>5__3)).RoomId == 0L)
									{
										num2 = 18;
										continue;
									}
									goto IL_0314;
								case 0:
									Log.LogInfo((string)("[PVPResume][Prepare] 本地房间已失效，清状态后重建"));
									((PVPInviteComponent)(<invite>5__3)).ClearRoomState();
									goto IL_032c;
								case 3:
									eTTask = ((ETTask)(((PVPInviteComponent)(<invite>5__3)).NormalizeStaleReady())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 19;
										continue;
									}
									goto IL_02e2;
								case 9:
									((ETTask)(eTTask)).GetResult();
									goto IL_072a;
								case 2:
									num = (<>1__state = 3);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 10:
									eTTask = ((ETTask)(((PVPInviteComponent)(<invite>5__3)).GenerateInviteCode((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_0712;
								case 12:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0712;
								case 4:
									num = (<>1__state = 2);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 8:
									((ETTask)(eTTask)).GetResult();
									flag2 = ((PVPInviteComponent)(<invite>5__3)).RoomId > (ulong)(0);
									Log.LogInfo((string)("[PVPResume][Prepare] EnsureRoom created={0} roomId={1} isOwner={2}"), ((flag2 ? ((byte)1) : ((byte)0))) != 0, (((PVPInviteComponent)(<invite>5__3)).RoomId), ((((PVPInviteComponent)(<invite>5__3)).IsOwner ? ((byte)1) : ((byte)0))) != 0);
									goto IL_0314;
								case 11:
									if (((PVPInviteComponent)(<invite>5__3)).RoomId == 0L)
									{
										break;
									}
									if (flag2)
									{
										num2 = 10;
										continue;
									}
									goto IL_072a;
								case 19:
									num = (<>1__state = ExprUtility.Add((2018297415), (-2018297411)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 14:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0320;
								case 18:
									eTTask = ((ETTask)(((PVPInviteComponent)(<invite>5__3)).CreateRoom((ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 4;
										continue;
									}
									goto IL_0320;
								case 20:
									flag = ((PVPInviteComponent)(<invite>5__3)).RoomId > (ulong)ExprUtility.Multiply((-1691519837), (0));
									if (flag)
									{
										num2 = 15;
										continue;
									}
									goto IL_06bd;
								case 13:
									flag = (((ETTask<bool>)(eTTask2)).GetResult() ? 1 : 0) == 0;
									goto IL_06bd;
								case 16:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_0314:
									num2 = 11;
									continue;
									IL_06bd:
									if (flag)
									{
										num2 = 0;
										continue;
									}
									goto IL_032c;
									IL_0320:
									num2 = 8;
									continue;
									IL_02e2:
									num2 = 16;
									continue;
									IL_0712:
									num2 = 9;
									continue;
									IL_072a:
									num2 = 3;
									continue;
									IL_032c:
									num2 = 5;
									continue;
									IL_048f:
									num2 = 13;
									continue;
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
									self.RoomCreating = (byte)(0) != 0;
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
						break;
						continue;
						end_IL_0030:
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
					<arena>5__2 = null;
					<invite>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<arena>5__2 = null;
				<invite>5__3 = null;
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
		private struct <GetTeamSlotDetailInfo>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData> <>t__builder;

			public int teamId;

			public int slotId;

			public bool allowFallback;

			private GloryMemoryComponent <glory>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GloryMemorySlotDetailData gloryMemorySlotDetailData;
				try
				{
					int num2 = ((num != 0) ? 20 : 12);
					GloryMemorySlotDetailData gloryMemorySlotDetailData2 = default;
					GloryMemoryTeamDetailData gloryMemoryTeamDetailData = default;
					object obj3 = default;
					ref <GetTeamSlotDetailInfo>d__43 reference2 = default;
					Scene scene = default;
					ETTask<bool> eTTask = default;
					GloryMemoryNetworkComponent gloryMemoryNetworkComponent = default;
					ref <GetTeamSlotDetailInfo>d__43 reference3 = default;
					object obj4 = default;
					object obj = default;
					while (true)
					{
						ref <GetTeamSlotDetailInfo>d__43 reference;
						object obj2;
						object obj5;
						switch (num2)
						{
						case 4:
							gloryMemorySlotDetailData2 = YIUI_PeakTeamEditorComponentSystem.FindSlotDetailByKey((List<GloryMemorySlotDetailData>)(gloryMemoryTeamDetailData.SlotList), (slotId));
							num2 = ((gloryMemorySlotDetailData2 == null) ? 6 : 10);
							continue;
						case 8:
							gloryMemorySlotDetailData = null;
							break;
						case 3:
							gloryMemorySlotDetailData = null;
							break;
						case 15:
							if (!((GloryMemoryComponent)(<glory>5__2)).HasTeamDetailData((teamId)))
							{
								num2 = 7;
								continue;
							}
							goto IL_021b;
						case 18:
							gloryMemorySlotDetailData = null;
							break;
						case 9:
							gloryMemoryTeamDetailData = ((GloryMemoryComponent)(<glory>5__2)).GetTeamDetailDataById((teamId));
							obj3 = gloryMemoryTeamDetailData?.SlotList;
							num2 = 17;
							continue;
						case 19:
							reference = ref reference2;
							obj2 = ((Entity)(scene)).GloryMemoryComp();
							goto IL_035d;
						case 17:
							num2 = ((obj3 == null) ? 18 : 4);
							continue;
						case 2:
							eTTask = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(gloryMemoryNetworkComponent)).RequestAndSyncGloryMemoryTeamDetail((teamId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f6;
						case 11:
							reference3.<glory>5__2 = (GloryMemoryComponent)obj4;
							num2 = ((<glory>5__2 == null) ? 3 : 15);
							continue;
						case 5:
							obj5 = YIUI_PeakTeamEditorComponentSystem.FindMaxPointSlotDetail((List<GloryMemorySlotDetailData>)(gloryMemoryTeamDetailData.SlotList));
							goto IL_037b;
						case 6:
							if (allowFallback)
							{
								num2 = 5;
								continue;
							}
							obj5 = null;
							goto IL_037b;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 16:
							gloryMemorySlotDetailData = null;
							break;
						case 14:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 8;
								continue;
							}
							goto IL_021b;
						case 7:
							gloryMemoryNetworkComponent = ((GloryMemoryComponent)(<glory>5__2)).NetworkComp();
							num2 = ((gloryMemoryNetworkComponent != null) ? 2 : 16);
							continue;
						case 10:
							gloryMemorySlotDetailData = gloryMemorySlotDetailData2;
							break;
						default:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								reference2 = ref this;
								num2 = 1;
							}
							else
							{
								scene = clientScene;
								reference2 = ref this;
								num2 = 19;
							}
							continue;
						}
						case 1:
							reference = ref reference2;
							obj2 = null;
							goto IL_035d;
						case 12:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f6;
						case 13:
							{
								gloryMemorySlotDetailData = (GloryMemorySlotDetailData)obj;
								break;
							}
							IL_035d:
							obj4 = obj2;
							reference3 = ref reference;
							num2 = 11;
							continue;
							IL_037b:
							obj = obj5;
							num2 = 13;
							continue;
							IL_021b:
							num2 = 9;
							continue;
							IL_00f6:
							num2 = 14;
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
					<glory>5__2 = null;
					((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<glory>5__2 = null;
				((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((GloryMemorySlotDetailData)(gloryMemorySlotDetailData));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadTeamBriefInfoAsync>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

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
					int num2 = ((num != 0) ? 3 : 1);
					GloryMemoryComponent gloryMemoryComponent = default;
					ETTask<bool> eTTask = default;
					Scene scene = default;
					GloryMemoryNetworkComponent gloryMemoryNetworkComponent = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 2:
							obj = ((GloryMemoryComponent)(gloryMemoryComponent)).NetworkComp();
							goto IL_01d1;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							obj = null;
							goto IL_01d1;
						case 0:
							flag = (byte)(0) != 0;
							break;
						case 8:
						{
							GloryMemoryComponent gloryMemoryComponent2 = ((Entity)(scene)).GloryMemoryComp();
							if (gloryMemoryComponent2 == null)
							{
								gloryMemoryComponent = gloryMemoryComponent2;
								num2 = 5;
							}
							else
							{
								gloryMemoryComponent = gloryMemoryComponent2;
								num2 = 2;
							}
							continue;
						}
						case 7:
							gloryMemoryNetworkComponent = (GloryMemoryNetworkComponent)obj2;
							num2 = ((gloryMemoryNetworkComponent != null) ? 4 : 0);
							continue;
						case 6:
							obj = null;
							goto IL_01d1;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018d;
						case 4:
							eTTask = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(gloryMemoryNetworkComponent)).RequestAndSyncGloryMemoryBriefInfo((-1), (((byte)(0))) != 0, (IList<int>)(null)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_018d;
						default:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								num2 = 6;
							}
							else
							{
								scene = clientScene;
								num2 = 8;
							}
							continue;
						}
						case 9:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_01d1:
							obj2 = obj;
							num2 = 7;
							continue;
							IL_018d:
							num2 = 9;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnConfirmTeam>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public YIUI_PeakTeamEditorComponent self;

			public int teamId;

			public int slotId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = ((ETTask<bool>)(YIUI_PeakTeamEditorComponentSystem.ApplyConfirmedTeamAsync((YIUI_PeakTeamEditorComponent)(self), (teamId), (slotId)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							break;
						default:
							if (self.PeakType == (PeakType)2)
							{
								goto end_IL_002c;
							}
							num2 = 3;
							continue;
						case 5:
						{
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							int num4 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((76354642));
							UIHelper.ShowTips((string)("切换队伍失败"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							goto end_IL_002c;
						}
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 1:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 5;
								continue;
							}
							goto end_IL_002c;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						}
						num2 = 1;
						continue;
						end_IL_002c:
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <PreparePeakTeamEditorAsync>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<PeakPrepareStatus> <>t__builder;

			public YIUI_PeakTeamEditorComponent self;

			public PeakType peakType;

			private PVPArenaComponent <arena>5__2;

			private bool <resumeRoom>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PeakPrepareStatus peakPrepareStatus;
				try
				{
					int num2 = 0;
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					PVPInviteComponent pVPInviteComponent = default;
					ref <PreparePeakTeamEditorAsync>d__11 reference2 = default;
					object obj6 = default;
					int num23 = default;
					int num22 = default;
					long num21 = default;
					PVPInviteComponent pVPInviteComponent2 = default;
					long num19 = default;
					int num17 = default;
					int num15 = default;
					object obj5 = default;
					object obj2 = default;
					int num4 = default;
					int num6 = default;
					ref <PreparePeakTeamEditorAsync>d__11 reference4 = default;
					int num13 = default;
					bool selectDefaultTeamOnPrepare = default;
					object obj3 = default;
					int num9 = default;
					int num10 = default;
					long num11 = default;
					int num12 = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)num > (uint)(4))
							{
								num2 = 1;
								continue;
							}
							break;
						case 2:
							peakPrepareStatus = (PeakPrepareStatus)ExprUtility.Xor((-2097817526), (-2097817525));
							goto end_IL_002b;
						case 3:
							self.Busy = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 1:
							num2 = ((!self.Busy) ? 3 : 2);
							continue;
						}
						try
						{
							num2 = num switch
							{
								0 => 39, 
								3 => 15, 
								2 => 38, 
								1 => 41, 
								4 => 40, 
								_ => 28, 
							};
							while (true)
							{
								ref <PreparePeakTeamEditorAsync>d__11 reference;
								int num8;
								ref <PreparePeakTeamEditorAsync>d__11 reference3;
								object obj4;
								int num14;
								int num16;
								long num18;
								int num20;
								object obj;
								int num3;
								int num5;
								long num7;
								switch (num2)
								{
								case 9:
									eTTask2 = ((ETTask<bool>)(((YIUI_PeakTeamEditorComponent)(self)).EnsureBalanceAsync())).GetAwaiter();
									if (!((ETTask<bool>)(eTTask2)).IsCompleted)
									{
										num2 = 31;
										continue;
									}
									goto IL_04a7;
								case 41:
									eTTask2 = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0290;
								case 24:
									num = (<>1__state = 1);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder<PeakPrepareStatus>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 32:
									((ETTask)(eTTask)).GetResult();
									pVPInviteComponent = ((PVPArenaComponent)(<arena>5__2)).InviteComp();
									if (pVPInviteComponent != null)
									{
										num2 = 2;
										continue;
									}
									goto IL_04b3;
								case 40:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_01f8;
								case 34:
									reference = ref reference2;
									num8 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_09b6;
								case 27:
									reference3 = ref reference2;
									if (((YIUI_PeakTeamEditorComponent)(self)).CanResumeRoomUi())
									{
										reference2 = ref reference3;
										num2 = 7;
										continue;
									}
									goto IL_09a8;
								case 1:
									self.PeakType = this.peakType;
									num2 = ((this.peakType != PeakType.Room) ? 18 : 11);
									continue;
								case 8:
									eTTask2 = ((ETTask<bool>)(((YIUI_PeakTeamEditorComponent)(self)).EnsureDefaultGloryMemoryAsync())).GetAwaiter();
									if (!((ETTask<bool>)(eTTask2)).IsCompleted)
									{
										num2 = 42;
										continue;
									}
									goto IL_077c;
								case 17:
									if (((YIUI_PeakTeamEditorComponent)(self)).CanResumeRoomUi())
									{
										goto IL_03d5;
									}
									goto IL_054f;
								case 31:
									num = (<>1__state = 2);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder<PeakPrepareStatus>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 12:
								{
									object obj7 = obj6;
									int num24 = num23;
									int num25 = num22;
									long num26 = num21;
									if (pVPInviteComponent2 == null)
									{
										num19 = num26;
										num17 = num25;
										num15 = num24;
										obj5 = obj7;
										num2 = 19;
									}
									else
									{
										num19 = num26;
										num17 = num25;
										num15 = num24;
										obj5 = obj7;
										num2 = 29;
									}
									continue;
								}
								case 30:
									num2 = (((ETTask<bool>)(eTTask2)).GetResult() ? 4 : 13);
									continue;
								case 18:
									num2 = ((this.peakType == (PeakType)2) ? 9 : 8);
									continue;
								case 0:
									self.PageOpened = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									self.OpenDataReady = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									self.MatchSuccessUi = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									self.LadderMatchingUi = (byte)(0) != 0;
									self.LastCountdownSec = -1;
									goto IL_067a;
								case 4:
									YIUI_PeakTeamEditorComponentSystem.ClearBalanceExplosionOnEnter();
									((YIUI_PeakTeamEditorComponent)(self)).ApplyBalanceTeamToDungeon();
									goto IL_025a;
								case 21:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<PeakPrepareStatus>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 45:
									eTTask = ((ETTask)(((YIUI_PeakTeamEditorComponent)(self)).EnsureLadderAsync())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 26;
										continue;
									}
									goto IL_01f8;
								case 19:
									obj4 = obj5;
									num14 = num15;
									num16 = num17;
									num18 = num19;
									num20 = 0;
									goto IL_0a26;
								case 26:
									num = (<>1__state = 4);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<PeakPrepareStatus>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 25:
									peakPrepareStatus = (PeakPrepareStatus)2;
									break;
								case 5:
									obj = obj2;
									num3 = num4;
									num5 = num6;
									num7 = 0;
									goto IL_09ea;
								case 29:
									obj4 = obj5;
									num14 = num15;
									num16 = num17;
									num18 = num19;
									num20 = (((PVPInviteComponent)(pVPInviteComponent2)).IsOwner ? 1 : 0);
									goto IL_0a26;
								case 38:
									eTTask2 = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_04a7;
								case 10:
								{
									reference4.<resumeRoom>5__3 = (byte)num13 != 0;
									pVPInviteComponent2 = ((Entity)(<arena>5__2)).GetComponent<PVPInviteComponent>();
									PeakType peakType = this.peakType;
									bool flag = <resumeRoom>5__3;
									if (pVPInviteComponent2 == null)
									{
										num6 = (flag ? 1 : 0);
										num4 = (int)peakType;
										obj2 = "[PVPResume][Prepare] type={0} resumeRoom={1} roomId={2} isOwner={3}";
										num2 = 5;
									}
									else
									{
										num6 = (flag ? 1 : 0);
										num4 = (int)peakType;
										obj2 = "[PVPResume][Prepare] type={0} resumeRoom={1} roomId={2} isOwner={3}";
										num2 = 3;
									}
									continue;
								}
								case 11:
									eTTask = ((ETTask)(((YIUI_PeakTeamEditorComponent)(self)).EnsureRoomAsync())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 21;
										continue;
									}
									goto IL_07c4;
								case 35:
									selectDefaultTeamOnPrepare = self.SelectDefaultTeamOnPrepare;
									self.SelectDefaultTeamOnPrepare = (byte)(0) != 0;
									reference3 = ref this;
									if (this.peakType == PeakType.Room)
									{
										reference2 = ref reference3;
										num2 = 27;
										continue;
									}
									goto IL_09a8;
								case 14:
									Log.LogInfo((string)(obj3), (PeakType)(num9), (((byte)num10)) != 0, ((ulong)num11), (((byte)num12)) != 0);
									Log.LogInfo((string)("[PVPResume][Prepare] phase={0} teamId={1}"), ((int)((PVPArenaComponent)(<arena>5__2)).GetCurrentPhase()), (self.TeamID));
									num2 = (<resumeRoom>5__3 ? 0 : 20);
									continue;
								default:
									<arena>5__2 = YIUI_PeakTeamEditorComponentSystem.Arena();
									num2 = ((<arena>5__2 == null) ? 16 : 35);
									continue;
								case 44:
									peakPrepareStatus = (PeakPrepareStatus)(1);
									break;
								case 15:
									eTTask2 = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_077c;
								case 16:
									peakPrepareStatus = (PeakPrepareStatus)(1);
									break;
								case 20:
									((YIUI_PeakTeamEditorComponent)(self)).ResetState();
									goto IL_067a;
								case 39:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_07c4;
								case 7:
									reference = ref reference2;
									num8 = (((selectDefaultTeamOnPrepare ? 1 : 0) == 0) ? 1 : 0);
									goto IL_09b6;
								case 33:
									((YIUI_PeakTeamEditorComponent)(self)).ApplyRoomTeamsToDungeon();
									goto IL_025a;
								case 22:
									num2 = ((!((ETTask<bool>)(eTTask2)).GetResult()) ? 25 : 45);
									continue;
								case 3:
									obj = obj2;
									num3 = num4;
									num5 = num6;
									num7 = (long)((PVPInviteComponent)(pVPInviteComponent2)).RoomId;
									goto IL_09ea;
								case 43:
									eTTask2 = ((ETTask<bool>)(((YIUI_PeakTeamEditorComponent)(self)).EnsureDefaultGloryMemoryAsync())).GetAwaiter();
									if (!((ETTask<bool>)(eTTask2)).IsCompleted)
									{
										num2 = 24;
										continue;
									}
									goto IL_0290;
								case 2:
									if (((PVPInviteComponent)(pVPInviteComponent)).RoomId != 0L)
									{
										num2 = 36;
										continue;
									}
									goto IL_04b3;
								case 36:
									if (<resumeRoom>5__3)
									{
										num2 = 17;
										continue;
									}
									goto IL_054f;
								case 42:
									num = (<>1__state = 3);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder<PeakPrepareStatus>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 37:
									((ETTask<bool>)(eTTask2)).GetResult();
									goto IL_03d5;
								case 6:
									((ETTask)(eTTask)).GetResult();
									goto IL_025a;
								case 13:
									peakPrepareStatus = (PeakPrepareStatus)(1);
									break;
								case 23:
									{
										self.OpenDataReady = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										peakPrepareStatus = (PeakPrepareStatus)(0);
										break;
									}
									IL_054f:
									num2 = 43;
									continue;
									IL_03d5:
									num2 = 33;
									continue;
									IL_077c:
									num2 = 22;
									continue;
									IL_0290:
									num2 = 37;
									continue;
									IL_07c4:
									num2 = 32;
									continue;
									IL_09a8:
									reference2 = ref reference3;
									num2 = 34;
									continue;
									IL_09ea:
									num21 = num7;
									num22 = num5;
									num23 = num3;
									obj6 = obj;
									num2 = 12;
									continue;
									IL_0a26:
									num12 = num20;
									num11 = num18;
									num10 = num16;
									num9 = num14;
									obj3 = obj4;
									num2 = 14;
									continue;
									IL_025a:
									num2 = 23;
									continue;
									IL_067a:
									num2 = 1;
									continue;
									IL_09b6:
									num13 = num8;
									reference4 = ref reference;
									num2 = 10;
									continue;
									IL_01f8:
									num2 = 6;
									continue;
									IL_04a7:
									num2 = 30;
									continue;
									IL_04b3:
									num2 = 44;
									continue;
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
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										goto IL_0abe;
									}
									break;
								case 0:
									self.Busy = (byte)(0) != 0;
									break;
								}
								break;
								IL_0abe:
								num2 = 0;
							}
						}
						break;
						continue;
						end_IL_002b:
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
					((ETAsyncTaskMethodBuilder<PeakPrepareStatus>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<PeakPrepareStatus>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((PeakPrepareStatus)((int)peakPrepareStatus));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<PeakPrepareStatus>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SyncCurrentCellBoxToServerAsync>d__54 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public YIUI_PeakTeamEditorComponent self;

			private BoardInfo <board>5__2;

			private GloryMemoryNetworkComponent <net>5__3;

			private GloryMemorySlotDetailData <slot>5__4;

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
					int num2 = num switch
					{
						0 => 22, 
						1 => 21, 
						2 => 13, 
						_ => 49, 
					};
					ETTask<bool> eTTask = default;
					ETTask<GloryMemorySlotDetailData> eTTask2 = default;
					TeamSaveData teamSaveData = default;
					object obj8 = default;
					DungeonComponent dungeonComponent2 = default;
					PVPInviteComponent pVPInviteComponent = default;
					Scene scene = default;
					ref <SyncCurrentCellBoxToServerAsync>d__54 reference4 = default;
					PVPArenaComponent pVPArenaComponent = default;
					RoomSvrRoleInfo roomSvrRoleInfo = default;
					object obj5 = default;
					ref <SyncCurrentCellBoxToServerAsync>d__54 reference5 = default;
					object obj7 = default;
					object obj6 = default;
					Scene scene2 = default;
					CellBoxTeamInfo cellBoxTeamInfo = default;
					ref <SyncCurrentCellBoxToServerAsync>d__54 reference2 = default;
					GloryMemoryComponent gloryMemoryComponent = default;
					while (true)
					{
						object obj2;
						ref <SyncCurrentCellBoxToServerAsync>d__54 reference;
						object obj4;
						object obj;
						object obj3;
						switch (num2)
						{
						case 46:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 20:
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 19:
							if (self.TeamID <= 0)
							{
								goto IL_04c4;
							}
							num2 = 7;
							continue;
						case 22:
							eTTask2 = (ETTask<GloryMemorySlotDetailData>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_07e2;
						case 13:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0876;
						case 40:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 32:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 38:
							eTTask2 = ((ETTask<GloryMemorySlotDetailData>)(YIUI_PeakTeamEditorComponentSystem.GetTeamSlotDetailInfo((YIUI_PeakTeamEditorComponent)(self), (self.TeamID), (self.SlotID), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<GloryMemorySlotDetailData>)(eTTask2)).IsCompleted)
							{
								num2 = 40;
								continue;
							}
							goto IL_07e2;
						case 2:
							Log.LogWarning((string)("[PeakTeamEditor] 同步策略跳过：暂存槽不可编辑 teamId={0} slotId={1}"), (self.TeamID), (<slot>5__4.ThirdKey));
							goto IL_014c;
						case 11:
							teamSaveData = (TeamSaveData)obj8;
							if (teamSaveData != null)
							{
								num2 = 27;
								continue;
							}
							goto IL_01dc;
						case 30:
							obj2 = ((DungeonComponent)(dungeonComponent2)).GetTeamSaveData((((byte)(1))) != 0);
							goto IL_08d2;
						case 4:
							Log.LogWarning((string)("[PeakTeamEditor] 同步策略跳过：槽位详情缺失 teamId={0} slotId={1}"), (self.TeamID), (self.SlotID));
							goto IL_014c;
						case 45:
							eTTask = ((ETTask<bool>)(((PVPInviteComponent)(pVPInviteComponent)).SetRoomGloryMemory((self.TeamID), (self.SlotID)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 37;
								continue;
							}
							goto IL_0876;
						case 8:
						{
							Scene clientScene2 = YIUIComponent.ClientScene;
							if (clientScene2 == null)
							{
								scene = clientScene2;
								reference4 = ref this;
								num2 = 36;
							}
							else
							{
								scene = clientScene2;
								reference4 = ref this;
								num2 = 48;
							}
							continue;
						}
						case 23:
							if (<slot>5__4.ThirdKey >= ExprUtility.Add((2018297415), (-2018297411)))
							{
								goto IL_086a;
							}
							num2 = 26;
							continue;
						case 3:
						{
							PVPArenaComponent pVPArenaComponent2 = YIUI_PeakTeamEditorComponentSystem.Arena();
							if (pVPArenaComponent2 == null)
							{
								pVPArenaComponent = pVPArenaComponent2;
								num2 = 14;
							}
							else
							{
								pVPArenaComponent = pVPArenaComponent2;
								num2 = 41;
							}
							continue;
						}
						case 42:
							Log.LogError((string)("[PeakTeamEditor] 同步策略失败：芯盒保存 teamId={0} slotId={1}"), (self.TeamID), (<slot>5__4.ThirdKey));
							goto IL_014c;
						case 28:
							YIUI_PeakTeamEditorComponentSystem.PatchCellBoxBoard((CellBoxInfoMsg)(((CellBoxTeamInfo)(((FightPlayer)(((RoomSvrRoleInfo)(roomSvrRoleInfo)).PlayerInfo)).CellBoxTeam)).Info), (BoardInfo)(<board>5__2));
							goto IL_0172;
						case 1:
							num2 = ((self.PeakType != PeakType.Room) ? 20 : 3);
							continue;
						case 5:
						{
							GloryMemorySlotDetailData gloryMemorySlotDetailData = ((ETTask<GloryMemorySlotDetailData>)(eTTask2)).GetResult();
							<slot>5__4 = gloryMemorySlotDetailData;
							num2 = ((<slot>5__4 == null) ? 4 : 47);
							continue;
						}
						case 18:
							pVPInviteComponent = (PVPInviteComponent)obj5;
							num2 = ((pVPInviteComponent == null) ? 12 : 45);
							continue;
						case 37:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 33:
							reference5.<net>5__3 = (GloryMemoryNetworkComponent)obj7;
							num2 = ((<net>5__3 != null) ? 38 : 32);
							continue;
						case 39:
							Log.LogWarning((string)("[PeakTeamEditor] 同步策略跳过：芯盒为空 teamId={0} slotId={1}"), (self.TeamID), (self.SlotID));
							goto IL_014c;
						case 9:
							YIUI_PeakTeamEditorComponentSystem.PatchCellBoxBoard((CellBoxInfoMsg)(((CellBoxTeamInfo)(<slot>5__4.CellBox)).Info), (BoardInfo)(<board>5__2));
							eTTask = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(<net>5__3)).RequestGloryMemoryCellBoxEdit((self.TeamID), (<slot>5__4.ThirdKey), (CellBoxInfoMsg)(((CellBoxTeamInfo)(<slot>5__4.CellBox)).Info)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 46;
								continue;
							}
							goto IL_0460;
						case 21:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0460;
						case 17:
							num2 = ((obj6 != null) ? 9 : 39);
							continue;
						case 27:
							if (teamSaveData.selectBoardIdx >= 0)
							{
								num2 = 6;
								continue;
							}
							goto IL_01dc;
						case 31:
							<board>5__2 = teamSaveData.boardList[teamSaveData.selectBoardIdx];
							roomSvrRoleInfo = YIUI_PeakTeamEditorComponentSystem.GetSelfRole();
							if (YIUI_PeakTeamEditorComponentSystem.HasCellBox((RoomSvrRoleInfo)(roomSvrRoleInfo)))
							{
								num2 = 28;
								continue;
							}
							goto IL_0172;
						case 43:
						{
							DungeonComponent dungeonComponent = ((Entity)(scene2)).DungeonComp();
							if (dungeonComponent == null)
							{
								dungeonComponent2 = dungeonComponent;
								num2 = 44;
							}
							else
							{
								dungeonComponent2 = dungeonComponent;
								num2 = 30;
							}
							continue;
						}
						case 7:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene2 = clientScene;
								num2 = 29;
							}
							else
							{
								scene2 = clientScene;
								num2 = 43;
							}
							continue;
						}
						case 36:
							reference = ref reference4;
							obj4 = null;
							goto IL_0920;
						case 15:
							obj = ((CellBoxTeamInfo)(cellBoxTeamInfo)).Info;
							goto IL_094c;
						case 25:
							reference = ref reference2;
							obj4 = null;
							goto IL_0920;
						case 14:
							obj3 = null;
							goto IL_0976;
						case 26:
						{
							CellBoxTeamInfo cellBox = <slot>5__4.CellBox;
							if (cellBox == null)
							{
								cellBoxTeamInfo = cellBox;
								num2 = 0;
							}
							else
							{
								cellBoxTeamInfo = cellBox;
								num2 = 15;
							}
							continue;
						}
						case 10:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 42;
								continue;
							}
							goto IL_014c;
						case 48:
						{
							ref <SyncCurrentCellBoxToServerAsync>d__54 reference3 = ref reference4;
							GloryMemoryComponent gloryMemoryComponent2 = ((Entity)(scene)).GloryMemoryComp();
							if (gloryMemoryComponent2 == null)
							{
								gloryMemoryComponent = gloryMemoryComponent2;
								reference2 = ref reference3;
								num2 = 25;
							}
							else
							{
								gloryMemoryComponent = gloryMemoryComponent2;
								reference2 = ref reference3;
								num2 = 24;
							}
							continue;
						}
						case 6:
							if (teamSaveData.selectBoardIdx < teamSaveData.boardList.Count)
							{
								num2 = 31;
								continue;
							}
							goto IL_01dc;
						case 16:
							flag = (byte)(1) != 0;
							break;
						case 24:
							reference = ref reference2;
							obj4 = ((GloryMemoryComponent)(gloryMemoryComponent)).NetworkComp();
							goto IL_0920;
						case 41:
							obj3 = ((PVPArenaComponent)(pVPArenaComponent)).InviteComp();
							goto IL_0976;
						default:
							if (self.PeakType != (PeakType)2)
							{
								num2 = 19;
								continue;
							}
							goto IL_04c4;
						case 34:
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 44:
							obj2 = null;
							goto IL_08d2;
						case 29:
							obj2 = null;
							goto IL_08d2;
						case 0:
							obj = null;
							goto IL_094c;
						case 47:
							if (!<slot>5__4.IsTempSlot)
							{
								num2 = 23;
								continue;
							}
							goto IL_086a;
						case 35:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0172:
							num2 = 8;
							continue;
							IL_0876:
							num2 = 35;
							continue;
							IL_086a:
							num2 = 2;
							continue;
							IL_0976:
							obj5 = obj3;
							num2 = 18;
							continue;
							IL_094c:
							obj6 = obj;
							num2 = 17;
							continue;
							IL_0920:
							obj7 = obj4;
							reference5 = ref reference;
							num2 = 33;
							continue;
							IL_07e2:
							num2 = 5;
							continue;
							IL_04c4:
							num2 = 34;
							continue;
							IL_08d2:
							obj8 = obj2;
							num2 = 11;
							continue;
							IL_0460:
							num2 = 10;
							continue;
							IL_01dc:
							num2 = 16;
							continue;
							IL_014c:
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
					<board>5__2 = null;
					<net>5__3 = null;
					<slot>5__4 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<board>5__2 = null;
				<net>5__3 = null;
				<slot>5__4 = null;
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
		private struct <SyncSelectedTeamToRoomIfNeeded>d__42 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public YIUI_PeakTeamEditorComponent self;

			public int teamId;

			public int slotId;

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
					int num2 = ((num == 0) ? 0 : 13);
					PVPArenaComponent pVPArenaComponent = default;
					ETTask<bool> eTTask = default;
					PVPPeakComponent pVPPeakComponent = default;
					PVPInviteComponent pVPInviteComponent = default;
					object obj4 = default;
					object obj3 = default;
					while (true)
					{
						object obj;
						object obj2;
						switch (num2)
						{
						case 2:
							if (self.PeakType == (PeakType)(1))
							{
								if (pVPArenaComponent == null)
								{
									obj = null;
									goto IL_0363;
								}
								num2 = 1;
								continue;
							}
							num2 = 10;
							continue;
						default:
							num2 = ((num == (1)) ? 6 : 12);
							continue;
						case 11:
							flag = (byte)(0) != 0;
							break;
						case 7:
							eTTask = ((ETTask<bool>)(((PVPPeakComponent)(pVPPeakComponent)).SetGloryMemory((teamId), (slotId)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_02b5;
						case 3:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							break;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0174;
						case 12:
							pVPArenaComponent = YIUI_PeakTeamEditorComponentSystem.Arena();
							if (self.PeakType == PeakType.Room)
							{
								if (pVPArenaComponent == null)
								{
									obj2 = null;
									goto IL_0355;
								}
								num2 = 14;
								continue;
							}
							num2 = 2;
							continue;
						case 15:
							pVPInviteComponent = (PVPInviteComponent)obj4;
							num2 = ((pVPInviteComponent != null) ? 9 : 11);
							continue;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 16:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 17:
							pVPPeakComponent = (PVPPeakComponent)obj3;
							num2 = ((pVPPeakComponent != null) ? 7 : 4);
							continue;
						case 8:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							break;
						case 6:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02b5;
						case 14:
							obj2 = ((PVPArenaComponent)(pVPArenaComponent)).InviteComp();
							goto IL_0355;
						case 4:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 1:
							obj = ((PVPArenaComponent)(pVPArenaComponent)).PeakComp();
							goto IL_0363;
						case 9:
							eTTask = ((ETTask<bool>)(((PVPInviteComponent)(pVPInviteComponent)).SetRoomGloryMemory((teamId), (slotId)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0174;
						case 10:
							{
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0174:
							num2 = 8;
							continue;
							IL_0363:
							obj3 = obj;
							num2 = 17;
							continue;
							IL_02b5:
							num2 = 3;
							continue;
							IL_0355:
							obj4 = obj2;
							num2 = 15;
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
		private struct <TryCancelMatch>d__50 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPArenaComponent arena;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 4);
					ETTask eTTask = default;
					PVPMatchComponent pVPMatchComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0054;
						case 1:
							pVPMatchComponent = ((PVPArenaComponent)(arena)).GetCurrentPhaseComponent<PVPMatchComponent>();
							if (pVPMatchComponent != null)
							{
								num2 = 5;
								continue;
							}
							break;
						default:
							if (arena == null)
							{
								break;
							}
							num2 = 1;
							continue;
						case 5:
							eTTask = ((ETTask)(((PVPMatchComponent)(pVPMatchComponent)).CancelMatch())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0054;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0054:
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
		private struct <UploadGloryBattleOrder>d__55 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int slotId;

			public CellBoxInfoMsg info;

			public int teamId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 9);
					GloryMemoryComponent gloryMemoryComponent2 = default;
					ETTask<bool> eTTask = default;
					GloryMemoryNetworkComponent gloryMemoryNetworkComponent = default;
					Scene scene = default;
					object obj = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 1:
							obj2 = null;
							goto IL_0240;
						case 4:
							obj2 = ((GloryMemoryComponent)(gloryMemoryComponent2)).NetworkComp();
							goto IL_0240;
						case 5:
							if (slotId >= 4)
							{
								break;
							}
							num2 = 8;
							continue;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(gloryMemoryNetworkComponent)).RequestGloryMemoryCellBoxEdit((teamId), (slotId), (CellBoxInfoMsg)(info)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0142;
						case 7:
							obj2 = null;
							goto IL_0240;
						case 8:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								num2 = 1;
							}
							else
							{
								scene = clientScene;
								num2 = 11;
							}
							continue;
						}
						case 11:
						{
							GloryMemoryComponent gloryMemoryComponent = ((Entity)(scene)).GloryMemoryComp();
							if (gloryMemoryComponent == null)
							{
								gloryMemoryComponent2 = gloryMemoryComponent;
								num2 = 7;
							}
							else
							{
								gloryMemoryComponent2 = gloryMemoryComponent;
								num2 = 4;
							}
							continue;
						}
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0142;
						default:
							if (slotId < 0)
							{
								break;
							}
							num2 = 5;
							continue;
						case 12:
							gloryMemoryNetworkComponent = (GloryMemoryNetworkComponent)obj;
							if (gloryMemoryNetworkComponent != null)
							{
								num2 = 10;
								continue;
							}
							break;
						case 10:
							if (info != null)
							{
								num2 = 0;
								continue;
							}
							break;
						case 2:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0142:
							num2 = 2;
							continue;
							IL_0240:
							obj = obj2;
							num2 = 12;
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

		public static YIUI_PeakTeamEditorComponent PeakComp(this YIUIComponent self)
		{
			return ((YIUIComponent)(self)).GetUIComponent<YIUI_PeakTeamEditorComponent>();
		}

		public static PVPArenaComponent Arena()
		{
			int num = 1;
			Scene clientScene = default;
			while (true)
			{
				switch (num)
				{
				default:
					clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						return null;
					}
					break;
				case 0:
					return ((Entity)(clientScene)).PVPArenaComp();
				}
				num = 0;
			}
		}

		public static YIUI_BattleTeamEditorComponent BattleEditor()
		{
			return ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_BattleTeamEditorComponent>();
		}

		public static void ClearSelectedTeam(this YIUI_PeakTeamEditorComponent self)
		{
			self.TeamID = ExprUtility.Multiply((-1691519837), (0));
			self.SlotID = 0;
		}

		public static void ResetState(this YIUI_PeakTeamEditorComponent self)
		{
			int num = 1;
			PVPArenaComponent pVPArenaComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((PVPArenaComponent)(pVPArenaComponent)).ClearPvpDungeonTeams();
					return;
				case 0:
					YIUI_PeakTeamEditorComponentSystem.ClearPvpDungeonTeamsLocal();
					return;
				}
				((YIUI_PeakTeamEditorComponent)(self)).ClearSelectedTeam();
				self.PageOpened = (byte)(0) != 0;
				self.OpenDataReady = (byte)(0) != 0;
				self.MatchSuccessUi = (byte)(0) != 0;
				self.LadderMatchingUi = (byte)(0) != 0;
				self.LastCountdownSec = -1;
				pVPArenaComponent = YIUI_PeakTeamEditorComponentSystem.Arena();
				num = ((pVPArenaComponent == null) ? 0 : 2);
			}
		}

		public static bool CanResumeRoomUi(this YIUI_PeakTeamEditorComponent self)
		{
			int num = 6;
			PVPInviteComponent pVPInviteComponent = default;
			object obj2 = default;
			PVPArenaComponent pVPArenaComponent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					pVPInviteComponent = (PVPInviteComponent)obj2;
					if (pVPInviteComponent != null)
					{
						num = 2;
						continue;
					}
					goto IL_00a5;
				case 1:
					return YIUI_PeakTeamEditorComponentSystem.HasCellBox((RoomSvrRoleInfo)(YIUI_PeakTeamEditorComponentSystem.GetSelfRole()));
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((self.TeamID <= 0) ? 1 : 0);
					continue;
				case 2:
					if (((PVPInviteComponent)(pVPInviteComponent)).RoomId != 0L)
					{
						num = 7;
						continue;
					}
					goto IL_00a5;
				case 8:
					obj = null;
					goto IL_00ff;
				case 5:
					obj = ((PVPArenaComponent)(pVPArenaComponent)).InviteComp();
					goto IL_00ff;
				case 0:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00ff:
					obj2 = obj;
					num = 3;
					continue;
					IL_00a5:
					num = 4;
					continue;
				}
				PVPArenaComponent pVPArenaComponent2 = YIUI_PeakTeamEditorComponentSystem.Arena();
				if (pVPArenaComponent2 == null)
				{
					pVPArenaComponent = pVPArenaComponent2;
					num = 8;
				}
				else
				{
					pVPArenaComponent = pVPArenaComponent2;
					num = 5;
				}
			}
		}

		[AsyncStateMachine(typeof(<EnsureRoomAsync>d__6))]
		public unsafe static ETTask EnsureRoomAsync(this YIUI_PeakTeamEditorComponent self)
		{
			<EnsureRoomAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnsureLadderAsync>d__7))]
		public unsafe static ETTask EnsureLadderAsync(this YIUI_PeakTeamEditorComponent self)
		{
			<EnsureLadderAsync>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnsureBalanceAsync>d__8))]
		public unsafe static ETTask<bool> EnsureBalanceAsync(this YIUI_PeakTeamEditorComponent self)
		{
			<EnsureBalanceAsync>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void ClearBalanceExplosionOnEnter()
		{
			int num = 6;
			Scene scene = default;
			PVPArenaComponent pVPArenaComponent = default;
			DungeonComponent dungeonComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 1;
					}
					else
					{
						scene = clientScene;
						num = 7;
					}
					break;
				}
				default:
					pVPArenaComponent = YIUI_PeakTeamEditorComponentSystem.Arena();
					if (pVPArenaComponent == null)
					{
						return;
					}
					num = 3;
					break;
				case 2:
					return;
				case 3:
					if (pVPArenaComponent.CurrentPhase == (EPVPArenaPhase)7)
					{
						return;
					}
					num = 4;
					break;
				case 1:
					return;
				case 4:
					if (pVPArenaComponent.CurrentPhase == (EPVPArenaPhase)8)
					{
						return;
					}
					num = 0;
					break;
				case 7:
				{
					DungeonComponent dungeonComponent2 = ((Entity)(scene)).DungeonComp();
					if (dungeonComponent2 == null)
					{
						dungeonComponent = dungeonComponent2;
						num = 2;
					}
					else
					{
						dungeonComponent = dungeonComponent2;
						num = 5;
					}
					break;
				}
				case 5:
					((DungeonComponent)(dungeonComponent)).SetExplosionData((List<DungeonExplosionData>)(null));
					return;
				}
			}
		}

		public static void ApplyBalanceTeamToDungeon(this YIUI_PeakTeamEditorComponent self)
		{
			int num = 1;
			PVPArenaComponent pVPArenaComponent = default;
			Scene scene = default;
			DungeonComponent dungeonComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					if (pVPArenaComponent.CurrentPhase == (EPVPArenaPhase)8)
					{
						return;
					}
					num = 2;
					break;
				case 0:
					if (pVPArenaComponent.CurrentPhase != (EPVPArenaPhase)7)
					{
						num = 3;
						break;
					}
					return;
				case 2:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 6;
					}
					else
					{
						scene = clientScene;
						num = 9;
					}
					break;
				}
				case 7:
					pVPArenaComponent = YIUI_PeakTeamEditorComponentSystem.Arena();
					if (pVPArenaComponent != null)
					{
						num = 0;
						break;
					}
					return;
				default:
					if (self.PeakType == (PeakType)2)
					{
						num = 7;
						break;
					}
					return;
				case 5:
					dungeonComponent = (DungeonComponent)obj2;
					if (dungeonComponent != null)
					{
						num = 8;
						break;
					}
					return;
				case 9:
					obj = ((Entity)(scene)).DungeonComp();
					goto IL_011c;
				case 6:
					obj = null;
					goto IL_011c;
				case 8:
					if (((PVPArenaComponent)(pVPArenaComponent)).TeamSaveData == null)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					{
						((DungeonComponent)(dungeonComponent)).SetDungeonTeamData((TeamSaveData)(((PVPArenaComponent)(pVPArenaComponent)).TeamSaveData), (VGame.Battle.Model.TeamExtraBuildData)(((PVPArenaComponent)(pVPArenaComponent)).TeamExtraBuildData), (((byte)(1))) != 0);
						return;
					}
					IL_011c:
					obj2 = obj;
					num = 5;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PreparePeakTeamEditorAsync>d__11))]
		public unsafe static ETTask<PeakPrepareStatus> PreparePeakTeamEditorAsync(this YIUI_PeakTeamEditorComponent self, PeakType peakType)
		{
			<PreparePeakTeamEditorAsync>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<PeakPrepareStatus>.Create();
			obj.self = self;
			obj.peakType = peakType;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<PeakPrepareStatus>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<PeakPrepareStatus>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void ApplyRoomTeamsToDungeon(this YIUI_PeakTeamEditorComponent self)
		{
			int num = 11;
			object obj3 = default;
			object[] array5 = default;
			object[] array7 = default;
			int num7 = default;
			bool flag = default;
			DungeonComponent dungeonComponent = default;
			RoomSvrRoomInfo roomSvrRoomInfo = default;
			PVPInviteComponent pVPInviteComponent = default;
			RoomSvrRoleInfo roomSvrRoleInfo = default;
			bool flag3 = default;
			bool flag2 = default;
			PVPArenaComponent pVPArenaComponent = default;
			int num4 = default;
			object obj = default;
			object[] array2 = default;
			object[] array3 = default;
			int num2 = default;
			long num3 = default;
			while (true)
			{
				object obj2;
				object[] array4;
				object[] array6;
				int num6;
				long num8;
				int num5;
				switch (num)
				{
				case 3:
					obj2 = obj3;
					array4 = array5;
					array6 = array7;
					num6 = num7;
					num8 = 0;
					goto IL_03c9;
				case 4:
					flag = YIUI_PeakTeamEditorComponentSystem.ApplyRoleTeamToDungeon((DungeonComponent)(dungeonComponent), (RoomSvrRoleInfo)(YIUI_PeakTeamEditorComponentSystem.GetSelfRole((RoomSvrRoomInfo)(roomSvrRoomInfo), ((((PVPInviteComponent)(pVPInviteComponent)).IsOwner ? ((byte)1) : ((byte)0))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_02ca;
				case 7:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0393;
				case 17:
					roomSvrRoomInfo = ((PVPInviteComponent)(pVPInviteComponent)).CurrentRoom;
					num = ((roomSvrRoomInfo != null) ? 0 : 13);
					break;
				default:
					if (self.PeakType != PeakType.Room)
					{
						return;
					}
					num = 8;
					break;
				case 12:
					obj2 = obj3;
					array4 = array5;
					array6 = array7;
					num6 = num7;
					num8 = ((Entity)(dungeonComponent)).InstanceId;
					goto IL_03c9;
				case 9:
					dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
					if (dungeonComponent != null)
					{
						num = 18;
						break;
					}
					goto IL_0163;
				case 5:
					roomSvrRoleInfo = YIUI_PeakTeamEditorComponentSystem.GetOtherRole((RoomSvrRoomInfo)(roomSvrRoomInfo), ((((PVPInviteComponent)(pVPInviteComponent)).IsOwner ? ((byte)1) : ((byte)0))) != 0);
					flag3 = YIUI_PeakTeamEditorComponentSystem.HasCellBox((RoomSvrRoleInfo)(roomSvrRoleInfo));
					num = ((!flag3) ? 7 : 16);
					break;
				case 0:
					flag = (byte)(0) != 0;
					if (self.TeamID <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					goto IL_02ca;
				case 6:
				{
					object[] array8 = new object[5];
					int num9 = 0;
					if (dungeonComponent == null)
					{
						num7 = num9;
						array7 = array8;
						array5 = array8;
						obj3 = "[PeakTeamEditor] 阵容同步 dungeonInst={0} teamId={1} 写己方={2} 写敌方={3} 清敌方={4}";
						num = 3;
					}
					else
					{
						num7 = num9;
						array7 = array8;
						array5 = array8;
						obj3 = "[PeakTeamEditor] 阵容同步 dungeonInst={0} teamId={1} 写己方={2} 写敌方={3} 清敌方={4}";
						num = 12;
					}
					break;
				}
				case 18:
					((DungeonComponent)(dungeonComponent)).SetExplosionData((List<DungeonExplosionData>)(null));
					goto IL_0163;
				case 16:
					num5 = (YIUI_PeakTeamEditorComponentSystem.ApplyRoleTeamToDungeon((DungeonComponent)(dungeonComponent), (RoomSvrRoleInfo)(roomSvrRoleInfo), (((byte)(0))) != 0) ? 1 : 0);
					goto IL_0393;
				case 1:
					if ((flag | flag2) || !flag3)
					{
						num = 6;
						break;
					}
					return;
				case 15:
					if (pVPArenaComponent.CurrentPhase != (EPVPArenaPhase)(11))
					{
						return;
					}
					num = 9;
					break;
				case 8:
					pVPArenaComponent = YIUI_PeakTeamEditorComponentSystem.Arena();
					if (pVPArenaComponent == null)
					{
						return;
					}
					num = 15;
					break;
				case 10:
					flag2 = (byte)num4 != 0;
					if (!flag3)
					{
						YIUI_PeakTeamEditorComponentSystem.ClearEnemyDungeonTeam();
					}
					num = 1;
					break;
				case 13:
					YIUI_PeakTeamEditorComponentSystem.ClearEnemyDungeonTeam();
					return;
				case 14:
					pVPInviteComponent = ((PVPArenaComponent)(pVPArenaComponent)).InviteComp();
					if (pVPInviteComponent == null)
					{
						return;
					}
					num = 17;
					break;
				case 2:
					{
						object format = obj;
						object[] array = array2;
						array3[num2] = num3;
						array[1] = self.TeamID;
						array[2] = flag;
						array[3] = flag2;
						array[4] = (flag3 ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
						Log.Info((string)(string.Format((string)format, array)));
						return;
					}
					IL_0393:
					num4 = num5;
					num = 10;
					break;
					IL_0163:
					num = 14;
					break;
					IL_02ca:
					num = 5;
					break;
					IL_03c9:
					num3 = num8;
					num2 = num6;
					array3 = array6;
					array2 = array4;
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		private static bool ApplyRoleTeamToDungeon(DungeonComponent dungeon, RoomSvrRoleInfo role, bool isPlayer)
		{
			int num;
			if (dungeon != null)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0102;
			IL_0102:
			num = 0;
			goto IL_000b;
			IL_000b:
			DungeonComponent dungeonComponent4 = default;
			DungeonTeamData dungeonTeamData6 = default;
			DungeonTeamData dungeonTeamData8 = default;
			PvpExtraData pvpExtraData = default;
			DungeonComponent dungeonComponent2 = default;
			DungeonTeamData dungeonTeamData2 = default;
			DungeonTeamData dungeonTeamData4 = default;
			object obj = default;
			while (true)
			{
				DungeonComponent dungeonComponent3;
				DungeonTeamData dungeonTeamData5;
				DungeonTeamData dungeonTeamData7;
				object obj2;
				switch (num)
				{
				case 5:
					dungeonComponent3 = dungeonComponent4;
					dungeonTeamData5 = dungeonTeamData6;
					dungeonTeamData7 = dungeonTeamData8;
					obj2 = null;
					goto IL_0133;
				case 4:
				{
					CellBoxTeamInfo cellBoxTeamInfo = ((FightPlayer)(((RoomSvrRoleInfo)(role)).PlayerInfo)).CellBoxTeam;
					TeamSaveData saveData = ((PVPArenaComponent)(YIUI_PeakTeamEditorComponentSystem.Arena())).PVPGetTeamSaveDataFromMsg((CellBoxInfoMsg)(((CellBoxTeamInfo)(cellBoxTeamInfo)).Info));
					VGame.Battle.Model.TeamExtraBuildData extraBuildData = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(((CellBoxTeamInfo)(cellBoxTeamInfo)).TeamExtraBuildData));
					DungeonTeamData dungeonTeamData9 = new DungeonTeamData
					{
						SaveData = saveData,
						ExtraBuildData = extraBuildData
					};
					PvpExtraData pvpExtraData2 = ((FightPlayer)(((RoomSvrRoleInfo)(role)).PlayerInfo)).PvpData;
					if (pvpExtraData2 == null)
					{
						pvpExtraData = pvpExtraData2;
						dungeonTeamData8 = dungeonTeamData9;
						dungeonTeamData6 = dungeonTeamData9;
						dungeonComponent4 = dungeon;
						num = 5;
					}
					else
					{
						pvpExtraData = pvpExtraData2;
						dungeonTeamData8 = dungeonTeamData9;
						dungeonTeamData6 = dungeonTeamData9;
						dungeonComponent4 = dungeon;
						num = 3;
					}
					continue;
				}
				case 0:
					return (byte)(0) != 0;
				case 3:
					dungeonComponent3 = dungeonComponent4;
					dungeonTeamData5 = dungeonTeamData6;
					dungeonTeamData7 = dungeonTeamData8;
					obj2 = ((PvpExtraData)(pvpExtraData)).BadgeDisplayList;
					goto IL_0133;
				case 2:
					{
						DungeonComponent dungeonComponent = dungeonComponent2;
						DungeonTeamData dungeonTeamData = dungeonTeamData2;
						DungeonTeamData dungeonTeamData3 = dungeonTeamData4;
						GloryMemoryDungeonData gloryData = ServerDataConverter.GetGloryMemoryDungeonData((IEnumerable<int>)(obj));
						TraceRt.ViewDirect((406011820));
						dungeonTeamData3.GloryData = gloryData;
						((DungeonComponent)(dungeonComponent)).SetDungeonTeamData((DungeonTeamData)(dungeonTeamData), ((isPlayer ? ((byte)1) : ((byte)0))) != 0);
						return (byte)(1) != 0;
					}
					IL_0133:
					obj = obj2;
					dungeonTeamData4 = dungeonTeamData7;
					dungeonTeamData2 = dungeonTeamData5;
					dungeonComponent2 = dungeonComponent3;
					num = 2;
					continue;
				}
				if (!YIUI_PeakTeamEditorComponentSystem.HasCellBox((RoomSvrRoleInfo)(role)))
				{
					break;
				}
				num = 4;
			}
			goto IL_0102;
		}

		public static void LoadTeamsIntoViewComponent(this YIUI_PeakTeamEditorComponent self, YIUI_BattleTeamEditorComponent vc)
		{
			TeamPresetComponent teamPresetComponent = default;
			TeamSaveData teamSaveData4 = default;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData4 = default;
			TeamSaveData teamSaveData = default;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = default;
			DungeonComponent dungeonComponent = default;
						goto __obf_state_459_default;
			__obf_state_459_1:
				{
					vc.EnemyBattleConf = new BattleBuildConf();
					TeamPresetComponent teamPresetComponent3 = teamPresetComponent;
					BattleBuildConf enemyBattleConf = vc.EnemyBattleConf;
					TeamSaveData teamSaveData5 = teamSaveData4;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData5 = teamExtraBuildData4;
					TraceRt.ViewEnter((26241158));
					BattleAPI.Build((TeamPresetComponent)(teamPresetComponent3), (BattleBuildConf)(enemyBattleConf), (TeamSaveData)(teamSaveData5), (BoardData)(null), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData5));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_459_3:
				{
					vc.MyTeamSaveData = teamSaveData;
					vc.MyExtraData = teamExtraBuildData;
					vc.MyBattleConf = new BattleBuildConf();
					TeamSaveData teamSaveData2 = teamSaveData;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData2 = teamExtraBuildData;
					TraceRt.ViewEnter((233705546));
					BoardData myBoardData = ((TeamSaveData)(teamSaveData2)).GetCurBoardData((VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData2), (BoardData)(null));
					TraceRt.ViewExit();
					vc.MyBoardData = myBoardData;
					TeamPresetComponent teamPresetComponent2 = teamPresetComponent;
					BattleBuildConf myBattleConf = vc.MyBattleConf;
					TeamSaveData teamSaveData3 = teamSaveData;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData3 = teamExtraBuildData;
					TraceRt.ViewEnter((144044766));
					BattleAPI.Build((TeamPresetComponent)(teamPresetComponent2), (BattleBuildConf)(myBattleConf), (TeamSaveData)(teamSaveData3), (BoardData)(null), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData3));
					TraceRt.ViewExit();
					goto IL_0078;
				}
			__obf_state_459_2:
				teamSaveData = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)(1))) != 0);
				teamExtraBuildData = ((DungeonComponent)(dungeonComponent)).GetTeamExtraBuildData((((byte)(1))) != 0);
				if (teamSaveData != null)
				{
					goto __obf_state_459_3;
				}
				goto IL_0078;
			__obf_state_459_0:
				teamSaveData4 = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				teamExtraBuildData4 = ((DungeonComponent)(dungeonComponent)).GetTeamExtraBuildData((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				if (teamSaveData4 != null)
				{
					goto __obf_state_459_1;
				}
				return;
			__obf_state_459_default:
				{
					((YIUI_BattleTeamEditorComponent)(vc)).ClearTeamSaveData();
					vc.EnemyBattleConf = null;
					dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
					teamPresetComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
					if (dungeonComponent != null)
					{
						goto __obf_state_459_2;
					}
					return;
				}
			IL_0078:
				goto __obf_state_459_0;


		}

		public static BattleTeamEditorPageData BuildPageData(this YIUI_PeakTeamEditorComponent self)
		{
			int num = 17;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent4 = default;
			BattleTeamEditorPageData battleTeamEditorPageData2 = default;
			int showMyTeamDetail = default;
			BattleTeamEditorPageData battleTeamEditorPageData = default;
			bool flag = default;
			BattleTeamEditorTeamData battleTeamEditorTeamData = default;
			List<BattleTeamEditorRoleData> list = default;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent3 = default;
			int enemyUnlockStatus = default;
			bool flag2 = default;
			BattleTeamEditorPageData battleTeamEditorPageData4 = default;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent2 = default;
			int num4 = default;
			while (true)
			{
				int num5;
				BattleTeamEditorPageData battleTeamEditorPageData3;
				YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent;
				int num2;
				BattleTeamEditorPageData battleTeamEditorPageData5;
				int num3;
				switch (num)
				{
				case 15:
					num5 = ((yIUI_BattleTeamEditorComponent4.MyBattleConf != null) ? 1 : 0);
					goto IL_021b;
				case 11:
					battleTeamEditorPageData2.showMyTeamDetail = (byte)showMyTeamDetail != 0;
					battleTeamEditorPageData.showEnemyTeamDetail = flag;
					battleTeamEditorPageData.TacticalAdjustState = 1;
					if (!flag)
					{
						num = 0;
						break;
					}
					goto case 13;
				case 0:
				{
					battleTeamEditorPageData.EnemyBattleConf = null;
					BattleTeamEditorTeamData enemyTeam = battleTeamEditorPageData.EnemyTeam;
					if (enemyTeam == null)
					{
						battleTeamEditorTeamData = enemyTeam;
						num = 13;
					}
					else
					{
						battleTeamEditorTeamData = enemyTeam;
						num = 5;
					}
					break;
				}
				case 9:
					list.Clear();
					goto case 13;
				case 7:
					yIUI_BattleTeamEditorComponent3.EnemyUnlockStatus = (EBattleIntelType)enemyUnlockStatus;
					battleTeamEditorPageData = ((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent4)).ToPageData();
					battleTeamEditorPageData.IsInBattle = (byte)(0) != 0;
					battleTeamEditorPageData3 = battleTeamEditorPageData;
					if (!flag2)
					{
						battleTeamEditorPageData4 = battleTeamEditorPageData3;
						num = 14;
						break;
					}
					goto IL_0271;
				case 14:
					battleTeamEditorPageData3 = battleTeamEditorPageData4;
					if (self.TeamID <= 0)
					{
						battleTeamEditorPageData4 = battleTeamEditorPageData3;
						num = 4;
						break;
					}
					goto IL_0271;
				case 1:
					yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
					num2 = -1;
					goto IL_0245;
				case 2:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_021b;
				case 4:
					battleTeamEditorPageData5 = battleTeamEditorPageData4;
					num3 = ((self.PeakType == (PeakType)2) ? 1 : 0);
					goto IL_027f;
				default:
					yIUI_BattleTeamEditorComponent4 = YIUI_PeakTeamEditorComponentSystem.BattleEditor();
					if (yIUI_BattleTeamEditorComponent4 != null)
					{
						num = 10;
						break;
					}
					return null;
				case 10:
					((YIUI_PeakTeamEditorComponent)(self)).LoadTeamsIntoViewComponent((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent4));
					num = ((yIUI_BattleTeamEditorComponent4.MyTeamSaveData != null) ? 15 : 2);
					break;
				case 6:
				{
					flag2 = (byte)num4 != 0;
					flag = yIUI_BattleTeamEditorComponent4.EnemyBattleConf != null;
					yIUI_BattleTeamEditorComponent4.IsInBattle = (byte)(0) != 0;
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent5 = yIUI_BattleTeamEditorComponent4;
					if (!flag)
					{
						yIUI_BattleTeamEditorComponent2 = yIUI_BattleTeamEditorComponent5;
						num = 12;
					}
					else
					{
						yIUI_BattleTeamEditorComponent2 = yIUI_BattleTeamEditorComponent5;
						num = 1;
					}
					break;
				}
				case 8:
					battleTeamEditorPageData5 = battleTeamEditorPageData4;
					num3 = 1;
					goto IL_027f;
				case 13:
				case 16:
					num = 3;
					break;
				case 5:
				{
					List<BattleTeamEditorRoleData> roles = battleTeamEditorTeamData.Roles;
					if (roles == null)
					{
						list = roles;
						num = 16;
					}
					else
					{
						list = roles;
						num = 9;
					}
					break;
				}
				case 12:
					yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
					num2 = 0;
					goto IL_0245;
				case 3:
					{
						YIUI_PeakTeamEditorComponentSystem.HideEnemyStrategyDisplay((BattleTeamEditorPageData)(battleTeamEditorPageData));
						return battleTeamEditorPageData;
					}
					IL_021b:
					num4 = num5;
					num = 6;
					break;
					IL_0271:
					battleTeamEditorPageData4 = battleTeamEditorPageData3;
					num = 8;
					break;
					IL_027f:
					showMyTeamDetail = num3;
					battleTeamEditorPageData2 = battleTeamEditorPageData5;
					num = 11;
					break;
					IL_0245:
					enemyUnlockStatus = num2;
					yIUI_BattleTeamEditorComponent3 = yIUI_BattleTeamEditorComponent;
					num = 7;
					break;
				}
			}
		}

		private static void HideEnemyStrategyDisplay(BattleTeamEditorPageData pageData)
		{
			object obj = pageData?.EnemyStrategy;
			int num = 0;
			BattleTeamEditorStrategyData battleTeamEditorStrategyData = default;
			object obj2 = default;
			BattleTeamEditorStrategyData battleTeamEditorStrategyData2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					battleTeamEditorStrategyData = (BattleTeamEditorStrategyData)obj2;
					if (battleTeamEditorStrategyData != null)
					{
						num = 1;
						continue;
					}
					return;
				case 2:
					battleTeamEditorStrategyData2.HasData = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					battleTeamEditorStrategyData2.CanOpenDetails = (byte)(0) != 0;
					battleTeamEditorStrategyData2.TacticType = (EAgainstTag)(0);
					battleTeamEditorStrategyData2.IsCounterWin = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					battleTeamEditorStrategyData2.IsCounterLose = (byte)(0) != 0;
					battleTeamEditorStrategyData2.CurAttrValueText = string.Empty;
					battleTeamEditorStrategyData2.CurAttrValue = 1913848805;
					battleTeamEditorStrategyData2.FeatureIds.Clear();
					break;
				default:
					battleTeamEditorStrategyData2 = (BattleTeamEditorStrategyData)obj;
					if (battleTeamEditorStrategyData2 != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					battleTeamEditorStrategyData.IsCounterWin = (byte)(0) != 0;
					battleTeamEditorStrategyData.IsCounterLose = (byte)(0) != 0;
					return;
				}
				obj2 = pageData?.MyStrategy;
				num = 3;
			}
		}

		public static bool CanEditStrategy(this YIUI_PeakTeamEditorComponent self)
		{
			return (((YIUI_PeakTeamEditorComponent)(self)).IsSelfLocked() ? 1 : 0) == 0;
		}

		public static bool IsSelfLocked(this YIUI_PeakTeamEditorComponent self)
		{
			int num = 14;
			PVPArenaComponent pVPArenaComponent = default;
			RoomSvrRoleInfo roomSvrRoleInfo = default;
			PVPBattlePrepareComponent pVPBattlePrepareComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 15:
					num = ((self.PeakType == PeakType.Room) ? 5 : 6);
					break;
				case 8:
					return (byte)(1) != 0;
				case 3:
					obj = ((PVPArenaComponent)(pVPArenaComponent)).BattlePrepareComp();
					goto IL_01e3;
				case 5:
					roomSvrRoleInfo = YIUI_PeakTeamEditorComponentSystem.GetSelfRole();
					num = ((roomSvrRoleInfo == null) ? 7 : 13);
					break;
				case 12:
					if (self.MatchSuccessUi)
					{
						goto IL_0051;
					}
					num = 0;
					break;
				case 10:
					if (pVPArenaComponent.CurrentPhase == (EPVPArenaPhase)8)
					{
						goto IL_010c;
					}
					goto IL_0181;
				case 11:
					return (byte)(1) != 0;
				case 13:
					return ((RoomSvrRoleInfo)(roomSvrRoleInfo)).IsReady;
				default:
					if (!((YIUI_PeakTeamEditorComponent)(self)).IsMatchingUi())
					{
						num = 12;
						break;
					}
					goto IL_0051;
				case 4:
					pVPBattlePrepareComponent = (PVPBattlePrepareComponent)obj2;
					if (pVPBattlePrepareComponent != null)
					{
						num = 1;
						break;
					}
					goto IL_00af;
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					pVPArenaComponent = YIUI_PeakTeamEditorComponentSystem.Arena();
					if (pVPArenaComponent == null)
					{
						obj = null;
						goto IL_01e3;
					}
					num = 3;
					break;
				case 2:
					if (pVPArenaComponent.CurrentPhase != (EPVPArenaPhase)7)
					{
						num = 10;
						break;
					}
					goto IL_010c;
				case 1:
					if (((PVPBattlePrepareComponent)(pVPBattlePrepareComponent)).RoomStartRunning)
					{
						num = 9;
						break;
					}
					goto IL_00af;
				case 7:
					{
						return (byte)(0) != 0;
					}
					IL_0051:
					num = 8;
					break;
					IL_01e3:
					obj2 = obj;
					num = 4;
					break;
					IL_00af:
					if (pVPArenaComponent != null)
					{
						num = 2;
						break;
					}
					goto IL_0181;
					IL_010c:
					num = 11;
					break;
					IL_0181:
					num = 15;
					break;
				}
			}
		}

		public static bool IsMatchPlay(this YIUI_PeakTeamEditorComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return self.PeakType == (PeakType)2;
				case 2:
					return (byte)(1) != 0;
				}
				num = ((self.PeakType == (PeakType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 1);
			}
		}

		public static bool IsMatchingUi(this YIUI_PeakTeamEditorComponent self)
		{
			int num = 0;
			PVPArenaComponent pVPArenaComponent = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = (self.LadderMatchingUi ? 1 : 4);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					if (((PVPArenaComponent)(pVPArenaComponent)).IsMatching())
					{
						num = 2;
						break;
					}
					goto IL_006f;
				case 1:
					return self.Busy;
				case 3:
					pVPArenaComponent = YIUI_PeakTeamEditorComponentSystem.Arena();
					if (pVPArenaComponent != null)
					{
						num = 7;
						break;
					}
					goto IL_006f;
				default:
					num = ((!((YIUI_PeakTeamEditorComponent)(self)).IsMatchPlay()) ? 5 : 3);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_006f:
					num = 6;
					break;
				}
			}
		}

		public static bool HasSelectableTeam(this YIUI_PeakTeamEditorComponent self)
		{
			int num = 0;
			List<GloryMemoryTeamBriefData> list = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return list.Count > 0;
				case 2:
					return (byte)(0) != 0;
				}
				list = YIUI_PeakTeamEditorComponentSystem.GetGloryMemoryBriefList();
				num = ((list == null) ? 2 : 1);
			}
		}

		public static bool CanEnterRoomFight(this YIUI_PeakTeamEditorComponent self)
		{
			return self.TeamID > 0;
		}

		private static List<GloryMemoryTeamBriefData> GetGloryMemoryBriefList()
		{
			int num = 2;
			Scene scene = default;
			GloryMemoryComponent gloryMemoryComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return null;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 4;
					}
					else
					{
						scene = clientScene;
						num = 3;
					}
					break;
				}
				case 3:
				{
					GloryMemoryComponent gloryMemoryComponent2 = ((Entity)(scene)).GloryMemoryComp();
					if (gloryMemoryComponent2 == null)
					{
						gloryMemoryComponent = gloryMemoryComponent2;
						num = 1;
					}
					else
					{
						gloryMemoryComponent = gloryMemoryComponent2;
						num = 0;
					}
					break;
				}
				case 1:
					return null;
				case 0:
					return gloryMemoryComponent.TeamBriefList;
				}
			}
		}

		public static RoomSvrRoleInfo GetSelfRole()
		{
			PVPArenaComponent pVPArenaComponent = default;
			RoomSvrRoomInfo roomSvrRoomInfo = default;
			PVPInviteComponent pVPInviteComponent = default;
						goto __obf_state_460_default;
			__obf_state_460_default:
				pVPArenaComponent = YIUI_PeakTeamEditorComponentSystem.Arena();
				if (pVPArenaComponent != null)
				{
					goto __obf_state_460_3;
				}
				return null;
			__obf_state_460_0:
				roomSvrRoomInfo = ((PVPInviteComponent)(pVPInviteComponent)).CurrentRoom;
				if (roomSvrRoomInfo != null)
				{
					goto __obf_state_460_2;
				}
				return null;
			__obf_state_460_3:
				pVPInviteComponent = ((PVPArenaComponent)(pVPArenaComponent)).InviteComp();
				if (pVPInviteComponent == null)
				{
					return null;
				}
				goto __obf_state_460_0;
			__obf_state_460_2:
				return YIUI_PeakTeamEditorComponentSystem.GetSelfRole((RoomSvrRoomInfo)(roomSvrRoomInfo), ((((PVPInviteComponent)(pVPInviteComponent)).IsOwner ? ((byte)1) : ((byte)0))) != 0);


		}

		public static RoomSvrRoleInfo GetOtherRole()
		{
			RoomSvrRoomInfo roomSvrRoomInfo = default;
			PVPInviteComponent pVPInviteComponent = default;
			PVPArenaComponent pVPArenaComponent = default;
						goto __obf_state_461_default;
			__obf_state_461_1:
				roomSvrRoomInfo = ((PVPInviteComponent)(pVPInviteComponent)).CurrentRoom;
				if (roomSvrRoomInfo == null)
				{
					return null;
				}
				goto __obf_state_461_0;
			__obf_state_461_default:
				pVPArenaComponent = YIUI_PeakTeamEditorComponentSystem.Arena();
				if (pVPArenaComponent == null)
				{
					return null;
				}
				goto __obf_state_461_3;
			__obf_state_461_3:
				pVPInviteComponent = ((PVPArenaComponent)(pVPArenaComponent)).InviteComp();
				if (pVPInviteComponent == null)
				{
					return null;
				}
				goto __obf_state_461_1;
			__obf_state_461_0:
				return YIUI_PeakTeamEditorComponentSystem.GetOtherRole((RoomSvrRoomInfo)(roomSvrRoomInfo), ((((PVPInviteComponent)(pVPInviteComponent)).IsOwner ? ((byte)1) : ((byte)0))) != 0);


		}

		private static RoomSvrRoleInfo GetSelfRole(RoomSvrRoomInfo room, bool isOwner)
		{
			return ((!isOwner) ? 0 : 1) switch
			{
				1 => ((RoomSvrRoomInfo)(room)).Owner, 
				_ => ((RoomSvrRoomInfo)(room)).Guest, 
			};
		}

		private static RoomSvrRoleInfo GetOtherRole(RoomSvrRoomInfo room, bool isOwner)
		{
			return ((!isOwner) ? 0 : 1) switch
			{
				1 => ((RoomSvrRoomInfo)(room)).Guest, 
				_ => ((RoomSvrRoomInfo)(room)).Owner, 
			};
		}

		public static bool IsRolePresent(RoomSvrRoleInfo role)
		{
			int num = ((role != null) ? 0 : 4);
						goto __obf_state_462_2;
			__obf_state_462_0:
				if (((RoomSvrRoleInfo)(role)).HasName)
				{
					goto __obf_state_462_1;
				}
				goto IL_0033;
			__obf_state_462_2:
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			__obf_state_462_1:
				if (!string.IsNullOrEmpty(((RoomSvrRoleInfo)(role)).Name))
				{
					goto __obf_state_462_2;
				}
				goto IL_0033;
			__obf_state_462_default:
				return (byte)(0) != 0;
			__obf_state_462_3:
				{
					return ((RoomSvrRoleInfo)(role)).HasLevel;
				}
			IL_0033:
				goto __obf_state_462_3;


		}

		public static bool IsRoleReady(RoomSvrRoleInfo role)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((RoomSvrRoleInfo)(role)).IsReady;
				case 0:
					return (byte)(0) != 0;
				}
				num = (YIUI_PeakTeamEditorComponentSystem.IsRolePresent((RoomSvrRoleInfo)(role)) ? 2 : 0);
			}
		}

		public static bool IsBothReady()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return YIUI_PeakTeamEditorComponentSystem.IsRoleReady((RoomSvrRoleInfo)(YIUI_PeakTeamEditorComponentSystem.GetOtherRole()));
				case 0:
					return (byte)(0) != 0;
				}
				num = ((!YIUI_PeakTeamEditorComponentSystem.IsRoleReady((RoomSvrRoleInfo)(YIUI_PeakTeamEditorComponentSystem.GetSelfRole()))) ? 0 : 2);
			}
		}

		public static bool HasCellBox(RoomSvrRoleInfo role)
		{
			int num = ((role != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = ((((RoomSvrRoleInfo)(role)).PlayerInfo != null) ? 5 : 0);
					break;
				case 5:
					num = ((((FightPlayer)(((RoomSvrRoleInfo)(role)).PlayerInfo)).CellBoxTeam == null) ? 3 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					return ((CellBoxTeamInfo)(((FightPlayer)(((RoomSvrRoleInfo)(role)).PlayerInfo)).CellBoxTeam)).Info != null;
				}
			}
		}

		public static bool HasEnemyTeamInfo()
		{
			int num = 0;
			DungeonComponent dungeonComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
					return ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)(0))) != 0) != null;
				}
				dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
				num = ((dungeonComponent != null) ? 2 : 1);
			}
		}

		public static bool HasLadderEnemyPreview()
		{
			return YIUI_PeakTeamEditorComponentSystem.HasEnemyTeamInfo();
		}

		private static void ClearEnemyDungeonTeam()
		{
			int num = 3;
			Scene scene = default;
			object obj3 = default;
			object obj = default;
			while (true)
			{
				object obj4;
				switch (num)
				{
				case 2:
					obj4 = null;
					goto IL_0065;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 2;
					}
					else
					{
						scene = clientScene;
						num = 5;
					}
					break;
				}
				case 5:
					obj4 = ((Entity)(scene)).DungeonComp();
					goto IL_0065;
				case 4:
				{
					object obj2 = obj3;
					if (obj2 == null)
					{
						obj = obj2;
						num = 1;
					}
					else
					{
						obj = obj2;
						num = 0;
					}
					break;
				}
				case 1:
					return;
				case 0:
					{
						((DungeonComponent)(obj)).SetDungeonTeamData((DungeonTeamData)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_0065:
					obj3 = obj4;
					num = 4;
					break;
				}
			}
		}

		private static void ClearPvpDungeonTeamsLocal()
		{
			int num = 4;
			DungeonComponent dungeonComponent = default;
			object obj = default;
			Scene scene = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					obj2 = null;
					goto IL_0068;
				case 0:
					dungeonComponent = (DungeonComponent)obj;
					if (dungeonComponent == null)
					{
						return;
					}
					num = 1;
					continue;
				case 3:
					obj2 = ((Entity)(scene)).DungeonComp();
					goto IL_0068;
				case 1:
					{
						((DungeonComponent)(dungeonComponent)).SetDungeonTeamData((DungeonTeamData)(null), (((byte)(1))) != 0);
						((DungeonComponent)(dungeonComponent)).SetDungeonTeamData((DungeonTeamData)(null), (((byte)(0))) != 0);
						return;
					}
					IL_0068:
					obj = obj2;
					num = 0;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 2;
				}
				else
				{
					scene = clientScene;
					num = 3;
				}
			}
		}

		public static int GetInviteCode()
		{
			int num = 0;
			PVPInviteComponent pVPInviteComponent = default;
			PVPArenaComponent pVPArenaComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					pVPInviteComponent = ((PVPArenaComponent)(pVPArenaComponent)).InviteComp();
					num = ((pVPInviteComponent != null) ? 4 : 1);
					break;
				case 1:
					return 0;
				default:
					pVPArenaComponent = YIUI_PeakTeamEditorComponentSystem.Arena();
					num = ((pVPArenaComponent != null) ? 3 : 2);
					break;
				case 2:
					return 0;
				case 4:
					return ((PVPInviteComponent)(pVPInviteComponent)).InviteCode;
				}
			}
		}

		[AsyncStateMachine(typeof(<EnsureDefaultGloryMemoryAsync>d__37))]
		public unsafe static ETTask<bool> EnsureDefaultGloryMemoryAsync(this YIUI_PeakTeamEditorComponent self)
		{
			<EnsureDefaultGloryMemoryAsync>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadTeamBriefInfoAsync>d__38))]
		public unsafe static ETTask<bool> LoadTeamBriefInfoAsync(this YIUI_PeakTeamEditorComponent self)
		{
			<LoadTeamBriefInfoAsync>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ApplySelectedTeamToDungeon>d__39))]
		public unsafe static ETTask<bool> ApplySelectedTeamToDungeon(this YIUI_PeakTeamEditorComponent self, int teamId, int slotId)
		{
			<ApplySelectedTeamToDungeon>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.teamId = teamId;
			obj.slotId = slotId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnConfirmTeam>d__40))]
		public unsafe static ETTask OnConfirmTeam(this YIUI_PeakTeamEditorComponent self, int teamId, int slotId)
		{
			<OnConfirmTeam>d__40 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.teamId = teamId;
			obj.slotId = slotId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ApplyConfirmedTeamAsync>d__41))]
		private unsafe static ETTask<bool> ApplyConfirmedTeamAsync(this YIUI_PeakTeamEditorComponent self, int teamId, int slotId)
		{
			<ApplyConfirmedTeamAsync>d__41 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.teamId = teamId;
			obj.slotId = slotId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SyncSelectedTeamToRoomIfNeeded>d__42))]
		private unsafe static ETTask<bool> SyncSelectedTeamToRoomIfNeeded(this YIUI_PeakTeamEditorComponent self, int teamId, int slotId)
		{
			<SyncSelectedTeamToRoomIfNeeded>d__42 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.teamId = teamId;
			obj.slotId = slotId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GetTeamSlotDetailInfo>d__43))]
		private unsafe static ETTask<GloryMemorySlotDetailData> GetTeamSlotDetailInfo(this YIUI_PeakTeamEditorComponent self, int teamId, int slotId, bool allowFallback = true)
		{
			<GetTeamSlotDetailInfo>d__43 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>.Create();
			obj.teamId = teamId;
			obj.slotId = slotId;
			obj.allowFallback = allowFallback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static GloryMemorySlotDetailData FindSlotDetailByKey(List<GloryMemorySlotDetailData> slotList, int slotKey)
		{
			<>c__DisplayClass44_0 obj = default;
						goto __obf_state_463_default;
			__obf_state_463_3:
				if (obj.slotKey < 0)
				{
					goto IL_003b;
				}
				goto __obf_state_463_2;
			__obf_state_463_2:
				{
					GloryMemorySlotDetailData gloryMemorySlotDetailData = slotList.Find(obj.<FindSlotDetailByKey>b__0);
					if (gloryMemorySlotDetailData != null)
					{
						return gloryMemorySlotDetailData;
					}
					goto __obf_state_463_0;
				}
			__obf_state_463_default:
				obj = new <>c__DisplayClass44_0();
				obj.slotKey = slotKey;
				if (slotList != null)
				{
					goto __obf_state_463_3;
				}
				goto IL_003b;
			__obf_state_463_0:
				{
					return slotList.Find(obj.<FindSlotDetailByKey>b__1);
				}
			IL_003b:
				return null;


		}

		private static bool TryPickDefaultTeam(List<GloryMemoryTeamBriefData> list, out int teamId, out int slotId)
		{
			int num = 9;
			<>c__DisplayClass45_0 obj3 = default;
			int prefTeamId = default;
			bool flag = default;
			<>c__DisplayClass45_0 obj2 = default;
			LocalStorageComponent localStorageComponent = default;
			string text = default;
			int result = default;
			GloryMemoryTeamBriefData gloryMemoryTeamBriefData = default;
			object obj8 = default;
			<>c__DisplayClass45_0 obj7 = default;
			GloryMemorySlotBriefData gloryMemorySlotBriefData = default;
			Scene scene = default;
			object obj5 = default;
			while (true)
			{
				object obj9;
				<>c__DisplayClass45_0 obj4;
				int num2;
				object obj;
				switch (num)
				{
				case 10:
					obj3.prefTeamId = prefTeamId;
					flag = (byte)(0) != 0;
					obj2.prefSlotId = 0;
					if (localStorageComponent == null)
					{
						obj9 = null;
						goto IL_038f;
					}
					num = 13;
					break;
				case 0:
					return (byte)(0) != 0;
				case 22:
					if (int.TryParse(text, out result))
					{
						num = 15;
						break;
					}
					goto IL_0145;
				case 1:
					gloryMemoryTeamBriefData = list.Find(obj2.<TryPickDefaultTeam>b__0);
					goto IL_0212;
				case 13:
					obj9 = ((LocalStorageComponent)(localStorageComponent)).GetStringAccountPref((string)("CoachSelectSLotId"), (string)(null));
					goto IL_038f;
				case 6:
					text = (string)obj8;
					if (!string.IsNullOrEmpty(text))
					{
						num = 22;
						break;
					}
					goto IL_0145;
				case 4:
					obj4 = obj7;
					num2 = ((LocalStorageComponent)(localStorageComponent)).GetIntAccountPref((string)("CoachSelectTeamId"), (ExprUtility.Multiply((-1691519837), (0))));
					goto IL_037f;
				case 15:
					obj2.prefSlotId = result;
					flag = (byte)(1) != 0;
					goto IL_0145;
				case 5:
					obj4 = obj7;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_037f;
				case 18:
					return (byte)(0) != 0;
				case 14:
					gloryMemorySlotBriefData = null;
					if (flag)
					{
						num = 19;
						break;
					}
					goto IL_006f;
				case 3:
					gloryMemoryTeamBriefData = YIUI_PeakTeamEditorComponentSystem.FindMaxPointTeam((List<GloryMemoryTeamBriefData>)(list));
					goto IL_01d1;
				case 7:
					obj = null;
					goto IL_0355;
				case 8:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 7;
					}
					else
					{
						scene = clientScene;
						num = 20;
					}
					break;
				}
				case 12:
					if (list.Count != 0)
					{
						num = 8;
						break;
					}
					goto IL_01f7;
				case 2:
					gloryMemoryTeamBriefData = null;
					if (obj2.prefTeamId != 0)
					{
						num = 1;
						break;
					}
					goto IL_0212;
				case 17:
				{
					localStorageComponent = (LocalStorageComponent)obj5;
					<>c__DisplayClass45_0 obj6 = obj2;
					if (localStorageComponent == null)
					{
						obj7 = obj6;
						num = 5;
					}
					else
					{
						obj7 = obj6;
						num = 4;
					}
					break;
				}
				case 19:
					gloryMemorySlotBriefData = gloryMemoryTeamBriefData.SlotList.Find(obj2.<TryPickDefaultTeam>b__1);
					goto IL_006f;
				default:
					obj2 = new <>c__DisplayClass45_0();
					teamId = ExprUtility.Multiply((-1691519837), (0));
					slotId = ExprUtility.Multiply((-1691519837), (0));
					if (list != null)
					{
						num = 12;
						break;
					}
					goto IL_01f7;
				case 16:
					return (byte)(0) != 0;
				case 20:
					obj = ((Entity)(scene)).LocalStorageComp();
					goto IL_0355;
				case 11:
					gloryMemorySlotBriefData = YIUI_PeakTeamEditorComponentSystem.FindMaxPointSlot((List<GloryMemorySlotBriefData>)(gloryMemoryTeamBriefData.SlotList));
					goto IL_00be;
				case 21:
					{
						teamId = gloryMemoryTeamBriefData.TeamId;
						slotId = gloryMemorySlotBriefData.SlotId;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_037f:
					prefTeamId = num2;
					obj3 = obj4;
					num = 10;
					break;
					IL_038f:
					obj8 = obj9;
					num = 6;
					break;
					IL_01f7:
					num = 18;
					break;
					IL_0212:
					if (gloryMemoryTeamBriefData == null)
					{
						num = 3;
						break;
					}
					goto IL_01d1;
					IL_0145:
					num = 2;
					break;
					IL_0355:
					obj5 = obj;
					num = 17;
					break;
					IL_01d1:
					num = ((gloryMemoryTeamBriefData != null) ? 14 : 0);
					break;
					IL_006f:
					if (gloryMemorySlotBriefData == null)
					{
						num = 11;
						break;
					}
					goto IL_00be;
					IL_00be:
					num = ((gloryMemorySlotBriefData == null) ? 16 : 21);
					break;
				}
			}
		}

		private static bool HasSlot(GloryMemoryTeamBriefData team)
		{
			int num;
			if (team != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0054;
			IL_0054:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					return team.SlotList.Count > 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				if (team.SlotList == null)
				{
					break;
				}
				num = 0;
			}
			goto IL_0054;
		}

		private static GloryMemoryTeamBriefData FindMaxPointTeam(List<GloryMemoryTeamBriefData> list)
		{
			switch (0)
			{
			default:
			{
				GloryMemoryTeamBriefData result = null;
				int num = -1;
				List<GloryMemoryTeamBriefData>.Enumerator enumerator = list.GetEnumerator();
				try
				{
					GloryMemoryTeamBriefData current = default;
					GloryMemorySlotBriefData current2 = default;
					while (true)
					{
						switch (0)
						{
						}
						if (enumerator.MoveNext())
						{
							int num2 = 0;
							while (true)
							{
								switch (num2)
								{
								default:
									current = enumerator.Current;
									if (current.SlotList != null)
									{
										goto IL_004b;
									}
									break;
								case 1:
								{
									List<GloryMemorySlotBriefData>.Enumerator enumerator2 = current.SlotList.GetEnumerator();
									try
									{
										while (true)
										{
											IL_00dd:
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
													goto end_IL_0088;
												default:
													current2 = enumerator2.Current;
													if (current2.Point > num)
													{
														num2 = 2;
														continue;
													}
													break;
												case 2:
													num = current2.Point;
													result = current;
													break;
												}
												goto IL_00dd;
												continue;
												end_IL_0088:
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
								IL_004b:
								num2 = 1;
							}
							continue;
						}
						return result;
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

		private static GloryMemorySlotBriefData FindMaxPointSlot(List<GloryMemorySlotBriefData> slotList)
		{
			if (slotList != null)
			{
				switch (0)
				{
				default:
				{
					GloryMemorySlotBriefData result = null;
					int num = -2147483648;
					List<GloryMemorySlotBriefData>.Enumerator enumerator = slotList.GetEnumerator();
					try
					{
						GloryMemorySlotBriefData current = default;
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
										num2 = 2;
										continue;
									}
									return result;
								default:
									current = enumerator.Current;
									if (current.Point > num)
									{
										num2 = 0;
										continue;
									}
									break;
								case 0:
									num = current.Point;
									result = current;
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
			return null;
		}

		private static GloryMemorySlotDetailData FindMaxPointSlotDetail(List<GloryMemorySlotDetailData> slotList)
		{
			if (slotList == null)
			{
				return null;
			}
			switch (0)
			{
			default:
			{
				GloryMemorySlotDetailData result = null;
				int num = -2147483648;
				List<GloryMemorySlotDetailData>.Enumerator enumerator = slotList.GetEnumerator();
				try
				{
					GloryMemorySlotDetailData current = default;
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
									num2 = 2;
									continue;
								}
								return result;
							case 0:
								num = current.Point;
								result = current;
								break;
							default:
								current = enumerator.Current;
								if (current.Point > num)
								{
									num2 = 0;
									continue;
								}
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

		[AsyncStateMachine(typeof(<TryCancelMatch>d__50))]
		public unsafe static ETTask TryCancelMatch(PVPArenaComponent arena)
		{
			<TryCancelMatch>d__50 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.arena = arena;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool Tick(this YIUI_PeakTeamEditorComponent self, float deltaTime)
		{
			int num = 1;
			PVPArenaComponent pVPArenaComponent = default;
			PVPBattlePrepareComponent pVPBattlePrepareComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					obj2 = null;
					goto IL_0085;
				case 0:
					obj2 = ((PVPArenaComponent)(pVPArenaComponent)).BattlePrepareComp();
					goto IL_0085;
				case 4:
					return (byte)(0) != 0;
				case 5:
					pVPBattlePrepareComponent = (PVPBattlePrepareComponent)obj;
					num = ((pVPBattlePrepareComponent != null) ? 3 : 4);
					continue;
				case 3:
					{
						int num2 = ((PVPBattlePrepareComponent)(pVPBattlePrepareComponent)).GetPreBattleRemainSec();
						bool result = ((self.LastCountdownSec == num2) ? 1 : 0) == 0;
						self.LastCountdownSec = num2;
						return result;
					}
					IL_0085:
					obj = obj2;
					num = 5;
					continue;
				}
				PVPArenaComponent pVPArenaComponent2 = YIUI_PeakTeamEditorComponentSystem.Arena();
				if (pVPArenaComponent2 == null)
				{
					pVPArenaComponent = pVPArenaComponent2;
					num = 2;
				}
				else
				{
					pVPArenaComponent = pVPArenaComponent2;
					num = 0;
				}
			}
		}

		public static void OnEnterPreBattle(this YIUI_PeakTeamEditorComponent self)
		{
			self.MatchSuccessUi = (byte)(0) != 0;
			self.LadderMatchingUi = (byte)(0) != 0;
		}

		public static void ApplyMovedBattleOrder(this YIUI_PeakTeamEditorComponent self)
		{
			int num = 16;
			TeamSaveData teamSaveData2 = default;
			TeamSaveData teamSaveData = default;
			CellBoxInfoMsg cellBoxInfoMsg = default;
			PVPArenaComponent pVPArenaComponent2 = default;
			Scene scene = default;
			GloryMemoryComponent gloryMemoryComponent = default;
			DungeonComponent dungeonComponent = default;
			Scene scene2 = default;
			object obj = default;
			object obj7 = default;
			object obj10 = default;
			GloryMemorySlotDetailData gloryMemorySlotDetailData = default;
			object obj11 = default;
			BoardInfo boardInfo = default;
			RoomSvrRoleInfo roomSvrRoleInfo = default;
			object obj6 = default;
			object obj5 = default;
			CellBoxTeamInfo cellBoxTeamInfo = default;
			int num2 = default;
			while (true)
			{
				object obj9;
				object obj3;
				object obj4;
				object obj8;
				object obj2;
				switch (num)
				{
				case 32:
					if (teamSaveData2 != teamSaveData)
					{
						num = 0;
						break;
					}
					goto IL_0281;
				case 13:
					if (self.PeakType == (PeakType)2)
					{
						if (teamSaveData2 == null)
						{
							return;
						}
						num = 12;
					}
					else
					{
						if (cellBoxInfoMsg == null)
						{
							return;
						}
						num = 22;
					}
					break;
				case 12:
					if (teamSaveData2.dataSource == (ESaveDataSource)3)
					{
						num = 30;
						break;
					}
					return;
				case 7:
				{
					PVPArenaComponent pVPArenaComponent = YIUI_PeakTeamEditorComponentSystem.Arena();
					if (pVPArenaComponent == null)
					{
						pVPArenaComponent2 = pVPArenaComponent;
						num = 10;
					}
					else
					{
						pVPArenaComponent2 = pVPArenaComponent;
						num = 27;
					}
					break;
				}
				case 14:
				{
					GloryMemoryComponent gloryMemoryComponent2 = ((Entity)(scene)).GloryMemoryComp();
					if (gloryMemoryComponent2 == null)
					{
						gloryMemoryComponent = gloryMemoryComponent2;
						num = 9;
					}
					else
					{
						gloryMemoryComponent = gloryMemoryComponent2;
						num = 11;
					}
					break;
				}
				case 26:
					obj9 = null;
					goto IL_054e;
				case 20:
					if (teamSaveData.selectBoardIdx >= teamSaveData.boardList.Count)
					{
						return;
					}
					num = 2;
					break;
				case 30:
				{
					TeamSaveData teamSaveData3 = teamSaveData2;
					TraceRt.ViewEnter((128527284));
					((TeamSaveData)(teamSaveData3)).SaveData();
					TraceRt.ViewExit();
					return;
				}
				case 35:
					obj3 = null;
					goto IL_0578;
				case 34:
					obj4 = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)(1))) != 0);
					goto IL_04de;
				default:
				{
					Scene clientScene2 = YIUIComponent.ClientScene;
					if (clientScene2 == null)
					{
						scene2 = clientScene2;
						num = 15;
					}
					else
					{
						scene2 = clientScene2;
						num = 5;
					}
					break;
				}
				case 4:
					if (obj != null)
					{
						num = 6;
						break;
					}
					goto IL_02b9;
				case 29:
				{
					object obj12 = obj7;
					if (obj12 == null)
					{
						obj10 = obj12;
						num = 26;
					}
					else
					{
						obj10 = obj12;
						num = 19;
					}
					break;
				}
				case 27:
					obj8 = ((PVPArenaComponent)(pVPArenaComponent2)).TeamSaveData;
					goto IL_05a2;
				case 36:
					gloryMemorySlotDetailData = YIUI_PeakTeamEditorComponentSystem.FindSlotDetailByKey((List<GloryMemorySlotDetailData>)(obj11), (self.SlotID));
					if (gloryMemorySlotDetailData == null)
					{
						obj3 = null;
						goto IL_0578;
					}
					num = 21;
					break;
				case 19:
					obj9 = ((GloryMemoryTeamDetailData)obj10).SlotList;
					goto IL_054e;
				case 22:
					if (self.TeamID <= 0)
					{
						return;
					}
					num = 33;
					break;
				case 0:
					YIUI_PeakTeamEditorComponentSystem.CopyBoardState((BoardInfo)(boardInfo), (TeamSaveData)(teamSaveData2));
					goto IL_0281;
				case 10:
					obj8 = null;
					goto IL_05a2;
				case 5:
				{
					DungeonComponent dungeonComponent2 = ((Entity)(scene2)).DungeonComp();
					if (dungeonComponent2 == null)
					{
						dungeonComponent = dungeonComponent2;
						num = 23;
					}
					else
					{
						dungeonComponent = dungeonComponent2;
						num = 34;
					}
					break;
				}
				case 17:
					roomSvrRoleInfo = YIUI_PeakTeamEditorComponentSystem.GetSelfRole();
					if (YIUI_PeakTeamEditorComponentSystem.HasCellBox((RoomSvrRoleInfo)(roomSvrRoleInfo)))
					{
						num = 3;
						break;
					}
					goto IL_0254;
				case 9:
					obj2 = null;
					goto IL_0524;
				case 8:
					teamSaveData2 = (TeamSaveData)obj6;
					if (teamSaveData2 != null)
					{
						num = 32;
						break;
					}
					goto IL_0281;
				case 28:
					teamSaveData = (TeamSaveData)obj5;
					if (teamSaveData == null)
					{
						return;
					}
					num = 31;
					break;
				case 15:
					obj4 = null;
					goto IL_04de;
				case 3:
					YIUI_PeakTeamEditorComponentSystem.PatchCellBoxBoard((CellBoxInfoMsg)(((CellBoxTeamInfo)(((FightPlayer)(((RoomSvrRoleInfo)(roomSvrRoleInfo)).PlayerInfo)).CellBoxTeam)).Info), (BoardInfo)(boardInfo));
					goto IL_0254;
				case 21:
				{
					CellBoxTeamInfo cellBox = gloryMemorySlotDetailData.CellBox;
					if (cellBox == null)
					{
						cellBoxTeamInfo = cellBox;
						num = 35;
					}
					else
					{
						cellBoxTeamInfo = cellBox;
						num = 24;
					}
					break;
				}
				case 23:
					obj4 = null;
					goto IL_04de;
				case 25:
				{
					YIUI_PeakTeamEditorComponentSystem.SyncBriefMemberOrder((self.TeamID), (self.SlotID), (BoardInfo)(boardInfo));
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 1;
					}
					else
					{
						scene = clientScene;
						num = 14;
					}
					break;
				}
				case 1:
					obj2 = null;
					goto IL_0524;
				case 2:
					boardInfo = teamSaveData.boardList[teamSaveData.selectBoardIdx];
					cellBoxInfoMsg = null;
					num2 = self.SlotID;
					if (self.PeakType != (PeakType)2)
					{
						num = 18;
						break;
					}
					goto IL_02b9;
				case 24:
					obj3 = ((CellBoxTeamInfo)(cellBoxTeamInfo)).Info;
					goto IL_0578;
				case 6:
					cellBoxInfoMsg = ((CellBoxTeamInfo)(gloryMemorySlotDetailData.CellBox)).Info;
					num2 = gloryMemorySlotDetailData.ThirdKey;
					YIUI_PeakTeamEditorComponentSystem.PatchCellBoxBoard((CellBoxInfoMsg)(cellBoxInfoMsg), (BoardInfo)(boardInfo));
					goto IL_02b9;
				case 11:
					obj2 = ((GloryMemoryComponent)(gloryMemoryComponent)).GetTeamDetailDataById((self.TeamID));
					goto IL_0524;
				case 18:
					if (self.TeamID > 0)
					{
						num = 25;
						break;
					}
					goto IL_02b9;
				case 31:
					if (teamSaveData.selectBoardIdx >= 0)
					{
						num = 20;
						break;
					}
					return;
				case 33:
					{
						((ETTask)(YIUI_PeakTeamEditorComponentSystem.UploadGloryBattleOrder((self.TeamID), (num2), (CellBoxInfoMsg)(cellBoxInfoMsg)))).Coroutine();
						return;
					}
					IL_02b9:
					num = 17;
					break;
					IL_04de:
					obj5 = obj4;
					num = 28;
					break;
					IL_0524:
					obj7 = obj2;
					num = 29;
					break;
					IL_0578:
					obj = obj3;
					num = 4;
					break;
					IL_0254:
					num = 7;
					break;
					IL_0281:
					num = 13;
					break;
					IL_054e:
					obj11 = obj9;
					num = 36;
					break;
					IL_05a2:
					obj6 = obj8;
					num = 8;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<SyncCurrentCellBoxToServerAsync>d__54))]
		public unsafe static ETTask<bool> SyncCurrentCellBoxToServerAsync(this YIUI_PeakTeamEditorComponent self)
		{
			<SyncCurrentCellBoxToServerAsync>d__54 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<UploadGloryBattleOrder>d__55))]
		private unsafe static ETTask UploadGloryBattleOrder(int teamId, int slotId, CellBoxInfoMsg info)
		{
			<UploadGloryBattleOrder>d__55 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.teamId = teamId;
			obj.slotId = slotId;
			obj.info = info;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void PatchCellBoxBoard(CellBoxInfoMsg info, BoardInfo board)
		{
			int num = 3;
			int num2 = default;
			CellBoxBoardInfoMsg cellBoxBoardInfoMsg = default;
			object obj = default;
			object obj3 = default;
			CellBoxBoardChessInfoMsg cellBoxBoardChessInfoMsg = default;
			int num3 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0187;
				case 0:
					if (num2 < ((RepeatedField<CellBoxBoardChessInfoMsg>)(((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).ChessList)).Count)
					{
						num = 9;
						break;
					}
					obj = board?.TacticList;
					num = 8;
					break;
				case 8:
					if (obj != null)
					{
						num = 10;
						break;
					}
					return;
				case 6:
					if (obj3 != null)
					{
						num = 5;
						break;
					}
					goto IL_016c;
				case 7:
					obj2 = ((CellBoxBoardChessInfoMsg)(cellBoxBoardChessInfoMsg)).Info;
					goto IL_01f7;
				case 9:
					cellBoxBoardChessInfoMsg = ((RepeatedField<CellBoxBoardChessInfoMsg>)(((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).ChessList))[(num2)];
					if (cellBoxBoardChessInfoMsg == null)
					{
						obj2 = null;
						goto IL_01f7;
					}
					num = 7;
					break;
				case 5:
					num3 = YIUI_PeakTeamEditorComponentSystem.FindCharacterIdx((BoardInfo)(board), (((CellBoxChessInfoMsg)(((CellBoxBoardChessInfoMsg)(cellBoxBoardChessInfoMsg)).Info)).InstanceId), (((CellBoxChessInfoMsg)(((CellBoxBoardChessInfoMsg)(cellBoxBoardChessInfoMsg)).Info)).ChessId));
					if (num3 > 0)
					{
						num = 2;
						break;
					}
					goto IL_016c;
				case 2:
					((CellBoxBoardChessInfoMsg)(cellBoxBoardChessInfoMsg)).Idx = (num3);
					goto IL_016c;
				default:
					cellBoxBoardInfoMsg = YIUI_PeakTeamEditorComponentSystem.FindCellBoxBoard((CellBoxInfoMsg)(info), (BoardInfo)(board));
					if (cellBoxBoardInfoMsg == null)
					{
						return;
					}
					num = 1;
					break;
				case 10:
					((RepeatedField<int>)(((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).TacticList)).Clear();
					((RepeatedField<int>)(((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).TacticList)).AddRange((IEnumerable<int>)(board.TacticList));
					return;
				case 1:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0187;
					}
					IL_016c:
					num = 4;
					break;
					IL_01f7:
					obj3 = obj2;
					num = 6;
					break;
					IL_0187:
					num = 0;
					break;
				}
			}
		}

		private static CellBoxBoardInfoMsg FindCellBoxBoard(CellBoxInfoMsg info, BoardInfo board)
		{
			if (info != null && board != null)
			{
				int num = 3;
				CellBoxBoardInfoMsg cellBoxBoardInfoMsg2 = default;
				int num2 = default;
				CellBoxBoardInfoMsg cellBoxBoardInfoMsg = default;
				while (true)
				{
					switch (num)
					{
					case 7:
						if (board.InstanceID != 0)
						{
							num = 2;
							continue;
						}
						goto IL_019a;
					case 0:
						cellBoxBoardInfoMsg2 = ((RepeatedField<CellBoxBoardInfoMsg>)(((CellBoxInfoMsg)(info)).BoardList))[(num2)];
						if (cellBoxBoardInfoMsg2 != null)
						{
							num = 7;
							continue;
						}
						goto IL_01a7;
					case 4:
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_006d;
					case 2:
						if (((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg2)).InstanceId == board.InstanceID)
						{
							return cellBoxBoardInfoMsg2;
						}
						goto IL_019a;
					case 9:
						if (((RepeatedField<CellBoxBoardInfoMsg>)(((CellBoxInfoMsg)(info)).BoardList)).Count != (1))
						{
							return null;
						}
						num = 6;
						continue;
					case 1:
						if (((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg2)).BoardId == board.boardID)
						{
							cellBoxBoardInfoMsg = cellBoxBoardInfoMsg2;
						}
						goto IL_01a7;
					case 8:
						cellBoxBoardInfoMsg = null;
						num2 = 0;
						goto IL_006d;
					case 5:
						if (num2 >= ((RepeatedField<CellBoxBoardInfoMsg>)(((CellBoxInfoMsg)(info)).BoardList)).Count)
						{
							if (cellBoxBoardInfoMsg != null)
							{
								return cellBoxBoardInfoMsg;
							}
							num = 9;
						}
						else
						{
							num = 0;
						}
						continue;
					case 6:
						{
							return ((RepeatedField<CellBoxBoardInfoMsg>)(((CellBoxInfoMsg)(info)).BoardList))[(0)];
						}
						IL_006d:
						num = 5;
						continue;
						IL_019a:
						num = 1;
						continue;
						IL_01a7:
						num = 4;
						continue;
					}
					if (((RepeatedField<CellBoxBoardInfoMsg>)(((CellBoxInfoMsg)(info)).BoardList)).Count != 0)
					{
						num = 8;
						continue;
					}
					break;
				}
			}
			return null;
		}

		private static void CopyBoardState(BoardInfo from, TeamSaveData to)
		{
			if (from == null)
			{
				return;
			}
			object obj = to?.boardList;
			int num = 15;
			int num3 = default;
			BoardInfo boardInfo = default;
			int num2 = default;
			int num4 = default;
			ChessBoardData chessBoardData2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (obj == null)
					{
						return;
					}
					num = 17;
					break;
				case 6:
					if (to.selectBoardIdx >= 0)
					{
						num = 9;
						break;
					}
					goto IL_006a;
				case 2:
					if (from.TacticList != null)
					{
						num = 16;
						break;
					}
					return;
				case 13:
					num3 = 0;
					goto IL_0076;
				case 4:
					boardInfo = to.boardList[num2];
					goto IL_02d4;
				case 0:
					num2 = 0;
					goto IL_015f;
				case 10:
					num4 = YIUI_PeakTeamEditorComponentSystem.FindCharacterIdx((BoardInfo)(from), (chessBoardData2.info.instanceID), (((ChessBoardData)(chessBoardData2)).id));
					if (num4 > 0)
					{
						num = 7;
						break;
					}
					goto IL_0061;
				case 18:
					chessBoardData2 = boardInfo.ChessData[num3];
					if (YIUI_PeakTeamEditorComponentSystem.IsCharacterChess((((ChessBoardData)(chessBoardData2)).id)))
					{
						num = 10;
						break;
					}
					goto IL_0061;
				case 7:
				{
					ChessBoardData chessBoardData = chessBoardData2;
					int idx = num4;
					TraceRt.ViewDirect((38582873));
					chessBoardData.idx = idx;
					goto IL_0061;
				}
				case 16:
					boardInfo.TacticList.Clear();
					boardInfo.TacticList.AddRange(from.TacticList);
					return;
				case 5:
					boardInfo = to.boardList[to.selectBoardIdx];
					goto IL_006a;
				case 14:
					boardInfo = null;
					if (from.InstanceID != 0)
					{
						num = 0;
						break;
					}
					goto IL_02d4;
				case 1:
					if (num2 < to.boardList.Count)
					{
						num = 8;
						break;
					}
					goto IL_02d4;
				case 12:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0076;
				case 9:
					if (to.selectBoardIdx < to.boardList.Count)
					{
						num = 5;
						break;
					}
					goto IL_006a;
				case 11:
					num2 += 1;
					goto IL_015f;
				case 17:
					if (to.boardList.Count == 0)
					{
						return;
					}
					num = 14;
					break;
				case 3:
					num = ((num3 < boardInfo.ChessData.Count) ? 18 : 2);
					break;
				case 8:
					{
						num = ((to.boardList[num2].InstanceID == from.InstanceID) ? 4 : 11);
						break;
					}
					IL_015f:
					num = 1;
					break;
					IL_02d4:
					if (boardInfo == null)
					{
						num = 6;
						break;
					}
					goto IL_006a;
					IL_0076:
					num = 3;
					break;
					IL_006a:
					if (boardInfo == null)
					{
						return;
					}
					num = 13;
					break;
					IL_0061:
					num = 12;
					break;
				}
			}
		}

		private static int FindCharacterIdx(BoardInfo board, int instanceId, int chessId)
		{
			object obj = board?.ChessData;
			int num = 8;
			int num2 = default;
			ChessBoardData chessBoardData = default;
			int num3 = default;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += 1;
					goto IL_01d1;
				case 5:
					return 0;
				case 6:
					return chessBoardData.idx;
				case 10:
					if (chessBoardData.info.instanceID == instanceId)
					{
						num = 6;
						break;
					}
					goto IL_0170;
				case 4:
					num = ((num2 < board.ChessData.Count) ? 3 : 7);
					break;
				case 3:
					chessBoardData = board.ChessData[num2];
					if (YIUI_PeakTeamEditorComponentSystem.IsCharacterChess((((ChessBoardData)(chessBoardData)).id)))
					{
						if (instanceId != 0)
						{
							num = 10;
							break;
						}
						goto IL_0170;
					}
					goto IL_01e9;
				case 1:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					result = chessBoardData.idx;
					goto IL_01e9;
				case 11:
					return ExprUtility.Multiply((-1691519837), (0));
				case 9:
					result = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					num2 = 0;
					goto IL_01d1;
				case 2:
					if (((ChessBoardData)(chessBoardData)).id == chessId)
					{
						num = 1;
						break;
					}
					goto IL_01e9;
				case 7:
					if (num3 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 11;
						break;
					}
					return result;
				default:
					{
						num = ((obj != null) ? 9 : 5);
						break;
					}
					IL_01d1:
					num = 4;
					break;
					IL_0170:
					num = 2;
					break;
					IL_01e9:
					num = 0;
					break;
				}
			}
		}

		private static void SyncBriefMemberOrder(int teamId, int slotId, BoardInfo board)
		{
			int num = 10;
			int num7 = default;
			cfg.Board.CChess cChess = default;
			GloryMemoryTeamBriefData gloryMemoryTeamBriefData = default;
			int num2 = default;
			int num4 = default;
			List<GloryMemorySlotMemberBriefData> list = default;
			int num3 = default;
			ChessBoardData chessBoardData = default;
			int num9 = default;
			int count = default;
			int num10 = default;
			int[] array2 = default;
			int num8 = default;
			int[] array3 = default;
			GloryMemoryComponent gloryMemoryComponent2 = default;
			object obj2 = default;
			int num6 = default;
			int num5 = default;
			List<GloryMemoryTeamBriefData> list3 = default;
			GloryMemorySlotBriefData gloryMemorySlotBriefData = default;
			object obj = default;
			object obj4 = default;
			Scene scene = default;
			bool[] array = default;
			List<GloryMemorySlotMemberBriefData> list2 = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 29:
					num7 = ((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess)).DefaultLevel)).BaseInfo)).CharacterID;
					if (num7 > 0)
					{
						num = 24;
						break;
					}
					goto IL_0300;
				case 37:
					if (gloryMemoryTeamBriefData.SlotList[num2].SlotId == slotId)
					{
						num = 35;
						break;
					}
					goto IL_062f;
				case 26:
					if (num4 >= list.Count)
					{
						goto IL_0668;
					}
					num = 1;
					break;
				case 44:
					if (list[num3] != null)
					{
						num = 40;
						break;
					}
					goto IL_07bb;
				case 39:
					chessBoardData = board.ChessData[num9];
					if (YIUI_PeakTeamEditorComponentSystem.IsCharacterChess((((ChessBoardData)(chessBoardData)).id)))
					{
						num = 13;
						break;
					}
					goto IL_0300;
				case 3:
					if (num9 >= count)
					{
						if (num10 == 0)
						{
							return;
						}
						num = 46;
					}
					else
					{
						num = 39;
					}
					break;
				case 11:
					array2[num8] = array2[num8 - ExprUtility.Xor((-2097817526), (-2097817525))];
					array3[num8] = array3[ExprUtility.Subtract((num8), (1))];
					num8 -= 1;
					goto IL_02e8;
				case 15:
					obj3 = gloryMemoryComponent2.TeamBriefList;
					goto IL_07ff;
				case 17:
					num3 += 1;
					goto IL_0431;
				case 43:
					num4 += 1;
					goto IL_04bc;
				case 25:
					num4 = 0;
					goto IL_04bc;
				case 38:
					if (obj2 != null)
					{
						num = 32;
						break;
					}
					return;
				case 4:
					if (list[num4].IpId == array3[num6])
					{
						num = 28;
						break;
					}
					goto IL_043e;
				case 42:
					if (list[num4] != null)
					{
						num = 4;
						break;
					}
					goto IL_043e;
				case 8:
					if (num5 < list3.Count && gloryMemorySlotBriefData == null)
					{
						num = 33;
						break;
					}
					obj = gloryMemorySlotBriefData?.MemberBriefList;
					num = 31;
					break;
				case 45:
					list3 = (List<GloryMemoryTeamBriefData>)obj4;
					if (list3 == null)
					{
						return;
					}
					obj2 = board?.ChessData;
					num = 38;
					break;
				case 6:
				{
					GloryMemoryComponent gloryMemoryComponent = ((Entity)(scene)).GloryMemoryComp();
					if (gloryMemoryComponent == null)
					{
						gloryMemoryComponent2 = gloryMemoryComponent;
						num = 47;
					}
					else
					{
						gloryMemoryComponent2 = gloryMemoryComponent;
						num = 15;
					}
					break;
				}
				case 33:
					gloryMemoryTeamBriefData = list3[num5];
					if (gloryMemoryTeamBriefData != null)
					{
						num = 9;
						break;
					}
					goto IL_06e0;
				case 28:
					array[num4] = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					list2.Add(list[num4]);
					goto IL_0668;
				case 19:
					num5 += 1;
					goto IL_049f;
				case 21:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_029c;
				case 22:
					num = ((num6 < num10) ? 25 : 30);
					break;
				case 47:
					obj3 = null;
					goto IL_07ff;
				case 12:
					obj3 = null;
					goto IL_07ff;
				case 9:
					if (gloryMemoryTeamBriefData.TeamId == teamId)
					{
						num = 36;
						break;
					}
					goto IL_06e0;
				case 5:
					array2[num8] = chessBoardData.idx;
					array3[num8] = num7;
					num10 = ExprUtility.Add((num10), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0300;
				case 36:
					if (gloryMemoryTeamBriefData.SlotList != null)
					{
						num = 21;
						break;
					}
					goto IL_06e0;
				case 32:
					gloryMemorySlotBriefData = null;
					num5 = 0;
					goto IL_049f;
				case 41:
					if (list.Count != 0)
					{
						num = 20;
						break;
					}
					return;
				case 24:
					num8 = num10;
					goto IL_02e8;
				case 46:
					list2 = new List<GloryMemorySlotMemberBriefData>(list.Count);
					array = new bool[list.Count];
					num6 = 0;
					goto IL_035f;
				case 13:
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(chessBoardData)).id));
					if (cChess != null)
					{
						num = 29;
						break;
					}
					goto IL_0300;
				case 20:
					count = board.ChessData.Count;
					array2 = new int[count];
					array3 = new int[count];
					num10 = 0;
					num9 = 0;
					goto IL_054e;
				case 7:
					num = ((num3 < list.Count) ? 18 : 48);
					break;
				case 23:
					if (gloryMemoryTeamBriefData.SlotList[num2] != null)
					{
						num = 37;
						break;
					}
					goto IL_062f;
				case 16:
					num9 += 1;
					goto IL_054e;
				case 2:
					if (num2 < gloryMemoryTeamBriefData.SlotList.Count)
					{
						num = 23;
						break;
					}
					goto IL_06e0;
				case 0:
					if (num8 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 14;
						break;
					}
					goto IL_030c;
				case 18:
					if (!array[num3])
					{
						num = 44;
						break;
					}
					goto IL_07bb;
				case 40:
					list2.Add(list[num3]);
					goto IL_07bb;
				case 31:
					list = (List<GloryMemorySlotMemberBriefData>)obj;
					if (list != null)
					{
						num = 41;
						break;
					}
					return;
				case 14:
					if (array2[num8 - (1)] <= chessBoardData.idx)
					{
						goto IL_030c;
					}
					num = 11;
					break;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 12;
					}
					else
					{
						scene = clientScene;
						num = 6;
					}
					break;
				}
				case 34:
					num6 += 1;
					goto IL_035f;
				case 1:
					if (!array[num4])
					{
						num = 42;
						break;
					}
					goto IL_043e;
				case 30:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0431;
				case 35:
					gloryMemorySlotBriefData = gloryMemoryTeamBriefData.SlotList[num2];
					goto IL_06e0;
				case 27:
					num2 += 1;
					goto IL_029c;
				case 48:
					{
						list.Clear();
						list.AddRange(list2);
						return;
					}
					IL_0668:
					num = 34;
					break;
					IL_0300:
					num = 16;
					break;
					IL_030c:
					num = 5;
					break;
					IL_062f:
					num = 27;
					break;
					IL_07bb:
					num = 17;
					break;
					IL_054e:
					num = 3;
					break;
					IL_043e:
					num = 43;
					break;
					IL_035f:
					num = 22;
					break;
					IL_04bc:
					num = 26;
					break;
					IL_029c:
					num = 2;
					break;
					IL_049f:
					num = 8;
					break;
					IL_06e0:
					num = 19;
					break;
					IL_0431:
					num = 7;
					break;
					IL_07ff:
					obj4 = obj3;
					num = 45;
					break;
					IL_02e8:
					num = 0;
					break;
				}
			}
		}

		private static bool IsCharacterChess(int chessId)
		{
			int num = 2;
			cfg.Board.CChess cChess = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525));
				case 1:
					return (byte)(0) != 0;
				}
				cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chessId));
				num = ((cChess == null) ? 1 : 0);
			}
		}

		public static void OnMatchResult(this YIUI_PeakTeamEditorComponent self, EPVPMatchResult result)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					self.MatchSuccessUi = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					self.LadderMatchingUi = (byte)(0) != 0;
					return;
				case 0:
					self.MatchSuccessUi = (byte)(0) != 0;
					self.LadderMatchingUi = (byte)(0) != 0;
					return;
				}
				if (!((YIUI_PeakTeamEditorComponent)(self)).IsMatchPlay())
				{
					return;
				}
				num = ((result != EPVPMatchResult.Success) ? 0 : 2);
			}
		}
	}
}
