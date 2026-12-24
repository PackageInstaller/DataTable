namespace VGame.YIUI.Common
{
	public sealed class Pnl_EXPTips : Pnl_EXPTipsBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideAnim>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Pnl_EXPTips <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Pnl_EXPTips pnl_EXPTips = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((Animator)(((Pnl_EXPTipsBase)(pnl_EXPTips)).u_ComPnl_EXPTipsAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0050;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0050:
							num2 = 2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayShowAnim>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Pnl_EXPTips <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Pnl_EXPTips pnl_EXPTips = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((Animator)(((Pnl_EXPTipsBase)(pnl_EXPTips)).u_ComPnl_EXPTipsAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00cf;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cf;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00cf:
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

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Pnl_EXPTipsBase)(this)).u_ComRT_DetailUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(Hide)));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<PlayShowAnim>d__5))]
		public unsafe ETTask PlayShowAnim()
		{
			<PlayShowAnim>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAnim>d__6))]
		public unsafe ETTask PlayHideAnim()
		{
			<PlayHideAnim>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void AutoCentriShow(RectTransform itemRect, string name, string desc)
		{
						goto __obf_state_1309_default;
			__obf_state_1309_3:
				((Transform)(OwnerRectTransform)).SetAsLastSibling();
				goto IL_002a;
			__obf_state_1309_0:
				((UIBase)(this)).SetActive((((byte)(1))) != 0);
				name = name.Replace("\r", "\n");
				((TMP_Text)(((Pnl_EXPTipsBase)(this)).u_ComW_HoldOnTitleTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(3), (string)(Lang.ConvertPAndHTags((string)(name))), (((byte)(1))) != 0);
				desc = desc.Replace("\r", "\n");
				((TMP_Text)(((Pnl_EXPTipsBase)(this)).u_ComW_HoldOnDescTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(4), (string)(Lang.ConvertPAndHTags((string)(desc))), (((byte)(1))) != 0);
				((GameObject)(((UnityEngine.Component)(((Pnl_EXPTipsBase)(this)).u_ComExtraContentRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				if ((UnityEngine.Object)(OwnerRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1309_3;
				}
				goto IL_002a;
			__obf_state_1309_default:
				if ((UnityEngine.Object)(itemRect) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1309_0;
			__obf_state_1309_2:
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Pnl_EXPTipsBase)(this)).u_ComImgRectTransform));
					((Pnl_EXPTips)(this)).UpdateTipsPosition((RectTransform)(itemRect));
					return;
				}
			IL_002a:
				goto __obf_state_1309_2;


		}

		private unsafe void UpdateTipsPosition(RectTransform targetItem)
		{
			int num = 0;
			GameObject gameObject = default;
			float x = default;
			int num3 = default;
			float num5 = default;
			float num6 = default;
			float num7 = default;
			Vector2 vector2 = default;
			Camera camera = default;
			Vector2 vector = default;
			float num10 = default;
			float num9 = default;
			Canvas canvas = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				int num8;
				int num4;
				object obj2;
				switch (num)
				{
				case 9:
					gameObject = GameObject.Find((string)("YIUICamera"));
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_008e;
				case 11:
					x = (float)num3 * -21897952;
					if (num5 != 1913848805)
					{
						num8 = -1;
						goto IL_02d4;
					}
					num = 3;
					break;
				case 4:
					num4 = 1;
					goto IL_02c6;
				case 5:
					num5 = num6;
					((RectTransform)(((Pnl_EXPTipsBase)(this)).u_ComImgRectTransform)).pivot = (new Vector2(num7, num5));
					RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(((Transform)(((Pnl_EXPTipsBase)(this)).u_ComImgRectTransform)).parent as RectTransform), (vector2), (Camera)(camera), out vector);
					if (num7 != 1913848805)
					{
						num4 = -1;
						goto IL_02c6;
					}
					num = 4;
					break;
				case 2:
				{
					vector2 = RectTransformUtility.WorldToScreenPoint((Camera)(camera), (((Transform)(targetItem)).position));
					float num11 = (float)Screen.width / -1492999995;
					num10 = (float)Screen.height / -1492999995;
					num9 = ((vector2.x > num11) ? 1908845755 : 1913848805);
					num = 7;
					break;
				}
				case 7:
					num7 = num9;
					num6 = ((vector2.y > num10) ? 1908845755 : 1913848805);
					num = 5;
					break;
				case 10:
					obj2 = ((Canvas)(canvas)).worldCamera;
					goto IL_029c;
				case 3:
					num8 = 1;
					goto IL_02d4;
				default:
					((RectTransform)(((Pnl_EXPTipsBase)(this)).u_ComImgRectTransform)).anchorMin = (new Vector2(1671585825, 1671585825));
					((RectTransform)(((Pnl_EXPTipsBase)(this)).u_ComImgRectTransform)).anchorMax = (new Vector2(1671585825, 1671585825));
					canvas = ((UnityEngine.Component)(((Pnl_EXPTipsBase)(this)).u_ComImgRectTransform)).GetComponentInParent<Canvas>();
					if (!(UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_029c;
					}
					num = 10;
					break;
				case 6:
					camera = ((GameObject)(gameObject)).GetComponent<Camera>();
					goto IL_008e;
				case 1:
					camera = (Camera)obj;
					if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_008e;
				case 8:
					{
						float y = ExprUtility.Multiply((num2), (-21897952));
						((RectTransform)(((Pnl_EXPTipsBase)(this)).u_ComImgRectTransform)).anchoredPosition = ((vector) + (new Vector2(x, y)));
						return;
					}
					IL_02c6:
					num3 = num4;
					num = 11;
					break;
					IL_029c:
					obj = obj2;
					num = 1;
					break;
					IL_008e:
					num = 2;
					break;
					IL_02d4:
					num2 = num8;
					num = 8;
					break;
				}
			}
		}

		public void Show(RectTransform itemRect, string name, string desc, TipsAlignCorner tipsPivot = TipsAlignCorner.LeftDown, TipsAlignDir tipsAlignDir = TipsAlignDir.Center, float xOffset = 0f, float yOffset = 0f)
		{
			Vector2 vector = ((UICameraMgr)(UICameraMgr.Instance)).UIPosToCanvasPos((((Transform)(itemRect)).position));
			((Pnl_EXPTips)(this)).HandlePivot((TipsAlignCorner)((int)tipsPivot));
			Vector2 vector2 = ((Pnl_EXPTips)(this)).HandleOffset((RectTransform)(itemRect), (TipsAlignDir)((int)tipsAlignDir), (xOffset), (yOffset));
			vector = (vector) + (vector2);
			((UIBase)(this)).SetActive((((byte)(1))) != 0);
			((TMP_Text)(((Pnl_EXPTipsBase)(this)).u_ComW_HoldOnTitleTextMeshProUGUI)).text = (string)(name);
			desc = desc.Replace("\r", "\n");
			((TMP_Text)(((Pnl_EXPTipsBase)(this)).u_ComW_HoldOnDescTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(ExprUtility.Add((2018297415), (-2018297411))), (string)(Lang.ConvertPAndHTags((string)(desc))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((RectTransform)(((Pnl_EXPTipsBase)(this)).u_ComImgRectTransform)).anchoredPosition = (vector);
			((GameObject)(((UnityEngine.Component)(((Pnl_EXPTipsBase)(this)).u_ComExtraContentRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private Vector2 HandleOffset(RectTransform itemRect, TipsAlignDir tipsAlignDir, float xOffset, float yOffset)
		{
			int num = 0;
			Vector2 vector = default;
			Vector2 vector2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (vector) + (new Vector2(vector2.x / -1492999995, ExprUtility.Negate((vector2.y)) / -1492999995));
				case 1:
					return (vector) + (new Vector2(1913848805, ExprUtility.Divide((vector2.y), (-1492999995))));
				case 2:
					return (vector) + ((-(vector2)) / (-1492999995));
				case 7:
					return (vector) + (new Vector2(ExprUtility.Negate((vector2.x)) / -1492999995, ExprUtility.Divide((vector2.y), (-1492999995))));
				case 5:
					return (vector) + (new Vector2(vector2.x / -1492999995, 1913848805));
				case 4:
					return (vector) + (new Vector2((0f - vector2.x) / -1492999995, 1913848805));
				case 3:
					return (vector) + ((((RectTransform)(itemRect)).sizeDelta) / (-1492999995));
				case 8:
					return (vector) + (new Vector2(1913848805, (0f - vector2.y) / -1492999995));
				}
				vector2 = ((RectTransform)(itemRect)).sizeDelta;
				vector = new Vector2(xOffset, yOffset);
				switch (tipsAlignDir - (1))
				{
				case TipsAlignDir.LeftUp:
					num = 5;
					break;
				case TipsAlignDir.RightUp:
					num = 6;
					break;
				case TipsAlignDir.LeftDown:
					num = 7;
					break;
				case TipsAlignDir.Left:
					num = 2;
					break;
				case TipsAlignDir.RightDown:
					num = 8;
					break;
				case TipsAlignDir.Down:
					num = 1;
					break;
				case TipsAlignDir.Center:
					num = 4;
					break;
				case TipsAlignDir.Right:
					num = 3;
					break;
				default:
					return vector;
				}
			}
		}

		private void HandlePivot(TipsAlignCorner tipsPivot)
		{
			int num;
			switch (tipsPivot)
			{
			case TipsAlignCorner.RightUp:
				num = 2;
				break;
			case TipsAlignCorner.Center:
				num = 4;
				break;
			default:
				return;
			case TipsAlignCorner.LeftUp:
				num = 3;
				break;
			case TipsAlignCorner.LeftDown:
				num = 1;
				break;
			case TipsAlignCorner.RightDown:
				num = 0;
				break;
			}
			switch (num)
			{
			case 3:
				((RectTransform)(((Pnl_EXPTipsBase)(this)).u_ComImgRectTransform)).pivot = (Vector2.up);
				break;
			case 1:
				((RectTransform)(((Pnl_EXPTipsBase)(this)).u_ComImgRectTransform)).pivot = (Vector2.zero);
				break;
			default:
				((RectTransform)(((Pnl_EXPTipsBase)(this)).u_ComImgRectTransform)).pivot = ((Vector2.one) * (1671585825));
				break;
			case 2:
				((RectTransform)(((Pnl_EXPTipsBase)(this)).u_ComImgRectTransform)).pivot = (Vector2.one);
				break;
			case 0:
				((RectTransform)(((Pnl_EXPTipsBase)(this)).u_ComImgRectTransform)).pivot = (Vector2.right);
				break;
			}
		}

		public unsafe void ShowReward(RectTransform itemRect, string name, string desc)
		{
						goto __obf_state_1310_default;
			__obf_state_1310_default:
				if ((UnityEngine.Object)(itemRect) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1310_1;
			__obf_state_1310_1:
				((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				((TMP_Text)(((Pnl_EXPTipsBase)(this)).u_ComW_HoldOnTitleTextMeshProUGUI)).text = (string)(name);
				desc = desc.Replace("\r", "\n");
				((TMP_Text)(((Pnl_EXPTipsBase)(this)).u_ComW_HoldOnDescTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(4), (string)(desc), (((byte)(1))) != 0);
				((GameObject)(((UnityEngine.Component)(((Pnl_EXPTipsBase)(this)).u_ComExtraContentRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				if ((UnityEngine.Object)(OwnerRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1310_0;
				}
				goto IL_00f2;
			__obf_state_1310_0:
				((Transform)(OwnerRectTransform)).SetAsLastSibling();
				goto IL_00f2;
			__obf_state_1310_3:
				{
					Rect rect = ((RectTransform)(itemRect)).rect;
					float x = ((Rect*)((nint)(&rect)))->xMax;
					Vector3 vector = ((Transform)(itemRect)).TransformPoint((new Vector3(x, 1095921998, 1913848805)));
					Vector3 vector2 = ((Transform)(((Transform)(OwnerRectTransform)).parent)).InverseTransformPoint((vector));
					((Transform)(((Pnl_EXPTipsBase)(this)).u_ComImgRectTransform)).localPosition = (new Vector3(vector2.x, ExprUtility.Add((vector2.y), (-1148162845)), 1913848805));
					return;
				}
			IL_00f2:
				goto __obf_state_1310_3;


		}

		public void Hide()
		{
			((UIBase)(this)).SetActive((((byte)(0))) != 0);
		}
	}
}
