namespace VGame.YIUI.DungeonSummary
{
	public sealed class Item_Summary_Tab : Item_Summary_TabBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickAction>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Summary_Tab <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Summary_Tab item_Summary_Tab = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 0);
					ETTask eTTask = default;
					ETTask eTTask2 = default;
					Func<ETTask> func = default;
					SummaryTabData summaryTabData = default;
					object obj = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 4:
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_00b8;
						case 9:
							obj2 = func();
							break;
						case 1:
							obj2 = null;
							break;
						case 6:
						{
							Func<ETTask> onClick = summaryTabData.OnClick;
							if (onClick == null)
							{
								func = onClick;
								num2 = 2;
							}
							else
							{
								func = onClick;
								num2 = 9;
							}
							continue;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b8;
						default:
						{
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30015), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							SummaryTabData data = item_Summary_Tab._data;
							if (data == null)
							{
								summaryTabData = data;
								num2 = 1;
							}
							else
							{
								summaryTabData = data;
								num2 = 6;
							}
							continue;
						}
						case 8:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0034;
						case 2:
							obj2 = null;
							break;
						case 3:
							eTTask2 = (ETTask)obj;
							if (eTTask2 != null)
							{
								num2 = 4;
								continue;
							}
							goto end_IL_0034;
						case 7:
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_00b8:
							num2 = 8;
							continue;
						}
						obj = obj2;
						num2 = 3;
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

		private SummaryTabData _data;

		protected override void Initialize()
		{
		}

		[AsyncStateMachine(typeof(<OnEventClickAction>d__2))]
		protected unsafe override ETTask OnEventClickAction()
		{
			<OnEventClickAction>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetData(SummaryTabData data)
		{
			int num = 7;
			TextMeshProUGUI textMeshProUGUI6 = default;
			Item_Summary_Tab item_Summary_Tab3 = default;
			int num3 = default;
			Item_Summary_Tab item_Summary_Tab2 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj3 = default;
			TextMeshProUGUI textMeshProUGUI9 = default;
			object obj5 = default;
			bool flag2 = default;
			object obj4 = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			TextMeshProUGUI textMeshProUGUI11 = default;
			object obj6 = default;
			bool flag = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI12;
				string text6;
				Item_Summary_Tab item_Summary_Tab;
				int num2;
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				TextMeshProUGUI textMeshProUGUI5;
				string text2;
				TextMeshProUGUI textMeshProUGUI8;
				string text4;
				TextMeshProUGUI textMeshProUGUI10;
				string text5;
				TextMeshProUGUI textMeshProUGUI7;
				string text3;
				switch (num)
				{
				case 14:
					textMeshProUGUI12 = textMeshProUGUI6;
					text6 = string.Empty;
					goto IL_0613;
				case 32:
					((TMP_Text)(((Item_Summary_TabBase)(this)).u_ComTxt_NameTextMeshProUGUI_Assist_1)).text = (string)(data.AssistName1);
					goto IL_0508;
				case 8:
					((Item_Summary_TabBase)(item_Summary_Tab3)).ApplyStateIsCompelete((Item_Summary_TabBase.EIsCompelete)(num3));
					if ((UnityEngine.Object)(((Item_Summary_TabBase)(this)).u_ComTxt_ScoreTextMeshProUGUI_Record) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00dc;
				case 6:
					item_Summary_Tab = item_Summary_Tab2;
					num2 = 1;
					goto IL_05b9;
				case 4:
					if ((UnityEngine.Object)(((Item_Summary_TabBase)(this)).u_ComTxt_Name_1TextMeshProUGUI_Assist_2) != (UnityEngine.Object)(null))
					{
						num = 20;
						break;
					}
					goto IL_0451;
				case 21:
					((TMP_Text)(textMeshProUGUI3)).text = (string)(obj3);
					return;
				case 5:
					((TMP_Text)(textMeshProUGUI9)).text = (string)(obj5);
					goto IL_00a1;
				case 31:
					((GameObject)(((UnityEngine.Component)(((Item_Summary_TabBase)(this)).u_ComRankRectTransform)).gameObject)).SetActive(((flag2 ? ((byte)1) : ((byte)0))) != 0);
					if ((UnityEngine.Object)(((Item_Summary_TabBase)(this)).u_ComTxt_RankTextMeshProUGUI_Assist_1) != (UnityEngine.Object)(null) & flag2)
					{
						num = 11;
						break;
					}
					goto IL_00a1;
				case 25:
					((TMP_Text)(textMeshProUGUI6)).text = (string)(obj4);
					goto IL_01dc;
				case 26:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = string.Empty;
					goto IL_066d;
				case 9:
					textMeshProUGUI12 = ((Item_Summary_TabBase)(this)).u_ComTxt_NameTextMeshProUGUI_Space;
					text6 = data.SpaceNameText;
					if (text6 == null)
					{
						obj4 = text6;
						textMeshProUGUI6 = textMeshProUGUI12;
						num = 14;
						break;
					}
					goto IL_0613;
				case 24:
					textMeshProUGUI5 = textMeshProUGUI4;
					text2 = string.Empty;
					goto IL_0631;
				case 35:
					((GameObject)(((UnityEngine.Component)(((Item_Summary_TabBase)(this)).u_ComTxt_NameTextMeshProUGUI_Assist_1)).gameObject)).SetActive(((flag2 ? ((byte)1) : ((byte)0))) != 0);
					if (flag2)
					{
						num = 32;
						break;
					}
					goto IL_0508;
				case 13:
					textMeshProUGUI2 = ((Item_Summary_TabBase)(this)).u_ComTxt_RankTextMeshProUGUI_Assist_2;
					text = data.AssistRank2;
					if (text == null)
					{
						obj3 = text;
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 26;
						break;
					}
					goto IL_066d;
				case 12:
					((TMP_Text)(((Item_Summary_TabBase)(this)).u_ComTxt_Name_1TextMeshProUGUI_Assist_2)).text = (string)(data.AssistName2);
					goto IL_0451;
				case 17:
					if ((UnityEngine.Object)(((Item_Summary_TabBase)(this)).u_ComRankRectTransform) != (UnityEngine.Object)(null))
					{
						num = 31;
						break;
					}
					goto IL_00a1;
				case 34:
					if ((UnityEngine.Object)(((Item_Summary_TabBase)(this)).u_ComTxt_NumTextMeshProUGUI_Challenge) != (UnityEngine.Object)(null))
					{
						num = 22;
						break;
					}
					goto IL_037d;
				default:
					_data = data;
					if (data == null)
					{
						return;
					}
					num = 19;
					break;
				case 19:
					((Item_Summary_TabBase)(this)).ApplyStateTabType((Item_Summary_TabBase.ETabType)((int)data.Type));
					if (!data.IsComplete)
					{
						item_Summary_Tab2 = this;
						num = 6;
					}
					else
					{
						item_Summary_Tab2 = this;
						num = 28;
					}
					break;
				case 10:
					((TMP_Text)(textMeshProUGUI11)).text = (string)(obj6);
					goto IL_00dc;
				case 0:
					textMeshProUGUI8 = textMeshProUGUI9;
					text4 = string.Empty;
					goto IL_064f;
				case 18:
					if ((UnityEngine.Object)(((Item_Summary_TabBase)(this)).u_ComTxt_NumTextMeshProUGUI_Space) != (UnityEngine.Object)(null))
					{
						num = 29;
						break;
					}
					goto IL_0596;
				case 27:
					textMeshProUGUI10 = textMeshProUGUI11;
					text5 = string.Empty;
					goto IL_05d7;
				case 3:
					flag2 = (string.IsNullOrEmpty(data.AssistName1) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					flag = (string.IsNullOrEmpty(data.AssistName2) ? 1 : 0) == 0;
					if ((UnityEngine.Object)(((Item_Summary_TabBase)(this)).u_ComTxt_NameTextMeshProUGUI_Assist_1) != (UnityEngine.Object)(null))
					{
						num = 35;
						break;
					}
					goto IL_0508;
				case 15:
					textMeshProUGUI7 = textMeshProUGUI;
					text3 = string.Empty;
					goto IL_05f5;
				case 33:
					if ((UnityEngine.Object)(((Item_Summary_TabBase)(this)).u_ComRank_1RectTransform) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 20:
					((GameObject)(((UnityEngine.Component)(((Item_Summary_TabBase)(this)).u_ComTxt_Name_1TextMeshProUGUI_Assist_2)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 12;
						break;
					}
					goto IL_0451;
				case 1:
					textMeshProUGUI10 = ((Item_Summary_TabBase)(this)).u_ComTxt_ScoreTextMeshProUGUI_Record;
					text5 = data.RecordScoreText;
					if (text5 == null)
					{
						obj6 = text5;
						textMeshProUGUI11 = textMeshProUGUI10;
						num = 27;
						break;
					}
					goto IL_05d7;
				case 11:
					textMeshProUGUI8 = ((Item_Summary_TabBase)(this)).u_ComTxt_RankTextMeshProUGUI_Assist_1;
					text4 = data.AssistRank1;
					if (text4 == null)
					{
						obj5 = text4;
						textMeshProUGUI9 = textMeshProUGUI8;
						num = 0;
						break;
					}
					goto IL_064f;
				case 29:
					textMeshProUGUI7 = ((Item_Summary_TabBase)(this)).u_ComTxt_NumTextMeshProUGUI_Space;
					text3 = data.SpaceNumText;
					if (text3 == null)
					{
						obj = text3;
						textMeshProUGUI = textMeshProUGUI7;
						num = 15;
						break;
					}
					goto IL_05f5;
				case 2:
					((GameObject)(((UnityEngine.Component)(((Item_Summary_TabBase)(this)).u_ComRank_1RectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if ((UnityEngine.Object)(((Item_Summary_TabBase)(this)).u_ComTxt_RankTextMeshProUGUI_Assist_2) != (UnityEngine.Object)(null) & flag)
					{
						num = 13;
						break;
					}
					return;
				case 22:
					textMeshProUGUI5 = ((Item_Summary_TabBase)(this)).u_ComTxt_NumTextMeshProUGUI_Challenge;
					text2 = data.ChallengeLevelText;
					if (text2 == null)
					{
						obj2 = text2;
						textMeshProUGUI4 = textMeshProUGUI5;
						num = 24;
						break;
					}
					goto IL_0631;
				case 30:
					((TMP_Text)(textMeshProUGUI4)).text = (string)(obj2);
					goto IL_037d;
				case 23:
					if ((UnityEngine.Object)(((Item_Summary_TabBase)(this)).u_ComTxt_NameTextMeshProUGUI_Space) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_01dc;
				case 16:
					((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
					goto IL_0596;
				case 28:
					{
						item_Summary_Tab = item_Summary_Tab2;
						num2 = 0;
						goto IL_05b9;
					}
					IL_066d:
					obj3 = text;
					textMeshProUGUI3 = textMeshProUGUI2;
					num = 21;
					break;
					IL_01dc:
					num = 34;
					break;
					IL_0508:
					num = 17;
					break;
					IL_00a1:
					num = 4;
					break;
					IL_05f5:
					obj = text3;
					textMeshProUGUI = textMeshProUGUI7;
					num = 16;
					break;
					IL_05d7:
					obj6 = text5;
					textMeshProUGUI11 = textMeshProUGUI10;
					num = 10;
					break;
					IL_0596:
					num = 23;
					break;
					IL_064f:
					obj5 = text4;
					textMeshProUGUI9 = textMeshProUGUI8;
					num = 5;
					break;
					IL_0451:
					num = 33;
					break;
					IL_05b9:
					num3 = num2;
					item_Summary_Tab3 = item_Summary_Tab;
					num = 8;
					break;
					IL_037d:
					num = 3;
					break;
					IL_0613:
					obj4 = text6;
					textMeshProUGUI6 = textMeshProUGUI12;
					num = 25;
					break;
					IL_00dc:
					num = 18;
					break;
					IL_0631:
					obj2 = text2;
					textMeshProUGUI4 = textMeshProUGUI5;
					num = 30;
					break;
				}
			}
		}
	}
}
