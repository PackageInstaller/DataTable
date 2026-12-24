namespace YIUIFramework
{
	[DisallowMultipleComponent]
	public class UIAnimationAdapter : MonoBehaviour
	{
		public enum UIAnimEvent
		{
			Show,
			Hide,
			Loop
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			public ETCancellationToken cancellationToken;

			internal void <Play>b__0()
			{
				cancellationToken.Cancel();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Play>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ETCancellationToken cancellationToken;

			public string animationName;

			public int delayFrame;

			public bool isAsync;

			public UIAnimationAdapter <>4__this;

			public bool isInitHide;

			private <>c__DisplayClass7_0 <>8__1;

			public float crossFadeTime;

			public bool reverse;

			public int layer;

			private Action <destroyCallback>5__2;

			private DestroyMonitor <monitor>5__3;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				UIAnimationAdapter uIAnimationAdapter = <>4__this;
				try
				{
					if ((uint)num <= 5u)
					{
						goto IL_00d7;
					}
					<>8__1 = new <>c__DisplayClass7_0();
					<>8__1.cancellationToken = cancellationToken;
					if (!string.IsNullOrEmpty(animationName) && !<>8__1.cancellationToken.IsCancel())
					{
						bool num2 = (delayFrame > 0) | isAsync;
						<destroyCallback>5__2 = null;
						<monitor>5__3 = null;
						if (num2)
						{
							if (<>8__1.cancellationToken == null)
							{
								<>8__1.cancellationToken = new ETCancellationToken();
							}
							<destroyCallback>5__2 = () =>
							{
								<>8__1.cancellationToken.Cancel();
							};
							<monitor>5__3 = DestroyMonitor.GetOrAdd(uIAnimationAdapter.gameObject);
							<monitor>5__3?.AddDestroyCallback(<destroyCallback>5__2);
						}
						goto IL_00d7;
					}
					goto end_IL_000e;
					IL_00d7:
					try
					{
						ETTask awaiter;
						switch (num)
						{
						default:
							if (isInitHide)
							{
								uIAnimationAdapter.SampleNormalizedTime(uIAnimationAdapter.targetAnimation, animationName, 0f);
							}
							if (delayFrame > 0)
							{
								if (uIAnimationAdapter.DelayUseFrame)
								{
									awaiter = uIAnimationAdapter.WaitUIAnimFramesAsync(delayFrame, <>8__1.cancellationToken).GetAwaiter();
									if (!awaiter.IsCompleted)
									{
										num = (<>1__state = 0);
										<>u__1 = awaiter;
										<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
										return;
									}
									goto IL_0190;
								}
								int num3 = delayFrame * 1000 / 30;
								awaiter = ET.Singleton<TimerComponent>.Instance.WaitAsync(num3, <>8__1.cancellationToken).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (<>1__state = 1);
									<>u__1 = awaiter;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_0217;
							}
							goto IL_021e;
						case 0:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0190;
						case 1:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0217;
						case 2:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0362;
						case 3:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03d4;
						case 4:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_045b;
						case 5:
							{
								awaiter = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								break;
							}
							IL_0362:
							awaiter.GetResult();
							goto end_IL_00d7;
							IL_03d4:
							awaiter.GetResult();
							goto end_IL_00d7;
							IL_0217:
							awaiter.GetResult();
							goto IL_021e;
							IL_021e:
							if (!<>8__1.cancellationToken.IsCancel())
							{
								float num4 = (isInitHide ? 0f : crossFadeTime);
								if (!uIAnimationAdapter.animSetting || !uIAnimationAdapter.animSetting.animationMappings.TryGetValue(animationName, out var value) || value == null)
								{
									awaiter = uIAnimationAdapter.PlayByLegacyAnimationCoreAsync(animationName, isAsync, <>8__1.cancellationToken, layer, num4, reverse).GetAwaiter();
									if (!awaiter.IsCompleted)
									{
										num = (<>1__state = 5);
										<>u__1 = awaiter;
										<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
										return;
									}
									break;
								}
								if (value.playMode != AnimPlayMode.DOTween)
								{
									awaiter = uIAnimationAdapter.PlayByLegacyAnimationCoreAsync(value.runtimeAnimClip, isAsync, <>8__1.cancellationToken, layer, num4, reverse).GetAwaiter();
									if (!awaiter.IsCompleted)
									{
										num = (<>1__state = 4);
										<>u__1 = awaiter;
										<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
										return;
									}
									goto IL_045b;
								}
								if (value.dotweenAnimAsset == null)
								{
									Log.LogError("DoTween播放失败！  没有对应的DoTweenClip资源");
								}
								else if (reverse)
								{
									Log.LogError("UI动画倒放失败！ DoTween片段不支持倒放:{0}", animationName);
								}
								else
								{
									uIAnimationAdapter.PlayByDOTween(value.dotweenAnimAsset);
									if (isAsync)
									{
										int num5 = Mathf.CeilToInt(value.dotweenAnimAsset.duration * 1000f);
										if (num5 > 0)
										{
											awaiter = ET.Singleton<TimerComponent>.Instance.WaitAsync(num5, <>8__1.cancellationToken).GetAwaiter();
											if (!awaiter.IsCompleted)
											{
												num = (<>1__state = 2);
												<>u__1 = awaiter;
												<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
												return;
											}
											goto IL_0362;
										}
										awaiter = ET.Singleton<TimerComponent>.Instance.WaitFrameAsync(<>8__1.cancellationToken).GetAwaiter();
										if (!awaiter.IsCompleted)
										{
											num = (<>1__state = 3);
											<>u__1 = awaiter;
											<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
											return;
										}
										goto IL_03d4;
									}
								}
							}
							goto end_IL_00d7;
							IL_045b:
							awaiter.GetResult();
							goto end_IL_00d7;
							IL_0190:
							awaiter.GetResult();
							goto IL_021e;
						}
						awaiter.GetResult();
						end_IL_00d7:;
					}
					finally
					{
						if (num < 0 && <destroyCallback>5__2 != null)
						{
							<monitor>5__3?.RemoveDestroyCallback(<destroyCallback>5__2);
						}
					}
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>8__1 = null;
					<destroyCallback>5__2 = null;
					<monitor>5__3 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>8__1 = null;
				<destroyCallback>5__2 = null;
				<monitor>5__3 = null;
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
		private struct <PlayAnimChainAsync>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UIAnimationAdapter <>4__this;

			public UIAnimEventItem eventItem;

			public int delayFrame;

			public int version;

			public UIAnimEvent animEvent;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				UIAnimationAdapter uIAnimationAdapter = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = uIAnimationAdapter.Play(eventItem.ClipName, isAsync: true, delayFrame, eventItem.InitHide, eventItem.layer, null, eventItem.CrossFadeTime).GetAwaiter();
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
					if (version == uIAnimationAdapter.m_PlayVersion && !(uIAnimationAdapter == null) && (bool)uIAnimationAdapter.animSetting && animEvent == UIAnimEvent.Show && uIAnimationAdapter.animSetting.animationEventMappings.TryGetValue(UIAnimEvent.Loop, out var value))
					{
						uIAnimationAdapter.Play(value.ClipName, isAsync: false, uIAnimationAdapter.GetPlayDelayFrame(UIAnimEvent.Loop), value.InitHide, value.layer, null, value.CrossFadeTime).Coroutine();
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
		private struct <PlayByAnimEvent>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UIAnimationAdapter <>4__this;

			public UIAnimEvent animEvent;

			public int addParentFrame;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				UIAnimationAdapter uIAnimationAdapter = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00cc;
					}
					if ((bool)uIAnimationAdapter.animSetting && uIAnimationAdapter.animSetting.animationEventMappings.TryGetValue(animEvent, out var value))
					{
						int playDelayFrame = uIAnimationAdapter.GetPlayDelayFrame(animEvent, addParentFrame);
						int version = ++uIAnimationAdapter.m_PlayVersion;
						awaiter = uIAnimationAdapter.PlayAnimChainAsync(animEvent, value, playDelayFrame, version).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00cc;
					}
					goto end_IL_000e;
					IL_00cc:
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
		private struct <PlayByCustomAnimEvent>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UIAnimationAdapter <>4__this;

			public string animEvent;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				UIAnimationAdapter uIAnimationAdapter = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00b6;
					}
					if ((bool)uIAnimationAdapter.animSetting && uIAnimationAdapter.animSetting.customEventMappings.TryGetValue(animEvent, out var value))
					{
						awaiter = uIAnimationAdapter.Play(value.ClipName, isAsync: true, value.delayFrame, value.InitHide, value.layer, null, value.CrossFadeTime).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00b6;
					}
					goto end_IL_000e;
					IL_00b6:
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
		private struct <PlayByLegacyAnimationCoreAsync>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AnimationClip clip;

			public UIAnimationAdapter <>4__this;

			public bool isAsync;

			public ETCancellationToken cancellationToken;

			public int layer;

			public float crossFadeTime;

			public bool reverse;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				UIAnimationAdapter uIAnimationAdapter = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00e3;
					}
					if (!(clip == null))
					{
						Animation animation = uIAnimationAdapter.EnsureTargetAnimation();
						if (animation.GetClip(clip.name) == null)
						{
							clip.legacy = true;
							animation.AddClip(clip, clip.name);
						}
						awaiter = uIAnimationAdapter.PlayByLegacyAnimationCoreAsync(clip.name, isAsync, cancellationToken, layer, crossFadeTime, reverse).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00e3;
					}
					goto end_IL_000e;
					IL_00e3:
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
		private struct <PlayByLegacyAnimationCoreAsync>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ETCancellationToken cancellationToken;

			public UIAnimationAdapter <>4__this;

			public string clipName;

			public int layer;

			public bool reverse;

			public bool isAsync;

			public float crossFadeTime;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				UIAnimationAdapter uIAnimationAdapter = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00e9;
					}
					if (num == 1)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_01a8;
					}
					if (!cancellationToken.IsCancel())
					{
						Animation animation = uIAnimationAdapter.EnsureTargetAnimation();
						if (animation.GetClip(clipName) == null)
						{
							Log.LogError("UI animation播放失败！  没有对应的Clip:{0}", clipName);
						}
						else
						{
							AnimationState animationState = animation[clipName];
							animationState.layer = layer;
							if (reverse)
							{
								awaiter = uIAnimationAdapter.PlayLegacyReverseAsync(animation, animationState, clipName, isAsync, cancellationToken).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (<>1__state = 0);
									<>u__1 = awaiter;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_00e9;
							}
							animationState.speed = 1f;
							if (crossFadeTime > 0f)
							{
								animation.CrossFade(clipName, crossFadeTime, PlayMode.StopSameLayer);
							}
							else
							{
								animation.Play(clipName);
							}
							if (isAsync)
							{
								awaiter = ET.Singleton<TimerComponent>.Instance.WaitAsync(Mathf.CeilToInt(animationState.length * 1000f), cancellationToken).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (<>1__state = 1);
									<>u__1 = awaiter;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_01a8;
							}
						}
					}
					goto end_IL_000e;
					IL_01a8:
					awaiter.GetResult();
					goto end_IL_000e;
					IL_00e9:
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
		private struct <PlayLegacyReverseAsync>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AnimationState state;

			public UIAnimationAdapter <>4__this;

			public Animation anim;

			public string clipName;

			public bool isAsync;

			public ETCancellationToken cancellationToken;

			private WrapMode <previousWrapMode>5__2;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				UIAnimationAdapter uIAnimationAdapter = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_009f;
					}
					<previousWrapMode>5__2 = state.wrapMode;
					float length = state.length;
					float startTime = ((length > 0f) ? Mathf.Max(0f, length - 1f / 30f) : 0f);
					uIAnimationAdapter.ApplyLegacyReverseState(state, startTime);
					anim.Play(clipName);
					uIAnimationAdapter.ApplyLegacyReverseState(state, startTime);
					anim.Sample();
					if (isAsync && !(length <= 0f))
					{
						goto IL_009f;
					}
					goto end_IL_000e;
					IL_009f:
					try
					{
						ETTask awaiter;
						if (num != 0)
						{
							awaiter = ET.Singleton<TimerComponent>.Instance.WaitAsync(Mathf.CeilToInt(length * 1000f), cancellationToken).GetAwaiter();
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
						if (num < 0 && anim != null)
						{
							state.speed = 0f;
							state.time = 0f;
							anim.Sample();
							state.wrapMode = <previousWrapMode>5__2;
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
		private struct <PlayReverse>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UIAnimationAdapter <>4__this;

			public string animationName;

			public bool isAsync;

			public int delayFrame;

			public bool isInitHide;

			public int layer;

			public ETCancellationToken cancellationToken;

			public float crossFadeTime;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				UIAnimationAdapter uIAnimationAdapter = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = uIAnimationAdapter.Play(animationName, isAsync, delayFrame, isInitHide, layer, cancellationToken, crossFadeTime, reverse: true).GetAwaiter();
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
		private struct <WaitUIAnimFramesAsync>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int frameCount;

			public ETCancellationToken cancellationToken;

			private float <target>5__2;

			private float <elapsed>5__3;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				try
				{
					if (num != 0)
					{
						<target>5__2 = (float)frameCount / 30f;
						<elapsed>5__3 = 0f;
						goto IL_00c3;
					}
					ETTask awaiter = (ETTask)<>u__1;
					<>u__1 = null;
					num = (<>1__state = -1);
					goto IL_00a1;
					IL_00a1:
					awaiter.GetResult();
					<elapsed>5__3 += Mathf.Min(Time.deltaTime, 1f / 30f);
					goto IL_00c3;
					IL_00c3:
					if (<elapsed>5__3 < <target>5__2 && (cancellationToken == null || !cancellationToken.IsCancel()))
					{
						awaiter = ET.Singleton<TimerComponent>.Instance.WaitFrameAsync(cancellationToken).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00a1;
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

		[HideInInspector]
		[SerializeField]
		private Animation targetAnimation;

		[NonSerialized]
		private AnimationToDOTweenPlayer dotweenPlayer;

		public const int UIAnimFrameCount = 30;

		[SerializeField]
		private bool DelayUseFrame = true;

		public UIAnimSetting animSetting;

		public static bool EnableInitHideSample = true;

		[NonSerialized]
		private bool m_InitHideMissLogged;

		internal AnimEventOverrideDelayDict overrideEventDelayDic = new AnimEventOverrideDelayDict();

		[NonSerialized]
		private int m_PlayVersion;

		[SerializeField]
		public ChildAnimEventDelayDict childAnimEventDelayDict = new ChildAnimEventDelayDict();

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(2179))
			{
				WrappersManagerImpl.GetPatch(2179).__Gen_Wrap_11(this);
				return;
			}
			InitDotweenPlayer();
			SetTimelineChildOverrideDelay();
		}

		private void InitDotweenPlayer()
		{
			if (WrappersManagerImpl.IsPatched(2180))
			{
				WrappersManagerImpl.GetPatch(2180).__Gen_Wrap_11(this);
			}
			else
			{
				if (dotweenPlayer != null || !animSetting)
				{
					return;
				}
				bool flag = false;
				foreach (KeyValuePair<string, AnimMappingItem> animationMapping in animSetting.animationMappings)
				{
					AnimMappingItem value = animationMapping.Value;
					if (value != null && value.playMode == AnimPlayMode.DOTween && value.dotweenAnimAsset != null)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					dotweenPlayer = new AnimationToDOTweenPlayer(transform);
					dotweenPlayer.OnInit(animSetting.animationMappings);
				}
			}
		}

		[AsyncStateMachine(typeof(<Play>d__7))]
		public ETTask Play(string animationName, bool isAsync = false, int delayFrame = 0, bool isInitHide = false, int layer = 0, ETCancellationToken cancellationToken = null, float crossFadeTime = 0f, bool reverse = false)
		{
			if (WrappersManagerImpl.IsPatched(1683))
			{
				return WrappersManagerImpl.GetPatch(1683).__Gen_Wrap_313(this, animationName, isAsync, delayFrame, isInitHide, layer, cancellationToken, crossFadeTime, reverse);
			}
			<Play>d__7 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.animationName = animationName;
			stateMachine.isAsync = isAsync;
			stateMachine.delayFrame = delayFrame;
			stateMachine.isInitHide = isInitHide;
			stateMachine.layer = layer;
			stateMachine.cancellationToken = cancellationToken;
			stateMachine.crossFadeTime = crossFadeTime;
			stateMachine.reverse = reverse;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<WaitUIAnimFramesAsync>d__8))]
		private ETTask WaitUIAnimFramesAsync(int frameCount, ETCancellationToken cancellationToken)
		{
			if (WrappersManagerImpl.IsPatched(1688))
			{
				return WrappersManagerImpl.GetPatch(1688).__Gen_Wrap_307(this, frameCount, cancellationToken);
			}
			<WaitUIAnimFramesAsync>d__8 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.frameCount = frameCount;
			stateMachine.cancellationToken = cancellationToken;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private void SampleNormalizedTime(Animation anim, string clipName, float normalizedTime)
		{
			if (WrappersManagerImpl.IsPatched(1687))
			{
				WrappersManagerImpl.GetPatch(1687).__Gen_Wrap_2(this, anim, clipName, normalizedTime);
			}
			else if (!(anim == null) && !string.IsNullOrWhiteSpace(clipName) && !(anim.GetClip(clipName) == null))
			{
				AnimationState animationState = anim[clipName];
				animationState.weight = 1f;
				animationState.enabled = true;
				animationState.speed = 0f;
				animationState.normalizedTime = normalizedTime;
				anim.Sample();
			}
		}

		public void SampleInitHide()
		{
			if (WrappersManagerImpl.IsPatched(2182))
			{
				WrappersManagerImpl.GetPatch(2182).__Gen_Wrap_11(this);
			}
			else
			{
				if (!EnableInitHideSample || !animSetting || !animSetting.animationEventMappings.TryGetValue(UIAnimEvent.Show, out var value) || value == null || !value.InitHide || string.IsNullOrWhiteSpace(value.ClipName) || (animSetting.animationMappings.TryGetValue(value.ClipName, out var value2) && value2 != null && value2.playMode == AnimPlayMode.DOTween))
				{
					return;
				}
				Animation animation = ((targetAnimation != null) ? targetAnimation : GetComponent<Animation>());
				if (animation == null || animation.GetClip(value.ClipName) == null)
				{
					if (!m_InitHideMissLogged)
					{
						m_InitHideMissLogged = true;
						Log.LogError("UI动画初始隐藏失败！ 没有对应的Clip:{0}  请检查动画事件配置的ClipName与 Animation 组件上的 Clip 是否一致（{1}）", value.ClipName, name);
					}
				}
				else
				{
					SampleNormalizedTime(animation, value.ClipName, 0f);
				}
			}
		}

		public void SampleAnimEvent(UIAnimEvent animEvent, float normalizedTime)
		{
			UIAnimEventItem value;
			AnimMappingItem value2;
			if (WrappersManagerImpl.IsPatched(2183))
			{
				WrappersManagerImpl.GetPatch(2183).__Gen_Wrap_390(this, animEvent, normalizedTime);
			}
			else if ((bool)animSetting && animSetting.animationEventMappings.TryGetValue(animEvent, out value) && value != null && !string.IsNullOrWhiteSpace(value.ClipName) && (!animSetting.animationMappings.TryGetValue(value.ClipName, out value2) || value2 == null || value2.playMode != AnimPlayMode.DOTween))
			{
				Animation animation = ((targetAnimation != null) ? targetAnimation : GetComponent<Animation>());
				if (!(animation == null) && !(animation.GetClip(value.ClipName) == null))
				{
					SampleNormalizedTime(animation, value.ClipName, Mathf.Clamp01(normalizedTime));
				}
			}
		}

		private Animation EnsureTargetAnimation()
		{
			if (WrappersManagerImpl.IsPatched(1700))
			{
				return WrappersManagerImpl.GetPatch(1700).__Gen_Wrap_310(this);
			}
			if (targetAnimation == null)
			{
				targetAnimation = GetComponent<Animation>();
				if (targetAnimation == null)
				{
					targetAnimation = gameObject.AddComponent<Animation>();
				}
			}
			return targetAnimation;
		}

		[AsyncStateMachine(typeof(<PlayReverse>d__15))]
		public ETTask PlayReverse(string animationName, bool isAsync = false, int delayFrame = 0, bool isInitHide = false, int layer = 0, ETCancellationToken cancellationToken = null, float crossFadeTime = 0f)
		{
			if (WrappersManagerImpl.IsPatched(2184))
			{
				return WrappersManagerImpl.GetPatch(2184).__Gen_Wrap_391(this, animationName, isAsync, delayFrame, isInitHide, layer, cancellationToken, crossFadeTime);
			}
			<PlayReverse>d__15 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.animationName = animationName;
			stateMachine.isAsync = isAsync;
			stateMachine.delayFrame = delayFrame;
			stateMachine.isInitHide = isInitHide;
			stateMachine.layer = layer;
			stateMachine.cancellationToken = cancellationToken;
			stateMachine.crossFadeTime = crossFadeTime;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<PlayByLegacyAnimationCoreAsync>d__16))]
		[IDTag(1)]
		private ETTask PlayByLegacyAnimationCoreAsync(AnimationClip clip, bool isAsync, ETCancellationToken cancellationToken, int layer = 0, float crossFadeTime = 0f, bool reverse = false)
		{
			if (WrappersManagerImpl.IsPatched(1698))
			{
				return WrappersManagerImpl.GetPatch(1698).__Gen_Wrap_312(this, clip, isAsync, cancellationToken, layer, crossFadeTime, reverse);
			}
			<PlayByLegacyAnimationCoreAsync>d__16 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.clip = clip;
			stateMachine.isAsync = isAsync;
			stateMachine.cancellationToken = cancellationToken;
			stateMachine.layer = layer;
			stateMachine.crossFadeTime = crossFadeTime;
			stateMachine.reverse = reverse;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<PlayByLegacyAnimationCoreAsync>d__17))]
		[IDTag(0)]
		private ETTask PlayByLegacyAnimationCoreAsync(string clipName, bool isAsync, ETCancellationToken cancellationToken, int layer = 0, float crossFadeTime = 0f, bool reverse = false)
		{
			if (WrappersManagerImpl.IsPatched(1701))
			{
				return WrappersManagerImpl.GetPatch(1701).__Gen_Wrap_312(this, clipName, isAsync, cancellationToken, layer, crossFadeTime, reverse);
			}
			<PlayByLegacyAnimationCoreAsync>d__17 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.clipName = clipName;
			stateMachine.isAsync = isAsync;
			stateMachine.cancellationToken = cancellationToken;
			stateMachine.layer = layer;
			stateMachine.crossFadeTime = crossFadeTime;
			stateMachine.reverse = reverse;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<PlayLegacyReverseAsync>d__18))]
		private ETTask PlayLegacyReverseAsync(Animation anim, AnimationState state, string clipName, bool isAsync, ETCancellationToken cancellationToken)
		{
			if (WrappersManagerImpl.IsPatched(1703))
			{
				return WrappersManagerImpl.GetPatch(1703).__Gen_Wrap_311(this, anim, state, clipName, isAsync, cancellationToken);
			}
			<PlayLegacyReverseAsync>d__18 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.anim = anim;
			stateMachine.state = state;
			stateMachine.clipName = clipName;
			stateMachine.isAsync = isAsync;
			stateMachine.cancellationToken = cancellationToken;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private void ApplyLegacyReverseState(AnimationState state, float startTime)
		{
			if (WrappersManagerImpl.IsPatched(1705))
			{
				WrappersManagerImpl.GetPatch(1705).__Gen_Wrap_3(this, state, startTime);
				return;
			}
			state.wrapMode = WrapMode.ClampForever;
			state.weight = 1f;
			state.enabled = true;
			state.speed = -1f;
			state.time = startTime;
		}

		public void PlayByDOTween(DOTweenAnimClipAsset asset)
		{
			if (WrappersManagerImpl.IsPatched(1691))
			{
				WrappersManagerImpl.GetPatch(1691).__Gen_Wrap_12(this, asset);
				return;
			}
			if (dotweenPlayer == null)
			{
				dotweenPlayer = new AnimationToDOTweenPlayer(transform);
				dotweenPlayer.OnInit(animSetting.animationMappings);
			}
			dotweenPlayer.Play(asset);
		}

		private void StopByDOTween()
		{
			if (WrappersManagerImpl.IsPatched(2187))
			{
				WrappersManagerImpl.GetPatch(2187).__Gen_Wrap_11(this);
			}
			else
			{
				dotweenPlayer?.Stop();
			}
		}

		private void DisposeDoTween()
		{
			if (WrappersManagerImpl.IsPatched(2188))
			{
				WrappersManagerImpl.GetPatch(2188).__Gen_Wrap_11(this);
			}
			else
			{
				dotweenPlayer?.Dispose();
			}
		}

		public void Stop(string animationName)
		{
			if (WrappersManagerImpl.IsPatched(2189))
			{
				WrappersManagerImpl.GetPatch(2189).__Gen_Wrap_12(this, animationName);
			}
			else
			{
				if (string.IsNullOrEmpty(animationName))
				{
					return;
				}
				if ((bool)animSetting && animSetting.animationMappings.TryGetValue(animationName, out var value) && value != null)
				{
					if (value.playMode == AnimPlayMode.DOTween && value.dotweenAnimAsset != null)
					{
						StopByDOTween();
					}
					else
					{
						StopByLegacyAnimation(value.runtimeAnimClip);
					}
				}
				else if (targetAnimation != null)
				{
					targetAnimation.Stop(animationName);
				}
			}
		}

		private void StopByLegacyAnimation(AnimationClip clip)
		{
			if (WrappersManagerImpl.IsPatched(2190))
			{
				WrappersManagerImpl.GetPatch(2190).__Gen_Wrap_12(this, clip);
			}
			else if (!(targetAnimation == null) && !(clip == null))
			{
				targetAnimation.Stop(clip.name);
			}
		}

		public void StopAll()
		{
			if (WrappersManagerImpl.IsPatched(2191))
			{
				WrappersManagerImpl.GetPatch(2191).__Gen_Wrap_11(this);
				return;
			}
			m_PlayVersion++;
			if (targetAnimation == null)
			{
				targetAnimation = GetComponent<Animation>();
			}
			if (targetAnimation != null)
			{
				targetAnimation.Stop();
			}
			StopByDOTween();
		}

		public void SampleCustomAnimEvent(string animEvent, float normalizedTime)
		{
			UIAnimEventItem value;
			AnimMappingItem value2;
			if (WrappersManagerImpl.IsPatched(2192))
			{
				WrappersManagerImpl.GetPatch(2192).__Gen_Wrap_3(this, animEvent, normalizedTime);
			}
			else if ((bool)animSetting && animSetting.customEventMappings.TryGetValue(animEvent, out value) && value != null && !string.IsNullOrWhiteSpace(value.ClipName) && (!animSetting.animationMappings.TryGetValue(value.ClipName, out value2) || value2 == null || value2.playMode != AnimPlayMode.DOTween))
			{
				Animation animation = ((targetAnimation != null) ? targetAnimation : GetComponent<Animation>());
				if (!(animation == null) && !(animation.GetClip(value.ClipName) == null))
				{
					SampleNormalizedTime(animation, value.ClipName, Mathf.Clamp01(normalizedTime));
				}
			}
		}

		public void PublishEvent(string animFrameEventName)
		{
			if (WrappersManagerImpl.IsPatched(2193))
			{
				WrappersManagerImpl.GetPatch(2193).__Gen_Wrap_12(this, animFrameEventName);
			}
			else
			{
				YIUIEventInterface.Instance.PublishUIAnimFrameEvent(animFrameEventName);
			}
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(2194))
			{
				WrappersManagerImpl.GetPatch(2194).__Gen_Wrap_11(this);
				return;
			}
			m_PlayVersion++;
			DisposeDoTween();
		}

		[AsyncStateMachine(typeof(<PlayByAnimEvent>d__33))]
		public ETTask PlayByAnimEvent(UIAnimEvent animEvent, int addParentFrame = 0)
		{
			if (WrappersManagerImpl.IsPatched(1721))
			{
				return WrappersManagerImpl.GetPatch(1721).__Gen_Wrap_317(this, animEvent, addParentFrame);
			}
			<PlayByAnimEvent>d__33 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.animEvent = animEvent;
			stateMachine.addParentFrame = addParentFrame;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<PlayAnimChainAsync>d__34))]
		private ETTask PlayAnimChainAsync(UIAnimEvent animEvent, UIAnimEventItem eventItem, int delayFrame, int version)
		{
			if (WrappersManagerImpl.IsPatched(1724))
			{
				return WrappersManagerImpl.GetPatch(1724).__Gen_Wrap_316(this, animEvent, eventItem, delayFrame, version);
			}
			<PlayAnimChainAsync>d__34 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.animEvent = animEvent;
			stateMachine.eventItem = eventItem;
			stateMachine.delayFrame = delayFrame;
			stateMachine.version = version;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public void SetAnimEventOverrideDelayFrame(UIAnimEvent animEvent, int delayFrame)
		{
			if (WrappersManagerImpl.IsPatched(1738))
			{
				WrappersManagerImpl.GetPatch(1738).__Gen_Wrap_318(this, animEvent, delayFrame);
			}
			else
			{
				overrideEventDelayDic[animEvent] = delayFrame;
			}
		}

		[AsyncStateMachine(typeof(<PlayByCustomAnimEvent>d__36))]
		public ETTask PlayByCustomAnimEvent(string animEvent)
		{
			if (WrappersManagerImpl.IsPatched(1681))
			{
				return WrappersManagerImpl.GetPatch(1681).__Gen_Wrap_275(this, animEvent);
			}
			<PlayByCustomAnimEvent>d__36 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.animEvent = animEvent;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public void SetTimelineChildOverrideDelay()
		{
			if (WrappersManagerImpl.IsPatched(2181))
			{
				WrappersManagerImpl.GetPatch(2181).__Gen_Wrap_11(this);
				return;
			}
			foreach (SerializedKVPair<UIAnimationAdapter, AnimEventOverrideDelayDict> item in childAnimEventDelayDict)
			{
				if (!item.Key)
				{
					continue;
				}
				foreach (SerializedKVPair<UIAnimEvent, int> item2 in item.Value)
				{
					item.Key.SetAnimEventOverrideDelayFrame(item2.Key, item2.Value);
				}
			}
		}

		public int GetPlayDelayFrame(UIAnimEvent animEvent, int addParentFrame = 0)
		{
			if (WrappersManagerImpl.IsPatched(1723))
			{
				return WrappersManagerImpl.GetPatch(1723).__Gen_Wrap_315(this, animEvent, addParentFrame);
			}
			if (overrideEventDelayDic.ContainsKey(animEvent))
			{
				return overrideEventDelayDic[animEvent] + addParentFrame;
			}
			if ((bool)animSetting && animSetting.animationEventMappings.TryGetValue(animEvent, out var value))
			{
				return value.delayFrame + addParentFrame;
			}
			return addParentFrame;
		}

		public int GetInteractFrame(UIAnimEvent animEvent)
		{
			if (WrappersManagerImpl.IsPatched(1825))
			{
				return WrappersManagerImpl.GetPatch(1825).__Gen_Wrap_335(this, animEvent);
			}
			if (!animSetting)
			{
				return 0;
			}
			if (!animSetting.interactFrames.TryGetValue(animEvent, out var value))
			{
				return 0;
			}
			return value;
		}

		public void SetInteractFrame(UIAnimEvent animEvent, int frame)
		{
			if (WrappersManagerImpl.IsPatched(2195))
			{
				WrappersManagerImpl.GetPatch(2195).__Gen_Wrap_318(this, animEvent, frame);
			}
			else if ((bool)animSetting)
			{
				if (frame > 0)
				{
					animSetting.interactFrames[animEvent] = frame;
				}
				else
				{
					animSetting.interactFrames.Remove(animEvent);
				}
			}
		}
	}
}
