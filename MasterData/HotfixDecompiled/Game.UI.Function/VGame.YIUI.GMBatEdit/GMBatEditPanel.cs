namespace VGame.YIUI.GMBatEdit
{
	[PanelEvent]
	public sealed class GMBatEditPanel : GMBatEditPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GMBatEditPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GMBatEditPanel gMBatEditPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 4 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0146;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((ETTask)(eTTask)).GetResult();
							gMBatEditPanel._draft = ((GMBatRecorder)(GMBatRecorder.Instance)).CurrentDraft;
							if (gMBatEditPanel._draft == null)
							{
								num2 = 5;
								continue;
							}
							goto IL_0107;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0146;
						case 5:
							gMBatEditPanel._draft = new GMBatGroupData();
							((GMBatRecorder)(GMBatRecorder.Instance)).StartEdit((GMBatGroupData)(gMBatEditPanel._draft), (((byte)(1))) != 0);
							goto IL_0107;
						case 1:
							{
								((GMBatEditPanel)(gMBatEditPanel)).RefreshFromDraft();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0146:
							num2 = 2;
							continue;
							IL_0107:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private GMBatGroupData _draft;

		private YIUILoopScroll<string, GMBatEditCmdItem> _loopScroll;

		protected override void Initialize()
		{
						goto __obf_state_586_default;
			__obf_state_586_0:
				if ((UnityEngine.Object)(((GMBatEditPanelBase)(this)).u_ComInput_Name) != (UnityEngine.Object)(null))
				{
					goto __obf_state_586_3;
				}
				return;
			__obf_state_586_3:
				((UnityEvent<string>)(((TMP_InputField)(((GMBatEditPanelBase)(this)).u_ComInput_Name)).onEndEdit)).AddListener((UnityAction<string>)(new UnityAction<string>(OnNameEndEdit)));
				return;
			__obf_state_586_default:
				_loopScroll = new YIUILoopScroll<string, GMBatEditCmdItem>(((GMBatEditPanelBase)(this)).u_ComLoopScrollVertical_Cmds, ItemRenderer);
				if ((UnityEngine.Object)(((GMBatEditPanelBase)(this)).u_ComInput_Id) != (UnityEngine.Object)(null))
				{
					goto __obf_state_586_1;
				}
				goto IL_00be;
			__obf_state_586_1:
				{
					((UnityEvent<string>)(((TMP_InputField)(((GMBatEditPanelBase)(this)).u_ComInput_Id)).onEndEdit)).AddListener((UnityAction<string>)(new UnityAction<string>(OnIdEndEdit)));
					goto IL_00be;
				}
			IL_00be:
				goto __obf_state_586_0;


		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
						goto __obf_state_587_default;
			__obf_state_587_4:
				_draft = ((GMBatRecorder)(GMBatRecorder.Instance)).CurrentDraft;
				goto IL_008a;
			__obf_state_587_default:
				if (_loopScroll == null)
				{
					return;
				}
				goto __obf_state_587_1;
			__obf_state_587_3:
				((GMBatEditPanel)(this)).RefreshFromDraft();
				return;
			__obf_state_587_1:
				if (_draft == null)
				{
					goto __obf_state_587_4;
				}
				goto IL_008a;
			__obf_state_587_2:
				{
					if (_draft != null)
					{
						goto __obf_state_587_3;
					}
					return;
				}
			IL_008a:
				goto __obf_state_587_2;


		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
						goto __obf_state_588_default;
			__obf_state_588_2:
				((UnityEvent<string>)(((TMP_InputField)(((GMBatEditPanelBase)(this)).u_ComInput_Id)).onEndEdit)).RemoveListener((UnityAction<string>)(new UnityAction<string>(OnIdEndEdit)));
				goto IL_00aa;
			__obf_state_588_0:
				((UnityEvent<string>)(((TMP_InputField)(((GMBatEditPanelBase)(this)).u_ComInput_Name)).onEndEdit)).RemoveListener((UnityAction<string>)(new UnityAction<string>(OnNameEndEdit)));
				return;
			__obf_state_588_default:
				if ((UnityEngine.Object)(((GMBatEditPanelBase)(this)).u_ComInput_Id) != (UnityEngine.Object)(null))
				{
					goto __obf_state_588_2;
				}
				goto IL_00aa;
			__obf_state_588_3:
				{
					if ((UnityEngine.Object)(((GMBatEditPanelBase)(this)).u_ComInput_Name) != (UnityEngine.Object)(null))
					{
						goto __obf_state_588_0;
					}
					return;
				}
			IL_00aa:
				goto __obf_state_588_3;


		}

		[AsyncStateMachine(typeof(<OnOpen>d__7))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshFromDraft()
		{
			int num = 3;
			TMP_InputField tMP_InputField = default;
			object obj = default;
			while (true)
			{
				TMP_InputField tMP_InputField2;
				string text;
				switch (num)
				{
				case 5:
					if ((UnityEngine.Object)(((GMBatEditPanelBase)(this)).u_ComInput_Name) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00c9;
				case 7:
					tMP_InputField2 = tMP_InputField;
					text = string.Empty;
					goto IL_0148;
				case 2:
					((TMP_InputField)(((GMBatEditPanelBase)(this)).u_ComInput_Id)).SetTextWithoutNotify((string)(_draft.Id.ToString()));
					((Selectable)(((GMBatEditPanelBase)(this)).u_ComInput_Id)).interactable = ((((GMBatRecorder)(GMBatRecorder.Instance)).IsNewDraft ? ((byte)1) : ((byte)0))) != 0;
					goto IL_00b3;
				default:
					if (_draft != null)
					{
						num = 6;
						break;
					}
					return;
				case 6:
					if ((UnityEngine.Object)(((GMBatEditPanelBase)(this)).u_ComInput_Id) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_00b3;
				case 4:
					tMP_InputField2 = ((GMBatEditPanelBase)(this)).u_ComInput_Name;
					text = _draft.Name;
					if (text == null)
					{
						obj = text;
						tMP_InputField = tMP_InputField2;
						num = 7;
						break;
					}
					goto IL_0148;
				case 1:
					((TMP_InputField)(tMP_InputField)).SetTextWithoutNotify((string)(obj));
					goto IL_00c9;
				case 0:
					{
						((YIUILoopScroll<string, GMBatEditCmdItem>)(_loopScroll)).SetDataRefresh((IList<string>)(_draft.Cmds));
						return;
					}
					IL_0148:
					obj = text;
					tMP_InputField = tMP_InputField2;
					num = 1;
					break;
					IL_00c9:
					num = 0;
					break;
					IL_00b3:
					num = 5;
					break;
				}
			}
		}

		private void ReloadListPanel()
		{
			int num = 0;
			GMBatPanel gMBatPanel = default;
			while (true)
			{
				switch (num)
				{
				default:
					gMBatPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel((string)("GMBatPanel")) as GMBatPanel;
					if (gMBatPanel != null)
					{
						break;
					}
					return;
				case 1:
					((GMBatPanel)(gMBatPanel)).ReloadPublic();
					return;
				}
				num = 1;
			}
		}

		private void ItemRenderer(int index, string cmd, GMBatEditCmdItem item, bool selected)
		{
			item.OnDeleteIndex = OnDeleteCmd;
			item.OnTextEdited = OnCmdTextEdited;
			((GMBatEditCmdItem)(item)).UpdateData((index), (string)(cmd));
		}

		private void OnDeleteCmd(int index)
		{
						goto __obf_state_589_default;
			__obf_state_589_0:
				if (index >= 0)
				{
					goto __obf_state_589_4;
				}
				return;
			__obf_state_589_4:
				if (index < _draft.Cmds.Count)
				{
					goto __obf_state_589_3;
				}
				return;
			__obf_state_589_default:
				if (_draft != null)
				{
					goto __obf_state_589_2;
				}
				return;
			__obf_state_589_2:
				if (_draft.Cmds != null)
				{
					goto __obf_state_589_0;
				}
				return;
			__obf_state_589_3:
				_draft.Cmds.RemoveAt(index);
				((YIUILoopScroll<string, GMBatEditCmdItem>)(_loopScroll)).SetDataRefresh((IList<string>)(_draft.Cmds));
				return;


		}

		private void OnCmdTextEdited(int index, string newText)
		{
			int num = 2;
			List<string> list = default;
			int num2 = default;
			object value = default;
			while (true)
			{
				List<string> list2;
				int num3;
				string text;
				switch (num)
				{
				case 5:
					list2 = list;
					num3 = num2;
					text = string.Empty;
					goto IL_00bd;
				case 0:
					if (index >= _draft.Cmds.Count)
					{
						return;
					}
					num = 6;
					break;
				case 3:
					if (_draft.Cmds == null)
					{
						return;
					}
					num = 4;
					break;
				case 6:
					list2 = _draft.Cmds;
					num3 = index;
					text = newText;
					if (text == null)
					{
						value = text;
						num2 = num3;
						list = list2;
						num = 5;
						break;
					}
					goto IL_00bd;
				default:
					if (_draft != null)
					{
						num = 3;
						break;
					}
					return;
				case 4:
					if (index >= 0)
					{
						num = 0;
						break;
					}
					return;
				case 1:
					{
						list[num2] = (string)value;
						return;
					}
					IL_00bd:
					value = text;
					num2 = num3;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		private void OnIdEndEdit(string text)
		{
			int result = default;
						goto __obf_state_590_default;
			__obf_state_590_default:
				if (_draft == null)
				{
					return;
				}
				goto __obf_state_590_4;
			__obf_state_590_0:
				if (result != _draft.Id)
				{
					goto __obf_state_590_2;
				}
				goto IL_0075;
			__obf_state_590_4:
				if (int.TryParse(text, out result))
				{
					goto __obf_state_590_3;
				}
				goto IL_003b;
			__obf_state_590_5:
				{
					int num4 = ExprUtility.Multiply((-1691519837), (0));
					int num5 = 0;
					TraceRt.ViewEnter((0x11DEABF6 ^ 67419227));
					UIHelper.ShowTips((string)("ID 必须为正整数"), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					((TMP_InputField)(((GMBatEditPanelBase)(this)).u_ComInput_Id)).SetTextWithoutNotify((string)(_draft.Id.ToString()));
					return;
				}
			__obf_state_590_3:
				if (result > 0)
				{
					goto __obf_state_590_0;
				}
				goto IL_003b;
			__obf_state_590_2:
				if (GMBatSharedFile.ContainsId((IEnumerable<GMBatGroupData>)(GMBatSharedFile.Load()), (result)))
				{
					goto __obf_state_590_7;
				}
				goto IL_0075;
			__obf_state_590_7:
				{
					string text2 = ZString.Format((string)("ID {0} 已存在"), (result));
					int num2 = 0;
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((419121550));
					UIHelper.ShowTips((string)(text2), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					((TMP_InputField)(((GMBatEditPanelBase)(this)).u_ComInput_Id)).SetTextWithoutNotify((string)(_draft.Id.ToString()));
					return;
				}
			__obf_state_590_6:
				{
					_draft.Id = result;
					return;
				}
			IL_0075:
				goto __obf_state_590_6;
			IL_003b:
				goto __obf_state_590_5;


		}

		private void OnNameEndEdit(string text)
		{
			int num = 1;
			object name = default;
			GMBatGroupData gMBatGroupData = default;
			while (true)
			{
				GMBatGroupData gMBatGroupData2;
				string text2;
				switch (num)
				{
				case 0:
					gMBatGroupData2 = _draft;
					text2 = text;
					if (text2 == null)
					{
						name = text2;
						gMBatGroupData = gMBatGroupData2;
						num = 3;
						break;
					}
					goto IL_0059;
				default:
					if (_draft == null)
					{
						return;
					}
					num = 0;
					break;
				case 3:
					gMBatGroupData2 = gMBatGroupData;
					text2 = string.Empty;
					goto IL_0059;
				case 2:
					{
						gMBatGroupData.Name = (string)name;
						return;
					}
					IL_0059:
					name = text2;
					gMBatGroupData = gMBatGroupData2;
					num = 2;
					break;
				}
			}
		}

		protected override void OnEventButton_AddCmdAction()
		{
			GMBatPanel gMBatPanel = default;
						goto __obf_state_591_default;
			__obf_state_591_0:
				((GMBatPanel)(gMBatPanel)).Collapse();
				goto IL_0086;
			__obf_state_591_2:
				((GMBatRecorder)(GMBatRecorder.Instance)).BeginRecording();
				gMBatPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel((string)("GMBatPanel")) as GMBatPanel;
				if (gMBatPanel != null)
				{
					goto __obf_state_591_0;
				}
				goto IL_0086;
			__obf_state_591_default:
				if (_draft != null)
				{
					goto __obf_state_591_2;
				}
				return;
			__obf_state_591_1:
				{
					((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					return;
				}
			IL_0086:
				goto __obf_state_591_1;


		}

		protected override void OnEventButton_CancelAction()
		{
			((GMBatRecorder)(GMBatRecorder.Instance)).EndEdit();
			((GMBatEditPanel)(this)).ReloadListPanel();
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		protected override void OnEventButton_ConfirmAction()
		{
			int num = 4;
			List<GMBatGroupData> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					list[num2] = _draft;
					goto IL_0031;
				case 0:
					list = GMBatSharedFile.Load();
					num2 = list.FindIndex((GMBatGroupData x) => ((x != null) ? 0 : 1) switch
					{
						1 => (byte)(0) != 0, 
						_ => x.Id == _draft.Id, 
					});
					num = ((num2 < 0) ? 2 : 1);
					break;
				case 2:
					list.Add(_draft);
					goto IL_0031;
				case 3:
					((GMBatRecorder)(GMBatRecorder.Instance)).EndEdit();
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					return;
				default:
					num = ((_draft != null) ? 0 : 3);
					break;
				case 5:
					{
						GMBatSharedFile.Save((List<GMBatGroupData>)(list));
						((GMBatRecorder)(GMBatRecorder.Instance)).EndEdit();
						((GMBatEditPanel)(this)).ReloadListPanel();
						((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
						return;
					}
					IL_0031:
					num = 5;
					break;
				}
			}
		}
	}
}
