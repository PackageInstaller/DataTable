namespace YIUIFramework
{
	public class BaseComponent : UIBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayCloseAnim>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BaseComponent <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BaseComponent baseComponent = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = baseComponent.PlayByAnimEventHide().GetAwaiter();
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
		private struct <PlayOpenAnim>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BaseComponent <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BaseComponent baseComponent = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = baseComponent.PlayByAnimEventShow().GetAwaiter();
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

		protected sealed override void SealedInitialize()
		{
			if (WrappersManagerImpl.IsPatched(1740))
			{
				WrappersManagerImpl.GetPatch(1740).__Gen_Wrap_11(this);
			}
		}

		protected sealed override void SealedStart()
		{
			if (WrappersManagerImpl.IsPatched(1741))
			{
				WrappersManagerImpl.GetPatch(1741).__Gen_Wrap_11(this);
			}
		}

		protected sealed override void SealedOnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(1742))
			{
				WrappersManagerImpl.GetPatch(1742).__Gen_Wrap_11(this);
			}
		}

		[AsyncStateMachine(typeof(<PlayOpenAnim>d__3))]
		public ETTask PlayOpenAnim()
		{
			if (WrappersManagerImpl.IsPatched(1743))
			{
				return WrappersManagerImpl.GetPatch(1743).__Gen_Wrap_265(this);
			}
			<PlayOpenAnim>d__3 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<PlayCloseAnim>d__4))]
		public ETTask PlayCloseAnim()
		{
			if (WrappersManagerImpl.IsPatched(1746))
			{
				return WrappersManagerImpl.GetPatch(1746).__Gen_Wrap_265(this);
			}
			<PlayCloseAnim>d__4 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public void <>iFixBaseProxy_SealedInitialize()
		{
			base.SealedInitialize();
		}

		public void <>iFixBaseProxy_SealedStart()
		{
			base.SealedStart();
		}

		public void <>iFixBaseProxy_SealedOnDestroy()
		{
			base.SealedOnDestroy();
		}
	}
}
