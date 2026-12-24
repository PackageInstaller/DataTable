namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class ExitPrepare : AAsyncEvent<Evt_ExitPrepare>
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
					int num = 2;
					Scene scene4 = default;
					GameObject gameObject2 = default;
					Scene scene2 = default;
					Cutscene cutscene = default;
					Scene scene7 = default;
					object obj2 = default;
					while (true)
					{
						Scene scene5;
						object obj;
						Scene scene6;
						switch (num)
						{
						case 5:
							scene5 = scene4;
							obj = ((GameObject)(gameObject2)).GetComponent<Cutscene>();
							goto IL_01c3;
						case 0:
							scene5 = scene4;
							obj = null;
							goto IL_01c3;
						case 3:
							scene6 = scene2;
							((Cutscene)(cutscene)).Play();
							goto IL_01e1;
						case 1:
							scene6 = scene7;
							cutscene = (Cutscene)obj2;
							if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
							{
								scene2 = scene6;
								num = 3;
								continue;
							}
							goto IL_01e1;
						default:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
							{
								PanelName = "TeamAdjustmentPanel"
							};
							TraceRt.ViewEnter((145249013));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseUIPanel));
							TraceRt.ViewExit();
							Scene scene3 = ((Scene)(this.scene)).CurrentScene();
							CameraComponent cameraComponent = ((Entity)(scene3)).GetComponent<CameraComponent>();
							int num2 = ExprUtility.Multiply((-1691519837), (0));
							((CameraComponent)(cameraComponent)).SetAnimationCamera(ref *(int*)((UIntPtr)(&num2)), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(1))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(1))) != 0, (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (CinemachineBlendDefinition.Style)(0), (1913848805), (default));
							GameObject gameObject = GameObject.Find((string)("888888_DialogueNode-1(Clone)"));
							if ((object)gameObject == null)
							{
								gameObject2 = gameObject;
								scene4 = scene3;
								num = 0;
							}
							else
							{
								gameObject2 = gameObject;
								scene4 = scene3;
								num = 5;
							}
							continue;
						}
						case 4:
							{
								Scene scene = scene2;
								BattleAPI.PreviewUnbindEnterFrame((Scene)(scene), (Scene)(this.scene));
								PreBattleViewComponent preBattleViewComponent = ((Entity)(scene)).GetComponent<PreBattleViewComponent>();
								((PreBattleViewComponent)(preBattleViewComponent)).SetActive((((byte)(0))) != 0);
								((PreBattleViewComponent)(preBattleViewComponent)).IsShowing = (((byte)(0))) != 0;
								break;
							}
							IL_01c3:
							obj2 = obj;
							scene7 = scene5;
							num = 1;
							continue;
							IL_01e1:
							scene2 = scene6;
							num = 4;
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
		protected unsafe override ETTask Run(Scene scene, Evt_ExitPrepare evt)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ExitPrepare.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
