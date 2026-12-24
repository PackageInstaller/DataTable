namespace VGame.YIUI.MatchRecord
{
	public sealed class FindDetailsView : FindDetailsViewBase, IYIUIOpen<MatchRecordPanelMode, MemoryCardBriefData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__2 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e4;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e4;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00e4:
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
		private struct <OnOpen>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public FindDetailsView <>4__this;

			public MemoryCardBriefData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FindDetailsView findDetailsView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_004d;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((MatchRecordDetailContent)(((FindDetailsViewBase)(findDetailsView)).u_UIMatchRecordDetailContent)).SetData((MemoryCardBriefData)(data));
								flag = (byte)(1) != 0;
								break;
							}
							IL_004d:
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

		protected override void Initialize()
		{
			((FindDetailsViewBase)(this)).u_UIMatchRecordDetailContent.OnCloseRequested = CloseDetail;
			((FindDetailsViewBase)(this)).u_UIMatchRecordDetailContent.OnExpandScreenRequested = OpenMemoryCardDetailView;
		}

		protected override void OnDestroy()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((FindDetailsViewBase)(this)).u_UIMatchRecordDetailContent != null)
					{
						break;
					}
					return;
				case 1:
					((FindDetailsViewBase)(this)).u_UIMatchRecordDetailContent.OnCloseRequested = null;
					((FindDetailsViewBase)(this)).u_UIMatchRecordDetailContent.OnExpandScreenRequested = null;
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__2))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__3))]
		public unsafe ETTask<bool> OnOpen(MatchRecordPanelMode mode, MemoryCardBriefData data)
		{
			<OnOpen>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
			int num = 0;
			MatchRecordDetailContent matchRecordDetailContent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((MatchRecordDetailContent)(matchRecordDetailContent)).ClearData();
					return;
				}
				MatchRecordDetailContent matchRecordDetailContent2 = ((FindDetailsViewBase)(this)).u_UIMatchRecordDetailContent;
				if (matchRecordDetailContent2 == null)
				{
					matchRecordDetailContent = matchRecordDetailContent2;
					num = 1;
				}
				else
				{
					matchRecordDetailContent = matchRecordDetailContent2;
					num = 2;
				}
			}
		}

		private void CloseDetail()
		{
			int num = 0;
			MatchRecordPanel matchRecordPanel = default;
			while (true)
			{
				switch (num)
				{
				default:
					matchRecordPanel = ((BaseView)(this)).Owner as MatchRecordPanel;
					if (matchRecordPanel != null)
					{
						break;
					}
					return;
				case 1:
					((MatchRecordPanel)(matchRecordPanel)).CloseView((EMatchRecordPanelViewEnum)(2));
					return;
				}
				num = 1;
			}
		}

		private void OpenMemoryCardDetailView(MemoryCardBriefData data)
		{
			int num = 1;
			MatchRecordPanel matchRecordPanel = default;
			while (true)
			{
				switch (num)
				{
				default:
					matchRecordPanel = ((BaseView)(this)).Owner as MatchRecordPanel;
					if (matchRecordPanel != null)
					{
						break;
					}
					return;
				case 0:
					((ETTask)(((MatchRecordPanel)(matchRecordPanel)).OpenMemoryCardDetailView((MemoryCardBriefData)(data)))).Coroutine();
					return;
				}
				num = 0;
			}
		}
	}
}
