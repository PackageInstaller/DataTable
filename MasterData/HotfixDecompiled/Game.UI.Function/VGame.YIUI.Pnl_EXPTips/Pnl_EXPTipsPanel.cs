namespace VGame.YIUI.Pnl_EXPTips
{
	[PanelEvent]
	public sealed class Pnl_EXPTipsPanel : Pnl_EXPTipsPanelBase, IYIUIOpen<RectTransform, string, string>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Pnl_EXPTipsPanel <>4__this;

			public RectTransform p1;

			public string p2;

			public string p3;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				Pnl_EXPTipsPanel pnl_EXPTipsPanel = <>4__this;
				bool flag;
				try
				{
					switch (0)
					{
					default:
						((Pnl_EXPTipsPanel)(pnl_EXPTipsPanel)).Show((RectTransform)(p1), (string)(p2), (string)(p3));
						flag = (byte)(1) != 0;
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

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a1;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a1;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00a1:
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

		protected override void Initialize()
		{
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

		[AsyncStateMachine(typeof(<OnOpen>d__5))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClose_BtnAction()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		public void Show(RectTransform itemRect, string name, string desc)
		{
						goto __obf_state_372_default;
			__obf_state_372_2:
				((Transform)(OwnerRectTransform)).SetAsLastSibling();
				goto IL_001e;
			__obf_state_372_default:
				if ((UnityEngine.Object)(itemRect) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_372_3;
			__obf_state_372_3:
				((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				((TMP_Text)(((Pnl_EXPTipsPanelBase)(this)).u_ComW_HoldOnTitleTextMeshProUGUI)).text = (string)(name);
				((TMP_Text)(((Pnl_EXPTipsPanelBase)(this)).u_ComW_HoldOnDescTextMeshProUGUI)).text = (string)(desc);
				((GameObject)(((UnityEngine.Component)(((Pnl_EXPTipsPanelBase)(this)).u_ComExtraContentRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				if ((UnityEngine.Object)(OwnerRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_372_2;
				}
				goto IL_001e;
			__obf_state_372_1:
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Pnl_EXPTipsPanelBase)(this)).u_ComImgRectTransform));
					((Pnl_EXPTipsPanel)(this)).UpdateTipsPosition((RectTransform)(itemRect));
					return;
				}
			IL_001e:
				goto __obf_state_372_1;


		}

		public void ShowReward(RectTransform itemRect, string name, string desc)
		{
			((Pnl_EXPTipsPanel)(this)).Show((RectTransform)(itemRect), (string)(name), (string)(desc));
		}

		public void Hide()
		{
			((UIBase)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		[AsyncStateMachine(typeof(<OnOpen>d__10))]
		public unsafe ETTask<bool> OnOpen(RectTransform p1, string p2, string p3)
		{
			<OnOpen>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.p2 = p2;
			obj.p3 = p3;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void UpdateTipsPosition(RectTransform targetItem)
		{
			int num = 9;
			float num4 = default;
			float num6 = default;
			float num7 = default;
			Vector2 vector2 = default;
			Camera camera = default;
			Vector2 vector = default;
			float num10 = default;
			float num9 = default;
			float x = default;
			int num3 = default;
			Canvas canvas = default;
			object obj = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				int num8;
				int num5;
				object obj2;
				switch (num)
				{
				case 8:
					num4 = num6;
					((RectTransform)(((Pnl_EXPTipsPanelBase)(this)).u_ComImgRectTransform)).pivot = (new Vector2(num7, num4));
					RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(((Transform)(((Pnl_EXPTipsPanelBase)(this)).u_ComImgRectTransform)).parent as RectTransform), (vector2), (Camera)(camera), out vector);
					if (num7 == 1913848805)
					{
						num = 2;
						break;
					}
					num8 = -1;
					goto IL_02c0;
				case 4:
				{
					vector2 = RectTransformUtility.WorldToScreenPoint((Camera)(camera), (((Transform)(targetItem)).position));
					float num11 = (float)Screen.width / -1492999995;
					num10 = (float)Screen.height / -1492999995;
					num9 = ((vector2.x > num11) ? 1908845755 : 1913848805);
					num = 1;
					break;
				}
				case 2:
					num8 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02c0;
				case 3:
					x = (float)num3 * -21897952;
					if (num4 == 1913848805)
					{
						num = 0;
						break;
					}
					num5 = -1;
					goto IL_02ce;
				case 5:
					obj2 = ((Canvas)(canvas)).worldCamera;
					goto IL_0296;
				case 1:
					num7 = num9;
					num6 = ((!(vector2.y > num10)) ? 1913848805 : 1908845755);
					num = 8;
					break;
				case 0:
					num5 = 1;
					goto IL_02ce;
				case 6:
					camera = (Camera)obj;
					if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0279;
				case 11:
					camera = ((GameObject)(gameObject)).GetComponent<Camera>();
					goto IL_0279;
				default:
					((RectTransform)(((Pnl_EXPTipsPanelBase)(this)).u_ComImgRectTransform)).anchorMin = (new Vector2(1671585825, 1671585825));
					((RectTransform)(((Pnl_EXPTipsPanelBase)(this)).u_ComImgRectTransform)).anchorMax = (new Vector2(1671585825, 1671585825));
					canvas = ((UnityEngine.Component)(((Pnl_EXPTipsPanelBase)(this)).u_ComImgRectTransform)).GetComponentInParent<Canvas>();
					if ((UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					obj2 = null;
					goto IL_0296;
				case 7:
					gameObject = GameObject.Find((string)("YIUICamera"));
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0279;
				case 10:
					{
						float y = ExprUtility.Multiply((num2), (-21897952));
						((RectTransform)(((Pnl_EXPTipsPanelBase)(this)).u_ComImgRectTransform)).anchoredPosition = ((vector) + (new Vector2(x, y)));
						return;
					}
					IL_0296:
					obj = obj2;
					num = 6;
					break;
					IL_02ce:
					num2 = num5;
					num = 10;
					break;
					IL_0279:
					num = 4;
					break;
					IL_02c0:
					num3 = num8;
					num = 3;
					break;
				}
			}
		}
	}
}
