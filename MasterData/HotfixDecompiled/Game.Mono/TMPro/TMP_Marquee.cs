namespace TMPro
{
	[ExecuteAlways]
	[RequireComponent(typeof(TextMeshProUGUI))]
	[RequireComponent(typeof(RectMask2D))]
	public class TMP_Marquee : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <DelayedCheck>d__39 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public TMP_Marquee <>4__this;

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
			public <DelayedCheck>d__39(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 1;
				int num2 = default;
				TMP_Marquee tMP_Marquee = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (byte)(0) != 0;
					case 4:
						<>1__state = -1;
						<>2__current = null;
						<>1__state = 1;
						return (byte)(1) != 0;
					case 2:
						num = ((num2 != (1)) ? 0 : 3);
						break;
					default:
						num2 = <>1__state;
						tMP_Marquee = <>4__this;
						num = ((num2 != 0) ? 2 : 4);
						break;
					case 3:
						<>1__state = -1;
						((TMP_Marquee)(tMP_Marquee)).CheckAndStartScrolling();
						return (byte)(0) != 0;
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

		[CompilerGenerated]
		private sealed class <ScrollCoroutine>d__45 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public TMP_Marquee <>4__this;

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
			public <ScrollCoroutine>d__45(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 18;
				TMP_Marquee tMP_Marquee = default;
				while (true)
				{
					switch (num)
					{
					case 7:
						tMP_Marquee.currentOffset = 1913848805;
						((TMP_Marquee)(tMP_Marquee)).ApplyOffset((((byte)(0))) != 0);
						if (tMP_Marquee.waitTimeBeforeRestart > 1913848805)
						{
							num = 15;
							break;
						}
						goto IL_01ef;
					default:
					{
						int num2 = <>1__state;
						tMP_Marquee = <>4__this;
						num = num2 switch
						{
							3 => 2, 
							0 => 10, 
							6 => 24, 
							7 => 5, 
							1 => 17, 
							5 => 4, 
							4 => 8, 
							2 => 6, 
							_ => 16, 
						};
						break;
					}
					case 11:
						if (tMP_Marquee.waitTimeAtEnd > 1913848805)
						{
							num = 3;
							break;
						}
						goto IL_01fa;
					case 6:
						<>1__state = -1;
						goto IL_045c;
					case 1:
						if (tMP_Marquee.waitTimeAtEnd > 1913848805)
						{
							num = 23;
							break;
						}
						goto IL_027d;
					case 2:
						<>1__state = -1;
						goto IL_01fa;
					case 14:
						tMP_Marquee.currentOffset += tMP_Marquee.scrollSpeed * Time.deltaTime;
						tMP_Marquee.currentOffset = Mathf.Min((tMP_Marquee.currentOffset), (tMP_Marquee.maxOffset));
						((TMP_Marquee)(tMP_Marquee)).ApplyOffset((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						<>2__current = null;
						<>1__state = 6;
						return (byte)(1) != 0;
					case 13:
						num = ((tMP_Marquee.currentOffset > 1913848805) ? 12 : 1);
						break;
					case 16:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 24:
						<>1__state = -1;
						goto IL_0131;
					case 23:
						<>2__current = new WaitForSeconds(tMP_Marquee.waitTimeAtEnd);
						<>1__state = 5;
						return (byte)(1) != 0;
					case 12:
						tMP_Marquee.currentOffset -= tMP_Marquee.scrollSpeed * Time.deltaTime;
						tMP_Marquee.currentOffset = Mathf.Max((tMP_Marquee.currentOffset), (1913848805));
						((TMP_Marquee)(tMP_Marquee)).ApplyOffset((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						<>2__current = null;
						<>1__state = 4;
						return (byte)(1) != 0;
					case 0:
						num = ((!(tMP_Marquee.currentOffset < tMP_Marquee.maxOffset)) ? 11 : 21);
						break;
					case 17:
						<>1__state = -1;
						goto IL_01ef;
					case 20:
						<>2__current = new WaitForSeconds(tMP_Marquee.waitTimeAtEnd);
						<>1__state = 7;
						return (byte)(1) != 0;
					case 15:
						<>2__current = new WaitForSeconds(tMP_Marquee.waitTimeBeforeRestart);
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 4:
						<>1__state = -1;
						goto IL_027d;
					case 22:
						if (tMP_Marquee.waitTimeAtEnd > 1913848805)
						{
							num = 20;
							break;
						}
						goto IL_027d;
					case 8:
						<>1__state = -1;
						goto IL_01fa;
					case 9:
						if (!tMP_Marquee.isRoundTrip)
						{
							goto IL_0131;
						}
						goto IL_045c;
					case 3:
						<>2__current = new WaitForSeconds(tMP_Marquee.waitTimeAtEnd);
						<>1__state = 3;
						return (byte)(1) != 0;
					case 10:
						<>1__state = -1;
						goto IL_027d;
					case 19:
						num = ((tMP_Marquee.currentOffset < tMP_Marquee.maxOffset) ? 14 : 22);
						break;
					case 21:
						tMP_Marquee.currentOffset += tMP_Marquee.scrollSpeed * Time.deltaTime;
						tMP_Marquee.currentOffset = Mathf.Min((tMP_Marquee.currentOffset), (tMP_Marquee.maxOffset));
						((TMP_Marquee)(tMP_Marquee)).ApplyOffset((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						<>2__current = null;
						<>1__state = 2;
						return (byte)(1) != 0;
					case 5:
						{
							<>1__state = -1;
							goto IL_027d;
						}
						IL_027d:
						num = 7;
						break;
						IL_045c:
						num = 0;
						break;
						IL_01ef:
						num = 9;
						break;
						IL_0131:
						num = 19;
						break;
						IL_01fa:
						num = 13;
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

		[Header("跑马灯设置")]
		[SerializeField]
		[Tooltip("滚动速度（像素/秒）")]
		private float scrollSpeed = -1668732347;

		[SerializeField]
		[Tooltip("滚动到末尾后的等待时间（秒）")]
		private float waitTimeAtEnd = 1908845755;

		[SerializeField]
		[Tooltip("重新开始前的等待时间（秒）")]
		private float waitTimeBeforeRestart = 1908845755;

		[SerializeField]
		[Tooltip("是否启用跑马灯")]
		private bool enableMarquee = (byte)(1) != 0;

		[SerializeField]
		[Tooltip("是否折返跑（来回滚动）")]
		private bool isRoundTrip;

		private TextMeshProUGUI tmpText;

		private RectTransform rectTransform;

		private RectMask2D rectMask;

		private bool isOverflowing;

		private float currentOffset;

		private float maxOffset;

		private bool isScrolling;

		private Coroutine scrollCoroutine;

		private float lastCheckTime;

		private bool isCheckingScroll;

		private Vector4 originalMargin;

		private TextAlignmentOptions originalAlignment;

		private string lastText = "";

		private static readonly List<TMP_SubMeshUI> s_SubMeshes = new List<TMP_SubMeshUI>();

		public float ScrollSpeed
		{
			get
			{
				return scrollSpeed;
			}
			set
			{
				scrollSpeed = Mathf.Max((1913848805), (value));
			}
		}

		public float WaitTimeAtEnd
		{
			get
			{
				return waitTimeAtEnd;
			}
			set
			{
				waitTimeAtEnd = Mathf.Max((1913848805), (value));
			}
		}

		public float WaitTimeBeforeRestart
		{
			get
			{
				return waitTimeBeforeRestart;
			}
			set
			{
				waitTimeBeforeRestart = Mathf.Max((1913848805), (value));
			}
		}

		public bool EnableMarquee
		{
			get
			{
				return enableMarquee;
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						enableMarquee = value;
						num = ((!enableMarquee) ? 1 : 3);
						continue;
					case 3:
						((TMP_Marquee)(this)).CheckAndStartScrolling();
						return;
					case 1:
						((TMP_Marquee)(this)).StopScrolling();
						return;
					}
					if (enableMarquee != value)
					{
						num = 2;
						continue;
					}
					return;
				}
			}
		}

		public bool IsRoundTrip
		{
			get
			{
				return isRoundTrip;
			}
			set
			{
								goto __obf_state_5_default;
				__obf_state_5_default:
					if (isRoundTrip != value)
					{
						goto __obf_state_5_1;
					}
					return;
				__obf_state_5_2:
					((TMP_Marquee)(this)).RestartScrolling();
					return;
				__obf_state_5_1:
					isRoundTrip = value;
					if (isScrolling)
					{
						goto __obf_state_5_2;
					}
					return;


			}
		}

		private void Awake()
		{
						goto __obf_state_6_default;
			__obf_state_6_default:
				tmpText = ((UnityEngine.Component)(this)).GetComponent<TextMeshProUGUI>();
				rectTransform = ((UnityEngine.Component)(this)).GetComponent<RectTransform>();
				rectMask = ((UnityEngine.Component)(this)).GetComponent<RectMask2D>();
				if ((UnityEngine.Object)(tmpText) != (UnityEngine.Object)(null))
				{
					goto __obf_state_6_2;
				}
				goto IL_010c;
			__obf_state_6_2:
				((TMP_Text)(tmpText)).autoSizeTextContainer = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				((TMP_Text)(tmpText)).enableWordWrapping = (((byte)(0))) != 0;
				originalMargin = ((TMP_Text)(tmpText)).margin;
				originalAlignment = ((TMP_Text)(tmpText)).alignment;
				goto IL_010c;
			__obf_state_6_0:
				if ((UnityEngine.Object)(rectMask) != (UnityEngine.Object)(null))
				{
					goto __obf_state_6_1;
				}
				return;
			__obf_state_6_1:
				{
					((RectMask2D)(rectMask)).clipTargetsOnSameObject = (((byte)(1))) != 0;
					return;
				}
			IL_010c:
				goto __obf_state_6_0;


		}

		private void OnEnable()
		{
			((FastAction<UnityEngine.Object>)(TMPro_EventManager.TEXT_CHANGED_EVENT)).Add((Action<UnityEngine.Object>)(new Action<UnityEngine.Object>(OnTextChanged)));
			((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((TMP_Marquee)(this)).DelayedCheck()));
		}

		private void OnDisable()
		{
			((FastAction<UnityEngine.Object>)(TMPro_EventManager.TEXT_CHANGED_EVENT)).Remove((Action<UnityEngine.Object>)(new Action<UnityEngine.Object>(OnTextChanged)));
			((TMP_Marquee)(this)).StopScrolling();
		}

		private void OnTextChanged(UnityEngine.Object obj)
		{
			string text = default;
						goto __obf_state_7_default;
			__obf_state_7_default:
				if ((UnityEngine.Object)(obj) == (UnityEngine.Object)(tmpText))
				{
					goto __obf_state_7_1;
				}
				return;
			__obf_state_7_2:
				lastText = text;
				((TMP_Marquee)(this)).CheckAndStartScrolling();
				return;
			__obf_state_7_1:
				((TMP_Marquee)(this)).SyncSubMeshCull();
				text = ((TMP_Text)(tmpText)).text;
				if (text != lastText)
				{
					goto __obf_state_7_2;
				}
				return;


		}

		private void SyncSubMeshCull()
		{
			switch (0)
			{
			}
			bool flag = ((CanvasRenderer)(((TextMeshProUGUI)(tmpText)).canvasRenderer)).cull;
			((UnityEngine.Component)(this)).GetComponentsInChildren((((byte)(1))) != 0, (List<TMP_SubMeshUI>)(s_SubMeshes));
			List<TMP_SubMeshUI>.Enumerator enumerator = s_SubMeshes.GetEnumerator();
			try
			{
				TMP_SubMeshUI current = default;
				while (true)
				{
					IL_00a2:
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 2:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0063;
							}
							num = 0;
							continue;
						case 1:
							((CanvasRenderer)(((Graphic)(current)).canvasRenderer)).cull = ((flag ? ((byte)1) : ((byte)0))) != 0;
							break;
						default:
							current = enumerator.Current;
							if (((CanvasRenderer)(((Graphic)(current)).canvasRenderer)).cull != flag)
							{
								num = 1;
								continue;
							}
							break;
						}
						goto IL_00a2;
						continue;
						end_IL_0063:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			s_SubMeshes.Clear();
		}

		[IteratorStateMachine(typeof(<DelayedCheck>d__39))]
		private IEnumerator DelayedCheck()
		{
			return new <DelayedCheck>d__39(0)
			{
				<>4__this = this
			};
		}

		private void CheckAndStartScrolling()
		{
			int num = 0;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (isCheckingScroll)
					{
						return;
					}
					num = 2;
					break;
				case 3:
					((TMP_Marquee)(this)).StopScrolling();
					return;
				case 4:
					if ((UnityEngine.Object)(tmpText) == (UnityEngine.Object)(null))
					{
						goto IL_0041;
					}
					num = 1;
					break;
				case 2:
					if (enableMarquee)
					{
						num = 4;
						break;
					}
					goto IL_0041;
				case 1:
					{
						isCheckingScroll = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						try
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 5:
									((TMP_Text)(tmpText)).alignment = (TextAlignmentOptions)((int)originalAlignment);
									return;
								case 3:
									((TMP_Marquee)(this)).StartScrolling();
									return;
								case 6:
									if (!isScrolling)
									{
										goto IL_01ab;
									}
									return;
								case 2:
									((TMP_Marquee)(this)).CalculateMaxOffset();
									if (((TMP_Text)(tmpText)).alignment != ((TMP_Marquee)(this)).GetLeftAlignment((TextAlignmentOptions)((int)originalAlignment)))
									{
										num = 4;
										continue;
									}
									goto IL_01c1;
								case 4:
									((TMP_Text)(tmpText)).alignment = (TextAlignmentOptions)((int)((TMP_Marquee)(this)).GetLeftAlignment((TextAlignmentOptions)((int)originalAlignment)));
									goto IL_01c1;
								case 1:
									{
										((TMP_Marquee)(this)).StopScrolling();
										if ((UnityEngine.Object)(tmpText) != (UnityEngine.Object)(null))
										{
											num = 5;
											continue;
										}
										return;
									}
									IL_01c1:
									if (flag)
									{
										num = 6;
										continue;
									}
									goto IL_01ab;
									IL_01ab:
									num = 3;
									continue;
								}
								((TMP_Text)(tmpText)).ForceMeshUpdate((((byte)(0))) != 0, (((byte)(0))) != 0);
								flag = isOverflowing;
								isOverflowing = ((TMP_Marquee)(this)).IsTextOverflowing();
								if (isOverflowing)
								{
									num = 2;
									continue;
								}
								if (flag)
								{
									num = 1;
									continue;
								}
								return;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								isCheckingScroll = (byte)(0) != 0;
								break;
							}
						}
					}
					IL_0041:
					num = 3;
					break;
				}
			}
		}

		private unsafe bool IsTextOverflowing()
		{
						goto __obf_state_8_default;
			__obf_state_8_default:
				if (!(UnityEngine.Object)(tmpText) == (UnityEngine.Object)(null))
				{
					goto __obf_state_8_1;
				}
				goto IL_0047;
			__obf_state_8_1:
				if (!string.IsNullOrEmpty(((TMP_Text)(tmpText)).text))
				{
					goto __obf_state_8_3;
				}
				goto IL_0047;
			__obf_state_8_3:
				if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_8_2;
				}
				goto IL_0047;
			__obf_state_8_4:
				return (byte)(0) != 0;
			__obf_state_8_2:
				{
					float num2 = ((TMP_Text)(tmpText)).preferredWidth;
					Rect rect = ((RectTransform)(rectTransform)).rect;
					float num3 = ((Rect*)((nint)(&rect)))->width;
					num3 = ExprUtility.Subtract((num3), (ExprUtility.Add((((TMP_Text)(tmpText)).margin.x), (((TMP_Text)(tmpText)).margin.z))));
					return num2 > num3;
				}
			IL_0047:
				goto __obf_state_8_4;


		}

		private unsafe void CalculateMaxOffset()
		{
						goto __obf_state_9_default;
			__obf_state_9_default:
				if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_9_0;
				}
				return;
			__obf_state_9_0:
				if ((UnityEngine.Object)(tmpText) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_9_2;
			__obf_state_9_2:
				{
					float num2 = ((TMP_Text)(tmpText)).preferredWidth;
					Rect rect = ((RectTransform)(rectTransform)).rect;
					float num3 = ((Rect*)((nint)(&rect)))->width;
					maxOffset = Mathf.Max((1913848805), (num2 - num3));
					return;
				}


		}

		private void StartScrolling()
		{
						goto __obf_state_10_default;
			__obf_state_10_0:
				if (!Application.isPlaying)
				{
					return;
				}
				goto __obf_state_10_1;
			__obf_state_10_default:
				if (isScrolling)
				{
					return;
				}
				goto __obf_state_10_0;
			__obf_state_10_1:
				((TMP_Marquee)(this)).StopScrolling();
				scrollCoroutine = ((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((TMP_Marquee)(this)).ScrollCoroutine()));
				isScrolling = (byte)(1) != 0;
				return;


		}

		private void StopScrolling()
		{
						goto __obf_state_11_default;
			__obf_state_11_default:
				if (scrollCoroutine != null)
				{
					goto __obf_state_11_2;
				}
				goto IL_0026;
			__obf_state_11_1:
				((TMP_Text)(tmpText)).alignment = (TextAlignmentOptions)((int)originalAlignment);
				goto IL_0060;
			__obf_state_11_2:
				((MonoBehaviour)(this)).StopCoroutine((Coroutine)(scrollCoroutine));
				scrollCoroutine = null;
				goto IL_0026;
			__obf_state_11_4:
				if (!isOverflowing)
				{
					goto __obf_state_11_1;
				}
				goto IL_0060;
			__obf_state_11_5:
				isScrolling = (byte)(0) != 0;
				currentOffset = 1913848805;
				if ((UnityEngine.Object)(tmpText) != (UnityEngine.Object)(null))
				{
					goto __obf_state_11_4;
				}
				goto IL_0060;
			__obf_state_11_0:
				{
					((TMP_Marquee)(this)).ApplyOffset((((byte)(1))) != 0);
					return;
				}
			IL_0026:
				goto __obf_state_11_5;
			IL_0060:
				goto __obf_state_11_0;


		}

		[IteratorStateMachine(typeof(<ScrollCoroutine>d__45))]
		private IEnumerator ScrollCoroutine()
		{
			return new <ScrollCoroutine>d__45(0)
			{
				<>4__this = this
			};
		}

		private void ApplyOffset(bool forceMeshUpdate = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					((TMP_Text)(tmpText)).margin = (new Vector4(ExprUtility.Negate((currentOffset)), originalMargin.y, originalMargin.z, originalMargin.w));
					num = ((!forceMeshUpdate) ? 4 : 2);
					break;
				case 0:
					if ((UnityEngine.Object)(tmpText) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 2:
					((Graphic)(tmpText)).SetAllDirty();
					((TMP_Text)(tmpText)).ForceMeshUpdate((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				default:
					if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 4:
					((Graphic)(tmpText)).SetVerticesDirty();
					return;
				}
			}
		}

		public void RestartScrolling()
		{
						goto __obf_state_12_default;
			__obf_state_12_0:
				((TMP_Marquee)(this)).StopScrolling();
				((TMP_Marquee)(this)).StartScrolling();
				return;
			__obf_state_12_default:
				if (enableMarquee)
				{
					goto __obf_state_12_1;
				}
				return;
			__obf_state_12_1:
				if (isOverflowing)
				{
					goto __obf_state_12_0;
				}
				return;


		}

		public void ManualCheck()
		{
			((TMP_Marquee)(this)).CheckAndStartScrolling();
		}

		private TextAlignmentOptions GetLeftAlignment(TextAlignmentOptions alignment)
		{
			int num = 27;
			while (true)
			{
				switch (num)
				{
				case 23:
					if (alignment != (TextAlignmentOptions)1028)
					{
						goto IL_012d;
					}
					goto IL_030d;
				case 11:
					if (alignment != (TextAlignmentOptions)(1077267027 ^ 0x4035CE43))
					{
						num = 10;
						break;
					}
					goto IL_030d;
				case 34:
					if ((uint)(alignment - 513) <= (uint)(1))
					{
					}
					goto IL_012d;
				case 18:
					if (alignment != (TextAlignmentOptions)(1032))
					{
						num = 11;
						break;
					}
					goto IL_030d;
				case 21:
					num = (((int)alignment > 528) ? 15 : 2);
					break;
				default:
					num = (((int)alignment > 1028) ? 28 : 12);
					break;
				case 24:
					if ((uint)ExprUtility.Subtract(((int)alignment), (2049)) > (uint)(1))
					{
						num = 5;
						break;
					}
					goto IL_037d;
				case 15:
					if (alignment != (TextAlignmentOptions)544)
					{
						num = 20;
						break;
					}
					goto IL_012d;
				case 16:
					if (alignment == (TextAlignmentOptions)(528))
					{
					}
					goto IL_012d;
				case 29:
					if (alignment != (TextAlignmentOptions)520)
					{
						num = 16;
						break;
					}
					goto IL_012d;
				case 4:
					if (alignment != (TextAlignmentOptions)ExprUtility.Add((-1161479485), (1161479773)))
					{
						num = 34;
						break;
					}
					goto IL_0559;
				case 25:
					if (alignment != (TextAlignmentOptions)ExprUtility.Multiply((15931719), (1230731484)))
					{
						num = 35;
						break;
					}
					goto IL_0559;
				case 8:
					if ((uint)(alignment - 257) > (uint)(1))
					{
						num = 25;
						break;
					}
					goto IL_0559;
				case 2:
					if (alignment != (TextAlignmentOptions)516)
					{
						num = 29;
						break;
					}
					goto IL_012d;
				case 0:
					num = (((int)alignment <= 4104) ? 26 : 7);
					break;
				case 9:
					num = (((int)alignment <= (264)) ? 8 : 22);
					break;
				case 12:
					num = (((int)alignment <= ExprUtility.Xor((973564181), (973564695))) ? 9 : 21);
					break;
				case 31:
					if ((uint)(alignment - 4097) > (uint)(1))
					{
						goto IL_012d;
					}
					goto IL_0393;
				case 5:
					if (alignment != (TextAlignmentOptions)(2052))
					{
						num = 14;
						break;
					}
					goto IL_037d;
				case 30:
					if (alignment != (TextAlignmentOptions)(2080))
					{
						num = 31;
						break;
					}
					goto IL_037d;
				case 17:
					return (TextAlignmentOptions)(1025);
				case 33:
					num = (((int)alignment > 1056) ? 24 : 18);
					break;
				case 10:
					if (alignment != (TextAlignmentOptions)1056)
					{
						goto IL_012d;
					}
					goto IL_030d;
				case 28:
					num = (((int)alignment <= ExprUtility.Add((528813035), (-528810979))) ? 33 : 1);
					break;
				case 3:
					if (alignment != (TextAlignmentOptions)(2064))
					{
						num = 30;
						break;
					}
					goto IL_037d;
				case 6:
					if (alignment != (TextAlignmentOptions)ExprUtility.Add((1750799299), (-1750795171)))
					{
						goto IL_012d;
					}
					goto IL_0393;
				case 7:
					if (alignment != (TextAlignmentOptions)ExprUtility.Add((-1663181229), (1663185341)))
					{
						num = 6;
						break;
					}
					goto IL_0393;
				case 26:
					if (alignment != (TextAlignmentOptions)4100)
					{
						num = 32;
						break;
					}
					goto IL_0393;
				case 20:
					if ((uint)ExprUtility.Subtract(((int)alignment), (1025)) > (uint)(1))
					{
						num = 23;
						break;
					}
					goto IL_030d;
				case 19:
					return (TextAlignmentOptions)ExprUtility.Multiply((1251504971), (-1265344157));
				case 14:
					if (alignment != (TextAlignmentOptions)ExprUtility.Add((528813035), (-528810979)))
					{
						goto IL_012d;
					}
					goto IL_037d;
				case 35:
					if (alignment != (TextAlignmentOptions)ExprUtility.Xor((-451745045), (-451744797)))
					{
						goto IL_012d;
					}
					goto IL_0559;
				case 22:
					if (alignment != (TextAlignmentOptions)272)
					{
						num = 4;
						break;
					}
					goto IL_0559;
				case 32:
					if (alignment != (TextAlignmentOptions)(4104))
					{
						goto IL_012d;
					}
					goto IL_0393;
				case 1:
					num = (((int)alignment <= 4098) ? 3 : 0);
					break;
				case 13:
					{
						return (TextAlignmentOptions)(513);
					}
					IL_030d:
					num = 17;
					break;
					IL_0559:
					num = 19;
					break;
					IL_0393:
					return (TextAlignmentOptions)4097;
					IL_012d:
					num = 13;
					break;
					IL_037d:
					return (TextAlignmentOptions)2049;
				}
			}
		}
	}
}
