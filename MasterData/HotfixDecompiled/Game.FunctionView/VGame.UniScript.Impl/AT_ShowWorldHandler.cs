namespace VGame.UniScript.Impl
{
	public class AT_ShowWorldHandler : ASimpleTaskHandler<AT_ShowWorld>
	{
		private static string delEndStr = ".prefab";

		private static string endWithStr = "(Clone)";

		protected override void OnExecute(AT_ShowWorld task)
		{
			int num = 1;
			BattleSceneHelper battleSceneHelper = default;
			CBasesScene cBasesScene = default;
			Transform transform2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					AT_ShowWorldHandler.ShowWorld((BattleSceneHelper)(battleSceneHelper));
					return;
				case 4:
				{
					string text = ((AT_ShowWorldHandler)(this)).GetGoName((string)(((CBasesScene)(cBasesScene)).SceneReskey));
					Transform transform = ((Transform)(((GlobalComponent)(GlobalComponent.Instance)).Scene)).Find((string)(text));
					if ((object)transform == null)
					{
						transform2 = transform;
						num = 5;
					}
					else
					{
						transform2 = transform;
						num = 2;
					}
					break;
				}
				case 2:
					obj2 = ((UnityEngine.Component)(transform2)).GetComponent<BattleSceneHelper>();
					goto IL_0122;
				default:
				{
					Scene scene = ((Scene)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).ClientScene())).CurrentScene();
					cBasesScene = ((TbScene)(((Tables)(CfgManager.tables)).TbScene)).GetOrDefault(((int)((Entity)(scene)).Id));
					if (cBasesScene == null)
					{
						return;
					}
					num = 4;
					break;
				}
				case 5:
					obj2 = null;
					goto IL_0122;
				case 3:
					{
						battleSceneHelper = (BattleSceneHelper)obj;
						if ((UnityEngine.Object)(battleSceneHelper) != (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						return;
					}
					IL_0122:
					obj = obj2;
					num = 3;
					break;
				}
			}
		}

		public static void ShowWorld(BattleSceneHelper battleSceneHelper)
		{
			int num = 3;
			int num2 = default;
			MirrorReflectionSceneMark[] array = default;
			MirrorReflectionSceneMark mirrorReflectionSceneMark = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0092;
				case 0:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 5;
					continue;
				case 5:
					mirrorReflectionSceneMark = array[num2];
					num = ((!((UnityEngine.Object)(((UnityEngine.Component)(mirrorReflectionSceneMark)).gameObject)).name.Contains("fake", (StringComparison)(1))) ? 2 : 4);
					continue;
				case 4:
					((MirrorReflectionSceneMark)(mirrorReflectionSceneMark)).RevertPos();
					((GameObject)(((UnityEngine.Component)(mirrorReflectionSceneMark)).gameObject)).SetActive((((byte)(0))) != 0);
					break;
				case 2:
					((GameObject)(((UnityEngine.Component)(mirrorReflectionSceneMark)).gameObject)).SetActive((((byte)(1))) != 0);
					break;
				default:
					{
						((GameObject)(((UnityEngine.Component)(battleSceneHelper)).gameObject)).Active((((byte)(1))) != 0);
						battleSceneHelper.SceneActive = (byte)(1) != 0;
						((BattleSceneHelper)(battleSceneHelper)).UpdateSceneActive();
						array = ((UnityEngine.Component)(battleSceneHelper)).GetComponentsInChildren<MirrorReflectionSceneMark>((((byte)(1))) != 0);
						num2 = 0;
						goto IL_0092;
					}
					IL_0092:
					num = 0;
					continue;
				}
				num = 1;
			}
		}

		private string GetGoName(string sceneReskey)
		{
			int num = 1;
			string text = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				case 4:
					text = (string)obj;
					if (text.EndsWith(delEndStr))
					{
						num = 2;
						break;
					}
					goto IL_00a7;
				case 3:
					text2 = sceneReskey.Substring(sceneReskey.LastIndexOf((char)47) + (1));
					goto IL_00b5;
				case 2:
					text = text.Substring(0, ExprUtility.Subtract((text.Length), (delEndStr.Length)));
					goto IL_00a7;
				default:
					if (sceneReskey.Contains((char)47))
					{
						num = 3;
						break;
					}
					text2 = sceneReskey;
					goto IL_00b5;
				case 0:
					{
						return ZString.Concat((string)(text), (string)(endWithStr));
					}
					IL_00a7:
					num = 0;
					break;
					IL_00b5:
					obj = text2;
					num = 4;
					break;
				}
			}
		}
	}
}
