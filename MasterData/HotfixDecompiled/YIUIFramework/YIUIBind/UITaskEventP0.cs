namespace YIUIBind
{
	public class UITaskEventP0 : UIEventBase, IUITaskEventInvoke
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Invoke>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UITaskEventP0 <>4__this;

			private List<ETTask> <list>5__2;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				UITaskEventP0 uITaskEventP = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_008b;
					}
					if (uITaskEventP.m_UITaskEventDelegates != null)
					{
						<list>5__2 = UITaskEventListPool.HandlerPool.Get();
						LinkedListNode<UITaskEventHandleP0> linkedListNode = uITaskEventP.m_UITaskEventDelegates.First;
						while (linkedListNode != null)
						{
							LinkedListNode<UITaskEventHandleP0> next = linkedListNode.Next;
							UITaskEventHandleP0 value = linkedListNode.Value;
							if (value.UITaskEventParamDelegate != null)
							{
								<list>5__2.Add(value.UITaskEventParamDelegate());
							}
							linkedListNode = next;
						}
						goto IL_008b;
					}
					YIUIFramework.Logger.LogWarning(uITaskEventP.EventName + " 未绑定任何事件");
					goto end_IL_000e;
					IL_008b:
					try
					{
						ETTask awaiter;
						if (num != 0)
						{
							awaiter = ETTaskHelper.WaitAll(<list>5__2).GetAwaiter();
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
					catch (Exception message)
					{
						YIUIFramework.Logger.LogError(message);
					}
					finally
					{
						if (num < 0)
						{
							UITaskEventListPool.HandlerPool.Release(<list>5__2);
						}
					}
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<list>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<list>5__2 = null;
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

		private LinkedList<UITaskEventHandleP0> m_UITaskEventDelegates;

		public LinkedList<UITaskEventHandleP0> UITaskEventDelegates
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1119))
				{
					return WrappersManagerImpl.GetPatch(1119).__Gen_Wrap_263(this);
				}
				return m_UITaskEventDelegates;
			}
		}

		public override bool IsTaskEvent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1124))
				{
					return WrappersManagerImpl.GetPatch(1124).__Gen_Wrap_21(this);
				}
				return true;
			}
		}

		public UITaskEventP0()
		{
		}

		public UITaskEventP0(string name)
			: base(name)
		{
		}

		[AsyncStateMachine(typeof(<Invoke>d__5))]
		public ETTask Invoke()
		{
			if (WrappersManagerImpl.IsPatched(1120))
			{
				return WrappersManagerImpl.GetPatch(1120).__Gen_Wrap_265(this);
			}
			<Invoke>d__5 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public override bool Clear()
		{
			if (WrappersManagerImpl.IsPatched(1125))
			{
				return WrappersManagerImpl.GetPatch(1125).__Gen_Wrap_21(this);
			}
			if (m_UITaskEventDelegates == null)
			{
				return false;
			}
			for (LinkedListNode<UITaskEventHandleP0> first = m_UITaskEventDelegates.First; first != null; first = m_UITaskEventDelegates.First)
			{
				PublicUITaskEventP0.HandlerPool.Release(first.Value);
			}
			LinkedListPool<UITaskEventHandleP0>.Release(m_UITaskEventDelegates);
			m_UITaskEventDelegates = null;
			return true;
		}

		public UITaskEventHandleP0 Add(UITaskEventDelegate callback)
		{
			if (WrappersManagerImpl.IsPatched(1126))
			{
				return WrappersManagerImpl.GetPatch(1126).__Gen_Wrap_267(this, callback);
			}
			if (m_UITaskEventDelegates == null)
			{
				m_UITaskEventDelegates = LinkedListPool<UITaskEventHandleP0>.Get();
			}
			if (callback == null)
			{
				YIUIFramework.Logger.LogError(EventName + " 添加了一个空回调");
			}
			UITaskEventHandleP0 uITaskEventHandleP = PublicUITaskEventP0.HandlerPool.Get();
			LinkedListNode<UITaskEventHandleP0> uiTaskNode = m_UITaskEventDelegates.AddLast(uITaskEventHandleP);
			return uITaskEventHandleP.Init(m_UITaskEventDelegates, uiTaskNode, callback);
		}

		public bool Remove(UITaskEventHandleP0 handle)
		{
			if (WrappersManagerImpl.IsPatched(1128))
			{
				return WrappersManagerImpl.GetPatch(1128).__Gen_Wrap_226(this, handle);
			}
			if (m_UITaskEventDelegates == null)
			{
				m_UITaskEventDelegates = LinkedListPool<UITaskEventHandleP0>.Get();
			}
			if (handle == null)
			{
				YIUIFramework.Logger.LogError(EventName + " UITaskEventParamHandle == null");
				return false;
			}
			return m_UITaskEventDelegates.Remove(handle);
		}

		public bool <>iFixBaseProxy_get_IsTaskEvent()
		{
			return base.IsTaskEvent;
		}

		public bool <>iFixBaseProxy_Clear()
		{
			return base.Clear();
		}
	}
}
