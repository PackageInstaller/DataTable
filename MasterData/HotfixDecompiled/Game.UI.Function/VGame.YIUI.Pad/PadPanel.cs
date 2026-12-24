namespace VGame.YIUI.Pad
{
	[PanelEvent]
	public sealed class PadPanel : PadPanelBase, IYIUIOpen<EPadPanelViewEnum>, IYIUIOpen, IYIUIOpen<int>, IYIUIOpen<int, Evt_ShowNewsGroup>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PadPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PadPanel padPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0089;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((PadPanel)(padPanel)).PlayCameraAnim((string)(padPanel.component.cameraEndAnim));
							eTTask = ((ETTask)(((Animator)(((PadPanelBase)(padPanel)).u_ComPad_1023Animator)).PlayAndWaitAnimation((((YIUI_PadComponent)(padPanel.component)).endHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0089;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((PadPanel)(padPanel)).ReturnCamera();
								((Selectable)(((PadPanelBase)(padPanel)).u_ComCloseBtnButton)).interactable = (((byte)(0))) != 0;
								((ETTask<bool>)(((BasePanel)(padPanel)).CloseViewAsync((string)(padPanel.curView.ToString()), (((byte)(1))) != 0))).Coroutine();
								break;
							}
							IL_0089:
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
		private struct <OnOpen>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PadPanel <>4__this;

			public int p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PadPanel padPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008f;
						default:
							eTTask = ((ETTask<bool>)(((PadPanel)(padPanel)).OnOpen((EPadPanelViewEnum)(p1)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_008f;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_008f:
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
		private struct <OnOpen>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PadPanel <>4__this;

			public int p1;

			public Evt_ShowNewsGroup p2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PadPanel padPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask<BaseView> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask<BaseView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0103;
						default:
							padPanel.curView = (EPadPanelViewEnum)p1;
							eTTask = ((ETTask<BaseView>)(((BasePanel)(padPanel)).OpenViewAsync<Evt_ShowNewsGroup>((string)(padPanel.curView.ToString()), (p2)))).GetAwaiter();
							if (!((ETTask<BaseView>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0103;
						case 1:
							{
								((ETTask<BaseView>)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0103:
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
		private struct <OnOpen>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PadPanel <>4__this;

			public EPadPanelViewEnum p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PadPanel padPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask<BaseView> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							padPanel.curView = p1;
							eTTask = ((ETTask<BaseView>)(((BasePanel)(padPanel)).OpenViewAsync((string)(p1.ToString())))).GetAwaiter();
							if (!((ETTask<BaseView>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00c8;
						case 1:
							eTTask = (ETTask<BaseView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c8;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask<BaseView>)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00c8:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpenTween>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PadPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PadPanel padPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a0;
						case 3:
							eTTask = ((ETTask)(((Animator)(((PadPanelBase)(padPanel)).u_ComPad_1023Animator)).PlayAndWaitAnimation((((YIUI_PadComponent)(padPanel.component)).startHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01a0;
						default:
							((PadPanel)(padPanel)).ChangeCamera();
							if (!((PadPanel)(padPanel)).PlayCameraAnim((string)(padPanel.component.cameraStartAnim)))
							{
								num2 = 5;
								continue;
							}
							goto IL_0098;
						case 5:
							((PadPanel)(padPanel)).ReturnCamera();
							goto IL_0098;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((Selectable)(((PadPanelBase)(padPanel)).u_ComCloseBtnButton)).interactable = (((byte)(1))) != 0;
								break;
							}
							IL_01a0:
							num2 = 2;
							continue;
							IL_0098:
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

		private CinemachineVirtualCamera vCamera;

		private GameObject cameraRoot;

		private YIUI_PadComponent component;

		private EPadPanelViewEnum curView;

		private ALoader _cameraAnimLoader;

		private long _cameraAnimLoaderLeaseId;

		private ALoader CameraAnimLoader
		{
			get
			{
				int num = 1;
				LoaderComponent loaderComponent = default;
				PadPanel padPanel2 = default;
				ALoader aLoader = default;
				PadPanel padPanel = default;
				long cameraAnimLoaderLeaseId = default;
				while (true)
				{
					PadPanel padPanel3;
					long num2;
					switch (num)
					{
					default:
						loaderComponent = ET.Singleton<LoaderComponent>.Instance;
						if (!((LoaderComponent)(loaderComponent)).IsLeaseActive((ALoader)(_cameraAnimLoader), (_cameraAnimLoaderLeaseId)))
						{
							num = 3;
							break;
						}
						goto IL_0060;
					case 5:
						padPanel3 = padPanel2;
						num2 = aLoader.LeaseId;
						goto IL_00e7;
					case 2:
						padPanel3 = padPanel2;
						num2 = 0;
						goto IL_00e7;
					case 3:
					{
						_cameraAnimLoader = ((LoaderComponent)(loaderComponent)).Get((string)("PadPanel"), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						ALoader cameraAnimLoader = _cameraAnimLoader;
						if (cameraAnimLoader == null)
						{
							aLoader = cameraAnimLoader;
							padPanel2 = this;
							num = 2;
						}
						else
						{
							aLoader = cameraAnimLoader;
							padPanel2 = this;
							num = 5;
						}
						break;
					}
					case 0:
						padPanel._cameraAnimLoaderLeaseId = cameraAnimLoaderLeaseId;
						goto IL_0060;
					case 4:
						{
							return _cameraAnimLoader;
						}
						IL_0060:
						num = 4;
						break;
						IL_00e7:
						cameraAnimLoaderLeaseId = num2;
						padPanel = padPanel3;
						num = 0;
						break;
					}
				}
			}
		}

		protected override void Initialize()
		{
			component = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PadComponent>();
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 2;
			PanelMgr panelMgr = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((PanelMgr)(panelMgr)).SetUICameraPerspective((string)("PadPanel"));
					return;
				}
				PanelMgr panelMgr2 = YIUIFramework.Singleton<PanelMgr>.Inst;
				if (panelMgr2 == null)
				{
					panelMgr = panelMgr2;
					num = 0;
				}
				else
				{
					panelMgr = panelMgr2;
					num = 1;
				}
			}
		}

		protected override void OnDisable()
		{
			int num = 2;
			PanelMgr panelMgr = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((PanelMgr)(panelMgr)).SetUICameraOrthographic((string)("PadPanel"));
					return;
				}
				PanelMgr panelMgr2 = YIUIFramework.Singleton<PanelMgr>.Inst;
				if (panelMgr2 == null)
				{
					panelMgr = panelMgr2;
					num = 1;
				}
				else
				{
					panelMgr = panelMgr2;
					num = 0;
				}
			}
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__9))]
		public unsafe ETTask<bool> OnOpen(EPadPanelViewEnum p1)
		{
			<OnOpen>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__10))]
		public unsafe ETTask<bool> OnOpen(int p1)
		{
			<OnOpen>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__11))]
		public unsafe ETTask<bool> OnOpen(int p1, Evt_ShowNewsGroup p2)
		{
			<OnOpen>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.p2 = p2;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__12))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__13))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool PlayCameraAnim(string animName)
		{
			int num = 4;
			ALoader aLoader = default;
			AnimancerComponent animancerComponent = default;
			AnimationClip animationClip = default;
			while (true)
			{
				switch (num)
				{
				default:
					aLoader = ((PadPanel)(this)).CameraAnimLoader;
					num = ((aLoader != null) ? 2 : 0);
					break;
				case 2:
				{
					Transform transform = ((Transform)(((GameObject)(cameraRoot)).transform)).Find((string)("PadCameraAnim"));
					((UnityEngine.Component)(transform)).GetOrAddComponent<Animator>();
					animancerComponent = ((UnityEngine.Component)(transform)).GetOrAddComponent<AnimancerComponent>();
					animationClip = ((ALoader)(aLoader)).Load<AnimationClip>((string)(animName));
					num = ((UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null) ? 3 : 1);
					break;
				}
				case 0:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					((AnimancerComponent)(animancerComponent)).Play((AnimationClip)(animationClip));
					return (byte)(1) != 0;
				}
			}
		}

		private void ChangeCamera()
		{
			int num = 0;
			Camera camera = default;
			while (true)
			{
				switch (num)
				{
				default:
					camera = ((UICameraMgr)(UICameraMgr.Instance)).GetMainCamera();
					if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
				{
					cameraRoot = new GameObject();
					GameObject gameObject = new GameObject("PadCameraAnim");
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((GameObject)(cameraRoot)).transform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Transform)(((GameObject)(cameraRoot)).transform)).SetParent((Transform)(OwnerRectTransform), (((byte)(0))) != 0);
					((Transform)(((GameObject)(cameraRoot)).transform)).position = (((Transform)(((UnityEngine.Component)(camera)).transform)).position);
					((Transform)(((GameObject)(cameraRoot)).transform)).rotation = (((Transform)(((UnityEngine.Component)(camera)).transform)).rotation);
					vCamera = ((GameObject)(new GameObject())).AddComponent<CinemachineVirtualCamera>();
					((Transform)(((UnityEngine.Component)(vCamera)).transform)).SetParent((Transform)(((GameObject)(gameObject)).transform), (((byte)(0))) != 0);
					vCamera.m_Lens.FieldOfView = ((Camera)(camera)).fieldOfView;
					vCamera.m_Lens.NearClipPlane = ((Camera)(camera)).nearClipPlane;
					vCamera.m_Lens.FarClipPlane = ((Camera)(camera)).farClipPlane;
					((Transform)(((UnityEngine.Component)(vCamera)).transform)).localPosition = (Vector3.zero);
					((Transform)(((UnityEngine.Component)(vCamera)).transform)).localRotation = (Quaternion.identity);
					((CinemachineVirtualCameraBase)(vCamera)).Priority = (101);
					return;
				}
				}
				num = 1;
			}
		}

		private void ReturnCamera()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(cameraRoot));
					cameraRoot = null;
					return;
				}
				if ((UnityEngine.Object)(cameraRoot))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnEventClickCloseAction()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
		}
	}
}
