namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class SceneChangeStartEvent : AEvent<Evt_SceneChangeStart>
	{
		protected override void Run(Scene scene, Evt_SceneChangeStart args)
		{
			int num = 15;
			GameScene gameScene = default;
			int num4 = default;
			object obj2 = default;
			int num5 = default;
			Scene scene3 = default;
			SceneComponent sceneComponent = default;
			CBasesScene cBasesScene2 = default;
			while (true)
			{
				int num2;
				int num6;
				object obj;
				switch (num)
				{
				case 1:
					if (args.gameSceneType != (ESceneType)(4) && RenderManager.isInBattleScene)
					{
						num = 6;
						break;
					}
					goto IL_0263;
				case 4:
					VGameSceneTagReport.Start((string)(((GameScene)(gameScene)).SceneType.ToString()), (string)(((GameScene)(gameScene)).Desc));
					return;
				case 11:
				{
					bool flag = (byte)num4 != 0;
					bool flag2 = ((GameScene)(gameScene)).SceneType == (ESceneType)(4);
					if (!(flag2 | flag))
					{
						goto IL_00fb;
					}
					if (!flag2)
					{
						num2 = (GameOptions.EnableDebug ? 1 : 0);
						goto IL_039b;
					}
					num = 13;
					break;
				}
				case 8:
					CharMaterialController.SetSceneLightKey((string)(obj2));
					if (args.gameSceneType == (ESceneType)(4) && !RenderManager.isInBattleScene)
					{
						num = 12;
						break;
					}
					goto IL_01d6;
				case 5:
					num6 = 0;
					goto IL_038d;
				case 3:
				{
					bool flag3 = (byte)num5 != 0;
					GameOptions.ShowStoryId = flag3;
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene4 = scene3;
					Evt_DisplayInfo evt_DisplayInfo = new Evt_DisplayInfo
					{
						Show = flag3
					};
					TraceRt.ViewEnter((488431049));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene4), (evt_DisplayInfo));
					TraceRt.ViewExit();
					goto IL_00fb;
				}
				case 9:
					num6 = ((((SceneComponent)(sceneComponent)).GetCurrentSceneType() == (ESceneType)(4)) ? 1 : 0);
					goto IL_038d;
				case 6:
					((VGameAudioManager)(VGameAudioManager.Instance)).DisposeBattleAudio();
					goto IL_0263;
				case 10:
					gameScene = ((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault((args.sceneId));
					if (gameScene != null)
					{
						num = 7;
						break;
					}
					return;
				case 7:
					scene3 = ((Entity)(scene)).ClientScene();
					sceneComponent = ((Entity)(scene3)).GetComponent<SceneComponent>();
					num = ((sceneComponent == null) ? 5 : 9);
					break;
				case 14:
					obj = ((CBasesScene)(cBasesScene2)).SceneReskey;
					goto IL_037f;
				case 0:
				{
					CBasesScene cBasesScene = ((TbScene)(((Tables)(CfgManager.tables)).TbScene)).GetOrDefault((args.sceneId));
					if (cBasesScene == null)
					{
						cBasesScene2 = cBasesScene;
						num = 2;
					}
					else
					{
						cBasesScene2 = cBasesScene;
						num = 14;
					}
					break;
				}
				default:
				{
					Scene scene2 = ((Scene)(scene)).CurrentScene();
					int num3 = 0;
					TraceRt.ViewEnter((125780037));
					((Entity)(scene2)).AddComponent<TerrainViewComponent>((((byte)num3)) != 0);
					TraceRt.ViewExit();
					if (args.gameSceneType != (ESceneType)(4))
					{
						obj = null;
						goto IL_037f;
					}
					num = 0;
					break;
				}
				case 2:
					obj = null;
					goto IL_037f;
				case 12:
					((VGameAudioManager)(VGameAudioManager.Instance)).PreLoadBattleBnk();
					goto IL_01d6;
				case 13:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_039b;
					}
					IL_0263:
					num = 10;
					break;
					IL_00fb:
					num = 4;
					break;
					IL_01d6:
					num = 1;
					break;
					IL_037f:
					obj2 = obj;
					num = 8;
					break;
					IL_039b:
					num5 = num2;
					num = 3;
					break;
					IL_038d:
					num4 = num6;
					num = 11;
					break;
				}
			}
		}
	}
}
