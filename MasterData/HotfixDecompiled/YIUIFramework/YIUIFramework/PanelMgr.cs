namespace YIUIFramework
{
	public class PanelMgr : MgrSingleton<PanelMgr>
	{
		private sealed class FrozonStackSnapshot
		{
			public List<string> PanelNames;

			public HashSet<string> BlockPanelNames;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AddUICloseElse>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PanelInfo info;

			public PanelMgr <>4__this;

			private PanelInfo <child>5__2;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_019e;
					}
					if (num == 1)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0226;
					}
					BasePanel uIBasePanel = info.UIBasePanel;
					bool windowSkipOtherCloseTween;
					if (uIBasePanel != null && uIBasePanel.Layer == EPanelLayer.Panel && !info.UIBasePanel.PanelIgnoreBack)
					{
						panelMgr.SetCurPanelNotFull(info.UIBasePanel.PanelNotFull);
						panelMgr.SetNextPanelNotFull(panelMgr.GetStackNextPanelNotFull(info));
						List<PanelInfo> layerPanelInfoList = panelMgr.GetLayerPanelInfoList(EPanelLayer.Panel);
						windowSkipOtherCloseTween = info.UIBasePanel.WindowSkipOtherCloseTween;
						int num2 = layerPanelInfoList.IndexOf(info);
						int frozenStackIndex = panelMgr.GetFrozenStackIndex(layerPanelInfoList);
						int num3 = num2;
						while (num3 >= frozenStackIndex)
						{
							<child>5__2 = layerPanelInfoList[num3];
							if (<child>5__2 == info)
							{
								num3--;
								continue;
							}
							goto IL_00ce;
						}
					}
					goto end_IL_000e;
					IL_01c0:
					if (!windowSkipOtherCloseTween)
					{
						awaiter = <child>5__2.UIBasePanel.PanelInternalTweenHide().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 1);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0226;
					}
					goto IL_022d;
					IL_00ce:
					if (<child>5__2.UIBasePanel is IYIUIBack iYIUIBack)
					{
						iYIUIBack.DoBackClose(info);
					}
					switch (<child>5__2.UIBasePanel.StackOption)
					{
					case EPanelStackOption.Omit:
						break;
					case EPanelStackOption.Visible:
						<child>5__2.UIBasePanel.SetActive(value: false);
						goto end_IL_000e;
					case EPanelStackOption.VisibleTween:
						goto IL_01c0;
					default:
						UnityEngine.Debug.LogError($"新增类型未实现 {<child>5__2.UIBasePanel.StackOption}");
						<child>5__2.UIBasePanel.SetActive(value: false);
						goto end_IL_000e;
					case EPanelStackOption.None:
						goto end_IL_000e;
					}
					if (!windowSkipOtherCloseTween)
					{
						awaiter = <child>5__2.UIBasePanel.CloseAsync(tween: true, ignoreElse: true).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_019e;
					}
					<child>5__2.UIBasePanel.Close(tween: true, ignoreElse: true);
					goto end_IL_000e;
					IL_022d:
					if (<child>5__2 != null && <child>5__2.UIBasePanel != null)
					{
						<child>5__2.UIBasePanel.SetActive(value: false);
					}
					goto end_IL_000e;
					IL_0226:
					awaiter.GetResult();
					goto IL_022d;
					IL_019e:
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
		private struct <ClearPanelStack>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PanelMgr <>4__this;

			public bool tween;

			private List<PanelInfo> <layerList>5__2;

			private int <i>5__3;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				try
				{
					if (num != 0)
					{
						<layerList>5__2 = panelMgr.GetLayerPanelInfoList(EPanelLayer.Panel);
						<i>5__3 = <layerList>5__2.Count - 1;
						goto IL_00d6;
					}
					ETTask awaiter = (ETTask)<>u__1;
					<>u__1 = null;
					num = (<>1__state = -1);
					goto IL_00be;
					IL_00be:
					awaiter.GetResult();
					goto IL_00c4;
					IL_00c4:
					<i>5__3--;
					goto IL_00d6;
					IL_00d6:
					if (<i>5__3 >= 0)
					{
						PanelInfo panelInfo = <layerList>5__2[<i>5__3];
						if (panelInfo.UIBasePanel != null && panelInfo.UIBasePanel.StackOption != EPanelStackOption.None)
						{
							awaiter = panelMgr.ClosePanelAsync(panelInfo.Name, tween, ignoreElse: true).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_00be;
						}
						goto IL_00c4;
					}
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<layerList>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<layerList>5__2 = null;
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
		private struct <CloseLayerTopPanelAsync>d__73 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PanelMgr <>4__this;

			public EPanelLayer layer;

			public EPanelOption ignoreOption;

			public EWindowCloseOption closeOption;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				bool result;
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
					PanelInfo topPanel = panelMgr.GetTopPanel(layer, ignoreOption);
					if (topPanel != null)
					{
						awaiter = panelMgr.ClosePanelAsync(topPanel.Name, tween: true, ignoreElse: false, closeOption).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0090;
					}
					result = false;
					goto end_IL_000e;
					IL_0090:
					awaiter.GetResult();
					result = true;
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
		private struct <ClosePanelAsync>d__78 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string panelName;

			public PanelMgr <>4__this;

			public EWindowCloseOption closeOption;

			public bool ignoreElse;

			public bool tween;

			private AsyncLockComponent <asyncLock>5__2;

			private PanelInfo <info>5__3;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				try
				{
					ETTask<AsyncLockComponent> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<AsyncLockComponent>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0090;
					}
					if ((uint)(num - 1) <= 3u)
					{
						goto IL_009f;
					}
					if (!string.IsNullOrWhiteSpace(panelName))
					{
						awaiter = Singleton<AsyncLockMgr>.Inst.Wait(panelName.GetHashCode()).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0090;
					}
					goto end_IL_000e;
					IL_009f:
					try
					{
						ETTask awaiter2;
						BasePanel uIBasePanel;
						switch (num)
						{
						default:
							panelMgr.m_PanelCfgMap.TryGetValue(panelName, out <info>5__3);
							if (<info>5__3?.UIBasePanel != null)
							{
								<info>5__3.UIBasePanel.WindowCloseOption = closeOption;
								if (!<info>5__3.UIBasePanel.PanelOption.HasFlag(EPanelOption.DisClose))
								{
									goto IL_0160;
								}
								bool flag = false;
								if (<info>5__3.UIBasePanel is IYIUIBanClose iYIUIBanClose)
								{
									flag = iYIUIBanClose.DoBanClose();
								}
								if (flag)
								{
									goto IL_0160;
								}
								UnityEngine.Debug.LogError(panelName + " 这个界面禁止被关闭 请检查");
							}
							goto end_IL_009f;
						case 1:
							awaiter2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_023a;
						case 2:
							awaiter2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02e2;
						case 3:
							awaiter2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0364;
						case 4:
							{
								awaiter2 = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_03f3;
							}
							IL_0160:
							YIUIEventInterface.Instance.OnClosePanelStart(<info>5__3);
							if (<info>5__3.UIBasePanel.Layer == EPanelLayer.Panel && !<info>5__3.UIBasePanel.PanelIgnoreBack)
							{
								panelMgr.SetCurPanelNotFull(<info>5__3.UIBasePanel.PanelNotFull);
								panelMgr.SetNextPanelNotFull(panelMgr.GetStackNextPanelNotFull(<info>5__3));
							}
							if (panelMgr.IsTransitionClose(<info>5__3, ignoreElse))
							{
								awaiter2 = panelMgr.TransitionCloseAsync(<info>5__3, tween, closeOption).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (<>1__state = 1);
									<>u__1 = awaiter2;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_023a;
							}
							if (!ignoreElse)
							{
								panelMgr.NotifyPreBackAdd(<info>5__3);
							}
							uIBasePanel = <info>5__3.UIBasePanel;
							if (uIBasePanel != null && !uIBasePanel.WindowLastClose)
							{
								awaiter2 = <info>5__3.UIBasePanel.PanelInternalTweenHide(tween).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (<>1__state = 2);
									<>u__1 = awaiter2;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_02e2;
							}
							goto IL_02ff;
							IL_0364:
							awaiter2.GetResult();
							goto IL_036b;
							IL_023a:
							awaiter2.GetResult();
							goto end_IL_009f;
							IL_02e2:
							awaiter2.GetResult();
							<info>5__3.UIBasePanel?.OnWindowClose();
							goto IL_02ff;
							IL_036b:
							uIBasePanel = <info>5__3.UIBasePanel;
							if (uIBasePanel == null || !uIBasePanel.WindowLastClose)
							{
								break;
							}
							awaiter2 = <info>5__3.UIBasePanel.PanelInternalTweenHide(tween).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (<>1__state = 4);
								<>u__1 = awaiter2;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_03f3;
							IL_03f3:
							awaiter2.GetResult();
							<info>5__3.UIBasePanel?.OnWindowClose();
							break;
							IL_02ff:
							if (!ignoreElse)
							{
								awaiter2 = panelMgr.RemoveUIAddElse(<info>5__3).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (<>1__state = 3);
									<>u__1 = awaiter2;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_0364;
							}
							goto IL_036b;
						}
						panelMgr.RemoveUI(<info>5__3, closeOption.HasFlag(EWindowCloseOption.DestroyImmediately));
						end_IL_009f:;
					}
					finally
					{
						if (num < 0 && <asyncLock>5__2 != null)
						{
							((IDisposable)<asyncLock>5__2).Dispose();
						}
					}
					goto end_IL_000e;
					IL_0090:
					AsyncLockComponent result = awaiter.GetResult();
					<asyncLock>5__2 = result;
					goto IL_009f;
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<asyncLock>5__2 = null;
					<info>5__3 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<asyncLock>5__2 = null;
				<info>5__3 = null;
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
		private struct <CloseTopPanelAsync>d__75 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PanelMgr <>4__this;

			public EPanelOption ignoreOption;

			public EWindowCloseOption closeOption;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				bool result;
				try
				{
					ETTask<bool> awaiter;
					if (num != 0)
					{
						awaiter = panelMgr.CloseLayerTopPanelAsync(EPanelLayer.Panel, ignoreOption, closeOption).GetAwaiter();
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
		private struct <CloseTopPanelInPanelStackAsync>d__91 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PanelMgr <>4__this;

			public bool tween;

			public bool ignoreElse;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00b2;
					}
					List<PanelInfo> layerPanelInfoList = panelMgr.GetLayerPanelInfoList(EPanelLayer.Panel);
					for (int num2 = layerPanelInfoList.Count - 1; num2 >= 0; num2--)
					{
						PanelInfo panelInfo = layerPanelInfoList[num2];
						if (panelInfo.UIBasePanel != null && panelInfo.UIBasePanel.StackOption != EPanelStackOption.None)
						{
							awaiter = panelMgr.ClosePanelAsync(panelInfo.Name, tween, ignoreElse).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_00b2;
						}
					}
					goto end_IL_000e;
					IL_00b2:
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
		private struct <FitNextFrame>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PanelMgr <>4__this;

			private int <width>5__2;

			private int <height>5__3;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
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
							goto IL_019a;
						}
						awaiter = ET.Singleton<TimerComponent>.Instance.WaitFrameAsync().GetAwaiter();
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
					panelMgr.m_FitPending = false;
					if (!(panelMgr.UICanvas == null))
					{
						GetMatchScreenSize(out <width>5__2, out <height>5__3);
						if (<width>5__2 > 0 && <height>5__3 > 0)
						{
							if (<width>5__2 != panelMgr.m_FitWidth || <height>5__3 != panelMgr.m_FitHeight)
							{
								Log.LogInfo(ZString.Format("[UIFit] FitNextFrame run screen={0}x{1} last={2}x{3}", <width>5__2, <height>5__3, panelMgr.m_FitWidth, panelMgr.m_FitHeight));
								panelMgr.m_FitWidth = <width>5__2;
								panelMgr.m_FitHeight = <height>5__3;
								panelMgr.RefreshAllCanvasMatch();
								awaiter = ET.Singleton<TimerComponent>.Instance.WaitFrameAsync().GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (<>1__state = 1);
									<>u__1 = awaiter;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_019a;
							}
							Log.LogInfo(ZString.Format("[UIFit] FitNextFrame skipped screen={0}x{1} last={2}x{3}", <width>5__2, <height>5__3, panelMgr.m_FitWidth, panelMgr.m_FitHeight));
						}
					}
					goto end_IL_000e;
					IL_019a:
					awaiter.GetResult();
					panelMgr.LogFitResult(<width>5__2, <height>5__3);
					OnFitFinished?.Invoke();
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
		private struct <GetPanelAsync>d__93 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<BasePanel> <>t__builder;

			public string panelName;

			public PanelMgr <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				BasePanel result;
				try
				{
					ETTask<AsyncLockComponent> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<AsyncLockComponent>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00a1;
					}
					if (string.IsNullOrEmpty(panelName))
					{
						result = null;
					}
					else
					{
						BasePanel panel = panelMgr.GetPanel(panelName);
						if (panel == null)
						{
							awaiter = Singleton<AsyncLockMgr>.Inst.Wait(panelName.GetHashCode()).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_00a1;
						}
						result = panel;
					}
					goto end_IL_000e;
					IL_00a1:
					AsyncLockComponent result2 = awaiter.GetResult();
					try
					{
						result = panelMgr.GetPanel(panelName);
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)result2)?.Dispose();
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
		private struct <HomePanel>d__85 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PanelMgr <>4__this;

			public string homeName;

			public bool tween;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				try
				{
					ETTask awaiter;
					switch (num)
					{
					default:
					{
						panelMgr.m_PanelCfgMap.TryGetValue(homeName, out var value);
						if (panelMgr.IsTransitionHome(value))
						{
							awaiter = panelMgr.TransitionHomeAsync(value, tween).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_009f;
						}
						if (value?.UIBasePanel != null && !panelMgr.IsPanelInLayer(value, EPanelLayer.Cache))
						{
							awaiter = panelMgr.RemoveUIToHome(value, tween).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 1);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_011d;
						}
						if (panelMgr.IsTransitionClearHome(value))
						{
							awaiter = panelMgr.TransitionClearHomeAsync(value, tween).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 2);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_018b;
						}
						awaiter = panelMgr.ClearPanelStack(tween).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 3);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_01ef;
					}
					case 0:
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_009f;
					case 1:
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_011d;
					case 2:
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_018b;
					case 3:
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_01ef;
					case 4:
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						}
						IL_018b:
						awaiter.GetResult();
						goto end_IL_000e;
						IL_011d:
						awaiter.GetResult();
						goto end_IL_000e;
						IL_009f:
						awaiter.GetResult();
						goto end_IL_000e;
						IL_01ef:
						awaiter.GetResult();
						awaiter = panelMgr.OpenPanelAsync(homeName).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 4);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						break;
					}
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
		private struct <InitPanelLayerBG>d__123 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PanelMgr <>4__this;

			private RectTransform <panelLayer>5__2;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				try
				{
					ETTask<GameObject> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<GameObject>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_008b;
					}
					<panelLayer>5__2 = panelMgr.GetLayerRect(EPanelLayer.Panel);
					if ((bool)<panelLayer>5__2)
					{
						awaiter = YIUIFactory.InstantiateGameObjectAsync("VGameUI/Common/Prefabs/PanelLayerBG.prefab").GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_008b;
					}
					goto end_IL_000e;
					IL_008b:
					GameObject result = awaiter.GetResult();
					panelMgr.panelLayerBGObj = result;
					if ((bool)panelMgr.panelLayerBGObj)
					{
						Canvas componentInChildren = panelMgr.panelLayerBGObj.GetComponentInChildren<Canvas>();
						int num2 = (componentInChildren.sortingOrder = 4999);
						componentInChildren.worldCamera = panelMgr.UICamera;
						panelMgr.panelLayerBGObj.SetActive(value: false);
						panelMgr.panelLayerBGObj.transform.SetParent(<panelLayer>5__2, worldPositionStays: false);
						panelMgr.uIStateBinder = panelMgr.panelLayerBGObj.GetComponent<UIStateBinder>();
						Log.LogInfo($"[PanelLayerBG] expect={num2} order={componentInChildren.sortingOrder} canvasId={componentInChildren.GetInstanceID()}");
					}
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<panelLayer>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<panelLayer>5__2 = null;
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
		private struct <InitRoot>d__152 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PanelMgr <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				bool result2;
				try
				{
					ETTask<GameObject> awaiter;
					if (num != 0)
					{
						panelMgr.UIRoot = GameObject.Find("YIUIRoot");
						if (!(panelMgr.UIRoot == null))
						{
							goto IL_00a3;
						}
						awaiter = YIUILoader.Instance.InstantiateGameObjectAsync("VGameUI/Common/Prefabs/YIUIRoot.prefab", "UIRoot").GetAwaiter();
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
						awaiter = (ETTask<GameObject>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					GameObject result = awaiter.GetResult();
					panelMgr.UIRoot = result;
					goto IL_00a3;
					IL_00a3:
					if (panelMgr.UIRoot == null)
					{
						UnityEngine.Debug.LogError("初始化错误 没有找到UIRoot");
						result2 = false;
					}
					else
					{
						UnityEngine.Object.DontDestroyOnLoad(panelMgr.UIRoot);
						panelMgr.UIRoot.transform.position = new Vector3(1000f, 1000f, 0f);
						panelMgr.UILayerRoot = panelMgr.UIRoot.transform.FindChildByName("YIUILayerRoot")?.GetComponent<RectTransform>();
						if (panelMgr.UILayerRoot == null)
						{
							UnityEngine.Debug.LogError("初始化错误 没有找到UILayerRoot");
							result2 = false;
						}
						else
						{
							panelMgr.UIPoolRoot = panelMgr.UIRoot.transform.FindChildByName("YIUIPoolRoot")?.GetComponent<RectTransform>();
							if (panelMgr.UIPoolRoot == null)
							{
								UnityEngine.Debug.LogError("初始化错误 没有找到UIPoolRoot");
								result2 = false;
							}
							else
							{
								panelMgr.UICamera = panelMgr.UIRoot.GetComponentInChildren<Camera>();
								if (panelMgr.UICamera == null)
								{
									UnityEngine.Debug.LogError("初始化错误 没有找到UICamera");
									result2 = false;
								}
								else
								{
									panelMgr.UICanvas = panelMgr.UIRoot.transform.FindChildByName("YIUICanvas")?.GetComponent<Canvas>();
									if (panelMgr.UICamera == null)
									{
										UnityEngine.Debug.LogError("初始化错误 没有找到UICanvas");
										result2 = false;
									}
									else
									{
										ApplyCanvasMatch(panelMgr.UICanvas.GetComponent<CanvasScaler>());
										panelMgr.UICanvas.gameObject.GetOrAddComponent<UIFitCanvasWatcher>();
										GetMatchScreenSize(out panelMgr.m_FitWidth, out panelMgr.m_FitHeight);
										panelMgr.m_AllPanelLayer.Clear();
										for (int num2 = 6; num2 >= 0; num2--)
										{
											RectTransform rectTransform = new GameObject($"Layer{num2}-{(EPanelLayer)num2}").AddComponent<RectTransform>();
											rectTransform.SetParent(panelMgr.UILayerRoot);
											rectTransform.localScale = Vector3.one;
											rectTransform.pivot = new Vector2(0.5f, 0.5f);
											rectTransform.anchorMax = Vector2.one;
											rectTransform.anchorMin = Vector2.zero;
											rectTransform.sizeDelta = Vector2.zero;
											rectTransform.localRotation = Quaternion.identity;
											rectTransform.localPosition = new Vector3(0f, 0f, num2 * 1000);
											Dictionary<RectTransform, List<PanelInfo>> value = new Dictionary<RectTransform, List<PanelInfo>> { 
											{
												rectTransform,
												new List<PanelInfo>()
											} };
											panelMgr.m_AllPanelLayer.Add((EPanelLayer)num2, value);
										}
										panelMgr.InitAddUIBlock();
										panelMgr.InitAspectRatioMask();
										panelMgr.UICamera.transform.localPosition = new Vector3(panelMgr.UILayerRoot.localPosition.x, panelMgr.UILayerRoot.localPosition.y, -1000f);
										panelMgr.UICamera.clearFlags = CameraClearFlags.Depth;
										result2 = true;
									}
								}
							}
						}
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
		private struct <MgrAsyncInit>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PanelMgr <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				bool result;
				try
				{
					ETTask<bool> awaiter;
					if (num != 0)
					{
						BindInit = UIBindHelper.InitAllBind();
						awaiter = panelMgr.InitRoot().GetAwaiter();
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
					if (!awaiter.GetResult())
					{
						result = false;
					}
					else
					{
						panelMgr.InitAsyncObjectPool();
						result = true;
					}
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
		private struct <Open3DPanelAsync>d__116 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PanelMgr <>4__this;

			public string panelName;

			public EWindowOpenOption option;

			public Canvas param1;

			private PanelInfo <info>5__2;

			private bool <success>5__3;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				try
				{
					ETTask<PanelInfo> awaiter2;
					ETTask awaiter;
					PanelInfo result2;
					switch (num)
					{
					default:
						<info>5__2 = panelMgr.GetPanelInfo(panelName);
						if (<info>5__2 != null)
						{
							awaiter2 = panelMgr.OpenPanelStartAsync(panelName, null, option).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter2;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_00a7;
						}
						goto end_IL_000e;
					case 0:
						awaiter2 = (ETTask<PanelInfo>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00a7;
					case 1:
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_01a7;
					case 2:
						try
						{
							ETTask<bool> awaiter3;
							if (num != 2)
							{
								awaiter3 = (<info>5__2.UIBasePanel?.Open()).GetAwaiter();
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
							bool result = awaiter3.GetResult();
							<success>5__3 = result;
						}
						catch (Exception ex)
						{
							Log.LogError("panel=" + <info>5__2.ResName + ", err=" + ex.Message + ex.StackTrace);
						}
						awaiter = panelMgr.OpenPanelAfter(<info>5__2, <success>5__3).GetAwaiter();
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
						IL_01a7:
						awaiter.GetResult();
						goto case 2;
						IL_00a7:
						result2 = awaiter2.GetResult();
						if (result2 != null)
						{
							result2.UIBasePanel.OwnerRectTransform.parent = param1.transform;
							result2.UIBasePanel.OwnerRectTransform.localPosition = Vector3.zero;
							result2.UIBasePanel.OwnerRectTransform.localRotation = Quaternion.identity;
							float num2 = param1.GetComponent<RectTransform>().sizeDelta.y / result2.UIBasePanel.OwnerRectTransform.sizeDelta.y;
							result2.UIBasePanel.OwnerRectTransform.localScale = Vector3.one * num2;
							<success>5__3 = false;
							awaiter = panelMgr.OpenPanelBefore(<info>5__2).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 1);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_01a7;
						}
						goto end_IL_000e;
					}
					awaiter.GetResult();
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<info>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<info>5__2 = null;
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
		private struct <OpenPanelAfter>d__105 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PanelInfo info;

			public PanelMgr <>4__this;

			public bool success;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00c1;
					}
					if (info.UIBasePanel != null)
					{
						if (panelMgr.IsTransitionOpen(info))
						{
							panelMgr.TransitionOpenAfter(info, success);
						}
						else
						{
							if (success)
							{
								if (info.UIBasePanel.WindowFirstOpen)
								{
									awaiter = panelMgr.AddUICloseElse(info).GetAwaiter();
									if (!awaiter.IsCompleted)
									{
										num = (<>1__state = 0);
										<>u__1 = awaiter;
										<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
										return;
									}
									goto IL_00c1;
								}
								goto IL_00c7;
							}
							info?.UIBasePanel?.SetActive(value: false);
							info?.UIBasePanel?.Close();
						}
					}
					goto end_IL_000e;
					IL_00c7:
					YIUIEventInterface.Instance.OnOpenPanelAfter(info);
					goto end_IL_000e;
					IL_00c1:
					awaiter.GetResult();
					goto IL_00c7;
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
		private struct <OpenPanelAsync>d__114 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PanelMgr <>4__this;

			public string panelName;

			public EWindowOpenOption option;

			private PanelInfo <info>5__2;

			private bool <success>5__3;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				try
				{
					ETTask<PanelInfo> awaiter2;
					ETTask awaiter;
					switch (num)
					{
					default:
						<info>5__2 = panelMgr.GetPanelInfo(panelName);
						if (<info>5__2 != null)
						{
							awaiter2 = panelMgr.OpenPanelStartAsync(panelName, null, option).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter2;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_00a3;
						}
						goto end_IL_000e;
					case 0:
						awaiter2 = (ETTask<PanelInfo>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00a3;
					case 1:
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0110;
					case 2:
						try
						{
							ETTask<bool> awaiter3;
							if (num != 2)
							{
								awaiter3 = (<info>5__2.UIBasePanel?.Open()).GetAwaiter();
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
							bool result = awaiter3.GetResult();
							<success>5__3 = result;
						}
						catch (Exception ex)
						{
							Log.LogError("panel=" + <info>5__2.ResName + ", err=" + ex.Message + ex.StackTrace);
						}
						awaiter = panelMgr.OpenPanelAfter(<info>5__2, <success>5__3).GetAwaiter();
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
						IL_0110:
						awaiter.GetResult();
						goto case 2;
						IL_00a3:
						if (awaiter2.GetResult() != null)
						{
							<success>5__3 = false;
							awaiter = panelMgr.OpenPanelBefore(<info>5__2).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 1);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0110;
						}
						goto end_IL_000e;
					}
					awaiter.GetResult();
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<info>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<info>5__2 = null;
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
		private struct <OpenPanelBefore>d__104 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PanelInfo info;

			public PanelMgr <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0091;
					}
					if (num == 1)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0104;
					}
					if (info.UIBasePanel != null)
					{
						if (panelMgr.ConfirmTransitionOpen(info))
						{
							awaiter = panelMgr.TransitionOpenBeforeAsync(info).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0091;
						}
						if (!info.UIBasePanel.WindowFirstOpen)
						{
							awaiter = panelMgr.AddUICloseElse(info).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 1);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0104;
						}
					}
					goto end_IL_000e;
					IL_0091:
					awaiter.GetResult();
					goto end_IL_000e;
					IL_0104:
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
		private struct <OpenPanelStartAsync>d__106 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<PanelInfo> <>t__builder;

			public string panelName;

			public PanelMgr <>4__this;

			public object paramList;

			public EWindowOpenOption option;

			private AsyncLockComponent <asyncLock>5__2;

			private PanelInfo <info>5__3;

			private object <>u__1;

			private ParamVo <p>5__4;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				PanelInfo result;
				try
				{
					ETTask<AsyncLockComponent> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<AsyncLockComponent>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00a0;
					}
					if ((uint)(num - 1) <= 1u)
					{
						goto IL_00b2;
					}
					if (!string.IsNullOrEmpty(panelName))
					{
						awaiter = Singleton<AsyncLockMgr>.Inst.Wait(panelName.GetHashCode()).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00a0;
					}
					UnityEngine.Debug.LogError("<color=red> 无法打开 这是一个空名称 </color>");
					result = null;
					goto end_IL_000e;
					IL_00b2:
					try
					{
						ETTask<BasePanel> awaiter2;
						if (num == 1)
						{
							awaiter2 = (ETTask<BasePanel>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018d;
						}
						ETTask awaiter3;
						if (num == 2)
						{
							awaiter3 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02ab;
						}
						if (panelMgr.m_PanelCfgMap.TryGetValue(panelName, out <info>5__3))
						{
							YIUIEventInterface.Instance.OnOpenPanelStart(<info>5__3);
							if (<info>5__3.UIBasePanel == null)
							{
								<p>5__4 = ParamVo.Get(paramList);
								awaiter2 = YIUIFactory.CreatePanelAsync<BasePanel>(<info>5__3, <p>5__4).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (<>1__state = 1);
									<>u__1 = awaiter2;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_018d;
							}
							if (<info>5__3.UIBasePanel != null)
							{
								<info>5__3.UIBasePanel.WindowOpenOption = option;
								awaiter3 = <info>5__3.UIBasePanel.RequestNetworkAsync().GetAwaiter();
								if (!awaiter3.IsCompleted)
								{
									num = (<>1__state = 2);
									<>u__1 = awaiter3;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
									return;
								}
								goto IL_02ab;
							}
							goto IL_02b2;
						}
						Log.LogError("请检查 " + panelName + " 没有获取到PanelInfo  1. 必须继承IPanel 的才可行  2. 检查是否没有注册上");
						result = null;
						goto end_IL_00b2;
						IL_02ab:
						awaiter3.GetResult();
						goto IL_02b2;
						IL_018d:
						BasePanel result2 = awaiter2.GetResult();
						ParamVo.Put(<p>5__4);
						if (result2 != null)
						{
							result2.WindowOpenOption = option;
							result2.SetVisiblie(isVisible: false);
							<info>5__3.Reset(result2);
							<p>5__4 = null;
							goto IL_02b2;
						}
						Log.LogError("面板[" + panelName + "]没有创建成功，packName=" + <info>5__3.PkgName + ", resName=" + <info>5__3.ResName);
						result = null;
						goto end_IL_00b2;
						IL_02b2:
						bool reopen = panelMgr.IsTransitionReopen(<info>5__3);
						panelMgr.AddUI(<info>5__3);
						panelMgr.RecordTransitionOpen(<info>5__3, reopen);
						result = <info>5__3;
						end_IL_00b2:;
					}
					finally
					{
						if (num < 0 && <asyncLock>5__2 != null)
						{
							((IDisposable)<asyncLock>5__2).Dispose();
						}
					}
					goto end_IL_000e;
					IL_00a0:
					AsyncLockComponent result3 = awaiter.GetResult();
					<asyncLock>5__2 = result3;
					goto IL_00b2;
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<asyncLock>5__2 = null;
					<info>5__3 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<asyncLock>5__2 = null;
				<info>5__3 = null;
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
		private struct <PlayClosePanelTween>d__77 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string panelName;

			public PanelMgr <>4__this;

			private AsyncLockComponent <asyncLock>5__2;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				try
				{
					ETTask<AsyncLockComponent> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<AsyncLockComponent>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0092;
					}
					if (num == 1)
					{
						goto IL_00a2;
					}
					if (!string.IsNullOrWhiteSpace(panelName))
					{
						awaiter = Singleton<AsyncLockMgr>.Inst.Wait(panelName.GetHashCode()).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0092;
					}
					goto end_IL_000e;
					IL_00a2:
					try
					{
						ETTask awaiter2;
						if (num == 1)
						{
							awaiter2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0136;
						}
						panelMgr.m_PanelCfgMap.TryGetValue(panelName, out var value);
						if (value?.UIBasePanel != null && !panelMgr.RejectTransitionCloseTween(value))
						{
							awaiter2 = value.UIBasePanel.PanelInternalTweenHide(tween: true, bSetActive: false).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (<>1__state = 1);
								<>u__1 = awaiter2;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_0136;
						}
						goto end_IL_00a2;
						IL_0136:
						awaiter2.GetResult();
						end_IL_00a2:;
					}
					finally
					{
						if (num < 0 && <asyncLock>5__2 != null)
						{
							((IDisposable)<asyncLock>5__2).Dispose();
						}
					}
					goto end_IL_000e;
					IL_0092:
					AsyncLockComponent result = awaiter.GetResult();
					<asyncLock>5__2 = result;
					goto IL_00a2;
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<asyncLock>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<asyncLock>5__2 = null;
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
		private struct <RemoveUIAddElse>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PanelInfo info;

			public PanelMgr <>4__this;

			private List<PanelInfo> <layerList>5__2;

			private bool <skipTween>5__3;

			private int <endIndex>5__4;

			private int <i>5__5;

			private bool <isBreak>5__6;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0147;
					}
					if (num == 1)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0218;
					}
					BasePanel uIBasePanel = info.UIBasePanel;
					if (uIBasePanel != null && uIBasePanel.Layer == EPanelLayer.Panel && !info.UIBasePanel.PanelIgnoreBack)
					{
						<layerList>5__2 = panelMgr.GetLayerPanelInfoList(EPanelLayer.Panel);
						<skipTween>5__3 = info.UIBasePanel.WindowSkipOtherOpenTween;
						int num2 = <layerList>5__2.IndexOf(info);
						<endIndex>5__4 = panelMgr.GetFrozenStackIndex(<layerList>5__2);
						<i>5__5 = num2;
						goto IL_0268;
					}
					goto end_IL_000e;
					IL_0218:
					awaiter.GetResult();
					goto IL_024e;
					IL_024e:
					if (!<isBreak>5__6)
					{
						goto IL_0256;
					}
					goto end_IL_000e;
					IL_0256:
					<i>5__5--;
					goto IL_0268;
					IL_0268:
					if (<i>5__5 >= <endIndex>5__4)
					{
						PanelInfo panelInfo = <layerList>5__2[<i>5__5];
						if (panelInfo != info)
						{
							if (panelInfo.UIBasePanel is IYIUIBack iYIUIBack)
							{
								iYIUIBack.DoBackAdd(info);
							}
							if (IsTransitionRestore(panelInfo))
							{
								awaiter = panelInfo.UIBasePanel.TransitionRestore().GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (<>1__state = 0);
									<>u__1 = awaiter;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_0147;
							}
							<isBreak>5__6 = true;
							switch (panelInfo.UIBasePanel.StackOption)
							{
							case EPanelStackOption.Omit:
								<isBreak>5__6 = false;
								goto IL_024e;
							case EPanelStackOption.Visible:
								panelInfo.UIBasePanel.SetActive(value: true);
								goto IL_024e;
							case EPanelStackOption.VisibleTween:
								break;
							default:
								UnityEngine.Debug.LogError($"新增类型未实现 {panelInfo.UIBasePanel.StackOption}");
								panelInfo.UIBasePanel.SetActive(value: true);
								goto IL_024e;
							case EPanelStackOption.None:
								goto IL_024e;
							}
							panelInfo.UIBasePanel.SetActive(value: true);
							if (!<skipTween>5__3)
							{
								awaiter = panelInfo.UIBasePanel.PanelInternalTweenShow().GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (<>1__state = 1);
									<>u__1 = awaiter;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_0218;
							}
							goto IL_024e;
						}
						goto IL_0256;
					}
					goto end_IL_000e;
					IL_0147:
					awaiter.GetResult();
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<layerList>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<layerList>5__2 = null;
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
		private struct <RemoveUIToHome>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PanelInfo home;

			public PanelMgr <>4__this;

			public bool tween;

			public bool stopAtHome;

			private List<PanelInfo> <layerList>5__2;

			private bool <skipOtherCloseTween>5__3;

			private int <i>5__4;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				try
				{
					ETTask awaiter;
					PanelInfo panelInfo;
					switch (num)
					{
					default:
					{
						BasePanel uIBasePanel = home.UIBasePanel;
						if (uIBasePanel == null || uIBasePanel.Layer != EPanelLayer.Panel)
						{
							break;
						}
						<layerList>5__2 = panelMgr.GetLayerPanelInfoList(EPanelLayer.Panel);
						<skipOtherCloseTween>5__3 = home.UIBasePanel.WindowSkipOtherCloseTween;
						<i>5__4 = <layerList>5__2.Count - 1;
						goto IL_02b8;
					}
					case 0:
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0135;
					case 1:
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_01a5;
					case 2:
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_026a;
						}
						IL_0273:
						UnityEngine.Debug.LogError($"新增类型未实现 {panelInfo.UIBasePanel.StackOption}");
						panelInfo.UIBasePanel.SetActive(value: true);
						goto IL_029e;
						IL_01f6:
						panelInfo.UIBasePanel.SetActive(value: true);
						if (tween)
						{
							awaiter = panelInfo.UIBasePanel.PanelInternalTweenShow().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 2);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_026a;
						}
						goto IL_029e;
						IL_02b8:
						if (<i>5__4 < 0)
						{
							break;
						}
						panelInfo = <layerList>5__2[<i>5__4];
						if (panelInfo != home)
						{
							if (panelInfo.UIBasePanel is IYIUIBack iYIUIBack)
							{
								iYIUIBack.DoBackHome(home);
							}
							if (<skipOtherCloseTween>5__3)
							{
								panelMgr.ClosePanel(panelInfo.Name, tween: false, ignoreElse: true);
								goto IL_02a6;
							}
							awaiter = panelMgr.ClosePanelAsync(panelInfo.Name, tween, ignoreElse: true).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0135;
						}
						if (IsTransitionPanel(panelInfo))
						{
							awaiter = panelInfo.UIBasePanel.TransitionRestore().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 1);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_01a5;
						}
						switch (panelInfo.UIBasePanel.StackOption)
						{
						case EPanelStackOption.None:
						case EPanelStackOption.Visible:
						case EPanelStackOption.Omit:
							break;
						case EPanelStackOption.VisibleTween:
							goto IL_01f6;
						default:
							goto IL_0273;
						}
						panelInfo.UIBasePanel.SetActive(value: true);
						goto IL_029e;
						IL_0135:
						awaiter.GetResult();
						goto IL_02a6;
						IL_029e:
						if (stopAtHome)
						{
							break;
						}
						goto IL_02a6;
						IL_01a5:
						awaiter.GetResult();
						if (stopAtHome)
						{
							break;
						}
						goto IL_02a6;
						IL_026a:
						awaiter.GetResult();
						goto IL_029e;
						IL_02a6:
						<i>5__4--;
						goto IL_02b8;
					}
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<layerList>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<layerList>5__2 = null;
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
		private struct <TransitionClearHomeAsync>d__190 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PanelMgr <>4__this;

			public PanelInfo home;

			public bool tween;

			private VGame.Core.Pool.PooledObject<List<PanelInfo>> <_targets>5__2;

			private List<PanelInfo> <targets>5__3;

			private bool <full>5__4;

			private VGame.Core.Pool.PooledObject<List<PanelInfo>> <_children>5__5;

			private VGame.Core.Pool.PooledObject<List<bool>> <_visibles>5__6;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_tasks>5__7;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				try
				{
					List<PanelInfo> layerPanelInfoList = default;
					if ((uint)num > 2u)
					{
						layerPanelInfoList = panelMgr.GetLayerPanelInfoList(EPanelLayer.Panel);
						<_targets>5__2 = VGame.Core.Pool.ListPool<PanelInfo>.Get(out <targets>5__3);
					}
					try
					{
						ETTask awaiter;
						if (num != 0)
						{
							if ((uint)(num - 1) <= 1u)
							{
								goto IL_0122;
							}
							for (int num2 = layerPanelInfoList.Count - 1; num2 >= 0; num2--)
							{
								BasePanel uIBasePanel = layerPanelInfoList[num2].UIBasePanel;
								if (uIBasePanel != null && uIBasePanel.StackOption != EPanelStackOption.None)
								{
									<targets>5__3.Add(layerPanelInfoList[num2]);
								}
							}
							<full>5__4 = home.UIBasePanel.PanelCoverType == EPanelCoverType.Full;
							if (!<full>5__4)
							{
								goto IL_010c;
							}
							awaiter = panelMgr.OpenPanelAsync(home.Name).GetAwaiter();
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
						goto IL_010c;
						IL_0122:
						List<PanelInfo> v2 = default;
						try
						{
							List<bool> v = default;
							if ((uint)(num - 1) > 1u)
							{
								<_visibles>5__6 = VGame.Core.Pool.ListPool<bool>.Get(out v);
							}
							try
							{
								List<ETTask> v3 = default;
								if ((uint)(num - 1) > 1u)
								{
									bool flag = false;
									for (int num3 = layerPanelInfoList.Count - 1; num3 >= 0; num3--)
									{
										PanelInfo panelInfo = layerPanelInfoList[num3];
										BasePanel uIBasePanel2 = panelInfo.UIBasePanel;
										if (uIBasePanel2 != null)
										{
											for (int i = 0; i < <targets>5__3.Count; i++)
											{
												if (<targets>5__3[i] == panelInfo)
												{
													v2.Add(panelInfo);
													v.Add(!flag && uIBasePanel2.ActiveSelf);
													break;
												}
											}
											if (uIBasePanel2.ActiveSelf && uIBasePanel2.PanelCoverType == EPanelCoverType.Full)
											{
												flag = true;
											}
										}
									}
									<_tasks>5__7 = VGame.Core.Pool.ListPool<ETTask>.Get(out v3);
								}
								try
								{
									if (num != 1)
									{
										if (num == 2)
										{
											awaiter = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_02f6;
										}
										for (int j = 0; j < v2.Count; j++)
										{
											v3.Add(panelMgr.TransitionClosePanelAsync(v2[j], tween && v[j]));
										}
										awaiter = ETTaskHelper.WaitAll(v3).GetAwaiter();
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
									if (!<full>5__4)
									{
										awaiter = panelMgr.OpenPanelAsync(home.Name).GetAwaiter();
										if (!awaiter.IsCompleted)
										{
											num = (<>1__state = 2);
											<>u__1 = awaiter;
											<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
											return;
										}
										goto IL_02f6;
									}
									goto end_IL_01e0;
									IL_02f6:
									awaiter.GetResult();
									end_IL_01e0:;
								}
								finally
								{
									if (num < 0)
									{
										((IDisposable)<_tasks>5__7/*cast due to constrained. prefix*/).Dispose();
									}
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)<_visibles>5__6/*cast due to constrained. prefix*/).Dispose();
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)<_children>5__5/*cast due to constrained. prefix*/).Dispose();
							}
						}
						goto end_IL_002c;
						IL_010c:
						layerPanelInfoList = panelMgr.GetLayerPanelInfoList(EPanelLayer.Panel);
						<_children>5__5 = VGame.Core.Pool.ListPool<PanelInfo>.Get(out v2);
						goto IL_0122;
						end_IL_002c:;
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)<_targets>5__2/*cast due to constrained. prefix*/).Dispose();
						}
					}
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<_targets>5__2 = default;
					<targets>5__3 = null;
					<_children>5__5 = default;
					<_visibles>5__6 = default;
					<_tasks>5__7 = default;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<_targets>5__2 = default;
				<targets>5__3 = null;
				<_children>5__5 = default;
				<_visibles>5__6 = default;
				<_tasks>5__7 = default;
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
		private struct <TransitionCloseAsync>d__185 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PanelInfo info;

			public EWindowCloseOption closeOption;

			public PanelMgr <>4__this;

			public bool tween;

			private bool <isTop>5__2;

			private PanelInfo <revealed>5__3;

			private bool <revealAfterClose>5__4;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				try
				{
					ETTask awaiter;
					List<PanelInfo> layerPanelInfoList;
					int num2;
					if (num != 0)
					{
						if (num == 1)
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_029e;
						}
						BasePanel uIBasePanel = info.UIBasePanel;
						if (uIBasePanel.WindowLastClose || uIBasePanel.WindowSkipOtherOpenTween || uIBasePanel.WindowBanAwaitCloseTween)
						{
							Log.LogWarning($"{info.Name} 新转场忽略关闭选项 {closeOption}");
						}
						layerPanelInfoList = panelMgr.GetLayerPanelInfoList(EPanelLayer.Panel);
						num2 = layerPanelInfoList.IndexOf(info);
						<isTop>5__2 = num2 == layerPanelInfoList.Count - 1;
						<revealed>5__3 = null;
						<revealAfterClose>5__4 = false;
						if (!uIBasePanel.PanelIgnoreBack && (<isTop>5__2 || !IsTransitionCovered(layerPanelInfoList, num2)))
						{
							<revealed>5__3 = GetTransitionRevealed(layerPanelInfoList, num2, panelMgr.GetFrozenStackIndex(layerPanelInfoList));
							<revealAfterClose>5__4 = IsTransitionPanel(<revealed>5__3) && (uIBasePanel.PanelCoverType != EPanelCoverType.Full || <revealed>5__3.UIBasePanel.TransitionHidePose);
							if ((<isTop>5__2 || !<revealAfterClose>5__4) && <revealed>5__3?.UIBasePanel is IYIUIPreBack iYIUIPreBack)
							{
								iYIUIPreBack.DoPreBackAdd(info);
							}
							if (!<revealAfterClose>5__4)
							{
								panelMgr.TransitionBackAdd(info, <revealed>5__3);
								if (IsTransitionPanel(<revealed>5__3))
								{
									<revealed>5__3?.UIBasePanel.TransitionShow();
								}
							}
						}
						awaiter = uIBasePanel.TransitionCloseTween(tween && (<isTop>5__2 || uIBasePanel.ActiveSelf)).GetAwaiter();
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
					info.UIBasePanel?.OnWindowClose();
					if (<revealAfterClose>5__4 & <isTop>5__2)
					{
						panelMgr.TransitionBackAdd(info, <revealed>5__3);
						BasePanel basePanel = <revealed>5__3?.UIBasePanel;
						if (basePanel != null)
						{
							awaiter = basePanel.TransitionShowTween().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 1);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_029e;
						}
						goto IL_036e;
					}
					if (!<revealAfterClose>5__4)
					{
						goto IL_036e;
					}
					layerPanelInfoList = panelMgr.GetLayerPanelInfoList(EPanelLayer.Panel);
					num2 = layerPanelInfoList.IndexOf(info);
					<revealed>5__3 = GetTransitionRevealed(layerPanelInfoList, num2, panelMgr.GetFrozenStackIndex(layerPanelInfoList));
					if (num2 < 0 || IsTransitionCovered(layerPanelInfoList, num2) || !IsTransitionPanel(<revealed>5__3))
					{
						goto IL_036e;
					}
					if (<revealed>5__3.UIBasePanel is IYIUIPreBack iYIUIPreBack2)
					{
						iYIUIPreBack2.DoPreBackAdd(info);
					}
					panelMgr.TransitionBackAdd(info, <revealed>5__3);
					panelMgr.RemoveUI(info, closeOption.HasFlag(EWindowCloseOption.DestroyImmediately));
					<revealed>5__3.UIBasePanel.TransitionShowTween().Coroutine();
					goto end_IL_000e;
					IL_036e:
					panelMgr.RemoveUI(info, closeOption.HasFlag(EWindowCloseOption.DestroyImmediately));
					goto end_IL_000e;
					IL_029e:
					awaiter.GetResult();
					goto IL_036e;
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<revealed>5__3 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<revealed>5__3 = null;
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
		private struct <TransitionClosePanelAsync>d__194 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PanelInfo info;

			public PanelMgr <>4__this;

			public bool tween;

			private AsyncLockComponent <asyncLock>5__2;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				try
				{
					ETTask<AsyncLockComponent> awaiter;
					if (num != 0)
					{
						if (num == 1)
						{
							goto IL_0094;
						}
						awaiter = Singleton<AsyncLockMgr>.Inst.Wait(info.Name.GetHashCode()).GetAwaiter();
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
						awaiter = (ETTask<AsyncLockComponent>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					AsyncLockComponent result = awaiter.GetResult();
					<asyncLock>5__2 = result;
					goto IL_0094;
					IL_0094:
					try
					{
						ETTask awaiter2;
						if (num == 1)
						{
							awaiter2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a6;
						}
						BasePanel uIBasePanel = info.UIBasePanel;
						if (uIBasePanel != null && panelMgr.GetLayerPanelInfoList(EPanelLayer.Panel).Contains(info))
						{
							uIBasePanel.WindowCloseOption = EWindowCloseOption.None;
							if (!uIBasePanel.PanelOption.HasFlag(EPanelOption.DisClose) || (uIBasePanel is IYIUIBanClose iYIUIBanClose && iYIUIBanClose.DoBanClose()))
							{
								YIUIEventInterface.Instance.OnClosePanelStart(info);
								if (!uIBasePanel.PanelIgnoreBack)
								{
									panelMgr.SetCurPanelNotFull(uIBasePanel.PanelNotFull);
									panelMgr.SetNextPanelNotFull(panelMgr.GetStackNextPanelNotFull(info));
								}
								awaiter2 = uIBasePanel.TransitionCloseTween(tween).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (<>1__state = 1);
									<>u__1 = awaiter2;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_01a6;
							}
							Log.LogError(info.Name + " 这个界面禁止被关闭 请检查");
						}
						goto end_IL_0094;
						IL_01a6:
						awaiter2.GetResult();
						info.UIBasePanel?.OnWindowClose();
						panelMgr.RemoveUI(info);
						end_IL_0094:;
					}
					finally
					{
						if (num < 0 && <asyncLock>5__2 != null)
						{
							((IDisposable)<asyncLock>5__2).Dispose();
						}
					}
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<asyncLock>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<asyncLock>5__2 = null;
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
		private struct <TransitionHomeAsync>d__188 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PanelInfo home;

			public PanelMgr <>4__this;

			public bool tween;

			private VGame.Core.Pool.PooledObject<List<PanelInfo>> <_children>5__2;

			private VGame.Core.Pool.PooledObject<List<bool>> <_visibles>5__3;

			private bool <revealAfterClose>5__4;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_tasks>5__5;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				try
				{
					BasePanel uIBasePanel = default;
					List<PanelInfo> layerPanelInfoList = default;
					int num2 = default;
					List<PanelInfo> v = default;
					if ((uint)num > 1u)
					{
						uIBasePanel = home.UIBasePanel;
						if (uIBasePanel.WindowSkipOtherCloseTween)
						{
							Log.LogWarning($"{home.Name} 新转场忽略打开选项 {uIBasePanel.WindowOpenOption}");
						}
						layerPanelInfoList = panelMgr.GetLayerPanelInfoList(EPanelLayer.Panel);
						num2 = layerPanelInfoList.IndexOf(home);
						<_children>5__2 = VGame.Core.Pool.ListPool<PanelInfo>.Get(out v);
					}
					try
					{
						List<bool> v2 = default;
						if ((uint)num > 1u)
						{
							<_visibles>5__3 = VGame.Core.Pool.ListPool<bool>.Get(out v2);
						}
						try
						{
							List<ETTask> v3 = default;
							if ((uint)num > 1u)
							{
								bool flag = false;
								for (int num3 = layerPanelInfoList.Count - 1; num3 > num2; num3--)
								{
									PanelInfo panelInfo = layerPanelInfoList[num3];
									BasePanel uIBasePanel2 = panelInfo.UIBasePanel;
									v.Add(panelInfo);
									v2.Add(!flag && uIBasePanel2.ActiveSelf);
									if (uIBasePanel2.ActiveSelf && uIBasePanel2.PanelCoverType == EPanelCoverType.Full)
									{
										flag = true;
									}
								}
								<revealAfterClose>5__4 = !flag || uIBasePanel.TransitionHidePose;
								if (!<revealAfterClose>5__4)
								{
									uIBasePanel.TransitionShow();
								}
								<_tasks>5__5 = VGame.Core.Pool.ListPool<ETTask>.Get(out v3);
							}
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
										goto IL_025d;
									}
									for (int i = 0; i < v.Count; i++)
									{
										PanelInfo panelInfo2 = v[i];
										if (panelInfo2.UIBasePanel is IYIUIBack iYIUIBack)
										{
											iYIUIBack.DoBackHome(home);
										}
										v3.Add(panelMgr.TransitionClosePanelAsync(panelInfo2, tween && v2[i]));
									}
									awaiter = ETTaskHelper.WaitAll(v3).GetAwaiter();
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
								if (<revealAfterClose>5__4 && home.UIBasePanel != null)
								{
									awaiter = home.UIBasePanel.TransitionShowTween().GetAwaiter();
									if (!awaiter.IsCompleted)
									{
										num = (<>1__state = 1);
										<>u__1 = awaiter;
										<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
										return;
									}
									goto IL_025d;
								}
								goto end_IL_0118;
								IL_025d:
								awaiter.GetResult();
								end_IL_0118:;
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)<_tasks>5__5/*cast due to constrained. prefix*/).Dispose();
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)<_visibles>5__3/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)<_children>5__2/*cast due to constrained. prefix*/).Dispose();
						}
					}
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<_children>5__2 = default;
					<_visibles>5__3 = default;
					<_tasks>5__5 = default;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<_children>5__2 = default;
				<_visibles>5__3 = default;
				<_tasks>5__5 = default;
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
		private struct <TransitionOpenBeforeAsync>d__180 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PanelInfo info;

			public PanelMgr <>4__this;

			private VGame.Core.Pool.PooledObject<List<PanelInfo>> <_hides>5__2;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_tasks>5__3;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PanelMgr panelMgr = <>4__this;
				try
				{
					if ((uint)num <= 1u)
					{
						goto IL_0116;
					}
					BasePanel uIBasePanel = info.UIBasePanel;
					if (uIBasePanel.WindowFirstOpen || uIBasePanel.WindowSkipOtherCloseTween || uIBasePanel.WindowBanAwaitOpenTween)
					{
						Log.LogWarning($"{info.Name} 新转场忽略打开选项 {uIBasePanel.WindowOpenOption}");
					}
					List<PanelInfo> layerPanelInfoList = default;
					int num2 = default;
					int frozenStackIndex = default;
					PanelInfo transitionBelow = default;
					BasePanel basePanel = default;
					List<PanelInfo> v = default;
					if (!uIBasePanel.PanelIgnoreBack)
					{
						panelMgr.SetCurPanelNotFull(uIBasePanel.PanelNotFull);
						panelMgr.SetNextPanelNotFull(panelMgr.GetStackNextPanelNotFull(info));
						layerPanelInfoList = panelMgr.GetLayerPanelInfoList(EPanelLayer.Panel);
						num2 = layerPanelInfoList.IndexOf(info);
						frozenStackIndex = panelMgr.GetFrozenStackIndex(layerPanelInfoList);
						transitionBelow = GetTransitionBelow(layerPanelInfoList, num2 - 1, frozenStackIndex);
						basePanel = transitionBelow?.UIBasePanel;
						if (basePanel != null)
						{
							if (basePanel is IYIUIBack iYIUIBack)
							{
								iYIUIBack.DoBackClose(info);
							}
							if (uIBasePanel.PanelCoverType != EPanelCoverType.Full && basePanel.TransitionEnabled && basePanel.StackOption != EPanelStackOption.None)
							{
								<_hides>5__2 = VGame.Core.Pool.ListPool<PanelInfo>.Get(out v);
								goto IL_0116;
							}
						}
					}
					goto end_IL_000e;
					IL_0116:
					try
					{
						ETTask awaiter;
						if (num == 0)
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0229;
						}
						List<ETTask> v2 = default;
						if (num != 1)
						{
							v.Add(transitionBelow);
							if ((basePanel.TransitionOpening || basePanel.TransitionHidePose) && !basePanel.PanelIgnoreBack)
							{
								int num3 = num2 - 2;
								while (num3 >= frozenStackIndex && num3 >= 0)
								{
									PanelInfo panelInfo = layerPanelInfoList[num3];
									if (!IsTransitionPanel(panelInfo) || !panelInfo.UIBasePanel.ActiveSelf)
									{
										break;
									}
									BasePanel uIBasePanel2 = panelInfo.UIBasePanel;
									bool num4 = uIBasePanel2.TransitionOpening || uIBasePanel2.TransitionHidePose;
									if (!uIBasePanel2.TransitionHidePose && uIBasePanel2.StackOption != EPanelStackOption.None)
									{
										v.Add(panelInfo);
									}
									if (!num4 || uIBasePanel2.PanelIgnoreBack)
									{
										break;
									}
									num3--;
								}
							}
							if (v.Count == 1)
							{
								awaiter = panelMgr.TransitionHideBelowAsync(transitionBelow).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (<>1__state = 0);
									<>u__1 = awaiter;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_0229;
							}
							<_tasks>5__3 = VGame.Core.Pool.ListPool<ETTask>.Get(out v2);
						}
						try
						{
							if (num != 1)
							{
								for (int i = 0; i < v.Count; i++)
								{
									v2.Add(panelMgr.TransitionHideBelowAsync(v[i]));
								}
								awaiter = ETTaskHelper.WaitAll(v2).GetAwaiter();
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
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)<_tasks>5__3/*cast due to constrained. prefix*/).Dispose();
							}
						}
						goto end_IL_0116;
						IL_0229:
						awaiter.GetResult();
						end_IL_0116:;
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)<_hides>5__2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<_hides>5__2 = default;
					<_tasks>5__3 = default;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<_hides>5__2 = default;
				<_tasks>5__3 = default;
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

		private int m_FitWidth;

		private int m_FitHeight;

		private bool m_FitPending;

		private const int AspectRatioMaskSortingOrder = -1000;

		private GameObject m_LayerBlock;

		private int m_LastCountDownGuid;

		private float m_LastRecoverOptionTime;

		private HashSet<int> m_AllForeverBlockCode = new HashSet<int>();

		private HashSet<int> m_AllHandoverBlockCode = new HashSet<int>();

		private Dictionary<string, PanelInfo> m_PanelCfgMap = new Dictionary<string, PanelInfo>();

		private GameObject panelLayerBGObj;

		private UIStateBinder uIStateBinder;

		private bool curPanelNotFull;

		private bool nextPanelNotFull;

		private HashSet<int> openCodeHash = new HashSet<int>();

		public GameObject UIRoot;

		public RectTransform UILayerRoot;

		public RectTransform UIPoolRoot;

		public Camera UICamera;

		public Canvas UICanvas;

		public const int DesignScreenWidth = 1920;

		public const int DesignScreenHeight = 1080;

		public const float DesignScreenWidth_F = 1920f;

		public const float DesignScreenHeight_F = 1080f;

		public const int RootPosOffset = 1000;

		public const int LayerDistance = 1000;

		public const int PanelsInterval = 20;

		public const string UIRootName = "YIUIRoot";

		public const string UICanvasName = "YIUICanvas";

		public const string UIRootLoadPath = "VGameUI/Common/Prefabs/YIUIRoot.prefab";

		public const string UILayerRootName = "YIUILayerRoot";

		public const string UIPoolRootName = "YIUIPoolRoot";

		private Dictionary<EPanelLayer, Dictionary<RectTransform, List<PanelInfo>>> m_AllPanelLayer = new Dictionary<EPanelLayer, Dictionary<RectTransform, List<PanelInfo>>>();

		private RectTransform m_UICache;

		private RectTransform m_UIPanel;

		private FrozonStackSnapshot _frozenStackSnapshot;

		private static readonly HashSet<string> _usingPerspectiveKey = new HashSet<string>();

		public static bool BindInit { get; private set; }

		public YIUIAsyncObjectPoolManager AsyncPoolMgr { get; private set; }

		public bool IsForeverBlock
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1316))
				{
					return WrappersManagerImpl.GetPatch(1316).__Gen_Wrap_21(this);
				}
				if (m_AllForeverBlockCode.Count < 1)
				{
					return m_AllHandoverBlockCode.Count >= 1;
				}
				return true;
			}
		}

		public bool LayerBlockActiveSelf
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2120))
				{
					return WrappersManagerImpl.GetPatch(2120).__Gen_Wrap_21(this);
				}
				return m_LayerBlock.activeSelf;
			}
		}

		public bool CanLayerBlockOption
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2121))
				{
					return WrappersManagerImpl.GetPatch(2121).__Gen_Wrap_21(this);
				}
				return !LayerBlockActiveSelf;
			}
		}

		public float LastRecoverOptionTime
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2122))
				{
					return WrappersManagerImpl.GetPatch(2122).__Gen_Wrap_15(this);
				}
				return m_LastRecoverOptionTime;
			}
		}

		public RectTransform UICache
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1639))
				{
					return WrappersManagerImpl.GetPatch(1639).__Gen_Wrap_14(this);
				}
				if (m_UICache == null)
				{
					m_UICache = GetLayerRect(EPanelLayer.Cache);
				}
				return m_UICache;
			}
		}

		public RectTransform UIPanel
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2160))
				{
					return WrappersManagerImpl.GetPatch(2160).__Gen_Wrap_14(this);
				}
				if (m_UIPanel == null)
				{
					m_UIPanel = GetLayerRect(EPanelLayer.Panel);
				}
				return m_UIPanel;
			}
		}

		public static event Action OnFitFinished;

		[AsyncStateMachine(typeof(<MgrAsyncInit>d__14))]
		protected override ETTask<bool> MgrAsyncInit()
		{
			if (WrappersManagerImpl.IsPatched(2083))
			{
				return WrappersManagerImpl.GetPatch(2083).__Gen_Wrap_331(this);
			}
			<MgrAsyncInit>d__14 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public static void GetMatchScreenSize(out int width, out int height)
		{
			if (WrappersManagerImpl.IsPatched(1649))
			{
				WrappersManagerImpl.GetPatch(1649).__Gen_Wrap_302(out width, out height);
				return;
			}
			width = Screen.width;
			height = Screen.height;
		}

		public void RequestRefit()
		{
			if (WrappersManagerImpl.IsPatched(1646))
			{
				WrappersManagerImpl.GetPatch(1646).__Gen_Wrap_11(this);
				return;
			}
			Log.LogInfo(ZString.Format("[UIFit] RequestRefit pending={0} screen={1}x{2}", m_FitPending, Screen.width, Screen.height));
			if (!m_FitPending)
			{
				m_FitPending = true;
				FitNextFrame().Coroutine();
			}
		}

		[AsyncStateMachine(typeof(<FitNextFrame>d__17))]
		private ETTask FitNextFrame()
		{
			if (WrappersManagerImpl.IsPatched(1647))
			{
				return WrappersManagerImpl.GetPatch(1647).__Gen_Wrap_265(this);
			}
			<FitNextFrame>d__17 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private void LogFitResult(int screenWidth, int screenHeight)
		{
			if (WrappersManagerImpl.IsPatched(1653))
			{
				WrappersManagerImpl.GetPatch(1653).__Gen_Wrap_303(this, screenWidth, screenHeight);
				return;
			}
			CanvasScaler component = UICanvas.GetComponent<CanvasScaler>();
			string arg = ((UICamera != null) ? UICamera.rect.ToString("F2") : "null");
			Camera main = Camera.main;
			string arg2 = ((main != null) ? main.rect.ToString("F2") : "null");
			Display main2 = Display.main;
			int arg3 = main2?.systemWidth ?? 0;
			int arg4 = main2?.systemHeight ?? 0;
			Log.LogInfo(ZString.Format("[UIFit] 适配完成 screen={0}x{1} physical={2}x{3} canvas={4} uiMatch={5} uiCamRect={6} mainCamRect={7} panels:{8}", screenWidth, screenHeight, arg3, arg4, UICanvas.GetComponent<RectTransform>().sizeDelta.ToString("F0"), (component != null) ? component.matchWidthOrHeight : (-1f), arg, arg2, CollectPanelFitInfo()));
		}

		private string CollectPanelFitInfo()
		{
			if (WrappersManagerImpl.IsPatched(1654))
			{
				return WrappersManagerImpl.GetPatch(1654).__Gen_Wrap_229(this);
			}
			using Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
			Canvas[] componentsInChildren = UILayerRoot.GetComponentsInChildren<Canvas>(includeInactive: true);
			foreach (Canvas canvas in componentsInChildren)
			{
				if (!(canvas == null) && canvas.isRootCanvas)
				{
					CanvasScaler component = canvas.GetComponent<CanvasScaler>();
					RectTransform component2 = canvas.GetComponent<RectTransform>();
					utf16ValueStringBuilder.Append(' ');
					utf16ValueStringBuilder.Append(canvas.gameObject.name);
					utf16ValueStringBuilder.Append('=');
					utf16ValueStringBuilder.Append((component != null) ? component.matchWidthOrHeight : (-1f));
					utf16ValueStringBuilder.Append('(');
					utf16ValueStringBuilder.Append(component2.sizeDelta.ToString("F0"));
					utf16ValueStringBuilder.Append('@');
					utf16ValueStringBuilder.Append(component2.anchoredPosition.ToString("F0"));
					utf16ValueStringBuilder.Append(')');
				}
			}
			return utf16ValueStringBuilder.ToString();
		}

		protected override void OnDispose()
		{
			if (WrappersManagerImpl.IsPatched(2096))
			{
				WrappersManagerImpl.GetPatch(2096).__Gen_Wrap_11(this);
				return;
			}
			OnFitFinished = null;
			DisposeAsyncObjectPool();
			ResetRoot();
			OnBlockDispose();
		}

		private void InitAsyncObjectPool()
		{
			if (WrappersManagerImpl.IsPatched(2091))
			{
				WrappersManagerImpl.GetPatch(2091).__Gen_Wrap_11(this);
			}
			else if (AsyncPoolMgr == null || AsyncPoolMgr.IsDisposed)
			{
				AsyncPoolMgr = new YIUIAsyncObjectPoolManager(UIPoolRoot);
			}
		}

		private void DisposeAsyncObjectPool()
		{
			if (WrappersManagerImpl.IsPatched(2097))
			{
				WrappersManagerImpl.GetPatch(2097).__Gen_Wrap_11(this);
				return;
			}
			YIUIAsyncObjectPoolManager asyncPoolMgr = AsyncPoolMgr;
			AsyncPoolMgr = null;
			asyncPoolMgr?.Dispose();
		}

		public bool ActiveSelf(string panelName)
		{
			if (WrappersManagerImpl.IsPatched(2107))
			{
				return WrappersManagerImpl.GetPatch(2107).__Gen_Wrap_226(this, panelName);
			}
			return GetPanelInfo(panelName)?.ActiveSelf ?? false;
		}

		public bool ActiveSelf<T>() where T : BasePanel
		{
			return GetPanelInfo<T>()?.ActiveSelf ?? false;
		}

		public bool ActiveSelfView(string panelName, string viewName)
		{
			if (WrappersManagerImpl.IsPatched(2108))
			{
				return WrappersManagerImpl.GetPatch(2108).__Gen_Wrap_371(this, panelName, viewName);
			}
			PanelInfo panelInfo = GetPanelInfo(panelName);
			if (panelInfo == null)
			{
				return false;
			}
			if (panelInfo.UIBasePanel == null)
			{
				return false;
			}
			var (flag, baseView) = panelInfo.UIBasePanel.ExistView(viewName);
			if (!flag)
			{
				return false;
			}
			return baseView.ActiveSelf;
		}

		public bool ActiveSelfView<TPanel, TView>() where TPanel : BasePanel where TView : BaseView
		{
			PanelInfo panelInfo = GetPanelInfo<TPanel>();
			if (panelInfo == null)
			{
				return false;
			}
			if (panelInfo.UIBasePanel == null)
			{
				return false;
			}
			var (flag, baseView) = panelInfo.UIBasePanel.ExistView<TView>();
			if (!flag)
			{
				return false;
			}
			return baseView.ActiveSelf;
		}

		public bool ActiveSelfViewByViewName<TPanel>(string viewName) where TPanel : BasePanel
		{
			PanelInfo panelInfo = GetPanelInfo<TPanel>();
			if (panelInfo == null)
			{
				return false;
			}
			if (panelInfo.UIBasePanel == null)
			{
				return false;
			}
			var (flag, baseView) = panelInfo.UIBasePanel.ExistView(viewName);
			if (!flag)
			{
				return false;
			}
			return baseView.ActiveSelf;
		}

		public bool ActiveSelfViewByPanelName<TView>(string panelName) where TView : BaseView
		{
			PanelInfo panelInfo = GetPanelInfo(panelName);
			if (panelInfo == null)
			{
				return false;
			}
			if (panelInfo.UIBasePanel == null)
			{
				return false;
			}
			var (flag, baseView) = panelInfo.UIBasePanel.ExistView<TView>();
			if (!flag)
			{
				return false;
			}
			return baseView.ActiveSelf;
		}

		private void RefreshLayerSortingOrder(EPanelLayer panelLayer)
		{
			if (WrappersManagerImpl.IsPatched(1898))
			{
				WrappersManagerImpl.GetPatch(1898).__Gen_Wrap_348(this, panelLayer);
				return;
			}
			List<PanelInfo> layerPanelInfoList = GetLayerPanelInfoList(panelLayer);
			if (layerPanelInfoList == null)
			{
				return;
			}
			for (int num = layerPanelInfoList.Count - 1; num >= 0; num--)
			{
				BasePanel uIBasePanel = layerPanelInfoList[num].UIBasePanel;
				if (uIBasePanel != null)
				{
					int num2 = 1000 * (int)(8 - uIBasePanel.Layer) + num * 20;
					if (num2 != uIBasePanel.LastSortingOrder)
					{
						uIBasePanel.LastSortingOrder = num2;
						uIBasePanel.ApplySortingOrder(num2);
					}
				}
			}
		}

		private void AddUI(PanelInfo panelInfo)
		{
			if (WrappersManagerImpl.IsPatched(1956))
			{
				WrappersManagerImpl.GetPatch(1956).__Gen_Wrap_12(this, panelInfo);
				return;
			}
			BasePanel uIBasePanel = panelInfo.UIBasePanel;
			EPanelLayer ePanelLayer = uIBasePanel.Layer;
			int priority = uIBasePanel.Priority;
			RectTransform ownerRectTransform = uIBasePanel.OwnerRectTransform;
			RectTransform layerRect = GetLayerRect(ePanelLayer);
			if (layerRect == null)
			{
				ePanelLayer = EPanelLayer.Bottom;
				layerRect = GetLayerRect(ePanelLayer);
				UnityEngine.Debug.LogError($"没有找到这个UILayer {ePanelLayer}  强制修改为使用最低层 请检查");
			}
			bool flag = true;
			List<PanelInfo> layerPanelInfoList = GetLayerPanelInfoList(ePanelLayer);
			if (layerPanelInfoList.Remove(panelInfo))
			{
				ownerRectTransform.SetParent(UILayerRoot);
			}
			for (int num = layerPanelInfoList.Count - 1; num >= 0; num--)
			{
				int num2 = layerPanelInfoList[num].UIBasePanel?.Priority ?? 0;
				if (num == layerPanelInfoList.Count - 1 && priority >= num2)
				{
					break;
				}
				if (priority >= num2)
				{
					layerPanelInfoList.Insert(num + 1, panelInfo);
					ownerRectTransform.SetParent(layerRect);
					ownerRectTransform.SetSiblingIndex(num + 1);
					flag = false;
					break;
				}
				if (num <= 0)
				{
					layerPanelInfoList.Insert(0, panelInfo);
					ownerRectTransform.SetParent(layerRect);
					ownerRectTransform.SetSiblingIndex(0);
					flag = false;
					break;
				}
			}
			if (flag)
			{
				layerPanelInfoList.Add(panelInfo);
				ownerRectTransform.SetParent(layerRect);
				ownerRectTransform.SetAsLastSibling();
			}
			RefreshLayerSortingOrder(ePanelLayer);
			ownerRectTransform.ResetToFullScreen();
			ownerRectTransform.ResetLocalPosAndRot();
			panelInfo.UIBasePanel.StopCountDownDestroyPanel();
		}

		private void RemoveUI(PanelInfo panelInfo, bool destroyImmediately = false)
		{
			if (WrappersManagerImpl.IsPatched(1894))
			{
				WrappersManagerImpl.GetPatch(1894).__Gen_Wrap_24(this, panelInfo, destroyImmediately);
				return;
			}
			if (panelInfo.UIBasePanel == null)
			{
				UnityEngine.Debug.LogError("无法移除一个null panelInfo 数据 " + panelInfo.ResName);
				return;
			}
			BasePanel uIBasePanel = panelInfo.UIBasePanel;
			bool panelForeverCache = uIBasePanel.PanelForeverCache;
			bool panelTimeCache = uIBasePanel.PanelTimeCache;
			EPanelLayer layer = uIBasePanel.Layer;
			RemoveLayerPanelInfo(layer, panelInfo);
			RefreshLayerSortingOrder(layer);
			if (!destroyImmediately && (panelForeverCache | panelTimeCache))
			{
				RectTransform layerRect = GetLayerRect(EPanelLayer.Cache);
				RectTransform ownerRectTransform = uIBasePanel.OwnerRectTransform;
				if ((bool)ownerRectTransform)
				{
					ownerRectTransform.SetParent(layerRect, worldPositionStays: true);
					uIBasePanel.SetActive(value: false);
				}
				if (panelTimeCache && !panelForeverCache)
				{
					uIBasePanel.CacheTimeCountDownDestroyPanel();
				}
			}
			else
			{
				uIBasePanel.StopCountDownDestroyPanel();
				UnityEngine.Object.Destroy(uIBasePanel.OwnerGameObject);
				panelInfo.Reset(null);
			}
		}

		internal void RemoveUIReset(string panelName)
		{
			if (WrappersManagerImpl.IsPatched(1904))
			{
				WrappersManagerImpl.GetPatch(1904).__Gen_Wrap_12(this, panelName);
			}
			else
			{
				GetPanelInfo(panelName)?.Reset(null);
			}
		}

		private void InitAspectRatioMask()
		{
			if (WrappersManagerImpl.IsPatched(2089))
			{
				WrappersManagerImpl.GetPatch(2089).__Gen_Wrap_11(this);
				return;
			}
			GameObject gameObject = new GameObject("AspectRatioMask")
			{
				layer = LayerMask.NameToLayer("UI")
			};
			RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
			rectTransform.SetParent(UILayerRoot, worldPositionStays: false);
			rectTransform.ResetToFullScreen();
			Canvas canvas = gameObject.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceCamera;
			canvas.worldCamera = UICamera;
			canvas.sortingOrder = -1000;
			canvas.vertexColorAlwaysGammaSpace = true;
			gameObject.AddComponent<AspectRatioMask>();
		}

		[AsyncStateMachine(typeof(<AddUICloseElse>d__35))]
		private ETTask AddUICloseElse(PanelInfo info)
		{
			if (WrappersManagerImpl.IsPatched(1974))
			{
				return WrappersManagerImpl.GetPatch(1974).__Gen_Wrap_275(this, info);
			}
			<AddUICloseElse>d__35 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.info = info;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private void NotifyPreBackAdd(PanelInfo info)
		{
			if (WrappersManagerImpl.IsPatched(1914))
			{
				WrappersManagerImpl.GetPatch(1914).__Gen_Wrap_12(this, info);
				return;
			}
			BasePanel uIBasePanel = info.UIBasePanel;
			if (uIBasePanel == null || uIBasePanel.Layer != EPanelLayer.Panel || info.UIBasePanel.PanelIgnoreBack)
			{
				return;
			}
			List<PanelInfo> layerPanelInfoList = GetLayerPanelInfoList(EPanelLayer.Panel);
			int num = layerPanelInfoList.IndexOf(info);
			int frozenStackIndex = GetFrozenStackIndex(layerPanelInfoList);
			for (int num2 = num; num2 >= frozenStackIndex; num2--)
			{
				PanelInfo panelInfo = layerPanelInfoList[num2];
				if (panelInfo != info && panelInfo.UIBasePanel.StackOption != EPanelStackOption.Omit)
				{
					if (panelInfo.UIBasePanel is IYIUIPreBack iYIUIPreBack)
					{
						iYIUIPreBack.DoPreBackAdd(info);
					}
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<RemoveUIAddElse>d__37))]
		private ETTask RemoveUIAddElse(PanelInfo info)
		{
			if (WrappersManagerImpl.IsPatched(1915))
			{
				return WrappersManagerImpl.GetPatch(1915).__Gen_Wrap_275(this, info);
			}
			<RemoveUIAddElse>d__37 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.info = info;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<RemoveUIToHome>d__38))]
		private ETTask RemoveUIToHome(PanelInfo home, bool tween = true, bool stopAtHome = true)
		{
			if (WrappersManagerImpl.IsPatched(1938))
			{
				return WrappersManagerImpl.GetPatch(1938).__Gen_Wrap_355(this, home, tween, stopAtHome);
			}
			<RemoveUIToHome>d__38 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.home = home;
			stateMachine.tween = tween;
			stateMachine.stopAtHome = stopAtHome;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<ClearPanelStack>d__39))]
		private ETTask ClearPanelStack(bool tween = true)
		{
			if (WrappersManagerImpl.IsPatched(2006))
			{
				return WrappersManagerImpl.GetPatch(2006).__Gen_Wrap_330(this, tween);
			}
			<ClearPanelStack>d__39 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.tween = tween;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private void OnBlockDispose()
		{
			if (WrappersManagerImpl.IsPatched(2103))
			{
				WrappersManagerImpl.GetPatch(2103).__Gen_Wrap_11(this);
			}
			else
			{
				RemoveLastCountDown();
			}
		}

		private void RemoveLastCountDown()
		{
			if (WrappersManagerImpl.IsPatched(2104))
			{
				WrappersManagerImpl.GetPatch(2104).__Gen_Wrap_11(this);
			}
			else
			{
				Singleton<CountDownMgr>.Inst?.Remove(ref m_LastCountDownGuid);
			}
		}

		private void InitAddUIBlock()
		{
			if (WrappersManagerImpl.IsPatched(2088))
			{
				WrappersManagerImpl.GetPatch(2088).__Gen_Wrap_11(this);
				return;
			}
			m_LayerBlock = new GameObject("LayerBlock");
			RectTransform rectTransform = m_LayerBlock.AddComponent<RectTransform>();
			m_LayerBlock.AddComponent<CanvasRenderer>();
			m_LayerBlock.AddComponent<UIBlock>();
			Canvas orAddComponent = m_LayerBlock.GetOrAddComponent<Canvas>();
			int sortingOrder = 8000;
			orAddComponent.sortingOrder = sortingOrder;
			orAddComponent.renderMode = RenderMode.ScreenSpaceCamera;
			orAddComponent.worldCamera = UICamera;
			orAddComponent.vertexColorAlwaysGammaSpace = true;
			GraphicRaycaster orAddComponent2 = m_LayerBlock.GetOrAddComponent<GraphicRaycaster>();
			orAddComponent2.ignoreReversedGraphics = true;
			orAddComponent2.blockingObjects = GraphicRaycaster.BlockingObjects.None;
			orAddComponent2.blockingMask = LayerMask.GetMask("UI");
			rectTransform.SetParent(UILayerRoot);
			rectTransform.SetSiblingIndex(UILayerRoot.childCount - 2);
			rectTransform.ResetToFullScreen();
			SetLayerBlockOption(value: true);
		}

		private void SetLayerBlockOption(bool value)
		{
			if (WrappersManagerImpl.IsPatched(1308))
			{
				WrappersManagerImpl.GetPatch(1308).__Gen_Wrap_22(this, value);
			}
			else
			{
				m_LayerBlock.SetActive(!value);
			}
		}

		private void RecoverLayerOptionAll()
		{
			if (WrappersManagerImpl.IsPatched(2109))
			{
				WrappersManagerImpl.GetPatch(2109).__Gen_Wrap_11(this);
				return;
			}
			SetLayerBlockOption(value: true);
			m_LastRecoverOptionTime = 0f;
			m_AllForeverBlockCode.Clear();
			m_AllHandoverBlockCode.Clear();
			RemoveLastCountDown();
		}

		private void BanLayerOptionCountDown(float time)
		{
			if (WrappersManagerImpl.IsPatched(2110))
			{
				WrappersManagerImpl.GetPatch(2110).__Gen_Wrap_16(this, time);
				return;
			}
			SetLayerBlockOption(value: false);
			float num = Time.realtimeSinceStartup + time;
			if (num > m_LastRecoverOptionTime)
			{
				m_LastRecoverOptionTime = num;
				RemoveLastCountDown();
				Singleton<CountDownMgr>.Inst?.Add(ref m_LastCountDownGuid, time, OnCountDownLayerOption);
			}
		}

		private void OnCountDownLayerOption(double residuetime, double elapsetime, double totaltime)
		{
			if (WrappersManagerImpl.IsPatched(2111))
			{
				WrappersManagerImpl.GetPatch(2111).__Gen_Wrap_372(this, residuetime, elapsetime, totaltime);
			}
			else if (residuetime <= 0.0)
			{
				m_LastCountDownGuid = 0;
				if (!IsForeverBlock)
				{
					SetLayerBlockOption(value: true);
				}
			}
		}

		public int BanLayerOptionForever()
		{
			if (WrappersManagerImpl.IsPatched(1824))
			{
				return WrappersManagerImpl.GetPatch(1824).__Gen_Wrap_88(this);
			}
			return BanLayerOptionCore(m_AllForeverBlockCode);
		}

		public void RecoverLayerOptionForever(int code)
		{
			if (WrappersManagerImpl.IsPatched(1830))
			{
				WrappersManagerImpl.GetPatch(1830).__Gen_Wrap_18(this, code);
			}
			else
			{
				RecoverLayerOptionCore(m_AllForeverBlockCode, code);
			}
		}

		public int BanLayerOptionHandover()
		{
			if (WrappersManagerImpl.IsPatched(1306))
			{
				return WrappersManagerImpl.GetPatch(1306).__Gen_Wrap_88(this);
			}
			return BanLayerOptionCore(m_AllHandoverBlockCode);
		}

		public void RecoverLayerOptionHandover(int code)
		{
			if (WrappersManagerImpl.IsPatched(1313))
			{
				WrappersManagerImpl.GetPatch(1313).__Gen_Wrap_18(this, code);
			}
			else
			{
				RecoverLayerOptionCore(m_AllHandoverBlockCode, code);
			}
		}

		private int BanLayerOptionCore(HashSet<int> codes)
		{
			if (WrappersManagerImpl.IsPatched(1307))
			{
				return WrappersManagerImpl.GetPatch(1307).__Gen_Wrap_53(this, codes);
			}
			SetLayerBlockOption(value: false);
			int guid = IDHelper.GetGuid();
			codes.Add(guid);
			return guid;
		}

		private void RecoverLayerOptionCore(HashSet<int> codes, int code)
		{
			if (WrappersManagerImpl.IsPatched(1314))
			{
				WrappersManagerImpl.GetPatch(1314).__Gen_Wrap_184(this, codes, code);
			}
			else if (codes.Remove(code))
			{
				TryRecoverLayerOption();
			}
		}

		public int[] CaptureHandoverBlockCodes()
		{
			if (WrappersManagerImpl.IsPatched(1826))
			{
				return WrappersManagerImpl.GetPatch(1826).__Gen_Wrap_336(this);
			}
			if (m_AllHandoverBlockCode.Count == 0)
			{
				return Array.Empty<int>();
			}
			int[] array = new int[m_AllHandoverBlockCode.Count];
			m_AllHandoverBlockCode.CopyTo(array);
			return array;
		}

		public void RecoverHandoverBlockCodes(int[] codes)
		{
			if (WrappersManagerImpl.IsPatched(1831))
			{
				WrappersManagerImpl.GetPatch(1831).__Gen_Wrap_12(this, codes);
			}
			else if (codes != null && codes.Length != 0)
			{
				foreach (int item in codes)
				{
					m_AllHandoverBlockCode.Remove(item);
				}
				TryRecoverLayerOption();
			}
		}

		private void TryRecoverLayerOption()
		{
			if (WrappersManagerImpl.IsPatched(1315))
			{
				WrappersManagerImpl.GetPatch(1315).__Gen_Wrap_11(this);
			}
			else if (!IsForeverBlock && m_LastCountDownGuid == 0)
			{
				SetLayerBlockOption(value: true);
			}
		}

		public float GetLastRecoverOptionResidueTime()
		{
			if (WrappersManagerImpl.IsPatched(2123))
			{
				return WrappersManagerImpl.GetPatch(2123).__Gen_Wrap_15(this);
			}
			if (CanLayerBlockOption)
			{
				return 0f;
			}
			return LastRecoverOptionTime - Time.unscaledTime;
		}

		public void BanLayerOption(float time = 1f)
		{
			if (WrappersManagerImpl.IsPatched(2124))
			{
				WrappersManagerImpl.GetPatch(2124).__Gen_Wrap_16(this, time);
			}
			else
			{
				BanLayerOptionCountDown(time);
			}
		}

		public void RecoverLayerOption()
		{
			if (WrappersManagerImpl.IsPatched(2125))
			{
				WrappersManagerImpl.GetPatch(2125).__Gen_Wrap_11(this);
			}
			else
			{
				RecoverLayerOptionAll();
			}
		}

		public PanelInfo GetTopPanel(EPanelLayer layer = EPanelLayer.Any, EPanelOption ignoreOption = EPanelOption.None)
		{
			if (WrappersManagerImpl.IsPatched(2126))
			{
				return WrappersManagerImpl.GetPatch(2126).__Gen_Wrap_376(this, layer, ignoreOption);
			}
			int num = 7;
			for (int i = 0; i < num; i++)
			{
				EPanelLayer ePanelLayer = (EPanelLayer)i;
				if (layer != EPanelLayer.Any && ePanelLayer != layer)
				{
					continue;
				}
				foreach (PanelInfo layerPanelInfo in GetLayerPanelInfoList(ePanelLayer))
				{
					if (!layerPanelInfo.UIBasePanel.PanelDisClose && (ignoreOption == EPanelOption.None || (layerPanelInfo.UIBasePanel.PanelOption & ignoreOption) == 0) && (layer == EPanelLayer.Any || layerPanelInfo.UIBasePanel.Layer == layer))
					{
						return layerPanelInfo;
					}
				}
			}
			return null;
		}

		[AsyncStateMachine(typeof(<CloseLayerTopPanelAsync>d__73))]
		public ETTask<bool> CloseLayerTopPanelAsync(EPanelLayer layer, EPanelOption ignoreOption = EPanelOption.None, EWindowCloseOption closeOption = EWindowCloseOption.None)
		{
			if (WrappersManagerImpl.IsPatched(2127))
			{
				return WrappersManagerImpl.GetPatch(2127).__Gen_Wrap_377(this, layer, ignoreOption, closeOption);
			}
			<CloseLayerTopPanelAsync>d__73 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>4__this = this;
			stateMachine.layer = layer;
			stateMachine.ignoreOption = ignoreOption;
			stateMachine.closeOption = closeOption;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public void CloseLayerTopPanel(EPanelLayer layer, EPanelOption ignoreOption = EPanelOption.None, EWindowCloseOption closeOption = EWindowCloseOption.None)
		{
			if (WrappersManagerImpl.IsPatched(2130))
			{
				WrappersManagerImpl.GetPatch(2130).__Gen_Wrap_378(this, layer, ignoreOption, closeOption);
			}
			else
			{
				CloseLayerTopPanelAsync(layer, ignoreOption, closeOption).Coroutine();
			}
		}

		[AsyncStateMachine(typeof(<CloseTopPanelAsync>d__75))]
		public ETTask<bool> CloseTopPanelAsync(EPanelOption ignoreOption = EPanelOption.None, EWindowCloseOption closeOption = EWindowCloseOption.None)
		{
			if (WrappersManagerImpl.IsPatched(2131))
			{
				return WrappersManagerImpl.GetPatch(2131).__Gen_Wrap_379(this, ignoreOption, closeOption);
			}
			<CloseTopPanelAsync>d__75 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>4__this = this;
			stateMachine.ignoreOption = ignoreOption;
			stateMachine.closeOption = closeOption;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public void CloseTopPanel(EPanelOption ignoreOption = EPanelOption.None, EWindowCloseOption closeOption = EWindowCloseOption.None)
		{
			if (WrappersManagerImpl.IsPatched(2134))
			{
				WrappersManagerImpl.GetPatch(2134).__Gen_Wrap_380(this, ignoreOption, closeOption);
			}
			else
			{
				CloseTopPanelAsync(ignoreOption, closeOption).Coroutine();
			}
		}

		[AsyncStateMachine(typeof(<PlayClosePanelTween>d__77))]
		public ETTask PlayClosePanelTween(string panelName)
		{
			if (WrappersManagerImpl.IsPatched(2135))
			{
				return WrappersManagerImpl.GetPatch(2135).__Gen_Wrap_275(this, panelName);
			}
			<PlayClosePanelTween>d__77 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.panelName = panelName;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<ClosePanelAsync>d__78))]
		public ETTask ClosePanelAsync(string panelName, bool tween = true, bool ignoreElse = false, EWindowCloseOption closeOption = EWindowCloseOption.None)
		{
			if (WrappersManagerImpl.IsPatched(1857))
			{
				return WrappersManagerImpl.GetPatch(1857).__Gen_Wrap_351(this, panelName, tween, ignoreElse, closeOption);
			}
			<ClosePanelAsync>d__78 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.panelName = panelName;
			stateMachine.tween = tween;
			stateMachine.ignoreElse = ignoreElse;
			stateMachine.closeOption = closeOption;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public void ClosePanel(string panelName, bool tween = true, bool ignoreElse = false, EWindowCloseOption closeOption = EWindowCloseOption.None)
		{
			if (WrappersManagerImpl.IsPatched(1940))
			{
				WrappersManagerImpl.GetPatch(1940).__Gen_Wrap_354(this, panelName, tween, ignoreElse, closeOption);
			}
			else
			{
				ClosePanelAsync(panelName, tween, ignoreElse, closeOption).Coroutine();
			}
		}

		public void CloseAllPanel()
		{
			if (WrappersManagerImpl.IsPatched(2139))
			{
				WrappersManagerImpl.GetPatch(2139).__Gen_Wrap_11(this);
				return;
			}
			PanelInfo[] array = m_PanelCfgMap.Values.ToArray();
			for (int num = array.Length - 1; num >= 0; num--)
			{
				if (array[num] != null && array[num].UIBasePanel != null)
				{
					PanelInfo panelInfo = array[num];
					if (!panelInfo.UIBasePanel.PanelForeverCache && !panelInfo.UIBasePanel.PanelDisClose)
					{
						ClosePanel(panelInfo.Name, tween: false, ignoreElse: true);
					}
				}
			}
		}

		public void CloseAllPanelExceptOne(string panelName)
		{
			if (WrappersManagerImpl.IsPatched(2140))
			{
				WrappersManagerImpl.GetPatch(2140).__Gen_Wrap_12(this, panelName);
				return;
			}
			PanelInfo[] array = m_PanelCfgMap.Values.ToArray();
			for (int num = array.Length - 1; num >= 0; num--)
			{
				if (array[num] != null && array[num].UIBasePanel != null)
				{
					PanelInfo panelInfo = array[num];
					if (!panelInfo.UIBasePanel.PanelForeverCache && !panelInfo.UIBasePanel.PanelDisClose && !(panelInfo.Name == panelName))
					{
						ClosePanel(panelInfo.Name, tween: false, ignoreElse: true);
					}
				}
			}
		}

		public async ETTask ClosePanelAsync<T>(bool tween = true, bool ignoreElse = false, EWindowCloseOption closeOption = EWindowCloseOption.None) where T : BasePanel
		{
			await ClosePanelAsync(GetPanelName<T>(), tween, ignoreElse, closeOption);
		}

		public void ClosePanel<T>(bool tween = true, bool ignoreElse = false, EWindowCloseOption closeOption = EWindowCloseOption.None) where T : BasePanel
		{
			ClosePanelAsync(GetPanelName<T>(), tween, ignoreElse, closeOption).Coroutine();
		}

		public void DestroyAllCachePanel()
		{
			if (WrappersManagerImpl.IsPatched(2141))
			{
				WrappersManagerImpl.GetPatch(2141).__Gen_Wrap_11(this);
				return;
			}
			PanelInfo[] array = m_PanelCfgMap.Values.ToArray();
			for (int num = array.Length - 1; num >= 0; num--)
			{
				if (array[num] != null && array[num].UIBasePanel != null)
				{
					PanelInfo panelInfo = array[num];
					BasePanel uIBasePanel = panelInfo.UIBasePanel;
					if (uIBasePanel.IsCachePanel && !uIBasePanel.PanelForeverCache)
					{
						UnityEngine.Object.Destroy(uIBasePanel.OwnerGameObject);
						panelInfo.Reset(null);
					}
				}
			}
		}

		[AsyncStateMachine(typeof(<HomePanel>d__85))]
		public ETTask HomePanel(string homeName, bool tween = true)
		{
			if (WrappersManagerImpl.IsPatched(1928))
			{
				return WrappersManagerImpl.GetPatch(1928).__Gen_Wrap_333(this, homeName, tween);
			}
			<HomePanel>d__85 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.homeName = homeName;
			stateMachine.tween = tween;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public async ETTask HomePanel<T>(bool tween = true)
		{
			await HomePanel(typeof(T).Name, tween);
		}

		public bool IsPanelInLayer<T>(EPanelLayer layer) where T : BasePanel
		{
			return IsPanelInLayer(GetPanelName<T>(), layer);
		}

		[IDTag(1)]
		public bool IsPanelInLayer(string panelName, EPanelLayer layer)
		{
			if (WrappersManagerImpl.IsPatched(2142))
			{
				return WrappersManagerImpl.GetPatch(2142).__Gen_Wrap_353(this, panelName, layer);
			}
			if (!m_PanelCfgMap.TryGetValue(panelName, out var value))
			{
				return false;
			}
			return IsPanelInLayer(value, layer);
		}

		[IDTag(0)]
		private bool IsPanelInLayer(PanelInfo info, EPanelLayer layer)
		{
			if (WrappersManagerImpl.IsPatched(1937))
			{
				return WrappersManagerImpl.GetPatch(1937).__Gen_Wrap_353(this, info, layer);
			}
			if (info?.UIBasePanel == null)
			{
				return false;
			}
			RectTransform ownerRectTransform = info.UIBasePanel.OwnerRectTransform;
			RectTransform layerRect = GetLayerRect(layer);
			return ownerRectTransform.parent == layerRect;
		}

		public void CloseAllPanelExceptNoneStack()
		{
			if (WrappersManagerImpl.IsPatched(2143))
			{
				WrappersManagerImpl.GetPatch(2143).__Gen_Wrap_11(this);
				return;
			}
			PanelInfo[] array = m_PanelCfgMap.Values.ToArray();
			for (int num = array.Length - 1; num >= 0; num--)
			{
				if (array[num] != null && array[num].UIBasePanel != null)
				{
					PanelInfo panelInfo = array[num];
					if (!panelInfo.UIBasePanel.PanelForeverCache && !panelInfo.UIBasePanel.PanelDisClose && panelInfo.UIBasePanel.StackOption != EPanelStackOption.None)
					{
						ClosePanel(panelInfo.Name, tween: false, ignoreElse: true);
					}
				}
			}
		}

		[AsyncStateMachine(typeof(<CloseTopPanelInPanelStackAsync>d__91))]
		public ETTask CloseTopPanelInPanelStackAsync(bool tween = true, bool ignoreElse = false)
		{
			if (WrappersManagerImpl.IsPatched(2144))
			{
				return WrappersManagerImpl.GetPatch(2144).__Gen_Wrap_329(this, tween, ignoreElse);
			}
			<CloseTopPanelInPanelStackAsync>d__91 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.tween = tween;
			stateMachine.ignoreElse = ignoreElse;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public BasePanel GetPanel(string panelName)
		{
			if (WrappersManagerImpl.IsPatched(2147))
			{
				return WrappersManagerImpl.GetPatch(2147).__Gen_Wrap_381(this, panelName);
			}
			return GetPanelInfo(panelName)?.UIBasePanel;
		}

		[AsyncStateMachine(typeof(<GetPanelAsync>d__93))]
		public ETTask<BasePanel> GetPanelAsync(string panelName)
		{
			if (WrappersManagerImpl.IsPatched(2148))
			{
				return WrappersManagerImpl.GetPatch(2148).__Gen_Wrap_382(this, panelName);
			}
			<GetPanelAsync>d__93 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<BasePanel>.Create();
			stateMachine.<>4__this = this;
			stateMachine.panelName = panelName;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public T GetPanel<T>() where T : BasePanel
		{
			PanelInfo panelInfo = GetPanelInfo<T>();
			if (panelInfo != null && panelInfo.UIBasePanel != null)
			{
				return (T)panelInfo.UIBasePanel;
			}
			return null;
		}

		public BaseView GetPanelView(string panelName, string viewName)
		{
			if (WrappersManagerImpl.IsPatched(2151))
			{
				return WrappersManagerImpl.GetPatch(2151).__Gen_Wrap_383(this, panelName, viewName);
			}
			PanelInfo panelInfo = GetPanelInfo(panelName);
			if (panelInfo == null)
			{
				return null;
			}
			if (panelInfo.UIBasePanel == null)
			{
				return null;
			}
			var (flag, result) = panelInfo.UIBasePanel.ExistView(viewName);
			if (!flag)
			{
				return null;
			}
			return result;
		}

		public TView GetPanelView<TPanel, TView>() where TPanel : BasePanel where TView : BaseView
		{
			PanelInfo panelInfo = GetPanelInfo<TPanel>();
			if (panelInfo == null)
			{
				return null;
			}
			if (panelInfo.UIBasePanel == null)
			{
				return null;
			}
			var (flag, baseView) = panelInfo.UIBasePanel.ExistView<TView>();
			if (!flag)
			{
				return null;
			}
			return (TView)baseView;
		}

		public BaseView GetPanelViewByViewName<TPanel>(string viewName) where TPanel : BasePanel
		{
			PanelInfo panelInfo = GetPanelInfo<TPanel>();
			if (panelInfo == null)
			{
				return null;
			}
			if (panelInfo.UIBasePanel == null)
			{
				return null;
			}
			var (flag, result) = panelInfo.UIBasePanel.ExistView(viewName);
			if (!flag)
			{
				return null;
			}
			return result;
		}

		public TView GetPanelViewByPanelName<TView>(string panelName) where TView : BaseView
		{
			PanelInfo panelInfo = GetPanelInfo(panelName);
			if (panelInfo == null)
			{
				return null;
			}
			if (panelInfo.UIBasePanel == null)
			{
				return null;
			}
			var (flag, baseView) = panelInfo.UIBasePanel.ExistView<TView>();
			if (!flag)
			{
				return null;
			}
			return (TView)baseView;
		}

		public bool HasOpened<T>(bool activeRequired = true) where T : BasePanel
		{
			PanelInfo panelInfo = GetPanelInfo<T>();
			if (panelInfo == null || panelInfo.UIBasePanel == null)
			{
				return false;
			}
			if (!IsPanelInLayer<T>(panelInfo.UIBasePanel.Layer))
			{
				return false;
			}
			if (activeRequired)
			{
				return panelInfo.UIBasePanel.ActiveSelf;
			}
			return true;
		}

		public bool HasOpened(string panelName, bool activeRequired = true)
		{
			if (WrappersManagerImpl.IsPatched(2152))
			{
				return WrappersManagerImpl.GetPatch(2152).__Gen_Wrap_345(this, panelName, activeRequired);
			}
			PanelInfo panelInfo = GetPanelInfo(panelName);
			if (panelInfo == null || panelInfo.UIBasePanel == null)
			{
				return false;
			}
			if (!IsPanelInLayer(panelInfo, panelInfo.UIBasePanel.Layer))
			{
				return false;
			}
			if (activeRequired)
			{
				return panelInfo.UIBasePanel.ActiveSelf;
			}
			return true;
		}

		private PanelInfo GetPanelInfo<T>() where T : BasePanel
		{
			Type typeFromHandle = typeof(T);
			UIBindVo? bindVoByType = UIBindHelper.GetBindVoByType(typeFromHandle);
			if (!bindVoByType.HasValue)
			{
				return null;
			}
			UIBindVo value = bindVoByType.Value;
			string name = typeFromHandle.Name;
			if (!m_PanelCfgMap.ContainsKey(name))
			{
				PanelInfo value2 = new PanelInfo
				{
					Name = name,
					PkgName = value.PkgName,
					ResName = value.ResName,
					ResLoadPath = value.ResLoadPath
				};
				m_PanelCfgMap.Add(name, value2);
			}
			return m_PanelCfgMap[name];
		}

		private string GetPanelName<T>() where T : BasePanel
		{
			return GetPanelInfo<T>()?.Name;
		}

		[AsyncStateMachine(typeof(<OpenPanelBefore>d__104))]
		private ETTask OpenPanelBefore(PanelInfo info)
		{
			if (WrappersManagerImpl.IsPatched(1962))
			{
				return WrappersManagerImpl.GetPatch(1962).__Gen_Wrap_275(this, info);
			}
			<OpenPanelBefore>d__104 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.info = info;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<OpenPanelAfter>d__105))]
		private ETTask OpenPanelAfter(PanelInfo info, bool success)
		{
			if (WrappersManagerImpl.IsPatched(1998))
			{
				return WrappersManagerImpl.GetPatch(1998).__Gen_Wrap_333(this, info, success);
			}
			<OpenPanelAfter>d__105 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.info = info;
			stateMachine.success = success;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<OpenPanelStartAsync>d__106))]
		private ETTask<PanelInfo> OpenPanelStartAsync(string panelName, object paramList, EWindowOpenOption option)
		{
			if (WrappersManagerImpl.IsPatched(1947))
			{
				return WrappersManagerImpl.GetPatch(1947).__Gen_Wrap_357(this, panelName, paramList, option);
			}
			<OpenPanelStartAsync>d__106 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<PanelInfo>.Create();
			stateMachine.<>4__this = this;
			stateMachine.panelName = panelName;
			stateMachine.paramList = paramList;
			stateMachine.option = option;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public async ETTask OpenPanelAsync<T>(EWindowOpenOption option = EWindowOpenOption.None) where T : BasePanel, new()
		{
			PanelInfo info = await OpenPanelStartAsync(GetPanelName<T>(), null, option);
			if (info != null)
			{
				bool success = false;
				await OpenPanelBefore(info);
				try
				{
					success = await (info.UIBasePanel?.Open());
				}
				catch (Exception ex)
				{
					Log.LogError("panel=" + info.ResName + ", err=" + ex.Message + ex.StackTrace);
				}
				await OpenPanelAfter(info, success);
			}
		}

		public async ETTask OpenPanelAsync<T, P1>(P1 p1, EWindowOpenOption option = EWindowOpenOption.None) where T : BasePanel, IYIUIOpen<P1>, new()
		{
			List<object> paramList = ListPool<object>.Get();
			paramList.Add(p1);
			PanelInfo info = await OpenPanelStartAsync(GetPanelName<T>(), paramList, option);
			ListPool<object>.Put(paramList);
			if (info != null)
			{
				bool success = false;
				await OpenPanelBefore(info);
				try
				{
					success = await (info.UIBasePanel?.Open(p1));
				}
				catch (Exception ex)
				{
					Log.LogError("panel=" + info.ResName + ", err=" + ex.Message + ex.StackTrace);
				}
				await OpenPanelAfter(info, success);
			}
		}

		public async ETTask OpenPanelAsync<T, P1, P2>(P1 p1, P2 p2, EWindowOpenOption option = EWindowOpenOption.None) where T : BasePanel, IYIUIOpen<P1, P2>, new()
		{
			List<object> paramList = ListPool<object>.Get();
			paramList.Add(p1);
			paramList.Add(p2);
			PanelInfo info = await OpenPanelStartAsync(GetPanelName<T>(), paramList, option);
			ListPool<object>.Put(paramList);
			if (info != null)
			{
				bool success = false;
				await OpenPanelBefore(info);
				try
				{
					success = await (info.UIBasePanel?.Open(p1, p2));
				}
				catch (Exception ex)
				{
					Log.LogError("panel=" + info.ResName + ", err=" + ex.Message + ex.StackTrace);
				}
				await OpenPanelAfter(info, success);
			}
		}

		public async ETTask OpenPanelAsync<T, P1, P2, P3>(P1 p1, P2 p2, P3 p3, EWindowOpenOption option = EWindowOpenOption.None) where T : BasePanel, IYIUIOpen<P1, P2, P3>, new()
		{
			List<object> paramList = ListPool<object>.Get();
			paramList.Add(p1);
			paramList.Add(p2);
			paramList.Add(p3);
			PanelInfo info = await OpenPanelStartAsync(GetPanelName<T>(), paramList, option);
			ListPool<object>.Put(paramList);
			if (info != null)
			{
				bool success = false;
				await OpenPanelBefore(info);
				try
				{
					success = await (info.UIBasePanel?.Open(p1, p2, p3));
				}
				catch (Exception ex)
				{
					Log.LogError("panel=" + info.ResName + ", err=" + ex.Message + ex.StackTrace);
				}
				await OpenPanelAfter(info, success);
			}
		}

		public async ETTask OpenPanelAsync<T, P1, P2, P3, P4>(P1 p1, P2 p2, P3 p3, P4 p4, EWindowOpenOption option = EWindowOpenOption.None) where T : BasePanel, IYIUIOpen<P1, P2, P3, P4>, new()
		{
			List<object> paramList = ListPool<object>.Get();
			paramList.Add(p1);
			paramList.Add(p2);
			paramList.Add(p3);
			paramList.Add(p4);
			PanelInfo info = await OpenPanelStartAsync(GetPanelName<T>(), paramList, option);
			ListPool<object>.Put(paramList);
			if (info != null)
			{
				bool success = false;
				await OpenPanelBefore(info);
				try
				{
					success = await (info.UIBasePanel?.Open(p1, p2, p3, p4));
				}
				catch (Exception ex)
				{
					Log.LogError("panel=" + info.ResName + ", err=" + ex.Message + ex.StackTrace);
				}
				await OpenPanelAfter(info, success);
			}
		}

		public async ETTask OpenPanelAsync<T, P1, P2, P3, P4, P5>(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, EWindowOpenOption option = EWindowOpenOption.None) where T : BasePanel, IYIUIOpen<P1, P2, P3, P4, P5>, new()
		{
			List<object> paramList = ListPool<object>.Get();
			paramList.Add(p1);
			paramList.Add(p2);
			paramList.Add(p3);
			paramList.Add(p4);
			paramList.Add(p5);
			PanelInfo info = await OpenPanelStartAsync(GetPanelName<T>(), paramList, option);
			ListPool<object>.Put(paramList);
			if (info != null)
			{
				bool success = false;
				await OpenPanelBefore(info);
				try
				{
					success = await (info.UIBasePanel?.Open(p1, p2, p3, p4, p5));
				}
				catch (Exception ex)
				{
					Log.LogError("panel=" + info.ResName + ", err=" + ex.Message + ex.StackTrace);
				}
				await OpenPanelAfter(info, success);
			}
		}

		private PanelInfo GetPanelInfo(string panelName)
		{
			if (WrappersManagerImpl.IsPatched(1905))
			{
				return WrappersManagerImpl.GetPatch(1905).__Gen_Wrap_349(this, panelName);
			}
			UIBindVo? bindVoByPanelName = UIBindHelper.GetBindVoByPanelName(panelName);
			if (!bindVoByPanelName.HasValue)
			{
				return null;
			}
			UIBindVo value = bindVoByPanelName.Value;
			if (!m_PanelCfgMap.ContainsKey(panelName))
			{
				PanelInfo value2 = new PanelInfo
				{
					Name = panelName,
					PkgName = value.PkgName,
					ResName = value.ResName
				};
				m_PanelCfgMap.Add(panelName, value2);
			}
			return m_PanelCfgMap[panelName];
		}

		[AsyncStateMachine(typeof(<OpenPanelAsync>d__114))]
		public ETTask OpenPanelAsync(string panelName, EWindowOpenOption option = EWindowOpenOption.None)
		{
			if (WrappersManagerImpl.IsPatched(1945))
			{
				return WrappersManagerImpl.GetPatch(1945).__Gen_Wrap_359(this, panelName, option);
			}
			<OpenPanelAsync>d__114 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.panelName = panelName;
			stateMachine.option = option;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public async ETTask OpenPanelAsync<P1>(string panelName, P1 param1, EWindowOpenOption option = EWindowOpenOption.None)
		{
			PanelInfo info = GetPanelInfo(panelName);
			if (info == null)
			{
				return;
			}
			List<object> paramList = ListPool<object>.Get();
			paramList.Add(param1);
			PanelInfo panelInfo = await OpenPanelStartAsync(panelName, paramList, option);
			ListPool<object>.Put(paramList);
			if (panelInfo != null)
			{
				bool success = false;
				await OpenPanelBefore(info);
				try
				{
					success = await (info.UIBasePanel?.Open(param1));
				}
				catch (Exception ex)
				{
					Log.LogError("panel=" + info.ResName + ", err=" + ex.Message + ex.StackTrace);
				}
				await OpenPanelAfter(info, success);
			}
		}

		[AsyncStateMachine(typeof(<Open3DPanelAsync>d__116))]
		public ETTask Open3DPanelAsync(string panelName, Canvas param1, EWindowOpenOption option = EWindowOpenOption.None)
		{
			if (WrappersManagerImpl.IsPatched(2153))
			{
				return WrappersManagerImpl.GetPatch(2153).__Gen_Wrap_384(this, panelName, param1, option);
			}
			<Open3DPanelAsync>d__116 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.panelName = panelName;
			stateMachine.param1 = param1;
			stateMachine.option = option;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public async ETTask OpenPanelAsync<P1, P2>(string panelName, P1 param1, P2 param2, EWindowOpenOption option = EWindowOpenOption.None)
		{
			PanelInfo info = GetPanelInfo(panelName);
			if (info == null)
			{
				return;
			}
			List<object> paramList = ListPool<object>.Get();
			paramList.Add(param1);
			paramList.Add(param2);
			PanelInfo panelInfo = await OpenPanelStartAsync(panelName, paramList, option);
			ListPool<object>.Put(paramList);
			if (panelInfo != null)
			{
				bool success = false;
				await OpenPanelBefore(info);
				try
				{
					success = await (info.UIBasePanel?.Open(param1, param2));
				}
				catch (Exception ex)
				{
					Log.LogError("panel=" + info.ResName + ", err=" + ex.Message + ex.StackTrace);
				}
				await OpenPanelAfter(info, success);
			}
		}

		public async ETTask OpenPanelAsync<P1, P2, P3>(string panelName, P1 param1, P2 param2, P3 param3, EWindowOpenOption option = EWindowOpenOption.None)
		{
			PanelInfo info = GetPanelInfo(panelName);
			if (info == null)
			{
				return;
			}
			List<object> paramList = ListPool<object>.Get();
			paramList.Add(param1);
			paramList.Add(param2);
			paramList.Add(param3);
			PanelInfo panelInfo = await OpenPanelStartAsync(panelName, paramList, option);
			ListPool<object>.Put(paramList);
			if (panelInfo != null)
			{
				bool success = false;
				await OpenPanelBefore(info);
				try
				{
					success = await (info.UIBasePanel?.Open(param1, param2, param3));
				}
				catch (Exception ex)
				{
					Log.LogError("panel=" + info.ResName + ", err=" + ex.Message + ex.StackTrace);
				}
				await OpenPanelAfter(info, success);
			}
		}

		public async ETTask OpenPanelAsync<P1, P2, P3, P4>(string panelName, P1 param1, P2 param2, P3 param3, P4 param4, EWindowOpenOption option = EWindowOpenOption.None)
		{
			PanelInfo info = GetPanelInfo(panelName);
			if (info == null)
			{
				return;
			}
			List<object> paramList = ListPool<object>.Get();
			paramList.Add(param1);
			paramList.Add(param2);
			paramList.Add(param3);
			paramList.Add(param4);
			PanelInfo panelInfo = await OpenPanelStartAsync(panelName, paramList, option);
			ListPool<object>.Put(paramList);
			if (panelInfo != null)
			{
				bool success = false;
				await OpenPanelBefore(info);
				try
				{
					success = await (info.UIBasePanel?.Open(param1, param2, param3, param4));
				}
				catch (Exception ex)
				{
					Log.LogError("panel=" + info.ResName + ", err=" + ex.Message + ex.StackTrace);
				}
				await OpenPanelAfter(info, success);
			}
		}

		public async ETTask OpenPanelAsync<P1, P2, P3, P4, P5>(string panelName, P1 param1, P2 param2, P3 param3, P4 param4, P5 param5, EWindowOpenOption option = EWindowOpenOption.None)
		{
			PanelInfo info = GetPanelInfo(panelName);
			if (info == null)
			{
				return;
			}
			List<object> paramList = ListPool<object>.Get();
			paramList.Add(param1);
			paramList.Add(param2);
			paramList.Add(param3);
			paramList.Add(param4);
			paramList.Add(param5);
			PanelInfo panelInfo = await OpenPanelStartAsync(panelName, paramList, option);
			ListPool<object>.Put(paramList);
			if (panelInfo != null)
			{
				bool success = false;
				await OpenPanelBefore(info);
				try
				{
					success = await (info.UIBasePanel?.Open(param1, param2, param3, param4, param5));
				}
				catch (Exception ex)
				{
					Log.LogError("panel=" + info.ResName + ", err=" + ex.Message + ex.StackTrace);
				}
				await OpenPanelAfter(info, success);
			}
		}

		[AsyncStateMachine(typeof(<InitPanelLayerBG>d__123))]
		public ETTask InitPanelLayerBG()
		{
			if (WrappersManagerImpl.IsPatched(2156))
			{
				return WrappersManagerImpl.GetPatch(2156).__Gen_Wrap_265(this);
			}
			<InitPanelLayerBG>d__123 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public void ApplyPanelLayerBGState(int state)
		{
			if (WrappersManagerImpl.IsPatched(2159))
			{
				WrappersManagerImpl.GetPatch(2159).__Gen_Wrap_18(this, state);
			}
			else
			{
				uIStateBinder?.ApplyState(state);
			}
		}

		public void SetCurPanelNotFull(bool curPanelNotFull)
		{
			if (WrappersManagerImpl.IsPatched(1862))
			{
				WrappersManagerImpl.GetPatch(1862).__Gen_Wrap_22(this, curPanelNotFull);
			}
			else
			{
				this.curPanelNotFull = curPanelNotFull;
			}
		}

		public void SetNextPanelNotFull(bool nextPanelNotFull)
		{
			if (WrappersManagerImpl.IsPatched(1866))
			{
				WrappersManagerImpl.GetPatch(1866).__Gen_Wrap_22(this, nextPanelNotFull);
			}
			else
			{
				this.nextPanelNotFull = nextPanelNotFull;
			}
		}

		public bool GetStackNextPanelNotFull(PanelInfo info)
		{
			if (WrappersManagerImpl.IsPatched(1863))
			{
				return WrappersManagerImpl.GetPatch(1863).__Gen_Wrap_226(this, info);
			}
			BasePanel uIBasePanel = info.UIBasePanel;
			if (uIBasePanel == null || uIBasePanel.Layer != EPanelLayer.Panel)
			{
				return false;
			}
			if (info.UIBasePanel.PanelIgnoreBack)
			{
				return false;
			}
			List<PanelInfo> layerPanelInfoList = GetLayerPanelInfoList(EPanelLayer.Panel);
			bool windowSkipOtherOpenTween = info.UIBasePanel.WindowSkipOtherOpenTween;
			for (int num = layerPanelInfoList.IndexOf(info); num >= 0; num--)
			{
				PanelInfo panelInfo = layerPanelInfoList[num];
				if (panelInfo != info)
				{
					switch (panelInfo.UIBasePanel.StackOption)
					{
					case EPanelStackOption.VisibleTween:
						if (!windowSkipOtherOpenTween)
						{
							return panelInfo.UIBasePanel.PanelNotFull;
						}
						break;
					}
				}
			}
			return false;
		}

		[IDTag(1)]
		public int ActivePanelLayerBG(EPanelLayer ePanelLayer, bool banPanelLayerBG)
		{
			if (WrappersManagerImpl.IsPatched(1850))
			{
				return WrappersManagerImpl.GetPatch(1850).__Gen_Wrap_341(this, ePanelLayer, banPanelLayerBG);
			}
			if (ePanelLayer != EPanelLayer.Panel)
			{
				return -1;
			}
			return ActivePanelLayerBG(banPanelLayerBG);
		}

		[IDTag(0)]
		public int ActivePanelLayerBG(bool banPanelLayerBG)
		{
			if (WrappersManagerImpl.IsPatched(1851))
			{
				return WrappersManagerImpl.GetPatch(1851).__Gen_Wrap_340(this, banPanelLayerBG);
			}
			if (banPanelLayerBG)
			{
				return -1;
			}
			if (curPanelNotFull || nextPanelNotFull)
			{
				return -1;
			}
			panelLayerBGObj?.SetActive(value: true);
			int guid = IDHelper.GetGuid();
			openCodeHash.Add(guid);
			return guid;
		}

		public void DeactivePanelLayerBG(int code)
		{
			if (WrappersManagerImpl.IsPatched(1852))
			{
				WrappersManagerImpl.GetPatch(1852).__Gen_Wrap_18(this, code);
			}
			else if (code != -1 && openCodeHash.Contains(code))
			{
				openCodeHash.Remove(code);
				if (openCodeHash.Count <= 0)
				{
					panelLayerBGObj?.SetActive(value: false);
				}
			}
		}

		[AsyncStateMachine(typeof(<InitRoot>d__152))]
		private ETTask<bool> InitRoot()
		{
			if (WrappersManagerImpl.IsPatched(2086))
			{
				return WrappersManagerImpl.GetPatch(2086).__Gen_Wrap_331(this);
			}
			<InitRoot>d__152 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private void ResetRoot()
		{
			if (WrappersManagerImpl.IsPatched(2102))
			{
				WrappersManagerImpl.GetPatch(2102).__Gen_Wrap_11(this);
				return;
			}
			for (int num = UILayerRoot.transform.childCount - 1; num >= 0; num--)
			{
				UnityEngine.Object.Destroy(UILayerRoot.transform.GetChild(num).gameObject);
			}
		}

		private static void SetCanvasMatch(CanvasScaler scaler, int judgeWidth, int judgeHeight)
		{
			if (WrappersManagerImpl.IsPatched(1651))
			{
				WrappersManagerImpl.GetPatch(1651).__Gen_Wrap_303(scaler, judgeWidth, judgeHeight);
			}
			else
			{
				if (scaler == null || judgeWidth <= 0 || judgeHeight <= 0)
				{
					return;
				}
				if (scaler.uiScaleMode != CanvasScaler.ScaleMode.ScaleWithScreenSize)
				{
					LogScaleConfigError(scaler, "uiScaleMode=" + scaler.uiScaleMode);
					return;
				}
				Vector2 referenceResolution = scaler.referenceResolution;
				if (referenceResolution.x <= 0f || referenceResolution.y <= 0f)
				{
					Vector2 vector = referenceResolution;
					LogScaleConfigError(scaler, "referenceResolution=" + vector.ToString());
				}
				else
				{
					float num = (float)judgeWidth / (float)judgeHeight;
					float num2 = referenceResolution.x / referenceResolution.y;
					scaler.matchWidthOrHeight = ((num >= num2) ? 1f : 0f);
				}
			}
		}

		private static void LogScaleConfigError(CanvasScaler scaler, string detail)
		{
			if (WrappersManagerImpl.IsPatched(1652))
			{
				WrappersManagerImpl.GetPatch(1652).__Gen_Wrap_12(scaler, detail);
			}
			else
			{
				Log.LogError(ZString.Format("[UIFit] CanvasScaler 配置异常，match 不会生效: {0} {1}", scaler.gameObject.name, detail));
			}
		}

		public static void ApplyCanvasMatch(CanvasScaler scaler)
		{
			if (WrappersManagerImpl.IsPatched(1814))
			{
				WrappersManagerImpl.GetPatch(1814).__Gen_Wrap_11(scaler);
				return;
			}
			GetMatchScreenSize(out var width, out var height);
			SetCanvasMatch(scaler, width, height);
		}

		private void RefreshAllCanvasMatch()
		{
			if (WrappersManagerImpl.IsPatched(1650))
			{
				WrappersManagerImpl.GetPatch(1650).__Gen_Wrap_11(this);
				return;
			}
			GetMatchScreenSize(out var width, out var height);
			using Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
			utf16ValueStringBuilder.Append("[UIFit] match refreshed screen=");
			utf16ValueStringBuilder.Append(width);
			utf16ValueStringBuilder.Append('x');
			utf16ValueStringBuilder.Append(height);
			if (UICanvas != null)
			{
				CanvasScaler component = UICanvas.GetComponent<CanvasScaler>();
				SetCanvasMatch(component, width, height);
				Vector2 renderingDisplaySize = UICanvas.renderingDisplaySize;
				utf16ValueStringBuilder.Append(" display=");
				utf16ValueStringBuilder.Append((int)renderingDisplaySize.x);
				utf16ValueStringBuilder.Append('x');
				utf16ValueStringBuilder.Append((int)renderingDisplaySize.y);
				utf16ValueStringBuilder.Append(" uiMatch=");
				utf16ValueStringBuilder.Append((component != null) ? component.matchWidthOrHeight : (-1f));
			}
			int num = 0;
			Canvas[] componentsInChildren = UILayerRoot.GetComponentsInChildren<Canvas>(includeInactive: true);
			foreach (Canvas canvas in componentsInChildren)
			{
				if (!(canvas == null) && canvas.isRootCanvas)
				{
					CanvasScaler component2 = canvas.GetComponent<CanvasScaler>();
					SetCanvasMatch(component2, width, height);
					num++;
					utf16ValueStringBuilder.Append(' ');
					utf16ValueStringBuilder.Append(canvas.gameObject.name);
					utf16ValueStringBuilder.Append('=');
					utf16ValueStringBuilder.Append((component2 != null) ? component2.matchWidthOrHeight : (-1f));
				}
			}
			utf16ValueStringBuilder.Append(" panels=");
			utf16ValueStringBuilder.Append(num);
			Log.LogInfo(utf16ValueStringBuilder.ToString());
		}

		public RectTransform GetLayerRect(EPanelLayer panelLayer)
		{
			if (WrappersManagerImpl.IsPatched(1640))
			{
				return WrappersManagerImpl.GetPatch(1640).__Gen_Wrap_299(this, panelLayer);
			}
			m_AllPanelLayer.TryGetValue(panelLayer, out var value);
			if (value == null)
			{
				UnityEngine.Debug.LogError($"没有这个层级 请检查 {panelLayer}");
				return null;
			}
			using (Dictionary<RectTransform, List<PanelInfo>>.KeyCollection.Enumerator enumerator = value.Keys.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					return enumerator.Current;
				}
			}
			return null;
		}

		[IDTag(1)]
		public void SetLayerActive(int panelLayer, bool isActive)
		{
			if (WrappersManagerImpl.IsPatched(2161))
			{
				WrappersManagerImpl.GetPatch(2161).__Gen_Wrap_276(this, panelLayer, isActive);
			}
			else
			{
				SetLayerActive((EPanelLayer)panelLayer, isActive);
			}
		}

		[IDTag(0)]
		public void SetLayerActive(EPanelLayer panelLayer, bool isActive)
		{
			if (WrappersManagerImpl.IsPatched(2162))
			{
				WrappersManagerImpl.GetPatch(2162).__Gen_Wrap_385(this, panelLayer, isActive);
				return;
			}
			RectTransform layerRect = GetLayerRect(panelLayer);
			if (!(layerRect == null))
			{
				layerRect.gameObject.SetActive(isActive);
			}
		}

		public bool GetLayerActive(EPanelLayer panelLayer)
		{
			if (WrappersManagerImpl.IsPatched(2163))
			{
				return WrappersManagerImpl.GetPatch(2163).__Gen_Wrap_386(this, panelLayer);
			}
			RectTransform layerRect = GetLayerRect(panelLayer);
			if (layerRect == null)
			{
				return false;
			}
			return layerRect.gameObject.activeSelf;
		}

		private List<PanelInfo> GetLayerPanelInfoList(EPanelLayer panelLayer)
		{
			if (WrappersManagerImpl.IsPatched(1864))
			{
				return WrappersManagerImpl.GetPatch(1864).__Gen_Wrap_342(this, panelLayer);
			}
			m_AllPanelLayer.TryGetValue(panelLayer, out var value);
			if (value == null)
			{
				UnityEngine.Debug.LogError($"没有这个层级 请检查 {panelLayer}");
				return null;
			}
			using (Dictionary<RectTransform, List<PanelInfo>>.ValueCollection.Enumerator enumerator = value.Values.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					return enumerator.Current;
				}
			}
			return null;
		}

		private bool RemoveLayerPanelInfo(EPanelLayer panelLayer, PanelInfo panelInfo)
		{
			if (WrappersManagerImpl.IsPatched(1897))
			{
				return WrappersManagerImpl.GetPatch(1897).__Gen_Wrap_347(this, panelLayer, panelInfo);
			}
			return GetLayerPanelInfoList(panelLayer)?.Remove(panelInfo) ?? false;
		}

		public void FreezePanelStackManagement(bool freezeRaycaster = false)
		{
			if (WrappersManagerImpl.IsPatched(2164))
			{
				WrappersManagerImpl.GetPatch(2164).__Gen_Wrap_22(this, freezeRaycaster);
				return;
			}
			List<string> list = new List<string>();
			HashSet<string> hashSet = new HashSet<string>();
			foreach (PanelInfo layerPanelInfo in GetLayerPanelInfoList(EPanelLayer.Panel))
			{
				list.Add(layerPanelInfo.Name);
				if (freezeRaycaster && layerPanelInfo.UIBasePanel != null && layerPanelInfo.UIBasePanel.OwnerGameObject != null && layerPanelInfo.UIBasePanel.OwnerGameObject.activeSelf)
				{
					GraphicRaycaster component = layerPanelInfo.UIBasePanel.OwnerGameObject.GetComponent<GraphicRaycaster>();
					if (component != null)
					{
						component.enabled = false;
						hashSet.Add(layerPanelInfo.Name);
					}
				}
			}
			_frozenStackSnapshot = new FrozonStackSnapshot
			{
				PanelNames = list,
				BlockPanelNames = hashSet
			};
		}

		public bool UnfreezePanelStackManagement()
		{
			if (WrappersManagerImpl.IsPatched(2165))
			{
				return WrappersManagerImpl.GetPatch(2165).__Gen_Wrap_21(this);
			}
			HashSet<string> hashSet = _frozenStackSnapshot?.BlockPanelNames;
			if (hashSet != null && hashSet.Count != 0)
			{
				foreach (PanelInfo layerPanelInfo in GetLayerPanelInfoList(EPanelLayer.Panel))
				{
					if (hashSet.Contains(layerPanelInfo.Name))
					{
						SetGraphicRaycasterEnable(layerPanelInfo, enable: true);
					}
				}
				foreach (PanelInfo layerPanelInfo2 in GetLayerPanelInfoList(EPanelLayer.Cache))
				{
					if (hashSet.Contains(layerPanelInfo2.Name))
					{
						SetGraphicRaycasterEnable(layerPanelInfo2, enable: true);
					}
				}
				_frozenStackSnapshot = null;
				return true;
			}
			_frozenStackSnapshot = null;
			return false;
			static void SetGraphicRaycasterEnable(PanelInfo panelInfo, bool enable)
			{
				if (panelInfo?.UIBasePanel != null && !(panelInfo.UIBasePanel.OwnerGameObject == null))
				{
					GraphicRaycaster component = panelInfo.UIBasePanel.OwnerGameObject.GetComponent<GraphicRaycaster>();
					if (component != null)
					{
						component.enabled = enable;
					}
				}
			}
		}

		private int GetFrozenStackIndex(List<PanelInfo> panelList)
		{
			if (WrappersManagerImpl.IsPatched(1872))
			{
				return WrappersManagerImpl.GetPatch(1872).__Gen_Wrap_53(this, panelList);
			}
			if (panelList == null || panelList.Count == 0)
			{
				return 0;
			}
			List<string> list = _frozenStackSnapshot?.PanelNames;
			if (list == null || list.Count == 0)
			{
				return 0;
			}
			int num = Math.Min(panelList.Count, list.Count);
			for (int i = 0; i < num; i++)
			{
				if (panelList[i].Name != list[i])
				{
					return i;
				}
			}
			return num;
		}

		private bool IsTransitionReopen(PanelInfo info)
		{
			if (WrappersManagerImpl.IsPatched(1955))
			{
				return WrappersManagerImpl.GetPatch(1955).__Gen_Wrap_226(this, info);
			}
			BasePanel basePanel = info?.UIBasePanel;
			if (basePanel == null || !basePanel.TransitionEnabled || basePanel.TransitionOpening || !basePanel.ActiveSelf || basePanel.TransitionHidePose)
			{
				return false;
			}
			List<PanelInfo> layerPanelInfoList = GetLayerPanelInfoList(EPanelLayer.Panel);
			int num = layerPanelInfoList.IndexOf(info);
			if (num >= 0)
			{
				return !IsTransitionCovered(layerPanelInfoList, num);
			}
			return false;
		}

		private void RecordTransitionOpen(PanelInfo info, bool reopen)
		{
			if (WrappersManagerImpl.IsPatched(1957))
			{
				WrappersManagerImpl.GetPatch(1957).__Gen_Wrap_24(this, info, reopen);
				return;
			}
			BasePanel basePanel = info?.UIBasePanel;
			if (basePanel != null && basePanel.TransitionEnabled)
			{
				if (!CanTransitionOpen(info))
				{
					basePanel.TransitionOpenRoute = ETransitionOpenRoute.None;
				}
				else
				{
					basePanel.TransitionOpenRoute = ((!reopen) ? ETransitionOpenRoute.Open : ETransitionOpenRoute.Refresh);
				}
			}
		}

		private bool CanTransitionOpen(PanelInfo info)
		{
			if (WrappersManagerImpl.IsPatched(1958))
			{
				return WrappersManagerImpl.GetPatch(1958).__Gen_Wrap_226(this, info);
			}
			BasePanel uIBasePanel = info.UIBasePanel;
			List<PanelInfo> layerPanelInfoList = GetLayerPanelInfoList(EPanelLayer.Panel);
			int num = layerPanelInfoList.IndexOf(info);
			if (num < 0)
			{
				return false;
			}
			for (int i = num + 1; i < layerPanelInfoList.Count; i++)
			{
				if (!IsTransitionPanel(layerPanelInfoList[i]))
				{
					return false;
				}
			}
			if (uIBasePanel.PanelIgnoreBack)
			{
				return true;
			}
			int frozenStackIndex = GetFrozenStackIndex(layerPanelInfoList);
			PanelInfo transitionBelow = GetTransitionBelow(layerPanelInfoList, num - 1, frozenStackIndex);
			if (transitionBelow == null)
			{
				return true;
			}
			BasePanel uIBasePanel2 = transitionBelow.UIBasePanel;
			if (uIBasePanel2 == null)
			{
				return false;
			}
			if (!uIBasePanel2.TransitionEnabled)
			{
				return uIBasePanel2.StackOption == EPanelStackOption.None;
			}
			return true;
		}

		private bool IsTransitionOpen(PanelInfo info)
		{
			if (WrappersManagerImpl.IsPatched(1965))
			{
				return WrappersManagerImpl.GetPatch(1965).__Gen_Wrap_226(this, info);
			}
			return (info?.UIBasePanel)?.UseTransitionOpen ?? false;
		}

		private bool ConfirmTransitionOpen(PanelInfo info)
		{
			if (WrappersManagerImpl.IsPatched(1964))
			{
				return WrappersManagerImpl.GetPatch(1964).__Gen_Wrap_226(this, info);
			}
			if (!IsTransitionOpen(info))
			{
				return false;
			}
			if (IsPanelInLayer(info, EPanelLayer.Panel))
			{
				return true;
			}
			info.UIBasePanel.TransitionOpenRoute = ETransitionOpenRoute.None;
			return false;
		}

		[AsyncStateMachine(typeof(<TransitionOpenBeforeAsync>d__180))]
		private ETTask TransitionOpenBeforeAsync(PanelInfo info)
		{
			if (WrappersManagerImpl.IsPatched(1967))
			{
				return WrappersManagerImpl.GetPatch(1967).__Gen_Wrap_275(this, info);
			}
			<TransitionOpenBeforeAsync>d__180 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.info = info;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		internal bool IsTransitionOpenBlock(BasePanel panel)
		{
			if (WrappersManagerImpl.IsPatched(1988))
			{
				return WrappersManagerImpl.GetPatch(1988).__Gen_Wrap_226(this, panel);
			}
			if (panel.PanelCoverType != EPanelCoverType.Full || panel.PanelIgnoreBack)
			{
				return false;
			}
			List<PanelInfo> layerPanelInfoList = GetLayerPanelInfoList(EPanelLayer.Panel);
			for (int num = layerPanelInfoList.Count - 1; num >= 0; num--)
			{
				if (layerPanelInfoList[num].UIBasePanel == panel)
				{
					BasePanel basePanel = GetTransitionBelow(layerPanelInfoList, num - 1, GetFrozenStackIndex(layerPanelInfoList))?.UIBasePanel;
					if (basePanel != null && basePanel.ActiveSelf)
					{
						return basePanel.StackOption != EPanelStackOption.None;
					}
					return false;
				}
			}
			return false;
		}

		private ETTask TransitionHideBelowAsync(PanelInfo info)
		{
			if (WrappersManagerImpl.IsPatched(1969))
			{
				return WrappersManagerImpl.GetPatch(1969).__Gen_Wrap_275(this, info);
			}
			if (info.UIBasePanel.StackOption != EPanelStackOption.Omit)
			{
				return info.UIBasePanel.TransitionHideTween();
			}
			return TransitionClosePanelAsync(info, tween: true);
		}

		private void TransitionOpenAfter(PanelInfo info, bool success)
		{
			if (WrappersManagerImpl.IsPatched(2000))
			{
				WrappersManagerImpl.GetPatch(2000).__Gen_Wrap_24(this, info, success);
				return;
			}
			BasePanel uIBasePanel = info.UIBasePanel;
			uIBasePanel.TransitionOpenRoute = ETransitionOpenRoute.None;
			if (!success)
			{
				uIBasePanel.SetActive(value: false);
				uIBasePanel.Close();
				return;
			}
			if (uIBasePanel.PanelCoverType == EPanelCoverType.Full && !uIBasePanel.PanelIgnoreBack)
			{
				TransitionCoverBelow(info);
			}
			YIUIEventInterface.Instance.OnOpenPanelAfter(info);
		}

		private bool IsTransitionClose(PanelInfo info, bool ignoreElse)
		{
			if (WrappersManagerImpl.IsPatched(1867))
			{
				return WrappersManagerImpl.GetPatch(1867).__Gen_Wrap_345(this, info, ignoreElse);
			}
			BasePanel uIBasePanel = info.UIBasePanel;
			if (!uIBasePanel.TransitionEnabled | ignoreElse)
			{
				return false;
			}
			List<PanelInfo> layerPanelInfoList = GetLayerPanelInfoList(EPanelLayer.Panel);
			int num = layerPanelInfoList.IndexOf(info);
			if (num < 0)
			{
				return false;
			}
			for (int i = num + 1; i < layerPanelInfoList.Count; i++)
			{
				if (!IsTransitionPanel(layerPanelInfoList[i]))
				{
					return false;
				}
			}
			if (uIBasePanel.PanelIgnoreBack)
			{
				return true;
			}
			PanelInfo transitionRevealed = GetTransitionRevealed(layerPanelInfoList, num, GetFrozenStackIndex(layerPanelInfoList));
			if (transitionRevealed == null)
			{
				return true;
			}
			BasePanel uIBasePanel2 = transitionRevealed.UIBasePanel;
			if (uIBasePanel2 != null)
			{
				if (!uIBasePanel2.TransitionEnabled)
				{
					return uIBasePanel2.StackOption == EPanelStackOption.None;
				}
				return true;
			}
			return false;
		}

		[AsyncStateMachine(typeof(<TransitionCloseAsync>d__185))]
		private ETTask TransitionCloseAsync(PanelInfo info, bool tween, EWindowCloseOption closeOption)
		{
			if (WrappersManagerImpl.IsPatched(1875))
			{
				return WrappersManagerImpl.GetPatch(1875).__Gen_Wrap_350(this, info, tween, closeOption);
			}
			<TransitionCloseAsync>d__185 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.info = info;
			stateMachine.tween = tween;
			stateMachine.closeOption = closeOption;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private static bool IsTransitionCovered(List<PanelInfo> list, int index)
		{
			if (WrappersManagerImpl.IsPatched(1878))
			{
				return WrappersManagerImpl.GetPatch(1878).__Gen_Wrap_223(list, index);
			}
			for (int i = index + 1; i < list.Count; i++)
			{
				BasePanel uIBasePanel = list[i].UIBasePanel;
				if (uIBasePanel == null || uIBasePanel.PanelIgnoreBack)
				{
					continue;
				}
				if (uIBasePanel.PanelCoverType == EPanelCoverType.Full)
				{
					if (uIBasePanel.ActiveSelf && !uIBasePanel.TransitionHidePose && !uIBasePanel.TransitionOpening)
					{
						return true;
					}
				}
				else if (uIBasePanel.TransitionOpening || (uIBasePanel.ActiveSelf && !uIBasePanel.TransitionHidePose))
				{
					return true;
				}
			}
			return false;
		}

		private bool IsTransitionHome(PanelInfo home)
		{
			if (WrappersManagerImpl.IsPatched(1930))
			{
				return WrappersManagerImpl.GetPatch(1930).__Gen_Wrap_226(this, home);
			}
			BasePanel basePanel = home?.UIBasePanel;
			if (basePanel == null || !basePanel.TransitionEnabled)
			{
				return false;
			}
			List<PanelInfo> layerPanelInfoList = GetLayerPanelInfoList(EPanelLayer.Panel);
			int num = layerPanelInfoList.IndexOf(home);
			if (num < 0)
			{
				return false;
			}
			for (int i = num + 1; i < layerPanelInfoList.Count; i++)
			{
				if (!IsTransitionPanel(layerPanelInfoList[i]))
				{
					return false;
				}
			}
			return true;
		}

		[AsyncStateMachine(typeof(<TransitionHomeAsync>d__188))]
		private ETTask TransitionHomeAsync(PanelInfo home, bool tween)
		{
			if (WrappersManagerImpl.IsPatched(1931))
			{
				return WrappersManagerImpl.GetPatch(1931).__Gen_Wrap_333(this, home, tween);
			}
			<TransitionHomeAsync>d__188 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.home = home;
			stateMachine.tween = tween;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private bool IsTransitionClearHome(PanelInfo home)
		{
			if (WrappersManagerImpl.IsPatched(1942))
			{
				return WrappersManagerImpl.GetPatch(1942).__Gen_Wrap_226(this, home);
			}
			BasePanel basePanel = home?.UIBasePanel;
			if (basePanel == null || !basePanel.TransitionEnabled)
			{
				return false;
			}
			List<PanelInfo> layerPanelInfoList = GetLayerPanelInfoList(EPanelLayer.Panel);
			for (int i = 0; i < layerPanelInfoList.Count; i++)
			{
				BasePanel uIBasePanel = layerPanelInfoList[i].UIBasePanel;
				if (uIBasePanel != null && !uIBasePanel.TransitionEnabled)
				{
					return false;
				}
			}
			return true;
		}

		[AsyncStateMachine(typeof(<TransitionClearHomeAsync>d__190))]
		private ETTask TransitionClearHomeAsync(PanelInfo home, bool tween)
		{
			if (WrappersManagerImpl.IsPatched(1943))
			{
				return WrappersManagerImpl.GetPatch(1943).__Gen_Wrap_333(this, home, tween);
			}
			<TransitionClearHomeAsync>d__190 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.home = home;
			stateMachine.tween = tween;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private bool RejectTransitionCloseTween(PanelInfo info)
		{
			if (WrappersManagerImpl.IsPatched(2137))
			{
				return WrappersManagerImpl.GetPatch(2137).__Gen_Wrap_226(this, info);
			}
			if (!info.UIBasePanel.TransitionEnabled)
			{
				return false;
			}
			Log.LogError(info.Name + " 新转场界面不支持 PlayClosePanelTween");
			return true;
		}

		private void TransitionCoverBelow(PanelInfo info)
		{
			if (WrappersManagerImpl.IsPatched(2001))
			{
				WrappersManagerImpl.GetPatch(2001).__Gen_Wrap_12(this, info);
				return;
			}
			BasePanel uIBasePanel = info.UIBasePanel;
			if (!uIBasePanel.ActiveSelf || uIBasePanel.TransitionHidePose)
			{
				return;
			}
			List<PanelInfo> layerPanelInfoList = GetLayerPanelInfoList(EPanelLayer.Panel);
			int frozenStackIndex = GetFrozenStackIndex(layerPanelInfoList);
			int num = layerPanelInfoList.IndexOf(info) - 1;
			while (num >= frozenStackIndex && num >= 0)
			{
				PanelInfo panelInfo = layerPanelInfoList[num];
				if (!IsTransitionPanel(panelInfo) || !panelInfo.UIBasePanel.ActiveSelf)
				{
					break;
				}
				BasePanel uIBasePanel2 = panelInfo.UIBasePanel;
				bool flag = uIBasePanel2.TransitionOpening || uIBasePanel2.TransitionHidePose;
				if (!uIBasePanel2.TransitionHidePose)
				{
					switch (uIBasePanel2.StackOption)
					{
					case EPanelStackOption.Omit:
						TransitionClosePanelAsync(panelInfo, tween: false).Coroutine();
						break;
					default:
						uIBasePanel2.TransitionHide();
						break;
					case EPanelStackOption.None:
						break;
					}
				}
				if (!flag || uIBasePanel2.PanelIgnoreBack)
				{
					break;
				}
				num--;
			}
		}

		private void TransitionBackAdd(PanelInfo info, PanelInfo revealed)
		{
			if (WrappersManagerImpl.IsPatched(1883))
			{
				WrappersManagerImpl.GetPatch(1883).__Gen_Wrap_0(this, info, revealed);
				return;
			}
			List<PanelInfo> layerPanelInfoList = GetLayerPanelInfoList(EPanelLayer.Panel);
			int num = layerPanelInfoList.IndexOf(info);
			int frozenStackIndex = GetFrozenStackIndex(layerPanelInfoList);
			int num2 = num - 1;
			while (num2 >= frozenStackIndex && num2 >= 0)
			{
				PanelInfo panelInfo = layerPanelInfoList[num2];
				if (panelInfo.UIBasePanel is IYIUIBack iYIUIBack)
				{
					iYIUIBack.DoBackAdd(info);
				}
				if (panelInfo != revealed)
				{
					num2--;
					continue;
				}
				break;
			}
		}

		[AsyncStateMachine(typeof(<TransitionClosePanelAsync>d__194))]
		private ETTask TransitionClosePanelAsync(PanelInfo info, bool tween)
		{
			if (WrappersManagerImpl.IsPatched(1933))
			{
				return WrappersManagerImpl.GetPatch(1933).__Gen_Wrap_333(this, info, tween);
			}
			<TransitionClosePanelAsync>d__194 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.info = info;
			stateMachine.tween = tween;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private static bool IsTransitionPanel(PanelInfo info)
		{
			if (WrappersManagerImpl.IsPatched(1871))
			{
				return WrappersManagerImpl.GetPatch(1871).__Gen_Wrap_21(info);
			}
			return (info?.UIBasePanel)?.TransitionEnabled ?? false;
		}

		private static bool IsTransitionRestore(PanelInfo info)
		{
			if (WrappersManagerImpl.IsPatched(1917))
			{
				return WrappersManagerImpl.GetPatch(1917).__Gen_Wrap_21(info);
			}
			if (!IsTransitionPanel(info))
			{
				return false;
			}
			EPanelStackOption stackOption = info.UIBasePanel.StackOption;
			if (stackOption != EPanelStackOption.None)
			{
				return stackOption != EPanelStackOption.Omit;
			}
			return false;
		}

		private static PanelInfo GetTransitionBelow(List<PanelInfo> list, int index, int frozen)
		{
			if (WrappersManagerImpl.IsPatched(1959))
			{
				return WrappersManagerImpl.GetPatch(1959).__Gen_Wrap_344(list, index, frozen);
			}
			if (index < frozen || index < 0)
			{
				return null;
			}
			return list[index];
		}

		private static PanelInfo GetTransitionRevealed(List<PanelInfo> list, int index, int frozen)
		{
			if (WrappersManagerImpl.IsPatched(1874))
			{
				return WrappersManagerImpl.GetPatch(1874).__Gen_Wrap_344(list, index, frozen);
			}
			int num = index - 1;
			while (num >= frozen && num >= 0)
			{
				PanelInfo panelInfo = list[num];
				if (panelInfo.UIBasePanel == null || panelInfo.UIBasePanel.StackOption != EPanelStackOption.Omit)
				{
					return panelInfo;
				}
				num--;
			}
			return null;
		}

		public void SetUICameraOrthographic(string callStrKey)
		{
			if (WrappersManagerImpl.IsPatched(2167))
			{
				WrappersManagerImpl.GetPatch(2167).__Gen_Wrap_12(this, callStrKey);
				return;
			}
			if (UICamera == null)
			{
				_usingPerspectiveKey.Clear();
				return;
			}
			_usingPerspectiveKey.Remove(callStrKey);
			if (_usingPerspectiveKey.Count == 0)
			{
				UICamera.orthographic = true;
			}
		}

		public void SetUICameraPerspective(string callStrKey)
		{
			if (WrappersManagerImpl.IsPatched(2168))
			{
				WrappersManagerImpl.GetPatch(2168).__Gen_Wrap_12(this, callStrKey);
				return;
			}
			if (UICamera == null)
			{
				_usingPerspectiveKey.Clear();
				return;
			}
			_usingPerspectiveKey.Add(callStrKey);
			UICamera.orthographic = false;
		}

		public ETTask<bool> <>iFixBaseProxy_MgrAsyncInit()
		{
			return MgrAsyncInit();
		}

		public void <>iFixBaseProxy_OnDispose()
		{
			OnDispose();
		}
	}
}
