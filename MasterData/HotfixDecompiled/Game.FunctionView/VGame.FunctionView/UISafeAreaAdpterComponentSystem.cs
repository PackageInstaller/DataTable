namespace VGame.FunctionView
{
	[FriendOf(typeof(UISafeAreaAdpterComponent))]
	public static class UISafeAreaAdpterComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_UISafeAreaAdpterComponent_AwakeSystem : AwakeSystem<UISafeAreaAdpterComponent>
		{
			protected override void Awake(UISafeAreaAdpterComponent self)
			{
				UISafeAreaAdpterComponentSystem.Awake((UISafeAreaAdpterComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_UISafeAreaAdpterComponent_DestroySystem : DestroySystem<UISafeAreaAdpterComponent>
		{
			protected override void Destroy(UISafeAreaAdpterComponent self)
			{
				UISafeAreaAdpterComponentSystem.Destroy((UISafeAreaAdpterComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RetryRefreshSafeArea>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UISafeAreaAdpterComponent self;

			private int <i>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 4 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((16), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00ab;
						default:
							<i>5__2 = 0;
							goto IL_00db;
						case 5:
							if (((UISafeAreaAdpterComponent)(self)).RefreshSafeArea())
							{
								break;
							}
							num2 = 3;
							continue;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ab;
						case 0:
							num2 = ((<i>5__2 < 60) ? 5 : 2);
							continue;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
						{
							((ETTask)(eTTask)).GetResult();
							int num3 = <i>5__2;
							<i>5__2 = ExprUtility.Add((num3), (1));
							goto IL_00db;
						}
						case 2:
							{
								Log.LogWarning((string)("[UIFit] 安全区重试结束，画布仍未就绪"));
								break;
							}
							IL_00db:
							num2 = 0;
							continue;
							IL_00ab:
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

		private const int RetryIntervalMs = 16;

		private const int MaxRetryCount = 60;

		[EntitySystem]
		private static void Awake(this UISafeAreaAdpterComponent self)
		{
			SettingsComponent settingsComponent = default;
						goto __obf_state_341_default;
			__obf_state_341_0:
				((BindableProperty<int>)(YIUISafeAreaSetting.SafeArea)).Value = ((int)((SettingsData)(((SettingsComponent)(settingsComponent)).SettingsData)).StrangeScreenAdp);
				goto IL_00bb;
			__obf_state_341_default:
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_StrangeScreenChanged>)(new Action<Evt_UI_StrangeScreenChanged>(self.OnEvt_UI_StrangeScreenChanged)), (((byte)(0))) != 0);
				self.CanvasSizeChangedAction = self.OnCanvasFitFinished;
				PanelMgr.OnFitFinished += (System.Action)(self.CanvasSizeChangedAction);
				settingsComponent = ((Entity)(YIUIComponent.ClientScene)).SettingsComp();
				if (settingsComponent != null)
				{
					goto __obf_state_341_2;
				}
				goto IL_00bb;
			__obf_state_341_2:
				if (((SettingsComponent)(settingsComponent)).SettingsData != null)
				{
					goto __obf_state_341_0;
				}
				goto IL_00bb;
			__obf_state_341_3:
				{
					Log.LogInfo((string)(ZString.Format((string)("[UIFit] 适配组件就绪 screen={0}x{1} safeArea={2}"), (UnityEngine.Screen.width), (UnityEngine.Screen.height), (UnityEngine.Screen.safeArea))));
					((ETTask)(UISafeAreaAdpterComponentSystem.RetryRefreshSafeArea((UISafeAreaAdpterComponent)(self)))).Coroutine();
					return;
				}
			IL_00bb:
				goto __obf_state_341_3;


		}

		private static void OnCanvasFitFinished(this UISafeAreaAdpterComponent self)
		{
			((UISafeAreaAdpterComponent)(self)).RefreshSafeArea();
		}

		[AsyncStateMachine(typeof(<RetryRefreshSafeArea>d__4))]
		private unsafe static ETTask RetryRefreshSafeArea(this UISafeAreaAdpterComponent self)
		{
			<RetryRefreshSafeArea>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(UISafeAreaAdpterComponentSystem.<RetryRefreshSafeArea>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		internal unsafe static bool RefreshSafeArea(this UISafeAreaAdpterComponent self)
		{
			int num = 6;
			Rect rect = default;
			Vector2 vector = default;
			Canvas uICanvas = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!(((Rect*)((nint)(&rect)))->height > (float)UnityEngine.Screen.height))
					{
						goto IL_024f;
					}
					goto IL_026e;
				case 10:
					Log.LogWarning((string)(ZString.Format((string)("[UIFit] RefreshSafeArea 跳过：UICanvas 尺寸未就绪 {0}x{1}"), (vector.x), (vector.y))));
					return (byte)(0) != 0;
				case 5:
					rect = new Rect(1913848805, 1913848805, UnityEngine.Screen.width, UnityEngine.Screen.height);
					goto IL_024f;
				case 3:
					Log.LogWarning((string)("[UIFit] RefreshSafeArea 跳过：UICanvas 为空"));
					return (byte)(0) != 0;
				case 11:
					uICanvas = YIUIFramework.Singleton<PanelMgr>.Inst.UICanvas;
					num = ((UnityEngine.Object)(uICanvas) ? 4 : 3);
					break;
				default:
					num = (YIUIFramework.Singleton<PanelMgr>.Exist ? 11 : 1);
					break;
				case 4:
					vector = ((RectTransform)(((UnityEngine.Component)(uICanvas)).GetComponent<RectTransform>())).sizeDelta;
					if (!(vector.x <= 1913848805))
					{
						num = 0;
						break;
					}
					goto IL_00f7;
				case 7:
				{
					TbConstant tbConstant = ((Tables)(CfgManager.tables)).TbConstant;
					YIUISafeAreaSetting.MinAspectRatioNum = ((TbConstant)(tbConstant)).UIMinAspectRatioNum;
					YIUISafeAreaSetting.MinAspectRatioDen = ((TbConstant)(tbConstant)).UIMinAspectRatioDen;
					YIUISafeAreaSetting.MaxAspectRatioNum = ((TbConstant)(tbConstant)).UIMaxAspectRatioNum;
					YIUISafeAreaSetting.MaxAspectRatioDen = ((TbConstant)(tbConstant)).UIMaxAspectRatioDen;
					goto IL_009f;
				}
				case 9:
					rect = UnityEngine.Screen.safeArea;
					if (!(((Rect*)((nint)(&rect)))->width > (float)UnityEngine.Screen.width))
					{
						num = 2;
						break;
					}
					goto IL_026e;
				case 0:
					if (vector.y <= 1913848805)
					{
						goto IL_00f7;
					}
					num = 12;
					break;
				case 1:
					Log.LogWarning((string)("[UIFit] RefreshSafeArea 跳过：PanelMgr 未就绪"));
					return (byte)(0) != 0;
				case 12:
					if (CfgManager.IsLoaded)
					{
						num = 7;
						break;
					}
					goto IL_009f;
				case 8:
					{
						((BindableProperty<Rect>)(YIUISafeAreaSetting.DesignSafeArea)).Value = (ResolutionConvertTool.RealToDesignRect((Canvas)(uICanvas), (rect)));
						((BindableProperty<Vector2>)(YIUISafeAreaSetting.CanvasSize)).Value = (vector);
						Log.LogInfo((string)(ZString.Format((string)("[UIFit] safe area canvas={0} safe={1} screen={2}x{3} min={4}/{5} max={6}/{7}"), (((BindableProperty<Vector2>)(YIUISafeAreaSetting.CanvasSize)).Value), (((BindableProperty<Rect>)(YIUISafeAreaSetting.DesignSafeArea)).Value), (UnityEngine.Screen.width), (UnityEngine.Screen.height), (YIUISafeAreaSetting.MinAspectRatioNum), (YIUISafeAreaSetting.MinAspectRatioDen), (YIUISafeAreaSetting.MaxAspectRatioNum), (YIUISafeAreaSetting.MaxAspectRatioDen))));
						((BindableProperty<int>)(YIUISafeAreaSetting.SafeArea)).DispatchValueChangeEvent();
						return (byte)(1) != 0;
					}
					IL_026e:
					num = 5;
					break;
					IL_024f:
					num = 8;
					break;
					IL_009f:
					num = 9;
					break;
					IL_00f7:
					num = 10;
					break;
				}
			}
		}

		public static void OnEvt_UI_StrangeScreenChanged(this UISafeAreaAdpterComponent uISafeAreaAdpterComponent, Evt_UI_StrangeScreenChanged evt)
		{
			((BindableProperty<int>)(YIUISafeAreaSetting.SafeArea)).Value = ((int)evt.Value);
		}

		[EntitySystem]
		private static void Destroy(this UISafeAreaAdpterComponent self)
		{
			PanelMgr.OnFitFinished -= (System.Action)(self.CanvasSizeChangedAction);
			self.CanvasSizeChangedAction = null;
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegister((Action<Evt_UI_StrangeScreenChanged>)(new Action<Evt_UI_StrangeScreenChanged>(self.OnEvt_UI_StrangeScreenChanged)));
		}
	}
}
