namespace VGame.UniScript.Impl
{
	public class AT_SetBattleSceneHelperHandler : ASimpleTaskHandler<AT_SetBattleSceneHelper>
	{
		private BattleSceneHelper _battleSceneHelper;

		protected override void OnExecute(AT_SetBattleSceneHelper task)
		{
			int num = 5;
			AT_SetBattleSceneHelperHandler aT_SetBattleSceneHelperHandler7 = default;
			object battleSceneHelper = default;
			Scene scene2 = default;
			AT_SetBattleSceneHelperHandler aT_SetBattleSceneHelperHandler5 = default;
			AT_SetBattleSceneHelperHandler aT_SetBattleSceneHelperHandler3 = default;
			GameObject gameObject2 = default;
			AT_SetBattleSceneHelperHandler aT_SetBattleSceneHelperHandler2 = default;
			TerrainViewComponent terrainViewComponent = default;
			while (true)
			{
				AT_SetBattleSceneHelperHandler aT_SetBattleSceneHelperHandler4;
				object obj;
				switch (num)
				{
				case 7:
					aT_SetBattleSceneHelperHandler7._battleSceneHelper = (BattleSceneHelper)battleSceneHelper;
					if ((UnityEngine.Object)(_battleSceneHelper) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					return;
				case 6:
					num = (task.bRevert ? 10 : 8);
					continue;
				default:
				{
					Scene scene = SceneUtil.FirstCurrentScene();
					if (scene == null)
					{
						scene2 = scene;
						aT_SetBattleSceneHelperHandler5 = this;
						num = 1;
					}
					else
					{
						scene2 = scene;
						aT_SetBattleSceneHelperHandler5 = this;
						num = 9;
					}
					continue;
				}
				case 1:
					aT_SetBattleSceneHelperHandler4 = aT_SetBattleSceneHelperHandler5;
					obj = null;
					break;
				case 2:
					aT_SetBattleSceneHelperHandler4 = aT_SetBattleSceneHelperHandler3;
					obj = ((GameObject)(gameObject2)).GetComponent<BattleSceneHelper>();
					break;
				case 0:
					aT_SetBattleSceneHelperHandler4 = aT_SetBattleSceneHelperHandler2;
					obj = null;
					break;
				case 9:
				{
					AT_SetBattleSceneHelperHandler aT_SetBattleSceneHelperHandler6 = aT_SetBattleSceneHelperHandler5;
					TerrainViewComponent terrainViewComponent2 = ((Entity)(scene2)).GetComponent<TerrainViewComponent>();
					if (terrainViewComponent2 == null)
					{
						terrainViewComponent = terrainViewComponent2;
						aT_SetBattleSceneHelperHandler2 = aT_SetBattleSceneHelperHandler6;
						num = 0;
					}
					else
					{
						terrainViewComponent = terrainViewComponent2;
						aT_SetBattleSceneHelperHandler2 = aT_SetBattleSceneHelperHandler6;
						num = 4;
					}
					continue;
				}
				case 3:
					aT_SetBattleSceneHelperHandler4 = aT_SetBattleSceneHelperHandler3;
					obj = null;
					break;
				case 8:
					((BattleSceneHelper)(_battleSceneHelper)).CustomUpdate((task.GlobalTint), ((task.bUseContrast ? ((byte)1) : ((byte)0))) != 0, (task.Contrast), (task.LightIntensity), (task.Saturation), (task.Duration), (((task.Duration == 1913848805) ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 4:
				{
					AT_SetBattleSceneHelperHandler aT_SetBattleSceneHelperHandler = aT_SetBattleSceneHelperHandler2;
					GameObject gameObject = ((TerrainViewComponent)(terrainViewComponent)).TerrainRoot;
					if ((object)gameObject == null)
					{
						gameObject2 = gameObject;
						aT_SetBattleSceneHelperHandler3 = aT_SetBattleSceneHelperHandler;
						num = 3;
					}
					else
					{
						gameObject2 = gameObject;
						aT_SetBattleSceneHelperHandler3 = aT_SetBattleSceneHelperHandler;
						num = 2;
					}
					continue;
				}
				case 10:
					((BattleSceneHelper)(_battleSceneHelper)).CustomUpdate((new Color(1908845755, 1908845755, 1908845755, 1913848805)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (1908845755), (1908845755), (1913848805), (task.Duration), (((task.Duration == 1913848805) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				battleSceneHelper = obj;
				aT_SetBattleSceneHelperHandler7 = aT_SetBattleSceneHelperHandler4;
				num = 7;
			}
		}
	}
}
