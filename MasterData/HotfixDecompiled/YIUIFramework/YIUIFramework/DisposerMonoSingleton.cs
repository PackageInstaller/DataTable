namespace YIUIFramework
{
	public abstract class DisposerMonoSingleton : MonoBehaviour, IManagerAsyncInit, IManager, ISingleton, IDisposer
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ManagerAsyncInit>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DisposerMonoSingleton <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				DisposerMonoSingleton disposerMonoSingleton = <>4__this;
				bool result;
				try
				{
					ETTask<bool> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<bool>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_008a;
					}
					if (!disposerMonoSingleton.m_InitedSucceed)
					{
						awaiter = disposerMonoSingleton.MgrAsyncInit().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_008a;
					}
					UnityEngine.Debug.LogError(disposerMonoSingleton.gameObject.name + "已成功初始化过 请勿重复初始化");
					result = true;
					goto end_IL_000e;
					IL_008a:
					bool result2 = awaiter.GetResult();
					if (!result2)
					{
						UnityEngine.Debug.LogError(disposerMonoSingleton.gameObject.name + " 初始化失败");
					}
					else
					{
						disposerMonoSingleton.m_InitedSucceed = true;
					}
					result = result2;
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MgrAsyncInit>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				bool result;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = ETTask.CompletedTask.GetAwaiter();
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
					result = true;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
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

		private bool m_Disposed;

		private bool m_InitedSucceed;

		public bool Disposed
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2818))
				{
					return WrappersManagerImpl.GetPatch(2818).__Gen_Wrap_21(this);
				}
				return m_Disposed;
			}
		}

		public bool Enabled
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2826))
				{
					return WrappersManagerImpl.GetPatch(2826).__Gen_Wrap_21(this);
				}
				return true;
			}
		}

		public bool InitedSucceed
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2827))
				{
					return WrappersManagerImpl.GetPatch(2827).__Gen_Wrap_21(this);
				}
				return m_InitedSucceed;
			}
		}

		public bool Dispose()
		{
			if (WrappersManagerImpl.IsPatched(2819))
			{
				return WrappersManagerImpl.GetPatch(2819).__Gen_Wrap_21(this);
			}
			if (m_Disposed)
			{
				return false;
			}
			m_Disposed = true;
			OnDispose();
			gameObject.SafeDestroySelf();
			return true;
		}

		protected virtual void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(2821))
			{
				WrappersManagerImpl.GetPatch(2821).__Gen_Wrap_11(this);
			}
			else if (!m_Disposed && GetDontDestroyOnLoad() && UIOperationHelper.IsPlaying())
			{
				UnityEngine.Debug.LogError(name + " 请调用 Dispose/DisposeInst 来移除Mono单例 而非直接删除GameObject对象");
			}
		}

		protected virtual bool GetDontDestroyOnLoad()
		{
			if (WrappersManagerImpl.IsPatched(2822))
			{
				return WrappersManagerImpl.GetPatch(2822).__Gen_Wrap_21(this);
			}
			return true;
		}

		protected virtual bool GetHideAndDontSave()
		{
			if (WrappersManagerImpl.IsPatched(2823))
			{
				return WrappersManagerImpl.GetPatch(2823).__Gen_Wrap_21(this);
			}
			return false;
		}

		protected virtual void OnDispose()
		{
			if (WrappersManagerImpl.IsPatched(2820))
			{
				WrappersManagerImpl.GetPatch(2820).__Gen_Wrap_11(this);
			}
		}

		protected virtual void OnInitSingleton()
		{
			if (WrappersManagerImpl.IsPatched(2824))
			{
				WrappersManagerImpl.GetPatch(2824).__Gen_Wrap_11(this);
			}
		}

		protected virtual void OnUseSingleton()
		{
			if (WrappersManagerImpl.IsPatched(2825))
			{
				WrappersManagerImpl.GetPatch(2825).__Gen_Wrap_11(this);
			}
		}

		[AsyncStateMachine(typeof(<ManagerAsyncInit>d__15))]
		public ETTask<bool> ManagerAsyncInit()
		{
			if (WrappersManagerImpl.IsPatched(2828))
			{
				return WrappersManagerImpl.GetPatch(2828).__Gen_Wrap_331(this);
			}
			<ManagerAsyncInit>d__15 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<MgrAsyncInit>d__16))]
		protected virtual ETTask<bool> MgrAsyncInit()
		{
			if (WrappersManagerImpl.IsPatched(2830))
			{
				return WrappersManagerImpl.GetPatch(2830).__Gen_Wrap_331(this);
			}
			<MgrAsyncInit>d__16 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}
	}
}
