namespace VGame.YIUI.GalgameDialogue
{
	public sealed class Item_GalgameDialogue : Item_GalgameDialogueBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Refresh>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_GalgameDialogue <>4__this;

			public int index;

			public CDialogueChoice data;

			public Action<int, CDialogueChoice> onClick;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_GalgameDialogue item_GalgameDialogue = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 20);
					string text3 = default;
					string[] array = default;
					object obj3 = default;
					StoryComponent storyComponent = default;
					object obj4 = default;
					int num3 = default;
					int num4 = default;
					string text = default;
					object obj2 = default;
					string text2 = default;
					ETTask eTTask = default;
					while (true)
					{
						object obj;
						int num5;
						StringReplacer stringReplacer;
						switch (num2)
						{
						case 13:
							if (data != null)
							{
								num2 = 10;
								continue;
							}
							goto end_IL_0037;
						default:
							item_GalgameDialogue._index = index;
							item_GalgameDialogue._data = data;
							item_GalgameDialogue._onClick = onClick;
							num2 = ((data != null) ? 0 : 22);
							continue;
						case 24:
							text3 = EscapeCharUtil.ToEscape((string)(array[ExprUtility.Xor((-2097817526), (-2097817525))]));
							obj3 = storyComponent?.StoryStringReplacer;
							num2 = 6;
							continue;
						case 7:
							obj = ((CDialogueChoice)(data)).ChoiceContent;
							goto IL_0678;
						case 9:
							text3 = ((StringReplacer)(storyComponent.StoryStringReplacer)).ReplacePlaceholders((string)(text3));
							goto IL_02f5;
						case 8:
							if (obj4 != null)
							{
								num2 = 15;
								continue;
							}
							goto IL_00c6;
						case 4:
							((TMP_Text)(((Item_GalgameDialogueBase)(item_GalgameDialogue)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(text3);
							((GameObject)(((UnityEngine.Component)(((Item_GalgameDialogueBase)(item_GalgameDialogue)).u_ComTxt_ValueTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
							goto IL_0144;
						case 27:
							num3 = num4;
							storyComponent = ((Entity)(((Entity)(YIUIComponent.Instance)).ClientScene())).GetComponent<StoryComponent>();
							if (data != null)
							{
								num2 = 7;
								continue;
							}
							obj = null;
							goto IL_0678;
						case 26:
							text = (string)obj2;
							num2 = (string.IsNullOrEmpty(text) ? 23 : 19);
							continue;
						case 16:
							((GameObject)(((UnityEngine.Component)(((Item_GalgameDialogueBase)(item_GalgameDialogue)).u_ComImg_IconImage)).gameObject)).SetActive((((byte)(1))) != 0);
							if (num3 == 2)
							{
								num2 = 13;
								continue;
							}
							goto end_IL_0037;
						case 14:
							((TMP_Text)(((Item_GalgameDialogueBase)(item_GalgameDialogue)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(text2);
							if ((UnityEngine.Object)(((Item_GalgameDialogueBase)(item_GalgameDialogue)).u_ComTxt_ValueTextMeshProUGUI) != (UnityEngine.Object)(null))
							{
								num2 = 12;
								continue;
							}
							goto IL_0144;
						case 0:
							num5 = ((CDialogueChoice)(data)).ChoiceType;
							goto IL_066a;
						case 18:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 11:
							if ((UnityEngine.Object)(((Item_GalgameDialogueBase)(item_GalgameDialogue)).u_ComItem_GalgameDialogueUIAnimationAdapter) != (UnityEngine.Object)(null))
							{
								num2 = 1;
								continue;
							}
							goto IL_0599;
						case 2:
							eTTask = ((ETTask)(((Image)(((Item_GalgameDialogueBase)(item_GalgameDialogue)).u_ComImg_IconImage)).SetImageSprite((string)(((CDialogueChoice)(data)).ChoiceParam), (((byte)(1))) != 0, (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 17;
								continue;
							}
							goto IL_03b3;
						case 6:
							if (obj3 != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_02f5;
						case 20:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03b3;
						case 10:
							if (!string.IsNullOrEmpty(((CDialogueChoice)(data)).ChoiceParam))
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0037;
						case 1:
							((ETTask)(((UIAnimationAdapter)(((Item_GalgameDialogueBase)(item_GalgameDialogue)).u_ComItem_GalgameDialogueUIAnimationAdapter)).Play((string)("UI_Item_GalgameDialogue_Show"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
							goto IL_0599;
						case 15:
							text2 = ((StringReplacer)(storyComponent.StoryStringReplacer)).ReplacePlaceholders((string)(text2));
							goto IL_00c6;
						case 23:
							((TMP_Text)(((Item_GalgameDialogueBase)(item_GalgameDialogue)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(string.Empty);
							if ((UnityEngine.Object)(((Item_GalgameDialogueBase)(item_GalgameDialogue)).u_ComTxt_ValueTextMeshProUGUI) != (UnityEngine.Object)(null))
							{
								num2 = 21;
								continue;
							}
							goto IL_0144;
						case 21:
							((GameObject)(((UnityEngine.Component)(((Item_GalgameDialogueBase)(item_GalgameDialogue)).u_ComTxt_ValueTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
							goto IL_0144;
						case 25:
							((GameObject)(((UnityEngine.Component)(((Item_GalgameDialogueBase)(item_GalgameDialogue)).u_ComTxt_ValueTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
							goto IL_0144;
						case 17:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 22:
							num5 = 0;
							goto IL_066a;
						case 12:
							num2 = ((array.Length <= (1)) ? 25 : 24);
							continue;
						case 19:
							array = text.Split((char)ExprUtility.Multiply((1524651679), (868063748)), (StringSplitOptions)(0));
							text2 = EscapeCharUtil.ToEscape((string)(array[0]));
							stringReplacer = storyComponent?.StoryStringReplacer;
							break;
						case 3:
							{
								if ((UnityEngine.Object)(((Item_GalgameDialogueBase)(item_GalgameDialogue)).u_ComImg_IconImage) != (UnityEngine.Object)(null))
								{
									num2 = 16;
									continue;
								}
								goto end_IL_0037;
							}
							IL_0678:
							obj2 = obj;
							num2 = 26;
							continue;
							IL_0144:
							num2 = 11;
							continue;
							IL_03b3:
							num2 = 18;
							continue;
							IL_00c6:
							num2 = 14;
							continue;
							IL_0599:
							num2 = 3;
							continue;
							IL_066a:
							num4 = num5;
							num2 = 27;
							continue;
							IL_02f5:
							num2 = 4;
							continue;
						}
						obj4 = stringReplacer;
						num2 = 8;
						continue;
						end_IL_0037:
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

		private const string AnimShow = "UI_Item_GalgameDialogue_Show";

		private const string AnimHide = "UI_Item_GalgameDialogue_Hide";

		private int _index;

		private CDialogueChoice _data;

		private Action<int, CDialogueChoice> _onClick;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_GalgameDialogueBase)(this)).u_ComItem_GalgameDialogueUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClick)));
		}

		private void OnClick()
		{
			int num = 1;
			Action<int, CDialogueChoice> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ETTask)(((UIAnimationAdapter)(((Item_GalgameDialogueBase)(this)).u_ComItem_GalgameDialogueUIAnimationAdapter)).Play((string)("UI_Item_GalgameDialogue_Hide"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					goto IL_00aa;
				case 4:
					return;
				case 3:
				{
					Action<int, CDialogueChoice> onClick = _onClick;
					if (onClick == null)
					{
						action = onClick;
						num = 4;
					}
					else
					{
						action = onClick;
						num = 2;
					}
					break;
				}
				default:
					if ((UnityEngine.Object)(((Item_GalgameDialogueBase)(this)).u_ComItem_GalgameDialogueUIAnimationAdapter) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00aa;
				case 2:
					{
						action(_index, _data);
						return;
					}
					IL_00aa:
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<Refresh>d__7))]
		public unsafe ETTask Refresh(int index, CDialogueChoice data, Action<int, CDialogueChoice> onClick)
		{
			<Refresh>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.index = index;
			obj.data = data;
			obj.onClick = onClick;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
