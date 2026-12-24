namespace VGame.Mono.YIUI.Tips
{
	public class CommonTipsItem : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <WaitForAnimatorComplete>d__18 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public CommonTipsItem <>4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <WaitForAnimatorComplete>d__18(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private unsafe bool MoveNext()
			{
				int num = 9;
				CommonTipsItem commonTipsItem = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						<>1__state = -1;
						goto IL_0120;
					case 7:
						return (byte)(0) != 0;
					case 4:
						<>2__current = null;
						<>1__state = 2;
						return (byte)(1) != 0;
					case 10:
						if (!((Animator)(commonTipsItem.animator)).IsInTransition((ExprUtility.Multiply((-1691519837), (0)))))
						{
							num = 3;
							break;
						}
						goto IL_004d;
					case 1:
					{
						AnimatorStateInfo animatorStateInfo = ((Animator)(commonTipsItem.animator)).GetCurrentAnimatorStateInfo((0));
						if (!(((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->normalizedTime < 1908845755))
						{
							num = 10;
							break;
						}
						goto IL_004d;
					}
					default:
					{
						int num2 = <>1__state;
						commonTipsItem = <>4__this;
						num = num2 switch
						{
							1 => 2, 
							0 => 8, 
							2 => 0, 
							_ => 7, 
						};
						break;
					}
					case 6:
						<>2__current = null;
						<>1__state = 1;
						return (byte)(1) != 0;
					case 5:
						return (byte)(0) != 0;
					case 8:
						<>1__state = -1;
						num = ((!(UnityEngine.Object)(commonTipsItem.animator) == (UnityEngine.Object)(null)) ? 6 : 5);
						break;
					case 2:
						<>1__state = -1;
						goto IL_0120;
					case 3:
						{
							Log.Info((string)("CommonTipsItem: Animator 动画播放完成，调用回调"));
							((CommonTipsItem)(commonTipsItem)).InvokeCallback();
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_0120:
						num = 1;
						break;
						IL_004d:
						num = 4;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		private TextMeshProUGUI textComponent;

		private Image iconImage;

		private CanvasGroup canvasGroup;

		private RectTransform rectTransform;

		private Sequence fadeSequence;

		private Action<CommonTipsItem> onCompleteCallback;

		private bool isShowing;

		private Vector2 originalPosition;

		private bool isCallbackInvoked;

		private Animator animator;

		private const string OUT_ANIMATION_NAME = "Out";

		public bool IsShowing => isShowing;

		private void Awake()
		{
			((CommonTipsItem)(this)).InitializeComponents();
		}

		private void InitializeComponents()
		{
			Transform transform = default;
						goto __obf_state_155_default;
			__obf_state_155_8:
				iconImage = ((UnityEngine.Component)(transform)).GetComponent<Image>();
				goto IL_0233;
			__obf_state_155_7:
				originalPosition = ((RectTransform)(rectTransform)).anchoredPosition;
				goto IL_00e3;
			__obf_state_155_default:
				if ((UnityEngine.Object)(textComponent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_155_1;
				}
				goto IL_00c2;
			__obf_state_155_10:
				if ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
				{
					goto __obf_state_155_11;
				}
				return;
			__obf_state_155_11:
				animator = ((UnityEngine.Component)(this)).GetComponent<Animator>();
				return;
			__obf_state_155_3:
				if ((UnityEngine.Object)(iconImage) == (UnityEngine.Object)(null))
				{
					goto __obf_state_155_13;
				}
				goto IL_0233;
			__obf_state_155_0:
				canvasGroup = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<CanvasGroup>();
				goto IL_007c;
			__obf_state_155_9:
				canvasGroup = ((UnityEngine.Component)(this)).GetComponent<CanvasGroup>();
				if ((UnityEngine.Object)(canvasGroup) == (UnityEngine.Object)(null))
				{
					goto __obf_state_155_0;
				}
				goto IL_007c;
			__obf_state_155_1:
				textComponent = ((UnityEngine.Component)(this)).GetComponentInChildren<TextMeshProUGUI>();
				if ((UnityEngine.Object)(textComponent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_155_6;
				}
				goto IL_00c2;
			__obf_state_155_6:
				Log.Error((string)("CommonTipsItem: 找不到 TextMeshProUGUI 组件"));
				goto IL_00c2;
			__obf_state_155_13:
				transform = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("iconImg"));
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_155_8;
				}
				goto IL_0233;
			__obf_state_155_4:
				rectTransform = ((UnityEngine.Component)(this)).GetComponent<RectTransform>();
				if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_155_7;
				}
				goto IL_00e3;
			__obf_state_155_12:
				if ((UnityEngine.Object)(canvasGroup) == (UnityEngine.Object)(null))
				{
					goto __obf_state_155_9;
				}
				goto IL_007c;
			__obf_state_155_5:
				{
					if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						goto __obf_state_155_4;
					}
					goto IL_00e3;
				}
			IL_0233:
				goto __obf_state_155_12;
			IL_00c2:
				goto __obf_state_155_3;
			IL_007c:
				goto __obf_state_155_5;
			IL_00e3:
				goto __obf_state_155_10;


		}

		public void Reset()
		{
						goto __obf_state_156_default;
			__obf_state_156_3:
				((RectTransform)(rectTransform)).anchoredPosition = (originalPosition);
				goto IL_012e;
			__obf_state_156_default:
				((CommonTipsItem)(this)).KillAnimation();
				isShowing = (byte)(0) != 0;
				isCallbackInvoked = (byte)(0) != 0;
				if ((UnityEngine.Object)(canvasGroup) != (UnityEngine.Object)(null))
				{
					goto __obf_state_156_1;
				}
				goto IL_00ec;
			__obf_state_156_5:
				if ((UnityEngine.Object)(textComponent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_156_2;
				}
				goto IL_017b;
			__obf_state_156_7:
				((GameObject)(((UnityEngine.Component)(iconImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			__obf_state_156_4:
				if ((UnityEngine.Object)(iconImage) != (UnityEngine.Object)(null))
				{
					goto __obf_state_156_7;
				}
				return;
			__obf_state_156_1:
				((CanvasGroup)(canvasGroup)).alpha = (1913848805);
				goto IL_00ec;
			__obf_state_156_0:
				if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_156_3;
				}
				goto IL_012e;
			__obf_state_156_2:
				{
					((TMP_Text)(textComponent)).text = (string)("");
					goto IL_017b;
				}
			IL_012e:
				goto __obf_state_156_5;
			IL_00ec:
				goto __obf_state_156_0;
			IL_017b:
				goto __obf_state_156_4;


		}

		public Image GetIconImage()
		{
			((CommonTipsItem)(this)).InitializeComponents();
			return iconImage;
		}

		public void SetIconVisible(bool show)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((CommonTipsItem)(this)).InitializeComponents();
					if ((UnityEngine.Object)(iconImage) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((GameObject)(((UnityEngine.Component)(iconImage)).gameObject)).SetActive(((show ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		public void Show(string text, int durationMs, Action<CommonTipsItem> onComplete = null)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 4:
					((CommonTipsItem)(this)).KillAnimation();
					isShowing = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((TMP_Text)(textComponent)).text = (string)(text);
					Log.Info((string)($"CommonTipsItem: 设置文本 = {text}, durationMs = {durationMs}"));
					onCompleteCallback = onComplete;
					if ((UnityEngine.Object)(canvasGroup) != (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					goto IL_0140;
				case 7:
					((CanvasGroup)(canvasGroup)).alpha = (1908845755);
					goto IL_0140;
				default:
					((CommonTipsItem)(this)).InitializeComponents();
					if ((UnityEngine.Object)(textComponent) == (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					goto IL_0183;
				case 5:
					if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					((RectTransform)(rectTransform)).anchoredPosition = (originalPosition);
					break;
				case 0:
					num = ((!(UnityEngine.Object)(textComponent) == (UnityEngine.Object)(null)) ? 4 : 1);
					continue;
				case 3:
					textComponent = ((UnityEngine.Component)(this)).GetComponentInChildren<TextMeshProUGUI>();
					goto IL_0183;
				case 1:
					{
						Log.Error((string)("CommonTipsItem: textComponent 为空，无法显示文本"));
						return;
					}
					IL_0183:
					num = 0;
					continue;
					IL_0140:
					num = 5;
					continue;
				}
				break;
			}
			try
			{
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						Log.Error((string)("CommonTipsItem: DOTween.Sequence() 返回 null"));
						return;
					default:
						fadeSequence = DOTween.Sequence();
						num = ((fadeSequence == null) ? 1 : 0);
						break;
					case 0:
					{
						float num2 = ExprUtility.Divide((durationMs), (474423589));
						((Sequence)(fadeSequence)).AppendInterval((num2));
						((Sequence)(fadeSequence)).AppendCallback((TweenCallback)((TweenCallback)(() =>
						{
							Log.Info((string)("CommonTipsItem: 间隔结束，开始播放out动效"));
							((CommonTipsItem)(this)).PlayOutAnimation();
						})));
						TweenExtensions.Play((Sequence)(fadeSequence));
						Log.Info((string)($"CommonTipsItem: DOTween序列已创建并播放，等待 {num2} 秒"));
						return;
					}
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception arg = ex;
				Log.Error((string)($"CommonTipsItem: 创建DOTween序列时发生异常: {arg}"));
			}
		}

		public void PlayOutAnimation()
		{
			int num = 1;
			Action<CommonTipsItem> action = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!isShowing) ? 2 : 0);
					break;
				case 2:
					Log.Warning((string)("CommonTipsItem: PlayOutAnimation 被调用但 isShowing 为 false"));
					return;
				case 0:
					Log.Info((string)("CommonTipsItem: 开始播放out动效"));
					isShowing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((CommonTipsItem)(this)).KillAnimation();
					if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
					{
						try
						{
							switch (0)
							{
							}
							((Animator)(animator)).Play((string)("Out"));
							Log.Info((string)("CommonTipsItem: 使用 Animator 播放动画 'Out'"));
							((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((CommonTipsItem)(this)).WaitForAnimatorComplete()));
							return;
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
							{
								Exception arg = ex;
								Log.Warning((string)($"CommonTipsItem: 播放 Animator 动画失败: {arg}，使用 DOTween"));
								break;
							}
							}
						}
					}
					try
					{
						num = 6;
						while (true)
						{
							switch (num)
							{
							case 2:
								if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
								{
									num = 4;
									break;
								}
								goto IL_0245;
							case 1:
								return;
							case 4:
							{
								TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore2 = ((RectTransform)(rectTransform)).DOAnchorPosY((((RectTransform)(rectTransform)).anchoredPosition.y + -1668732347), (-1530698754), (((byte)(0))) != 0);
								((Sequence)(fadeSequence)).Join((DG.Tweening.Tween)(tweenerCore2));
								goto IL_0245;
							}
							case 5:
							{
								TweenerCore<float, float, FloatOptions> tweenerCore = ((CanvasGroup)(canvasGroup)).DOFade((1913848805), (-1530698754));
								((Sequence)(fadeSequence)).Join((DG.Tweening.Tween)(tweenerCore));
								goto IL_0239;
							}
							default:
								fadeSequence = DOTween.Sequence();
								num = ((fadeSequence == null) ? 7 : 0);
								break;
							case 7:
							{
								Log.Error((string)("CommonTipsItem: DOTween.Sequence() 返回 null"));
								Action<CommonTipsItem> action2 = onCompleteCallback;
								if (action2 == null)
								{
									action = action2;
									num = 1;
								}
								else
								{
									action = action2;
									num = 8;
								}
								break;
							}
							case 8:
								action(this);
								return;
							case 0:
								if ((UnityEngine.Object)(canvasGroup) != (UnityEngine.Object)(null))
								{
									num = 5;
									break;
								}
								goto IL_0239;
							case 3:
								{
									((Sequence)(fadeSequence)).OnComplete((TweenCallback)((TweenCallback)(() =>
									{
										Log.Info((string)("CommonTipsItem: out动效完成，调用回调"));
										((CommonTipsItem)(this)).InvokeCallback();
									})));
									TweenExtensions.Play((Sequence)(fadeSequence));
									Log.Info((string)("CommonTipsItem: DOTween out动效已开始播放"));
									return;
								}
								IL_0239:
								num = 2;
								break;
								IL_0245:
								num = 3;
								break;
							}
						}
					}
					catch (Exception ex2)
					{
						switch (0)
						{
						}
						Exception arg2 = ex2;
						Log.Error((string)($"CommonTipsItem: 播放out动效时发生异常: {arg2}"));
						((CommonTipsItem)(this)).InvokeCallback();
						return;
					}
				}
			}
		}

		[IteratorStateMachine(typeof(<WaitForAnimatorComplete>d__18))]
		private IEnumerator WaitForAnimatorComplete()
		{
			return new <WaitForAnimatorComplete>d__18(0)
			{
				<>4__this = this
			};
		}

		private void InvokeCallback()
		{
			int num = 2;
			Action<CommonTipsItem> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.Warning((string)("CommonTipsItem: 回调已被调用过，跳过重复调用"));
					return;
				default:
					num = ((!isCallbackInvoked) ? 0 : 1);
					break;
				case 0:
					isCallbackInvoked = (byte)(1) != 0;
					try
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								return;
							case 0:
								action(this);
								return;
							}
							Action<CommonTipsItem> action2 = onCompleteCallback;
							if (action2 == null)
							{
								action = action2;
								num = 1;
							}
							else
							{
								action = action2;
								num = 0;
							}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Exception arg = ex;
						Log.Error((string)($"CommonTipsItem: 回调执行时发生异常: {arg}"));
						return;
					}
				}
			}
		}

		public void KillAnimation()
		{
			int num = 2;
			Sequence sequence = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 3:
					((DG.Tweening.Tween)(sequence)).Kill((((byte)(0))) != 0);
					goto case 0;
				case 1:
					fadeSequence = null;
					return;
				}
				Sequence sequence2 = fadeSequence;
				if (sequence2 == null)
				{
					sequence = sequence2;
					num = 0;
				}
				else
				{
					sequence = sequence2;
					num = 3;
				}
			}
		}

		private void OnDestroy()
		{
			((CommonTipsItem)(this)).KillAnimation();
		}
	}
}
