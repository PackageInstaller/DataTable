namespace VGame.FunctionView
{
	[DisallowMultipleComponent]
	public class LobbyStoryCutsceneActiveGate : MonoBehaviour
	{
		[SerializeField]
		[Tooltip("关注的 cutscene 资源路径。大厅剧情播放中，当前在播相机槽位的 cutscene 路径命中其一时本物体 active，否则 inactive。")]
		private List<string> _cutscenePaths = new List<string>();

		private void Awake()
		{
			LobbyStoryCutsceneGateDriver.Register((LobbyStoryCutsceneActiveGate)(this));
		}

		private void OnDestroy()
		{
			LobbyStoryCutsceneGateDriver.Unregister((LobbyStoryCutsceneActiveGate)(this));
		}

		public void ApplyByCurrentState()
		{
			DisplayContext displayContext = default;
			List<int> list = default;
			string text = default;
						goto __obf_state_217_default;
			__obf_state_217_default:
				displayContext = DisplayUtility.GetActiveContext((Scene)(YIUIComponent.ClientScene));
				if (displayContext != null)
				{
					goto __obf_state_217_3;
				}
				return;
			__obf_state_217_2:
				if (list.Count != 0)
				{
					goto __obf_state_217_1;
				}
				return;
			__obf_state_217_3:
				list = ((DisplayContext)(displayContext)).PlayingCameraSlots;
				if (list != null)
				{
					goto __obf_state_217_2;
				}
				return;
			__obf_state_217_1:
				text = LobbyStoryCutsceneActiveGate.GetPlayingCutscenePath((DisplayContext)(displayContext), (List<int>)(list));
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_217_4;
				}
				return;
			__obf_state_217_4:
				((LobbyStoryCutsceneActiveGate)(this)).ApplyActive(((_cutscenePaths.Contains(text) ? ((byte)1) : ((byte)0))) != 0);
				return;


		}

		private static string GetPlayingCutscenePath(DisplayContext context, List<int> playingSlots)
		{
			int num2 = default;
			DisplaySlotContext displaySlotContext = default;
			string value = default;
						goto __obf_state_218_default;
			__obf_state_218_default:
				num2 = 0;
				goto IL_002a;
			__obf_state_218_4:
				if (((DisplaySlotContext)(displaySlotContext)).CutscenePaths != null)
				{
					goto __obf_state_218_3;
				}
				goto IL_00be;
			__obf_state_218_3:
				if (((DisplaySlotContext)(displaySlotContext)).CutscenePaths.TryGetValue(((DisplaySlotContext)(displaySlotContext)).AnimState, out value))
				{
					goto __obf_state_218_6;
				}
				goto IL_00be;
			__obf_state_218_6:
				if (!string.IsNullOrEmpty(value))
				{
					return value;
				}
				goto IL_00be;
			__obf_state_218_2:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_002a;
			__obf_state_218_5:
				if (num2 < playingSlots.Count)
				{
					goto __obf_state_218_0;
				}
				return null;
			__obf_state_218_0:
				{
					displaySlotContext = ((DisplayContext)(context)).GetSlotContext((playingSlots[num2]));
					if (displaySlotContext != null)
					{
						goto __obf_state_218_4;
					}
					goto IL_00be;
				}
			IL_002a:
				goto __obf_state_218_5;
			IL_00be:
				goto __obf_state_218_2;


		}

		private void ApplyActive(bool active)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(((UnityEngine.Component)(this)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if (((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeSelf != active)
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
