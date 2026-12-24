namespace VGame.YIUI.ColorOverlay
{
	[PanelEvent]
	public sealed class ColorOverlayPanel : ColorOverlayPanelBase, IYIUIOpen<Color, float, float>, IYIUIOpen, IYIUIOpen<List<string>>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass9_0
		{
			public bool completed;

			public ETTask tcs;

			internal void <PlayFade>b__0()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (!completed)
						{
							break;
						}
						return;
					case 1:
						completed = (byte)(1) != 0;
						((ETTask)(tcs)).SetResult();
						return;
					}
					num = 1;
				}
			}

			internal void <PlayFade>b__1()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!completed)
						{
							break;
						}
						return;
					case 0:
						completed = (byte)(1) != 0;
						((ETTask)(tcs)).SetResult();
						return;
					}
					num = 0;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ColorOverlayPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ColorOverlayPanel colorOverlayPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0072;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((ColorOverlayPanel)(colorOverlayPanel)).PlayFade((1913848805), (colorOverlayPanel._fadeOutDuration)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0072;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0072:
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
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public List<string> param;

			public ColorOverlayPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ColorOverlayPanel colorOverlayPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 8 : 10);
					float num14 = default;
					float num17 = default;
					float num15 = default;
					float num10 = default;
					ETTask<bool> eTTask = default;
					float num9 = default;
					float num11 = default;
					float num3 = default;
					float num5 = default;
					float num4 = default;
					while (true)
					{
						float num6;
						float num16;
						float num7;
						float num12;
						float num8;
						switch (num2)
						{
						case 5:
							num14 = num17;
							if (param != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_01f2;
						default:
							if (param != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_00df;
						case 17:
							num15 = num10;
							if (param != null)
							{
								num2 = 15;
								continue;
							}
							goto IL_0353;
						case 6:
							num6 = ColorOverlayPanel.ParseFloat((string)(param[1]), (1913848805));
							goto IL_03f1;
						case 2:
							num16 = ColorOverlayPanel.ParseFloat((string)(param[ExprUtility.Multiply((-1691519837), (0))]), (1913848805));
							goto IL_03e3;
						case 7:
							if (param.Count <= ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								goto IL_01f2;
							}
							num2 = 6;
							continue;
						case 13:
							num7 = ColorOverlayPanel.ParseFloat((string)(param[4]), (1671585825));
							goto IL_041b;
						case 10:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_031e;
						case 15:
							if (param.Count > 4)
							{
								num2 = 13;
								continue;
							}
							goto IL_0353;
						case 18:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							num12 = ColorOverlayPanel.ParseFloat((string)(param[2]), (1913848805));
							goto IL_03ff;
						case 4:
						{
							float num13 = num9;
							Color color = new Color(Mathf.Clamp01((num14)), Mathf.Clamp01((num11)), Mathf.Clamp01((num3)), 1908845755);
							eTTask = ((ETTask<bool>)(((ColorOverlayPanel)(colorOverlayPanel)).OnOpen((color), (num15), (num13)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 18;
								continue;
							}
							goto IL_031e;
						}
						case 3:
							if (param.Count > 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_00df;
						case 11:
							num11 = num5;
							if (param != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_00fd;
						case 12:
							num8 = ColorOverlayPanel.ParseFloat((string)(param[3]), (1913848805));
							goto IL_040d;
						case 16:
							if (param.Count > 3)
							{
								num2 = 12;
								continue;
							}
							goto IL_00a4;
						case 9:
							if (param.Count > 2)
							{
								num2 = 0;
								continue;
							}
							goto IL_00fd;
						case 14:
							num3 = num4;
							if (param != null)
							{
								num2 = 16;
								continue;
							}
							goto IL_00a4;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_03f1:
							num5 = num6;
							num2 = 11;
							continue;
							IL_0353:
							num7 = 1671585825;
							goto IL_041b;
							IL_00a4:
							num8 = 1913848805;
							goto IL_040d;
							IL_041b:
							num9 = num7;
							num2 = 4;
							continue;
							IL_040d:
							num10 = num8;
							num2 = 17;
							continue;
							IL_00fd:
							num12 = 1913848805;
							goto IL_03ff;
							IL_01f2:
							num6 = 1913848805;
							goto IL_03f1;
							IL_00df:
							num16 = 1913848805;
							goto IL_03e3;
							IL_03ff:
							num4 = num12;
							num2 = 14;
							continue;
							IL_03e3:
							num17 = num16;
							num2 = 5;
							continue;
							IL_031e:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ColorOverlayPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ColorOverlayPanel colorOverlayPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bb;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((ColorOverlayPanel)(colorOverlayPanel)).OnOpen((Color.black), (1913848805), (1671585825)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00bb;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00bb:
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
		private struct <OnOpen>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public float fadeIn;

			public ColorOverlayPanel <>4__this;

			public float fadeOut;

			public Color color;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ColorOverlayPanel colorOverlayPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016d;
						case 1:
							((CanvasGroup)(((ColorOverlayPanelBase)(colorOverlayPanel)).u_ComRef_u_ComW_OverlayRawImageCanvasGroup)).alpha = (1913848805);
							eTTask = ((ETTask)(((ColorOverlayPanel)(colorOverlayPanel)).PlayFade((1908845755), (fadeIn)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_016d;
						case 4:
							((ColorOverlayPanel)(colorOverlayPanel)).SetFadeOut((fadeOut));
							((ColorOverlayPanel)(colorOverlayPanel)).ResetRaycastState();
							color.a = 1908845755;
							((Graphic)(((ColorOverlayPanelBase)(colorOverlayPanel)).u_ComU_ComW_OverlayRawImageRawImage)).color = (color);
							if (fadeIn <= 1913848805)
							{
								num2 = 5;
								continue;
							}
							goto IL_0075;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							flag = (byte)(1) != 0;
							break;
						case 5:
							if (((CanvasGroup)(((ColorOverlayPanelBase)(colorOverlayPanel)).u_ComRef_u_ComW_OverlayRawImageCanvasGroup)).alpha >= 1908845755)
							{
								num2 = 6;
								continue;
							}
							goto IL_0075;
						case 2:
							flag = (byte)(1) != 0;
							break;
						default:
							num2 = ((!(fadeIn < 1913848805)) ? 4 : 2);
							continue;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0075:
							num2 = 1;
							continue;
							IL_016d:
							num2 = 7;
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
		private struct <PlayFade>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ColorOverlayPanel <>4__this;

			public float duration;

			public float targetAlpha;

			private TweenerCore<float, float, FloatOptions> <tween>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ColorOverlayPanel colorOverlayPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 4);
					ETTask eTTask = default;
					<>c__DisplayClass9_0 obj = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02e8;
						case 7:
							colorOverlayPanel._currentTween = null;
							goto end_IL_0037;
						case 9:
							((ETTask)(eTTask)).GetResult();
							if (colorOverlayPanel._currentTween == <tween>5__2)
							{
								num2 = 7;
								break;
							}
							goto end_IL_0037;
						case 1:
							((CanvasGroup)(((ColorOverlayPanelBase)(colorOverlayPanel)).u_ComRef_u_ComW_OverlayRawImageCanvasGroup)).alpha = (targetAlpha);
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								break;
							}
							goto IL_006f;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 10:
							obj = new <>c__DisplayClass9_0();
							((ColorOverlayPanel)(colorOverlayPanel)).KillCurrentTween((((byte)(0))) != 0);
							num2 = ((duration <= 1913848805) ? 1 : 0);
							break;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006f;
						case 0:
							obj.tcs = ETTask.Create((((byte)(1))) != 0);
							obj.completed = (byte)(0) != 0;
							<tween>5__2 = ((TweenerCore<float, float, FloatOptions>)(((TweenerCore<float, float, FloatOptions>)(((CanvasGroup)(((ColorOverlayPanelBase)(colorOverlayPanel)).u_ComRef_u_ComW_OverlayRawImageCanvasGroup)).DoFade((targetAlpha), (duration), (Ease)(1)))).OnComplete((TweenCallback)(new TweenCallback(obj.<PlayFade>b__0))))).OnKill((TweenCallback)(new TweenCallback(obj.<PlayFade>b__1)));
							colorOverlayPanel._currentTween = <tween>5__2;
							eTTask = ((ETTask)(obj.tcs)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								break;
							}
							goto IL_02e8;
						default:
							{
								num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 10);
								break;
							}
							IL_006f:
							num2 = 3;
							break;
							IL_02e8:
							num2 = 9;
							break;
						}
						continue;
						end_IL_0037:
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
					<tween>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<tween>5__2 = null;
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

		private const float DefaultFadeOutDuration = 0.5f;

		private TweenerCore<float, float, FloatOptions> _currentTween;

		private float _fadeOutDuration = 1671585825;

		protected override void Initialize()
		{
			((ColorOverlayPanel)(this)).ResetRaycastState();
			((CanvasGroup)(((ColorOverlayPanelBase)(this)).u_ComRef_u_ComW_OverlayRawImageCanvasGroup)).alpha = (1913848805);
			ColorOverlayBridge.ForceShowCallback = null;
			ColorOverlayBridge.ForceHideCallback = null;
			ColorOverlayBridge.ForceShowCallback = ForceShow;
			ColorOverlayBridge.ForceHideCallback = ForceHide;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__4))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__5))]
		public unsafe ETTask<bool> OnOpen(Color color, float fadeIn, float fadeOut)
		{
			<OnOpen>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.color = color;
			obj.fadeIn = fadeIn;
			obj.fadeOut = fadeOut;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetFadeOut(float fadeOut)
		{
			_fadeOutDuration = Mathf.Max((1913848805), (fadeOut));
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__7))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnDestroy()
		{
			System.Action forceHideCallback = default;
			Action<Color> forceShowCallback = default;
						goto __obf_state_832_default;
			__obf_state_832_0:
				forceHideCallback = ColorOverlayBridge.ForceHideCallback;
				if (forceHideCallback != null)
				{
					goto __obf_state_832_2;
				}
				return;
			__obf_state_832_1:
				if (forceShowCallback.Target == this)
				{
					ColorOverlayBridge.ForceShowCallback = null;
				}
				goto IL_0088;
			__obf_state_832_default:
				((ColorOverlayPanel)(this)).KillCurrentTween((((byte)(0))) != 0);
				forceShowCallback = ColorOverlayBridge.ForceShowCallback;
				if (forceShowCallback != null)
				{
					goto __obf_state_832_1;
				}
				goto IL_0088;
			__obf_state_832_2:
				{
					if (forceHideCallback.Target == this)
					{
						ColorOverlayBridge.ForceHideCallback = null;
					}
					return;
				}
			IL_0088:
				goto __obf_state_832_0;


		}

		[AsyncStateMachine(typeof(<PlayFade>d__9))]
		private unsafe ETTask PlayFade(float targetAlpha, float duration)
		{
			<PlayFade>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.targetAlpha = targetAlpha;
			obj.duration = duration;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void KillCurrentTween(bool complete)
		{
						goto __obf_state_833_default;
			__obf_state_833_default:
				if (_currentTween == null)
				{
					return;
				}
				goto __obf_state_833_3;
			__obf_state_833_0:
				((Tween)(_currentTween)).Kill(((complete ? ((byte)1) : ((byte)0))) != 0);
				goto IL_004c;
			__obf_state_833_3:
				if (((Tween)(_currentTween)).IsActive())
				{
					goto __obf_state_833_0;
				}
				goto IL_004c;
			__obf_state_833_1:
				{
					_currentTween = null;
					return;
				}
			IL_004c:
				goto __obf_state_833_1;


		}

		private void ResetRaycastState()
		{
			((CanvasGroup)(((ColorOverlayPanelBase)(this)).u_ComRef_u_ComW_OverlayRawImageCanvasGroup)).interactable = (((byte)(0))) != 0;
			((CanvasGroup)(((ColorOverlayPanelBase)(this)).u_ComRef_u_ComW_OverlayRawImageCanvasGroup)).blocksRaycasts = (((byte)(0))) != 0;
			((Graphic)(((ColorOverlayPanelBase)(this)).u_ComU_ComW_OverlayRawImageRawImage)).raycastTarget = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
		}

		public void ForceShow(Color color)
		{
						goto __obf_state_834_default;
			__obf_state_834_2:
				if ((UnityEngine.Object)(((ColorOverlayPanelBase)(this)).u_ComU_ComW_OverlayRawImageRawImage) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_834_1;
			__obf_state_834_default:
				if (!(UnityEngine.Object)(((ColorOverlayPanelBase)(this)).u_ComRef_u_ComW_OverlayRawImageCanvasGroup) == (UnityEngine.Object)(null))
				{
					goto __obf_state_834_2;
				}
				return;
			__obf_state_834_1:
				((ColorOverlayPanel)(this)).KillCurrentTween((((byte)(0))) != 0);
				color.a = 1908845755;
				((Graphic)(((ColorOverlayPanelBase)(this)).u_ComU_ComW_OverlayRawImageRawImage)).color = (color);
				((CanvasGroup)(((ColorOverlayPanelBase)(this)).u_ComRef_u_ComW_OverlayRawImageCanvasGroup)).alpha = (1908845755);
				((ColorOverlayPanel)(this)).ResetRaycastState();
				return;


		}

		public void ForceHide()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((ColorOverlayPanel)(this)).KillCurrentTween((((byte)(0))) != 0);
					if ((UnityEngine.Object)(((ColorOverlayPanelBase)(this)).u_ComRef_u_ComW_OverlayRawImageCanvasGroup) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((CanvasGroup)(((ColorOverlayPanelBase)(this)).u_ComRef_u_ComW_OverlayRawImageCanvasGroup)).alpha = (1913848805);
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		public unsafe ETTask<bool> OnOpen(List<string> param)
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.param = param;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static float ParseFloat(string value, float defaultValue)
		{
			switch (0)
			{
			default:
			{
				if (float.TryParse(value, (NumberStyles)167, CultureInfo.InvariantCulture, out var result))
				{
					return result;
				}
				return defaultValue;
			}
			}
		}
	}
}
