namespace VGame.YIUI.Newbie
{
	[Event(SceneType.Client)]
	public class PrefaceEnterCultivationEvent : AAsyncEvent<Evt_PrefaceEnterCultivation>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<IPCharacterData> <>9__1_0;

			internal int <GotoCultivation>b__1_0(IPCharacterData a, IPCharacterData b)
			{
				return a.UnlockTime.CompareTo(b.UnlockTime);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GotoCultivation>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					ScenarioComponent scenarioComponent = default;
					List<IPCharacterData> list = default;
					int num2;
					switch (num)
					{
					default:
					{
						switch (0)
						{
						}
						Scene clientScene = YIUIComponent.ClientScene;
						scenarioComponent = ((Entity)(clientScene)).ScenarioComp();
						CharacterComponent characterComponent = ((Entity)(clientScene)).CharacterComp();
						list = new List<IPCharacterData>();
						IEnumerator<IPCharacterData> enumerator = ((CharacterComponent)(characterComponent)).GetUnlockedIPCharacters((Func<IPCharacterData, bool>)(null)).GetEnumerator();
						try
						{
							while (true)
							{
								IL_00a4:
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									default:
									{
										IPCharacterData current = enumerator.Current;
										list.Add(current);
										if (list.Count != ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).MAXCHARACTERUNLOCKSFORBEGINNERS)
										{
											break;
										}
										goto end_IL_0093;
									}
									case 1:
										if (enumerator.MoveNext())
										{
											goto IL_00ad;
										}
										goto end_IL_0093;
									}
									goto IL_00a4;
									IL_00ad:
									num2 = 0;
									continue;
									end_IL_0093:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								if (num < 0)
								{
									enumerator?.Dispose();
								}
								break;
							}
						}
						num2 = 0;
						break;
					}
					case 2:
						num2 = 1;
						break;
					case 0:
						num2 = 2;
						break;
					case 1:
						num2 = 13;
						break;
					}
					ETTask<bool> eTTask3 = default;
					ETTask eTTask2 = default;
					List<IPCharacterData> list3 = default;
					Comparison<IPCharacterData> comparison2 = default;
					while (true)
					{
						List<IPCharacterData> list2;
						Comparison<IPCharacterData> comparison;
						switch (num2)
						{
						case 7:
							num2 = ((!((ETTask<bool>)(eTTask3)).GetResult()) ? 10 : 9);
							continue;
						case 3:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 8:
							((ETTask)(eTTask2)).GetResult();
							goto end_IL_0145;
						case 12:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 1:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e6;
						case 2:
							eTTask3 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_022e;
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 9:
						{
							Scene clientScene3 = YIUIComponent.ClientScene;
							int num4 = 2;
							TraceRt.ViewEnter((0x581A57EA ^ 1418196043));
							ETTask eTTask4 = SystemDomainChangeHelper.GotoDomainAsync((Scene)(clientScene3), (ESystemDomainType)(num4), (string)("PureWhitePanel"), (default));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask)(eTTask4)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01e6;
						}
						case 4:
							((ETTask)(eTTask2)).GetResult();
							goto end_IL_0145;
						case 5:
							list2 = list3;
							comparison = (<>c.<>9__1_0 = (IPCharacterData a, IPCharacterData b) => a.UnlockTime.CompareTo(b.UnlockTime));
							break;
						case 11:
						{
							list3.Sort(comparison2);
							int num3 = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).NewBieScriptID;
							((ScenarioComponent)(scenarioComponent)).SetStartupScript((num3));
							((ScenarioComponent)(scenarioComponent)).SetStartupIPCharacters((List<IPCharacterData>)(list));
							eTTask3 = ((ETTask<bool>)(((ScenarioComponent)(scenarioComponent)).RequestCultivateScriptSelect())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask3)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_022e;
						}
						default:
							list2 = list;
							comparison = <>c.<>9__1_0;
							if (comparison == null)
							{
								comparison2 = comparison;
								list3 = list2;
								num2 = 5;
								continue;
							}
							break;
						case 13:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0446;
						case 10:
							{
								Scene clientScene2 = YIUIComponent.ClientScene;
								TraceRt.ViewEnter((310335172));
								ETTask eTTask = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(clientScene2), (string)(""));
								TraceRt.ViewExit();
								eTTask2 = ((ETTask)(eTTask)).GetAwaiter();
								if (!((ETTask)(eTTask2)).IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_0446;
							}
							IL_0446:
							num2 = 8;
							continue;
							IL_022e:
							num2 = 7;
							continue;
							IL_01e6:
							num2 = 4;
							continue;
						}
						comparison2 = comparison;
						list3 = list2;
						num2 = 11;
						continue;
						end_IL_0145:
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
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public PrefaceEnterCultivationEvent <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PrefaceEnterCultivationEvent prefaceEnterCultivationEvent = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0056;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0056;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								SceneComponent sceneComponent = ((Entity)(this.scene)).GetComponent<SceneComponent>();
								int num3 = SceneUtil.GetSceneIdByType((ESceneType)(3));
								((SceneComponent)(sceneComponent)).SetCurrentSceneID((num3));
								((ETTask)(((PrefaceEnterCultivationEvent)(prefaceEnterCultivationEvent)).GotoCultivation())).Coroutine();
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene scene = this.scene;
								Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
								{
									PanelName = "LoginPanel"
								};
								TraceRt.ViewEnter((251738806));
								((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_CloseUIPanel));
								TraceRt.ViewExit();
								break;
							}
							IL_0056:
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

		[AsyncStateMachine(typeof(<Run>d__0))]
		protected unsafe override ETTask Run(Scene scene, Evt_PrefaceEnterCultivation evt)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GotoCultivation>d__1))]
		protected unsafe ETTask GotoCultivation()
		{
			<GotoCultivation>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
