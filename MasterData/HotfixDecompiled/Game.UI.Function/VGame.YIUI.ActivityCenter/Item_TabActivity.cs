namespace VGame.YIUI.ActivityCenter
{
	public sealed class Item_TabActivity : Item_TabActivityBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlaySelectionAsync>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool selected;

			public Item_TabActivity <>4__this;

			public int version;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_TabActivity item_TabActivity = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 6);
					UIAnimationAdapter uIAnimationAdapter3 = default;
					ETTask eTTask = default;
					UIAnimationAdapter uIAnimationAdapter = default;
					object obj = default;
					while (true)
					{
						UIAnimationAdapter uIAnimationAdapter2;
						string text;
						switch (num2)
						{
						case 10:
							uIAnimationAdapter2 = uIAnimationAdapter3;
							text = "Unselected";
							break;
						case 5:
							((GameObject)(((UnityEngine.Component)(((Item_TabActivityBase)(item_TabActivity)).u_ComSelectedRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							goto IL_0192;
						case 7:
							((GameObject)(((UnityEngine.Component)(((Item_TabActivityBase)(item_TabActivity)).u_ComSelectedRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							goto end_IL_0034;
						case 4:
						{
							UIAnimationAdapter uIAnimationAdapter4 = ((Item_TabActivityBase)(item_TabActivity)).u_ComItem_TabActivityUIAnimationAdapter;
							if (!selected)
							{
								uIAnimationAdapter3 = uIAnimationAdapter4;
								num2 = 10;
							}
							else
							{
								uIAnimationAdapter3 = uIAnimationAdapter4;
								num2 = 9;
							}
							continue;
						}
						case 1:
							((ETTask)(eTTask)).GetResult();
							if (version == item_TabActivity.m_SelectAnimVersion)
							{
								num2 = 3;
								continue;
							}
							goto end_IL_0034;
						case 8:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (selected)
							{
								num2 = 5;
								continue;
							}
							goto IL_0192;
						case 9:
							uIAnimationAdapter2 = uIAnimationAdapter3;
							text = "Selected";
							break;
						case 3:
							if (!selected)
							{
								num2 = 7;
								continue;
							}
							goto end_IL_0034;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c6;
						case 0:
							{
								eTTask = ((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).PlayByCustomAnimEvent((string)(obj)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 8;
									continue;
								}
								goto IL_01c6;
							}
							IL_0192:
							num2 = 4;
							continue;
							IL_01c6:
							num2 = 1;
							continue;
						}
						obj = text;
						uIAnimationAdapter = uIAnimationAdapter2;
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

		private const string AnimSelected = "Selected";

		private const string AnimUnselected = "Unselected";

		private const string SoundSelect = "Play_ui_system_common_entrance_middle";

		private ActivityData m_Data;

		private Action<ActivityData> m_Click;

		private bool m_Selected;

		private int m_SelectAnimVersion;

		public void SetData(ActivityData data, Action<ActivityData> onClick, bool selected)
		{
			int num = 3;
			Item_TabActivity item_TabActivity3 = default;
			Item_TabActivity item_TabActivity = default;
			int num2 = default;
			while (true)
			{
				Item_TabActivity item_TabActivity2;
				int num3;
				switch (num)
				{
				case 0:
					item_TabActivity2 = item_TabActivity3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00be;
				case 1:
					item_TabActivity2 = item_TabActivity3;
					num3 = 0;
					goto IL_00be;
				case 2:
					{
						((Item_TabActivityBase)(item_TabActivity)).ApplyStateRedDotPosition((Item_TabActivityBase.ERedDotPosition)(num2));
						((Item_TabActivity)(this)).ApplyRedDot((ActivityData)(data));
						return;
					}
					IL_00be:
					num2 = num3;
					item_TabActivity = item_TabActivity2;
					num = 2;
					continue;
				}
				m_Data = data;
				m_Click = onClick;
				string text = Item_TabActivity.ResolveTabName((ActivityData)(data));
				((TMP_Text)(((Item_TabActivityBase)(this)).u_ComTxt_TabNameTextMeshProUGUI)).text = (string)(text);
				((TMP_Text)(((Item_TabActivityBase)(this)).u_ComTxt_TabNameTextMeshProUGUI_1)).text = (string)(text);
				((Item_TabActivity)(this)).ApplySelection(((selected ? ((byte)1) : ((byte)0))) != 0);
				if (!selected)
				{
					item_TabActivity3 = this;
					num = 1;
				}
				else
				{
					item_TabActivity3 = this;
					num = 0;
				}
			}
		}

		private void ApplySelection(bool selected)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_Selected == selected)
					{
						return;
					}
					break;
				case 0:
					m_Selected = selected;
					((ETTask)(((Item_TabActivity)(this)).PlaySelectionAsync(((selected ? ((byte)1) : ((byte)0))) != 0, (m_SelectAnimVersion += 1)))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<PlaySelectionAsync>d__9))]
		private unsafe ETTask PlaySelectionAsync(bool selected, int version)
		{
			<PlaySelectionAsync>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.selected = selected;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SnapPose(bool selected)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					m_Selected = selected;
					((UIAnimationAdapter)(((Item_TabActivityBase)(this)).u_ComItem_TabActivityUIAnimationAdapter)).SampleAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (1908845755));
					num = ((!selected) ? 2 : 0);
					break;
				case 0:
					((GameObject)(((UnityEngine.Component)(((Item_TabActivityBase)(this)).u_ComSelectedRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((UIAnimationAdapter)(((Item_TabActivityBase)(this)).u_ComItem_TabActivityUIAnimationAdapter)).SampleCustomAnimEvent((string)("Selected"), (1908845755));
					return;
				case 2:
					((GameObject)(((UnityEngine.Component)(((Item_TabActivityBase)(this)).u_ComSelectedRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		private void ApplyRedDot(ActivityData data)
		{
			int num = 5;
			VGameRedDotBindSingle vGameRedDotBindSingle5 = default;
			VGameRedDotBindSingle vGameRedDotBindSingle3 = default;
			VGameRedDotBindSingle vGameRedDotBindSingle = default;
			int num2 = default;
			while (true)
			{
				VGameRedDotBindSingle vGameRedDotBindSingle4;
				int num3;
				switch (num)
				{
				case 3:
					vGameRedDotBindSingle4 = vGameRedDotBindSingle5;
					num3 = data.RedDotCount;
					goto IL_0082;
				case 2:
					return;
				case 1:
					vGameRedDotBindSingle4 = vGameRedDotBindSingle5;
					num3 = 0;
					goto IL_0082;
				case 0:
				{
					VGameRedDotBindSingle vGameRedDotBindSingle6 = vGameRedDotBindSingle3;
					if (data == null)
					{
						vGameRedDotBindSingle5 = vGameRedDotBindSingle6;
						num = 1;
					}
					else
					{
						vGameRedDotBindSingle5 = vGameRedDotBindSingle6;
						num = 3;
					}
					break;
				}
				default:
				{
					VGameRedDotBindSingle vGameRedDotBindSingle2 = ((Item_TabActivityBase)(this)).u_ComVGameRedDotBindSingleVGameRedDotBindSingle;
					if ((object)vGameRedDotBindSingle2 == null)
					{
						vGameRedDotBindSingle3 = vGameRedDotBindSingle2;
						num = 2;
					}
					else
					{
						vGameRedDotBindSingle3 = vGameRedDotBindSingle2;
						num = 0;
					}
					break;
				}
				case 4:
					{
						((VGameRedDotBindSingle)(vGameRedDotBindSingle)).ApplyCount((num2));
						return;
					}
					IL_0082:
					num2 = num3;
					vGameRedDotBindSingle = vGameRedDotBindSingle4;
					num = 4;
					break;
				}
			}
		}

		private static string ResolveTabName(ActivityData data)
		{
			return ActivityName.Get((ActivityData)(data));
		}

		protected override void OnEventSelectAction()
		{
			int num = 5;
			Action<ActivityData> action = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_Data == null)
					{
						return;
					}
					num = 4;
					break;
				case 2:
					((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(0), (string)("Play_ui_system_common_entrance_middle"), ((ulong)(0)), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
					goto IL_00aa;
				case 4:
					if (!m_Selected)
					{
						num = 2;
						break;
					}
					goto IL_00aa;
				case 3:
					return;
				case 0:
				{
					Action<ActivityData> click = m_Click;
					if (click == null)
					{
						action = click;
						num = 3;
					}
					else
					{
						action = click;
						num = 1;
					}
					break;
				}
				case 1:
					{
						action(m_Data);
						return;
					}
					IL_00aa:
					num = 0;
					break;
				}
			}
		}
	}
}
