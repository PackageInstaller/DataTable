namespace YIUIFramework
{
	public abstract class BasePanel : BaseWindow, IYIUIPanel, IYIUIWindow
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseAsync>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BasePanel <>4__this;

			public bool tween;

			public bool ignoreElse;

			public EWindowCloseOption closeOption;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = basePanel.m_PanelMgr.ClosePanelAsync(basePanel.UIResName, tween, ignoreElse, closeOption).GetAwaiter();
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
		private struct <CloseLastView>d__62 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BaseView view;

			public BasePanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00df;
					}
					if (view.ViewWindowType == EViewWindowType.View)
					{
						bool windowSkipOtherCloseTween = view.WindowSkipOtherCloseTween;
						if (basePanel.u_CurrentOpenView != null && basePanel.u_CurrentOpenView != view)
						{
							switch (basePanel.u_CurrentOpenView.StackOption)
							{
							case EViewStackOption.Visible:
								basePanel.u_CurrentOpenView.SetActive(value: false);
								goto IL_0113;
							case EViewStackOption.VisibleTween:
								break;
							default:
								UnityEngine.Debug.LogError($"新增类型未实现 {basePanel.u_CurrentOpenView.StackOption}");
								basePanel.u_CurrentOpenView.SetActive(value: false);
								goto IL_0113;
							case EViewStackOption.None:
								goto IL_0113;
							}
							awaiter = basePanel.u_CurrentOpenView.CloseAsync(!windowSkipOtherCloseTween).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_00df;
						}
						goto IL_0113;
					}
					goto end_IL_000e;
					IL_0113:
					basePanel.u_CurrentOpenView = view;
					goto end_IL_000e;
					IL_00df:
					awaiter.GetResult();
					goto IL_0113;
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
		private struct <CloseViewAsync>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BasePanel <>4__this;

			public string resName;

			public bool tween;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				bool result;
				try
				{
					ETTask<bool> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<bool>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_008e;
					}
					var (flag, view) = basePanel.ExistView(resName);
					if (flag)
					{
						awaiter = basePanel.CloseViewAsync(view, tween).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_008e;
					}
					result = false;
					goto end_IL_000e;
					IL_008e:
					result = awaiter.GetResult();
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
		private struct <CloseViewAsync>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BaseView view;

			public bool tween;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				bool result;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0074;
					}
					if (view != null)
					{
						awaiter = view.CloseAsync(tween).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0074;
					}
					result = false;
					goto end_IL_0007;
					IL_0074:
					awaiter.GetResult();
					view.Owner = null;
					result = true;
					end_IL_0007:;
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
		private struct <DoCountDownDestroyPanel>d__112 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BasePanel <>4__this;

			public ETCancellationToken token;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = ET.Singleton<TimerComponent>.Instance.WaitAsync((long)(basePanel.CachePanelTime * 1000f), token).GetAwaiter();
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
					if (!token.IsCancel())
					{
						token = null;
						if ((bool)basePanel.OwnerGameObject)
						{
							UnityEngine.Object.Destroy(basePanel.OwnerGameObject);
						}
						Singleton<PanelMgr>.Inst.RemoveUIReset(basePanel.UIResName);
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetView>d__70 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<BaseView> <>t__builder;

			public BasePanel <>4__this;

			public string viewName;

			private RectTransform <parent>5__2;

			private AsyncLockComponent <asyncLock>5__3;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				BaseView result;
				try
				{
					ETTask<AsyncLockComponent> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<AsyncLockComponent>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00bf;
					}
					if (num == 1)
					{
						goto IL_00d1;
					}
					<parent>5__2 = basePanel.GetViewParent(viewName);
					if (!(<parent>5__2 == null))
					{
						awaiter = Singleton<AsyncLockMgr>.Inst.Wait(viewName.GetHashCode()).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00bf;
					}
					UnityEngine.Debug.LogError("不存在这个View  请检查 " + viewName);
					result = null;
					goto end_IL_000e;
					IL_00d1:
					try
					{
						ETTask<BaseView> awaiter2;
						if (num == 1)
						{
							awaiter2 = (ETTask<BaseView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0187;
						}
						if (basePanel.m_ExistView.ContainsKey(viewName))
						{
							result = basePanel.m_ExistView[viewName];
						}
						else
						{
							UIBindVo? bindVoByPath = UIBindHelper.GetBindVoByPath(basePanel.UIPkgName, viewName);
							if (bindVoByPath.HasValue)
							{
								awaiter2 = YIUIFactory.InstantiateAsync<BaseView>(bindVoByPath.Value, <parent>5__2).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (<>1__state = 1);
									<>u__1 = awaiter2;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_0187;
							}
							result = null;
						}
						goto end_IL_00d1;
						IL_0187:
						BaseView result2 = awaiter2.GetResult();
						basePanel.AddExistView(viewName, result2);
						result = result2;
						end_IL_00d1:;
					}
					finally
					{
						if (num < 0 && <asyncLock>5__3 != null)
						{
							((IDisposable)<asyncLock>5__3).Dispose();
						}
					}
					goto end_IL_000e;
					IL_00bf:
					AsyncLockComponent result3 = awaiter.GetResult();
					<asyncLock>5__3 = result3;
					goto IL_00d1;
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<parent>5__2 = null;
					<asyncLock>5__3 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<parent>5__2 = null;
				<asyncLock>5__3 = null;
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
		private struct <GetView>d__83 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<BaseView> <>t__builder;

			public Type viewType;

			public BasePanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				BaseView result;
				try
				{
					ETTask<BaseView> awaiter;
					if (num != 0)
					{
						string name = viewType.Name;
						awaiter = basePanel.GetView(name).GetAwaiter();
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
						awaiter = (ETTask<BaseView>)<>u__1;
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
		private struct <OnCloseTween>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BasePanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = basePanel.PlayByAnimEventHide().GetAwaiter();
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
		private struct <OnOpenTween>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BasePanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = basePanel.PlayByAnimEventShow().GetAwaiter();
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
		private struct <Open>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BasePanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				bool result;
				try
				{
					ETTask<bool> awaiter;
					if (num != 0)
					{
						basePanel.SetVisibleAndActive(isOn: true);
						awaiter = basePanel.OpenInternal(basePanel.OnOpen()).GetAwaiter();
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
		private struct <OpenInternal>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BasePanel <>4__this;

			public ETTask<bool> onOpenTask;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				bool result2;
				try
				{
					_ = 2;
					try
					{
						ETTask<bool> awaiter;
						bool result;
						switch (num)
						{
						default:
							if (basePanel.UseTransitionOpen)
							{
								awaiter = basePanel.TransitionOpenInternal(onOpenTask).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (<>1__state = 0);
									<>u__1 = awaiter;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_0086;
							}
							if (basePanel.PanelOpenAfterOnOpen)
							{
								awaiter = basePanel.OpenTweenAfterOnOpen(onOpenTask).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (<>1__state = 1);
									<>u__1 = awaiter;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_00f3;
							}
							awaiter = basePanel.OpenTweenWithOnOpen(onOpenTask).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 2);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0156;
						case 0:
							awaiter = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0086;
						case 1:
							awaiter = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f3;
						case 2:
							{
								awaiter = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0156;
							}
							IL_00f3:
							result = awaiter.GetResult();
							break;
							IL_0156:
							result = awaiter.GetResult();
							break;
							IL_0086:
							result2 = awaiter.GetResult();
							goto end_IL_0013;
						}
						result2 = result;
						end_IL_0013:;
					}
					catch (Exception ex)
					{
						Log.LogError("ResName" + basePanel.UIResName + ", err=" + ex.Message + ex.StackTrace);
						result2 = false;
					}
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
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
		private struct <OpenTweenAfterOnOpen>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ETTask<bool> onOpenTask;

			public BasePanel <>4__this;

			private PanelMgr <mgr>5__2;

			private int <panelBGCode>5__3;

			private object <>u__1;

			private bool <success>5__4;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				bool result2;
				try
				{
					ETTask<bool> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<bool>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0080;
					}
					if ((uint)(num - 1) > 1u)
					{
						<mgr>5__2 = Singleton<PanelMgr>.Inst;
						if (<mgr>5__2 == null)
						{
							awaiter = onOpenTask.GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0080;
						}
						basePanel.SetVisiblie(isVisible: false);
						<panelBGCode>5__3 = <mgr>5__2.ActivePanelLayerBG(basePanel.Layer, basePanel.PanelNotFull);
					}
					try
					{
						ETTask awaiter2;
						if (num == 1 || num != 2)
						{
							try
							{
								if (num != 1)
								{
									awaiter = onOpenTask.GetAwaiter();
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
									awaiter = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
								}
								bool result = awaiter.GetResult();
								<success>5__4 = result;
							}
							finally
							{
								if (num < 0)
								{
									basePanel.SetVisiblie(isVisible: true);
								}
							}
							if (!<success>5__4 || !basePanel.ActiveSelf)
							{
								goto IL_019e;
							}
							awaiter2 = basePanel.InternalOnWindowOpenTween().GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (<>1__state = 2);
								<>u__1 = awaiter2;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
						}
						else
						{
							awaiter2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
						}
						awaiter2.GetResult();
						goto IL_019e;
						IL_019e:
						result2 = <success>5__4;
					}
					finally
					{
						if (num < 0)
						{
							<mgr>5__2.DeactivePanelLayerBG(<panelBGCode>5__3);
						}
					}
					goto end_IL_000e;
					IL_0080:
					result2 = awaiter.GetResult();
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<mgr>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<mgr>5__2 = null;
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
		private struct <OpenTweenWithOnOpen>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BasePanel <>4__this;

			public ETTask<bool> onOpenTask;

			private ETTask <tweenTask>5__2;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				bool result;
				try
				{
					ETTask awaiter;
					ETTask<bool> awaiter2;
					if (num != 0)
					{
						if (num == 1)
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d8;
						}
						<tweenTask>5__2 = basePanel.PanelInternalTweenShow();
						awaiter2 = onOpenTask.GetAwaiter();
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
					if (awaiter2.GetResult())
					{
						awaiter = <tweenTask>5__2.GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 1);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00d8;
					}
					result = false;
					goto end_IL_000e;
					IL_00d8:
					awaiter.GetResult();
					result = true;
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<tweenTask>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<tweenTask>5__2 = null;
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
		private struct <OpenViewAfter>d__61 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool success;

			public BaseView view;

			public BasePanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0088;
					}
					if (success)
					{
						view.Owner = basePanel;
						if (view.WindowFirstOpen)
						{
							awaiter = basePanel.CloseLastView(view).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0088;
						}
					}
					else
					{
						view.Close(tween: false);
					}
					goto end_IL_000e;
					IL_0088:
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
		private struct <OpenViewAsync>d__71 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<BaseView> <>t__builder;

			public BasePanel <>4__this;

			public string viewName;

			private BaseView <view>5__2;

			private bool <success>5__3;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				BaseView result2;
				try
				{
					ETTask<BaseView> awaiter2;
					ETTask awaiter;
					BaseView result;
					switch (num)
					{
					default:
						awaiter2 = basePanel.GetView(viewName).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter2;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_0081;
					case 0:
						awaiter2 = (ETTask<BaseView>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0081;
					case 1:
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0103;
					case 2:
						try
						{
							ETTask<bool> awaiter3;
							if (num != 2)
							{
								awaiter3 = <view>5__2.Open().GetAwaiter();
								if (!awaiter3.IsCompleted)
								{
									num = (<>1__state = 2);
									<>u__1 = awaiter3;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
									return;
								}
							}
							else
							{
								awaiter3 = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
							}
							bool result3 = awaiter3.GetResult();
							<success>5__3 = result3;
						}
						catch (Exception ex)
						{
							Log.LogError("ResName=" + <view>5__2.UIResName + ", err=" + ex.Message + ex.StackTrace);
						}
						awaiter = basePanel.OpenViewAfter(<view>5__2, <success>5__3).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 3);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						break;
					case 3:
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						}
						IL_0103:
						awaiter.GetResult();
						goto case 2;
						IL_0081:
						result = awaiter2.GetResult();
						<view>5__2 = result;
						if (<view>5__2 != null)
						{
							<success>5__3 = false;
							awaiter = basePanel.OpenViewBefore(<view>5__2).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 1);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0103;
						}
						result2 = null;
						goto end_IL_000e;
					}
					awaiter.GetResult();
					result2 = <view>5__2;
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<view>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<view>5__2 = null;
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
		private struct <OpenViewAsync>d__84 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<BaseView> <>t__builder;

			public BasePanel <>4__this;

			public Type viewType;

			private BaseView <view>5__2;

			private bool <success>5__3;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				BaseView result2;
				try
				{
					ETTask<BaseView> awaiter2;
					ETTask awaiter;
					BaseView result;
					switch (num)
					{
					default:
						awaiter2 = basePanel.GetView(viewType).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter2;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_0081;
					case 0:
						awaiter2 = (ETTask<BaseView>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0081;
					case 1:
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0103;
					case 2:
						try
						{
							ETTask<bool> awaiter3;
							if (num != 2)
							{
								awaiter3 = <view>5__2.Open().GetAwaiter();
								if (!awaiter3.IsCompleted)
								{
									num = (<>1__state = 2);
									<>u__1 = awaiter3;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
									return;
								}
							}
							else
							{
								awaiter3 = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
							}
							bool result3 = awaiter3.GetResult();
							<success>5__3 = result3;
						}
						catch (Exception ex)
						{
							Log.LogError("ResName=" + <view>5__2.UIResName + ", err=" + ex.Message + ex.StackTrace);
						}
						awaiter = basePanel.OpenViewAfter(<view>5__2, <success>5__3).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 3);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						break;
					case 3:
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						}
						IL_0103:
						awaiter.GetResult();
						goto case 2;
						IL_0081:
						result = awaiter2.GetResult();
						<view>5__2 = result;
						if (<view>5__2 != null)
						{
							<success>5__3 = false;
							awaiter = basePanel.OpenViewBefore(<view>5__2).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 1);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0103;
						}
						result2 = null;
						goto end_IL_000e;
					}
					awaiter.GetResult();
					result2 = <view>5__2;
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<view>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<view>5__2 = null;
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
		private struct <OpenViewBefore>d__60 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BaseView view;

			public BasePanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0074;
					}
					if (!view.WindowFirstOpen)
					{
						awaiter = basePanel.CloseLastView(view).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0074;
					}
					goto end_IL_000e;
					IL_0074:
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
		private struct <PanelInternalTweenHide>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BasePanel <>4__this;

			public bool tween;

			public bool bSetActive;

			private PanelMgr <mgr>5__2;

			private int <panelBGCode>5__3;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0047;
					}
					<mgr>5__2 = Singleton<PanelMgr>.Inst;
					if (<mgr>5__2 != null)
					{
						<panelBGCode>5__3 = <mgr>5__2.ActivePanelLayerBG(basePanel.Layer, basePanel.PanelNotFull);
						goto IL_0047;
					}
					goto end_IL_000e;
					IL_0047:
					try
					{
						ETTask awaiter;
						if (num != 0)
						{
							awaiter = basePanel.InternalOnWindowCloseTween(tween, bSetActive).GetAwaiter();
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
							<mgr>5__2.DeactivePanelLayerBG(<panelBGCode>5__3);
						}
					}
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<mgr>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<mgr>5__2 = null;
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
		private struct <PanelInternalTweenShow>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BasePanel <>4__this;

			public bool tween;

			private PanelMgr <mgr>5__2;

			private int <panelBGCode>5__3;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0047;
					}
					<mgr>5__2 = Singleton<PanelMgr>.Inst;
					if (<mgr>5__2 != null)
					{
						<panelBGCode>5__3 = <mgr>5__2.ActivePanelLayerBG(basePanel.Layer, basePanel.PanelNotFull);
						goto IL_0047;
					}
					goto end_IL_000e;
					IL_0047:
					try
					{
						ETTask awaiter;
						if (num != 0)
						{
							awaiter = basePanel.InternalOnWindowOpenTween(tween).GetAwaiter();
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
							<mgr>5__2.DeactivePanelLayerBG(<panelBGCode>5__3);
						}
					}
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<mgr>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<mgr>5__2 = null;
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
		private struct <RequestNetworkAsync>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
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
		private struct <SealedOnWindowCloseTween>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BasePanel <>4__this;

			public bool bSetActive;

			private int <foreverCode>5__2;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0045;
					}
					basePanel.tweenClosing = true;
					if (basePanel.ActiveSelf && !basePanel.WindowBanTween)
					{
						<foreverCode>5__2 = basePanel.m_PanelMgr.BanLayerOptionForever();
						goto IL_0045;
					}
					basePanel.OnCloseTweenEnd();
					goto end_IL_000e;
					IL_0045:
					try
					{
						ETTask awaiter;
						if (num != 0)
						{
							awaiter = basePanel.OnCloseTween().GetAwaiter();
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
						UnityEngine.Debug.LogError($"{basePanel.UIResName} 关闭动画执行报错 {arg}");
					}
					finally
					{
						if (num < 0)
						{
							basePanel.m_PanelMgr.RecoverLayerOptionForever(<foreverCode>5__2);
							if (basePanel.tweenClosing & bSetActive)
							{
								basePanel.OnCloseTweenEnd();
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
		private struct <SealedOnWindowOpenTween>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BasePanel <>4__this;

			private OpenBlockToken <block>5__2;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0038;
					}
					basePanel.tweenClosing = false;
					if (!basePanel.WindowBanTween)
					{
						<block>5__2 = basePanel.BeginOpenBlock();
						goto IL_0038;
					}
					basePanel.OnOpenTweenEnd();
					goto end_IL_000e;
					IL_0038:
					try
					{
						ETTask awaiter;
						if (num != 0)
						{
							awaiter = basePanel.OnOpenTween().GetAwaiter();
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
						UnityEngine.Debug.LogError($"{basePanel.UIResName} 打开动画执行报错 {arg}");
					}
					finally
					{
						if (num < 0)
						{
							basePanel.ReleaseOpenBlock(<block>5__2);
							if (!basePanel.tweenClosing)
							{
								basePanel.OnOpenTweenEnd();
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
		private struct <TransitionCloseTween>d__132 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BasePanel <>4__this;

			public bool tween;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0070;
					}
					basePanel.OnCloseTweenStart();
					if (tween)
					{
						awaiter = basePanel.SealedOnWindowCloseTween(bSetActive: true).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0070;
					}
					basePanel.OnCloseTweenEnd();
					goto end_IL_000e;
					IL_0070:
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
		private struct <TransitionHideTween>d__136 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BasePanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_006c;
					}
					if (basePanel.ActiveSelf)
					{
						awaiter = basePanel.TransitionCloseTween(tween: true).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_006c;
					}
					goto end_IL_000e;
					IL_006c:
					awaiter.GetResult();
					if (basePanel.tweenClosing)
					{
						basePanel.SetActive(value: false);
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
		private struct <TransitionOpenInternal>d__129 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BasePanel <>4__this;

			public ETTask<bool> onOpenTask;

			private bool <block>5__2;

			private int <blockCode>5__3;

			private bool <success>5__4;

			private object <>u__1;

			private ETTask <tweenTask>5__5;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				bool result;
				try
				{
					ETTask<bool> awaiter2;
					ETTask awaiter;
					switch (num)
					{
					default:
						if (basePanel.TransitionOpenRoute == ETransitionOpenRoute.Refresh)
						{
							awaiter2 = basePanel.TransitionRefreshInternal(onOpenTask).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter2;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_008a;
						}
						if (!basePanel.PanelOpenAfterOnOpen)
						{
							<tweenTask>5__5 = basePanel.TransitionOpenTween();
							awaiter2 = onOpenTask.GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (<>1__state = 1);
								<>u__1 = awaiter2;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_0100;
						}
						basePanel.SetVisiblie(isVisible: false);
						<block>5__2 = false;
						<blockCode>5__3 = 0;
						goto case 3;
					case 0:
						awaiter2 = (ETTask<bool>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_008a;
					case 1:
						awaiter2 = (ETTask<bool>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0100;
					case 2:
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0166;
					case 3:
						try
						{
							if (num != 3)
							{
								if (basePanel.m_PanelMgr.IsTransitionOpenBlock(basePanel))
								{
									<blockCode>5__3 = basePanel.m_PanelMgr.BanLayerOptionForever();
									<block>5__2 = true;
								}
								awaiter2 = onOpenTask.GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (<>1__state = 3);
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
							bool result2 = awaiter2.GetResult();
							<success>5__4 = result2;
						}
						finally
						{
							if (num < 0)
							{
								if (<block>5__2)
								{
									basePanel.m_PanelMgr.RecoverLayerOptionForever(<blockCode>5__3);
								}
								basePanel.SetVisiblie(isVisible: true);
							}
						}
						if (!<success>5__4 || !basePanel.ActiveSelf)
						{
							break;
						}
						awaiter = basePanel.TransitionOpenTween().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 4);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_02a2;
					case 4:
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02a2;
						}
						IL_0166:
						awaiter.GetResult();
						result = true;
						goto end_IL_000e;
						IL_02a2:
						awaiter.GetResult();
						break;
						IL_008a:
						result = awaiter2.GetResult();
						goto end_IL_000e;
						IL_0100:
						if (awaiter2.GetResult())
						{
							awaiter = <tweenTask>5__5.GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 2);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0166;
						}
						result = false;
						goto end_IL_000e;
					}
					result = <success>5__4;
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
		private struct <TransitionOpenTween>d__131 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BasePanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						basePanel.OnOpenTweenStart();
						awaiter = basePanel.SealedOnWindowOpenTween().GetAwaiter();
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
		private struct <TransitionRefreshInternal>d__130 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BasePanel <>4__this;

			public ETTask<bool> onOpenTask;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				bool result;
				try
				{
					if (num == 0)
					{
						goto IL_0027;
					}
					ETTask<bool> awaiter;
					if (num != 1)
					{
						if (!basePanel.PanelOpenAfterOnOpen)
						{
							basePanel.OnOpenTweenStart();
							goto IL_0027;
						}
						awaiter = onOpenTask.GetAwaiter();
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
						awaiter = (ETTask<bool>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					if (!awaiter.GetResult())
					{
						result = false;
					}
					else
					{
						if (basePanel.ActiveSelf)
						{
							basePanel.OnOpenTweenStart();
							basePanel.OnOpenTweenEnd();
						}
						result = true;
					}
					goto end_IL_000e;
					IL_0027:
					try
					{
						if (num != 0)
						{
							awaiter = onOpenTask.GetAwaiter();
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
					finally
					{
						if (num < 0 && !basePanel.tweenClosing)
						{
							basePanel.OnOpenTweenEnd();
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
		private struct <TransitionRestore>d__137 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BasePanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0069;
					}
					if (basePanel.tweenClosing)
					{
						awaiter = basePanel.TransitionShowTween().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0069;
					}
					basePanel.TransitionShow();
					goto end_IL_000e;
					IL_0069:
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
		private struct <TransitionShowTween>d__135 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BasePanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_007a;
					}
					if (!basePanel.ActiveSelf || basePanel.tweenClosing)
					{
						basePanel.SetActive(value: true);
						awaiter = basePanel.TransitionOpenTween().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_007a;
					}
					goto end_IL_000e;
					IL_007a:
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
		private struct <UseBaseOpen>d__47 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BasePanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				BasePanel basePanel = <>4__this;
				bool result;
				try
				{
					ETTask<bool> awaiter;
					if (num != 0)
					{
						awaiter = basePanel.Open().GetAwaiter();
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

		[HideInInspector]
		public Canvas OwnerCanvas;

		private readonly List<RectMask2D> _rectMasksDisabledByHide = new List<RectMask2D>();

		private UIPanelSplitData m_PanelSplitData;

		private Dictionary<string, BaseView> m_ExistView = new Dictionary<string, BaseView>();

		private Dictionary<string, RectTransform> m_ViewParent = new Dictionary<string, RectTransform>();

		[HideInInspector]
		public int LastSortingOrder = -1;

		private ETCancellationToken token;

		protected BaseView u_CurrentOpenView;

		public virtual EPanelLayer Layer
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1749))
				{
					return WrappersManagerImpl.GetPatch(1749).__Gen_Wrap_319(this);
				}
				return EPanelLayer.Panel;
			}
		}

		public virtual EPanelOption PanelOption
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1750))
				{
					return WrappersManagerImpl.GetPatch(1750).__Gen_Wrap_320(this);
				}
				return EPanelOption.None;
			}
		}

		public virtual EPanelStackOption StackOption
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1751))
				{
					return WrappersManagerImpl.GetPatch(1751).__Gen_Wrap_321(this);
				}
				return EPanelStackOption.Visible;
			}
		}

		public virtual int Priority
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1752))
				{
					return WrappersManagerImpl.GetPatch(1752).__Gen_Wrap_88(this);
				}
				return 0;
			}
		}

		public virtual bool PanelForeverCache
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1895))
				{
					return WrappersManagerImpl.GetPatch(1895).__Gen_Wrap_21(this);
				}
				return PanelOption.HasFlag(EPanelOption.ForeverCache);
			}
		}

		public virtual bool PanelTimeCache
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1896))
				{
					return WrappersManagerImpl.GetPatch(1896).__Gen_Wrap_21(this);
				}
				return PanelOption.HasFlag(EPanelOption.TimeCache);
			}
		}

		public virtual bool PanelDisClose
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2029))
				{
					return WrappersManagerImpl.GetPatch(2029).__Gen_Wrap_21(this);
				}
				return PanelOption.HasFlag(EPanelOption.DisClose);
			}
		}

		public virtual bool PanelIgnoreBack
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1861))
				{
					return WrappersManagerImpl.GetPatch(1861).__Gen_Wrap_21(this);
				}
				return PanelOption.HasFlag(EPanelOption.IgnoreBack);
			}
		}

		public virtual bool PanelNotFull
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1849))
				{
					return WrappersManagerImpl.GetPatch(1849).__Gen_Wrap_21(this);
				}
				return PanelOption.HasFlag(EPanelOption.PanelNotFull);
			}
		}

		public virtual bool PanelOpenAfterOnOpen
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1986))
				{
					return WrappersManagerImpl.GetPatch(1986).__Gen_Wrap_21(this);
				}
				return PanelOption.HasFlag(EPanelOption.OpenAfterOnOpen);
			}
		}

		protected virtual float CachePanelTime
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1903))
				{
					return WrappersManagerImpl.GetPatch(1903).__Gen_Wrap_15(this);
				}
				return 10f;
			}
		}

		public bool IsCachePanel
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2031))
				{
					return WrappersManagerImpl.GetPatch(2031).__Gen_Wrap_21(this);
				}
				return token != null;
			}
		}

		public virtual bool PanelUseNewTransition
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1869))
				{
					return WrappersManagerImpl.GetPatch(1869).__Gen_Wrap_21(this);
				}
				return false;
			}
		}

		public virtual EPanelCoverType PanelCoverType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1879))
				{
					return WrappersManagerImpl.GetPatch(1879).__Gen_Wrap_346(this);
				}
				return EPanelCoverType.Full;
			}
		}

		internal bool TransitionEnabled
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1868))
				{
					return WrappersManagerImpl.GetPatch(1868).__Gen_Wrap_21(this);
				}
				if (PanelUseNewTransition)
				{
					return PanelTransitionHelper.IsTransitionLayer(Layer);
				}
				return false;
			}
		}

		internal ETransitionOpenRoute TransitionOpenRoute { get; set; }

		internal bool UseTransitionOpen
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1966))
				{
					return WrappersManagerImpl.GetPatch(1966).__Gen_Wrap_21(this);
				}
				if (TransitionEnabled)
				{
					return TransitionOpenRoute != ETransitionOpenRoute.None;
				}
				return false;
			}
		}

		internal bool TransitionOpening
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1881))
				{
					return WrappersManagerImpl.GetPatch(1881).__Gen_Wrap_21(this);
				}
				if (TransitionEnabled)
				{
					return TransitionOpenRoute == ETransitionOpenRoute.Open;
				}
				return false;
			}
		}

		internal bool TransitionHidePose
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1880))
				{
					return WrappersManagerImpl.GetPatch(1880).__Gen_Wrap_21(this);
				}
				return tweenClosing;
			}
		}

		public string CurrentOpenViewName
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2032))
				{
					return WrappersManagerImpl.GetPatch(2032).__Gen_Wrap_229(this);
				}
				return u_CurrentOpenView?.UIResName ?? "";
			}
		}

		public virtual void SetVisiblie(bool isVisible)
		{
			if (WrappersManagerImpl.IsPatched(1753))
			{
				WrappersManagerImpl.GetPatch(1753).__Gen_Wrap_22(this, isVisible);
			}
			else if ((bool)OwnerCanvas)
			{
				OwnerCanvas.enabled = isVisible;
				SetRectMasksEnabled(isVisible);
			}
		}

		private void SetRectMasksEnabled(bool isVisible)
		{
			if (WrappersManagerImpl.IsPatched(1754))
			{
				WrappersManagerImpl.GetPatch(1754).__Gen_Wrap_22(this, isVisible);
				return;
			}
			if (isVisible)
			{
				foreach (RectMask2D item in _rectMasksDisabledByHide)
				{
					if ((bool)item)
					{
						item.enabled = true;
					}
				}
				_rectMasksDisabledByHide.Clear();
				return;
			}
			List<RectMask2D> list = CollectionPool<List<RectMask2D>, RectMask2D>.Get();
			OwnerCanvas.GetComponentsInChildren(includeInactive: true, list);
			foreach (RectMask2D item2 in list)
			{
				if (item2.enabled)
				{
					item2.enabled = false;
					_rectMasksDisabledByHide.Add(item2);
				}
			}
			CollectionPool<List<RectMask2D>, RectMask2D>.Release(list);
		}

		public virtual void SetVisibleAndActive(bool isOn)
		{
			if (WrappersManagerImpl.IsPatched(1755))
			{
				WrappersManagerImpl.GetPatch(1755).__Gen_Wrap_22(this, isOn);
				return;
			}
			SetVisiblie(isOn);
			SetActive(isOn);
		}

		protected sealed override void SealedInitialize()
		{
			if (WrappersManagerImpl.IsPatched(1756))
			{
				WrappersManagerImpl.GetPatch(1756).__Gen_Wrap_11(this);
			}
			else
			{
				InitPanelViewData();
			}
		}

		protected sealed override void SealedStart()
		{
			if (WrappersManagerImpl.IsPatched(1815))
			{
				WrappersManagerImpl.GetPatch(1815).__Gen_Wrap_11(this);
			}
		}

		protected sealed override void SealedOnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(1816))
			{
				WrappersManagerImpl.GetPatch(1816).__Gen_Wrap_11(this);
			}
			else
			{
				StopCountDownDestroyPanel();
			}
		}

		[AsyncStateMachine(typeof(<SealedOnWindowOpenTween>d__16))]
		protected sealed override ETTask SealedOnWindowOpenTween()
		{
			if (WrappersManagerImpl.IsPatched(1818))
			{
				return WrappersManagerImpl.GetPatch(1818).__Gen_Wrap_265(this);
			}
			<SealedOnWindowOpenTween>d__16 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<SealedOnWindowCloseTween>d__17))]
		protected sealed override ETTask SealedOnWindowCloseTween(bool bSetActive)
		{
			if (WrappersManagerImpl.IsPatched(1834))
			{
				return WrappersManagerImpl.GetPatch(1834).__Gen_Wrap_330(this, bSetActive);
			}
			<SealedOnWindowCloseTween>d__17 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.bSetActive = bSetActive;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__18))]
		protected override ETTask OnOpenTween()
		{
			if (WrappersManagerImpl.IsPatched(1837))
			{
				return WrappersManagerImpl.GetPatch(1837).__Gen_Wrap_265(this);
			}
			<OnOpenTween>d__18 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__19))]
		protected override ETTask OnCloseTween()
		{
			if (WrappersManagerImpl.IsPatched(1840))
			{
				return WrappersManagerImpl.GetPatch(1840).__Gen_Wrap_265(this);
			}
			<OnCloseTween>d__19 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		protected override void OnOpenTweenStart()
		{
			if (WrappersManagerImpl.IsPatched(1843))
			{
				WrappersManagerImpl.GetPatch(1843).__Gen_Wrap_11(this);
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
			if (WrappersManagerImpl.IsPatched(1844))
			{
				WrappersManagerImpl.GetPatch(1844).__Gen_Wrap_11(this);
			}
			else
			{
				YIUIEventInterface.Instance.OnUIOpenTweenAfter(this);
			}
		}

		protected override void OnCloseTweenStart()
		{
			if (WrappersManagerImpl.IsPatched(1845))
			{
				WrappersManagerImpl.GetPatch(1845).__Gen_Wrap_11(this);
			}
			else
			{
				YIUIEventInterface.Instance.OnUICloseTweenStart(this);
			}
		}

		protected override void OnCloseTweenEnd()
		{
			if (WrappersManagerImpl.IsPatched(1846))
			{
				WrappersManagerImpl.GetPatch(1846).__Gen_Wrap_11(this);
				return;
			}
			if (OwnerGameObject != null)
			{
				OwnerGameObject.SetActive(value: false);
			}
			YIUIEventInterface.Instance.OnUICloseTweenAfter(this);
		}

		[AsyncStateMachine(typeof(<PanelInternalTweenHide>d__24))]
		internal ETTask PanelInternalTweenHide(bool tween = true, bool bSetActive = true)
		{
			if (WrappersManagerImpl.IsPatched(1847))
			{
				return WrappersManagerImpl.GetPatch(1847).__Gen_Wrap_329(this, tween, bSetActive);
			}
			<PanelInternalTweenHide>d__24 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.tween = tween;
			stateMachine.bSetActive = bSetActive;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public void Close(bool tween = true, bool ignoreElse = false, EWindowCloseOption closeOption = EWindowCloseOption.None)
		{
			if (WrappersManagerImpl.IsPatched(1854))
			{
				WrappersManagerImpl.GetPatch(1854).__Gen_Wrap_332(this, tween, ignoreElse, closeOption);
			}
			else
			{
				CloseAsync(tween, ignoreElse, closeOption).Coroutine();
			}
		}

		[AsyncStateMachine(typeof(<CloseAsync>d__26))]
		public ETTask CloseAsync(bool tween = true, bool ignoreElse = false, EWindowCloseOption closeOption = EWindowCloseOption.None)
		{
			if (WrappersManagerImpl.IsPatched(1855))
			{
				return WrappersManagerImpl.GetPatch(1855).__Gen_Wrap_352(this, tween, ignoreElse, closeOption);
			}
			<CloseAsync>d__26 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.tween = tween;
			stateMachine.ignoreElse = ignoreElse;
			stateMachine.closeOption = closeOption;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		protected void Home<T>(bool tween = true) where T : BasePanel
		{
			m_PanelMgr.HomePanel<T>(tween).Coroutine();
		}

		protected void Home(string homeName, bool tween = true)
		{
			if (WrappersManagerImpl.IsPatched(1927))
			{
				WrappersManagerImpl.GetPatch(1927).__Gen_Wrap_24(this, homeName, tween);
			}
			else
			{
				m_PanelMgr.HomePanel(homeName, tween).Coroutine();
			}
		}

		public void CloseView<T>(bool tween = true) where T : BaseView
		{
			CloseViewAsync<T>(tween).Coroutine();
		}

		public void CloseView(string resName, bool tween = true)
		{
			if (WrappersManagerImpl.IsPatched(2010))
			{
				WrappersManagerImpl.GetPatch(2010).__Gen_Wrap_24(this, resName, tween);
			}
			else
			{
				CloseViewAsync(resName, tween).Coroutine();
			}
		}

		public async ETTask<bool> CloseViewAsync<TView>(bool tween = true) where TView : BaseView
		{
			var (flag, view) = ExistView<TView>();
			if (!flag)
			{
				return false;
			}
			return await CloseViewAsync(view, tween);
		}

		[AsyncStateMachine(typeof(<CloseViewAsync>d__32))]
		[IDTag(1)]
		public ETTask<bool> CloseViewAsync(string resName, bool tween = true)
		{
			if (WrappersManagerImpl.IsPatched(2011))
			{
				return WrappersManagerImpl.GetPatch(2011).__Gen_Wrap_361(this, resName, tween);
			}
			<CloseViewAsync>d__32 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>4__this = this;
			stateMachine.resName = resName;
			stateMachine.tween = tween;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<CloseViewAsync>d__33))]
		[IDTag(0)]
		private ETTask<bool> CloseViewAsync(BaseView view, bool tween)
		{
			if (WrappersManagerImpl.IsPatched(2014))
			{
				return WrappersManagerImpl.GetPatch(2014).__Gen_Wrap_361(this, view, tween);
			}
			<CloseViewAsync>d__33 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.view = view;
			stateMachine.tween = tween;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public virtual void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			if (WrappersManagerImpl.IsPatched(2018))
			{
				WrappersManagerImpl.GetPatch(2018).__Gen_Wrap_0(this, lstRes, paramVo);
			}
		}

		public virtual void OnResLoading(float progress)
		{
			if (WrappersManagerImpl.IsPatched(2019))
			{
				WrappersManagerImpl.GetPatch(2019).__Gen_Wrap_16(this, progress);
			}
		}

		[AsyncStateMachine(typeof(<RequestNetworkAsync>d__36))]
		public virtual ETTask RequestNetworkAsync()
		{
			if (WrappersManagerImpl.IsPatched(1952))
			{
				return WrappersManagerImpl.GetPatch(1952).__Gen_Wrap_265(this);
			}
			<RequestNetworkAsync>d__36 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<Open>d__37))]
		public ETTask<bool> Open()
		{
			if (WrappersManagerImpl.IsPatched(1978))
			{
				return WrappersManagerImpl.GetPatch(1978).__Gen_Wrap_331(this);
			}
			<Open>d__37 stateMachine = default;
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
			SetVisibleAndActive(isOn: true);
			return await OpenInternal(iYIUIOpen.OnOpen(p1));
		}

		public async ETTask<bool> Open<P1, P2>(P1 p1, P2 p2)
		{
			if (!(this is IYIUIOpen<P1, P2> iYIUIOpen))
			{
				return await UseBaseOpen();
			}
			SetVisibleAndActive(isOn: true);
			return await OpenInternal(iYIUIOpen.OnOpen(p1, p2));
		}

		public async ETTask<bool> Open<P1, P2, P3>(P1 p1, P2 p2, P3 p3)
		{
			if (!(this is IYIUIOpen<P1, P2, P3> iYIUIOpen))
			{
				return await UseBaseOpen();
			}
			SetVisibleAndActive(isOn: true);
			return await OpenInternal(iYIUIOpen.OnOpen(p1, p2, p3));
		}

		public async ETTask<bool> Open<P1, P2, P3, P4>(P1 p1, P2 p2, P3 p3, P4 p4)
		{
			if (!(this is IYIUIOpen<P1, P2, P3, P4> iYIUIOpen))
			{
				return await UseBaseOpen();
			}
			SetVisibleAndActive(isOn: true);
			return await OpenInternal(iYIUIOpen.OnOpen(p1, p2, p3, p4));
		}

		public async ETTask<bool> Open<P1, P2, P3, P4, P5>(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5)
		{
			if (!(this is IYIUIOpen<P1, P2, P3, P4, P5> iYIUIOpen))
			{
				return await UseBaseOpen();
			}
			SetVisibleAndActive(isOn: true);
			return await OpenInternal(iYIUIOpen.OnOpen(p1, p2, p3, p4, p5));
		}

		[AsyncStateMachine(typeof(<OpenInternal>d__43))]
		private ETTask<bool> OpenInternal(ETTask<bool> onOpenTask)
		{
			if (WrappersManagerImpl.IsPatched(1980))
			{
				return WrappersManagerImpl.GetPatch(1980).__Gen_Wrap_358(this, onOpenTask);
			}
			<OpenInternal>d__43 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>4__this = this;
			stateMachine.onOpenTask = onOpenTask;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<OpenTweenWithOnOpen>d__44))]
		private ETTask<bool> OpenTweenWithOnOpen(ETTask<bool> onOpenTask)
		{
			if (WrappersManagerImpl.IsPatched(1993))
			{
				return WrappersManagerImpl.GetPatch(1993).__Gen_Wrap_358(this, onOpenTask);
			}
			<OpenTweenWithOnOpen>d__44 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>4__this = this;
			stateMachine.onOpenTask = onOpenTask;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<OpenTweenAfterOnOpen>d__45))]
		private ETTask<bool> OpenTweenAfterOnOpen(ETTask<bool> onOpenTask)
		{
			if (WrappersManagerImpl.IsPatched(1990))
			{
				return WrappersManagerImpl.GetPatch(1990).__Gen_Wrap_358(this, onOpenTask);
			}
			<OpenTweenAfterOnOpen>d__45 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>4__this = this;
			stateMachine.onOpenTask = onOpenTask;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<PanelInternalTweenShow>d__46))]
		internal ETTask PanelInternalTweenShow(bool tween = true)
		{
			if (WrappersManagerImpl.IsPatched(1921))
			{
				return WrappersManagerImpl.GetPatch(1921).__Gen_Wrap_330(this, tween);
			}
			<PanelInternalTweenShow>d__46 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.tween = tween;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<UseBaseOpen>d__47))]
		private ETTask<bool> UseBaseOpen()
		{
			if (WrappersManagerImpl.IsPatched(2020))
			{
				return WrappersManagerImpl.GetPatch(2020).__Gen_Wrap_331(this);
			}
			<UseBaseOpen>d__47 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private void AddExistView(string viewName, BaseView view)
		{
			if (WrappersManagerImpl.IsPatched(1760))
			{
				WrappersManagerImpl.GetPatch(1760).__Gen_Wrap_0(this, viewName, view);
				return;
			}
			m_ExistView.Add(viewName, view);
			if (m_LastBaseOrder >= 0)
			{
				view.ApplySortingOrderToChildren(m_LastBaseOrder);
			}
		}

		private void InitPanelViewData()
		{
			if (WrappersManagerImpl.IsPatched(1757))
			{
				WrappersManagerImpl.GetPatch(1757).__Gen_Wrap_11(this);
				return;
			}
			m_ExistView.Clear();
			m_ViewParent.Clear();
			m_PanelSplitData = CDETable.PanelSplitData;
			CreateCommonView();
			AddViewParent(m_PanelSplitData.AllCommonView);
			AddViewParent(m_PanelSplitData.AllCreateView);
			AddViewParent(m_PanelSplitData.AllPopupView);
			OpenDefaultView();
			AddAboutCanvas();
		}

		private void OpenDefaultView()
		{
			if (WrappersManagerImpl.IsPatched(1762))
			{
				WrappersManagerImpl.GetPatch(1762).__Gen_Wrap_11(this);
				return;
			}
			RectTransform defaultOpenView = m_PanelSplitData.DefaultOpenView;
			if (!(defaultOpenView == null))
			{
				string viewName = defaultOpenView.name.Replace("Parent", "");
				OpenViewAsync(viewName).Coroutine();
			}
		}

		private void AddViewParent(List<RectTransform> listParent)
		{
			if (WrappersManagerImpl.IsPatched(1761))
			{
				WrappersManagerImpl.GetPatch(1761).__Gen_Wrap_12(this, listParent);
				return;
			}
			foreach (RectTransform item in listParent)
			{
				string key = item.name.Replace("Parent", "");
				m_ViewParent.Add(key, item);
			}
		}

		private void CreateCommonView()
		{
			if (WrappersManagerImpl.IsPatched(1758))
			{
				WrappersManagerImpl.GetPatch(1758).__Gen_Wrap_11(this);
				return;
			}
			foreach (RectTransform item in m_PanelSplitData.AllCommonView)
			{
				string text = item.name.Replace("Parent", "");
				Transform transform = item.FindChildByName(text);
				if (transform == null)
				{
					UnityEngine.Debug.LogError(text + " 当前通用View 不存在于父级下 所以无法自动创建 将会动态创建");
					continue;
				}
				UIBase uIBase = YIUIFactory.CreateCommon<UIBase>(UIPkgName, text, transform.gameObject);
				if (uIBase != null)
				{
					transform.gameObject.SetActive(value: false);
					if (uIBase is BaseView view)
					{
						AddExistView(text, view);
					}
					else
					{
						UnityEngine.Debug.LogError(text + " 不应该存在的错误 当前创建的View 不是BaseView");
					}
				}
			}
		}

		private RectTransform GetViewParent(string viewName)
		{
			if (WrappersManagerImpl.IsPatched(1767))
			{
				return WrappersManagerImpl.GetPatch(1767).__Gen_Wrap_322(this, viewName);
			}
			m_ViewParent.TryGetValue(viewName, out var value);
			return value;
		}

		protected async ETTask<T> GetView<T>() where T : BaseView
		{
			string viewName = typeof(T).Name;
			RectTransform parent = GetViewParent(viewName);
			if (parent == null)
			{
				UnityEngine.Debug.LogError("不存在这个View  请检查 " + viewName);
				return null;
			}
			using (await Singleton<AsyncLockMgr>.Inst.Wait(viewName.GetHashCode()))
			{
				if (m_ExistView.ContainsKey(viewName))
				{
					return (T)m_ExistView[viewName];
				}
				T val = await YIUIFactory.InstantiateAsync<T>(parent);
				val.SetActive(value: false);
				AddExistView(viewName, val);
				return val;
			}
		}

		public (bool, BaseView) ExistView<T>() where T : BaseView
		{
			UIBindVo? bindVoByType = UIBindHelper.GetBindVoByType<T>();
			if (!bindVoByType.HasValue)
			{
				return (false, null);
			}
			string resName = bindVoByType.Value.ResName;
			if (GetViewParent(resName) == null)
			{
				UnityEngine.Debug.LogError("不存在这个View  请检查 " + resName);
				return (false, null);
			}
			if (m_ExistView.TryGetValue(resName, out var value))
			{
				return (true, value);
			}
			return (false, null);
		}

		public (bool, BaseView) ExistView(string viewName)
		{
			if (WrappersManagerImpl.IsPatched(2013))
			{
				return WrappersManagerImpl.GetPatch(2013).__Gen_Wrap_360(this, viewName);
			}
			if (GetViewParent(viewName) == null)
			{
				UnityEngine.Debug.LogError("不存在这个View  请检查 " + viewName);
				return (false, null);
			}
			if (m_ExistView.TryGetValue(viewName, out var value))
			{
				return (true, value);
			}
			return (false, null);
		}

		[AsyncStateMachine(typeof(<OpenViewBefore>d__60))]
		private ETTask OpenViewBefore(BaseView view)
		{
			if (WrappersManagerImpl.IsPatched(1776))
			{
				return WrappersManagerImpl.GetPatch(1776).__Gen_Wrap_275(this, view);
			}
			<OpenViewBefore>d__60 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.view = view;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<OpenViewAfter>d__61))]
		private ETTask OpenViewAfter(BaseView view, bool success)
		{
			if (WrappersManagerImpl.IsPatched(1807))
			{
				return WrappersManagerImpl.GetPatch(1807).__Gen_Wrap_333(this, view, success);
			}
			<OpenViewAfter>d__61 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.view = view;
			stateMachine.success = success;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<CloseLastView>d__62))]
		private ETTask CloseLastView(BaseView view)
		{
			if (WrappersManagerImpl.IsPatched(1780))
			{
				return WrappersManagerImpl.GetPatch(1780).__Gen_Wrap_275(this, view);
			}
			<CloseLastView>d__62 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.view = view;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private void AddAboutCanvas()
		{
			if (WrappersManagerImpl.IsPatched(1813))
			{
				WrappersManagerImpl.GetPatch(1813).__Gen_Wrap_11(this);
				return;
			}
			OwnerCanvas = OwnerGameObject.GetComponent<Canvas>();
			if (!OwnerCanvas)
			{
				OwnerCanvas = OwnerGameObject.AddComponent<Canvas>();
				OwnerCanvas.renderMode = RenderMode.ScreenSpaceCamera;
				if (!OwnerGameObject.GetComponent<GraphicRaycaster>())
				{
					GraphicRaycaster graphicRaycaster = OwnerGameObject.AddComponent<GraphicRaycaster>();
					graphicRaycaster.ignoreReversedGraphics = true;
					graphicRaycaster.blockingObjects = GraphicRaycaster.BlockingObjects.None;
					graphicRaycaster.blockingMask = LayerMask.GetMask("UI");
				}
			}
			OwnerCanvas.vertexColorAlwaysGammaSpace = true;
			OwnerCanvas.worldCamera = Singleton<PanelMgr>.Inst.UICamera;
			CanvasScaler canvasScaler = OwnerGameObject.GetComponent<CanvasScaler>();
			if (!canvasScaler)
			{
				canvasScaler = OwnerGameObject.AddComponent<CanvasScaler>();
				canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
				canvasScaler.referenceResolution = new Vector2(1920f, 1080f);
				canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
			}
			PanelMgr.ApplyCanvasMatch(canvasScaler);
			OwnerGameObject.GetOrAddComponent<CanvasSafeAreaAdapter>();
		}

		protected internal async ETTask<T> OpenViewAsync<T>() where T : BaseView, new()
		{
			T view = await GetView<T>();
			if (view == null)
			{
				return null;
			}
			bool success = false;
			await OpenViewBefore(view);
			try
			{
				success = await view.Open();
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("ResName=" + view.UIResName + ", err=" + ex.Message + ex.StackTrace);
			}
			await OpenViewAfter(view, success);
			return view;
		}

		protected internal async ETTask<T> OpenViewAsync<T, P1>(P1 p1) where T : BaseView, IYIUIOpen<P1>, new()
		{
			T view = await GetView<T>();
			if (view == null)
			{
				return null;
			}
			bool success = false;
			await OpenViewBefore(view);
			try
			{
				success = await view.Open(p1);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("ResName=" + view.UIResName + ", err=" + ex.Message + ex.StackTrace);
			}
			await OpenViewAfter(view, success);
			return view;
		}

		protected internal async ETTask<T> OpenViewAsync<T, P1, P2>(P1 p1, P2 p2) where T : BaseView, IYIUIOpen<P1, P2>, new()
		{
			T view = await GetView<T>();
			if (view == null)
			{
				return null;
			}
			bool success = false;
			await OpenViewBefore(view);
			try
			{
				success = await view.Open(p1, p2);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("ResName=" + view.UIResName + ", err=" + ex.Message + ex.StackTrace);
			}
			await OpenViewAfter(view, success);
			return view;
		}

		protected internal async ETTask<T> OpenViewAsync<T, P1, P2, P3>(P1 p1, P2 p2, P3 p3) where T : BaseView, IYIUIOpen<P1, P2, P3>, new()
		{
			T view = await GetView<T>();
			if (view == null)
			{
				return null;
			}
			bool success = false;
			await OpenViewBefore(view);
			try
			{
				success = await view.Open(p1, p2, p3);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("ResName=" + view.UIResName + ", err=" + ex.Message + ex.StackTrace);
			}
			await OpenViewAfter(view, success);
			return view;
		}

		protected internal async ETTask<T> OpenViewAsync<T, P1, P2, P3, P4>(P1 p1, P2 p2, P3 p3, P4 p4) where T : BaseView, IYIUIOpen<P1, P2, P3, P4>, new()
		{
			T view = await GetView<T>();
			if (view == null)
			{
				return null;
			}
			bool success = false;
			await OpenViewBefore(view);
			try
			{
				success = await view.Open(p1, p2, p3, p4);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("ResName=" + view.UIResName + ", err=" + ex.Message + ex.StackTrace);
			}
			await OpenViewAfter(view, success);
			return view;
		}

		protected internal async ETTask<T> OpenViewAsync<T, P1, P2, P3, P4, P5>(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5) where T : BaseView, IYIUIOpen<P1, P2, P3, P4, P5>, new()
		{
			T view = await GetView<T>();
			if (view == null)
			{
				return null;
			}
			bool success = false;
			await OpenViewBefore(view);
			try
			{
				success = await view.Open(p1, p2, p3, p4, p5);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("ResName=" + view.UIResName + ", err=" + ex.Message + ex.StackTrace);
			}
			await OpenViewAfter(view, success);
			return view;
		}

		[AsyncStateMachine(typeof(<GetView>d__70))]
		[IDTag(0)]
		private ETTask<BaseView> GetView(string viewName)
		{
			if (WrappersManagerImpl.IsPatched(1765))
			{
				return WrappersManagerImpl.GetPatch(1765).__Gen_Wrap_326(this, viewName);
			}
			<GetView>d__70 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<BaseView>.Create();
			stateMachine.<>4__this = this;
			stateMachine.viewName = viewName;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<OpenViewAsync>d__71))]
		[IDTag(0)]
		protected ETTask<BaseView> OpenViewAsync(string viewName)
		{
			if (WrappersManagerImpl.IsPatched(1763))
			{
				return WrappersManagerImpl.GetPatch(1763).__Gen_Wrap_326(this, viewName);
			}
			<OpenViewAsync>d__71 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<BaseView>.Create();
			stateMachine.<>4__this = this;
			stateMachine.viewName = viewName;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		protected async ETTask<BaseView> OpenViewAsync<P1>(string viewName, P1 p1)
		{
			BaseView view = await GetView(viewName);
			if (view == null)
			{
				return null;
			}
			bool success = false;
			await OpenViewBefore(view);
			try
			{
				success = await view.Open(p1);
			}
			catch (Exception ex)
			{
				Log.LogError("ResName=" + view.UIResName + ", err=" + ex.Message + ex.StackTrace);
			}
			await OpenViewAfter(view, success);
			return view;
		}

		protected async ETTask<BaseView> OpenViewAsync<P1, P2>(string viewName, P1 p1, P2 p2)
		{
			BaseView view = await GetView(viewName);
			if (view == null)
			{
				return null;
			}
			bool success = false;
			await OpenViewBefore(view);
			try
			{
				success = await view.Open(p1, p2);
			}
			catch (Exception ex)
			{
				Log.LogError("ResName=" + view.UIResName + ", err=" + ex.Message + ex.StackTrace);
			}
			await OpenViewAfter(view, success);
			return view;
		}

		protected async ETTask<BaseView> OpenViewAsync<P1, P2, P3>(string viewName, P1 p1, P2 p2, P3 p3)
		{
			BaseView view = await GetView(viewName);
			if (view == null)
			{
				return null;
			}
			bool success = false;
			await OpenViewBefore(view);
			try
			{
				success = await view.Open(p1, p2, p3);
			}
			catch (Exception ex)
			{
				Log.LogError("ResName=" + view.UIResName + ", err=" + ex.Message + ex.StackTrace);
			}
			await OpenViewAfter(view, success);
			return view;
		}

		protected async ETTask<BaseView> OpenViewAsync<P1, P2, P3, P4>(string viewName, P1 p1, P2 p2, P3 p3, P4 p4)
		{
			BaseView view = await GetView(viewName);
			if (view == null)
			{
				return null;
			}
			bool success = false;
			await OpenViewBefore(view);
			try
			{
				success = await view.Open(p1, p2, p3, p4);
			}
			catch (Exception ex)
			{
				Log.LogError("ResName=" + view.UIResName + ", err=" + ex.Message + ex.StackTrace);
			}
			await OpenViewAfter(view, success);
			return view;
		}

		protected async ETTask<BaseView> OpenViewAsync<P1, P2, P3, P4, P5>(string viewName, P1 p1, P2 p2, P3 p3, P4 p4, P5 p5)
		{
			BaseView view = await GetView(viewName);
			if (view == null)
			{
				return null;
			}
			bool success = false;
			await OpenViewBefore(view);
			try
			{
				success = await view.Open(p1, p2, p3, p4, p5);
			}
			catch (Exception ex)
			{
				Log.LogError("ResName=" + view.UIResName + ", err=" + ex.Message + ex.StackTrace);
			}
			await OpenViewAfter(view, success);
			return view;
		}

		protected void OpenView<T>() where T : BaseView, new()
		{
			OpenViewAsync<T>().Coroutine();
		}

		protected void OpenView<T, P1>(P1 p1) where T : BaseView, IYIUIOpen<P1>, new()
		{
			OpenViewAsync<T, P1>(p1).Coroutine();
		}

		protected void OpenView<T, P1, P2>(P1 p1, P2 p2) where T : BaseView, IYIUIOpen<P1, P2>, new()
		{
			OpenViewAsync<T, P1, P2>(p1, p2).Coroutine();
		}

		protected void OpenView<T, P1, P2, P3>(P1 p1, P2 p2, P3 p3) where T : BaseView, IYIUIOpen<P1, P2, P3>, new()
		{
			OpenViewAsync<T, P1, P2, P3>(p1, p2, p3).Coroutine();
		}

		protected void OpenView<T, P1, P2, P3, P4>(P1 p1, P2 p2, P3 p3, P4 p4) where T : BaseView, IYIUIOpen<P1, P2, P3, P4>, new()
		{
			OpenViewAsync<T, P1, P2, P3, P4>(p1, p2, p3, p4).Coroutine();
		}

		protected void OpenView<T, P1, P2, P3, P4, P5>(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5) where T : BaseView, IYIUIOpen<P1, P2, P3, P4, P5>, new()
		{
			OpenViewAsync<T, P1, P2, P3, P4, P5>(p1, p2, p3, p4, p5).Coroutine();
		}

		[AsyncStateMachine(typeof(<GetView>d__83))]
		[IDTag(1)]
		private ETTask<BaseView> GetView(Type viewType)
		{
			if (WrappersManagerImpl.IsPatched(2023))
			{
				return WrappersManagerImpl.GetPatch(2023).__Gen_Wrap_326(this, viewType);
			}
			<GetView>d__83 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<BaseView>.Create();
			stateMachine.<>4__this = this;
			stateMachine.viewType = viewType;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<OpenViewAsync>d__84))]
		[IDTag(1)]
		protected ETTask<BaseView> OpenViewAsync(Type viewType)
		{
			if (WrappersManagerImpl.IsPatched(2026))
			{
				return WrappersManagerImpl.GetPatch(2026).__Gen_Wrap_326(this, viewType);
			}
			<OpenViewAsync>d__84 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<BaseView>.Create();
			stateMachine.<>4__this = this;
			stateMachine.viewType = viewType;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		protected async ETTask<BaseView> OpenViewAsync<P1>(Type viewType, P1 p1)
		{
			BaseView view = await GetView(viewType);
			if (view == null)
			{
				return null;
			}
			bool success = false;
			await OpenViewBefore(view);
			try
			{
				success = await view.Open(p1);
			}
			catch (Exception ex)
			{
				Log.LogError("ResName=" + view.UIResName + ", err=" + ex.Message + ex.StackTrace);
			}
			await OpenViewAfter(view, success);
			return view;
		}

		protected async ETTask<BaseView> OpenViewAsync<P1, P2>(Type viewType, P1 p1, P2 p2)
		{
			BaseView view = await GetView(viewType);
			if (view == null)
			{
				return null;
			}
			bool success = false;
			await OpenViewBefore(view);
			try
			{
				success = await view.Open(p1, p2);
			}
			catch (Exception ex)
			{
				Log.LogError("ResName=" + view.UIResName + ", err=" + ex.Message + ex.StackTrace);
			}
			await OpenViewAfter(view, success);
			return view;
		}

		protected async ETTask<BaseView> OpenViewAsync<P1, P2, P3>(Type viewType, P1 p1, P2 p2, P3 p3)
		{
			BaseView view = await GetView(viewType);
			if (view == null)
			{
				return null;
			}
			bool success = false;
			await OpenViewBefore(view);
			try
			{
				success = await view.Open(p1, p2, p3);
			}
			catch (Exception ex)
			{
				Log.LogError("ResName=" + view.UIResName + ", err=" + ex.Message + ex.StackTrace);
			}
			await OpenViewAfter(view, success);
			return view;
		}

		protected async ETTask<BaseView> OpenViewAsync<P1, P2, P3, P4>(Type viewType, P1 p1, P2 p2, P3 p3, P4 p4)
		{
			BaseView view = await GetView(viewType);
			if (view == null)
			{
				return null;
			}
			bool success = false;
			await OpenViewBefore(view);
			try
			{
				success = await view.Open(p1, p2, p3, p4);
			}
			catch (Exception ex)
			{
				Log.LogError("ResName=" + view.UIResName + ", err=" + ex.Message + ex.StackTrace);
			}
			await OpenViewAfter(view, success);
			return view;
		}

		protected async ETTask<BaseView> OpenViewAsync<P1, P2, P3, P4, P5>(Type viewType, P1 p1, P2 p2, P3 p3, P4 p4, P5 p5)
		{
			BaseView view = await GetView(viewType);
			if (view == null)
			{
				return null;
			}
			bool success = false;
			await OpenViewBefore(view);
			try
			{
				success = await view.Open(p1, p2, p3, p4, p5);
			}
			catch (Exception ex)
			{
				Log.LogError("ResName=" + view.UIResName + ", err=" + ex.Message + ex.StackTrace);
			}
			await OpenViewAfter(view, success);
			return view;
		}

		internal void ApplySortingOrder(int baseOrder)
		{
			if (WrappersManagerImpl.IsPatched(1899))
			{
				WrappersManagerImpl.GetPatch(1899).__Gen_Wrap_18(this, baseOrder);
				return;
			}
			if (OwnerCanvas != null)
			{
				OwnerCanvas.sortingOrder = baseOrder;
			}
			ApplySortingOrderToChildren(baseOrder);
			foreach (BaseView value in m_ExistView.Values)
			{
				if (value != null && !(value.OwnerGameObject == null))
				{
					value.ApplySortingOrderToChildren(baseOrder);
				}
			}
		}

		public void RefreshRendererSortingOrder()
		{
			if (WrappersManagerImpl.IsPatched(2030))
			{
				WrappersManagerImpl.GetPatch(2030).__Gen_Wrap_11(this);
			}
			else
			{
				ApplySortingOrder((OwnerCanvas != null) ? OwnerCanvas.sortingOrder : 0);
			}
		}

		internal void CacheTimeCountDownDestroyPanel()
		{
			if (WrappersManagerImpl.IsPatched(1900))
			{
				WrappersManagerImpl.GetPatch(1900).__Gen_Wrap_11(this);
				return;
			}
			StopCountDownDestroyPanel();
			token = new ETCancellationToken();
			DoCountDownDestroyPanel(token).Coroutine();
		}

		internal void StopCountDownDestroyPanel()
		{
			if (WrappersManagerImpl.IsPatched(1817))
			{
				WrappersManagerImpl.GetPatch(1817).__Gen_Wrap_11(this);
			}
			else if (token != null)
			{
				token.Cancel();
				token = null;
			}
		}

		[AsyncStateMachine(typeof(<DoCountDownDestroyPanel>d__112))]
		private ETTask DoCountDownDestroyPanel(ETCancellationToken token)
		{
			if (WrappersManagerImpl.IsPatched(1901))
			{
				return WrappersManagerImpl.GetPatch(1901).__Gen_Wrap_275(this, token);
			}
			<DoCountDownDestroyPanel>d__112 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.token = token;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<TransitionOpenInternal>d__129))]
		internal ETTask<bool> TransitionOpenInternal(ETTask<bool> onOpenTask)
		{
			if (WrappersManagerImpl.IsPatched(1982))
			{
				return WrappersManagerImpl.GetPatch(1982).__Gen_Wrap_358(this, onOpenTask);
			}
			<TransitionOpenInternal>d__129 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>4__this = this;
			stateMachine.onOpenTask = onOpenTask;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<TransitionRefreshInternal>d__130))]
		private ETTask<bool> TransitionRefreshInternal(ETTask<bool> onOpenTask)
		{
			if (WrappersManagerImpl.IsPatched(1984))
			{
				return WrappersManagerImpl.GetPatch(1984).__Gen_Wrap_358(this, onOpenTask);
			}
			<TransitionRefreshInternal>d__130 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>4__this = this;
			stateMachine.onOpenTask = onOpenTask;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<TransitionOpenTween>d__131))]
		private ETTask TransitionOpenTween()
		{
			if (WrappersManagerImpl.IsPatched(1890))
			{
				return WrappersManagerImpl.GetPatch(1890).__Gen_Wrap_265(this);
			}
			<TransitionOpenTween>d__131 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<TransitionCloseTween>d__132))]
		internal ETTask TransitionCloseTween(bool tween)
		{
			if (WrappersManagerImpl.IsPatched(1885))
			{
				return WrappersManagerImpl.GetPatch(1885).__Gen_Wrap_330(this, tween);
			}
			<TransitionCloseTween>d__132 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.tween = tween;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		internal void TransitionShow()
		{
			if (WrappersManagerImpl.IsPatched(1884))
			{
				WrappersManagerImpl.GetPatch(1884).__Gen_Wrap_11(this);
			}
			else if (!ActiveSelf)
			{
				SetActive(value: true);
				if (StackOption == EPanelStackOption.VisibleTween)
				{
					OnOpenTweenStart();
					OnOpenTweenEnd();
				}
			}
		}

		internal void TransitionHide()
		{
			if (WrappersManagerImpl.IsPatched(2002))
			{
				WrappersManagerImpl.GetPatch(2002).__Gen_Wrap_11(this);
			}
			else if (ActiveSelf)
			{
				if (StackOption == EPanelStackOption.VisibleTween)
				{
					OnCloseTweenStart();
					OnCloseTweenEnd();
				}
				SetActive(value: false);
			}
		}

		[AsyncStateMachine(typeof(<TransitionShowTween>d__135))]
		internal ETTask TransitionShowTween()
		{
			if (WrappersManagerImpl.IsPatched(1888))
			{
				return WrappersManagerImpl.GetPatch(1888).__Gen_Wrap_265(this);
			}
			<TransitionShowTween>d__135 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<TransitionHideTween>d__136))]
		internal ETTask TransitionHideTween()
		{
			if (WrappersManagerImpl.IsPatched(1970))
			{
				return WrappersManagerImpl.GetPatch(1970).__Gen_Wrap_265(this);
			}
			<TransitionHideTween>d__136 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<TransitionRestore>d__137))]
		internal ETTask TransitionRestore()
		{
			if (WrappersManagerImpl.IsPatched(1918))
			{
				return WrappersManagerImpl.GetPatch(1918).__Gen_Wrap_265(this);
			}
			<TransitionRestore>d__137 stateMachine = default;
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
