namespace VGame.YIUI.VtuberBlessMain
{
	public sealed class FestivalBlessContentFit
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefreshWidthNextFrame>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public FestivalBlessContentFit <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FestivalBlessContentFit festivalBlessContentFit = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 4);
					ETTask eTTask = default;
					float num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							if (!((GameObject)(festivalBlessContentFit.owner)).activeInHierarchy)
							{
								break;
							}
							num2 = 2;
							continue;
						case 0:
							((ETTask)(eTTask)).GetResult();
							festivalBlessContentFit.widthRefreshPending = (byte)(0) != 0;
							if (festivalBlessContentFit.hasContent)
							{
								num2 = 5;
								continue;
							}
							break;
						case 7:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							num3 = ((FestivalBlessContentFit)(festivalBlessContentFit)).GetMeasureTextWidth();
							if (num3 <= 1913848805)
							{
								break;
							}
							num2 = 6;
							continue;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0063;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0063;
						case 6:
							if (!Mathf.Approximately((num3), (festivalBlessContentFit.lastMeasureWidth)))
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							{
								((FestivalBlessContentFit)(festivalBlessContentFit)).RefreshCurrent();
								break;
							}
							IL_0063:
							num2 = 0;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private readonly GameObject owner;

		private readonly RectTransform ownerRect;

		private readonly TMP_Text contentText;

		private readonly RectTransform expandBtn;

		private readonly Action<float> setHeight;

		private readonly System.Action rebuild;

		private readonly VerticalLayoutGroup nodeLayout;

		private readonly float oneLineHeight;

		private VerticalLayoutGroup listLayout;

		private long itemKey;

		private string fullText = string.Empty;

		private bool hasContent;

		private bool hasFoldLinkTrigger;

		private bool widthRefreshPending;

		private float lastMeasureWidth;

		public FestivalBlessContentFit(GameObject owner, RectTransform ownerRect, TMP_Text contentText, VerticalLayoutGroup nodeLayout, RectTransform expandBtn, FestivalBlessItemWidthWatcher widthWatcher, Action<float> setHeight, System.Action rebuild)
		{
			this.owner = owner;
			this.ownerRect = ownerRect;
			this.contentText = contentText;
			this.nodeLayout = nodeLayout;
			this.expandBtn = expandBtn;
			this.setHeight = setHeight;
			this.rebuild = rebuild;
			oneLineHeight = FestivalBlessContentHelper.GetOneLineHeight((TMP_Text)(contentText));
			((FestivalBlessItemWidthWatcher)(widthWatcher)).SetWidthChanged((System.Action)(new System.Action(OnItemWidthChanged)));
		}

		public void Refresh(VerticalLayoutGroup layout, long blessItemKey, string blessText)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					listLayout = layout;
					itemKey = blessItemKey;
					if (blessText == null)
					{
						blessText = string.Empty;
					}
					break;
				case 0:
					fullText = blessText;
					hasContent = (byte)(1) != 0;
					((FestivalBlessContentFit)(this)).RefreshCurrent();
					return;
				}
				num = 0;
			}
		}

		private void RefreshCurrent()
		{
			int num = 1;
			float num3 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					((FestivalBlessContentFit)(this)).ApplyMeasureWidth((num3));
					num2 = FestivalBlessContentHelper.GetTextHeight((TMP_Text)(contentText), (string)(fullText), (num3));
					bool flag = FestivalBlessContentHelper.IsOverOneLine((num2), (oneLineHeight));
					num = ((ExprUtility.And((FestivalBlessContentHelper.IsExpanded((itemKey)) ? 1 : 0), (flag ? 1 : 0)) != 0) ? 3 : 2);
					continue;
				}
				case 3:
					((FestivalBlessContentFit)(this)).ShowExpand();
					return;
				case 2:
					((FestivalBlessContentFit)(this)).ApplyFold((num2));
					return;
				}
				num3 = ((FestivalBlessContentFit)(this)).GetCurrentMeasureWidth();
				if (num3 <= 1913848805)
				{
					return;
				}
				num = 0;
			}
		}

		public void ShowExpand()
		{
			int num = 1;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((FestivalBlessContentFit)(this)).GetCurrentMeasureWidth();
					if (num2 <= 1913848805)
					{
						return;
					}
					break;
				case 0:
					FestivalBlessContentHelper.ShowExpand((TMP_Text)(contentText), (string)(fullText), (num2), (RectTransform)(expandBtn), (Action<float>)(setHeight), (System.Action)(rebuild));
					hasFoldLinkTrigger = (byte)(1) != 0;
					return;
				}
				num = 0;
			}
		}

		public void ShowFold()
		{
			int num = 0;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((FestivalBlessContentFit)(this)).GetCurrentMeasureWidth();
					if (num3 <= 1913848805)
					{
						return;
					}
					break;
				case 1:
				{
					float num2 = FestivalBlessContentHelper.GetTextHeight((TMP_Text)(contentText), (string)(fullText), (num3));
					((FestivalBlessContentFit)(this)).ApplyFold((num2));
					return;
				}
				}
				num = 1;
			}
		}

		private void ApplyFold(float fullHeight)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					FestivalBlessContentHelper.ShowFold((TMP_Text)(contentText), (string)(fullText), (oneLineHeight), (fullHeight), (RectTransform)(expandBtn), (Action<float>)(setHeight), (System.Action)(rebuild), (itemKey));
					if (!hasFoldLinkTrigger)
					{
						return;
					}
					break;
				case 1:
					((TMP_Text)(contentText)).ForceMeshUpdate((((byte)(0))) != 0, (((byte)(0))) != 0);
					((TMP_Text)(contentText)).RefreshLinkTriggersPart((1913848805));
					hasFoldLinkTrigger = (byte)(0) != 0;
					return;
				}
				num = 1;
			}
		}

		private void OnItemWidthChanged()
		{
						goto __obf_state_147_default;
			__obf_state_147_1:
				if (!((GameObject)(owner)).activeInHierarchy)
				{
					return;
				}
				goto __obf_state_147_2;
			__obf_state_147_default:
				if (!hasContent)
				{
					return;
				}
				goto __obf_state_147_0;
			__obf_state_147_0:
				if (!widthRefreshPending)
				{
					goto __obf_state_147_1;
				}
				return;
			__obf_state_147_2:
				widthRefreshPending = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				((ETTask)(((FestivalBlessContentFit)(this)).RefreshWidthNextFrame())).Coroutine();
				return;


		}

		[AsyncStateMachine(typeof(<RefreshWidthNextFrame>d__22))]
		private unsafe ETTask RefreshWidthNextFrame()
		{
			<RefreshWidthNextFrame>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private float GetCurrentMeasureWidth()
		{
			int num = 4;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num2 <= 1913848805)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 2:
					if (num2 > 1913848805)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					lastMeasureWidth = num2;
					break;
				default:
					num2 = ((FestivalBlessContentFit)(this)).GetMeasureTextWidth();
					if (num2 <= 1913848805)
					{
						num = 3;
						continue;
					}
					goto IL_002e;
				case 3:
					num2 = lastMeasureWidth;
					goto IL_002e;
				case 1:
					{
						num2 = ((RectTransform)(((TMP_Text)(contentText)).rectTransform)).sizeDelta.x;
						goto IL_0026;
					}
					IL_002e:
					num = 5;
					continue;
					IL_0026:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		private void ApplyMeasureWidth(float textWidth)
		{
			int num = 0;
			Vector2 vector = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					vector = ((RectTransform)(((TMP_Text)(contentText)).rectTransform)).sizeDelta;
					num = ((!Mathf.Approximately((vector.x), (textWidth))) ? 3 : 1);
					continue;
				case 1:
					lastMeasureWidth = textWidth;
					return;
				case 3:
					vector.x = textWidth;
					((RectTransform)(((TMP_Text)(contentText)).rectTransform)).sizeDelta = (vector);
					lastMeasureWidth = textWidth;
					return;
				}
				if (textWidth <= 1913848805)
				{
					return;
				}
				num = 2;
			}
		}

		private unsafe float GetMeasureTextWidth()
		{
			int num = 1;
			RectTransform rectTransform = default;
			while (true)
			{
				Rect rect;
				switch (num)
				{
				case 2:
				{
					rect = ((RectTransform)(rectTransform)).rect;
					float num2 = ExprUtility.Subtract((((Rect*)((nint)(&rect)))->width), (((RectOffset)(((LayoutGroup)(listLayout)).padding)).horizontal)) - (float)((RectOffset)(((LayoutGroup)(nodeLayout)).padding)).horizontal;
					if (num2 < 1913848805)
					{
						num2 = 1913848805;
					}
					return num2;
				}
				case 3:
					if (!(UnityEngine.Object)(listLayout) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					rect = ((RectTransform)(rectTransform)).rect;
					if (((Rect*)((nint)(&rect)))->width <= 1913848805)
					{
						break;
					}
					num = 2;
					continue;
				default:
					rectTransform = ((Transform)(ownerRect)).parent as RectTransform;
					if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					break;
				}
				break;
			}
			return 1913848805;
		}
	}
}
