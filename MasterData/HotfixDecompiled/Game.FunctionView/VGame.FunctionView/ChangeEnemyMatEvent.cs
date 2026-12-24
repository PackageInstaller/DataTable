namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class ChangeEnemyMatEvent : EventWithRes<Evt_ChangeEnemyMat>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_ChangeEnemyMat args;

			private GameObject <go>5__2;

			private bool <to2P>5__3;

			private CharacterActorGroup <group>5__4;

			private int <timeOut>5__5;

			private int <time>5__6;

			private int <interval>5__7;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 21);
					ETTask eTTask = default;
					UnitView unitView = default;
					CharacterMaterialComponent characterMaterialComponent = default;
					CharMateialTransfer charMateialTransfer2 = default;
					CharMateialTransfer charMateialTransfer = default;
					while (true)
					{
						switch (num2)
						{
						case 28:
							<group>5__4 = null;
							goto IL_038a;
						case 13:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 27:
							if ((UnityEngine.Object)(<go>5__2) != (UnityEngine.Object)(null))
							{
								num2 = 7;
								continue;
							}
							goto IL_05da;
						case 26:
							unitView = UnitViewRegistry.ViewOf((args.UnitId));
							if (unitView == null)
							{
								num2 = 17;
								continue;
							}
							goto IL_05b7;
						case 19:
							((CharacterMaterialComponent)(characterMaterialComponent)).SetCharMaterial(((<to2P>5__3 ? ((byte)1) : ((byte)0))) != 0);
							goto IL_038a;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_037e;
						case 12:
							((CharMateialTransfer)(charMateialTransfer2)).ChangeCharMaterial(((<to2P>5__3 ? ((byte)1) : ((byte)0))) != 0);
							goto IL_0187;
						case 8:
							((CharMateialTransfer)(charMateialTransfer)).ChangeCharMaterial(((<to2P>5__3 ? ((byte)1) : ((byte)0))) != 0);
							goto IL_05da;
						case 11:
							if ((UnityEngine.Object)(((CutsceneGroup)(<group>5__4)).actor) == (UnityEngine.Object)(null))
							{
								num2 = 23;
								continue;
							}
							goto IL_04b0;
						case 22:
							((ETTask)(eTTask)).GetResult();
							<time>5__6 += <interval>5__7;
							goto IL_02b1;
						case 0:
							characterMaterialComponent = ((Entity)(unitView)).GetComponent<CharacterMaterialComponent>();
							if (characterMaterialComponent != null)
							{
								num2 = 19;
								continue;
							}
							goto IL_038a;
						case 15:
							if ((UnityEngine.Object)(<go>5__2) != (UnityEngine.Object)(null))
							{
								num2 = 18;
								continue;
							}
							goto IL_0187;
						case 29:
							if ((UnityEngine.Object)(((CutsceneGroup)(<group>5__4)).actor) != (UnityEngine.Object)(null))
							{
								num2 = 25;
								continue;
							}
							goto IL_057f;
						case 3:
							((UnitView)(unitView)).ChangeColor = ((args.IsEnemy ? ((byte)1) : ((byte)0))) != 0;
							goto IL_04bc;
						case 23:
							if (<time>5__6 < <timeOut>5__5)
							{
								num2 = 6;
								continue;
							}
							goto IL_04b0;
						case 20:
							<group>5__4 = args.CutsceneGroup as CharacterActorGroup;
							if (!(UnityEngine.Object)(((CutsceneGroup)(<group>5__4)).actor) == (UnityEngine.Object)(null))
							{
								goto IL_04b0;
							}
							if (unitView != null)
							{
								num2 = 14;
								continue;
							}
							goto IL_05ab;
						case 5:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_037e;
						case 24:
							<timeOut>5__5 = 10000;
							<time>5__6 = ExprUtility.Multiply((-1691519837), (0));
							<interval>5__7 = 10;
							goto IL_02b1;
						case 18:
							charMateialTransfer2 = CharMateialTransfer.GetMatTransferComponent((GameObject)(<go>5__2));
							if ((UnityEngine.Object)(charMateialTransfer2) != (UnityEngine.Object)(null))
							{
								num2 = 12;
								continue;
							}
							goto IL_0187;
						case 16:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((<interval>5__7), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_03fa;
						case 21:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03fa;
						case 1:
							<go>5__2 = null;
							<to2P>5__3 = args.IsEnemy;
							if (args.CutsceneGroup != null)
							{
								num2 = 20;
								continue;
							}
							if (unitView != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_038a;
						case 4:
							if (args.CutsceneGroup == null)
							{
								num2 = 3;
								continue;
							}
							goto IL_04bc;
						case 7:
							charMateialTransfer = CharMateialTransfer.GetMatTransferComponent((GameObject)(<go>5__2));
							if ((UnityEngine.Object)(charMateialTransfer) != (UnityEngine.Object)(null))
							{
								num2 = 8;
								continue;
							}
							goto IL_05da;
						case 25:
							<go>5__2 = ((CutsceneGroup)(<group>5__4)).actor;
							goto IL_057f;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 10 : 26);
							continue;
						case 17:
							if (args.CutsceneGroup == null)
							{
								break;
							}
							goto IL_05b7;
						case 14:
							<to2P>5__3 = ((UnitView)(unitView)).ChangeColor;
							goto IL_05ab;
						case 9:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_02b1:
							num2 = 11;
							continue;
							IL_04b0:
							num2 = 29;
							continue;
							IL_0187:
							num2 = 5;
							continue;
							IL_03fa:
							num2 = 22;
							continue;
							IL_037e:
							num2 = 9;
							continue;
							IL_05ab:
							num2 = 24;
							continue;
							IL_05b7:
							num2 = 4;
							continue;
							IL_04bc:
							num2 = 1;
							continue;
							IL_057f:
							num2 = 27;
							continue;
							IL_038a:
							num2 = 15;
							continue;
							IL_05da:
							num2 = 28;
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
					<go>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<go>5__2 = null;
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

		protected override void GetDependentRes(Scene scene, Evt_ChangeEnemyMat evt, List<string> lstRes)
		{
			int num = 3;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
			int num5 = default;
			string text = default;
			ChangeMatComponent changeMatComponent = default;
			UnitView unitView = default;
			int num3 = default;
			bool flag = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 10:
				{
					TraceRt.ViewEnter((244345502));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 2;
						break;
					}
					goto IL_01e4;
				}
				case 8:
					num2 = num5;
					if (num2 == 0)
					{
						num = 10;
						break;
					}
					goto IL_01e4;
				case 0:
					Log.Info((string)(ZString.Format((string)("ChangeEnemyMatEvent GetDependentRes not exist mat name: {0}"), (string)(text))));
					return;
				case 5:
					changeMatComponent = ((Entity)(scene)).GetComponent<ChangeMatComponent>();
					if (changeMatComponent == null)
					{
						return;
					}
					num = 12;
					break;
				case 9:
					num4 = ((UnitView)(unitView)).ConfigId;
					goto IL_0260;
				default:
					if (evt.UnitId != 0)
					{
						num = 7;
						break;
					}
					return;
				case 11:
					num2 = result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num3)).ConfigId;
					goto IL_01e4;
				case 12:
					flag = ((ChangeMatComponent)(changeMatComponent)).CheckChangeMat((evt.UnitId), (num2), ((evt.IsEnemy ? ((byte)1) : ((byte)0))) != 0);
					if (evt.CutsceneGroup == null && unitView != null)
					{
						num = 6;
						break;
					}
					goto IL_0207;
				case 6:
					((UnitView)(unitView)).ChangeColor = ((flag ? ((byte)1) : ((byte)0))) != 0;
					goto IL_0207;
				case 7:
					unitView = UnitViewRegistry.ViewOf((evt.UnitId));
					num = ((unitView == null) ? 1 : 9);
					break;
				case 1:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0260;
				case 2:
					num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((evt.UnitId));
					if (num3 >= 0)
					{
						num = 11;
						break;
					}
					goto IL_01e4;
				case 13:
					text = ((ChangeEnemyMatEvent)(this)).GetReplaceMatName((num2), (string)("2P"));
					num = (ResManager.AssetExist((string)(text)) ? 4 : 0);
					break;
				case 4:
					{
						lstRes.Add(text);
						return;
					}
					IL_01e4:
					if (num2 != 0)
					{
						num = 5;
						break;
					}
					return;
					IL_0260:
					num5 = num4;
					num = 8;
					break;
					IL_0207:
					if (!flag)
					{
						return;
					}
					num = 13;
					break;
				}
			}
		}

		private string GetReplaceMatName(int configId, string suffix = "2P")
		{
			int num = 1;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					text = ((ChangeEnemyMatEvent)(this)).GetPrefabMidName((configId));
					if (string.IsNullOrEmpty(text))
					{
						return null;
					}
					break;
				case 0:
					return ZString.Format((string)("Mat/IMat_{0}_Body_{1}.mat"), (string)(text), (string)(suffix));
				}
				num = 0;
			}
		}

		private string GetPrefabMidName(int configId)
		{
			string text = ((CUnit)(((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).Get((configId)))).Prefab;
			return ((ChangeEnemyMatEvent)(this)).ExtractName((string)(text));
		}

		private string ExtractName(string input)
		{
						goto __obf_state_101_default;
			__obf_state_101_1:
				if (!input.EndsWith(".prefab"))
				{
					goto IL_0038;
				}
				goto __obf_state_101_2;
			__obf_state_101_default:
				if (input.StartsWith("Characters/"))
				{
					goto __obf_state_101_1;
				}
				goto IL_0038;
			__obf_state_101_2:
				{
					int length = "Characters/".Length;
					int num2 = ExprUtility.Subtract((input.Length), (".prefab".Length));
					return input.Substring(length, ExprUtility.Subtract((num2), (length)));
				}
			IL_0038:
				return null;


		}

		[AsyncStateMachine(typeof(<Run>d__4))]
		protected unsafe override ETTask Run(Scene scene, Evt_ChangeEnemyMat args)
		{
			<Run>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ChangeEnemyMatEvent.<Run>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
