namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class PauseBattleEvent : AEvent<Evt_PauseBattle>
	{
		protected override void Run(Scene scene, Evt_PauseBattle args)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, UnitView>.ValueCollection.Enumerator enumerator = UnitViewRegistry.All.GetEnumerator();
				int num;
				try
				{
					CharacterAnimator characterAnimator = default;
					while (true)
					{
						IL_004b:
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								characterAnimator = ((Entity)(enumerator.Current)).GetCharacterAnimator();
								if ((UnityEngine.Object)(characterAnimator) != (UnityEngine.Object)(null))
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								((AnimancerNodeBase)(((AnimancerComponent)(characterAnimator)).Graph)).Speed = (1913848805);
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0036;
							}
							goto IL_004b;
							continue;
							end_IL_0036:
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
				num = 1;
				CameraComponent cameraComponent = default;
								goto __obf_state_103_default;
				__obf_state_103_default:
					cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
					if (args.PauseCamera)
					{
						goto __obf_state_103_0;
					}
					goto IL_00fa;
				__obf_state_103_0:
					((CameraComponent)(cameraComponent)).SetCameraPauseState((((byte)(1))) != 0);
					goto IL_00fa;
				__obf_state_103_2:
					{
						((CameraComponent)(cameraComponent)).EnableCameraUpdate((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((EventDispatcherComponent)(((Entity)(scene)).RootDispatcher())).FireEvent((default));
						return;
					}
				IL_00fa:
					goto __obf_state_103_2;


			}
			}
		}
	}
}
