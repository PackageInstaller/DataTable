namespace YIUIFramework
{
	public class BaseView : BaseWindow, IYIUIView, IYIUIWindow
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseAsync>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BaseView <>4__this;

			public bool tween;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BaseView baseView = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = baseView.InternalOnWindowCloseTween(tween).GetAwaiter();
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
					baseView.OnWindowClose();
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
		private struct <OnCloseTween>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BaseView <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BaseView baseView = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = baseView.PlayByAnimEventHide().GetAwaiter();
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
		private struct <OnOpenTween>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BaseView <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BaseView baseView = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = baseView.PlayByAnimEventShow().GetAwaiter();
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
		private struct <Open>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BaseView <>4__this;

			private bool <success>5__2;

			private ETTask <tweenTask>5__3;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BaseView baseView = <>4__this;
				bool result2;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						if (num == 1)
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0141;
						}
						baseView.SetActive(value: true);
						<success>5__2 = false;
					}
					try
					{
						ETTask<bool> awaiter2;
						if (num != 0)
						{
							ETTask<bool> eTTask = baseView.OnOpen();
							<tweenTask>5__3 = baseView.InternalOnWindowOpenTween();
							awaiter2 = eTTask.GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter2;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
						}
						else
						{
							awaiter2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
						}
						bool result = awaiter2.GetResult();
						<success>5__2 = result;
					}
					catch (Exception ex)
					{
						Log.LogError("ResName=" + baseView.UIResName + ", err=" + ex.Message + ex.StackTrace);
						result2 = false;
						goto end_IL_000e;
					}
					if (<success>5__2)
					{
						awaiter = <tweenTask>5__3.GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 1);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0141;
					}
					goto IL_0148;
					IL_0141:
					awaiter.GetResult();
					goto IL_0148;
					IL_0148:
					result2 = <success>5__2;
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<tweenTask>5__3 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<tweenTask>5__3 = null;
				<>t__builder.SetResult(result2);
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
		private struct <PlayCloseAnim>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BaseView <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BaseView baseView = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = baseView.InternalOnWindowCloseTween().GetAwaiter();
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
		private struct <PlayOpenAnim>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BaseView <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BaseView baseView = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = baseView.InternalOnWindowOpenTween().GetAwaiter();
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
		private struct <SealedOnWindowCloseTween>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BaseView <>4__this;

			public bool bSetActive;

			private int <foreverCode>5__2;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BaseView baseView = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0045;
					}
					baseView.tweenClosing = true;
					if (baseView.ActiveSelf && !baseView.WindowBanTween)
					{
						<foreverCode>5__2 = baseView.m_PanelMgr.BanLayerOptionForever();
						goto IL_0045;
					}
					baseView.OnCloseTweenEnd();
					goto end_IL_000e;
					IL_0045:
					try
					{
						ETTask awaiter;
						if (num != 0)
						{
							awaiter = baseView.OnCloseTween().GetAwaiter();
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
					catch (Exception arg)
					{
						Log.LogError($"{baseView.UIResName} 关闭动画执行报错 {arg}");
					}
					finally
					{
						if (num < 0)
						{
							baseView.m_PanelMgr.RecoverLayerOptionForever(<foreverCode>5__2);
							if (baseView.tweenClosing & bSetActive)
							{
								baseView.OnCloseTweenEnd();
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SealedOnWindowOpenTween>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BaseView <>4__this;

			private OpenBlockToken <block>5__2;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BaseView baseView = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0038;
					}
					baseView.tweenClosing = false;
					if (!baseView.WindowBanTween)
					{
						<block>5__2 = baseView.BeginOpenBlock();
						goto IL_0038;
					}
					baseView.OnOpenTweenEnd();
					goto end_IL_000e;
					IL_0038:
					try
					{
						ETTask awaiter;
						if (num != 0)
						{
							awaiter = baseView.OnOpenTween().GetAwaiter();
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
					catch (Exception arg)
					{
						Log.LogError($"{baseView.UIResName} 打开动画执行报错 {arg}");
					}
					finally
					{
						if (num < 0)
						{
							baseView.ReleaseOpenBlock(<block>5__2);
							if (!baseView.tweenClosing)
							{
								baseView.OnOpenTweenEnd();
							}
						}
					}
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<block>5__2 = default;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<block>5__2 = default;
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
		private struct <UseBaseOpen>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BaseView <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BaseView baseView = <>4__this;
				bool result;
				try
				{
					ETTask<bool> awaiter;
					if (num != 0)
					{
						awaiter = baseView.Open().GetAwaiter();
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

		public virtual EViewWindowType ViewWindowType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1782))
				{
					return WrappersManagerImpl.GetPatch(1782).__Gen_Wrap_327(this);
				}
				return EViewWindowType.View;
			}
		}

		public virtual EViewStackOption StackOption
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1784))
				{
					return WrappersManagerImpl.GetPatch(1784).__Gen_Wrap_328(this);
				}
				return EViewStackOption.Visible;
			}
		}

		public BasePanel Owner { get; set; }

		protected override bool BlockHandover
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2045))
				{
					return WrappersManagerImpl.GetPatch(2045).__Gen_Wrap_21(this);
				}
				return true;
			}
		}

		protected sealed override void SealedInitialize()
		{
			if (WrappersManagerImpl.IsPatched(2033))
			{
				WrappersManagerImpl.GetPatch(2033).__Gen_Wrap_11(this);
			}
		}

		protected sealed override void SealedStart()
		{
			if (WrappersManagerImpl.IsPatched(2034))
			{
				WrappersManagerImpl.GetPatch(2034).__Gen_Wrap_11(this);
			}
		}

		protected sealed override void SealedOnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(2035))
			{
				WrappersManagerImpl.GetPatch(2035).__Gen_Wrap_11(this);
			}
		}

		[AsyncStateMachine(typeof(<PlayOpenAnim>d__11))]
		public ETTask PlayOpenAnim()
		{
			if (WrappersManagerImpl.IsPatched(2036))
			{
				return WrappersManagerImpl.GetPatch(2036).__Gen_Wrap_265(this);
			}
			<PlayOpenAnim>d__11 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<PlayCloseAnim>d__12))]
		public ETTask PlayCloseAnim()
		{
			if (WrappersManagerImpl.IsPatched(2039))
			{
				return WrappersManagerImpl.GetPatch(2039).__Gen_Wrap_265(this);
			}
			<PlayCloseAnim>d__12 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<SealedOnWindowOpenTween>d__13))]
		protected sealed override ETTask SealedOnWindowOpenTween()
		{
			if (WrappersManagerImpl.IsPatched(2042))
			{
				return WrappersManagerImpl.GetPatch(2042).__Gen_Wrap_265(this);
			}
			<SealedOnWindowOpenTween>d__13 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<SealedOnWindowCloseTween>d__16))]
		protected sealed override ETTask SealedOnWindowCloseTween(bool bSetActive)
		{
			if (WrappersManagerImpl.IsPatched(2046))
			{
				return WrappersManagerImpl.GetPatch(2046).__Gen_Wrap_330(this, bSetActive);
			}
			<SealedOnWindowCloseTween>d__16 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.bSetActive = bSetActive;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__17))]
		protected override ETTask OnOpenTween()
		{
			if (WrappersManagerImpl.IsPatched(2049))
			{
				return WrappersManagerImpl.GetPatch(2049).__Gen_Wrap_265(this);
			}
			<OnOpenTween>d__17 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__18))]
		protected override ETTask OnCloseTween()
		{
			if (WrappersManagerImpl.IsPatched(2052))
			{
				return WrappersManagerImpl.GetPatch(2052).__Gen_Wrap_265(this);
			}
			<OnCloseTween>d__18 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		protected override void OnOpenTweenStart()
		{
			if (WrappersManagerImpl.IsPatched(2055))
			{
				WrappersManagerImpl.GetPatch(2055).__Gen_Wrap_11(this);
				return;
			}
			if (OwnerGameObject != null)
			{
				OwnerGameObject.SetActive(value: true);
			}
			YIUIEventInterface.Instance.OnUIOpenTweenStart(this);
		}

		protected override void OnOpenTweenEnd()
		{
			if (WrappersManagerImpl.IsPatched(2056))
			{
				WrappersManagerImpl.GetPatch(2056).__Gen_Wrap_11(this);
			}
			else
			{
				YIUIEventInterface.Instance.OnUIOpenTweenAfter(this);
			}
		}

		protected override void OnCloseTweenStart()
		{
			if (WrappersManagerImpl.IsPatched(2057))
			{
				WrappersManagerImpl.GetPatch(2057).__Gen_Wrap_11(this);
			}
			else
			{
				YIUIEventInterface.Instance.OnUICloseTweenStart(this);
			}
		}

		protected override void OnCloseTweenEnd()
		{
			if (WrappersManagerImpl.IsPatched(2058))
			{
				WrappersManagerImpl.GetPatch(2058).__Gen_Wrap_11(this);
				return;
			}
			if (OwnerGameObject != null)
			{
				OwnerGameObject.SetActive(value: false);
			}
			YIUIEventInterface.Instance.OnUICloseTweenAfter(this);
		}

		public void Close(bool tween = true, bool ignoreElse = false, EWindowCloseOption closeOption = EWindowCloseOption.None)
		{
			if (WrappersManagerImpl.IsPatched(1810))
			{
				WrappersManagerImpl.GetPatch(1810).__Gen_Wrap_332(this, tween, ignoreElse, closeOption);
			}
			else
			{
				CloseAsync(tween).Coroutine();
			}
		}

		[AsyncStateMachine(typeof(<CloseAsync>d__24))]
		public ETTask CloseAsync(bool tween = true)
		{
			if (WrappersManagerImpl.IsPatched(1785))
			{
				return WrappersManagerImpl.GetPatch(1785).__Gen_Wrap_330(this, tween);
			}
			<CloseAsync>d__24 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.tween = tween;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<Open>d__25))]
		public ETTask<bool> Open()
		{
			if (WrappersManagerImpl.IsPatched(1797))
			{
				return WrappersManagerImpl.GetPatch(1797).__Gen_Wrap_331(this);
			}
			<Open>d__25 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public async ETTask<bool> Open<P1>(P1 p1)
		{
			if (!(this is IYIUIOpen<P1> iYIUIOpen))
			{
				return await UseBaseOpen();
			}
			SetActive(value: true);
			ETTask tweenTask;
			bool success;
			try
			{
				ETTask<bool> eTTask = iYIUIOpen.OnOpen(p1);
				tweenTask = InternalOnWindowOpenTween();
				success = await eTTask;
			}
			catch (Exception ex)
			{
				Log.LogError("ResName" + UIResName + ", err=" + ex.Message + ex.StackTrace);
				return false;
			}
			if (success)
			{
				await tweenTask;
			}
			return success;
		}

		public async ETTask<bool> Open<P1, P2>(P1 p1, P2 p2)
		{
			if (!(this is IYIUIOpen<P1, P2> iYIUIOpen))
			{
				return await UseBaseOpen();
			}
			SetActive(value: true);
			ETTask tweenTask;
			bool success;
			try
			{
				ETTask<bool> eTTask = iYIUIOpen.OnOpen(p1, p2);
				tweenTask = InternalOnWindowOpenTween();
				success = await eTTask;
			}
			catch (Exception ex)
			{
				Log.LogError("ResName" + UIResName + ", err=" + ex.Message + ex.StackTrace);
				return false;
			}
			if (success)
			{
				await tweenTask;
			}
			return success;
		}

		public async ETTask<bool> Open<P1, P2, P3>(P1 p1, P2 p2, P3 p3)
		{
			if (!(this is IYIUIOpen<P1, P2, P3> iYIUIOpen))
			{
				return await UseBaseOpen();
			}
			SetActive(value: true);
			ETTask tweenTask;
			bool success;
			try
			{
				ETTask<bool> eTTask = iYIUIOpen.OnOpen(p1, p2, p3);
				tweenTask = InternalOnWindowOpenTween();
				success = await eTTask;
			}
			catch (Exception ex)
			{
				Log.LogError("ResName" + UIResName + ", err=" + ex.Message + ex.StackTrace);
				return false;
			}
			if (success)
			{
				await tweenTask;
			}
			return success;
		}

		public async ETTask<bool> Open<P1, P2, P3, P4>(P1 p1, P2 p2, P3 p3, P4 p4)
		{
			if (!(this is IYIUIOpen<P1, P2, P3, P4> iYIUIOpen))
			{
				return await UseBaseOpen();
			}
			SetActive(value: true);
			ETTask tweenTask;
			bool success;
			try
			{
				ETTask<bool> eTTask = iYIUIOpen.OnOpen(p1, p2, p3, p4);
				tweenTask = InternalOnWindowOpenTween();
				success = await eTTask;
			}
			catch (Exception ex)
			{
				Log.LogError("ResName" + UIResName + ", err=" + ex.Message + ex.StackTrace);
				return false;
			}
			if (success)
			{
				await tweenTask;
			}
			return success;
		}

		public async ETTask<bool> Open<P1, P2, P3, P4, P5>(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5)
		{
			if (!(this is IYIUIOpen<P1, P2, P3, P4, P5> iYIUIOpen))
			{
				return await UseBaseOpen();
			}
			SetActive(value: true);
			ETTask tweenTask;
			bool success;
			try
			{
				ETTask<bool> eTTask = iYIUIOpen.OnOpen(p1, p2, p3, p4, p5);
				tweenTask = InternalOnWindowOpenTween();
				success = await eTTask;
			}
			catch (Exception ex)
			{
				Log.LogError("ResName" + UIResName + ", err=" + ex.Message + ex.StackTrace);
				return false;
			}
			if (success)
			{
				await tweenTask;
			}
			return success;
		}

		[AsyncStateMachine(typeof(<UseBaseOpen>d__31))]
		private ETTask<bool> UseBaseOpen()
		{
			if (WrappersManagerImpl.IsPatched(2059))
			{
				return WrappersManagerImpl.GetPatch(2059).__Gen_Wrap_331(this);
			}
			<UseBaseOpen>d__31 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		protected async ETTask<T> OpenViewAsync<T>() where T : BaseView, new()
		{
			if (Owner == null)
			{
				Log.LogError("View: {0} 不属于任何 Panel", UIResName);
				return null;
			}
			return await Owner.OpenViewAsync<T>();
		}

		protected async ETTask<T> OpenViewAsync<T, P1>(P1 p1) where T : BaseView, IYIUIOpen<P1>, new()
		{
			if (Owner == null)
			{
				Log.LogError("View: {0} 不属于任何 Panel", UIResName);
				return null;
			}
			return await Owner.OpenViewAsync<T, P1>(p1);
		}

		protected async ETTask<T> OpenViewAsync<T, P1, P2>(P1 p1, P2 p2) where T : BaseView, IYIUIOpen<P1, P2>, new()
		{
			if (Owner == null)
			{
				Log.LogError("View: {0} 不属于任何 Panel", UIResName);
				return null;
			}
			return await Owner.OpenViewAsync<T, P1, P2>(p1, p2);
		}

		protected async ETTask<T> OpenViewAsync<T, P1, P2, P3>(P1 p1, P2 p2, P3 p3) where T : BaseView, IYIUIOpen<P1, P2, P3>, new()
		{
			if (Owner == null)
			{
				Log.LogError("View: {0} 不属于任何 Panel", UIResName);
				return null;
			}
			return await Owner.OpenViewAsync<T, P1, P2, P3>(p1, p2, p3);
		}

		protected async ETTask<T> OpenViewAsync<T, P1, P2, P3, P4>(P1 p1, P2 p2, P3 p3, P4 p4) where T : BaseView, IYIUIOpen<P1, P2, P3, P4>, new()
		{
			if (Owner == null)
			{
				Log.LogError("View: {0} 不属于任何 Panel", UIResName);
				return null;
			}
			return await Owner.OpenViewAsync<T, P1, P2, P3, P4>(p1, p2, p3, p4);
		}

		protected async ETTask<T> OpenViewAsync<T, P1, P2, P3, P4, P5>(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5) where T : BaseView, IYIUIOpen<P1, P2, P3, P4, P5>, new()
		{
			if (Owner == null)
			{
				Log.LogError("View: {0} 不属于任何 Panel", UIResName);
				return null;
			}
			return await Owner.OpenViewAsync<T, P1, P2, P3, P4, P5>(p1, p2, p3, p4, p5);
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

		public bool <>iFixBaseProxy_get_BlockHandover()
		{
			return base.BlockHandover;
		}
	}
}
