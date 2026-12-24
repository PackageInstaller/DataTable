namespace VGame.YIUI.GloryMemory
{
	public sealed class Item_Dragging_Teamers : Item_Dragging_TeamersBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideAsync>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Dragging_Teamers <>4__this;

			public int delayFrame;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Dragging_Teamers item_Dragging_Teamers = <>4__this;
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
							goto IL_00f8;
						default:
							eTTask = ((ETTask)(((UIBase)(item_Dragging_Teamers)).PlayAllAnimEvent((UIAnimationAdapter.UIAnimEvent)(1), (delayFrame)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00f8;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00f8:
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
		private struct <PlayShowAsync>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Dragging_Teamers <>4__this;

			public int delayFrame;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Dragging_Teamers item_Dragging_Teamers = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						default:
							eTTask = ((ETTask)(((UIBase)(item_Dragging_Teamers)).PlayAllAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (delayFrame)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0050:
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

		private const string SlotNodePrefix = "Node_Slot";

		private const string Deco1Name = "Img_Deco_1";

		private const string Deco2Name = "Img_Deco_2";

		private RectTransform _deco1Rect;

		private RectTransform _deco2Rect;

		private Vector2 _deco2BaseAnchorMin;

		private Vector2 _deco2BaseAnchorMax;

		private bool _decoCached;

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

		public void SetData(GloryMemorySlotBriefData data)
		{
			object obj = data?.MemberBriefList;
			int num = 8;
			int num2 = default;
			int num6 = default;
			int num3 = default;
			Item_Dragging_Teamers_Cell item_Dragging_Teamers_Cell = default;
			List<GloryMemorySlotMemberBriefData> list = default;
			int num5 = default;
			bool flag = default;
			RectTransform rectTransform = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 9:
					num2 = Mathf.Min((num6), (((Item_Dragging_TeamersBase)(this)).Item_Dragging_Teamers_CellList.Count));
					num3 = 0;
					goto IL_0089;
				case 10:
					num = ((num3 < ((Item_Dragging_TeamersBase)(this)).Item_Dragging_Teamers_CellList.Count) ? 6 : 7);
					break;
				case 1:
					((Item_Dragging_Teamers_Cell)(item_Dragging_Teamers_Cell)).SetData((list[num5].Vtype));
					goto IL_00f7;
				default:
					list = (List<GloryMemorySlotMemberBriefData>)obj;
					if (list == null)
					{
						num = 5;
						break;
					}
					num4 = list.Count;
					goto IL_0217;
				case 4:
					((UIBase)(item_Dragging_Teamers_Cell)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_01fd;
				case 6:
					item_Dragging_Teamers_Cell = ((Item_Dragging_TeamersBase)(this)).Item_Dragging_Teamers_CellList[num3];
					if (item_Dragging_Teamers_Cell != null)
					{
						num = 0;
						break;
					}
					goto IL_00f7;
				case 0:
					num5 = ExprUtility.Subtract((((Item_Dragging_TeamersBase)(this)).Item_Dragging_Teamers_CellList.Count - ExprUtility.Xor((-2097817526), (-2097817525))), (num3));
					flag = num5 < num2;
					rectTransform = ((Item_Dragging_Teamers)(this)).GetSlot((Item_Dragging_Teamers_Cell)(item_Dragging_Teamers_Cell));
					num = ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null) ? 3 : 4);
					break;
				case 5:
					num4 = 0;
					goto IL_0217;
				case 3:
					((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_01fd;
				case 2:
					num3 += 1;
					goto IL_0089;
				case 7:
					{
						((Item_Dragging_Teamers)(this)).FitDecoToVisibleStack((num2));
						return;
					}
					IL_0217:
					num6 = num4;
					num = 9;
					break;
					IL_00f7:
					num = 2;
					break;
					IL_01fd:
					if (flag)
					{
						num = 1;
						break;
					}
					goto IL_00f7;
					IL_0089:
					num = 10;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayShowAsync>d__14))]
		public unsafe ETTask PlayShowAsync(int delayFrame = 0)
		{
			<PlayShowAsync>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.delayFrame = delayFrame;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAsync>d__15))]
		public unsafe ETTask PlayHideAsync(int delayFrame = 0)
		{
			<PlayHideAsync>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.delayFrame = delayFrame;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private RectTransform GetSlot(Item_Dragging_Teamers_Cell cell)
		{
			if (cell != null)
			{
				int num = 1;
				RectTransform rectTransform = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						rectTransform = ((Transform)(cell.OwnerRectTransform)).parent as RectTransform;
						if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
						{
							num = 0;
							continue;
						}
						goto IL_006d;
					case 2:
						if (!((UnityEngine.Object)(rectTransform)).name.StartsWith("Node_Slot", (StringComparison)(4)))
						{
							return null;
						}
						return rectTransform;
					case 0:
						{
							if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(OwnerRectTransform))
							{
								num = 2;
								continue;
							}
							goto IL_006d;
						}
						IL_006d:
						return null;
					}
					if ((UnityEngine.Object)(cell.OwnerRectTransform) == (UnityEngine.Object)(null))
					{
						break;
					}
					num = 3;
				}
			}
			return null;
		}

		private unsafe void FitDecoToVisibleStack(int memberCount)
		{
			RectTransform rectTransform2 = default;
			RectTransform rectTransform = default;
			RectTransform rectTransform3 = default;
			bool flag = default;
			Vector2 vector3 = default;
			Vector2 vector2 = default;
						goto __obf_state_594_default;
			__obf_state_594_5:
				if (!_decoCached)
				{
					return;
				}
				goto __obf_state_594_9;
			__obf_state_594_9:
				{
					List<Item_Dragging_Teamers_Cell> list = ((Item_Dragging_TeamersBase)(this)).Item_Dragging_Teamers_CellList;
					rectTransform2 = ((Item_Dragging_Teamers)(this)).GetSlot((Item_Dragging_Teamers_Cell)(list[0]));
					rectTransform = ((Item_Dragging_Teamers)(this)).GetSlot((Item_Dragging_Teamers_Cell)(list[list.Count - memberCount]));
					rectTransform3 = ((Transform)(_deco2Rect)).parent as RectTransform;
					if ((UnityEngine.Object)(rectTransform2) == (UnityEngine.Object)(null))
					{
						return;
					}
					goto __obf_state_594_2;
				}
			__obf_state_594_6:
				if ((UnityEngine.Object)(rectTransform3) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_594_1;
			__obf_state_594_10:
				if ((UnityEngine.Object)(_deco2Rect) != (UnityEngine.Object)(null))
				{
					goto __obf_state_594_3;
				}
				goto IL_0173;
			__obf_state_594_default:
				((Item_Dragging_Teamers)(this)).CacheDeco();
				flag = memberCount > ExprUtility.Multiply((-1691519837), (0));
				if ((UnityEngine.Object)(_deco1Rect) != (UnityEngine.Object)(null))
				{
					goto __obf_state_594_4;
				}
				goto IL_00e0;
			__obf_state_594_0:
				if (vector3.y <= 1913848805)
				{
					return;
				}
				goto __obf_state_594_8;
			__obf_state_594_1:
				{
					vector2 = (Item_Dragging_Teamers.GetSlotCorner((RectTransform)(rectTransform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)) - (Item_Dragging_Teamers.GetSlotCorner((RectTransform)(rectTransform2), (((byte)(0))) != 0));
					Rect rect = ((RectTransform)(rectTransform3)).rect;
					vector3 = ((Rect*)((nint)(&rect)))->size;
					if (vector3.x <= 1913848805)
					{
						return;
					}
					goto __obf_state_594_0;
				}
			__obf_state_594_3:
				((GameObject)(((UnityEngine.Component)(_deco2Rect)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0173;
			__obf_state_594_4:
				((GameObject)(((UnityEngine.Component)(_deco1Rect)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00e0;
			__obf_state_594_2:
				if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_594_6;
				}
				return;
			__obf_state_594_8:
				{
					Vector2 vector = new Vector2(ExprUtility.Divide((vector2.x), (vector3.x)), vector2.y / vector3.y);
					((RectTransform)(_deco2Rect)).anchorMin = ((_deco2BaseAnchorMin) + (vector));
					((RectTransform)(_deco2Rect)).anchorMax = ((_deco2BaseAnchorMax) + (vector));
					return;
				}
			IL_0173:
				if (!flag)
				{
					return;
				}
				goto __obf_state_594_5;
			IL_00e0:
				goto __obf_state_594_10;


		}

		private void CacheDeco()
		{
			int num = 8;
			RectTransform rectTransform = default;
			Transform transform = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
				{
					List<Item_Dragging_Teamers_Cell> list = ((Item_Dragging_TeamersBase)(this)).Item_Dragging_Teamers_CellList;
					rectTransform = ((Item_Dragging_Teamers)(this)).GetSlot((Item_Dragging_Teamers_Cell)(list[ExprUtility.Subtract((list.Count), (1))]));
					if (!(UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_019f;
					}
					num = 4;
					break;
				}
				case 4:
					obj2 = ((Transform)(rectTransform)).parent;
					goto IL_019f;
				default:
					if (_decoCached)
					{
						return;
					}
					num = 3;
					break;
				case 2:
					_deco1Rect = Item_Dragging_Teamers.FindDeco((Transform)(transform), (string)("Img_Deco_1"));
					goto IL_00a3;
				case 9:
					_deco2Rect = Item_Dragging_Teamers.FindDeco((Transform)(transform), (string)("Img_Deco_2"));
					goto IL_0039;
				case 6:
					transform = (Transform)obj;
					if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 7:
					if (!(UnityEngine.Object)(_deco2Rect) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 1:
					if ((UnityEngine.Object)(_deco2Rect) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0039;
				case 0:
					if ((UnityEngine.Object)(_deco1Rect) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_00a3;
				case 5:
					{
						_deco2BaseAnchorMin = ((RectTransform)(_deco2Rect)).anchorMin;
						_deco2BaseAnchorMax = ((RectTransform)(_deco2Rect)).anchorMax;
						_decoCached = (byte)(1) != 0;
						return;
					}
					IL_019f:
					obj = obj2;
					num = 6;
					break;
					IL_0039:
					num = 7;
					break;
					IL_00a3:
					num = 1;
					break;
				}
			}
		}

		private static RectTransform FindDeco(Transform node, string name)
		{
			int num2 = default;
			Transform transform = default;
						goto __obf_state_595_default;
			__obf_state_595_default:
				{
					RectTransform rectTransform = Item_Dragging_Teamers.FindDirectChild((Transform)(node), (string)(name));
					if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						return rectTransform;
					}
					goto __obf_state_595_2;
				}
			__obf_state_595_1:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_00d8;
			__obf_state_595_5:
				if (!(((UnityEngine.Object)(transform)).name == "Img_Deco_2"))
				{
					goto __obf_state_595_4;
				}
				goto IL_011b;
			__obf_state_595_6:
				transform = ((Transform)(node)).GetChild((num2));
				if (!((UnityEngine.Object)(transform)).name.StartsWith("Node_Slot", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
				{
					goto __obf_state_595_7;
				}
				goto IL_011b;
			__obf_state_595_4:
				{
					RectTransform rectTransform = Item_Dragging_Teamers.FindDirectChild((Transform)(transform), (string)(name));
					if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						return rectTransform;
					}
					goto IL_011b;
				}
			__obf_state_595_0:
				if (num2 < ((Transform)(node)).childCount)
				{
					goto __obf_state_595_6;
				}
				return null;
			__obf_state_595_7:
				if (!(((UnityEngine.Object)(transform)).name == "Img_Deco_1"))
				{
					goto __obf_state_595_5;
				}
				goto IL_011b;
			__obf_state_595_2:
				{
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d8;
				}
			IL_011b:
				goto __obf_state_595_1;
			IL_00d8:
				goto __obf_state_595_0;


		}

		private unsafe static Vector2 GetSlotCorner(RectTransform slot, bool topLeft)
		{
			int num = 1;
			Vector2 vector = default;
			Rect rect = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return new Vector2(vector.x + ((Rect*)((nint)(&rect)))->xMax, ExprUtility.Add((vector.y), (((Rect*)((nint)(&rect)))->yMin)));
				case 0:
					return new Vector2(vector.x + ((Rect*)((nint)(&rect)))->xMin, vector.y + ((Rect*)((nint)(&rect)))->yMax);
				}
				vector = (Vector2)(((Transform)(slot)).localPosition);
				rect = ((RectTransform)(slot)).rect;
				num = (topLeft ? 0 : 2);
			}
		}

		private static RectTransform FindDirectChild(Transform parent, string name)
		{
			int num = 5;
			int num2 = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = 0;
					goto IL_006f;
				case 1:
					return transform as RectTransform;
				default:
					if (!(UnityEngine.Object)(parent) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return null;
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_006f;
				case 4:
					if (num2 < ((Transform)(parent)).childCount)
					{
						num = 3;
						break;
					}
					return null;
				case 3:
					{
						transform = ((Transform)(parent)).GetChild((num2));
						num = ((((UnityEngine.Object)(transform)).name == name) ? 1 : 2);
						break;
					}
					IL_006f:
					num = 4;
					break;
				}
			}
		}
	}
}
