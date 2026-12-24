namespace VGame.Mono
{
	public class BattleSceneManager : MonoBehaviour
	{
		private static BattleSceneManager _instance;

		public GameObject currentSceneObj;

		public static BattleSceneManager Instance => _instance;

		public GameObject CurrentSceneObj
		{
			get
			{
				Transform transform2 = default;
				GameObject gameObject = default;
				Transform transform = default;
								goto __obf_state_69_default;
				__obf_state_69_6:
					transform2 = ((Transform)(((GameObject)(gameObject)).transform)).Find((string)("SceneNew_middle"));
					if ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(null))
					{
						goto __obf_state_69_5;
					}
					goto IL_0113;
				__obf_state_69_default:
					if ((UnityEngine.Object)(currentSceneObj) == (UnityEngine.Object)(null))
					{
						goto __obf_state_69_4;
					}
					goto IL_0071;
				__obf_state_69_4:
					gameObject = GameObject.Find((string)("scene_root"));
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						goto __obf_state_69_6;
					}
					goto IL_0071;
				__obf_state_69_5:
					currentSceneObj = ((UnityEngine.Component)(transform2)).gameObject;
					goto IL_0113;
				__obf_state_69_1:
					currentSceneObj = ((UnityEngine.Component)(transform)).gameObject;
					goto IL_0071;
				__obf_state_69_2:
					if ((UnityEngine.Object)(currentSceneObj) == (UnityEngine.Object)(null))
					{
						goto __obf_state_69_7;
					}
					goto IL_0071;
				__obf_state_69_7:
					transform = ((Transform)(((GameObject)(gameObject)).transform)).Find((string)("SceneNew_high"));
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_69_1;
					}
					goto IL_0071;
				__obf_state_69_0:
					{
						return currentSceneObj;
					}
				IL_0113:
					goto __obf_state_69_2;
				IL_0071:
					goto __obf_state_69_0;


			}
		}

		private void Awake()
		{
			_instance = this;
		}

		public void SetCurrentSceneActive(bool b)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(currentSceneObj) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((GameObject)(((GameObject)(currentSceneObj)).gameObject)).SetActive(((b ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}
	}
}
