namespace VGame.YIUI.ActivityCenter
{
	internal sealed class ActivityTabList
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayTabsAnim>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ActivityTabList <>4__this;

			public UIAnimationAdapter.UIAnimEvent uIAnimEvent;

			public bool useVisibleIndex;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ActivityTabList activityTabList = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((YIUILoopScroll<ActivityData, Item_TabActivity>)(activityTabList.m_Scroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)((int)uIAnimEvent), ((useVisibleIndex ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e3;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e3;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00e3:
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

		private readonly YIUILoopScroll<ActivityData, Item_TabActivity> m_Scroll;

		private readonly RectTransform m_ScrollRoot;

		private readonly Func<ActivityCenterComponent> m_GetComponent;

		private readonly Action<ActivityData> m_OnSelected;

		public ActivityTabList(UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect scrollRect, Func<ActivityCenterComponent> getComponent, Action<ActivityData> onSelected)
		{
			m_ScrollRoot = ((UnityEngine.Component)(scrollRect)).transform as RectTransform;
			m_GetComponent = getComponent;
			m_OnSelected = onSelected;
			m_Scroll = new YIUILoopScroll<ActivityData, Item_TabActivity>(scrollRect, OnRender);
		}

		public void Refresh(int focusIndex = 0)
		{
			ActivityCenterComponent activityCenterComponent = default;
						goto __obf_state_1102_default;
			__obf_state_1102_default:
				activityCenterComponent = m_GetComponent();
				if (activityCenterComponent != null)
				{
					goto __obf_state_1102_1;
				}
				return;
			__obf_state_1102_1:
				LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(m_ScrollRoot));
				((YIUILoopScroll<ActivityData, Item_TabActivity>)(m_Scroll)).SetDataRefresh((IList<ActivityData>)(activityCenterComponent.SortedList));
				if (focusIndex > 0)
				{
					goto __obf_state_1102_0;
				}
				return;
			__obf_state_1102_0:
				((ActivityTabList)(this)).EnsureVisible((focusIndex));
				return;


		}

		[AsyncStateMachine(typeof(<PlayTabsAnim>d__6))]
		public unsafe ETTask PlayTabsAnim(UIAnimationAdapter.UIAnimEvent uIAnimEvent, bool useVisibleIndex = false)
		{
			<PlayTabsAnim>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.uIAnimEvent = uIAnimEvent;
			obj.useVisibleIndex = useVisibleIndex;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void RefreshSelectedState()
		{
			Item_TabActivity item_TabActivity = default;
			List<ActivityData> sortedList = default;
			int num2 = default;
			ActivityCenterComponent activityCenterComponent = default;
						goto __obf_state_1103_default;
			__obf_state_1103_1:
				((Item_TabActivity)(item_TabActivity)).SetData((ActivityData)(sortedList[num2]), (Action<ActivityData>)(m_OnSelected), ((ActivityTabList.IsSelected((ActivityCenterComponent)(activityCenterComponent), (ActivityData)(sortedList[num2])) ? ((byte)1) : ((byte)0))) != 0);
				goto IL_007c;
			__obf_state_1103_3:
				item_TabActivity = ((YIUILoopScroll<ActivityData, Item_TabActivity>)(m_Scroll)).GetItemByIndex((num2), (((byte)(0))) != 0);
				if (item_TabActivity != null)
				{
					goto __obf_state_1103_1;
				}
				goto IL_007c;
			__obf_state_1103_4:
				sortedList = activityCenterComponent.SortedList;
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00d6;
			__obf_state_1103_0:
				num2 += 1;
				goto IL_00d6;
			__obf_state_1103_2:
				if (num2 >= sortedList.Count)
				{
					return;
				}
				goto __obf_state_1103_3;
			__obf_state_1103_default:
				{
					activityCenterComponent = m_GetComponent();
					if (activityCenterComponent != null)
					{
						goto __obf_state_1103_4;
					}
					return;
				}
			IL_007c:
				goto __obf_state_1103_0;
			IL_00d6:
				goto __obf_state_1103_2;


		}

		public void SnapSelection()
		{
			int num = 0;
			Item_TabActivity item_TabActivity = default;
			ActivityCenterComponent activityCenterComponent = default;
			List<ActivityData> sortedList = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Item_TabActivity)(item_TabActivity)).SnapPose(((ActivityTabList.IsSelected((ActivityCenterComponent)(activityCenterComponent), (ActivityData)(sortedList[num2])) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0063;
				default:
					activityCenterComponent = m_GetComponent();
					if (activityCenterComponent == null)
					{
						return;
					}
					num = 5;
					continue;
				case 4:
					if (num2 < sortedList.Count)
					{
						num = 1;
						continue;
					}
					return;
				case 5:
					sortedList = activityCenterComponent.SortedList;
					num2 = 0;
					break;
				case 1:
					item_TabActivity = ((YIUILoopScroll<ActivityData, Item_TabActivity>)(m_Scroll)).GetItemByIndex((num2), (((byte)(0))) != 0);
					if (item_TabActivity != null)
					{
						num = 2;
						continue;
					}
					goto IL_0063;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						break;
					}
					IL_0063:
					num = 3;
					continue;
				}
				num = 4;
			}
		}

		public int IndexOf(int actId)
		{
			int num2 = default;
			List<ActivityData> sortedList = default;
			ActivityCenterComponent activityCenterComponent = default;
						goto __obf_state_1104_default;
			__obf_state_1104_2:
				num2 += 1;
				goto IL_00cd;
			__obf_state_1104_0:
				if (sortedList[num2].ActId != actId)
				{
					goto __obf_state_1104_2;
				}
				return num2;
			__obf_state_1104_5:
				if (actId > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1104_4;
				}
				goto IL_009e;
			__obf_state_1104_default:
				activityCenterComponent = m_GetComponent();
				if (activityCenterComponent != null)
				{
					goto __obf_state_1104_5;
				}
				goto IL_009e;
			__obf_state_1104_4:
				sortedList = activityCenterComponent.SortedList;
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00cd;
			__obf_state_1104_3:
				{
					if (num2 < sortedList.Count)
					{
						goto __obf_state_1104_0;
					}
					return -1;
				}
			IL_00cd:
				goto __obf_state_1104_3;
			IL_009e:
				return -1;


		}

		private unsafe void EnsureVisible(int index)
		{
			int num = 7;
			float num3 = default;
			Rect rect = default;
			float y = default;
			Item_TabActivity item_TabActivity = default;
			RectTransform rectTransform2 = default;
			float y2 = default;
			RectTransform rectTransform = default;
			RectTransform rectTransform3 = default;
			float num4 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 8:
					num3 = ((Rect*)((nint)(&rect)))->yMax - y;
					goto IL_023e;
				default:
				{
					item_TabActivity = ((YIUILoopScroll<ActivityData, Item_TabActivity>)(m_Scroll)).GetItemByIndex((index), (((byte)(0))) != 0);
					RectTransform rectTransform4 = ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((YIUILoopScroll<ActivityData, Item_TabActivity>)(m_Scroll)).GetScrollRect())).content;
					if ((object)rectTransform4 == null)
					{
						rectTransform2 = rectTransform4;
						num = 5;
					}
					else
					{
						rectTransform2 = rectTransform4;
						num = 2;
					}
					break;
				}
				case 10:
					num3 = ((Rect*)((nint)(&rect)))->yMin - y2;
					goto IL_023e;
				case 4:
				{
					rectTransform = ((YIUILoopScroll<ActivityData, Item_TabActivity>)(m_Scroll)).Content;
					Rect rect2 = ((RectTransform)(rectTransform)).rect;
					float num5 = ((Rect*)((nint)(&rect2)))->height;
					rect2 = ((RectTransform)(rectTransform3)).rect;
					num4 = num5 - ((Rect*)((nint)(&rect2)))->height;
					if (num4 <= 1913848805)
					{
						return;
					}
					num = 3;
					break;
				}
				case 11:
					if (y > ((Rect*)((nint)(&rect)))->yMax)
					{
						num = 8;
						break;
					}
					goto IL_023e;
				case 9:
					if (!(UnityEngine.Object)(item_TabActivity.OwnerRectTransform) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 1:
					rectTransform3 = obj2 as RectTransform;
					if (item_TabActivity != null)
					{
						num = 9;
						break;
					}
					return;
				case 3:
				{
					Vector3[] array = new Vector3[ExprUtility.Add((2018297415), (-2018297411))];
					((RectTransform)(item_TabActivity.OwnerRectTransform)).GetWorldCorners((array));
					y2 = ((Transform)(rectTransform3)).InverseTransformPoint((array[0])).y;
					y = ((Transform)(rectTransform3)).InverseTransformPoint((array[2])).y;
					rect = ((RectTransform)(rectTransform3)).rect;
					num3 = 1913848805;
					num = ((!(y2 < ((Rect*)((nint)(&rect)))->yMin)) ? 11 : 10);
					break;
				}
				case 0:
					if ((UnityEngine.Object)(rectTransform3) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 5:
					obj = null;
					goto IL_02b2;
				case 2:
					obj = ((Transform)(rectTransform2)).parent;
					goto IL_02b2;
				case 6:
					if (Mathf.Abs((num3)) < 1671585825)
					{
						return;
					}
					num = 12;
					break;
				case 12:
					{
						float num2 = Mathf.Clamp((((RectTransform)(rectTransform)).anchoredPosition.y + num3), (1913848805), (num4));
						((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((YIUILoopScroll<ActivityData, Item_TabActivity>)(m_Scroll)).GetScrollRect())).verticalNormalizedPosition = (num2 / num4);
						return;
					}
					IL_02b2:
					obj2 = obj;
					num = 1;
					break;
					IL_023e:
					num = 6;
					break;
				}
			}
		}

		private void OnRender(int index, ActivityData data, Item_TabActivity item, bool select)
		{
			((Item_TabActivity)(item)).SetData((ActivityData)(data), (Action<ActivityData>)(m_OnSelected), ((ActivityTabList.IsSelected((ActivityCenterComponent)(m_GetComponent()), (ActivityData)(data)) ? ((byte)1) : ((byte)0))) != 0);
		}

		public void RefreshVisibleRedDots()
		{
			int num = 3;
			int num2 = default;
			ActivityCenterComponent activityCenterComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= activityCenterComponent.SortedList.Count)
					{
						return;
					}
					num = 2;
					continue;
				default:
					activityCenterComponent = m_GetComponent();
					if (activityCenterComponent == null)
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					((ActivityTabList)(this)).RefreshRedDot((activityCenterComponent.SortedList[num2].ActId));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 1:
					num2 = 0;
					break;
				}
				num = 0;
			}
		}

		public void RefreshRedDot(int actId)
		{
			int num = 3;
			Item_TabActivity item_TabActivity = default;
			int num2 = default;
			List<ActivityData> sortedList = default;
			ActivityCenterComponent activityCenterComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					item_TabActivity = ((YIUILoopScroll<ActivityData, Item_TabActivity>)(m_Scroll)).GetItemByIndex((num2), (((byte)(0))) != 0);
					if (item_TabActivity != null)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					num = ((sortedList[num2].ActId == actId) ? 5 : 0);
					continue;
				case 1:
					sortedList = activityCenterComponent.SortedList;
					num2 = 0;
					break;
				case 6:
					if (num2 < sortedList.Count)
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 4:
					((Item_TabActivity)(item_TabActivity)).SetData((ActivityData)(sortedList[num2]), (Action<ActivityData>)(m_OnSelected), ((ActivityTabList.IsSelected((ActivityCenterComponent)(activityCenterComponent), (ActivityData)(sortedList[num2])) ? ((byte)1) : ((byte)0))) != 0);
					return;
				default:
					activityCenterComponent = m_GetComponent();
					if (activityCenterComponent != null)
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 6;
			}
		}

		private static bool IsSelected(ActivityCenterComponent comp, ActivityData data)
		{
			return ((comp == null || data == null) ? 0 : 1) switch
			{
				0 => (byte)(0) != 0, 
				_ => data.ActId == comp.SelectedActId, 
			};
		}
	}
}
