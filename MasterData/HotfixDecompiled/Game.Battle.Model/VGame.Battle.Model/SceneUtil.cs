namespace VGame.Battle.Model
{
	public class SceneUtil
	{
		public static Scene FirstClientScene()
		{
			int num = 1;
			ClientSceneManagerComponent clientSceneManagerComponent = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return null;
				case 0:
					return ((Entity)(clientSceneManagerComponent)).GetChild<Scene>((num2));
				}
				num2 = 1;
				ClientSceneManagerComponent instance = ClientSceneManagerComponent.Instance;
				if (instance == null)
				{
					clientSceneManagerComponent = instance;
					num = 2;
				}
				else
				{
					clientSceneManagerComponent = instance;
					num = 0;
				}
			}
		}

		public static Scene FirstCurrentScene()
		{
			int num = 0;
			Scene scene = default;
			CurrentScenesComponent currentScenesComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					Scene scene2 = SceneUtil.FirstClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 4;
					}
					else
					{
						scene = scene2;
						num = 1;
					}
					break;
				}
				case 1:
				{
					CurrentScenesComponent currentScenesComponent2 = ((Entity)(scene)).GetComponent<CurrentScenesComponent>();
					if (currentScenesComponent2 == null)
					{
						currentScenesComponent = currentScenesComponent2;
						num = 2;
					}
					else
					{
						currentScenesComponent = currentScenesComponent2;
						num = 3;
					}
					break;
				}
				case 4:
					return null;
				case 2:
					return null;
				case 3:
					return ((CurrentScenesComponent)(currentScenesComponent)).Scene;
				}
			}
		}

		public static SceneComponent SceneComponent()
		{
			int num = 0;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return null;
				case 1:
					return ((Entity)(scene)).GetComponent<SceneComponent>();
				}
				Scene scene2 = SceneUtil.FirstClientScene();
				if (scene2 == null)
				{
					scene = scene2;
					num = 2;
				}
				else
				{
					scene = scene2;
					num = 1;
				}
			}
		}

		public static bool IsInBattle()
		{
			int num = 0;
			GameScene gameScene = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
					return ((GameScene)(gameScene)).SceneType == (cfg.common.ESceneType)ExprUtility.Add((2018297415), (-2018297411));
				}
				long num2 = ((Entity)(SceneUtil.FirstCurrentScene())).Id;
				gameScene = ((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault(((int)num2));
				num = ((gameScene == null) ? 1 : 2);
			}
		}

		public static bool IsInDebugScene()
		{
			int num = 0;
			cfg.common.ESceneType eSceneType = default;
			int num2 = default;
			SceneComponent sceneComponent = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					eSceneType = (cfg.common.ESceneType)num2;
					num = ((eSceneType == (cfg.common.ESceneType)90) ? 1 : 5);
					continue;
				case 4:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a3;
				case 3:
					num3 = (int)sceneComponent.CurrentSceneType;
					goto IL_00a3;
				case 5:
					return eSceneType == (cfg.common.ESceneType)(91);
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_00a3:
					num2 = num3;
					num = 2;
					continue;
				}
				SceneComponent sceneComponent2 = SceneUtil.SceneComponent();
				if (sceneComponent2 == null)
				{
					sceneComponent = sceneComponent2;
					num = 4;
				}
				else
				{
					sceneComponent = sceneComponent2;
					num = 3;
				}
			}
		}

		public static cfg.common.ESceneType GetSceneTypeByID(int sceneID)
		{
			int num = 1;
			GameScene gameScene = default;
			while (true)
			{
				switch (num)
				{
				default:
					gameScene = ((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault((sceneID));
					num = ((gameScene != null) ? 2 : 0);
					break;
				case 0:
					Log.LogError((string)("[Scene] 无法获取场景 ID {0} 对应的场景配置，请检查场景配置是否正确"), (sceneID));
					return (cfg.common.ESceneType)ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return ((GameScene)(gameScene)).SceneType;
				}
			}
		}

		public static int GetSceneIdByType(cfg.common.ESceneType sceneType)
		{
			switch (0)
			{
			default:
			{
				List<GameScene>.Enumerator enumerator = ((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).DataList.GetEnumerator();
				try
				{
					GameScene current = default;
					while (true)
					{
						IL_0093:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0046;
							case 2:
								return ((CBasesScene)(current)).Id;
							}
							current = enumerator.Current;
							if (((GameScene)(current)).SceneType == sceneType)
							{
								num = 2;
								continue;
							}
							goto IL_0093;
							continue;
							end_IL_0046:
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
				return -1;
			}
			}
		}
	}
}
