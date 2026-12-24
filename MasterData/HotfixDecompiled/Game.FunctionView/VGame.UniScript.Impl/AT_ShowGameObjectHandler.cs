namespace VGame.UniScript.Impl
{
	public class AT_ShowGameObjectHandler : ASimpleTaskHandler<AT_ShowGameObject>
	{
		protected unsafe override void OnExecute(AT_ShowGameObject task)
		{
			GameObject gameObject = default;
			GameObject gameObject3 = default;
			GameObject gameObject2 = default;
			SceneLoaderComponent sceneLoaderComponent = default;
						goto __obf_state_34_default;
			__obf_state_34_3:
				if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_34_0;
				}
				goto IL_0033;
			__obf_state_34_7:
				gameObject = ((UnityEngine.Component)(((Transform)(((GameObject)(gameObject3)).transform)).Find((string)(task.path)))).gameObject;
				goto IL_00bd;
			__obf_state_34_4:
				gameObject3 = GameObject.Find((string)("scene_root"));
				if ((UnityEngine.Object)(gameObject3) != (UnityEngine.Object)(null))
				{
					goto __obf_state_34_7;
				}
				goto IL_00bd;
			__obf_state_34_5:
				gameObject = ((GameObject)(gameObject2)).gameObject;
				goto IL_0033;
			__obf_state_34_default:
				gameObject = GameObject.Find((string)(task.path));
				if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_34_4;
				}
				goto IL_00bd;
			__obf_state_34_0:
				sceneLoaderComponent = ((Entity)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).ClientScene())).GetComponent<SceneLoaderComponent>();
				if (sceneLoaderComponent != null)
				{
					goto __obf_state_34_1;
				}
				goto IL_0033;
			__obf_state_34_1:
				if (((SceneLoaderComponent)(sceneLoaderComponent)).TryGetValue((string)(task.path), out *(GameObject*)((UIntPtr)(&gameObject2))))
				{
					goto __obf_state_34_5;
				}
				goto IL_0033;
			__obf_state_34_6:
				{
					((GameObject)(gameObject)).Active(((task.bActive ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_00bd:
				goto __obf_state_34_3;
			IL_0033:
				goto __obf_state_34_6;


		}
	}
}
