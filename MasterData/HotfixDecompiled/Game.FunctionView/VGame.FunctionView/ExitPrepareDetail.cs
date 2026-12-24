namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class ExitPrepareDetail : AAsyncEvent<Evt_ExitPrepareDetail>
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
					switch (0)
					{
					default:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene clientScene = YIUIComponent.ClientScene;
						Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
						{
							PanelName = "BattlePreparePanel"
						};
						TraceRt.ViewEnter((ExprUtility.Multiply((-717212809), (-494277364))));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseUIPanel));
						TraceRt.ViewExit();
						Scene scene = ((Scene)(this.scene)).CurrentScene();
						CameraComponent cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
						((CameraComponent)(cameraComponent)).ClosePrebattleCamera();
						int num = 0;
						((CameraComponent)(cameraComponent)).SetAnimationCamera(ref *(int*)((UIntPtr)(&num)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)(0), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0, (CinemachineBlendDefinition.Style)(0), (1913848805), (default));
						BattleAPI.PreviewUnbindEnterFrame((Scene)(scene), (Scene)(this.scene));
						PreBattleViewComponent preBattleViewComponent = ((Entity)(scene)).GetComponent<PreBattleViewComponent>();
						((PreBattleViewComponent)(preBattleViewComponent)).SetActive((((byte)(0))) != 0);
						((PreBattleViewComponent)(preBattleViewComponent)).IsShowingDetail = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						break;
					}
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		protected unsafe override ETTask Run(Scene scene, Evt_ExitPrepareDetail evt)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ExitPrepareDetail.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
