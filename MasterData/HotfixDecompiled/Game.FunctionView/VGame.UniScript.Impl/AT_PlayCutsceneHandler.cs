namespace VGame.UniScript.Impl
{
	public class AT_PlayCutsceneHandler : ASimpleTaskHandler<AT_PlayCutscene>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public GameObject cutsceneObj;

			internal void <PlayCutsceneAsync>b__0(Cutscene.StopMode stopMode)
			{
				((GameObject)(cutsceneObj)).SetActive((((byte)(0))) != 0);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayCutsceneAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AT_PlayCutscene task;

			private <>c__DisplayClass1_0 <>8__1;

			private string <assetPath>5__2;

			private Cutscene <cutscene>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						1 => 2, 
						2 => 12, 
						0 => 7, 
						_ => 9, 
					};
					ETTask eTTask = default;
					float num6 = default;
					BattleWorldSnapshot battleWorldSnapshot = default;
					ETTask<Cutscene> eTTask2 = default;
					bool flag = default;
					int num3 = default;
					int num4 = default;
					while (true)
					{
						float num5;
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d4;
						case 14:
						{
							float num7 = num6;
							task.RuntimeStartTimeOverride = null;
							BattleCutscenePlayback.Play((Cutscene)(<cutscene>5__3), (string)(<assetPath>5__2), (num7), (Action<Cutscene.StopMode>)((Action<Cutscene.StopMode>)((Cutscene.StopMode stopMode) =>
							{
								((GameObject)(<>8__1.cutsceneObj)).SetActive((((byte)(0))) != 0);
							})));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_024e;
						}
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
						{
							Scene scene = BattleViewActor.Scene;
							TraceRt.ViewEnter((0x7A8DB4CB ^ 1662933795));
							BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
							TraceRt.ViewExit();
							battleWorldSnapshot = battleWorldSnapshot2;
							if (battleWorldSnapshot != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_04d8;
						}
						case 5:
						{
							Cutscene cutscene = ((ETTask<Cutscene>)(eTTask2)).GetResult();
							<cutscene>5__3 = cutscene;
							if ((UnityEngine.Object)(<cutscene>5__3) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 15;
							continue;
						}
						case 3:
							flag = ((((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId == result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num3)).Group) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
							goto IL_04d8;
						case 4:
							eTTask = ((ETTask)(MaterialUtil.CutsceneChangeMaterial((Cutscene)(<cutscene>5__3), (num4), ((flag ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_01d4;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_024e;
						case 15:
							<>8__1.cutsceneObj = ((UnityEngine.Component)(<cutscene>5__3)).gameObject;
							((GameObject)(<>8__1.cutsceneObj)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((Transform)(((GameObject)(<>8__1.cutsceneObj)).transform)).eulerAngles = (Vector3.zero);
							((Transform)(((GameObject)(<>8__1.cutsceneObj)).transform)).position = (Vector3.zero);
							num4 = BattleViewActor.UnitIdOf((IUniAgent)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).agent));
							flag = (byte)(0) != 0;
							if (num4 != 0)
							{
								num2 = 13;
								continue;
							}
							goto IL_04d8;
						default:
							<>8__1 = new <>c__DisplayClass1_0();
							<assetPath>5__2 = task.res;
							eTTask2 = ((ETTask<Cutscene>)(BattleCutscenePlayback.AcquireAsync((Scene)(BattleViewActor.Scene), (string)(<assetPath>5__2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask<Cutscene>)(eTTask2)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_04e9;
						case 11:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
						{
							((ETTask)(eTTask)).GetResult();
							float? runtimeStartTimeOverride = task.RuntimeStartTimeOverride;
							if (!runtimeStartTimeOverride.HasValue)
							{
								num2 = 0;
								continue;
							}
							num5 = runtimeStartTimeOverride.GetValueOrDefault();
							goto IL_0531;
						}
						case 7:
							eTTask2 = (ETTask<Cutscene>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04e9;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Cutscene>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 0:
							num5 = task.startTime;
							goto IL_0531;
						case 10:
							num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((num4));
							if (num3 >= 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_04d8;
						case 16:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_04d8:
							num2 = 4;
							continue;
							IL_0531:
							num6 = num5;
							num2 = 14;
							continue;
							IL_04e9:
							num2 = 5;
							continue;
							IL_01d4:
							num2 = 1;
							continue;
							IL_024e:
							num2 = 16;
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
					<>8__1 = null;
					<assetPath>5__2 = null;
					<cutscene>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				<assetPath>5__2 = null;
				<cutscene>5__3 = null;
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

		protected override void OnExecute(AT_PlayCutscene task)
		{
			((ETTask)(((AT_PlayCutsceneHandler)(this)).PlayCutsceneAsync((AT_PlayCutscene)(task)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<PlayCutsceneAsync>d__1))]
		private unsafe ETTask PlayCutsceneAsync(AT_PlayCutscene task)
		{
			<PlayCutsceneAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.task = task;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(AT_PlayCutsceneHandler.<PlayCutsceneAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
