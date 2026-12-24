namespace VGame.Function
{
	[FriendOf(typeof(NewbieGuideComponent))]
	[FriendOf(typeof(NewbieGuideComponent))]
	public static class NewbieGuideComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_NewbieGuideComponent_UpdateSystem : UpdateSystem<NewbieGuideComponent>
		{
			protected override void Update(NewbieGuideComponent self)
			{
				NewbieGuideComponentSystem.Update((NewbieGuideComponent)(self));
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CultivationCharacterData, bool> <>9__39_0;

			public static Func<CultivationCharacterData, bool> <>9__40_0;

			internal bool <GetNewbieScriptArrangementGuideID>b__39_0(CultivationCharacterData x)
			{
				return x.Position == 0;
			}

			internal bool <TryStartDay2CalendarUnlockGuideId>b__40_0(CultivationCharacterData x)
			{
				return x.Position == ExprUtility.Multiply((-1691519837), (0));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadGuideGraphAsync>d__13<TGraph> : IAsyncStateMachine where TGraph : class
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<TGraph> <>t__builder;

			public string path;

			public int guideId;

			private string <typeName>5__2;

			private LoadGuideGraphJob<TGraph> <job>5__3;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				TGraph result;
				try
				{
					TaskAwaiter awaiter;
					if (num != 0)
					{
						<typeName>5__2 = typeof(TGraph).Name;
						<job>5__3 = new LoadGuideGraphJob<TGraph>
						{
							ProfilerTag = ZString.Format((string)("LoadGuideGraphJob<{0}>"), (string)(<typeName>5__2)),
							Path = path
						};
						LoadGuideGraphJob<TGraph> loadGuideGraphJob = <job>5__3;
						TraceRt.ViewEnter((475332768));
						((DeserializeJobBase)(loadGuideGraphJob)).ScheduleParallel();
						TraceRt.ViewExit();
						awaiter = ((DeserializeJobBase)(<job>5__3)).WaitForComplete().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = <>u__1;
						<>u__1 = default;
						num = (<>1__state = -1);
					}
					awaiter.GetResult();
					if (<job>5__3.Result == null)
					{
						Log.Error((string)(ZString.Format((string)("[新手引导] {0} 加载失败 guideId:{1} path:{2}"), (string)(<typeName>5__2), (guideId), (string)(path))));
					}
					result = <job>5__3.Result;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<typeName>5__2 = null;
					<job>5__3 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<typeName>5__2 = null;
				<job>5__3 = null;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PreloadConditionGraphResourcesAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideComponent self;

			public int guideId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							NewbieGuideComponent newbieGuideComponent = self;
							string[] array = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
							array[0] = ((NewbieGuideComponent)(self)).GetGuideConditionGraphPath((guideId));
							eTTask = ((ETTask)(NewbieGuideComponentSystem.PreloadGuideGraphPathsAsync((NewbieGuideComponent)(newbieGuideComponent), (array), (guideId)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00ea;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ea;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ea:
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
		private struct <PreloadConditionGraphResourcesAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<GuideIndexEntry> candidates;

			public NewbieGuideComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 4 : 2);
					string[] array = default;
					int num3 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							if (candidates.Count == 0)
							{
								break;
							}
							num2 = 8;
							continue;
						case 8:
							array = new string[candidates.Count];
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_00aa;
						case 3:
							array[num3] = ((NewbieGuideComponent)(self)).GetGuideConditionGraphPath((candidates[num3].GuideId));
							num3 = ExprUtility.Add((num3), (1));
							goto IL_00aa;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01fb;
						case 0:
							eTTask = ((ETTask)(NewbieGuideComponentSystem.PreloadGuideGraphPathsAsync((NewbieGuideComponent)(self), (array), (candidates[0].GuideId)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_01fb;
						default:
							if (candidates == null)
							{
								break;
							}
							num2 = 6;
							continue;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							num2 = ((num3 < candidates.Count) ? 3 : 0);
							continue;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00aa:
							num2 = 5;
							continue;
							IL_01fb:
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
		private struct <PreloadFlowGraphResourcesAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideComponent self;

			public int guideId;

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
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							NewbieGuideComponent newbieGuideComponent = self;
							string[] array = new string[1];
							array[0] = ((NewbieGuideComponent)(self)).GetGuideFlowGraphPath((guideId));
							eTTask = ((ETTask)(NewbieGuideComponentSystem.PreloadGuideGraphPathsAsync((NewbieGuideComponent)(newbieGuideComponent), (array), (guideId)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_012a;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012a;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_012a:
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
		private struct <PreloadGuideGraphPathsAsync>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int guideId;

			public string[] paths;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					ALoader aLoader = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							eTTask = ((ETTask)(((ALoader)(aLoader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00c1;
						case 3:
							((ALoader)(aLoader)).AddLoadTask((string)(paths[num3]));
							num3 += 1;
							goto IL_015f;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							num2 = ((num3 < paths.Length) ? 3 : 7);
							continue;
						default:
							aLoader = ((LoaderComponent)(Singleton<LoaderComponent>.Instance)).Get((string)("NewbieGuide"), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							num2 = ((aLoader != null) ? 6 : 1);
							continue;
						case 1:
							Log.Warning((string)(ZString.Format((string)("[新手引导] 图资源预载环境缺失(Loader)，跳过预载 guideId:{0}"), (guideId))));
							break;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c1;
						case 6:
							num3 = 0;
							goto IL_015f;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_015f:
							num2 = 8;
							continue;
							IL_00c1:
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
		private struct <PreloadGuideGraphResourcesAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideComponent self;

			public int guideId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							NewbieGuideComponent newbieGuideComponent = self;
							string[] array = new string[2];
							array[ExprUtility.Multiply((-1691519837), (0))] = ((NewbieGuideComponent)(self)).GetGuideFlowGraphPath((guideId));
							array[1] = ((NewbieGuideComponent)(self)).GetGuideConditionGraphPath((guideId));
							eTTask = ((ETTask)(NewbieGuideComponentSystem.PreloadGuideGraphPathsAsync((NewbieGuideComponent)(newbieGuideComponent), (array), (guideId)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_004c;
						}
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004c;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_004c:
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
		private struct <SetNewbieGuideStep>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public NewbieGuideComponent self;

			public int guideId;

			public int stepId;

			public bool isComplete;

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
					int num2 = ((num != 0) ? 9 : 12);
					NetworkResult<ZoneNewbieGuideSetResp> networkResult = default;
					NewbieGuideMsg newbieGuideMsg4 = default;
					NewbieGuideMsg newbieGuideMsg2 = default;
					RepeatedField<NewbieGuideMsg> repeatedField2 = default;
					ZoneNewbieGuideSetReq zoneNewbieGuideSetReq2 = default;
					ETTask<NetworkResult<ZoneNewbieGuideSetResp>> eTTask = default;
					ZoneNewbieGuideSetReq zoneNewbieGuideSetReq4 = default;
					RepeatedField<NewbieGuideMsg> repeatedField4 = default;
					NewbieGuideMsg newbieGuideMsg7 = default;
					NewbieGuideMsg newbieGuideMsg6 = default;
					int num4 = default;
					NetworkComponent networkComponent = default;
					while (true)
					{
						ZoneNewbieGuideSetReq zoneNewbieGuideSetReq;
						RepeatedField<NewbieGuideMsg> repeatedField;
						NewbieGuideMsg newbieGuideMsg;
						NewbieGuideMsg newbieGuideMsg3;
						int num3;
						switch (num2)
						{
						case 4:
							num2 = ((((NetworkResult<ZoneNewbieGuideSetResp>*)((nint)(&networkResult)))->Data != null) ? 8 : 3);
							continue;
						case 2:
						{
							<log>5__2 = NetLogContext.For((string)("NewbieGuide"), (ZoneClientCmd)(51384328));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart();
							ZoneNewbieGuideSetReq zoneNewbieGuideSetReq3 = new ZoneNewbieGuideSetReq();
							RepeatedField<NewbieGuideMsg> repeatedField3 = ((ZoneNewbieGuideSetReq)(zoneNewbieGuideSetReq3)).NewbieGuideList;
							NewbieGuideMsg newbieGuideMsg5 = new NewbieGuideMsg();
							((NewbieGuideMsg)(newbieGuideMsg5)).GuideId = (guideId);
							((NewbieGuideMsg)(newbieGuideMsg5)).Step = (stepId);
							if (!isComplete)
							{
								newbieGuideMsg4 = newbieGuideMsg5;
								newbieGuideMsg2 = newbieGuideMsg5;
								repeatedField2 = repeatedField3;
								zoneNewbieGuideSetReq2 = zoneNewbieGuideSetReq3;
								num2 = 5;
							}
							else
							{
								newbieGuideMsg4 = newbieGuideMsg5;
								newbieGuideMsg2 = newbieGuideMsg5;
								repeatedField2 = repeatedField3;
								zoneNewbieGuideSetReq2 = zoneNewbieGuideSetReq3;
								num2 = 6;
							}
							continue;
						}
						case 10:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneNewbieGuideSetResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							flag = (byte)(0) != 0;
							break;
						case 12:
							eTTask = (ETTask<NetworkResult<ZoneNewbieGuideSetResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_031a;
						case 7:
							Log.Error((string)(ZString.Format((string)("{0}guideId不在表中,非法ID"), (guideId))));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 1:
						{
							ZoneNewbieGuideSetReq zoneNewbieGuideSetReq5 = zoneNewbieGuideSetReq4;
							RepeatedField<NewbieGuideMsg> repeatedField5 = repeatedField4;
							NewbieGuideMsg newbieGuideMsg8 = newbieGuideMsg7;
							((NewbieGuideMsg)(newbieGuideMsg6)).IsComplete = (num4);
							((RepeatedField<NewbieGuideMsg>)(repeatedField5)).Add((NewbieGuideMsg)(newbieGuideMsg8));
							ZoneNewbieGuideSetReq zoneNewbieGuideSetReq6 = zoneNewbieGuideSetReq5;
							eTTask = ((ETTask<NetworkResult<ZoneNewbieGuideSetResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneNewbieGuideSetResp>(((uint)(51384328)), (IMsg)(zoneNewbieGuideSetReq6), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneNewbieGuideSetResp>>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_031a;
						}
						case 6:
							zoneNewbieGuideSetReq = zoneNewbieGuideSetReq2;
							repeatedField = repeatedField2;
							newbieGuideMsg = newbieGuideMsg2;
							newbieGuideMsg3 = newbieGuideMsg4;
							num3 = 1;
							goto IL_03bf;
						case 13:
							networkResult = ((ETTask<NetworkResult<ZoneNewbieGuideSetResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneNewbieGuideSetResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 11 : 4);
							continue;
						default:
							networkComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>();
							if (((TbNewbieGuideConf)(((Tables)(CfgManager.tables)).TbNewbieGuideConf)).DataMap.GetValueOrDefault(guideId) != null)
							{
								num2 = ((networkComponent == null) ? 0 : 2);
							}
							else
							{
								num2 = 7;
							}
							continue;
						case 5:
							zoneNewbieGuideSetReq = zoneNewbieGuideSetReq2;
							repeatedField = repeatedField2;
							newbieGuideMsg = newbieGuideMsg2;
							newbieGuideMsg3 = newbieGuideMsg4;
							num3 = 0;
							goto IL_03bf;
						case 11:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 3:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 8:
							{
								((NewbieGuideComponent)(self)).NewbieGuideCompeteFlag = (BitArray)(new BitArray(((ByteString)(((ZoneNewbieGuideSetResp)(((NetworkResult<ZoneNewbieGuideSetResp>*)((nint)(&networkResult)))->Data)).NewbieGuideCompeteFlag)).ToByteArray()));
								((NewbieGuideComponent)(self)).NewbieGuideData = (List<NewbieGuideData>)(ServerDataConverter.ToList((IEnumerable<NewbieGuideMsg>)(((ZoneNewbieGuideSetResp)(((NetworkResult<ZoneNewbieGuideSetResp>*)((nint)(&networkResult)))->Data)).NewbieGuideList), (Func<NewbieGuideMsg, NewbieGuideData>)(new Func<NewbieGuideMsg, NewbieGuideData>(ServerDataConverter.ConvertToNewbieGuide))));
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								flag = (byte)(1) != 0;
								break;
							}
							IL_031a:
							num2 = 13;
							continue;
							IL_03bf:
							num4 = num3;
							newbieGuideMsg6 = newbieGuideMsg3;
							newbieGuideMsg7 = newbieGuideMsg;
							repeatedField4 = repeatedField;
							zoneNewbieGuideSetReq4 = zoneNewbieGuideSetReq;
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

		private const string GuideGraphPreloadLoaderName = "NewbieGuide";

		[EntitySystem]
		private static void Update(this NewbieGuideComponent self)
		{
			int num = 15;
			GuideGraphRunner<GuideFlowGraph> guideGraphRunner2 = default;
			GuideTriggerScheduler guideTriggerScheduler = default;
			GuideGraphRunner<GuideConditionGraph> guideGraphRunner4 = default;
			GuideConditionGraphRunner guideConditionGraphRunner = default;
			GuideConditionGraph guideConditionGraph = default;
			object obj4 = default;
			GuideFlowGraph guideFlowGraph = default;
			float num2 = default;
			GuideFlowRunner guideFlowRunner = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				object obj;
				switch (num)
				{
				case 3:
					obj3 = null;
					goto IL_0249;
				case 11:
					obj = guideGraphRunner2.RunningGraph;
					goto IL_028f;
				default:
					guideTriggerScheduler = GuideTriggerService.Scheduler;
					if (guideTriggerScheduler == null)
					{
						return;
					}
					num = 5;
					break;
				case 16:
					obj = null;
					goto IL_028f;
				case 10:
					obj3 = guideGraphRunner4.RunningGraph;
					goto IL_0249;
				case 1:
				{
					GuideGraphRunner<GuideConditionGraph> guideGraphRunner3 = ((GuideConditionGraphRunner)(guideConditionGraphRunner)).Runner;
					if (guideGraphRunner3 == null)
					{
						guideGraphRunner4 = guideGraphRunner3;
						num = 0;
					}
					else
					{
						guideGraphRunner4 = guideGraphRunner3;
						num = 10;
					}
					break;
				}
				case 2:
					guideConditionGraph = (GuideConditionGraph)obj4;
					if (guideConditionGraph != null)
					{
						num = 14;
						break;
					}
					goto IL_01d6;
				case 6:
					if (((Graph)(guideFlowGraph)).isRunning)
					{
						num = 4;
						break;
					}
					return;
				case 4:
				{
					GuideFlowGraph guideFlowGraph2 = guideFlowGraph;
					FP fP2 = (FP)(num2);
					TraceRt.ViewEnter((ExprUtility.Xor((-1668573388), (-1651296881))));
					((Graph)(guideFlowGraph2)).UpdateGraph((fP2));
					TraceRt.ViewExit();
					return;
				}
				case 0:
					obj3 = null;
					goto IL_0249;
				case 8:
					obj = null;
					goto IL_028f;
				case 5:
				{
					num2 = Time.deltaTime;
					GuideConditionGraphRunner guideConditionGraphRunner2 = ((GuideTriggerScheduler)(guideTriggerScheduler)).ConditionRunner;
					if (guideConditionGraphRunner2 == null)
					{
						guideConditionGraphRunner = guideConditionGraphRunner2;
						num = 3;
					}
					else
					{
						guideConditionGraphRunner = guideConditionGraphRunner2;
						num = 1;
					}
					break;
				}
				case 13:
				{
					GuideFlowRunner guideFlowRunner2 = ((GuideTriggerScheduler)(guideTriggerScheduler)).FlowRunner;
					if (guideFlowRunner2 == null)
					{
						guideFlowRunner = guideFlowRunner2;
						num = 8;
					}
					else
					{
						guideFlowRunner = guideFlowRunner2;
						num = 7;
					}
					break;
				}
				case 9:
				{
					GuideConditionGraph guideConditionGraph2 = guideConditionGraph;
					FP fP = (FP)(num2);
					TraceRt.ViewEnter((ExprUtility.Add((464613464), (-406491417))));
					((Graph)(guideConditionGraph2)).UpdateGraph((fP));
					TraceRt.ViewExit();
					goto IL_01d6;
				}
				case 14:
					if (((Graph)(guideConditionGraph)).isRunning)
					{
						num = 9;
						break;
					}
					goto IL_01d6;
				case 12:
					guideFlowGraph = (GuideFlowGraph)obj2;
					if (guideFlowGraph != null)
					{
						num = 6;
						break;
					}
					return;
				case 7:
					{
						GuideGraphRunner<GuideFlowGraph> guideGraphRunner = ((GuideFlowRunner)(guideFlowRunner)).Runner;
						if (guideGraphRunner == null)
						{
							guideGraphRunner2 = guideGraphRunner;
							num = 16;
						}
						else
						{
							guideGraphRunner2 = guideGraphRunner;
							num = 11;
						}
						break;
					}
					IL_01d6:
					num = 13;
					break;
					IL_028f:
					obj2 = obj;
					num = 12;
					break;
					IL_0249:
					obj4 = obj3;
					num = 2;
					break;
				}
			}
		}

		public static string GetGuideConditionGraphPath(this NewbieGuideComponent self, int guideId)
		{
			return PathUtil.GetGuideConditionGraphPath((guideId));
		}

		public static string GetGuideFlowGraphPath(this NewbieGuideComponent self, int guideId)
		{
			return PathUtil.GetGuideFlowGraphPath((guideId));
		}

		[AsyncStateMachine(typeof(<PreloadGuideGraphResourcesAsync>d__4))]
		public unsafe static ETTask PreloadGuideGraphResourcesAsync(this NewbieGuideComponent self, int guideId)
		{
			<PreloadGuideGraphResourcesAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.guideId = guideId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(NewbieGuideComponentSystem.<PreloadGuideGraphResourcesAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PreloadConditionGraphResourcesAsync>d__5))]
		public unsafe static ETTask PreloadConditionGraphResourcesAsync(this NewbieGuideComponent self, int guideId)
		{
			<PreloadConditionGraphResourcesAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.guideId = guideId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(NewbieGuideComponentSystem.<PreloadConditionGraphResourcesAsync>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PreloadConditionGraphResourcesAsync>d__6))]
		public unsafe static ETTask PreloadConditionGraphResourcesAsync(this NewbieGuideComponent self, List<GuideIndexEntry> candidates)
		{
			<PreloadConditionGraphResourcesAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.candidates = candidates;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(NewbieGuideComponentSystem.<PreloadConditionGraphResourcesAsync>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PreloadFlowGraphResourcesAsync>d__7))]
		public unsafe static ETTask PreloadFlowGraphResourcesAsync(this NewbieGuideComponent self, int guideId)
		{
			<PreloadFlowGraphResourcesAsync>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.guideId = guideId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(NewbieGuideComponentSystem.<PreloadFlowGraphResourcesAsync>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PreloadGuideGraphPathsAsync>d__8))]
		private unsafe static ETTask PreloadGuideGraphPathsAsync(NewbieGuideComponent self, string[] paths, int guideId)
		{
			<PreloadGuideGraphPathsAsync>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.paths = paths;
			obj.guideId = guideId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(NewbieGuideComponentSystem.<PreloadGuideGraphPathsAsync>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static GuideConditionGraph LoadConditionGraph(this NewbieGuideComponent self, int guideId)
		{
			int num = 2;
			string text = default;
			GuideConditionGraph guideConditionGraph = default;
			while (true)
			{
				GuideConditionGraph guideConditionGraph2;
				switch (num)
				{
				default:
				{
					text = ((NewbieGuideComponent)(self)).GetGuideConditionGraphPath((guideId));
					string text2 = text;
					TraceRt.ViewEnter((300321650 ^ 0x1FE42EBB));
					guideConditionGraph2 = GraphFactory.CreateGraph<GuideConditionGraph>((string)(text2));
					TraceRt.ViewExit();
					if (guideConditionGraph2 == null)
					{
						guideConditionGraph = guideConditionGraph2;
						num = 1;
						break;
					}
					goto IL_0085;
				}
				case 1:
					guideConditionGraph2 = guideConditionGraph;
					Log.Error((string)(ZString.Format((string)("[新手引导] 条件图加载失败 guideId:{0} path:{1}"), (guideId), (string)(text))));
					goto IL_0085;
				case 0:
					{
						return guideConditionGraph;
					}
					IL_0085:
					guideConditionGraph = guideConditionGraph2;
					num = 0;
					break;
				}
			}
		}

		public static ETTask<GuideConditionGraph> LoadConditionGraphAsync(this NewbieGuideComponent self, int guideId)
		{
			return NewbieGuideComponentSystem.LoadGuideGraphAsync<GuideConditionGraph>((string)(((NewbieGuideComponent)(self)).GetGuideConditionGraphPath((guideId))), (guideId));
		}

		public static GuideFlowGraph LoadFlowGraph(this NewbieGuideComponent self, int guideId)
		{
			int num = 0;
			GuideFlowGraph guideFlowGraph = default;
			string text = default;
			while (true)
			{
				GuideFlowGraph guideFlowGraph2;
				switch (num)
				{
				case 2:
					guideFlowGraph2 = guideFlowGraph;
					Log.Error((string)(ZString.Format((string)("[新手引导] 流程图加载失败 guideId:{0} path:{1}"), (guideId), (string)(text))));
					goto IL_007f;
				default:
				{
					text = ((NewbieGuideComponent)(self)).GetGuideFlowGraphPath((guideId));
					string text2 = text;
					TraceRt.ViewEnter((398962206));
					guideFlowGraph2 = GraphFactory.CreateGraph<GuideFlowGraph>((string)(text2));
					TraceRt.ViewExit();
					if (guideFlowGraph2 == null)
					{
						guideFlowGraph = guideFlowGraph2;
						num = 2;
						break;
					}
					goto IL_007f;
				}
				case 1:
					{
						return guideFlowGraph;
					}
					IL_007f:
					guideFlowGraph = guideFlowGraph2;
					num = 1;
					break;
				}
			}
		}

		public static ETTask<GuideFlowGraph> LoadFlowGraphAsync(this NewbieGuideComponent self, int guideId)
		{
			return NewbieGuideComponentSystem.LoadGuideGraphAsync<GuideFlowGraph>((string)(((NewbieGuideComponent)(self)).GetGuideFlowGraphPath((guideId))), (guideId));
		}

		[AsyncStateMachine(typeof(<LoadGuideGraphAsync>d__13<>))]
		private static ETTask<TGraph> LoadGuideGraphAsync<TGraph>(string path, int guideId) where TGraph : class
		{
			<LoadGuideGraphAsync>d__13<TGraph> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<TGraph>.Create();
			stateMachine.path = path;
			stateMachine.guideId = guideId;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public static void SyncGuideInfoFromLogin(this NewbieGuideComponent self, RoleLoginInfoMsg info)
		{
			switch ((info == null) ? 1 : 0)
			{
			default:
				Log.LogError((string)("[Login][Network] 协议 {0}({1}) 返回的玩家数据为空"), (string)("ZoneCsLogin"), ((uint)(51384321)));
				break;
			case 0:
				((NewbieGuideComponent)(self)).NewbieGuideData = (List<NewbieGuideData>)(ServerDataConverter.ToList((IEnumerable<NewbieGuideMsg>)(((RoleLoginInfoMsg)(info)).NewbieGuideList), (Func<NewbieGuideMsg, NewbieGuideData>)(new Func<NewbieGuideMsg, NewbieGuideData>(ServerDataConverter.ConvertToNewbieGuide))));
				((NewbieGuideComponent)(self)).NewbieGuideCompeteFlag = (BitArray)(new BitArray(((ByteString)(((RoleLoginInfoMsg)(info)).NewbieGuideCompeteFlag)).ToByteArray()));
				GuideTriggerService.EnsureScheduler();
				break;
			}
		}

		public static bool TryApplyServerNewbieGuide(this NewbieGuideComponent self, ByteString competeFlag, IReadOnlyList<NewbieGuideMsg> guideList)
		{
			int num = ((self != null) ? 2 : 1);
			bool result = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					result = (byte)(0) != 0;
					if ((ByteString)(competeFlag) != (ByteString)(null))
					{
						num = 0;
						continue;
					}
					goto IL_0090;
				case 3:
					if (guideList.Count > 0)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					if (((ByteString)(competeFlag)).Length > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						continue;
					}
					goto IL_0090;
				case 5:
					((NewbieGuideComponent)(self)).NewbieGuideData = (List<NewbieGuideData>)(ServerDataConverter.ToList((IEnumerable<NewbieGuideMsg>)(guideList), (Func<NewbieGuideMsg, NewbieGuideData>)(new Func<NewbieGuideMsg, NewbieGuideData>(ServerDataConverter.ConvertToNewbieGuide))));
					result = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					break;
				case 4:
					((NewbieGuideComponent)(self)).NewbieGuideCompeteFlag = (BitArray)(new BitArray(((ByteString)(competeFlag)).ToByteArray()));
					result = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0090;
				default:
					{
						return (byte)(0) != 0;
					}
					IL_0090:
					if (guideList != null)
					{
						num = 3;
						continue;
					}
					break;
				}
				break;
			}
			return result;
		}

		public static int GetNewbieGuideCurStepByID(this NewbieGuideComponent self, int guideId)
		{
			int num = 0;
			NewbieGuideData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((NewbieGuideComponent)(self)).NewbieGuideData == null)
					{
						return -1;
					}
					break;
				case 1:
				{
					List<NewbieGuideData>.Enumerator enumerator = ((NewbieGuideComponent)(self)).NewbieGuideData.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0068:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0054;
									}
									num = 2;
									continue;
								case 1:
									return ((NewbieGuideData)(current)).Step;
								}
								current = enumerator.Current;
								if (((NewbieGuideData)(current)).GuideID == guideId)
								{
									num = 1;
									continue;
								}
								goto IL_0068;
								continue;
								end_IL_0054:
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
					return -1;
				}
				}
				num = 1;
			}
		}

		public static bool GetNewbieGuideComplete(this NewbieGuideComponent self, int guideId)
		{
			int num = 2;
			CNewbieGuideConf valueOrDefault = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.Error((string)(ZString.Format((string)("{0}guideId不在表中,非法ID"), (guideId))));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((NewbieGuideComponent)(self)).NewbieGuideCompeteFlag == null) ? 3 : 1);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					valueOrDefault = ((TbNewbieGuideConf)(((Tables)(CfgManager.tables)).TbNewbieGuideConf)).DataMap.GetValueOrDefault(guideId);
					num = ((valueOrDefault != null) ? 4 : 0);
					break;
				case 1:
					return ((NewbieGuideComponent)(self)).NewbieGuideCompeteFlag[((CNewbieGuideConf)(valueOrDefault)).BitSet];
				}
			}
		}

		public static bool IsGuideCompleted(this NewbieGuideComponent self, int guideId)
		{
			return ((NewbieGuideComponent)(self)).GetNewbieGuideComplete((guideId));
		}

		public static List<int> GetCompletedGuideIds(this NewbieGuideComponent self)
		{
			int num = 0;
			List<int> list = default;
			CNewbieGuideConf value = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = new List<int>();
					if (((NewbieGuideComponent)(self)).NewbieGuideCompeteFlag == null)
					{
						return list;
					}
					break;
				case 1:
				{
					Dictionary<int, CNewbieGuideConf>.Enumerator enumerator = ((TbNewbieGuideConf)(((Tables)(CfgManager.tables)).TbNewbieGuideConf)).DataMap.GetEnumerator();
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
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									return list;
								default:
									value = enumerator.Current.Value;
									if (value != null)
									{
										num = 4;
										continue;
									}
									break;
								case 5:
									if (((CNewbieGuideConf)(value)).BitSet < ((NewbieGuideComponent)(self)).NewbieGuideCompeteFlag.Length)
									{
										num = 3;
										continue;
									}
									break;
								case 3:
									if (((NewbieGuideComponent)(self)).NewbieGuideCompeteFlag[((CNewbieGuideConf)(value)).BitSet])
									{
										num = 0;
										continue;
									}
									break;
								case 4:
									if (((CNewbieGuideConf)(value)).BitSet >= 0)
									{
										num = 5;
										continue;
									}
									break;
								case 0:
									list.Add(((CNewbieGuideConf)(value)).GuideId);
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
				num = 1;
			}
		}

		public static bool IsCellBoxEditLocked(this NewbieGuideComponent self)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 9:
					return (((NewbieGuideComponent)(self)).IsGuideCompleted((2000094)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 0:
					num = ((GuideTriggerService.RunningGuideId == 2000081) ? 6 : 8);
					break;
				case 4:
					num = (((NewbieGuideComponent)(self)).IsGuideCompleted((2000031)) ? 9 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = (((NewbieGuideComponent)(self)).IsDay3MatchDayEntryLocked() ? 2 : 4);
					break;
				default:
					if (((NewbieGuideComponent)(self)).NewbieGuideCompeteFlag != null)
					{
						num = 7;
						break;
					}
					goto IL_0041;
				case 7:
					if (((NewbieGuideComponent)(self)).IsNewbieScript())
					{
						num = 0;
						break;
					}
					goto IL_0041;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_0041:
					num = 3;
					break;
				}
			}
		}

		public static bool IsDay3MatchDayEntryLocked(this NewbieGuideComponent self)
		{
			int num = 3;
			CultivationComponent cultivationComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = (((NewbieGuideComponent)(self)).IsNewbieScript() ? 6 : 7);
					break;
				case 4:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					num = ((((NewbieGuideComponent)(self)).NewbieGuideCompeteFlag == null) ? 1 : 5);
					break;
				case 8:
					return (byte)(0) != 0;
				case 0:
					cultivationComponent = ((Entity)(((Entity)(self)).ClientScene())).CultivationComp();
					num = ((cultivationComponent != null) ? 2 : 4);
					break;
				case 1:
					return (byte)(0) != 0;
				case 6:
					num = ((!((GuideTriggerScheduler)(GuideTriggerService.Scheduler)).IsGuideCompleted((2000095))) ? 8 : 0);
					break;
				case 2:
					return ((CultivationComponent)(cultivationComponent)).GetScheduleID() == ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).Day3MatchDayScheduleId;
				}
			}
		}

		public static bool IsMaxPressureNotShow(this NewbieGuideComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (((NewbieGuideComponent)(self)).IsGuideCompleted((2000121)) ? 1 : 0) == 0;
				case 2:
					num = (((NewbieGuideComponent)(self)).IsGuideCompleted((2000111)) ? 4 : 0);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					num = ((((NewbieGuideComponent)(self)).NewbieGuideCompeteFlag == null) ? 3 : 2);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public static bool IsCellBoxUnlocked(this NewbieGuideComponent self)
		{
			return NewbieGuideComponentSystem.IsFeatureGuideCompleted((NewbieGuideComponent)(self), (2000021));
		}

		public static bool ShouldForceShowCellboxUnlockTip(this NewbieGuideComponent self)
		{
			return ((NewbieGuideComponent)(self)).CellBoxUnlockTipPending;
		}

		public static void MarkCellBoxUnlockTipPending(this NewbieGuideComponent self)
		{
			((NewbieGuideComponent)(self)).CellBoxUnlockTipPending = (((byte)(1))) != 0;
		}

		public static void DismissCellBoxUnlockTip(this NewbieGuideComponent self)
		{
			((NewbieGuideComponent)(self)).CellBoxUnlockTipPending = (((byte)(0))) != 0;
		}

		public static bool IsPhoneUnlocked(this NewbieGuideComponent self)
		{
			return NewbieGuideComponentSystem.IsFeatureGuideCompleted((NewbieGuideComponent)(self), (ExprUtility.Multiply((1533486419), (-1125985645))));
		}

		public static bool IsLiveUnlocked(this NewbieGuideComponent self)
		{
			return NewbieGuideComponentSystem.IsFeatureGuideCompleted((NewbieGuideComponent)(self), (2000061));
		}

		public static bool IsRestUnlocked(this NewbieGuideComponent self)
		{
			int num = 2;
			CultivationComponent cultivationComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					return ((CultivationComponent)(cultivationComponent)).GetScheduleID() == ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).InvestigateUnlockScheduleId;
				}
				cultivationComponent = ((Entity)(((Entity)(self)).ClientScene())).CultivationComp();
				num = ((cultivationComponent != null) ? 0 : 1);
			}
		}

		public static bool IsCalendarUnlocked(this NewbieGuideComponent self)
		{
			return NewbieGuideComponentSystem.IsFeatureGuideCompleted((NewbieGuideComponent)(self), (2000061));
		}

		public static bool IsShopUnlocked(this NewbieGuideComponent self)
		{
			return NewbieGuideComponentSystem.IsFeatureGuideCompleted((NewbieGuideComponent)(self), (2000091));
		}

		public static bool IsInquiryUnlocked(this NewbieGuideComponent self)
		{
			return NewbieGuideComponentSystem.IsFeatureGuideCompleted((NewbieGuideComponent)(self), (ExprUtility.Xor((1821790652), (1820906687))));
		}

		private static bool IsFeatureGuideCompleted(this NewbieGuideComponent self, int guideId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
					return ((NewbieGuideComponent)(self)).IsGuideCompleted((guideId));
				}
				num = ((((NewbieGuideComponent)(self)).NewbieGuideCompeteFlag == null) ? 1 : 2);
			}
		}

		[AsyncStateMachine(typeof(<SetNewbieGuideStep>d__34))]
		public unsafe static ETTask<bool> SetNewbieGuideStep(this NewbieGuideComponent self, int guideId, int stepId = 1, bool isComplete = true)
		{
			<SetNewbieGuideStep>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.guideId = guideId;
			obj.stepId = stepId;
			obj.isComplete = isComplete;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(NewbieGuideComponentSystem.<SetNewbieGuideStep>d__34*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool IsNewPlayer(this NewbieGuideComponent self)
		{
			return (((NewbieGuideComponent)(self)).GetNewbieGuideComplete((3019)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
		}

		public static bool IsNewbieScript(this NewbieGuideComponent self)
		{
			int num = 0;
			CultivationComponent cultivationComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((CultivationComponent)(cultivationComponent)).GetScriptID((((byte)(0))) != 0) == ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).NewBieScriptID;
				case 2:
					return (byte)(0) != 0;
				}
				cultivationComponent = ((Entity)(((Entity)(self)).ClientScene())).CultivationComp();
				num = ((cultivationComponent == null) ? 2 : 1);
			}
		}

		public static void TriggerGuide(this NewbieGuideComponent self, int guideId, System.Action onComplete = null)
		{
			if (guideId == 0)
			{
				return;
			}
						goto __obf_state_116_default;
			__obf_state_116_0:
				if (!GuideTriggerScheduler.CanReplayOnGuideNotify((guideId)))
				{
					return;
				}
				goto IL_0033;
			__obf_state_116_default:
				if (((NewbieGuideComponent)(self)).IsGuideCompleted((guideId)))
				{
					goto __obf_state_116_0;
				}
				goto IL_0033;
			__obf_state_116_1:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(self)).ClientScene();
					Evt_UI_NewbieGuide evt_UI_NewbieGuide = new Evt_UI_NewbieGuide
					{
						GuideID = guideId,
						CompleteCallback = onComplete
					};
					TraceRt.ViewEnter((216887408));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_UI_NewbieGuide));
					TraceRt.ViewExit();
					Log.Info((string)(ZString.Format((string)("已触发引导ID：{0}"), (guideId))));
					return;
				}
			IL_0033:
				goto __obf_state_116_1;


		}

		public static bool TryStartDayArrangementGuide(this NewbieGuideComponent self, System.Action onComplete = null)
		{
			int num = 5;
			int num5 = default;
			int num4 = default;
			bool flag = default;
			int num7 = default;
			NewbieGuideComponent newbieGuideComponent3 = default;
			NewbieGuideComponent newbieGuideComponent = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				NewbieGuideComponent newbieGuideComponent2;
				int num6;
				object obj2;
				int num3;
				switch (num)
				{
				case 3:
					num5 = num4;
					if (num5 != 0)
					{
						num = 1;
						break;
					}
					goto IL_0041;
				default:
					flag = ((NewbieGuideComponent)(self)).IsNewbieScript();
					num = ((!flag) ? 9 : 10);
					break;
				case 0:
				{
					int num8 = num5;
					if (!flag)
					{
						num7 = num8;
						newbieGuideComponent3 = self;
						num = 2;
					}
					else
					{
						num7 = num8;
						newbieGuideComponent3 = self;
						num = 4;
					}
					break;
				}
				case 2:
					newbieGuideComponent2 = newbieGuideComponent3;
					num6 = num7;
					obj2 = null;
					goto IL_0126;
				case 8:
					if (!GuideTriggerScheduler.CanReplayOnGuideNotify((num5)))
					{
						goto IL_0041;
					}
					goto IL_00cc;
				case 4:
					newbieGuideComponent2 = newbieGuideComponent3;
					num6 = num7;
					obj2 = onComplete;
					goto IL_0126;
				case 1:
					if (((NewbieGuideComponent)(self)).IsGuideCompleted((num5)))
					{
						num = 8;
						break;
					}
					goto IL_00cc;
				case 7:
					return (byte)(0) != 0;
				case 9:
					num3 = NewbieGuideComponentSystem.GetLaterScriptDayArrangementGuideID((NewbieGuideComponent)(self));
					goto IL_00fc;
				case 10:
					num3 = NewbieGuideComponentSystem.GetNewbieScriptArrangementGuideID((NewbieGuideComponent)(self));
					goto IL_00fc;
				case 6:
					{
						((NewbieGuideComponent)(newbieGuideComponent)).TriggerGuide((num2), (System.Action)(obj));
						return (byte)(1) != 0;
					}
					IL_00fc:
					num4 = num3;
					num = 3;
					break;
					IL_00cc:
					num = 0;
					break;
					IL_0126:
					obj = obj2;
					num2 = num6;
					newbieGuideComponent = newbieGuideComponent2;
					num = 6;
					break;
					IL_0041:
					num = 7;
					break;
				}
			}
		}

		private static int GetNewbieScriptArrangementGuideID(this NewbieGuideComponent self)
		{
			int num = 1;
			int result = default;
			int num2 = default;
			CultivationComponent cultivationComponent3 = default;
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
			Func<CultivationCharacterData, bool> func = default;
			CultivationComponent cultivationComponent = default;
			while (true)
			{
				CultivationComponent cultivationComponent2;
				Func<CultivationCharacterData, bool> func2;
				switch (num)
				{
				case 2:
					result = ExprUtility.Add((-81153025), (83153117));
					goto IL_0367;
				case 4:
					result = 2000051;
					break;
				case 22:
					if (((NewbieGuideComponent)(self)).IsGuideCompleted((2000141)))
					{
						num = 27;
						continue;
					}
					goto IL_0479;
				case 27:
					if (((NewbieGuideComponent)(self)).IsGuideCompleted((2000142)))
					{
						break;
					}
					goto IL_0479;
				case 34:
					result = 2000021;
					if (((NewbieGuideComponent)(self)).IsGuideCompleted((2000021)))
					{
						num = 26;
						continue;
					}
					goto IL_04f8;
				case 12:
					if (num2 == ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).InvestigateUnlockScheduleId)
					{
						num = 32;
						continue;
					}
					break;
				default:
					cultivationComponent3 = ((Entity)(((Entity)(self)).ClientScene())).CultivationComp();
					num2 = ((CultivationComponent)(cultivationComponent3)).GetScheduleID();
					eScheduleStageType = ((CultivationComponent)(((Entity)(((Entity)(self)).ClientScene())).CultivationComp())).GetScheduleStage();
					result = 0;
					num = ((num2 == ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).Day1ArrangeScheduleId) ? 20 : 21);
					continue;
				case 15:
					if (eScheduleStageType == (cfg.Cultivation.EScheduleStageType)90)
					{
						num = 34;
						continue;
					}
					break;
				case 33:
					result = 2000011;
					break;
				case 20:
					num = ((eScheduleStageType == (cfg.Cultivation.EScheduleStageType)(20)) ? 10 : 15);
					continue;
				case 35:
					result = ExprUtility.Add((348794882), (-346794761));
					break;
				case 25:
					if (((NewbieGuideComponent)(self)).IsGuideCompleted((ExprUtility.Add((-1946359706), (1948359767)))))
					{
						num = 24;
						continue;
					}
					break;
				case 30:
					if (((NewbieGuideComponent)(self)).IsGuideCompleted((2000032)))
					{
						num = 4;
						continue;
					}
					break;
				case 38:
					if (((NewbieGuideComponent)(self)).IsGuideCompleted((2000132)))
					{
						num = 22;
						continue;
					}
					break;
				case 11:
					result = 2000060;
					goto IL_0670;
				case 13:
					if (eScheduleStageType == (cfg.Cultivation.EScheduleStageType)60)
					{
						num = 35;
						continue;
					}
					break;
				case 23:
					num = ((num2 == ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).Day3MatchDayScheduleId) ? 14 : 31);
					continue;
				case 29:
					result = 0x6C9651BC ^ 1820906687;
					if (((NewbieGuideComponent)(self)).IsGuideCompleted((ExprUtility.Xor((1821790652), (1820906687)))))
					{
						result = 2000132;
					}
					num = 38;
					continue;
				case 9:
					cultivationComponent2 = cultivationComponent3;
					func2 = <>c.<>9__39_0;
					if (func2 == null)
					{
						func = func2;
						cultivationComponent = cultivationComponent2;
						num = 16;
						continue;
					}
					goto IL_06ea;
				case 17:
					if (eScheduleStageType == (cfg.Cultivation.EScheduleStageType)90)
					{
						num = 5;
						continue;
					}
					break;
				case 14:
					result = 2000091;
					if (((NewbieGuideComponent)(self)).IsGuideCompleted((2000091)))
					{
						num = 2;
						continue;
					}
					goto IL_0367;
				case 18:
					if (((NewbieGuideComponent)(self)).IsGuideCompleted((2000031)))
					{
						num = 7;
						continue;
					}
					goto IL_06a5;
				case 5:
					result = 2000081;
					break;
				case 6:
					if (((NewbieGuideComponent)(self)).IsGuideCompleted((2000095)))
					{
						num = 28;
						continue;
					}
					break;
				case 10:
					result = 2000001;
					if (((NewbieGuideComponent)(self)).IsGuideCompleted((2000001)))
					{
						num = 33;
						continue;
					}
					break;
				case 32:
					if (eScheduleStageType == (cfg.Cultivation.EScheduleStageType)(20))
					{
						num = 29;
						continue;
					}
					break;
				case 8:
					result = ExprUtility.Multiply((-1674312481), (-411797820));
					goto IL_0670;
				case 3:
					num = ((eScheduleStageType == (cfg.Cultivation.EScheduleStageType)ExprUtility.Multiply((-875938825), (1760768908))) ? 0 : 17);
					continue;
				case 28:
					result = ExprUtility.Add((-1984365999), (1986366093));
					break;
				case 0:
					num = ((!((NewbieGuideComponent)(self)).IsGuideCompleted((ExprUtility.Multiply((-1674312481), (-411797820))))) ? 11 : 9);
					continue;
				case 36:
					num = ((eScheduleStageType == (cfg.Cultivation.EScheduleStageType)(20)) ? 37 : 13);
					continue;
				case 37:
					result = 2000101;
					break;
				case 26:
					result = 2000031;
					goto IL_04f8;
				case 16:
					cultivationComponent2 = cultivationComponent;
					func2 = (<>c.<>9__39_0 = (CultivationCharacterData x) => x.Position == 0);
					goto IL_06ea;
				case 24:
					result = 2000071;
					break;
				case 7:
					result = 2000032;
					goto IL_06a5;
				case 19:
					if (((CultivationComponent)(cultivationComponent)).GetCharacterHasBubble((Func<CultivationCharacterData, bool>)(func)))
					{
						num = 8;
						continue;
					}
					goto IL_0670;
				case 21:
					num = ((num2 != ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).Day2ArrangeScheduleId) ? 23 : 3);
					continue;
				case 31:
					{
						num = ((num2 == ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).PrepareUnlockScheduleId) ? 36 : 12);
						continue;
					}
					IL_0367:
					num = 6;
					continue;
					IL_0479:
					result = 2000141;
					break;
					IL_0670:
					num = 25;
					continue;
					IL_04f8:
					num = 18;
					continue;
					IL_06a5:
					num = 30;
					continue;
					IL_06ea:
					func = func2;
					cultivationComponent = cultivationComponent2;
					num = 19;
					continue;
				}
				break;
			}
			return result;
		}

		public static void TryStartDay2CalendarUnlockGuideId(this NewbieGuideComponent self, System.Action onComplete = null)
		{
			int num = 5;
			CultivationComponent cultivationComponent2 = default;
			Func<CultivationCharacterData, bool> func = default;
			CultivationComponent cultivationComponent = default;
			while (true)
			{
				CultivationComponent cultivationComponent3;
				Func<CultivationCharacterData, bool> func2;
				switch (num)
				{
				case 2:
					cultivationComponent3 = cultivationComponent2;
					func2 = (<>c.<>9__40_0 = (CultivationCharacterData x) => x.Position == ExprUtility.Multiply((-1691519837), (0)));
					goto IL_0111;
				case 4:
					if (!((CultivationComponent)(cultivationComponent2)).GetCharacterHasBubble((Func<CultivationCharacterData, bool>)(func)))
					{
						num = 0;
						break;
					}
					return;
				default:
					if (((NewbieGuideComponent)(self)).IsNewbieScript())
					{
						num = 3;
						break;
					}
					return;
				case 1:
					cultivationComponent3 = cultivationComponent;
					func2 = <>c.<>9__40_0;
					if (func2 == null)
					{
						func = func2;
						cultivationComponent2 = cultivationComponent3;
						num = 2;
						break;
					}
					goto IL_0111;
				case 3:
					cultivationComponent = ((Entity)(((Entity)(self)).ClientScene())).CultivationComp();
					if (((CultivationComponent)(cultivationComponent)).GetScheduleID() != ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).Day2ArrangeScheduleId)
					{
						return;
					}
					num = 1;
					break;
				case 0:
					{
						((NewbieGuideComponent)(self)).TriggerGuide((ExprUtility.Add((-1946359706), (1948359767))), (System.Action)(onComplete));
						return;
					}
					IL_0111:
					func = func2;
					cultivationComponent2 = cultivationComponent3;
					num = 4;
					break;
				}
			}
		}

		public static void TryStartDay2ArrangeGuide(this NewbieGuideComponent self, System.Action onComplete = null)
		{
						goto __obf_state_117_default;
			__obf_state_117_2:
				if (((CultivationComponent)(((Entity)(((Entity)(self)).ClientScene())).CultivationComp())).GetScheduleID() != ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).Day2ArrangeScheduleId)
				{
					return;
				}
				goto __obf_state_117_0;
			__obf_state_117_default:
				if (((NewbieGuideComponent)(self)).IsNewbieScript())
				{
					goto __obf_state_117_2;
				}
				return;
			__obf_state_117_0:
				((NewbieGuideComponent)(self)).TriggerGuide((ExprUtility.Xor((-473429760), (-472478265))), (System.Action)(onComplete));
				return;


		}

		public static void TryStartDay3ExitCellBoxGuide(this NewbieGuideComponent self)
		{
						goto __obf_state_118_default;
			__obf_state_118_2:
				if (((CultivationComponent)(((Entity)(((Entity)(self)).ClientScene())).CultivationComp())).GetScheduleID() != ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).Day3MatchDayScheduleId)
				{
					return;
				}
				goto __obf_state_118_1;
			__obf_state_118_default:
				if (!((NewbieGuideComponent)(self)).IsNewbieScript())
				{
					return;
				}
				goto __obf_state_118_2;
			__obf_state_118_1:
				((NewbieGuideComponent)(self)).TriggerGuide((2000093), (System.Action)(null));
				return;


		}

		public static void TryStartDay3ShopViewGuide(this NewbieGuideComponent self)
		{
						goto __obf_state_119_default;
			__obf_state_119_2:
				if (((CultivationComponent)(((Entity)(((Entity)(self)).ClientScene())).CultivationComp())).GetScheduleID() != ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).Day3MatchDayScheduleId)
				{
					return;
				}
				goto __obf_state_119_1;
			__obf_state_119_default:
				if (((NewbieGuideComponent)(self)).IsNewbieScript())
				{
					goto __obf_state_119_2;
				}
				return;
			__obf_state_119_1:
				((NewbieGuideComponent)(self)).TriggerGuide((2000095), (System.Action)(null));
				return;


		}

		private static int GetLaterScriptDayArrangementGuideID(this NewbieGuideComponent self)
		{
			int num = 8;
			int num3 = default;
			int result = default;
			int num2 = default;
			CultivationComponent cultivationComponent = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					return ExprUtility.Multiply((-1691519837), (0));
				case 4:
					num = ((num3 != (100020623)) ? 3 : 0);
					continue;
				case 3:
					if (num3 == 100020628)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					result = 2200021;
					break;
				case 1:
					num = ((num2 != 10002) ? 2 : 4);
					continue;
				case 2:
					if (num2 == 10003)
					{
						num = 10;
						continue;
					}
					break;
				default:
					cultivationComponent = ((Entity)(((Entity)(self)).ClientScene())).CultivationComp();
					num = ((cultivationComponent == null) ? 9 : 6);
					continue;
				case 10:
					if (num3 == 100030807)
					{
						num = 7;
						continue;
					}
					break;
				case 6:
				{
					cfg.Cultivation.EScheduleStageType eScheduleStageType = ((CultivationComponent)(cultivationComponent)).GetScheduleStage();
					num2 = ((CultivationComponent)(cultivationComponent)).GetScriptID((((byte)(0))) != 0);
					num3 = ((CultivationComponent)(cultivationComponent)).GetScheduleID();
					result = 0;
					if (eScheduleStageType == (cfg.Cultivation.EScheduleStageType)(20))
					{
						num = 1;
						continue;
					}
					break;
				}
				case 5:
					result = ExprUtility.Xor((-2083470088), (-2081336025));
					break;
				case 7:
					result = 2200041;
					break;
				}
				break;
			}
			return result;
		}

		public static void TryStartDay4WeatherGuide(this NewbieGuideComponent self)
		{
						goto __obf_state_120_default;
			__obf_state_120_default:
				if (((NewbieGuideComponent)(self)).IsNewbieScript())
				{
					goto __obf_state_120_1;
				}
				return;
			__obf_state_120_1:
				if (((CultivationComponent)(((Entity)(((Entity)(self)).ClientScene())).CultivationComp())).GetScheduleID() != ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).PrepareUnlockScheduleId)
				{
					return;
				}
				goto __obf_state_120_0;
			__obf_state_120_0:
				((NewbieGuideComponent)(self)).TriggerGuide((2000111), (System.Action)(null));
				return;


		}

		public static void TryStartSurveyGuide(this NewbieGuideComponent self)
		{
						goto __obf_state_121_default;
			__obf_state_121_default:
				if (!((NewbieGuideComponent)(self)).IsNewbieScript())
				{
					return;
				}
				goto __obf_state_121_2;
			__obf_state_121_2:
				if (((CultivationComponent)(((Entity)(((Entity)(self)).ClientScene())).CultivationComp())).GetScheduleID() == ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).InvestigateUnlockScheduleId)
				{
					goto __obf_state_121_1;
				}
				return;
			__obf_state_121_1:
				((NewbieGuideComponent)(self)).TriggerGuide((2000132), (System.Action)(null));
				return;


		}

		public static void TryStartWatchSurveyGuide(this NewbieGuideComponent self)
		{
						goto __obf_state_122_default;
			__obf_state_122_4:
				if (((NewbieGuideComponent)(self)).IsGuideCompleted((2000141)))
				{
					goto __obf_state_122_0;
				}
				goto IL_00ba;
			__obf_state_122_3:
				((NewbieGuideComponent)(self)).TriggerGuide((2000141), (System.Action)(null));
				return;
			__obf_state_122_2:
				if (((CultivationComponent)(((Entity)(((Entity)(self)).ClientScene())).CultivationComp())).GetScheduleID() != ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).InvestigateUnlockScheduleId)
				{
					return;
				}
				goto __obf_state_122_4;
			__obf_state_122_0:
				if (!((NewbieGuideComponent)(self)).IsGuideCompleted((2000142)))
				{
					goto IL_00ba;
				}
				return;
			__obf_state_122_default:
				{
					if (!((NewbieGuideComponent)(self)).IsNewbieScript())
					{
						return;
					}
					goto __obf_state_122_2;
				}
			IL_00ba:
				goto __obf_state_122_3;


		}

		public static void TryStartWatchSurveyGuide2(this NewbieGuideComponent self)
		{
						goto __obf_state_123_default;
			__obf_state_123_2:
				if (((CultivationComponent)(((Entity)(((Entity)(self)).ClientScene())).CultivationComp())).GetScheduleID() != ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).InvestigateUnlockScheduleId)
				{
					return;
				}
				goto __obf_state_123_0;
			__obf_state_123_default:
				if (!((NewbieGuideComponent)(self)).IsNewbieScript())
				{
					return;
				}
				goto __obf_state_123_2;
			__obf_state_123_0:
				((NewbieGuideComponent)(self)).TriggerGuide((2000142), (System.Action)(null));
				return;


		}

		public static void TryPROTOCOL_MERCENARY(this NewbieGuideComponent self)
		{
			((NewbieGuideComponent)(self)).TriggerGuide((ExprUtility.Multiply((880833363), (596303536))), (System.Action)(null));
		}

		public static void TryStarSwitchCoreBoxGuide(this NewbieGuideComponent self)
		{
			((NewbieGuideComponent)(self)).TriggerGuide((3013001), (System.Action)(null));
		}

		public static void TryStartInheritBagFullGuide(this NewbieGuideComponent self)
		{
			((NewbieGuideComponent)(self)).TriggerGuide((2200002), (System.Action)(null));
		}

		public static void TryGloryMemorySettlementGuide(this NewbieGuideComponent self)
		{
			((NewbieGuideComponent)(self)).TriggerGuide((0x6FAC19BA ^ 1870787691), (System.Action)(null));
		}

		public static void TryGloryMemoryLobbyGuide(this NewbieGuideComponent self)
		{
			((NewbieGuideComponent)(self)).TriggerGuide((3009003), (System.Action)(null));
		}

		public static void TryStartPvpShopGuide(this NewbieGuideComponent self)
		{
			((NewbieGuideComponent)(self)).TriggerGuide((5000406), (System.Action)(null));
		}

		public static void TryStartScript10002ResetCellBoxGuide(this NewbieGuideComponent self)
		{
			int num = 2;
			CultivationComponent cultivationComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((CultivationComponent)(cultivationComponent)).GetScriptID((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0) == 10002)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((NewbieGuideComponent)(self)).TriggerGuide((ExprUtility.Multiply((1476675931), (1725153827))), (System.Action)(null));
					return;
				}
				cultivationComponent = ((Entity)(((Entity)(self)).ClientScene())).CultivationComp();
				if (cultivationComponent != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static void TryGloryMemorySecondSettlementGuide(this NewbieGuideComponent self)
		{
			int num = 4;
			object obj4 = default;
			int num13 = default;
			int num12 = default;
			int num11 = default;
			int num10 = default;
			object obj3 = default;
			bool flag = default;
			bool flag2 = default;
			object obj2 = default;
			int num3 = default;
			int num5 = default;
			int num7 = default;
			int num9 = default;
			while (true)
			{
				object obj;
				int num2;
				int num4;
				int num6;
				int num8;
				string text;
				switch (num)
				{
				case 6:
					Log.LogInfo((string)("[NewbieGuide][GloryMemory] 二段结算引导已完成后置，跳过: secondGuideId={0}"), (ExprUtility.Multiply((393542981), (-605575510))));
					return;
				case 0:
					Log.LogInfo((string)(obj4), (num13), (((byte)num12)) != 0, (num11), (((byte)num10)) != 0, (string)(obj3));
					if (flag)
					{
						num = (flag2 ? 6 : 2);
					}
					else
					{
						num = 1;
					}
					continue;
				case 5:
					obj = obj2;
					num2 = num3;
					num4 = num5;
					num6 = num7;
					num8 = num9;
					text = ZString.Concat((string)("len="), (((NewbieGuideComponent)(self)).NewbieGuideCompeteFlag.Length));
					goto IL_019d;
				case 2:
					Log.LogInfo((string)("[NewbieGuide][GloryMemory] 前置引导已完成且二段未完成，发起指定触发: secondGuideId={0}"), (3010002));
					((NewbieGuideComponent)(self)).TriggerGuide((3010002), (System.Action)(null));
					return;
				case 3:
					obj = obj2;
					num2 = num3;
					num4 = num5;
					num6 = num7;
					num8 = num9;
					text = "null(未同步)";
					goto IL_019d;
				case 1:
					{
						Log.LogInfo((string)("[NewbieGuide][GloryMemory] 前置引导(结算暂存引导)未完成，二段引导不触发: firstGuideId={0}"), (0x6FAC19BA ^ 1870787691));
						return;
					}
					IL_019d:
					obj3 = text;
					num10 = num8;
					num11 = num6;
					num12 = num4;
					num13 = num2;
					obj4 = obj;
					num = 0;
					continue;
				}
				flag = ((NewbieGuideComponent)(self)).IsGuideCompleted((0x6FAC19BA ^ 1870787691));
				flag2 = ((NewbieGuideComponent)(self)).IsGuideCompleted((3010002));
				int num14 = ExprUtility.Xor((1873549754), (1870787691));
				bool flag3 = flag;
				int num15 = 3010002;
				bool flag4 = flag2;
				if (((NewbieGuideComponent)(self)).NewbieGuideCompeteFlag != null)
				{
					num9 = (flag4 ? 1 : 0);
					num7 = num15;
					num5 = (flag3 ? 1 : 0);
					num3 = num14;
					obj2 = "[NewbieGuide][GloryMemory] 二段结算引导触发检查: firstGuideId={0} completed={1}, secondGuideId={2} completed={3}, competeFlag={4}";
					num = 5;
				}
				else
				{
					num9 = (flag4 ? 1 : 0);
					num7 = num15;
					num5 = (flag3 ? 1 : 0);
					num3 = num14;
					obj2 = "[NewbieGuide][GloryMemory] 二段结算引导触发检查: firstGuideId={0} completed={1}, secondGuideId={2} completed={3}, competeFlag={4}";
					num = 3;
				}
			}
		}

		public static void TryStartCultivationFailurePopGuide(this NewbieGuideComponent self)
		{
			((NewbieGuideComponent)(self)).TriggerGuide((ExprUtility.Multiply((1971437075), (-984452589))), (System.Action)(null));
		}

		public static void SetCurrentGuideStyleData(this NewbieGuideComponent self, NewbieGuideStyleData data)
		{
			if (self != null)
			{
				switch (0)
				{
				}
				((NewbieGuideComponent)(self)).CurrentGuideStyleData = (NewbieGuideStyleData)(data);
			}
		}

		public static void ClearCurrentGuideStyleData(this NewbieGuideComponent self)
		{
			if (self != null)
			{
				switch (0)
				{
				}
				((NewbieGuideComponent)(self)).CurrentGuideStyleData = (NewbieGuideStyleData)(null);
			}
		}

		public static NewbieGuideStyleData GetCurrentGuideStyleData(this NewbieGuideComponent self)
		{
			if (self == null)
			{
				return null;
			}
			return 0 switch
			{
				_ => ((NewbieGuideComponent)(self)).CurrentGuideStyleData, 
			};
		}

		public static void FireFailure(this NewbieGuideComponent self, string reason)
		{
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_NewbieGuideNotifyFailure
			{
				Reason = reason
			}));
		}

		public static void FireWait(this NewbieGuideComponent self, string key)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(key))
					{
						return;
					}
					break;
				case 1:
					GuideWaitEventBuffer.Record((string)(key));
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = key
					}));
					return;
				}
				num = 1;
			}
		}

		public static void MarkIsGuideClickCellBox(this NewbieGuideComponent self)
		{
			((NewbieGuideComponent)(self)).IsGuideClickCellBox = (((byte)(1))) != 0;
		}

		public static bool ConsumeCellBoxUnlockNeedSettle(this NewbieGuideComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					num = ((!((NewbieGuideComponent)(self)).IsGuideClickCellBox) ? 0 : 2);
					break;
				case 2:
					((NewbieGuideComponent)(self)).IsGuideClickCellBox = (((byte)(0))) != 0;
					return (byte)(1) != 0;
				}
			}
		}
	}
}
