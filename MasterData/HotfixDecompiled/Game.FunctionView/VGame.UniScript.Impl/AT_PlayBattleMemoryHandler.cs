namespace VGame.UniScript.Impl
{
	public class AT_PlayBattleMemoryHandler : ASimpleTaskHandler<AT_PlayBattleMemory>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public bool needPause;

			public Scene clientScene;

			internal void <OnExecute>b__0()
			{
				Scene scene = default;
								goto __obf_state_20_default;
				__obf_state_20_default:
					if (!needPause)
					{
						return;
					}
					goto __obf_state_20_2;
				__obf_state_20_2:
					scene = clientScene;
					if (scene == null)
					{
						return;
					}
					goto __obf_state_20_1;
				__obf_state_20_1:
					((EventDispatcherComponent)(((Entity)(scene)).RootDispatcher())).FireEvent((default));
					return;


			}
		}

		protected override void OnExecute(AT_PlayBattleMemory task)
		{
			<>c__DisplayClass0_0 obj = default;
						goto __obf_state_21_default;
			__obf_state_21_default:
				obj = new <>c__DisplayClass0_0();
				obj.clientScene = ((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).ClientScene();
				obj.needPause = task.needPause;
				if (obj.needPause)
				{
					goto __obf_state_21_1;
				}
				goto IL_007c;
			__obf_state_21_1:
				((EventDispatcherComponent)(((Entity)(obj.clientScene)).RootDispatcher())).FireEvent((default));
				goto IL_007c;
			__obf_state_21_0:
				{
					System.Action action = obj.<OnExecute>b__0;
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("BattleMemoryPanel"), (List<string>)(task.images), (System.Action)(action), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
			IL_007c:
				goto __obf_state_21_0;


		}
	}
}
