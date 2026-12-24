namespace VGame.YIUI.LoadPrefab
{
	[PanelEvent]
	public sealed class LoadPrefabPanel : LoadPrefabPanelBase, IYIUIOpen<LoadPrefabData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LoadPrefabPanel <>4__this;

			private IPopupPanelContent <content>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoadPrefabPanel loadPrefabPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 10 : 8);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f2;
						case 9:
							if (<content>5__2 != null)
							{
								num2 = 1;
								break;
							}
							goto end_IL_0037;
						case 5:
							<content>5__2 = loadPrefabPanel._uiBase as IPopupPanelContent;
							if (<content>5__2 != null)
							{
								num2 = 7;
								break;
							}
							goto IL_0123;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a5;
						default:
							num2 = ((num != (1)) ? 5 : 0);
							break;
						case 1:
							eTTask = ((ETTask)(((IPopupPanelContent)(<content>5__2)).AfterOnCloseTween())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								break;
							}
							goto IL_00f2;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 7:
							eTTask = ((ETTask)(((IPopupPanelContent)(<content>5__2)).BeforeOnCloseTween())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								break;
							}
							goto IL_01a5;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							((ETTask)(eTTask)).GetResult();
							goto IL_0123;
						case 2:
							{
								num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_0123:
							num2 = 9;
							break;
							IL_00f2:
							num2 = 4;
							break;
							IL_01a5:
							num2 = 6;
							break;
						}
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
					<content>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<content>5__2 = null;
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
							goto IL_0088;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0088;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0088:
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

			public LoadPrefabPanel <>4__this;

			public LoadPrefabData p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoadPrefabPanel loadPrefabPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 6 : 9);
					Action<object> action2 = default;
					LoadPrefabData loadPrefabData3 = default;
					Action<object> action = default;
					LoadPrefabData loadPrefabData = default;
					ETTask eTTask = default;
					LoadPrefabData loadPrefabData2 = default;
					LoadPrefabPanel loadPrefabPanel4 = default;
					LoadPrefabPanel loadPrefabPanel2 = default;
					object obj = default;
					while (true)
					{
						LoadPrefabPanel loadPrefabPanel3;
						object obj2;
						switch (num2)
						{
						case 12:
							action2(loadPrefabPanel._uiBase);
							goto case 4;
						case 15:
						{
							Action<object> setupUIAction = loadPrefabData3.SetupUIAction;
							if (setupUIAction == null)
							{
								action = setupUIAction;
								num2 = 10;
							}
							else
							{
								action = setupUIAction;
								num2 = 1;
							}
							continue;
						}
						case 7:
						{
							Action<object> onOpenAction = loadPrefabData.OnOpenAction;
							if (onOpenAction == null)
							{
								action2 = onOpenAction;
								num2 = 14;
							}
							else
							{
								action2 = onOpenAction;
								num2 = 12;
							}
							continue;
						}
						case 8:
						case 10:
							num2 = 11;
							continue;
						case 1:
							action(loadPrefabPanel._uiBase);
							goto case 8;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_01bf;
						case 16:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
						{
							LoadPrefabData loadPrefabData4 = p1;
							if (loadPrefabData4 == null)
							{
								loadPrefabData2 = loadPrefabData4;
								loadPrefabPanel4 = loadPrefabPanel;
								num2 = 5;
							}
							else
							{
								loadPrefabData2 = loadPrefabData4;
								loadPrefabPanel4 = loadPrefabPanel;
								num2 = 0;
							}
							continue;
						}
						case 13:
						{
							((ETTask)(eTTask)).GetResult();
							loadPrefabPanel._prefabData = p1;
							LoadPrefabData prefabData2 = loadPrefabPanel._prefabData;
							if (prefabData2 == null)
							{
								loadPrefabData3 = prefabData2;
								num2 = 8;
							}
							else
							{
								loadPrefabData3 = prefabData2;
								num2 = 15;
							}
							continue;
						}
						case 5:
							loadPrefabPanel3 = loadPrefabPanel4;
							obj2 = null;
							goto IL_028a;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01bf;
						case 0:
							loadPrefabPanel3 = loadPrefabPanel4;
							obj2 = loadPrefabData2.Position;
							goto IL_028a;
						case 3:
						{
							((LoadPrefabPanel)(loadPrefabPanel2)).ApplyPenetrationBlock((Transform)(LoadPrefabPanel.ResolvePenetrationBlockRoot((RectTransform)(obj))));
							((LoadPrefabPanel)(loadPrefabPanel)).UpdateContentPosition();
							LoadPrefabData prefabData = loadPrefabPanel._prefabData;
							if (prefabData == null)
							{
								loadPrefabData = prefabData;
								num2 = 4;
							}
							else
							{
								loadPrefabData = prefabData;
								num2 = 7;
							}
							continue;
						}
						case 4:
						case 14:
							num2 = 2;
							continue;
						case 2:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_01bf:
							num2 = 13;
							continue;
							IL_028a:
							obj = obj2;
							loadPrefabPanel2 = loadPrefabPanel3;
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
		private struct <OnOpenTween>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LoadPrefabPanel <>4__this;

			private IPopupPanelContent <content>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoadPrefabPanel loadPrefabPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if (<content>5__2 != null)
							{
								num2 = 7;
								continue;
							}
							goto end_IL_0037;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 9 : 2);
							continue;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016b;
						case 8:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							eTTask = ((ETTask)(((IPopupPanelContent)(<content>5__2)).BeforeOnOpenTween())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0255;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 2:
							<content>5__2 = loadPrefabPanel._uiBase as IPopupPanelContent;
							if (<content>5__2 != null)
							{
								num2 = 10;
								continue;
							}
							break;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0255;
						case 7:
							eTTask = ((ETTask)(((IPopupPanelContent)(<content>5__2)).AfterOnOpenTween())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_016b;
						case 0:
							((ETTask)(eTTask)).GetResult();
							break;
						case 6:
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_016b:
							num2 = 3;
							continue;
							IL_0255:
							num2 = 0;
							continue;
						}
						num2 = 4;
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
					<content>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<content>5__2 = null;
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

		private LoadPrefabData _prefabData;

		private UIBase _uiBase;

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			int num = 4;
			object obj4 = default;
			object obj3 = default;
			LoadPrefabData loadPrefabData2 = default;
			LoadPrefabData loadPrefabData = default;
			while (true)
			{
				object obj;
				object obj2;
				switch (num)
				{
				case 0:
					obj = null;
					goto IL_0111;
				case 5:
					if (obj4 != null)
					{
						num = 7;
						continue;
					}
					goto IL_007e;
				case 7:
					lstRes.Add(_prefabData.ContentPrefabPath);
					goto IL_007e;
				case 2:
					if (obj3 != null)
					{
						num = 8;
						continue;
					}
					return;
				case 1:
				{
					LoadPrefabData prefabData = _prefabData;
					if (prefabData == null)
					{
						loadPrefabData2 = prefabData;
						num = 9;
					}
					else
					{
						loadPrefabData2 = prefabData;
						num = 3;
					}
					continue;
				}
				case 9:
					obj2 = null;
					goto IL_0135;
				case 8:
					lstRes.AddRange(_prefabData.DependentItems);
					return;
				case 3:
					obj2 = loadPrefabData2.DependentItems;
					goto IL_0135;
				case 6:
					{
						obj = loadPrefabData.ContentPrefabPath;
						goto IL_0111;
					}
					IL_0135:
					obj3 = obj2;
					num = 2;
					continue;
					IL_0111:
					obj4 = obj;
					num = 5;
					continue;
					IL_007e:
					num = 1;
					continue;
				}
				((LoadPrefabPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
				_prefabData = ((ParamVo)(paramVo)).Get((0), (LoadPrefabData)(null));
				LoadPrefabData prefabData2 = _prefabData;
				if (prefabData2 == null)
				{
					loadPrefabData = prefabData2;
					num = 0;
				}
				else
				{
					loadPrefabData = prefabData2;
					num = 6;
				}
			}
		}

		protected override void Initialize()
		{
			int num = 5;
			object obj2 = default;
			LoadPrefabData loadPrefabData = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					if ((System.Type)obj2 != null)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					_uiBase = YIUIFactory.Instantiate((System.Type)(_prefabData.UIType), (RectTransform)(((LoadPrefabPanelBase)(this)).u_ComAllPopupViewParentRectTransform));
					return;
				case 3:
					if (_prefabData.ContentPrefabPath != null)
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					obj = null;
					break;
				default:
				{
					LoadPrefabData prefabData = _prefabData;
					if (prefabData == null)
					{
						loadPrefabData = prefabData;
						num = 4;
					}
					else
					{
						loadPrefabData = prefabData;
						num = 0;
					}
					continue;
				}
				case 0:
					obj = loadPrefabData.UIType;
					break;
				}
				obj2 = obj;
				num = 1;
			}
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Transform)(((GameObject)(_uiBase.OwnerGameObject)).transform)).parent = (Transform)(null);
					UnityEngine.Object.Destroy((UnityEngine.Object)(_uiBase.OwnerGameObject));
					_uiBase = null;
					return;
				case 0:
					if ((UnityEngine.Object)(_uiBase.OwnerGameObject) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				}
				((ClickEventPenetration)(((LoadPrefabPanelBase)(this)).u_ComBGCloseClickEventPenetration)).ClearBlockRoots();
				if (_uiBase != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__8))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__9))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__10))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__11))]
		public unsafe ETTask<bool> OnOpen(LoadPrefabData p1)
		{
			<OnOpen>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventCloseAction()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
		}

		private void ApplyPenetrationBlock(Transform trigger)
		{
			((ClickEventPenetration)(((LoadPrefabPanelBase)(this)).u_ComBGCloseClickEventPenetration)).SetEventPenetration((((byte)(1))) != 0);
			((ClickEventPenetration)(((LoadPrefabPanelBase)(this)).u_ComBGCloseClickEventPenetration)).SetBlockRoot((Transform)(trigger));
		}

		private static Transform ResolvePenetrationBlockRoot(RectTransform target)
		{
			GameObject gameObject = default;
						goto __obf_state_561_default;
			__obf_state_561_default:
				if ((UnityEngine.Object)(target) == (UnityEngine.Object)(null))
				{
					return null;
				}
				goto __obf_state_561_2;
			__obf_state_561_2:
				gameObject = ExecuteEvents.GetEventHandler<IPointerClickHandler>((GameObject)(((UnityEngine.Component)(target)).gameObject));
				if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
				{
					return target;
				}
				goto __obf_state_561_1;
			__obf_state_561_1:
				return ((GameObject)(gameObject)).transform;


		}

		private unsafe void UpdateContentPosition()
		{
			int num = 0;
			RectTransform rectTransform8 = default;
			Canvas canvas = default;
			RectTransform rectTransform12 = default;
			Camera camera = default;
			object obj2 = default;
			RectTransform rectTransform4 = default;
			RectTransform rectTransform11 = default;
			RectTransform rectTransform5 = default;
			RectTransform rectTransform10 = default;
			float x = default;
			float num5 = default;
			Vector2 vector = default;
			float num4 = default;
			GameObject gameObject = default;
			RectTransform position = default;
			RectTransform rectTransform2 = default;
			float num2 = default;
			Vector2 vector2 = default;
			while (true)
			{
				RectTransform rectTransform7;
				object obj;
				RectTransform rectTransform6;
				RectTransform rectTransform14;
				float num7;
				RectTransform rectTransform13;
				float num6;
				switch (num)
				{
				case 10:
					rectTransform7 = rectTransform8;
					obj = ((Canvas)(canvas)).worldCamera;
					goto IL_01e9;
				case 1:
					rectTransform6 = rectTransform12;
					camera = (Camera)obj2;
					if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
					{
						rectTransform4 = rectTransform6;
						num = 5;
						continue;
					}
					goto IL_0215;
				case 9:
					rectTransform14 = rectTransform11;
					num7 = 1908845755;
					goto IL_026b;
				case 11:
					rectTransform13 = rectTransform5;
					num6 = 1908845755;
					goto IL_023f;
				case 12:
					rectTransform7 = rectTransform8;
					obj = null;
					goto IL_01e9;
				case 8:
					rectTransform14 = rectTransform11;
					num7 = 1913848805;
					goto IL_026b;
				case 4:
					rectTransform13 = rectTransform5;
					num6 = 1913848805;
					goto IL_023f;
				case 3:
				{
					RectTransform rectTransform9 = rectTransform10;
					x = num5;
					if (!(vector.y > num4))
					{
						rectTransform11 = rectTransform9;
						num = 8;
					}
					else
					{
						rectTransform11 = rectTransform9;
						num = 9;
					}
					continue;
				}
				case 5:
					rectTransform6 = rectTransform4;
					gameObject = GameObject.Find((string)("YIUICamera"));
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						rectTransform4 = rectTransform6;
						num = 7;
						continue;
					}
					goto IL_0215;
				case 7:
					rectTransform6 = rectTransform4;
					camera = ((GameObject)(gameObject)).GetComponent<Camera>();
					goto IL_0215;
				case 6:
				{
					RectTransform rectTransform3 = rectTransform4;
					vector = RectTransformUtility.WorldToScreenPoint((Camera)(camera), (((Transform)(position)).position));
					float num3 = (float)Screen.width / -1492999995;
					num4 = (float)Screen.height / -1492999995;
					if (!(vector.x > num3))
					{
						rectTransform5 = rectTransform3;
						num = 4;
					}
					else
					{
						rectTransform5 = rectTransform3;
						num = 11;
					}
					continue;
				}
				case 2:
					{
						RectTransform rectTransform = rectTransform2;
						float y = num2;
						((RectTransform)(rectTransform)).pivot = (new Vector2(x, y));
						RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(((Transform)(rectTransform)).parent as RectTransform), (vector), (Camera)(camera), out vector2);
						((RectTransform)(rectTransform)).anchoredPosition = (vector2);
						return;
					}
					IL_0215:
					rectTransform4 = rectTransform6;
					num = 6;
					continue;
					IL_01e9:
					obj2 = obj;
					rectTransform12 = rectTransform7;
					num = 1;
					continue;
					IL_023f:
					num5 = num6;
					rectTransform10 = rectTransform13;
					num = 3;
					continue;
					IL_026b:
					num2 = num7;
					rectTransform2 = rectTransform14;
					num = 2;
					continue;
				}
				RectTransform rectTransform15 = ((GameObject)(_uiBase.OwnerGameObject)).GetComponent<RectTransform>();
				position = _prefabData.Position;
				((RectTransform)(rectTransform15)).anchorMin = (new Vector2(1671585825, 1671585825));
				((RectTransform)(rectTransform15)).anchorMax = (new Vector2(1671585825, 1671585825));
				canvas = ((UnityEngine.Component)(rectTransform15)).GetComponentInParent<Canvas>();
				if (!(UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
				{
					rectTransform8 = rectTransform15;
					num = 12;
				}
				else
				{
					rectTransform8 = rectTransform15;
					num = 10;
				}
			}
		}
	}
}
