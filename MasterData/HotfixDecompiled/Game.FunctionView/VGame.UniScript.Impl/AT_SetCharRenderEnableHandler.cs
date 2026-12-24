namespace VGame.UniScript.Impl
{
	public class AT_SetCharRenderEnableHandler : ASimpleTaskHandler<AT_SetCharRenderEnable>
	{
		protected override void OnExecute(AT_SetCharRenderEnable task)
		{
			int num = 10;
			UnitView unitView2 = default;
			GameObjectComponent gameObjectComponent = default;
			GameObject gameObject = default;
			CharMaterialController charMaterialController = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
				{
					GameObjectComponent gameObjectComponent2 = ((Entity)(unitView2)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent2 == null)
					{
						gameObjectComponent = gameObjectComponent2;
						num = 8;
					}
					else
					{
						gameObjectComponent = gameObjectComponent2;
						num = 6;
					}
					continue;
				}
				case 0:
					Log.Warning((string)(ZString.Format((string)("[AT_SetCharRenderEnable] 部位 {0} 未找到 Renderer: {1}"), (CharMaterialController.EPartType)((int)task.partType), (string)(((UnityEngine.Object)(gameObject)).name))));
					return;
				case 3:
					Log.Warning((string)(ZString.Format((string)("[AT_SetCharRenderEnable] 未找到 CharMaterialController: {0}"), (string)(((UnityEngine.Object)(gameObject)).name))));
					return;
				default:
				{
					UnitView unitView = UnitViewRegistry.ViewOf((ASimpleTaskHandler<AT_SetCharRenderEnable>.PresentationOwnerViewId));
					if (unitView == null)
					{
						unitView2 = unitView;
						num = 9;
					}
					else
					{
						unitView2 = unitView;
						num = 5;
					}
					continue;
				}
				case 4:
					charMaterialController = ((GameObject)(gameObject)).GetComponentInChildren<CharMaterialController>();
					num = ((UnityEngine.Object)(charMaterialController) == (UnityEngine.Object)(null) ? 3 : 1);
					continue;
				case 1:
					if (!((CharMaterialController)(charMaterialController)).SetCharRenderEnable((CharMaterialController.EPartType)((int)task.partType), ((task.enable ? ((byte)1) : ((byte)0))) != 0))
					{
						num = 0;
						continue;
					}
					return;
				case 8:
					obj = null;
					break;
				case 9:
					obj = null;
					break;
				case 2:
					gameObject = (GameObject)obj2;
					num = ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) ? 7 : 4);
					continue;
				case 6:
					obj = ((GameObjectComponent)(gameObjectComponent)).GameObject;
					break;
				case 7:
					Log.Warning((string)("[AT_SetCharRenderEnable] 未获取到 Owner GameObject"));
					return;
				}
				obj2 = obj;
				num = 2;
			}
		}
	}
}
