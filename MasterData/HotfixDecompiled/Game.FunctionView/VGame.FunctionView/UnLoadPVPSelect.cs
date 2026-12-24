namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class UnLoadPVPSelect : AAsyncEvent<PVPSelectUnloadEvent>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			private unsafe void MoveNext()
			{
				try
				{
					int num = 5;
					CameraComponent cameraComponent10 = default;
					Scene scene = default;
					PreBattleViewComponent preBattleViewComponent = default;
					CameraComponent cameraComponent4 = default;
					CameraComponent cameraComponent8 = default;
					CameraComponent cameraComponent3 = default;
					CameraComponent cameraComponent12 = default;
					CameraComponent cameraComponent6 = default;
					CameraComponent cameraComponent2 = default;
					while (true)
					{
						CameraComponent cameraComponent9;
						CameraComponent cameraComponent5;
						switch (num)
						{
						case 4:
							cameraComponent9 = cameraComponent10;
							goto IL_01d5;
						case 8:
							BattleAPI.PreviewUnbindEnterFrame((Scene)(scene), (Scene)(this.scene));
							goto IL_019c;
						case 6:
							num = 9;
							continue;
						case 9:
							((BattleBackupResComponent)(BattleBackupResComponentSystem.Find((Scene)(scene)))).ShowLoadingMask = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							num = ((!((PreBattleViewComponent)(preBattleViewComponent)).IsPVPSelectFullWorldTickActive()) ? 2 : 8);
							continue;
						case 10:
							cameraComponent5 = cameraComponent4;
							goto IL_0203;
						case 2:
							BattleAPI.PreviewUnbindEnterFrameShowcase((Scene)(scene), (Scene)(this.scene));
							goto IL_019c;
						case 3:
							((CameraComponent)(cameraComponent8)).UnlockAnimationCamera((string)("PVPSelect"));
							goto case 6;
						default:
							scene = ((Scene)(this.scene)).CurrentScene();
							preBattleViewComponent = ((Entity)(scene)).GetComponent<PreBattleViewComponent>();
							if (preBattleViewComponent != null)
							{
								num = 12;
								continue;
							}
							break;
						case 11:
							cameraComponent5 = cameraComponent4;
							((CameraComponent)(cameraComponent3)).ClosePrebattleCamera();
							goto IL_0203;
						case 14:
							cameraComponent9 = cameraComponent10;
							((CameraComponent)(cameraComponent12)).StopAnimeCamera();
							goto IL_01d5;
						case 0:
						{
							CameraComponent cameraComponent11 = ((Entity)(scene)).GetComponent<CameraComponent>();
							if (cameraComponent11 == null)
							{
								cameraComponent12 = cameraComponent11;
								cameraComponent10 = cameraComponent11;
								num = 4;
							}
							else
							{
								cameraComponent12 = cameraComponent11;
								cameraComponent10 = cameraComponent11;
								num = 14;
							}
							continue;
						}
						case 1:
						{
							CameraComponent cameraComponent7 = cameraComponent6;
							if (cameraComponent7 == null)
							{
								cameraComponent8 = cameraComponent7;
								num = 6;
							}
							else
							{
								cameraComponent8 = cameraComponent7;
								num = 3;
							}
							continue;
						}
						case 12:
							if (((PreBattleViewComponent)(preBattleViewComponent)).IsLoadedUnit)
							{
								num = 0;
								continue;
							}
							break;
						case 13:
						{
							CameraComponent cameraComponent = cameraComponent2;
							if (cameraComponent == null)
							{
								cameraComponent3 = cameraComponent;
								cameraComponent4 = cameraComponent;
								num = 10;
							}
							else
							{
								cameraComponent3 = cameraComponent;
								cameraComponent4 = cameraComponent;
								num = 11;
							}
							continue;
						}
						case 7:
							{
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								TraceRt.ViewEnter((167325911));
								((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (default));
								TraceRt.ViewExit();
								((PreBattleViewComponent)(preBattleViewComponent)).SetActive((((byte)(0))) != 0);
								((PreBattleViewComponent)(preBattleViewComponent)).ResetPVPSelectState();
								break;
							}
							IL_0203:
							cameraComponent6 = cameraComponent5;
							num = 1;
							continue;
							IL_01d5:
							cameraComponent2 = cameraComponent9;
							num = 13;
							continue;
							IL_019c:
							num = 7;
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

		[AsyncStateMachine(typeof(<Run>d__0))]
		protected unsafe override ETTask Run(Scene scene, PVPSelectUnloadEvent evt)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(UnLoadPVPSelect.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
