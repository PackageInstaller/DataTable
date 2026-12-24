namespace VGame.YIUI.CommonFacePopup
{
	[PanelEvent]
	public sealed class CommonFacePopupPanel : CommonFacePopupPanelBase, IYIUIOpen<ActivityPopupData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseFacePopupPanel>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CommonFacePopupPanel <>4__this;

			private bool <shouldNotify>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonFacePopupPanel commonFacePopupPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0076;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							<shouldNotify>5__2 = commonFacePopupPanel._currentFacePopupData != null;
							commonFacePopupPanel._currentFacePopupData = null;
							eTTask = ((ETTask)(((BasePanel)(commonFacePopupPanel)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0076;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (<shouldNotify>5__2)
							{
								num2 = 0;
								continue;
							}
							break;
						case 0:
							{
								((FacePopupComponent)(((Entity)(YIUIComponent.ClientScene)).FacePopupComp())).NotifyPopupClosed();
								break;
							}
							IL_0076:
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
		private struct <OnOpen>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CommonFacePopupPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonFacePopupPanel commonFacePopupPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00eb;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00eb;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((CommonFacePopupPanel)(commonFacePopupPanel)).PlayOpenSound();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00eb:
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
		private struct <OnOpen>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ActivityPopupData facePopupData;

			public CommonFacePopupPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonFacePopupPanel commonFacePopupPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 6 : 5);
					UIAnimationAdapter uIAnimationAdapter2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							((UIAnimationAdapter)(uIAnimationAdapter2)).SampleInitHide();
							goto case 3;
						case 0:
						{
							commonFacePopupPanel._currentFacePopupData = facePopupData;
							((CommonFacePopupPanel)(commonFacePopupPanel)).PlayOpenSound();
							UIAnimationAdapter uIAnimationAdapter = commonFacePopupPanel.uIAnimationAdapter;
							if ((object)uIAnimationAdapter == null)
							{
								uIAnimationAdapter2 = uIAnimationAdapter;
								num2 = 3;
							}
							else
							{
								uIAnimationAdapter2 = uIAnimationAdapter;
								num2 = 4;
							}
							continue;
						}
						case 3:
							num2 = 1;
							continue;
						case 1:
							((CommonFacePopupPanel)(commonFacePopupPanel)).ApplyPrefab((ActivityPopupData)(facePopupData));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0069;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							Log.Error((string)("[CommonFacePopupPanel] ActivityPopupData 为 null"));
							flag = (byte)(0) != 0;
							break;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0069;
						default:
							num2 = ((facePopupData == null) ? 8 : 0);
							continue;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0069:
							num2 = 7;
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

		private const int Play_ui_common_guide_pop = 30017;

		private ActivityPopupData _currentFacePopupData;

		[AsyncStateMachine(typeof(<OnOpen>d__2))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__3))]
		public unsafe ETTask<bool> OnOpen(ActivityPopupData facePopupData)
		{
			<OnOpen>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.facePopupData = facePopupData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PlayOpenSound()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30017), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		private void ApplyPrefab(ActivityPopupData data)
		{
			int num = 0;
			UIAnimationAdapter uIAnimationAdapter3 = default;
			bool flag = default;
			UIAnimationAdapter uIAnimationAdapter2 = default;
			while (true)
			{
				UIAnimationAdapter uIAnimationAdapter4;
				switch (num)
				{
				case 5:
					((UIAnimationAdapter)(uIAnimationAdapter3)).SampleInitHide();
					goto case 1;
				case 2:
					uIAnimationAdapter4 = ((CommonFacePopupPanelBase)(this)).u_ComItem_VtuberChallengeUIAnimationAdapter;
					goto IL_00d1;
				case 3:
					uIAnimationAdapter4 = ((CommonFacePopupPanelBase)(this)).u_ComItem_VtuberBlessUIAnimationAdapter;
					goto IL_00d1;
				default:
					flag = ((ActivityPopupData)(data)).IsChallengePrefab();
					CommonFacePopupPanel.SetItemActive((UIAnimationAdapter)(((CommonFacePopupPanelBase)(this)).u_ComItem_VtuberChallengeUIAnimationAdapter), ((flag ? ((byte)1) : ((byte)0))) != 0);
					CommonFacePopupPanel.SetItemActive((UIAnimationAdapter)(((CommonFacePopupPanelBase)(this)).u_ComItem_VtuberBlessUIAnimationAdapter), ((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					num = ((!flag) ? 3 : 2);
					break;
				case 1:
					num = 6;
					break;
				case 4:
				{
					UIAnimationAdapter uIAnimationAdapter = uIAnimationAdapter2;
					if ((object)uIAnimationAdapter == null)
					{
						uIAnimationAdapter3 = uIAnimationAdapter;
						num = 1;
					}
					else
					{
						uIAnimationAdapter3 = uIAnimationAdapter;
						num = 5;
					}
					break;
				}
				case 6:
					{
						Log.Info((string)(ZString.Format((string)("[FacePopup] 展示预制体 panel={0} id={1} prefab={2} challenge={3}"), (string)("CommonFacePopupPanel"), (((ActivityPopupData)(data)).Id), (string)(data.Prefab), ((flag ? ((byte)1) : ((byte)0))) != 0)));
						return;
					}
					IL_00d1:
					uIAnimationAdapter2 = uIAnimationAdapter4;
					num = 4;
					break;
				}
			}
		}

		private static void SetItemActive(UIAnimationAdapter adapter, bool active)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(adapter) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(adapter)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		public void SimulateClickClose()
		{
			((CommonFacePopupPanelBase)(this)).OnEventCloseAction();
		}

		protected override void OnEventCloseAction()
		{
			((ETTask)(((CommonFacePopupPanel)(this)).CloseFacePopupPanel())).Coroutine();
		}

		protected override void OnEventLmgBtnAction()
		{
			int num = 3;
			int skipId = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((TbSystemJump)(((Tables)(CfgManager.tables)).TbSystemJump)).GetOrDefault((skipId)) != null) ? 5 : 7);
					continue;
				case 5:
					num = ((!PanelOpenHelper.OpenPanel((skipId))) ? 1 : 4);
					continue;
				case 1:
					Log.Warning((string)(ZString.Format((string)("[FacePopup] 跳转失败，jumpId={0}"), (skipId))));
					return;
				case 6:
					Log.Warning((string)(ZString.Format((string)("[FacePopup] SkipID 未配置，无法跳转，拍脸图id={0}"), (((ActivityPopupData)(_currentFacePopupData)).Id))));
					return;
				case 7:
					Log.Warning((string)(ZString.Format((string)("[FacePopup] 跳转配置不存在，拍脸图id={0}，jumpId={1}"), (((ActivityPopupData)(_currentFacePopupData)).Id), (skipId))));
					return;
				case 0:
					skipId = _currentFacePopupData.SkipId;
					Log.Info((string)(ZString.Format((string)("[FacePopup] 点击按钮 id={0} skipId={1}"), (((ActivityPopupData)(_currentFacePopupData)).Id), (skipId))));
					num = ((skipId <= 0) ? 6 : 2);
					continue;
				case 4:
					((ETTask)(((CommonFacePopupPanel)(this)).CloseFacePopupPanel())).Coroutine();
					return;
				}
				if (_currentFacePopupData == null)
				{
					return;
				}
				num = 0;
			}
		}

		public void SimulateClickJump()
		{
			((CommonFacePopupPanelBase)(this)).OnEventLmgBtnAction();
		}

		[AsyncStateMachine(typeof(<CloseFacePopupPanel>d__11))]
		private unsafe ETTask CloseFacePopupPanel()
		{
			<CloseFacePopupPanel>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
