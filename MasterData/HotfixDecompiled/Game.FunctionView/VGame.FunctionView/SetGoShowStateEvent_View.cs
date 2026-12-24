namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class SetGoShowStateEvent_View : AEvent<Evt_SetGoShowState_View>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<Run>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass0_0 <>4__this;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					<>c__DisplayClass0_0 obj = <>4__this;
					try
					{
						int num = 1;
						BattleWorldSnapshot battleWorldSnapshot2 = default;
						int num4 = default;
						int num2 = default;
						while (true)
						{
							int num3;
							switch (num)
							{
							case 3:
								num3 = 0;
								goto IL_00da;
							case 2:
								if (((BattleWorldSnapshot)(battleWorldSnapshot2)).TryGetUnitIndex((obj.argv.OwnerId), out *(int*)((UIntPtr)(&num4))))
								{
									num = 4;
									continue;
								}
								goto IL_00a2;
							case 4:
								num3 = (result = ref ((BattleWorldSnapshot)(battleWorldSnapshot2)).UnitAt((num4)).bLogicActive ? 1 : 0);
								goto IL_00da;
							default:
							{
								Scene scene = obj.scene;
								TraceRt.ViewEnter((292364648));
								BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.ReadAny((Scene)(scene));
								TraceRt.ViewExit();
								battleWorldSnapshot2 = battleWorldSnapshot;
								if (battleWorldSnapshot2 != null)
								{
									num = 2;
									continue;
								}
								goto IL_00a2;
							}
							case 0:
								{
									bool flag = (byte)num2 != 0;
									((GameObjectComponent)(obj.goComp)).ApplyViewActive(((flag ? ((byte)1) : ((byte)0))) != 0);
									break;
								}
								IL_00da:
								num2 = num3;
								num = 0;
								continue;
								IL_00a2:
								num = 3;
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
						Exception exception = ex;
						<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
						<>t__builder.SetException(exception);
						return;
					}
					switch (0)
					{
					}
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetResult();
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				[DebuggerHidden]
				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					<>t__builder.SetStateMachine(stateMachine);
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			public Scene scene;

			public Evt_SetGoShowState_View argv;

			public GameObjectComponent goComp;

			[AsyncStateMachine(typeof(<<Run>b__0>d))]
			internal System.Threading.Tasks.Task <Run>b__0()
			{
				<<Run>b__0>d stateMachine = default;
				stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
				stateMachine.<>4__this = this;
				stateMachine.<>1__state = -1;
				stateMachine.<>t__builder.Start(ref stateMachine);
				return stateMachine.<>t__builder.Task;
			}
		}

		private const int ShowTraceLimit = 200;

		private static int s_showTraceCount;

		private const int PreBattleShowTraceLimit = 400;

		private static int s_preBattleShowTraceCount;

		protected unsafe override void Run(Scene scene, Evt_SetGoShowState_View argv)
		{
			int num = 24;
			GameObject gameObject = default;
			<>c__DisplayClass0_0 obj = default;
			DirectorUpdateMode directorUpdateMode = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num3 = default;
			int num7 = default;
			UnitView unitView = default;
			bool flag3 = default;
			bool flag4 = default;
			<>c__DisplayClass0_0 obj5 = default;
			object goComp = default;
			bool flag = default;
			int num4 = default;
			int num10 = default;
			int num9 = default;
			<>c__DisplayClass0_0 obj3 = default;
			while (true)
			{
				int num2;
				int num5;
				<>c__DisplayClass0_0 obj2;
				object obj4;
				int num8;
				int num6;
				switch (num)
				{
				case 1:
					((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).PlayHeroExitEffect((GameObject)(gameObject), (Func<System.Threading.Tasks.Task>)(new Func<System.Threading.Tasks.Task>(obj.<Run>b__0)), (DirectorUpdateMode)((int)directorUpdateMode));
					return;
				case 7:
					num2 = (result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num3)).bLogicActive ? 1 : 0);
					goto IL_079e;
				case 33:
					gameObject = ((GameObjectComponent)(obj.goComp)).GameObject;
					num3 = -1;
					num = ((battleWorldSnapshot != null) ? 5 : 14);
					continue;
				case 29:
				{
					bool flag2 = (byte)num7 != 0;
					SetGoShowStateEvent_View.LogPreBattleShow((string)(ZString.Format((string)("[ShowGuard] view in show={0} id={1} cfg={2} go={3} hidden={4} logicActive={5} preBattle={6}"), ((obj.argv.bShow ? ((byte)1) : ((byte)0))) != 0, (obj.argv.OwnerId), (((UnitView)(unitView)).ConfigId), (string)(SetGoShowStateEvent_View.GoState((GameObject)(gameObject))), ((((UnitView)(unitView)).Hidden ? ((byte)1) : ((byte)0))) != 0, ((flag3 ? ((byte)1) : ((byte)0))) != 0, ((flag2 ? ((byte)1) : ((byte)0))) != 0)));
					num = ((!(obj.argv.bShow & flag4) || flag3) ? 30 : 22);
					continue;
				}
				case 25:
					obj5.goComp = (GameObjectComponent)goComp;
					num = ((obj.goComp != null) ? 33 : 2);
					continue;
				case 27:
					SetGoShowStateEvent_View.LogShowTrace((string)(ZString.Format((string)("[ShowGuard] view drop: fakeView id={0} show={1}"), (obj.argv.OwnerId), ((obj.argv.bShow ? ((byte)1) : ((byte)0))) != 0)));
					return;
				case 22:
					SetGoShowStateEvent_View.LogShowTrace((string)(ZString.Format((string)("[ShowGuard] view drop show: snapshot logicInactive id={0} preBattle={1}"), (obj.argv.OwnerId), ((((BattleWorldSnapshot)(battleWorldSnapshot)).InPreBattle ? ((byte)1) : ((byte)0))) != 0)));
					return;
				case 0:
					num = (obj.argv.bShow ? 32 : 9);
					continue;
				case 10:
					num5 = (((BattleWorldSnapshot)(battleWorldSnapshot)).InPreBattle ? 1 : 0);
					goto IL_07ba;
				case 28:
					if (obj.argv.bIgnoreEff)
					{
						return;
					}
					num = ((battleWorldSnapshot == null) ? 34 : 10);
					continue;
				case 8:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_079e;
				case 16:
					flag = (byte)num4 != 0;
					num = ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) ? 20 : 6);
					continue;
				case 15:
					flag3 = (byte)num10 != 0;
					num = ((battleWorldSnapshot == null) ? 3 : 18);
					continue;
				case 19:
				{
					Vector3 vector = ((Transform)(((GameObject)(gameObject)).transform)).position;
					SetGoShowStateEvent_View.LogPreBattleShow((string)(ZString.Format((string)("[ShowGuard] view applied show=1 id={0} active={1} pos=({2:F1},{3:F1},{4:F1}) scale={5:F2}"), (obj.argv.OwnerId), ((((GameObject)(gameObject)).activeSelf ? ((byte)1) : ((byte)0))) != 0, (vector.x), (vector.y), (vector.z), (((Transform)(((GameObject)(gameObject)).transform)).localScale.x))));
					goto IL_0501;
				}
				case 4:
					flag4 = (byte)num9 != 0;
					num = (flag4 ? 7 : 8);
					continue;
				case 31:
					((UnitView)(unitView)).Hidden = ((((obj.argv.bShow ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0;
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 23;
						continue;
					}
					goto IL_038e;
				case 6:
					((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).PlayHeroEnterEffect((GameObject)(gameObject), (Func<System.Threading.Tasks.Task>)(null), (DirectorUpdateMode)((int)directorUpdateMode), ((flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 13:
					SetGoShowStateEvent_View.LogShowTrace((string)(ZString.Format((string)("[ShowGuard] view show with go null id={0} ignoreEff={1}"), (obj.argv.OwnerId), ((obj.argv.bIgnoreEff ? ((byte)1) : ((byte)0))) != 0)));
					goto IL_0501;
				case 32:
					((GameObjectComponent)(obj.goComp)).ApplyViewActive(((obj.argv.bShow ? ((byte)1) : ((byte)0))) != 0);
					num = ((!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null)) ? 19 : 13);
					continue;
				case 35:
					SetGoShowStateEvent_View.LogPreBattleShow((string)(ZString.Format((string)("[ShowGuard] view skip: go already show={0} id={1} cfg={2} inHierarchy={3}"), ((obj.argv.bShow ? ((byte)1) : ((byte)0))) != 0, (obj.argv.OwnerId), (((UnitView)(unitView)).ConfigId), ((((GameObject)(gameObject)).activeInHierarchy ? ((byte)1) : ((byte)0))) != 0)));
					return;
				case 21:
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					goto IL_00de;
				case 9:
					((UnitView)(unitView)).EnterFxPending = (((byte)(0))) != 0;
					if (!obj.argv.bIgnoreEff)
					{
						num = 21;
						continue;
					}
					goto IL_00de;
				case 23:
					if (((GameObject)(gameObject)).activeSelf == obj.argv.bShow)
					{
						num = 35;
						continue;
					}
					goto IL_038e;
				case 30:
					num = ((!FakeViewComponentSystem.IsFakeView((Scene)(obj.scene))) ? 31 : 27);
					continue;
				case 26:
					obj2 = obj3;
					obj4 = null;
					goto IL_0780;
				case 2:
					SetGoShowStateEvent_View.LogShowTrace((string)(ZString.Format((string)("[ShowGuard] view drop: viewNull={0} goCompNull={1} id={2} show={3}"), (((unitView == null) ? ((byte)1) : ((byte)0))) != 0, (((unitView != null) ? ((byte)1) : ((byte)0))) != 0, (obj.argv.OwnerId), ((obj.argv.bShow ? ((byte)1) : ((byte)0))) != 0)));
					return;
				case 14:
					num8 = 0;
					goto IL_0790;
				case 5:
					num8 = (((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((obj.argv.OwnerId), out *(int*)((UIntPtr)(&num3))) ? 1 : 0);
					goto IL_0790;
				case 20:
					((UnitView)(unitView)).EnterFxPending = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((UnitView)(unitView)).EnterFxOutBattle = ((flag ? ((byte)1) : ((byte)0))) != 0;
					return;
				case 3:
					num6 = 1;
					goto IL_07ac;
				case 18:
					num6 = (((BattleWorldSnapshot)(battleWorldSnapshot)).InPreBattle ? 1 : 0);
					goto IL_07ac;
				case 34:
					num5 = 1;
					goto IL_07ba;
				case 12:
					((GameObjectComponent)(obj.goComp)).ApplyViewActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 17:
					directorUpdateMode = (DirectorUpdateMode)(1);
					if (obj.argv.IgnoreTS)
					{
						directorUpdateMode = (DirectorUpdateMode)2;
					}
					num = 0;
					continue;
				case 11:
					{
						obj2 = obj3;
						obj4 = ((Entity)(unitView)).GetComponent<GameObjectComponent>();
						goto IL_0780;
					}
					IL_07ac:
					num7 = num6;
					num = 29;
					continue;
					IL_0790:
					num9 = num8;
					num = 4;
					continue;
					IL_0780:
					goComp = obj4;
					obj5 = obj2;
					num = 25;
					continue;
					IL_079e:
					num10 = num2;
					num = 15;
					continue;
					IL_00de:
					num = 12;
					continue;
					IL_07ba:
					num4 = num5;
					num = 16;
					continue;
					IL_038e:
					num = 17;
					continue;
					IL_0501:
					num = 28;
					continue;
				}
				obj = new <>c__DisplayClass0_0();
				obj.scene = scene;
				obj.argv = argv;
				unitView = UnitViewRegistry.ViewOf((obj.argv.OwnerId));
				Scene scene2 = obj.scene;
				TraceRt.ViewEnter((524392012));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene2));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				<>c__DisplayClass0_0 obj6 = obj;
				if (unitView == null)
				{
					obj3 = obj6;
					num = 26;
				}
				else
				{
					obj3 = obj6;
					num = 11;
				}
			}
		}

		private static void LogShowTrace(string msg)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((s_showTraceCount += ExprUtility.Xor((-2097817526), (-2097817525))) > 200)
					{
						return;
					}
					break;
				case 1:
					Log.Info((string)(msg));
					return;
				}
				num = 1;
			}
		}

		private static void LogPreBattleShow(string msg)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((s_preBattleShowTraceCount += 1) > 400)
					{
						return;
					}
					break;
				case 1:
					Log.Info((string)(msg));
					return;
				}
				num = 1;
			}
		}

		private static string GoState(GameObject go)
		{
						goto __obf_state_355_default;
			__obf_state_355_0:
				if (!((GameObject)(go)).activeInHierarchy)
				{
					goto __obf_state_355_2;
				}
				return "on";
			__obf_state_355_2:
				if (((GameObject)(go)).activeSelf)
				{
					return "selfOn";
				}
				return "off";
			__obf_state_355_default:
				if ((UnityEngine.Object)(go) == (UnityEngine.Object)(null))
				{
					return "null";
				}
				goto __obf_state_355_0;


		}
	}
}
