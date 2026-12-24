namespace VGame.YIUI.QuestionPopup
{
	[PanelEvent]
	public sealed class QuestionPopupPanel : QuestionPopupPanelBase, IYIUIOpen<ActivityPopupData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseFacePopupPanel>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public QuestionPopupPanel <>4__this;

			private bool <shouldNotify>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				QuestionPopupPanel questionPopupPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((FacePopupComponent)(((Entity)(YIUIComponent.ClientScene)).FacePopupComp())).NotifyPopupClosed();
							break;
						default:
							<shouldNotify>5__2 = questionPopupPanel._currentFacePopupData != null;
							questionPopupPanel._currentFacePopupData = null;
							eTTask = ((ETTask)(((BasePanel)(questionPopupPanel)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0054;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0054;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								if (<shouldNotify>5__2)
								{
									num2 = 2;
									continue;
								}
								break;
							}
							IL_0054:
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
								((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30017), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ActivityPopupData facePopupData;

			public QuestionPopupPanel <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				QuestionPopupPanel questionPopupPanel = <>4__this;
				bool flag;
				try
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 2:
							Log.Error((string)("[QuestionPopupPanel] ActivityPopupData 为 null"));
							flag = (byte)(0) != 0;
							break;
						default:
							num = ((facePopupData != null) ? 0 : 2);
							continue;
						case 0:
							questionPopupPanel._currentFacePopupData = facePopupData;
							((QuestionPopupPanel)(questionPopupPanel)).ApplyImages((ActivityPopupData)(facePopupData));
							flag = (byte)(1) != 0;
							break;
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

		private ActivityPopupData _currentFacePopupData;

		private const int Play_ui_common_guide_pop = 30017;

		private const string LoaderName = "QuestionPopupPanel";

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((QuestionPopupPanelBase)(this)).u_ComBtn_CloseUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnNewTipsCloseClick)));
		}

		protected override void OnDestroy()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((QuestionPopupPanelBase)(this)).u_ComBtn_CloseUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnNewTipsCloseClick)));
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

		[AsyncStateMachine(typeof(<OnOpen>d__6))]
		public unsafe ETTask<bool> OnOpen(ActivityPopupData facePopupData)
		{
			<OnOpen>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.facePopupData = facePopupData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ApplyImages(ActivityPopupData data)
		{
			Image image = default;
						goto __obf_state_303_default;
			__obf_state_303_1:
				image = ((UnityEngine.Component)(((QuestionPopupPanelBase)(this)).u_ComBtn_QuestionUIButton)).GetComponent<Image>();
				if ((UnityEngine.Object)(image) != (UnityEngine.Object)(null))
				{
					goto __obf_state_303_4;
				}
				goto IL_008d;
			__obf_state_303_0:
				if (!string.IsNullOrEmpty(data.BtnImage))
				{
					goto __obf_state_303_1;
				}
				goto IL_008d;
			__obf_state_303_4:
				VGame.YIUI.TextureLoader.SetTextureSync((Image)(image), (string)(data.BtnImage), (string)("QuestionPopupPanel"), (((byte)(0))) != 0);
				goto IL_008d;
			__obf_state_303_default:
				Log.Info((string)(ZString.Format((string)("[FacePopup] 应用图片 id={0} bg={1} btn={2} style={3}"), (((ActivityPopupData)(data)).Id), (string)(((ActivityPopupData)(data)).ImagePath), (string)(data.BtnImage), (data.ActivityStyle))));
				if (!string.IsNullOrEmpty(((ActivityPopupData)(data)).ImagePath))
				{
					goto __obf_state_303_5;
				}
				goto IL_00ea;
			__obf_state_303_5:
				VGame.YIUI.TextureLoader.SetTextureSync((Image)(((QuestionPopupPanelBase)(this)).u_ComImg_QuestionImage), (string)(((ActivityPopupData)(data)).ImagePath), (string)("QuestionPopupPanel"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				goto IL_00ea;
			__obf_state_303_3:
				{
					((QuestionPopupPanelBase)(this)).ApplyStateActivityStyle((QuestionPopupPanelBase.EActivityStyle)(data.ActivityStyle));
					return;
				}
			IL_00ea:
				goto __obf_state_303_0;
			IL_008d:
				goto __obf_state_303_3;


		}

		public void SimulateClickClose()
		{
			((QuestionPopupPanelBase)(this)).OnEventCloseAction();
		}

		private void OnNewTipsCloseClick()
		{
			((QuestionPopupPanelBase)(this)).OnEventCloseAction();
		}

		protected override void OnEventCloseAction()
		{
			((ETTask)(((QuestionPopupPanel)(this)).CloseFacePopupPanel())).Coroutine();
		}

		protected override void OnEventLmgBtnAction()
		{
			int num = 3;
			int skipId = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					Log.Warning((string)(ZString.Format((string)("[FacePopup] SkipID 未配置，无法跳转，拍脸图id={0}"), (((ActivityPopupData)(_currentFacePopupData)).Id))));
					return;
				case 0:
					Log.Warning((string)(ZString.Format((string)("[FacePopup] 跳转失败，jumpId={0}"), (skipId))));
					return;
				case 6:
					num = ((!PanelOpenHelper.OpenPanel((skipId))) ? 0 : 2);
					continue;
				case 5:
					skipId = _currentFacePopupData.SkipId;
					Log.Info((string)(ZString.Format((string)("[FacePopup] 点击按钮 id={0} skipId={1}"), (((ActivityPopupData)(_currentFacePopupData)).Id), (skipId))));
					num = ((skipId <= 0) ? 4 : 1);
					continue;
				case 7:
					Log.Warning((string)(ZString.Format((string)("[FacePopup] 跳转配置不存在，拍脸图id={0}，jumpId={1}"), (((ActivityPopupData)(_currentFacePopupData)).Id), (skipId))));
					return;
				case 1:
					num = ((((TbSystemJump)(((Tables)(CfgManager.tables)).TbSystemJump)).GetOrDefault((skipId)) != null) ? 6 : 7);
					continue;
				case 2:
					((ETTask)(((QuestionPopupPanel)(this)).CloseFacePopupPanel())).Coroutine();
					return;
				}
				if (_currentFacePopupData != null)
				{
					num = 5;
					continue;
				}
				return;
			}
		}

		public void SimulateClickJump()
		{
			((QuestionPopupPanelBase)(this)).OnEventLmgBtnAction();
		}

		[AsyncStateMachine(typeof(<CloseFacePopupPanel>d__13))]
		private unsafe ETTask CloseFacePopupPanel()
		{
			<CloseFacePopupPanel>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
