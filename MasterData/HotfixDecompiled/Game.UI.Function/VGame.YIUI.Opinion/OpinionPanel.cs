namespace VGame.YIUI.Opinion
{
	[PanelEvent]
	public sealed class OpinionPanel : OpinionPanelBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass32_0
		{
			public OpinionPanel <>4__this;

			public int capturedIndex;

			internal void <AddClickEvent>b__0()
			{
				((OpinionPanel)(<>4__this)).OnImageItemClick((capturedIndex));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAndProcessImageAsync>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string path;

			public int replaceIndex;

			public OpinionPanel <>4__this;

			private TaskAwaiter<Texture2D> <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				OpinionPanel opinionPanel = <>4__this;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num == 0) ? 2 : 7);
							TaskAwaiter<Texture2D> taskAwaiter = default;
							Texture2D result = default;
							while (true)
							{
								switch (num2)
								{
								case 5:
									Log.LogWarning((string)(ZString.Format((string)("加载图片失败: {0}"), (string)(path))));
									goto end_IL_0057;
								case 4:
									((OpinionPanel)(opinionPanel)).RefreshImageListUI();
									goto end_IL_0057;
								case 10:
									if ((UnityEngine.Object)(opinionPanel._selectedImages[replaceIndex]) != (UnityEngine.Object)(null))
									{
										num2 = 11;
										break;
									}
									goto IL_02b2;
								case 2:
									taskAwaiter = <>u__1;
									<>u__1 = default;
									num = (<>1__state = -1);
									goto IL_0267;
								case 1:
									num = (<>1__state = 0);
									<>u__1 = taskAwaiter;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
									return;
								case 6:
									opinionPanel._selectedImages.Add(result);
									opinionPanel._selectedImagePaths.Add(path);
									Log.LogInfo((string)(ZString.Format((string)("成功添加图片: {0}，当前共 {1} 张"), (string)(path), (opinionPanel._selectedImages.Count))));
									goto IL_0189;
								default:
									taskAwaiter = NativeGallery.LoadImageAtPathAsync((string)(path), (1024), (((byte)(0))) != 0).GetAwaiter();
									if (!taskAwaiter.IsCompleted)
									{
										num2 = 1;
										break;
									}
									goto IL_0267;
								case 9:
									result = taskAwaiter.GetResult();
									num2 = ((!(UnityEngine.Object)(result) != (UnityEngine.Object)(null)) ? 5 : 3);
									break;
								case 11:
									UnityEngine.Object.Destroy((UnityEngine.Object)(opinionPanel._selectedImages[replaceIndex]));
									goto IL_02b2;
								case 3:
									if (replaceIndex >= ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 8;
										break;
									}
									goto IL_00b7;
								case 8:
									if (replaceIndex < opinionPanel._selectedImages.Count)
									{
										num2 = 10;
										break;
									}
									goto IL_00b7;
								case 0:
									{
										opinionPanel._selectedImages[replaceIndex] = result;
										opinionPanel._selectedImagePaths[replaceIndex] = path;
										Log.LogInfo((string)(ZString.Format((string)("成功替换图片位置 {0}: {1}"), (replaceIndex), (string)(path))));
										int num3 = ExprUtility.Multiply((-1691519837), (0));
										int num4 = ExprUtility.Multiply((-1691519837), (0));
										TraceRt.ViewEnter((377154235));
										UIHelper.ShowTips((string)("已替换图片"), (TipsMode)(num3), (num4));
										TraceRt.ViewExit();
										goto IL_0189;
									}
									IL_0267:
									num2 = 9;
									break;
									IL_00b7:
									num2 = 6;
									break;
									IL_02b2:
									num2 = 0;
									break;
									IL_0189:
									num2 = 4;
									break;
								}
								continue;
								end_IL_0057:
								break;
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
							{
								Exception ex2 = ex;
								Log.LogError((string)(ZString.Format((string)("加载图片异常: {0}, Error: {1}"), (string)(path), (string)(ex2.Message))));
								break;
							}
							}
						}
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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
		private struct <OnClickConfirm>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public OpinionPanel <>4__this;

			public string simpleInput;

			public string detailInput;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				OpinionPanel opinionPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							string text = ZString.Format((string)("{0}|{1}|{2}|null"), (opinionPanel._selectedFeedbackType), (string)(simpleInput), (string)(detailInput));
							((DataAnalysisComponent)(((Entity)(YIUIComponent.ClientScene)).DataAnalysisComp())).SafeSubmitOssLog((1), (string)(text));
							((BasePanel)(opinionPanel)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
							int num5 = 0;
							int num6 = 0;
							TraceRt.ViewEnter((341255323));
							UIHelper.ShowTips((string)("反馈提交中"), (TipsMode)(num5), (num6));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(FeedbackDiagnostics.SaveAndUpload((Scene)(YIUIComponent.ClientScene)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01a6;
						}
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a6;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								int num3 = ExprUtility.Multiply((-1691519837), (0));
								int num4 = ExprUtility.Multiply((-1691519837), (0));
								TraceRt.ViewEnter((201227869));
								UIHelper.ShowTips((string)("反馈提交成功"), (TipsMode)(num3), (num4));
								TraceRt.ViewExit();
								break;
							}
							IL_01a6:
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
		private struct <OnOpen>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public OpinionPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				OpinionPanel opinionPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00df;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00df;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30020), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
								((TMP_Dropdown)(((OpinionPanelBase)(opinionPanel)).u_ComDropdownTMP_Dropdown)).value = (0);
								opinionPanel._selectedFeedbackType = ExprUtility.Xor((-2097817526), (-2097817525));
								((TMP_InputField)(((OpinionPanelBase)(opinionPanel)).u_ComSimpleInputFieldTMP_InputField)).text = (string)(string.Empty);
								((TMP_InputField)(((OpinionPanelBase)(opinionPanel)).u_ComDetailInputFieldTMP_InputField)).text = (string)(string.Empty);
								((OpinionPanel)(opinionPanel)).ClearSelectedImages();
								((OpinionPanel)(opinionPanel)).RefreshImageListUI();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00df:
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

		private readonly List<string> _feedbackOptions = new List<string> { "阻断性bug（闪退、卡死、死循环等）", "游戏性bug（报错信息、预期外的行为等）", "性能问题（发热、卡顿、掉帧等）", "意见反馈（觉得不合理、不满意、或其他建议）" };

		private int _selectedFeedbackType = ExprUtility.Xor((-2097817526), (-2097817525));

		private const int MaxImageCount = 6;

		private List<Texture2D> _selectedImages = new List<Texture2D>();

		private List<string> _selectedImagePaths = new List<string>();

		private Transform _listPanelTransform;

		private GameObject _addItemTemplate;

		private List<GameObject> _instantiatedItems = new List<GameObject>();

		private int _currentClickIndex = -1;

		private const int Play_ui_system_common_popup = 30020;

		protected override void Initialize()
		{
			((OpinionPanel)(this)).InitDropdown();
			((OpinionPanel)(this)).InitImageListTemplate();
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
			((OpinionPanel)(this)).ClearSelectedImages();
			((UnityEvent<int>)(((TMP_Dropdown)(((OpinionPanelBase)(this)).u_ComDropdownTMP_Dropdown)).onValueChanged)).RemoveListener((UnityAction<int>)(new UnityAction<int>(OnDropdownValueChanged)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__15))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void InitDropdown()
		{
			((TMP_Dropdown)(((OpinionPanelBase)(this)).u_ComDropdownTMP_Dropdown)).ClearOptions();
			((TMP_Dropdown)(((OpinionPanelBase)(this)).u_ComDropdownTMP_Dropdown)).AddOptions((List<string>)(_feedbackOptions));
			((TMP_Dropdown)(((OpinionPanelBase)(this)).u_ComDropdownTMP_Dropdown)).value = (0);
			_selectedFeedbackType = 1;
			((UnityEvent<int>)(((TMP_Dropdown)(((OpinionPanelBase)(this)).u_ComDropdownTMP_Dropdown)).onValueChanged)).AddListener((UnityAction<int>)(new UnityAction<int>(OnDropdownValueChanged)));
		}

		private void OnDropdownValueChanged(int index)
		{
			_selectedFeedbackType = index + (1);
		}

		private void InitImageListTemplate()
		{
			int num = 0;
			OpinionPanel opinionPanel3 = default;
			object addItemTemplate = default;
			OpinionPanel opinionPanel2 = default;
			Transform transform = default;
			while (true)
			{
				OpinionPanel opinionPanel;
				object obj;
				switch (num)
				{
				case 1:
					opinionPanel3._addItemTemplate = (GameObject)addItemTemplate;
					num = ((!(UnityEngine.Object)(_addItemTemplate) == (UnityEngine.Object)(null)) ? 3 : 2);
					continue;
				case 2:
					Log.LogError((string)("OpinionPanel: 未找到 Add_Item 模板，请检查 List_panel 下是否有名为 Add_Item 的子节点"));
					return;
				case 5:
					opinionPanel = opinionPanel2;
					obj = ((UnityEngine.Component)(transform)).gameObject;
					goto IL_00d2;
				case 4:
					opinionPanel = opinionPanel2;
					obj = null;
					goto IL_00d2;
				case 3:
					{
						((GameObject)(_addItemTemplate)).SetActive((((byte)(0))) != 0);
						return;
					}
					IL_00d2:
					addItemTemplate = obj;
					opinionPanel3 = opinionPanel;
					num = 1;
					continue;
				}
				_listPanelTransform = ((UnityEngine.Component)(((OpinionPanelBase)(this)).u_ComList_panelButton)).transform;
				Transform transform2 = ((Transform)(_listPanelTransform)).Find((string)("Add_Item"));
				if ((object)transform2 == null)
				{
					transform = transform2;
					opinionPanel2 = this;
					num = 4;
				}
				else
				{
					transform = transform2;
					opinionPanel2 = this;
					num = 5;
				}
			}
		}

		protected override void OnEventClosePanelAction()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
		}

		protected override void OnEventSubmitAction()
		{
			int num = 0;
			string text2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = (string.IsNullOrEmpty(text2) ? 2 : 3);
					break;
				case 1:
				{
					int num4 = ExprUtility.Multiply((-1691519837), (0));
					int num5 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((69354690));
					UIHelper.ShowTips((string)("反馈问题简述不能为空"), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					return;
				}
				default:
					text = ((TMP_InputField)(((OpinionPanelBase)(this)).u_ComSimpleInputFieldTMP_InputField)).text;
					text2 = ((TMP_InputField)(((OpinionPanelBase)(this)).u_ComDetailInputFieldTMP_InputField)).text;
					num = (string.IsNullOrEmpty(text) ? 1 : 4);
					break;
				case 2:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((170910829));
					UIHelper.ShowTips((string)("反馈问题详情不能为空"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 3:
					((OpinionPanel)(this)).DoSubmit((string)(text), (string)(text2));
					return;
				}
			}
		}

		private void DoSubmit(string simpleInput, string detailInput)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.LogInfo((string)(ZString.Format((string)("提交反馈 - 图片{0}路径: {1}"), (ExprUtility.Add((num2), (1))), (string)(_selectedImagePaths[num2]))));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0091;
				case 2:
					num = ((num2 < _selectedImagePaths.Count) ? 1 : 0);
					break;
				default:
					Log.LogInfo((string)(ZString.Format((string)("提交反馈 - 类型: {0} ({1})"), (_selectedFeedbackType), (string)(_feedbackOptions[_selectedFeedbackType - (1)]))));
					Log.LogInfo((string)(ZString.Format((string)("提交反馈 - 问题简述: {0}"), (string)(simpleInput))));
					Log.LogInfo((string)(ZString.Format((string)("提交反馈 - 问题详情: {0}"), (string)(detailInput))));
					Log.LogInfo((string)(ZString.Format((string)("提交反馈 - 图片数量: {0}"), (_selectedImagePaths.Count))));
					num2 = 0;
					goto IL_0091;
				case 0:
					{
						((OpinionPanel)(this)).ShowConfirmMessageBox((string)(simpleInput), (string)(detailInput));
						return;
					}
					IL_0091:
					num = 2;
					break;
				}
			}
		}

		private void ShowConfirmMessageBox(string simpleInput, string detailInput)
		{
			Action<MessageBoxCallbackData> action = (MessageBoxCallbackData data) =>
			{
				int num6 = 1;
				while (true)
				{
					switch (num6)
					{
					default:
						if (data.style != (MessageBoxStyle)(1))
						{
							return;
						}
						break;
					case 0:
						((ETTask)(((OpinionPanel)(this)).OnClickConfirm((string)(simpleInput), (string)(detailInput)))).Coroutine();
						return;
					}
					num6 = 0;
				}
			};
			int num = 3;
			int num2 = 1;
			int num3 = 1;
			int num4 = 0;
			int num5 = 1;
			TraceRt.ViewEnter((291956326));
			UIHelper.ShowMessageBoxWithSubtitle((string)("非常感谢您的反馈！"), (string)("请知悉，提交反馈的同时会上传游戏账号信息，这些信息仅用于帮助项目组更好的定位问题和修复bug，不会用作其他用途"), (Action<MessageBoxCallbackData>)(action), (MessageBoxStyle)(num), (MessageBoxType)(num2), (string)("提示"), (string)("确 认"), (string)("取 消"), (((byte)num3)) != 0, (BtnColor)(num4), (BtnColor)(num5));
			TraceRt.ViewExit();
		}

		[AsyncStateMachine(typeof(<OnClickConfirm>d__23))]
		private unsafe ETTask OnClickConfirm(string simpleInput, string detailInput)
		{
			<OnClickConfirm>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.simpleInput = simpleInput;
			obj.detailInput = detailInput;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventSelectImgAction()
		{
			_currentClickIndex = -1;
			((OpinionPanel)(this)).SelectImagesFromGallery();
		}

		private void OnImageItemClick(int index)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					_currentClickIndex = -1;
					goto IL_001e;
				default:
					num = ((index != -1) ? 0 : 3);
					break;
				case 0:
					_currentClickIndex = index;
					goto IL_001e;
				case 2:
					{
						((OpinionPanel)(this)).SelectImagesFromGallery();
						return;
					}
					IL_001e:
					num = 2;
					break;
				}
			}
		}

		private void SelectImagesFromGallery()
		{
			NativeGallery.GetImageFromGallery((NativeGallery.MediaPickCallback)(new NativeGallery.MediaPickCallback(OnSingleImageSelected)), (string)("选择图片"), (string)("image/*"));
		}

		private void OnSingleImageSelected(string path)
		{
			int num = 2;
			OpinionPanel opinionPanel2 = default;
			object obj2 = default;
			bool flag = default;
			int num4 = default;
			OpinionPanel opinionPanel = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				OpinionPanel opinionPanel3;
				object obj3;
				int num5;
				int num3;
				switch (num)
				{
				case 9:
					opinionPanel3 = opinionPanel2;
					obj3 = obj2;
					num5 = _currentClickIndex;
					goto IL_01a3;
				case 10:
					num = ((_currentClickIndex >= ExprUtility.Multiply((-1691519837), (0))) ? 8 : 5);
					break;
				case 5:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_017b;
				default:
					if (!string.IsNullOrEmpty(path))
					{
						num = 10;
						break;
					}
					return;
				case 7:
					opinionPanel3 = opinionPanel2;
					obj3 = obj2;
					num5 = -1;
					goto IL_01a3;
				case 4:
				{
					string text = ZString.Format((string)("选择的图片数量最多不能超过{0}张"), (6));
					int num6 = 0;
					int num7 = 0;
					TraceRt.ViewEnter((369259224));
					UIHelper.ShowTips((string)(text), (TipsMode)(num6), (num7));
					TraceRt.ViewExit();
					return;
				}
				case 0:
					if (!flag)
					{
						obj2 = path;
						opinionPanel2 = this;
						num = 7;
					}
					else
					{
						obj2 = path;
						opinionPanel2 = this;
						num = 9;
					}
					break;
				case 3:
					flag = (byte)num4 != 0;
					if (!flag)
					{
						num = 1;
						break;
					}
					goto IL_00c5;
				case 1:
					if (_selectedImages.Count >= 6)
					{
						num = 4;
						break;
					}
					goto IL_00c5;
				case 8:
					num3 = ((_currentClickIndex < _selectedImages.Count) ? 1 : 0);
					goto IL_017b;
				case 6:
					{
						((ETTask)(((OpinionPanel)(opinionPanel)).LoadAndProcessImageAsync((string)(obj), (num2)))).Coroutine();
						return;
					}
					IL_017b:
					num4 = num3;
					num = 3;
					break;
					IL_00c5:
					num = 0;
					break;
					IL_01a3:
					num2 = num5;
					obj = obj3;
					opinionPanel = opinionPanel3;
					num = 6;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<LoadAndProcessImageAsync>d__28))]
		private unsafe ETTask LoadAndProcessImageAsync(string path, int replaceIndex)
		{
			<LoadAndProcessImageAsync>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.path = path;
			obj.replaceIndex = replaceIndex;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshImageListUI()
		{
			int num = 5;
			int num2 = default;
			Texture2D texture2D = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num2 < _selectedImages.Count) ? 6 : 1);
					break;
				case 2:
					Log.LogError((string)("OpinionPanel: Add_Item 模板未初始化"));
					return;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_011c;
				case 8:
					((OpinionPanel)(this)).ClearInstantiatedItems();
					num2 = 0;
					goto IL_011c;
				case 6:
					texture2D = _selectedImages[num2];
					if (!(UnityEngine.Object)(texture2D) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0077;
				default:
					num = ((!(UnityEngine.Object)(_addItemTemplate) == (UnityEngine.Object)(null)) ? 8 : 2);
					break;
				case 9:
					((OpinionPanel)(this)).CreateImageItem((num2), (Texture2D)(texture2D));
					goto IL_0077;
				case 1:
					if (_selectedImages.Count < 6)
					{
						num = 3;
						break;
					}
					goto IL_0039;
				case 3:
					((OpinionPanel)(this)).CreateEmptyAddItem();
					goto IL_0039;
				case 0:
					{
						Log.LogInfo((string)(ZString.Format((string)("OpinionPanel: 图片列表更新完成，共 {0} 项（含空项）"), (_instantiatedItems.Count))));
						return;
					}
					IL_0039:
					num = 0;
					break;
					IL_011c:
					num = 4;
					break;
					IL_0077:
					num = 7;
					break;
				}
			}
		}

		private void CreateImageItem(int index, Texture2D texture)
		{
			int num = 6;
			Image image = default;
			RectTransform rectTransform = default;
			Transform transform2 = default;
			Transform transform = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					Sprite sprite = Sprite.Create((Texture2D)(texture), (new Rect(1913848805, 1913848805, ((UnityEngine.Texture)(texture)).width, ((UnityEngine.Texture)(texture)).height)), (new Vector2(1671585825, 1671585825)));
					((Image)(image)).sprite = (Sprite)(sprite);
					((Image)(image)).type = (Image.Type)(0);
					((Image)(image)).preserveAspect = (((byte)(0))) != 0;
					rectTransform = ((UnityEngine.Component)(image)).GetComponent<RectTransform>();
					if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_02c2;
				}
				case 5:
					((RectTransform)(rectTransform)).anchorMin = (Vector2.zero);
					((RectTransform)(rectTransform)).anchorMax = (Vector2.one);
					((RectTransform)(rectTransform)).offsetMin = (Vector2.zero);
					((RectTransform)(rectTransform)).offsetMax = (Vector2.zero);
					goto IL_02c2;
				case 4:
					image = ((UnityEngine.Component)(transform2)).GetComponent<Image>();
					num = ((!(UnityEngine.Object)(image) == (UnityEngine.Object)(null)) ? 2 : 0);
					break;
				case 3:
					Log.LogError((string)(ZString.Format((string)("OpinionPanel: 在 Add_Item_{0} 中未找到 add 子节点"), (index))));
					return;
				case 0:
					Log.LogError((string)("OpinionPanel: add 节点上未找到 Image 组件"));
					return;
				case 8:
					((GameObject)(((UnityEngine.Component)(transform2)).gameObject)).SetActive((((byte)(1))) != 0);
					transform = ((Transform)(((GameObject)(gameObject)).transform)).Find((string)("add"));
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_01fc;
				default:
					gameObject = UnityEngine.Object.Instantiate((GameObject)(_addItemTemplate), (Transform)(_listPanelTransform));
					((UnityEngine.Object)(gameObject)).name = (string)(ZString.Format((string)("Add_Item_{0}"), (index)));
					((GameObject)(gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					transform2 = ((Transform)(((GameObject)(gameObject)).transform)).Find((string)("btn_reference"));
					num = ((UnityEngine.Object)(transform2) == (UnityEngine.Object)(null) ? 3 : 4);
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_01fc;
				case 7:
					{
						((OpinionPanel)(this)).AddClickEvent((GameObject)(gameObject), (index));
						_instantiatedItems.Add(gameObject);
						return;
					}
					IL_02c2:
					num = 8;
					break;
					IL_01fc:
					num = 7;
					break;
				}
			}
		}

		private void CreateEmptyAddItem()
		{
			GameObject gameObject = default;
			Transform transform2 = default;
			Transform transform = default;
						goto __obf_state_469_default;
			__obf_state_469_default:
				gameObject = UnityEngine.Object.Instantiate((GameObject)(_addItemTemplate), (Transform)(_listPanelTransform));
				((UnityEngine.Object)(gameObject)).name = (string)("Add_Item_Empty");
				((GameObject)(gameObject)).SetActive((((byte)(1))) != 0);
				transform2 = ((Transform)(((GameObject)(gameObject)).transform)).Find((string)("btn_reference"));
				if ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(null))
				{
					goto __obf_state_469_4;
				}
				goto IL_0137;
			__obf_state_469_4:
				((GameObject)(((UnityEngine.Component)(transform2)).gameObject)).SetActive((((byte)(0))) != 0);
				goto IL_0137;
			__obf_state_469_2:
				transform = ((Transform)(((GameObject)(gameObject)).transform)).Find((string)("add"));
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_469_0;
				}
				goto IL_00b2;
			__obf_state_469_0:
				((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				goto IL_00b2;
			__obf_state_469_1:
				{
					((OpinionPanel)(this)).AddClickEvent((GameObject)(gameObject), (-1));
					_instantiatedItems.Add(gameObject);
					return;
				}
			IL_0137:
				goto __obf_state_469_2;
			IL_00b2:
				goto __obf_state_469_1;


		}

		private void AddClickEvent(GameObject itemGO, int index)
		{
			<>c__DisplayClass32_0 obj = default;
			Button button = default;
						goto __obf_state_470_default;
			__obf_state_470_default:
				obj = new <>c__DisplayClass32_0();
				obj.<>4__this = this;
				button = ((GameObject)(itemGO)).GetComponent<Button>();
				if ((UnityEngine.Object)(button) == (UnityEngine.Object)(null))
				{
					goto __obf_state_470_1;
				}
				goto IL_001a;
			__obf_state_470_1:
				button = ((GameObject)(itemGO)).AddComponent<Button>();
				goto IL_001a;
			__obf_state_470_0:
				{
					((UnityEventBase)(((Button)(button)).onClick)).RemoveAllListeners();
					obj.capturedIndex = index;
					((UnityEngine.Events.UnityEvent)(((Button)(button)).onClick)).AddListener((UnityAction)(new UnityAction(obj.<AddClickEvent>b__0)));
					return;
				}
			IL_001a:
				goto __obf_state_470_0;


		}

		private void ClearInstantiatedItems()
		{
			switch (0)
			{
			}
			List<GameObject>.Enumerator enumerator = _instantiatedItems.GetEnumerator();
			try
			{
				GameObject current = default;
				while (true)
				{
					IL_007c:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						default:
							current = enumerator.Current;
							if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
							{
								num = 0;
								continue;
							}
							break;
						case 0:
							UnityEngine.Object.Destroy((UnityEngine.Object)(current));
							break;
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_002e;
							}
							num = 2;
							continue;
						}
						goto IL_007c;
						continue;
						end_IL_002e:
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
			_instantiatedItems.Clear();
		}

		private void ClearSelectedImages()
		{
			switch (0)
			{
			}
			((OpinionPanel)(this)).ClearInstantiatedItems();
			List<Texture2D>.Enumerator enumerator = _selectedImages.GetEnumerator();
			try
			{
				Texture2D current = default;
				while (true)
				{
					IL_0082:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 1:
							UnityEngine.Object.Destroy((UnityEngine.Object)(current));
							break;
						default:
							current = enumerator.Current;
							if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
							{
								num = 1;
								continue;
							}
							break;
						case 0:
							if (enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							goto end_IL_0039;
						}
						goto IL_0082;
						continue;
						end_IL_0039:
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
			_selectedImages.Clear();
			_selectedImagePaths.Clear();
		}

		private string GetUserOpenId()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((MSDKLoginRet)(NetworkComponent.AccountInfo)).OpenId;
				}
				if (!string.IsNullOrEmpty(((MSDKLoginRet)(NetworkComponent.AccountInfo)).OpenId))
				{
					num = 1;
					continue;
				}
				return "MobileTestUser";
			}
		}
	}
}
