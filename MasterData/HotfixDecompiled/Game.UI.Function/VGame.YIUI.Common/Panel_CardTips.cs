namespace VGame.YIUI.Common
{
	public sealed class Panel_CardTips : Panel_CardTipsBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<cfg.Board.CChessLevel> <>9__33_0;

			public static Comparison<(Item_BasicContentText item, int level, int numIndex)> <>9__48_0;

			internal int <GetSortedLevelList>b__33_0(cfg.Board.CChessLevel a, cfg.Board.CChessLevel b)
			{
				int num = ((a != null) ? 2 : 0);
				ref int reference3 = default;
				int num5 = default;
				ref int reference = default;
				int value = default;
				while (true)
				{
					ref int reference2;
					int num2;
					int num3;
					switch (num)
					{
					case 1:
						reference2 = ref reference3;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_00a9;
					default:
						num3 = 0;
						goto IL_0085;
					case 4:
					{
						int num4 = num5;
						if (b == null)
						{
							reference3 = ref num4;
							num = 1;
						}
						else
						{
							reference3 = ref num4;
							num = 5;
						}
						break;
					}
					case 2:
						num3 = ((cfg.Board.CChessLevel)(a)).ChessLevel;
						goto IL_0085;
					case 5:
						reference2 = ref reference3;
						num2 = ((cfg.Board.CChessLevel)(b)).ChessLevel;
						goto IL_00a9;
					case 3:
						{
							return reference.CompareTo(value);
						}
						IL_00a9:
						value = num2;
						reference = ref reference2;
						num = 3;
						break;
						IL_0085:
						num5 = num3;
						num = 4;
						break;
					}
				}
			}

			internal int <SortAndLayoutItems>b__48_0((Item_BasicContentText item, int level, int numIndex) a, (Item_BasicContentText item, int level, int numIndex) b)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
					{
						int num2 = a.level.CompareTo(b.level);
						if (num2 == 0)
						{
							break;
						}
						return num2;
					}
					case 1:
						return a.numIndex.CompareTo(b.numIndex);
					}
					num = 1;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadPowerIconAndRefreshLayout>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Image iconImage;

			public RectTransform container;

			public string iconPath;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							if ((UnityEngine.Object)(container) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 2;
							continue;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006c;
						case 2:
							eTTask = ((ETTask)(((Image)(iconImage)).SetImageSpriteByIconStr((string)(iconPath), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_006c;
						default:
							if ((UnityEngine.Object)(iconImage) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 5;
							continue;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(container));
								break;
							}
							IL_006c:
							num2 = 3;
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
		private struct <OnCloseTween>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Panel_CardTips <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_CardTips panel_CardTips = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((UnityEngine.Object)(((Panel_CardTipsBase)(panel_CardTips)).u_ComReflectionCardDetailViewAnimator) != (UnityEngine.Object)(null))
							{
								num2 = 5;
								continue;
							}
							goto IL_018a;
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto IL_018a;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0196;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = ((ETTask)(((Animator)(((Panel_CardTipsBase)(panel_CardTips)).u_ComReflectionCardDetailViewAnimator)).PlayAndWaitAnimation((HideHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0196;
						case 4:
							{
								((UIBase)(panel_CardTips)).SetActive((((byte)(0))) != 0);
								break;
							}
							IL_018a:
							num2 = 4;
							continue;
							IL_0196:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventAsyncCloseAction>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Panel_CardTips <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_CardTips panel_CardTips = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = ((ETTask)(((Animator)(((Panel_CardTipsBase)(panel_CardTips)).u_ComReflectionCardDetailViewAnimator)).PlayAndWaitAnimation((HideHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0058;
						default:
							if ((UnityEngine.Object)(((Panel_CardTipsBase)(panel_CardTips)).u_ComReflectionCardDetailViewAnimator) != (UnityEngine.Object)(null))
							{
								num2 = 1;
								continue;
							}
							goto IL_00cb;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0058;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto IL_00cb;
						case 4:
							{
								((UIBase)(panel_CardTips)).SetActive((((byte)(0))) != 0);
								break;
							}
							IL_0058:
							num2 = 0;
							continue;
							IL_00cb:
							num2 = 4;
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
		private struct <OnOpenTween>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Panel_CardTips <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_CardTips panel_CardTips = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0034;
						default:
							((UIBase)(panel_CardTips)).SetActive((((byte)(1))) != 0);
							if ((UnityEngine.Object)(((Panel_CardTipsBase)(panel_CardTips)).u_ComReflectionCardDetailViewAnimator) != (UnityEngine.Object)(null))
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0034;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 1:
							eTTask = ((ETTask)(((Animator)(((Panel_CardTipsBase)(panel_CardTips)).u_ComReflectionCardDetailViewAnimator)).PlayAndWaitAnimation((ShowHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							break;
						}
						num2 = 0;
						continue;
						end_IL_0034:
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

		private static readonly int ShowHash = Animator.StringToHash((string)("Show"));

		private static readonly int HideHash = Animator.StringToHash((string)("Hide"));

		private List<Item_BasicContentText> _basicContentItemList = new List<Item_BasicContentText>();

		private ChessCardCacheComponent _chessCardCache;

		private const string CardBasicTitle = "基础效果";

		private const string CardBoxBasicTitle = "芯盒等级";

		private const string SeniorChessTitle = "强化效果";

		private const string SeniorChessBoxTitle = "特殊芯盒格子效果";

		private const string ConditionChessTitle = "强化条件";

		protected override void Initialize()
		{
		}

		public void SetPos(RectTransform rt, float offset)
		{
			Vector3 vector = ((Transform)(rt)).TransformPoint((new Vector3(offset - 479382049, 1095921998, 1913848805)));
			Vector3 vector2 = ((Transform)(((Transform)(OwnerRectTransform)).parent)).InverseTransformPoint((vector));
			Vector3 vector3 = new Vector3(ExprUtility.Add((vector2.x), (1908845755)), vector2.y, vector2.z);
			((Transform)(OwnerRectTransform)).localPosition = (((Panel_CardTips)(this)).ClampToScreen((vector3)));
		}

		public void SetPos(RectTransform rt, Vector2 offset)
		{
			Vector3 vector = ((Transform)(rt)).TransformPoint(((Vector3)(offset)));
			Vector3 vector2 = ((Transform)(((Transform)(OwnerRectTransform)).parent)).InverseTransformPoint((vector));
			Vector3 vector3 = new Vector3(ExprUtility.Add((vector2.x), (1908845755)), vector2.y, vector2.z);
			((Transform)(OwnerRectTransform)).localPosition = (((Panel_CardTips)(this)).ClampToScreen((vector3)));
		}

		public unsafe void SetPosLeft(RectTransform rt)
		{
			Vector3 vector = ((Transform)(rt)).TransformPoint((new Vector3(-954085569, 1095921998, 1913848805)));
			Vector3 vector2 = ((Transform)(((Transform)(OwnerRectTransform)).parent)).InverseTransformPoint((vector));
			Rect rect = ((RectTransform)(OwnerRectTransform)).rect;
			float num = ((Rect*)((nint)(&rect)))->width;
			Vector3 vector3 = new Vector3(vector2.x - num, vector2.y, vector2.z);
			((Transform)(OwnerRectTransform)).localPosition = (((Panel_CardTips)(this)).ClampToScreen((vector3)));
		}

		public unsafe void SetPosCenter(RectTransform rt)
		{
			int num = 3;
			Vector3 vector2 = default;
			float num3 = default;
			Vector3 vector = default;
			RectTransform rectTransform = default;
			while (true)
			{
				Rect rect;
				switch (num)
				{
				case 5:
				{
					float num2 = vector2.x - num3;
					rect = ((RectTransform)(rt)).rect;
					vector = new Vector3(num2 - ((Rect*)((nint)(&rect)))->width, vector2.y, vector2.z);
					goto IL_017b;
				}
				default:
				{
					rect = ((RectTransform)(rt)).rect;
					Vector3 vector3 = ((Transform)(rt)).TransformPoint((new Vector3(((Rect*)((nint)(&rect)))->width, 1095921998, 1913848805)));
					vector2 = ((Transform)(((Transform)(OwnerRectTransform)).parent)).InverseTransformPoint((vector3));
					num3 = 1913848805;
					rectTransform = ((Transform)(OwnerRectTransform)).GetChild((ExprUtility.Multiply((-1691519837), (0)))) as RectTransform;
					if ((object)rectTransform != null)
					{
						num = 2;
						break;
					}
					goto IL_0105;
				}
				case 1:
					vector = new Vector3(vector2.x, vector2.y, vector2.z);
					goto IL_017b;
				case 2:
					rect = ((RectTransform)(rectTransform)).rect;
					num3 = ((Rect*)((nint)(&rect)))->width;
					goto IL_0105;
				case 4:
					num = ((!((Panel_CardTips)(this)).IsRectMostlyOnLeft((RectTransform)(rt), (Camera)(((UICameraMgr)(UICameraMgr.Instance)).uiCamera))) ? 5 : 1);
					break;
				case 0:
					{
						((Transform)(OwnerRectTransform)).localPosition = (((Panel_CardTips)(this)).ClampToScreen((vector)));
						return;
					}
					IL_0105:
					num = 4;
					break;
					IL_017b:
					num = 0;
					break;
				}
			}
		}

		private bool IsRectMostlyOnLeft(RectTransform rect, Camera uiCamera = null)
		{
			int num = 3;
			Vector3[] array = default;
			int num3 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += RectTransformUtility.WorldToScreenPoint((Camera)(uiCamera), (array[num3])).x;
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0055;
				default:
					array = new Vector3[ExprUtility.Add((2018297415), (-2018297411))];
					((RectTransform)(rect)).GetWorldCorners((array));
					num2 = 1913848805;
					num3 = 0;
					goto IL_0055;
				case 1:
					num = ((num3 < ExprUtility.Add((2018297415), (-2018297411))) ? 2 : 0);
					break;
				case 0:
					{
						num2 = ExprUtility.Divide((num2), (454113491));
						return num2 < ExprUtility.Multiply((Screen.width), (1671585825));
					}
					IL_0055:
					num = 1;
					break;
				}
			}
		}

		private unsafe Vector3 ClampToScreen(Vector3 localPos)
		{
			RectTransform rectTransform = default;
			RectTransform rectTransform2 = default;
						goto __obf_state_1294_default;
			__obf_state_1294_4:
				if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
				{
					goto IL_009a;
				}
				goto __obf_state_1294_3;
			__obf_state_1294_0:
				if ((UnityEngine.Object)(((Transform)(OwnerRectTransform)).parent) == (UnityEngine.Object)(null))
				{
					goto IL_006e;
				}
				goto __obf_state_1294_1;
			__obf_state_1294_default:
				if (!(UnityEngine.Object)(OwnerRectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1294_0;
				}
				goto IL_006e;
			__obf_state_1294_1:
				rectTransform2 = ((Transform)(OwnerRectTransform)).parent as RectTransform;
				rectTransform = ((Transform)(OwnerRectTransform)).GetChild((0)) as RectTransform;
				if (!(UnityEngine.Object)(rectTransform2) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1294_4;
				}
				goto IL_009a;
			__obf_state_1294_3:
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(rectTransform));
					Rect rect = ((RectTransform)(rectTransform)).rect;
					float num2 = ((Rect*)((nint)(&rect)))->width;
					rect = ((RectTransform)(rectTransform)).rect;
					float num3 = ((Rect*)((nint)(&rect)))->height;
					rect = ((RectTransform)(rectTransform2)).rect;
					float num4 = ((Rect*)((nint)(&rect)))->width;
					rect = ((RectTransform)(rectTransform2)).rect;
					float num5 = ((Rect*)((nint)(&rect)))->height;
					Vector2 vector = ((RectTransform)(OwnerRectTransform)).pivot;
					float num6 = ExprUtility.Multiply((0f - num2), (vector.x));
					float num7 = num2 * (1908845755 - vector.x);
					float num8 = (0f - num3) * vector.y;
					float num9 = ExprUtility.Multiply((num3), (1908845755 - vector.y));
					float num10 = num4 * 1671585825;
					float num11 = num5 * 1671585825;
					float num12 = -24067189;
					float num13 = -24067189;
					float num14 = -21897952;
					float num15 = -21897952;
					float num16 = ExprUtility.Add((0f - num10), (num14)) - num6;
					float num17 = ExprUtility.Subtract((num10), (num15)) - num7;
					localPos.x = Mathf.Clamp((localPos.x), (num16), (num17));
					float num18 = 0f - num11 + num13 - num8;
					float num19 = ExprUtility.Subtract((num11), (num12)) - num9;
					localPos.y = Mathf.Clamp((localPos.y), (num18), (num19));
					return localPos;
				}
			IL_009a:
				return localPos;
			IL_006e:
				return localPos;


		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__11))]
		public unsafe ETTask OnOpenTween()
		{
			<OnOpenTween>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__12))]
		public unsafe ETTask OnCloseTween()
		{
			<OnCloseTween>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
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

		public unsafe void PassEvent<T>(PointerEventData data, ExecuteEvents.EventFunction<T> function) where T : IEventSystemHandler
		{
			List<RaycastResult> list = new List<RaycastResult>();
			((UnityEngine.EventSystems.EventSystem)(UnityEngine.EventSystems.EventSystem.current)).RaycastAll((PointerEventData)(data), (List<RaycastResult>)(list));
			RaycastResult raycastResult = ((PointerEventData)(data)).pointerCurrentRaycast;
			GameObject gameObject = ((RaycastResult*)((nint)(&raycastResult)))->gameObject;
			for (int i = 0; i < list.Count; i += 1)
			{
				raycastResult = list[i];
				if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(((RaycastResult*)((nint)(&raycastResult)))->gameObject))
				{
					raycastResult = list[i];
					ExecuteEvents.Execute(((RaycastResult*)((nint)(&raycastResult)))->gameObject, data, function);
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnEventAsyncCloseAction>d__18))]
		protected unsafe override ETTask OnEventAsyncCloseAction()
		{
			<OnEventAsyncCloseAction>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void UpdateData(ReflectionShopCardData shopData)
		{
			int num = 6;
			cfg.Board.CChess cChess2 = default;
			int num2 = default;
			cfg.Board.CChess cChess = default;
			cfg.Board.CChessInfo cChessInfo = default;
			cfg.Board.CChessLevel cChessLevel = default;
			cfg.Board.CChessLevel current = default;
			int num4 = default;
			cfg.Board.CChessLevel cChessLevel2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((cfg.Board.CChess)(cChess2)).Type == (cfg.Board.ECellType)2)
					{
						num = 1;
						break;
					}
					goto IL_0053;
				case 2:
					num2 = ((cfg.Board.CChess)(cChess2)).Id;
					num = ((((cfg.Board.CChess)(cChess2)).Type != cfg.Board.ECellType.Feature) ? 7 : 4);
					break;
				case 4:
					cChess = cChess2;
					Log.Info((string)($"[Panel_CardTips] 找到特性配置表 - ReferenceId: {num2}, ChessConf Id: {((cfg.Board.CChess)(cChess)).Id}"));
					goto IL_0053;
				case 5:
					if (((cfg.Board.CChess)(cChess)).LevelList.Count > 0)
					{
						num = 3;
						break;
					}
					goto IL_0353;
				default:
					Log.Info((string)($"[Panel_CardTips] 打开Tips弹窗，卡片ID: {shopData.ChessID}, 等级: {shopData.Level}"));
					((Panel_CardTips)(this)).SetNameAndLevel((ReflectionShopCardData)(shopData));
					cChess = null;
					cChessInfo = null;
					cChess2 = ItemHelper.GetChessCfgByItemID((shopData.ChessID));
					if (cChess2 != null)
					{
						num = 2;
						break;
					}
					goto IL_0353;
				case 1:
					cChess = cChess2;
					Log.Info((string)($"[Panel_CardTips] 找到策略配置表 - ReferenceId: {num2}, ChessConf Id: {((cfg.Board.CChess)(cChess)).Id}"));
					goto IL_0053;
				case 0:
					if (((cfg.Board.CChess)(cChess)).LevelList != null)
					{
						num = 5;
						break;
					}
					goto IL_0353;
				case 3:
					{
						cChessLevel = null;
						List<cfg.Board.CChessLevel>.Enumerator enumerator = ((cfg.Board.CChess)(cChess)).LevelList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0207:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_01da;
										}
										num = 1;
										continue;
									case 3:
										if (((cfg.Board.CChessLevel)(current)).ChessLevel == shopData.Level)
										{
											num = 2;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 3;
											continue;
										}
										break;
									case 2:
										cChessLevel = current;
										goto end_IL_01da;
									}
									goto IL_0207;
									continue;
									end_IL_01da:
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
						if (cChessLevel == null)
						{
							num = 2;
							goto IL_028e;
						}
						goto IL_02be;
					}
					IL_02be:
					if (cChessLevel != null)
					{
						num = 7;
						goto IL_028e;
					}
					goto IL_0353;
					IL_0353:
					num = ((cChess != null) ? 5 : 4);
					goto IL_028e;
					IL_028e:
					while (true)
					{
						switch (num)
						{
						case 3:
							break;
						case 0:
							num4 = ExprUtility.Subtract((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_0347;
						case 7:
							goto end_IL_028e;
						case 6:
							goto IL_0316;
						case 1:
							goto IL_037c;
						case 8:
							goto IL_0390;
						case 4:
							((Panel_CardTips)(this)).HideAllEffectDisplays();
							return;
						default:
							num4 = ExprUtility.Subtract((((cfg.Board.CChess)(cChess)).LevelList.Count), (1));
							goto IL_0347;
						case 5:
							{
								((Panel_CardTips)(this)).UpdateBaseEffect((cfg.Board.CChess)(cChess), (shopData.Level));
								((Panel_CardTips)(this)).UpdateCondition((cfg.Board.CChess)(cChess));
								int num3 = ((cfg.Board.CChess)(cChess2)).Id;
								((Panel_CardTips)(this)).UpdatePowerEffect((cfg.Board.CChessInfo)(cChessInfo), (cfg.Board.CChess)(cChess), (num3));
								((Panel_CardTips)(this)).UpdateStoryDesc((cfg.Board.CChess)(cChess), (shopData.Level));
								((Panel_CardTips)(this)).UpdateCardIcon((cfg.Board.CChess)(cChess));
								LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(OwnerRectTransform));
								return;
							}
							IL_0347:
							num = 1;
							continue;
						}
						cChessLevel = cChessLevel2;
						goto IL_02be;
						IL_0390:
						cChessLevel2 = ((cfg.Board.CChess)(cChess)).LevelList[num4];
						if (cChessLevel2 != null)
						{
							num = 6;
							continue;
						}
						goto IL_0358;
						IL_0316:
						if (((cfg.Board.CChessLevel)(cChessLevel2)).ChessLevel <= shopData.Level)
						{
							num = 3;
							continue;
						}
						goto IL_0358;
						IL_037c:
						if (num4 >= 0)
						{
							num = 8;
							continue;
						}
						goto IL_02be;
						IL_0358:
						num = 0;
						continue;
						end_IL_028e:
						break;
					}
					((cfg.Board.CChessLevel)(cChessLevel)).BaseInfo;
					cChessInfo = ((cfg.Board.CChessLevel)(cChessLevel)).BaseInfo;
					goto IL_0353;
					IL_0053:
					if (cChess != null)
					{
						num = 0;
						break;
					}
					goto IL_0353;
				}
			}
		}

		private void SetNameAndLevel(cfg.Board.CBoard chessBox)
		{
			TextMeshProUGUI textMeshProUGUI = default;
						goto __obf_state_1295_default;
			__obf_state_1295_default:
				if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComTxt_LevelRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1295_4;
				}
				goto IL_0026;
			__obf_state_1295_2:
				textMeshProUGUI = ((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_NameRectTransform)).GetComponent<TextMeshProUGUI>();
				if ((UnityEngine.Object)(textMeshProUGUI) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1295_3;
				}
				goto IL_0076;
			__obf_state_1295_4:
				((GameObject)(((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_LevelRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_0026;
			__obf_state_1295_1:
				if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComTxt_NameRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1295_2;
				}
				goto IL_0076;
			__obf_state_1295_3:
				((TMP_Text)(textMeshProUGUI)).text = (string)(((cfg.Board.CBoard)(chessBox)).BoardDisplayName);
				goto IL_0076;
			__obf_state_1295_5:
				{
					((TMP_Text)(((Panel_CardTipsBase)(this)).u_ComTxt_BasicTitleTextMeshProUGUI)).text = (string)(ZString.Concat((string)("芯盒等级"), (string)(":"), (cfg.Board.EBoardRarityType)((int)((cfg.Board.CBoard)(chessBox)).Rarity)));
					return;
				}
			IL_0026:
				goto __obf_state_1295_1;
			IL_0076:
				goto __obf_state_1295_5;


		}

		private void UpdateCoreBoxAttribute(cfg.Board.CBoard chessBox)
		{
			int num = 3;
			List<int> list = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Panel_CardTips)(this)).HideBaseContent();
					goto IL_0020;
				default:
					list = ((cfg.Board.CBoard)(chessBox)).BoardFeatures;
					((GameObject)(((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_SpecialTitleRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					if (list != null)
					{
						num = 1;
						break;
					}
					goto IL_0032;
				case 1:
					if (list.Count > 0)
					{
						goto IL_0020;
					}
					goto IL_0032;
				case 2:
					{
						((Panel_CardTips)(this)).ClearBasicContentItems();
						List<int>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00e4:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00bc;
									}
									int current = enumerator.Current;
									CFeature cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).Get((current));
									Item_BasicContentText item_BasicContentText = ((Panel_CardTips)(this)).CreateBaseContentItem();
									_basicContentItemList.Add(item_BasicContentText);
									Panel_CardTips.SetItemPointColor((Item_BasicContentText)(item_BasicContentText), (((byte)(1))) != 0);
									((UIStateBinder)(((Item_BasicContentTextBase)(item_BasicContentText)).u_ComBasicContentStates)).ApplyState((0));
									((TMP_Text)(((UnityEngine.Component)(((Item_BasicContentTextBase)(item_BasicContentText)).u_ComTxt_BasicContentRectTransform)).GetComponent<TextMeshProUGUI>())).SetTextWithStyle((ETextStyle)(2), (string)(FeatureDescription.GetText((CFeature)(cFeature), (string)(FeatureDescription.GetCoreBoxTipTemplate((CFeature)(cFeature))), (null))), (((byte)(1))) != 0);
									goto IL_00e4;
									continue;
									end_IL_00bc:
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
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Panel_CardTipsBase)(this)).u_ComPnl_ContentRectTransform));
								return;
							}
							if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComPnl_ContentRectTransform) != (UnityEngine.Object)(null))
							{
								num = 1;
								continue;
							}
							return;
						}
					}
					IL_0032:
					num = 0;
					break;
					IL_0020:
					num = 2;
					break;
				}
			}
		}

		private void UpdateChessBoxSpecial(cfg.Board.CBoard board)
		{
			TextMeshProUGUI textMeshProUGUI = default;
			bool flag = default;
			cfg.Board.CCellBuff cCellBuff = default;
						goto __obf_state_1296_default;
			__obf_state_1296_2:
				textMeshProUGUI = ((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_SeniorContentRectTransform)).GetComponent<TextMeshProUGUI>();
				if ((UnityEngine.Object)(textMeshProUGUI) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1296_7;
				}
				return;
			__obf_state_1296_7:
				((GameObject)(((UnityEngine.Component)(textMeshProUGUI)).gameObject)).Active(((flag ? ((byte)1) : ((byte)0))) != 0);
				if (flag)
				{
					goto __obf_state_1296_0;
				}
				goto IL_0113;
			__obf_state_1296_0:
				if (!string.IsNullOrEmpty(((cfg.Board.CCellBuff)(cCellBuff)).CellSkillText))
				{
					goto __obf_state_1296_5;
				}
				goto IL_0113;
			__obf_state_1296_4:
				((TMP_Text)(textMeshProUGUI)).text = (string)("暂无");
				return;
			__obf_state_1296_default:
				if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComTxt_SeniorTitleTextMeshProUGUI) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1296_6;
				}
				goto IL_016f;
			__obf_state_1296_5:
				((TMP_Text)(textMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(((cfg.Board.CCellBuff)(cCellBuff)).CellSkillText), (((byte)(1))) != 0);
				return;
			__obf_state_1296_6:
				((TMP_Text)(((Panel_CardTipsBase)(this)).u_ComTxt_SeniorTitleTextMeshProUGUI)).text = (string)("特殊芯盒格子效果");
				((GameObject)(((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_SeniorTitleTextMeshProUGUI)).gameObject)).Active((((byte)(1))) != 0);
				goto IL_016f;
			__obf_state_1296_1:
				{
					cCellBuff = ((cfg.Board.TbCellBuff)(((Tables)(CfgManager.tables)).TbCellBuff)).GetOrDefault((cfg.Board.ECellBuff)((int)((cfg.Board.CBoard)(board)).CellBuffType));
					flag = cCellBuff != null;
					((GameObject)(((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComItem_TokenIconRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComTxt_SeniorContentRectTransform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1296_2;
					}
					return;
				}
			IL_016f:
				goto __obf_state_1296_1;
			IL_0113:
				goto __obf_state_1296_4;


		}

		public void UpdateData(int ChessBoxId)
		{
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.Error((string)(ZString.Format((string)("芯盒ID错误{0}"), (ChessBoxId))));
					((Panel_CardTips)(this)).HideAllEffectDisplays();
					return;
				}
				cfg.Board.CBoard cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((ChessBoxId));
				if (cBoard == null)
				{
					num = 0;
					continue;
				}
				try
				{
					num = 0;
										goto __obf_state_1297_1;
					__obf_state_1297_2:
						LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Panel_CardTipsBase)(this)).u_ComTxt_SeniorContentRectTransform));
						goto IL_00c4;
					__obf_state_1297_3:
						if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComPnl_ContentRectTransform) != (UnityEngine.Object)(null))
						{
							goto __obf_state_1297_1;
						}
						return;
					__obf_state_1297_default:
						((Panel_CardTips)(this)).SetNameAndLevel((cfg.Board.CBoard)(cBoard));
						((Panel_CardTips)(this)).UpdateCoreBoxAttribute((cfg.Board.CBoard)(cBoard));
						((Panel_CardTips)(this)).UpdateChessBoxSpecial((cfg.Board.CBoard)(cBoard));
						((Panel_CardTips)(this)).UpdateChessBoxDesc((cfg.Board.CBoard)(cBoard));
						LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Panel_CardTipsBase)(this)).u_ComItem_BasicContentTextRectTransform));
						if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComTxt_SeniorContentRectTransform) != (UnityEngine.Object)(null))
						{
							goto __obf_state_1297_2;
						}
						goto IL_00c4;
					__obf_state_1297_1:
						{
							LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Panel_CardTipsBase)(this)).u_ComPnl_ContentRectTransform));
							return;
						}
					IL_00c4:
						goto __obf_state_1297_3;


				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					Log.Error((string)("[ReflectionCardDetailView] UpdateData异常: " + ex2.Message + "\n" + ex2.StackTrace));
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<LoadPowerIconAndRefreshLayout>d__26))]
		private unsafe ETTask LoadPowerIconAndRefreshLayout(Image iconImage, string iconPath, RectTransform container)
		{
			<LoadPowerIconAndRefreshLayout>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.iconImage = iconImage;
			obj.iconPath = iconPath;
			obj.container = container;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void UpdateCardIcon(cfg.Board.CChess chessConf)
		{
			if (chessConf == null)
			{
				return;
			}
			int num = 3;
			Image image = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComImg_IconRectTransform) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 4:
					num = ((!string.IsNullOrEmpty(((cfg.Board.CChess)(chessConf)).Icon)) ? 2 : 1);
					break;
				case 2:
					((GameObject)(((UnityEngine.Component)(image)).gameObject)).SetActive((((byte)(1))) != 0);
					((ETTask)(((Image)(image)).SetImageSpriteByIconStr((string)(((cfg.Board.CChess)(chessConf)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					((Panel_CardTips)(this)).SetCardIconColor((Image)(image), (cfg.Board.CChess)(chessConf));
					return;
				case 0:
					image = ((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComImg_IconRectTransform)).GetComponent<Image>();
					if ((UnityEngine.Object)(image) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(image)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		private unsafe void SetCardIconColor(Image iconImage, cfg.Board.CChess chessConf)
		{
			cfg.Board.CChessTag cChessTag = default;
			CChessTagColorConf cChessTagColorConf = default;
			Color color = default;
						goto __obf_state_1298_default;
			__obf_state_1298_4:
				if (((cfg.Board.CChess)(chessConf)).Tags.Count == 0)
				{
					return;
				}
				goto __obf_state_1298_0;
			__obf_state_1298_0:
				cChessTag = ((cfg.Board.CChess)(chessConf)).Tags[0];
				if (cChessTag == null)
				{
					return;
				}
				goto __obf_state_1298_6;
			__obf_state_1298_1:
				if (UnityEngine.ColorUtility.TryParseHtmlString((string)(((CChessTagColorConf)(cChessTagColorConf)).Color), out color))
				{
					goto __obf_state_1298_7;
				}
				return;
			__obf_state_1298_3:
				{
					cfg.Board.EChessTagColor eChessTagColor = (cfg.Board.EChessTagColor)((cfg.Board.CChessTag)(cChessTag)).Tag;
					cChessTagColorConf = ((TbChessTagColorConf)(((Tables)(CfgManager.tables)).TbChessTagColorConf)).GetOrDefault((cfg.Board.EChessTagColor)((int)eChessTagColor));
					if (cChessTagColorConf != null)
					{
						goto __obf_state_1298_2;
					}
					return;
				}
			__obf_state_1298_7:
				((Graphic)(iconImage)).color = (color);
				return;
			__obf_state_1298_6:
				if (((cfg.Board.CChessTag)(cChessTag)).Tag == cfg.Board.EChessTag.AllTag)
				{
					return;
				}
				goto __obf_state_1298_3;
			__obf_state_1298_default:
				if (((cfg.Board.CChess)(chessConf)).Tags == null)
				{
					return;
				}
				goto __obf_state_1298_4;
			__obf_state_1298_2:
				if (!string.IsNullOrEmpty(((CChessTagColorConf)(cChessTagColorConf)).Color))
				{
					goto __obf_state_1298_1;
				}
				return;


		}

		private void UpdateBaseEffect(cfg.Board.CChess chessConf, int cardLevel)
		{
			int num = 4;
			List<cfg.Board.CChessLevel> list = default;
			List<(int, cfg.Board.ChessNumGroup, int)> list2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((Panel_CardTips)(this)).HideBaseContent();
					return;
				case 0:
					list = Panel_CardTips.GetSortedLevelList((cfg.Board.CChess)(chessConf));
					list2 = Panel_CardTips.CollectNumData((List<cfg.Board.CChessLevel>)(list));
					num = ((list2.Count != 0) ? 1 : 3);
					break;
				default:
					((Panel_CardTips)(this)).ShowBaseEffectTitle();
					num = (Panel_CardTips.IsValidChessConfig((cfg.Board.CChess)(chessConf)) ? 0 : 2);
					break;
				case 2:
					((Panel_CardTips)(this)).HideBaseContent();
					return;
				case 1:
					((Panel_CardTips)(this)).ClearBasicContentItems();
					((Panel_CardTips)(this)).CreateAndSetupBaseEffectItems((List<cfg.Board.CChessLevel>)(list), (List<(int level, cfg.Board.ChessNumGroup numGroup, int numIndex)>)(list2), (cardLevel));
					((Panel_CardTips)(this)).SetBaseEffectIcon((List<cfg.Board.CChessLevel>)(list), (cfg.Board.CChess)(chessConf));
					return;
				}
			}
		}

		private void ShowBaseEffectTitle()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComTxt_BasicTitleTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((TMP_Text)(((Panel_CardTipsBase)(this)).u_ComTxt_BasicTitleTextMeshProUGUI)).text = (string)("基础效果");
					((GameObject)(((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_BasicTitleTextMeshProUGUI)).gameObject)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				num = 1;
			}
		}

		private static bool IsValidChessConfig(cfg.Board.CChess chessConf)
		{
			int num;
			if (chessConf != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0050;
			IL_0050:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((cfg.Board.CChess)(chessConf)).LevelList.Count > ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return (byte)(0) != 0;
				}
				if (((cfg.Board.CChess)(chessConf)).LevelList == null)
				{
					break;
				}
				num = 0;
			}
			goto IL_0050;
		}

		private void HideBaseContent()
		{
			int num = 4;
			Image image = default;
			TextMeshProUGUI textMeshProUGUI = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					image = ((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_BasicContentRectTransform)).GetComponent<Image>();
					if ((UnityEngine.Object)(image) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					((GameObject)(((UnityEngine.Component)(textMeshProUGUI)).gameObject)).Active((((byte)(0))) != 0);
					((TMP_Text)(textMeshProUGUI)).text = (string)("");
					break;
				default:
					if (!(UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComTxt_BasicContentRectTransform) == (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					((GameObject)(((UnityEngine.Component)(image)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 2:
					textMeshProUGUI = ((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_BasicContentRectTransform)).GetComponent<TextMeshProUGUI>();
					if ((UnityEngine.Object)(textMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					break;
				}
				num = 1;
			}
		}

		private static List<cfg.Board.CChessLevel> GetSortedLevelList(cfg.Board.CChess chessConf)
		{
			int num = 0;
			List<cfg.Board.CChessLevel> list = default;
			List<cfg.Board.CChessLevel> list2 = default;
			Comparison<cfg.Board.CChessLevel> comparison = default;
			while (true)
			{
				List<cfg.Board.CChessLevel> list3;
				List<cfg.Board.CChessLevel> list4;
				Comparison<cfg.Board.CChessLevel> comparison2;
				switch (num)
				{
				case 1:
					list3 = list;
					list4 = list2;
					comparison2 = (<>c.<>9__33_0 = (cfg.Board.CChessLevel a, cfg.Board.CChessLevel b) =>
					{
						int num2 = ((a != null) ? 2 : 0);
						ref int reference3 = default;
						int num6 = default;
						ref int reference = default;
						int value = default;
						while (true)
						{
							ref int reference2;
							int num3;
							int num4;
							switch (num2)
							{
							case 1:
								reference2 = ref reference3;
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_00a9;
							default:
								num4 = 0;
								goto IL_0085;
							case 4:
							{
								int num5 = num6;
								if (b == null)
								{
									reference3 = ref num5;
									num2 = 1;
								}
								else
								{
									reference3 = ref num5;
									num2 = 5;
								}
								break;
							}
							case 2:
								num4 = ((cfg.Board.CChessLevel)(a)).ChessLevel;
								goto IL_0085;
							case 5:
								reference2 = ref reference3;
								num3 = ((cfg.Board.CChessLevel)(b)).ChessLevel;
								goto IL_00a9;
							case 3:
								{
									return reference.CompareTo(value);
								}
								IL_00a9:
								value = num3;
								reference = ref reference2;
								num2 = 3;
								break;
								IL_0085:
								num6 = num4;
								num2 = 4;
								break;
							}
						}
					});
					goto IL_0064;
				default:
					list3 = new List<cfg.Board.CChessLevel>(((cfg.Board.CChess)(chessConf)).LevelList);
					list4 = list3;
					comparison2 = <>c.<>9__33_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						list2 = list4;
						list = list3;
						num = 1;
						break;
					}
					goto IL_0064;
				case 2:
					{
						List<cfg.Board.CChessLevel> result = list;
						list2.Sort(comparison);
						return result;
					}
					IL_0064:
					comparison = comparison2;
					list2 = list4;
					list = list3;
					num = 2;
					break;
				}
			}
		}

		private static List<(int level, cfg.Board.ChessNumGroup numGroup, int numIndex)> CollectNumData(List<cfg.Board.CChessLevel> sortedLevelList)
		{
			int num = 0;
			List<(int, cfg.Board.ChessNumGroup, int)> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Panel_CardTips.FindAndAddNum((List<cfg.Board.CChessLevel>)(sortedLevelList), (List<(int level, cfg.Board.ChessNumGroup numGroup, int numIndex)>)(list), (ExprUtility.Add((2018297415), (-2018297411))), (num2));
					break;
				case 1:
					num2 = Panel_CardTips.FindAndAddNum((List<cfg.Board.CChessLevel>)(sortedLevelList), (List<(int level, cfg.Board.ChessNumGroup numGroup, int numIndex)>)(list), (2), (num2));
					num2 = Panel_CardTips.FindAndAddNum((List<cfg.Board.CChessLevel>)(sortedLevelList), (List<(int level, cfg.Board.ChessNumGroup numGroup, int numIndex)>)(list), (3), (num2));
					if (!Panel_CardTips.IsNumAlreadyAdded((List<(int level, cfg.Board.ChessNumGroup numGroup, int numIndex)>)(list), (ExprUtility.Add((2018297415), (-2018297411)))))
					{
						num = 2;
						continue;
					}
					break;
				default:
					list = new List<(int, cfg.Board.ChessNumGroup, int)>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 = Panel_CardTips.FindAndAddNum((List<cfg.Board.CChessLevel>)(sortedLevelList), (List<(int level, cfg.Board.ChessNumGroup numGroup, int numIndex)>)(list), (1), (0));
					if (list.Count == 0)
					{
						return list;
					}
					num = 1;
					continue;
				}
				break;
			}
			return list;
		}

		private static int FindAndAddNum(List<cfg.Board.CChessLevel> sortedLevelList, List<(int level, cfg.Board.ChessNumGroup numGroup, int numIndex)> numDataList, int targetNumIndex, int startIndex)
		{
			int num = 3;
			int num2 = default;
			int[] array2 = default;
			int[] array4 = default;
			int num4 = default;
			cfg.Board.ChessNumGroup chessNumGroup = default;
			object obj2 = default;
			cfg.Board.CChessLevel cChessLevel = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 13:
					if (num2 < sortedLevelList.Count)
					{
						num = 12;
						continue;
					}
					return startIndex;
				case 2:
					array2 = array4;
					num4 = 0;
					goto IL_026c;
				default:
					switch (targetNumIndex - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					case 0:
						num = 4;
						continue;
					case 2:
						num = 0;
						continue;
					case 1:
						num = 7;
						continue;
					}
					array2 = null;
					goto IL_0073;
				case 8:
					if (((cfg.Board.ChessNumGroup)(chessNumGroup)).Type != cfg.Board.EChessNumericType.None)
					{
						num = 9;
						continue;
					}
					goto IL_02d6;
				case 11:
					if (obj2 != null)
					{
						num = 14;
						continue;
					}
					goto IL_006a;
				case 4:
				{
					int[] array5 = new int[3];
					EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array5, __ldtoken(<PrivateImplementationDetails>.A10494D90314704E24CA5786F6376A6097558F10BB7880B539C8B80312DCA080), 12, 200, 542879007);
					array2 = array5;
					goto IL_0073;
				}
				case 12:
					cChessLevel = sortedLevelList[num2];
					if (cChessLevel != null)
					{
						num = 6;
						continue;
					}
					obj = null;
					break;
				case 15:
					if (num4 >= array2.Length)
					{
						goto IL_006a;
					}
					num = 5;
					continue;
				case 1:
					array4 = array2;
					num2 = startIndex;
					goto IL_00ee;
				case 7:
				{
					int[] array3 = new int[2];
					array3[0] = 3;
					array3[ExprUtility.Xor((-2097817526), (-2097817525))] = 4;
					array2 = array3;
					goto IL_0073;
				}
				case 14:
					chessNumGroup = Panel_CardTips.GetNumGroupByIndex((cfg.Board.CChessLevel)(cChessLevel), (targetNumIndex));
					if (chessNumGroup != null)
					{
						num = 8;
						continue;
					}
					goto IL_02d6;
				case 5:
				{
					int num3 = array2[num4];
					Panel_CardTips.TryAddNumIfNotExists((List<(int level, cfg.Board.ChessNumGroup numGroup, int numIndex)>)(numDataList), (cfg.Board.CChessLevel)(cChessLevel), (num3));
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_026c;
				}
				case 10:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00ee;
				case 6:
					obj = ((cfg.Board.CChessLevel)(cChessLevel)).BaseInfo;
					break;
				case 9:
					numDataList.Add((((cfg.Board.CChessLevel)(cChessLevel)).ChessLevel, chessNumGroup, targetNumIndex));
					return num2;
				case 0:
					{
						int[] array = new int[ExprUtility.Xor((-2097817526), (-2097817525))];
						array[0] = 4;
						array2 = array;
						goto IL_0073;
					}
					IL_026c:
					num = 15;
					continue;
					IL_00ee:
					num = 13;
					continue;
					IL_006a:
					num = 10;
					continue;
					IL_0073:
					num = 1;
					continue;
					IL_02d6:
					if (array4 != null)
					{
						num = 2;
						continue;
					}
					goto IL_006a;
				}
				obj2 = obj;
				num = 11;
			}
		}

		private static bool IsNumAlreadyAdded(List<(int level, cfg.Board.ChessNumGroup numGroup, int numIndex)> numDataList, int numIndex)
		{
			switch (0)
			{
			default:
			{
				List<(int, cfg.Board.ChessNumGroup, int)>.Enumerator enumerator = numDataList.GetEnumerator();
				try
				{
					while (true)
					{
						IL_003d:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0029;
								}
								num = 1;
								continue;
							case 0:
								return (byte)(1) != 0;
							}
							if (enumerator.Current.Item3 == numIndex)
							{
								num = 0;
								continue;
							}
							goto IL_003d;
							continue;
							end_IL_0029:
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
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		private static void TryAddNumIfNotExists(List<(int level, cfg.Board.ChessNumGroup numGroup, int numIndex)> numDataList, cfg.Board.CChessLevel levelConf, int numIndex)
		{
			int num;
			if (levelConf != null)
			{
				num = 0;
				goto IL_0008;
			}
			object obj = null;
			goto IL_00b6;
			IL_0008:
			cfg.Board.ChessNumGroup chessNumGroup = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					numDataList.Add((((cfg.Board.CChessLevel)(levelConf)).ChessLevel, chessNumGroup, numIndex));
					return;
				case 5:
					if (!Panel_CardTips.IsNumAlreadyAdded((List<(int level, cfg.Board.ChessNumGroup numGroup, int numIndex)>)(numDataList), (numIndex)))
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					if (((cfg.Board.ChessNumGroup)(chessNumGroup)).Type != cfg.Board.EChessNumericType.None)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					if (obj2 != null)
					{
						num = 5;
						continue;
					}
					return;
				case 1:
					chessNumGroup = Panel_CardTips.GetNumGroupByIndex((cfg.Board.CChessLevel)(levelConf), (numIndex));
					if (chessNumGroup != null)
					{
						num = 3;
						continue;
					}
					return;
				}
				break;
			}
			obj = ((cfg.Board.CChessLevel)(levelConf)).BaseInfo;
			goto IL_00b6;
			IL_00b6:
			obj2 = obj;
			num = 2;
			goto IL_0008;
		}

		private static cfg.Board.ChessNumGroup GetNumGroupByIndex(cfg.Board.CChessLevel levelConf, int numIndex)
		{
			int num;
			if (levelConf != null)
			{
				num = 6;
				goto IL_000b;
			}
			object obj = null;
			goto IL_0123;
			IL_000b:
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(levelConf)).BaseInfo)).Num2;
				case 4:
					switch (numIndex - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					case 0:
						num = 0;
						break;
					case 2:
						num = 5;
						break;
					case 3:
						num = 3;
						break;
					case 1:
						num = 2;
						break;
					default:
						return null;
					}
					continue;
				case 0:
					return ((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(levelConf)).BaseInfo)).Num1;
				case 5:
					return ((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(levelConf)).BaseInfo)).Num3;
				case 3:
					return ((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(levelConf)).BaseInfo)).Num4;
				case 1:
					if (obj2 != null)
					{
						num = 4;
						continue;
					}
					return null;
				}
				break;
			}
			obj = ((cfg.Board.CChessLevel)(levelConf)).BaseInfo;
			goto IL_0123;
			IL_0123:
			obj2 = obj;
			num = 1;
			goto IL_000b;
		}

		private void ClearBasicContentItems()
		{
			switch (0)
			{
			}
			List<Item_BasicContentText>.Enumerator enumerator = _basicContentItemList.GetEnumerator();
			try
			{
				object obj = default;
				Transform transform = default;
				Item_BasicContentText current = default;
				while (true)
				{
					IL_0072:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0031;
							}
							num = 0;
							continue;
						case 3:
							if (!(UnityEngine.Object)(obj) == (UnityEngine.Object)(null))
							{
								num = 4;
								continue;
							}
							break;
						case 2:
							((UIBasePool<Item_BasicContentText>)(UIBasePoolManager<Item_BasicContentText>.GetUIBasePool((string)("VGameUI/ReflectionCardShop/Prefabs/DependentRes/Item/Item_BasicContentText.prefab"), (Transform)(transform), (((byte)(1))) != 0, (ExprUtility.Xor((-2097817526), (-2097817525))), (100)))).Release((Item_BasicContentText)(current));
							break;
						case 4:
							transform = ((Transform)(current.OwnerRectTransform)).parent;
							if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
							{
								num = 2;
								continue;
							}
							break;
						default:
							current = enumerator.Current;
							obj = current?.OwnerRectTransform;
							num = 3;
							continue;
						}
						goto IL_0072;
						continue;
						end_IL_0031:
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
			_basicContentItemList.Clear();
		}

		private void CreateAndSetupBaseEffectItems(List<cfg.Board.CChessLevel> sortedLevelList, List<(int level, cfg.Board.ChessNumGroup numGroup, int numIndex)> numDataList, int cardLevel)
		{
			int num = 1;
			Item_BasicContentText item_BasicContentText = default;
			int item = default;
			int item3 = default;
			cfg.Board.ChessNumGroup item2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComPnl_ContentRectTransform) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 0:
					if (numDataList.Count == 0)
					{
						return;
					}
					num = 2;
					break;
				case 2:
				{
					cfg.Board.CChessLevel cChessLevel = Panel_CardTips.FindCurrentLevelConf((List<cfg.Board.CChessLevel>)(sortedLevelList), (cardLevel));
					List<(Item_BasicContentText, int, int)> list = new List<(Item_BasicContentText, int, int)>();
					List<(int, cfg.Board.ChessNumGroup, int)>.Enumerator enumerator = numDataList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00d8:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0082;
									}
									num = 1;
									continue;
								case 2:
									list.Add((item_BasicContentText, item, item3));
									_basicContentItemList.Add(item_BasicContentText);
									((Panel_CardTips)(this)).SetupBaseContentItem((Item_BasicContentText)(item_BasicContentText), (item), (cfg.Board.ChessNumGroup)(item2), (item3), (cfg.Board.CChessLevel)(cChessLevel), (cardLevel));
									break;
								default:
								{
									(int, cfg.Board.ChessNumGroup, int) current = enumerator.Current;
									item = current.Item1;
									item2 = current.Item2;
									item3 = current.Item3;
									item_BasicContentText = ((Panel_CardTips)(this)).CreateBaseContentItem();
									if (item_BasicContentText != null)
									{
										num = 2;
										continue;
									}
									break;
								}
								}
								goto IL_00d8;
								continue;
								end_IL_0082:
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
					((Panel_CardTips)(this)).SortAndLayoutItems((List<(Item_BasicContentText item, int level, int numIndex)>)(list));
					return;
				}
				}
			}
		}

		private Item_BasicContentText CreateBaseContentItem()
		{
			Item_BasicContentText item_BasicContentText = ((UIBasePool<Item_BasicContentText>)(UIBasePoolManager<Item_BasicContentText>.GetUIBasePool((string)("VGameUI/ReflectionCardShop/Prefabs/DependentRes/Item/Item_BasicContentText.prefab"), (Transform)(((Panel_CardTipsBase)(this)).u_ComPnl_ContentRectTransform), (((byte)(1))) != 0, (1), (100)))).Get();
			((Transform)(item_BasicContentText.OwnerRectTransform)).SetParent((Transform)(((Panel_CardTipsBase)(this)).u_ComPnl_ContentRectTransform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((GameObject)(item_BasicContentText.OwnerGameObject)).SetActive((((byte)(1))) != 0);
			return item_BasicContentText;
		}

		private static cfg.Board.CChessLevel FindCurrentLevelConf(List<cfg.Board.CChessLevel> sortedLevelList, int cardLevel)
		{
			switch (0)
			{
			default:
			{
				int num = cardLevel - (1);
				List<cfg.Board.CChessLevel>.Enumerator enumerator = sortedLevelList.GetEnumerator();
				int num2;
				try
				{
					cfg.Board.CChessLevel current = default;
					while (true)
					{
						IL_0064:
						num2 = 3;
						while (true)
						{
							switch (num2)
							{
							case 1:
								return current;
							case 3:
								if (enumerator.MoveNext())
								{
									num2 = 2;
									continue;
								}
								goto end_IL_003b;
							case 0:
								if (((cfg.Board.CChessLevel)(current)).ChessLevel == num)
								{
									num2 = 1;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							goto IL_0064;
							continue;
							end_IL_003b:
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
				num2 = 2;
				int num3 = default;
				cfg.Board.CChessLevel cChessLevel = default;
				while (true)
				{
					switch (num2)
					{
					case 4:
						if (num3 < 0)
						{
							return null;
						}
						num2 = 3;
						break;
					case 0:
						if (((cfg.Board.CChessLevel)(cChessLevel)).ChessLevel <= num)
						{
							return cChessLevel;
						}
						goto IL_00fd;
					case 1:
						num3 -= 1;
						goto IL_0128;
					default:
						num3 = sortedLevelList.Count - ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0128;
					case 3:
						{
							cChessLevel = sortedLevelList[num3];
							if (cChessLevel != null)
							{
								num2 = 0;
								break;
							}
							goto IL_00fd;
						}
						IL_00fd:
						num2 = 1;
						break;
						IL_0128:
						num2 = 4;
						break;
					}
				}
			}
			}
		}

		private void SetupBaseContentItem(Item_BasicContentText item, int level, cfg.Board.ChessNumGroup numGroup, int numIndex, cfg.Board.CChessLevel currentLevelConf, int cardLevel)
		{
			int num = 2;
			bool flag2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					flag2 = ((cardLevel - (1) < level) ? 1 : 0) == 0;
					num = (flag2 ? 0 : 3);
					break;
				case 3:
					num3 = ((cardLevel > 0) ? 1 : 0);
					goto IL_0086;
				case 0:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0086;
				case 1:
					{
						bool flag = (byte)num2 != 0;
						Panel_CardTips.SetItemPointColor((Item_BasicContentText)(item), ((flag2 ? ((byte)1) : ((byte)0))) != 0);
						(FP, cfg.Board.ChessNumGroup) tuple = Panel_CardTips.GetCurrentNumValue((cfg.Board.CChessLevel)(currentLevelConf), (cfg.Board.ChessNumGroup)(numGroup), (numIndex));
						FP item2 = tuple.Item1;
						string text = Panel_CardTips.BuildContentText((cfg.Board.ChessNumGroup)(tuple.Item2), (item2), (level), ((flag2 ? ((byte)1) : ((byte)0))) != 0);
						Panel_CardTips.SetItemText((Item_BasicContentText)(item), (string)(text), ((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0086:
					num2 = num3;
					num = 1;
					break;
				}
			}
		}

		private unsafe static void SetItemPointColor(Item_BasicContentText item, bool isReached)
		{
			int num;
			if (item != null)
			{
				num = 3;
				goto IL_0008;
			}
			object obj = null;
			goto IL_00fd;
			IL_0008:
			object obj2 = default;
			Color color = default;
			object obj3 = default;
			Image image = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (UnityEngine.ColorUtility.TryParseHtmlString((string)(obj2), out color))
					{
						num = 4;
						continue;
					}
					return;
				case 5:
					if ((UnityEngine.Object)(obj3) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					continue;
				case 4:
					((Graphic)(image)).color = (color);
					return;
				case 1:
					image = ((UnityEngine.Component)(((Item_BasicContentTextBase)(item)).u_ComImg_PointRectTransform)).GetComponent<Image>();
					if ((UnityEngine.Object)(image) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					((GameObject)(((UnityEngine.Component)(image)).gameObject)).SetActive((((byte)(1))) != 0);
					obj2 = ((!isReached) ? "#808080" : "#4bff8f");
					num = 2;
					continue;
				}
				break;
			}
			obj = ((Item_BasicContentTextBase)(item)).u_ComImg_PointRectTransform;
			goto IL_00fd;
			IL_00fd:
			obj3 = obj;
			num = 5;
			goto IL_0008;
		}

		private static (FP value, cfg.Board.ChessNumGroup descGroup) GetCurrentNumValue(cfg.Board.CChessLevel currentLevelConf, cfg.Board.ChessNumGroup defaultGroup, int numIndex)
		{
			object obj;
			if (currentLevelConf == null)
			{
				obj = null;
				goto IL_00e3;
			}
			int num = 5;
			goto IL_0008;
			IL_0008:
			cfg.Board.ChessNumGroup chessNumGroup = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if ((((cfg.Board.ChessNumGroup)(chessNumGroup)).BaseValue) != ((FP)(0)))
					{
						num = 3;
						continue;
					}
					goto IL_0037;
				case 4:
					chessNumGroup = Panel_CardTips.GetNumGroupByIndex((cfg.Board.CChessLevel)(currentLevelConf), (numIndex));
					if (chessNumGroup != null)
					{
						num = 6;
						continue;
					}
					goto IL_0037;
				case 2:
					num = ((obj2 == null) ? 1 : 4);
					continue;
				case 3:
					return (value: ((cfg.Board.ChessNumGroup)(chessNumGroup)).BaseValue, descGroup: chessNumGroup);
				case 1:
					return (value: ((cfg.Board.ChessNumGroup)(defaultGroup)).BaseValue, descGroup: defaultGroup);
				case 0:
					{
						return (value: ((cfg.Board.ChessNumGroup)(defaultGroup)).BaseValue, descGroup: defaultGroup);
					}
					IL_0037:
					num = 0;
					continue;
				}
				break;
			}
			obj = ((cfg.Board.CChessLevel)(currentLevelConf)).BaseInfo;
			goto IL_00e3;
			IL_00e3:
			obj2 = obj;
			num = 2;
			goto IL_0008;
		}

		private unsafe static string BuildContentText(cfg.Board.ChessNumGroup numGroup, FP currentValue, int level, bool isReached)
		{
			int num;
			if (numGroup != null)
			{
				num = 4;
				goto IL_000b;
			}
			object obj = null;
			goto IL_0144;
			IL_000b:
			object obj6 = default;
			object obj9 = default;
			cfg.Board.CChessNumericConf cChessNumericConf2 = default;
			object obj8 = default;
			object obj3 = default;
			object obj4 = default;
			string text = default;
			while (true)
			{
				object obj5;
				string text3;
				object obj10;
				object obj7;
				switch (num)
				{
				case 10:
					obj5 = obj6;
					text3 = ZString.Format((string)("<绿>{0}]] "), (string)(ZString.Format((string)("{0:0.##}%"), (((FP*)((nint)(&currentValue)))->AsDouble() * 2074002104))));
					goto IL_0192;
				case 8:
					obj10 = obj9;
					if (numGroup != null)
					{
						obj6 = obj10;
						num = 0;
						continue;
					}
					goto IL_0178;
				case 1:
					obj5 = obj6;
					text3 = ZString.Format((string)("<绿>{0}]] "), (currentValue));
					goto IL_0192;
				case 0:
					obj10 = obj6;
					if (((cfg.Board.ChessNumGroup)(numGroup)).Type != (cfg.Board.EChessNumericType)(0x23965891 ^ 597055631))
					{
						goto IL_0178;
					}
					obj6 = obj10;
					num = 10;
					continue;
				case 7:
					obj = ((cfg.Board.CChessNumericConf)(cChessNumericConf2)).Desc;
					break;
				default:
				{
					cfg.Board.CChessNumericConf cChessNumericConf = ((cfg.Board.ChessNumGroup)(numGroup)).Type_Ref;
					if (cChessNumericConf == null)
					{
						cChessNumericConf2 = cChessNumericConf;
						num = 9;
					}
					else
					{
						cChessNumericConf2 = cChessNumericConf;
						num = 7;
					}
					continue;
				}
				case 2:
					obj7 = "";
					goto IL_015e;
				case 6:
					obj7 = obj8;
					if (obj7 == null)
					{
						obj9 = obj7;
						num = 2;
						continue;
					}
					goto IL_015e;
				case 5:
				{
					object obj2 = obj3;
					string text2 = (string)obj4;
					text = ZString.Format((string)(obj2), (string)(text2));
					if (!isReached)
					{
						num = 3;
						continue;
					}
					return text;
				}
				case 9:
					obj = null;
					break;
				case 3:
					{
						int num2 = ExprUtility.Add((level), (ExprUtility.Xor((-2097817526), (-2097817525))));
						return ZString.Format((string)("{0} (等级{1}解锁)"), (string)(text), (num2));
					}
					IL_015e:
					obj9 = obj7;
					num = 8;
					continue;
					IL_0192:
					obj4 = text3;
					obj3 = obj5;
					num = 5;
					continue;
					IL_0178:
					obj6 = obj10;
					num = 1;
					continue;
				}
				break;
			}
			goto IL_0144;
			IL_0144:
			obj8 = obj;
			num = 6;
			goto IL_000b;
		}

		private static void SetItemText(Item_BasicContentText item, string contentText, bool applyGray = false)
		{
			object obj;
			if (item == null)
			{
				obj = null;
				goto IL_00aa;
			}
			int num = 3;
			goto IL_0008;
			IL_0008:
			object obj2 = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			int num2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI3;
				int num3;
				switch (num)
				{
				case 1:
					if ((UnityEngine.Object)(obj2) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					continue;
				case 4:
					textMeshProUGUI3 = textMeshProUGUI4;
					num3 = 6;
					goto IL_00ce;
				case 6:
					textMeshProUGUI3 = textMeshProUGUI4;
					num3 = 5;
					goto IL_00ce;
				case 0:
				{
					TextMeshProUGUI textMeshProUGUI5 = textMeshProUGUI2;
					if (!applyGray)
					{
						textMeshProUGUI4 = textMeshProUGUI5;
						num = 6;
					}
					else
					{
						textMeshProUGUI4 = textMeshProUGUI5;
						num = 4;
					}
					continue;
				}
				case 5:
					textMeshProUGUI2 = ((UnityEngine.Component)(((Item_BasicContentTextBase)(item)).u_ComTxt_BasicContentRectTransform)).GetComponent<TextMeshProUGUI>();
					if ((UnityEngine.Object)(textMeshProUGUI2) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					{
						((TMP_Text)(textMeshProUGUI)).SetTextWithStyle((ETextStyle)(num2), (string)(contentText), (((byte)(1))) != 0);
						((GameObject)(((UnityEngine.Component)(textMeshProUGUI2)).gameObject)).SetActive((((byte)(1))) != 0);
						return;
					}
					IL_00ce:
					num2 = num3;
					textMeshProUGUI = textMeshProUGUI3;
					num = 2;
					continue;
				}
				break;
			}
			obj = ((Item_BasicContentTextBase)(item)).u_ComTxt_BasicContentRectTransform;
			goto IL_00aa;
			IL_00aa:
			obj2 = obj;
			num = 1;
			goto IL_0008;
		}

		private void SortAndLayoutItems(List<(Item_BasicContentText item, int level, int numIndex)> itemWithSortInfo)
		{
			int num = 4;
			int num2 = default;
			Item_BasicContentText item = default;
			Comparison<(Item_BasicContentText, int, int)> comparison = default;
			List<(Item_BasicContentText, int, int)> list = default;
			object obj = default;
			while (true)
			{
				List<(Item_BasicContentText, int, int)> list2;
				Comparison<(Item_BasicContentText item, int level, int numIndex)> comparison2;
				RectTransform rectTransform;
				switch (num)
				{
				case 6:
					if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComPnl_ContentRectTransform) != (UnityEngine.Object)(null))
					{
						num = 9;
						continue;
					}
					return;
				case 2:
					num = ((num2 >= itemWithSortInfo.Count) ? 6 : 1);
					continue;
				case 3:
					((Transform)(item.OwnerRectTransform)).SetSiblingIndex((num2));
					goto IL_00d3;
				default:
					list2 = itemWithSortInfo;
					comparison2 = <>c.<>9__48_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						list = list2;
						num = 5;
						continue;
					}
					goto IL_0173;
				case 5:
					list2 = list;
					comparison2 = (<>c.<>9__48_0 = ((Item_BasicContentText item, int level, int numIndex) a, (Item_BasicContentText item, int level, int numIndex) b) =>
					{
						int num3 = 0;
						while (true)
						{
							switch (num3)
							{
							default:
							{
								int num4 = a.level.CompareTo(b.level);
								if (num4 != 0)
								{
									return num4;
								}
								break;
							}
							case 1:
								return a.numIndex.CompareTo(b.numIndex);
							}
							num3 = 1;
						}
					});
					goto IL_0173;
				case 8:
					num2 += 1;
					goto IL_00de;
				case 1:
					item = itemWithSortInfo[num2].item;
					rectTransform = item?.OwnerRectTransform;
					break;
				case 0:
					if ((UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					goto IL_00d3;
				case 7:
					list.Sort(comparison);
					num2 = 0;
					goto IL_00de;
				case 9:
					{
						LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Panel_CardTipsBase)(this)).u_ComPnl_ContentRectTransform));
						return;
					}
					IL_00d3:
					num = 8;
					continue;
					IL_00de:
					num = 2;
					continue;
					IL_0173:
					comparison = comparison2;
					list = list2;
					num = 7;
					continue;
				}
				obj = rectTransform;
				num = 0;
			}
		}

		private void SetBaseEffectIcon(List<cfg.Board.CChessLevel> sortedLevelList, cfg.Board.CChess chessConf)
		{
			int num = 4;
			string text = default;
			Image image = default;
			cfg.Board.CChessLevel cChessLevel = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					((cfg.Board.CChessLevel)(sortedLevelList[0])).BaseInfo;
					text = ((cfg.Board.CChess)(chessConf)).Icon;
					num = ((!string.IsNullOrEmpty(text)) ? 5 : 8);
					break;
				case 1:
					image = ((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_BasicContentRectTransform)).GetComponent<Image>();
					if ((UnityEngine.Object)(image) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 9:
					if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComTxt_BasicContentRectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 0:
					obj = null;
					goto IL_01b0;
				case 6:
				{
					cfg.Board.CChessLevel cChessLevel2 = sortedLevelList[0];
					if (cChessLevel2 == null)
					{
						cChessLevel = cChessLevel2;
						num = 0;
					}
					else
					{
						cChessLevel = cChessLevel2;
						num = 3;
					}
					break;
				}
				default:
					if (sortedLevelList.Count == 0)
					{
						return;
					}
					num = 6;
					break;
				case 7:
					if (obj2 == null)
					{
						return;
					}
					num = 9;
					break;
				case 5:
					((GameObject)(((UnityEngine.Component)(image)).gameObject)).SetActive((((byte)(1))) != 0);
					((ETTask)(((Image)(image)).SetImageSpriteByIconStr((string)(text), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					return;
				case 3:
					obj = ((cfg.Board.CChessLevel)(cChessLevel)).BaseInfo;
					goto IL_01b0;
				case 8:
					{
						((GameObject)(((UnityEngine.Component)(image)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_01b0:
					obj2 = obj;
					num = 7;
					break;
				}
			}
		}

		private void UpdateCondition(cfg.Board.CChess chessConf)
		{
			int num = ((chessConf == null) ? 11 : 1);
			TextMeshProUGUI textMeshProUGUI = default;
			string text = default;
			bool flag = default;
			string text3 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			string text2 = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 6:
				{
					TextMeshProUGUI textMeshProUGUI5 = ((Panel_CardTipsBase)(this)).u_ComTxt_ConditionContentTextMeshProUGUI;
					if ((object)textMeshProUGUI5 == null)
					{
						textMeshProUGUI = textMeshProUGUI5;
						num = 18;
					}
					else
					{
						textMeshProUGUI = textMeshProUGUI5;
						num = 16;
					}
					break;
				}
				case 7:
					((TMP_Text)(((Panel_CardTipsBase)(this)).u_ComTxt_ConditionContentTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(text), (((byte)(1))) != 0);
					return;
				case 16:
					((GameObject)(((UnityEngine.Component)(textMeshProUGUI)).gameObject)).Active((((byte)(0))) != 0);
					return;
				case 3:
					((GameObject)(((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_ConditionTitleTextMeshProUGUI)).gameObject)).Active(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_029d;
				case 4:
					((GameObject)(((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_ConditionContentTextMeshProUGUI)).gameObject)).Active(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 2;
						break;
					}
					return;
				case 14:
					num3 = (((string.IsNullOrWhiteSpace(text3) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_035a;
				case 9:
					num = 6;
					break;
				case 18:
					return;
				case 19:
					if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComTxt_ConditionContentTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 5:
					num3 = 1;
					goto IL_035a;
				default:
				{
					TextMeshProUGUI textMeshProUGUI6 = ((Panel_CardTipsBase)(this)).u_ComTxt_ConditionTitleTextMeshProUGUI;
					if ((object)textMeshProUGUI6 == null)
					{
						textMeshProUGUI2 = textMeshProUGUI6;
						num = 9;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI6;
						num = 20;
					}
					break;
				}
				case 12:
					text = "";
					if (!string.IsNullOrWhiteSpace(text3))
					{
						text = text3;
					}
					num = 15;
					break;
				case 15:
					if (!string.IsNullOrWhiteSpace(text2))
					{
						num = 8;
						break;
					}
					goto IL_0236;
				case 0:
					((TMP_Text)(textMeshProUGUI4)).SetTextWithStyle((ETextStyle)(2), (string)("强化条件"), (((byte)(1))) != 0);
					goto case 17;
				case 17:
					num = 12;
					break;
				case 8:
					if (!string.IsNullOrWhiteSpace(text))
					{
						num = 10;
						break;
					}
					text = text2;
					goto IL_0236;
				case 1:
					text2 = "";
					text3 = "";
					num = ((!string.IsNullOrWhiteSpace(text2)) ? 5 : 14);
					break;
				case 2:
				{
					TextMeshProUGUI textMeshProUGUI3 = ((Panel_CardTipsBase)(this)).u_ComTxt_ConditionTitleTextMeshProUGUI;
					if ((object)textMeshProUGUI3 == null)
					{
						textMeshProUGUI4 = textMeshProUGUI3;
						num = 17;
					}
					else
					{
						textMeshProUGUI4 = textMeshProUGUI3;
						num = 0;
					}
					break;
				}
				case 20:
					((GameObject)(((UnityEngine.Component)(textMeshProUGUI2)).gameObject)).Active((((byte)(0))) != 0);
					goto case 9;
				case 10:
					text = ZString.Concat((string)(text), (string)("\n"), (string)(text2));
					goto IL_0236;
				case 13:
					{
						flag = (byte)num2 != 0;
						if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComTxt_ConditionTitleTextMeshProUGUI) != (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_029d;
					}
					IL_035a:
					num2 = num3;
					num = 13;
					break;
					IL_0236:
					num = 7;
					break;
					IL_029d:
					num = 19;
					break;
				}
			}
		}

		private void UpdatePowerEffect(cfg.Board.CChessInfo powerInfo, cfg.Board.CChess chessConf, int powerReferenceId)
		{
			int num = 0;
			bool flag = default;
			string text2 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			Image image = default;
			string text3 = default;
			PassiveSkill passiveSkill = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					flag = (string.IsNullOrEmpty(text2) ? 1 : 0) == 0;
					((GameObject)(((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComItem_TokenIconRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComTxt_SeniorContentRectTransform) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_01d3;
				case 6:
					textMeshProUGUI = ((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_SeniorContentRectTransform)).GetComponent<TextMeshProUGUI>();
					if ((UnityEngine.Object)(textMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_01d3;
				case 3:
					if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComTxt_SeniorContentRectTransform) != (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					return;
				case 15:
					((GameObject)(((UnityEngine.Component)(textMeshProUGUI)).gameObject)).Active(((flag ? ((byte)1) : ((byte)0))) != 0);
					num = (flag ? 4 : 17);
					break;
				case 7:
					if ((UnityEngine.Object)(image) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					return;
				case 14:
					text2 = ZString.Format((string)("       {0}"), (string)(ZString.Format((string)(text3), (string)(((cfg.Board.CChess)(chessConf)).Name), (string)(((PassiveSkill)(passiveSkill)).Desc))));
					goto IL_049a;
				case 1:
					((GameObject)(((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_SpecialTitleRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((powerReferenceId), (1));
					text2 = "";
					if (passiveSkill != null)
					{
						num = 16;
						break;
					}
					goto IL_049a;
				default:
					if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComTxt_SeniorTitleTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_0135;
				case 16:
					text3 = Lang.GetText((600002), (((byte)(0))) != 0);
					if (((cfg.Board.CChess)(chessConf)).Type == (cfg.Board.ECellType)2)
					{
						num = 8;
						break;
					}
					goto IL_0141;
				case 4:
					((TMP_Text)(textMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(text2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_01d3;
				case 5:
					((GameObject)(((UnityEngine.Component)(image)).gameObject)).SetActive((((byte)(0))) != 0);
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Panel_CardTipsBase)(this)).u_ComTxt_SeniorContentRectTransform));
					return;
				case 10:
					((GameObject)(((UnityEngine.Component)(image)).gameObject)).SetActive((((byte)(0))) != 0);
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Panel_CardTipsBase)(this)).u_ComTxt_SeniorContentRectTransform));
					return;
				case 13:
					((TMP_Text)(((Panel_CardTipsBase)(this)).u_ComTxt_SeniorTitleTextMeshProUGUI)).text = (string)("强化效果");
					((GameObject)(((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_SeniorTitleTextMeshProUGUI)).gameObject)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0135;
				case 17:
					((TMP_Text)(textMeshProUGUI)).text = (string)("暂无");
					goto IL_01d3;
				case 8:
					text3 = Lang.GetText((600001), (((byte)(0))) != 0);
					goto IL_0141;
				case 2:
					((GameObject)(((UnityEngine.Component)(image)).gameObject)).SetActive((((byte)(1))) != 0);
					((ETTask)(((Panel_CardTips)(this)).LoadPowerIconAndRefreshLayout((Image)(image), (string)(text), (RectTransform)(((Panel_CardTipsBase)(this)).u_ComTxt_SeniorContentRectTransform)))).Coroutine();
					return;
				case 12:
					image = ((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_SeniorContentRectTransform)).GetComponent<Image>();
					num = ((ExprUtility.And(((UnityEngine.Object)(image) != (UnityEngine.Object)(null) ? 1 : 0), (flag ? 1 : 0)) != 0 && powerInfo != null) ? 11 : 7);
					break;
				case 11:
					{
						text = ((cfg.Board.CChess)(chessConf)).Icon;
						num = ((!string.IsNullOrEmpty(text)) ? 2 : 5);
						break;
					}
					IL_049a:
					num = 9;
					break;
					IL_0141:
					num = 14;
					break;
					IL_01d3:
					num = 3;
					break;
					IL_0135:
					num = 1;
					break;
				}
			}
		}

		private void UpdateChessBoxDesc(cfg.Board.CBoard board)
		{
			int num = 15;
			object obj4 = default;
			object obj3 = default;
			bool flag = default;
			bool flag2 = default;
			ChessCardCacheComponent chessCardCacheComponent = default;
			string text3 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				string text;
				object obj5;
				switch (num)
				{
				case 0:
					obj = obj4;
					if (obj == null)
					{
						obj3 = obj;
						num = 3;
						break;
					}
					goto IL_03fc;
				case 9:
					((GameObject)(((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_CardDescTextMeshProUGUI)).gameObject)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (flag)
					{
						num = ((!flag2) ? 19 : 2);
					}
					else
					{
						num = 10;
					}
					break;
				case 12:
				{
					ChessCardCacheComponent chessCardCache2 = _chessCardCache;
					if (chessCardCache2 == null)
					{
						chessCardCacheComponent = chessCardCache2;
						num = 11;
					}
					else
					{
						chessCardCacheComponent = chessCardCache2;
						num = 13;
					}
					break;
				}
				case 4:
					if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComTxt_CardDescTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_03a0;
				case 3:
					obj = string.Empty;
					goto IL_03fc;
				case 19:
					text = ZString.Format((string)("完成调查剧情{0}后领取"), (string)(text3));
					goto IL_040a;
				case 11:
					obj5 = null;
					goto IL_03e0;
				case 18:
					if (!(UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComLineImage) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 13:
					obj5 = ((ChessCardCacheComponent)(chessCardCacheComponent)).GetChessBoxUnlockSource((((cfg.Board.CBoard)(board)).Id));
					goto IL_03e0;
				case 2:
					text = ZString.Format((string)("{0}\n\n完成调查剧情{1}后领取"), (string)(((cfg.Board.CBoard)(board)).Desc), (string)(text3));
					goto IL_040a;
				case 14:
					((GameObject)(((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_CardDescTextMeshProUGUI)).gameObject)).Active((((byte)(0))) != 0);
					((TMP_Text)(((Panel_CardTipsBase)(this)).u_ComTxt_CardDescTextMeshProUGUI)).text = (string)("");
					goto IL_03a0;
				default:
					flag2 = (string.IsNullOrEmpty(((cfg.Board.CBoard)(board)).Desc) ? 1 : 0) == 0;
					if (_chessCardCache == null)
					{
						num = 7;
						break;
					}
					goto IL_0389;
				case 8:
					text3 = (string)obj3;
					flag = (string.IsNullOrEmpty(text3) ? 1 : 0) == 0;
					num = ((!flag2 && !flag) ? 4 : 5);
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComLineImage)).gameObject)).Active((((byte)(0))) != 0);
					return;
				case 16:
					if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComLineImage) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					return;
				case 17:
				{
					string text2 = (string)obj2;
					((TMP_Text)(((Panel_CardTipsBase)(this)).u_ComTxt_CardDescTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(text2), (((byte)(1))) != 0);
					goto IL_00e9;
				}
				case 6:
					((GameObject)(((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComLineImage)).gameObject)).Active((((byte)(1))) != 0);
					return;
				case 5:
					if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComTxt_CardDescTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_00e9;
				case 7:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					TraceRt.ViewEnter((242090393));
					ChessCardCacheComponent chessCardCache = ((Entity)(clientScene)).GetOrAddComponent<ChessCardCacheComponent>();
					TraceRt.ViewExit();
					_chessCardCache = chessCardCache;
					goto IL_0389;
				}
				case 10:
					{
						text = ((cfg.Board.CBoard)(board)).Desc;
						goto IL_040a;
					}
					IL_00e9:
					num = 16;
					break;
					IL_03a0:
					num = 18;
					break;
					IL_0389:
					num = 12;
					break;
					IL_03fc:
					obj3 = obj;
					num = 8;
					break;
					IL_03e0:
					obj4 = obj5;
					num = 0;
					break;
					IL_040a:
					obj2 = text;
					num = 17;
					break;
				}
			}
		}

		private void UpdateStoryDesc(cfg.Board.CChess chessConf, int shopLevel = 0)
		{
			int num = ((chessConf == null) ? 16 : 9);
			int num2 = default;
			string text3 = default;
			object obj3 = default;
			bool flag2 = default;
			bool flag = default;
			object obj2 = default;
			object obj5 = default;
			ChessCardCacheComponent chessCardCacheComponent = default;
			while (true)
			{
				int num3;
				object obj4;
				string text;
				object obj;
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComLineImage) != (UnityEngine.Object)(null))
					{
						num = 23;
						break;
					}
					return;
				case 14:
					((GameObject)(((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComLineImage)).gameObject)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 15:
					((GameObject)(((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_CardDescTextMeshProUGUI)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((TMP_Text)(((Panel_CardTipsBase)(this)).u_ComTxt_CardDescTextMeshProUGUI)).text = (string)("");
					goto IL_0496;
				case 23:
					((GameObject)(((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComLineImage)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 24:
				{
					num3 = num2;
					Scene clientScene = YIUIComponent.ClientScene;
					TraceRt.ViewEnter((69271364));
					ChessCardCacheComponent chessCardCache2 = ((Entity)(clientScene)).GetOrAddComponent<ChessCardCacheComponent>();
					TraceRt.ViewExit();
					_chessCardCache = chessCardCache2;
					goto IL_0527;
				}
				case 13:
					obj4 = null;
					goto IL_0551;
				case 22:
					text3 = (string)obj3;
					flag2 = (string.IsNullOrEmpty(text3) ? 1 : 0) == 0;
					num = ((!flag && !flag2) ? 6 : 19);
					break;
				case 5:
				{
					string text2 = (string)obj2;
					((TMP_Text)(((Panel_CardTipsBase)(this)).u_ComTxt_CardDescTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(text2), (((byte)(1))) != 0);
					goto IL_00b3;
				}
				case 9:
					flag = (string.IsNullOrEmpty(((cfg.Board.CChess)(chessConf)).StoryDesc) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					num3 = ((((shopLevel > 0) ? 1 : 0) == 0) ? 1 : 0);
					if (_chessCardCache == null)
					{
						num2 = num3;
						num = 24;
						break;
					}
					goto IL_0527;
				case 21:
					text = ((cfg.Board.CChess)(chessConf)).StoryDesc;
					goto IL_057b;
				case 6:
					if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComTxt_CardDescTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					goto IL_018d;
				case 7:
					if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComLineImage) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					return;
				case 20:
					obj = obj5;
					if (obj == null)
					{
						obj3 = obj;
						num = 0;
						break;
					}
					goto IL_056d;
				case 3:
					text = ZString.Format((string)("{0}\n\n完成调查剧情{1}后领取"), (string)(((cfg.Board.CChess)(chessConf)).StoryDesc), (string)(text3));
					goto IL_057b;
				case 8:
					obj4 = ((ChessCardCacheComponent)(chessCardCacheComponent)).GetChessCardUnlockSource((((cfg.Board.CChess)(chessConf)).Id));
					goto IL_0551;
				case 1:
				{
					ChessCardCacheComponent chessCardCache = _chessCardCache;
					if (chessCardCache == null)
					{
						chessCardCacheComponent = chessCardCache;
						num = 13;
					}
					else
					{
						chessCardCacheComponent = chessCardCache;
						num = 8;
					}
					break;
				}
				case 19:
					if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComTxt_CardDescTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_00b3;
				case 12:
					((GameObject)(((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_CardDescTextMeshProUGUI)).gameObject)).Active((((byte)(1))) != 0);
					if (flag2)
					{
						num = (flag ? 3 : 10);
					}
					else
					{
						num = 21;
					}
					break;
				case 10:
					text = ZString.Format((string)("完成调查剧情{0}后领取"), (string)(text3));
					goto IL_057b;
				case 4:
					if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComLineImage) != (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					return;
				case 18:
					((GameObject)(((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_CardDescTextMeshProUGUI)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((TMP_Text)(((Panel_CardTipsBase)(this)).u_ComTxt_CardDescTextMeshProUGUI)).text = (string)("");
					goto IL_018d;
				case 11:
					if (num2 == 0)
					{
						obj = string.Empty;
						goto IL_056d;
					}
					num = 1;
					break;
				default:
					if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComTxt_CardDescTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_0496;
				case 17:
					((GameObject)(((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComLineImage)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 0:
					{
						obj = string.Empty;
						goto IL_056d;
					}
					IL_057b:
					obj2 = text;
					num = 5;
					break;
					IL_00b3:
					num = 7;
					break;
					IL_0496:
					num = 4;
					break;
					IL_0551:
					obj5 = obj4;
					num = 20;
					break;
					IL_056d:
					obj3 = obj;
					num = 22;
					break;
					IL_0527:
					num2 = num3;
					num = 11;
					break;
					IL_018d:
					num = 2;
					break;
				}
			}
		}

		private string GetEffectIcon(int passiveId, string defaultIcon)
		{
			ExprUtility.Multiply((-1691519837), (0));
			return defaultIcon;
		}

		private void SetNameAndLevel(ReflectionShopCardData shopData)
		{
			TextMeshProUGUI textMeshProUGUI = default;
			string text = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			cfg.Board.CChess cChess = default;
						goto __obf_state_1299_default;
			__obf_state_1299_3:
				((TMP_Text)(textMeshProUGUI)).text = (string)(text);
				goto IL_004d;
			__obf_state_1299_9:
				textMeshProUGUI2 = ((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_LevelRectTransform)).GetComponent<TextMeshProUGUI>();
				if ((UnityEngine.Object)(textMeshProUGUI2) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1299_5;
				}
				return;
			__obf_state_1299_1:
				if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComTxt_LevelRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1299_6;
				}
				return;
			__obf_state_1299_6:
				{
					bool flag = shopData.Level > 0;
					((GameObject)(((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_LevelRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						goto __obf_state_1299_9;
					}
					return;
				}
			__obf_state_1299_default:
				if ((UnityEngine.Object)(((Panel_CardTipsBase)(this)).u_ComTxt_NameRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1299_8;
				}
				goto IL_004d;
			__obf_state_1299_0:
				text = shopData.Name;
				cChess = ItemHelper.GetChessCfgByItemID((shopData.ChessID));
				if (cChess != null)
				{
					goto __obf_state_1299_2;
				}
				goto IL_016d;
			__obf_state_1299_4:
				text = ((cfg.Board.CChess)(cChess)).Name;
				goto IL_016d;
			__obf_state_1299_5:
				((TMP_Text)(textMeshProUGUI2)).text = (string)(ZString.Format((string)("等级 - {0}级"), (shopData.Level)));
				return;
			__obf_state_1299_2:
				if (!string.IsNullOrEmpty(((cfg.Board.CChess)(cChess)).Name))
				{
					goto __obf_state_1299_4;
				}
				goto IL_016d;
			__obf_state_1299_8:
				{
					textMeshProUGUI = ((UnityEngine.Component)(((Panel_CardTipsBase)(this)).u_ComTxt_NameRectTransform)).GetComponent<TextMeshProUGUI>();
					if ((UnityEngine.Object)(textMeshProUGUI) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1299_0;
					}
					goto IL_004d;
				}
			IL_004d:
				goto __obf_state_1299_1;
			IL_016d:
				goto __obf_state_1299_3;


		}

		private void HideAllEffectDisplays()
		{
			int num = 5;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			TextMeshProUGUI textMeshProUGUI6 = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			Image image = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					((GameObject)(((UnityEngine.Component)(textMeshProUGUI3)).gameObject)).Active((((byte)(0))) != 0);
					goto case 0;
				case 0:
					num = 6;
					break;
				case 13:
					((GameObject)(((UnityEngine.Component)(textMeshProUGUI2)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 4;
				case 4:
					num = 9;
					break;
				case 11:
					((GameObject)(((UnityEngine.Component)(textMeshProUGUI6)).gameObject)).Active((((byte)(0))) != 0);
					goto case 1;
				case 1:
					num = 7;
					break;
				case 2:
					num = 14;
					break;
				case 10:
					((GameObject)(((UnityEngine.Component)(textMeshProUGUI4)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 2;
				case 9:
				{
					TextMeshProUGUI textMeshProUGUI8 = ((Panel_CardTipsBase)(this)).u_ComTxt_CardDescTextMeshProUGUI;
					if ((object)textMeshProUGUI8 == null)
					{
						textMeshProUGUI3 = textMeshProUGUI8;
						num = 0;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI8;
						num = 12;
					}
					break;
				}
				default:
				{
					TextMeshProUGUI textMeshProUGUI7 = ((Panel_CardTipsBase)(this)).u_ComTxt_BasicContentTextMeshProUGUI;
					if ((object)textMeshProUGUI7 == null)
					{
						textMeshProUGUI6 = textMeshProUGUI7;
						num = 1;
					}
					else
					{
						textMeshProUGUI6 = textMeshProUGUI7;
						num = 11;
					}
					break;
				}
				case 8:
					return;
				case 7:
				{
					TextMeshProUGUI textMeshProUGUI5 = ((Panel_CardTipsBase)(this)).u_ComTxt_ConditionContentTextMeshProUGUI;
					if ((object)textMeshProUGUI5 == null)
					{
						textMeshProUGUI4 = textMeshProUGUI5;
						num = 2;
					}
					else
					{
						textMeshProUGUI4 = textMeshProUGUI5;
						num = 10;
					}
					break;
				}
				case 6:
				{
					Image image2 = ((Panel_CardTipsBase)(this)).u_ComLineImage;
					if ((object)image2 == null)
					{
						image = image2;
						num = 8;
					}
					else
					{
						image = image2;
						num = 3;
					}
					break;
				}
				case 14:
				{
					TextMeshProUGUI textMeshProUGUI = ((Panel_CardTipsBase)(this)).u_ComTxt_SeniorContentTextMeshProUGUI;
					if ((object)textMeshProUGUI == null)
					{
						textMeshProUGUI2 = textMeshProUGUI;
						num = 4;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI;
						num = 13;
					}
					break;
				}
				case 3:
					((GameObject)(((UnityEngine.Component)(image)).gameObject)).Active((((byte)(0))) != 0);
					return;
				}
			}
		}
	}
}
