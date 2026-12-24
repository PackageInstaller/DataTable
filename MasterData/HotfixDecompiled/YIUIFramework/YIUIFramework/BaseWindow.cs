namespace YIUIFramework
{
	public abstract class BaseWindow : UIBase
	{
		protected struct OpenBlockToken
		{
			public int Code;

			public int[] HandoverCodes;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InternalOnWindowCloseTween>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BaseWindow <>4__this;

			public bool tween;

			public bool bSetActive;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BaseWindow baseWindow = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0090;
					}
					baseWindow.OnCloseTweenStart();
					if (tween)
					{
						if (!baseWindow.WindowBanAwaitCloseTween)
						{
							awaiter = baseWindow.SealedOnWindowCloseTween(bSetActive).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0090;
						}
						baseWindow.SealedOnWindowCloseTween(bSetActive).Coroutine();
					}
					else
					{
						baseWindow.OnCloseTweenEnd();
					}
					goto end_IL_000e;
					IL_0090:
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
		private struct <InternalOnWindowOpenTween>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BaseWindow <>4__this;

			public bool tween;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BaseWindow baseWindow = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0084;
					}
					baseWindow.OnOpenTweenStart();
					if (tween)
					{
						if (!baseWindow.WindowBanAwaitOpenTween)
						{
							awaiter = baseWindow.SealedOnWindowOpenTween().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0084;
						}
						baseWindow.SealedOnWindowOpenTween().Coroutine();
					}
					else
					{
						baseWindow.OnOpenTweenEnd();
					}
					goto end_IL_000e;
					IL_0084:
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
		private struct <OnOpen>d__49 : IAsyncStateMachine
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__50 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BaseWindow <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BaseWindow baseWindow = <>4__this;
				bool result;
				try
				{
					ETTask<bool> awaiter;
					if (num != 0)
					{
						awaiter = baseWindow.OnOpen().GetAwaiter();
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
						awaiter = (ETTask<bool>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					result = awaiter.GetResult();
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
		private struct <ReleaseBlockOnInteract>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int interactFrame;

			public BaseWindow <>4__this;

			public OpenBlockToken token;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BaseWindow baseWindow = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = ET.Singleton<TimerComponent>.Instance.WaitAsync(interactFrame * 1000 / 30).GetAwaiter();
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
					if (!baseWindow.tweenClosing && !(baseWindow.OwnerGameObject == null))
					{
						baseWindow.ReleaseOpenBlock(token);
					}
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

		protected bool tweenClosing = true;

		public virtual EWindowOption WindowOption
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1821))
				{
					return WrappersManagerImpl.GetPatch(1821).__Gen_Wrap_334(this);
				}
				return EWindowOption.None;
			}
		}

		public virtual EWindowOpenOption WindowOpenOption { get; set; }

		public virtual EWindowCloseOption WindowCloseOption { get; set; }

		public virtual EUICategory Category
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2062))
				{
					return WrappersManagerImpl.GetPatch(2062).__Gen_Wrap_362(this);
				}
				return EUICategory.Normal;
			}
		}

		public virtual bool PlaySoundOnOpenTween
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2063))
				{
					return WrappersManagerImpl.GetPatch(2063).__Gen_Wrap_21(this);
				}
				return true;
			}
		}

		public virtual bool PlaySoundOnCloseTween
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2064))
				{
					return WrappersManagerImpl.GetPatch(2064).__Gen_Wrap_21(this);
				}
				return true;
			}
		}

		protected virtual bool BlockHandover
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1823))
				{
					return WrappersManagerImpl.GetPatch(1823).__Gen_Wrap_21(this);
				}
				return false;
			}
		}

		public virtual bool WindowFirstOpen
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1778))
				{
					return WrappersManagerImpl.GetPatch(1778).__Gen_Wrap_21(this);
				}
				return WindowOpenOption.HasFlag(EWindowOpenOption.FirstOpen);
			}
		}

		public virtual bool WindowLastClose
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1877))
				{
					return WrappersManagerImpl.GetPatch(1877).__Gen_Wrap_21(this);
				}
				return WindowCloseOption.HasFlag(EWindowCloseOption.LastClose);
			}
		}

		public virtual bool WindowBanTween
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1820))
				{
					return WrappersManagerImpl.GetPatch(1820).__Gen_Wrap_21(this);
				}
				return WindowOption.HasFlag(EWindowOption.BanTween);
			}
		}

		public virtual bool WindowBanAwaitOpenTween
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1804))
				{
					return WrappersManagerImpl.GetPatch(1804).__Gen_Wrap_21(this);
				}
				return WindowOpenOption.HasFlag(EWindowOpenOption.BanAwaitOpenTween);
			}
		}

		public virtual bool WindowBanAwaitCloseTween
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1789))
				{
					return WrappersManagerImpl.GetPatch(1789).__Gen_Wrap_21(this);
				}
				return WindowCloseOption.HasFlag(EWindowCloseOption.BanAwaitCloseTween);
			}
		}

		public virtual bool WindowSkipOtherOpenTween
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1865))
				{
					return WrappersManagerImpl.GetPatch(1865).__Gen_Wrap_21(this);
				}
				return WindowCloseOption.HasFlag(EWindowCloseOption.SkipOtherOpenTween);
			}
		}

		public virtual bool WindowSkipOtherCloseTween
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1783))
				{
					return WrappersManagerImpl.GetPatch(1783).__Gen_Wrap_21(this);
				}
				return WindowOpenOption.HasFlag(EWindowOpenOption.SkipOtherCloseTween);
			}
		}

		public virtual bool WindowDestroyImmediately
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2065))
				{
					return WrappersManagerImpl.GetPatch(2065).__Gen_Wrap_21(this);
				}
				return WindowCloseOption.HasFlag(EWindowCloseOption.DestroyImmediately);
			}
		}

		[AsyncStateMachine(typeof(<InternalOnWindowOpenTween>d__16))]
		internal ETTask InternalOnWindowOpenTween(bool tween = true)
		{
			if (WrappersManagerImpl.IsPatched(1802))
			{
				return WrappersManagerImpl.GetPatch(1802).__Gen_Wrap_330(this, tween);
			}
			<InternalOnWindowOpenTween>d__16 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.tween = tween;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<InternalOnWindowCloseTween>d__17))]
		internal ETTask InternalOnWindowCloseTween(bool tween = true, bool bSetActive = true)
		{
			if (WrappersManagerImpl.IsPatched(1787))
			{
				return WrappersManagerImpl.GetPatch(1787).__Gen_Wrap_329(this, tween, bSetActive);
			}
			<InternalOnWindowCloseTween>d__17 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.tween = tween;
			stateMachine.bSetActive = bSetActive;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		protected abstract ETTask SealedOnWindowOpenTween();

		protected abstract ETTask OnOpenTween();

		protected abstract void OnOpenTweenStart();

		protected abstract void OnOpenTweenEnd();

		protected abstract ETTask SealedOnWindowCloseTween(bool bSetActive);

		protected abstract ETTask OnCloseTween();

		protected abstract void OnCloseTweenStart();

		protected abstract void OnCloseTweenEnd();

		protected OpenBlockToken BeginOpenBlock()
		{
			if (WrappersManagerImpl.IsPatched(1822))
			{
				return WrappersManagerImpl.GetPatch(1822).__Gen_Wrap_339(this);
			}
			OpenBlockToken openBlockToken = new OpenBlockToken
			{
				Code = (BlockHandover ? m_PanelMgr.BanLayerOptionHandover() : m_PanelMgr.BanLayerOptionForever())
			};
			int num = ((uIAnimationAdapter != null) ? uIAnimationAdapter.GetInteractFrame(UIAnimationAdapter.UIAnimEvent.Show) : 0);
			if (num > 0)
			{
				openBlockToken.HandoverCodes = m_PanelMgr.CaptureHandoverBlockCodes();
				ReleaseBlockOnInteract(openBlockToken, num).Coroutine();
			}
			return openBlockToken;
		}

		protected void ReleaseOpenBlock(OpenBlockToken token)
		{
			if (WrappersManagerImpl.IsPatched(1829))
			{
				WrappersManagerImpl.GetPatch(1829).__Gen_Wrap_337(this, token);
				return;
			}
			if (BlockHandover)
			{
				m_PanelMgr.RecoverLayerOptionHandover(token.Code);
			}
			else
			{
				m_PanelMgr.RecoverLayerOptionForever(token.Code);
			}
			m_PanelMgr.RecoverHandoverBlockCodes(token.HandoverCodes);
		}

		[AsyncStateMachine(typeof(<ReleaseBlockOnInteract>d__32))]
		private ETTask ReleaseBlockOnInteract(OpenBlockToken token, int interactFrame)
		{
			if (WrappersManagerImpl.IsPatched(1827))
			{
				return WrappersManagerImpl.GetPatch(1827).__Gen_Wrap_338(this, token, interactFrame);
			}
			<ReleaseBlockOnInteract>d__32 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.token = token;
			stateMachine.interactFrame = interactFrame;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__49))]
		[IDTag(0)]
		protected virtual ETTask<bool> OnOpen()
		{
			if (WrappersManagerImpl.IsPatched(1799))
			{
				return WrappersManagerImpl.GetPatch(1799).__Gen_Wrap_331(this);
			}
			<OnOpen>d__49 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__50))]
		[IDTag(1)]
		protected virtual ETTask<bool> OnOpen(ParamVo param)
		{
			if (WrappersManagerImpl.IsPatched(2066))
			{
				return WrappersManagerImpl.GetPatch(2066).__Gen_Wrap_358(this, param);
			}
			<OnOpen>d__50 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		internal void OnWindowClose()
		{
			if (WrappersManagerImpl.IsPatched(1792))
			{
				WrappersManagerImpl.GetPatch(1792).__Gen_Wrap_11(this);
			}
			else
			{
				OnClose();
			}
		}

		protected virtual void OnClose()
		{
			if (WrappersManagerImpl.IsPatched(1793))
			{
				WrappersManagerImpl.GetPatch(1793).__Gen_Wrap_11(this);
			}
		}
	}
}
