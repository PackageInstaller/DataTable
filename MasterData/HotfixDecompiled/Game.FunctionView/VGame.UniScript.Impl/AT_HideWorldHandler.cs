namespace VGame.UniScript.Impl
{
	public class AT_HideWorldHandler : ASimpleTaskHandler<AT_HideWorld>
	{
		private static string delEndStr = ".prefab";

		private static string endWithStr = "(Clone)";

		protected override void OnExecute(AT_HideWorld task)
		{
			int num = 1;
			CBasesScene cBasesScene = default;
			Transform transform = default;
			MirrorReflectionSceneMark mirrorReflectionSceneMark = default;
			MirrorReflectionSceneMark[] array = default;
			int num2 = default;
			BattleSceneHelper battleSceneHelper = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 7:
				{
					string text = ((AT_HideWorldHandler)(this)).GetGoName((string)(((CBasesScene)(cBasesScene)).SceneReskey));
					transform = ((Transform)(((GlobalComponent)(GlobalComponent.Instance)).Scene)).Find((string)(text));
					if ((object)transform != null)
					{
						num = 9;
						break;
					}
					obj2 = null;
					goto IL_02ca;
				}
				case 2:
					mirrorReflectionSceneMark = array[num2];
					num = (((UnityEngine.Object)(((UnityEngine.Component)(mirrorReflectionSceneMark)).gameObject)).name.Contains("fake", (StringComparison)(1)) ? 11 : 10);
					break;
				case 11:
					num = ((!task.bActiveReflection) ? 3 : 5);
					break;
				default:
				{
					Scene scene = ((Scene)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).ClientScene())).CurrentScene();
					cBasesScene = ((TbScene)(((Tables)(CfgManager.tables)).TbScene)).GetOrDefault(((int)((Entity)(scene)).Id));
					if (cBasesScene != null)
					{
						num = 7;
						break;
					}
					return;
				}
				case 4:
					num2 += 1;
					goto IL_0209;
				case 3:
					((MirrorReflectionSceneMark)(mirrorReflectionSceneMark)).RevertPos();
					((GameObject)(((UnityEngine.Component)(mirrorReflectionSceneMark)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_004c;
				case 10:
					((GameObject)(((UnityEngine.Component)(mirrorReflectionSceneMark)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_004c;
				case 5:
					((MirrorReflectionSceneMark)(mirrorReflectionSceneMark)).ChangePos((-1259589982));
					((GameObject)(((UnityEngine.Component)(mirrorReflectionSceneMark)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_004c;
				case 9:
					obj2 = ((UnityEngine.Component)(transform)).GetComponent<BattleSceneHelper>();
					goto IL_02ca;
				case 8:
					if (num2 < array.Length)
					{
						num = 2;
						break;
					}
					return;
				case 6:
					battleSceneHelper.SceneActive = (byte)(0) != 0;
					((BattleSceneHelper)(battleSceneHelper)).UpdateSceneActive();
					array = ((UnityEngine.Component)(transform)).GetComponentsInChildren<MirrorReflectionSceneMark>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0209;
				case 0:
					{
						battleSceneHelper = (BattleSceneHelper)obj;
						if ((UnityEngine.Object)(battleSceneHelper) != (UnityEngine.Object)(null))
						{
							num = 6;
							break;
						}
						return;
					}
					IL_02ca:
					obj = obj2;
					num = 0;
					break;
					IL_004c:
					num = 4;
					break;
					IL_0209:
					num = 8;
					break;
				}
			}
		}

		private string GetGoName(string sceneReskey)
		{
			int num = 4;
			string text = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				case 3:
					text = (string)obj;
					if (text.EndsWith(delEndStr))
					{
						num = 0;
						break;
					}
					goto IL_0022;
				case 1:
					text2 = sceneReskey.Substring(sceneReskey.LastIndexOf((char)47) + (1));
					goto IL_00c1;
				default:
					if (!sceneReskey.Contains((char)47))
					{
						text2 = sceneReskey;
						goto IL_00c1;
					}
					num = 1;
					break;
				case 0:
					text = text.Substring(ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Subtract((text.Length), (delEndStr.Length)));
					goto IL_0022;
				case 2:
					{
						return ZString.Concat((string)(text), (string)(endWithStr));
					}
					IL_0022:
					num = 2;
					break;
					IL_00c1:
					obj = text2;
					num = 3;
					break;
				}
			}
		}
	}
}
