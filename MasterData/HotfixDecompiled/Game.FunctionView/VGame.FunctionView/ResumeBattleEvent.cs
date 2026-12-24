namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class ResumeBattleEvent : AEvent<Evt_ResumeBattle>
	{
		protected override void Run(Scene scene, Evt_ResumeBattle args)
		{
			int num = 3;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			CharacterAnimator characterAnimator = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 0:
					if (num2 != 0)
					{
						return;
					}
					num = 5;
					break;
				case 1:
					num3 = 0;
					goto IL_00b8;
				default:
					if (!BattleAPI.IsBattleViewPaused((Scene)(scene)))
					{
						num = 4;
						break;
					}
					return;
				case 4:
				{
					TraceRt.ViewEnter((311491859));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					if (battleWorldSnapshot2 == null)
					{
						battleWorldSnapshot = battleWorldSnapshot2;
						num = 1;
					}
					else
					{
						battleWorldSnapshot = battleWorldSnapshot2;
						num = 2;
					}
					break;
				}
				case 2:
					num3 = (((BattleWorldSnapshot)(battleWorldSnapshot)).Paused ? 1 : 0);
					goto IL_00b8;
				case 5:
					{
						Dictionary<int, UnitView>.ValueCollection.Enumerator enumerator = UnitViewRegistry.All.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0117:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										((AnimancerNodeBase)(((AnimancerComponent)(characterAnimator)).Graph)).Speed = (1908845755);
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00dd;
									default:
										characterAnimator = ((Entity)(enumerator.Current)).GetCharacterAnimator();
										if ((UnityEngine.Object)(characterAnimator) != (UnityEngine.Object)(null))
										{
											num = 0;
											continue;
										}
										break;
									}
									goto IL_0117;
									continue;
									end_IL_00dd:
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
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						}
						CameraComponent cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
						((CameraComponent)(cameraComponent)).SetCameraPauseState((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((CameraComponent)(cameraComponent)).EnableCameraUpdate((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((EventDispatcherComponent)(((Entity)(scene)).RootDispatcher())).FireEvent((default));
						return;
					}
					IL_00b8:
					num2 = num3;
					num = 0;
					break;
				}
			}
		}
	}
}
