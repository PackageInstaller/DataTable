namespace YIUIBind
{
	[AddComponentMenu("YIUIBind/TaskEvent/点击 【Click】 UITaskEventBindClick")]
	public class UITaskEventBindClick : UIEventBind, IPointerClickHandler, IEventSystemHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnUIEvent>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UITaskEventBindClick <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				UITaskEventBindClick uITaskEventBindClick = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_007e;
					}
					if (num != 1)
					{
						if (uITaskEventBindClick.GuideCallbackPreInvoke)
						{
							uITaskEventBindClick.FireGuideCallback();
							awaiter = uITaskEventBindClick.m_UIEvent.InvokeAsync().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_007e;
						}
						awaiter = uITaskEventBindClick.m_UIEvent.InvokeAsync().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 1);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					awaiter.GetResult();
					uITaskEventBindClick.FireGuideCallback();
					goto end_IL_000e;
					IL_007e:
					awaiter.GetResult();
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>t__builder.SetResult();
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
		private struct <TaskEvent>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UITaskEventBindClick <>4__this;

			public PointerEventData eventData;

			private int <banLayerCode>5__2;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				UITaskEventBindClick uITaskEventBindClick = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0045;
					}
					if (uITaskEventBindClick.m_UIEvent != null)
					{
						<banLayerCode>5__2 = 0;
						if (uITaskEventBindClick.m_BanLayerOption)
						{
							<banLayerCode>5__2 = YIUIFramework.Singleton<PanelMgr>.Inst.BanLayerOptionHandover();
						}
						uITaskEventBindClick.ClickTasking = true;
						goto IL_0045;
					}
					goto end_IL_000e;
					IL_0045:
					try
					{
						ETTask awaiter;
						if (num != 0)
						{
							awaiter = uITaskEventBindClick.OnUIEvent(eventData).GetAwaiter();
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
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
						}
						awaiter.GetResult();
					}
					finally
					{
						if (num < 0)
						{
							uITaskEventBindClick.ClickTasking = false;
							if (uITaskEventBindClick.m_BanLayerOption)
							{
								YIUIFramework.Singleton<PanelMgr>.Inst.RecoverLayerOptionHandover(<banLayerCode>5__2);
							}
						}
					}
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>t__builder.SetResult();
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

		[SerializeField]
		private bool m_SkipWhenDrag;

		[SerializeField]
		private Selectable m_Selectable;

		[SerializeField]
		private bool m_BanLayerOption;

		[NonSerialized]
		internal List<EUIEventParamType> m_BaseFilterParamType = new List<EUIEventParamType>();

		[NonSerialized]
		protected bool ClickTasking;

		protected override bool IsTaskEvent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1318))
				{
					return WrappersManagerImpl.GetPatch(1318).__Gen_Wrap_21(this);
				}
				return true;
			}
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1303))
			{
				WrappersManagerImpl.GetPatch(1303).__Gen_Wrap_12(this, eventData);
			}
			else if ((!(m_Selectable != null) || m_Selectable.interactable) && (!m_SkipWhenDrag || !eventData.dragging) && !ClickTasking)
			{
				TaskEvent(eventData).Coroutine();
			}
		}

		protected override List<EUIEventParamType> GetFilterParamType()
		{
			if (WrappersManagerImpl.IsPatched(1319))
			{
				return WrappersManagerImpl.GetPatch(1319).__Gen_Wrap_274(this);
			}
			return m_BaseFilterParamType;
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(1320))
			{
				WrappersManagerImpl.GetPatch(1320).__Gen_Wrap_11(this);
				return;
			}
			if ((object)m_Selectable == null)
			{
				m_Selectable = GetComponent<Selectable>();
			}
			ClickTasking = false;
		}

		[AsyncStateMachine(typeof(<TaskEvent>d__10))]
		protected ETTask TaskEvent(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1304))
			{
				return WrappersManagerImpl.GetPatch(1304).__Gen_Wrap_275(this, eventData);
			}
			<TaskEvent>d__10 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.eventData = eventData;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<OnUIEvent>d__11))]
		protected virtual ETTask OnUIEvent(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1310))
			{
				return WrappersManagerImpl.GetPatch(1310).__Gen_Wrap_275(this, eventData);
			}
			<OnUIEvent>d__11 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}
	}
}
