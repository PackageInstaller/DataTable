namespace VGame.ModelView.Profile.SceneProfiling
{
	public class SceneUIController : MonoBehaviour
	{
		[UnityEngine.Header("UI组件")]
		public Slider speedSlider;

		public Slider sensitivitySlider;

		public UnityEngine.UI.Text speedValueText;

		public UnityEngine.UI.Text sensitivityValueText;

		public GameObject settingsPanel;

		public Button toggleSettingsButton;

		[UnityEngine.Header("相机控制器")]
		public SceneCameraController cameraController;

		private bool isSettingsVisible;

		private void Start()
		{
			int num = 3;
			Slider slider8 = default;
			Slider slider3 = default;
			Slider slider6 = default;
			float num5 = default;
			Slider slider = default;
			float num2 = default;
			while (true)
			{
				Slider slider4;
				float num3;
				Slider slider5;
				float num4;
				switch (num)
				{
				case 4:
					slider4 = slider8;
					num3 = -1492999995;
					goto IL_0277;
				case 5:
					slider4 = slider8;
					num3 = cameraController.mouseSensitivity;
					goto IL_0277;
				case 1:
					slider5 = slider3;
					num4 = cameraController.moveSpeed;
					goto IL_0250;
				case 12:
					if ((UnityEngine.Object)(sensitivitySlider) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_00c5;
				case 9:
					((Slider)(slider6)).value = (num5);
					goto IL_0178;
				case 6:
				{
					((UnityEvent<float>)(((Slider)(sensitivitySlider)).onValueChanged)).AddListener((UnityAction<float>)(new UnityAction<float>(OnSensitivityChanged)));
					Slider slider7 = sensitivitySlider;
					if (!(UnityEngine.Object)(cameraController) != (UnityEngine.Object)(null))
					{
						slider8 = slider7;
						num = 4;
					}
					else
					{
						slider8 = slider7;
						num = 5;
					}
					break;
				}
				default:
					if ((UnityEngine.Object)(speedSlider) != (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_0178;
				case 2:
					((UnityEngine.Events.UnityEvent)(((Button)(toggleSettingsButton)).onClick)).AddListener((UnityAction)(new UnityAction(ToggleSettings)));
					goto IL_0094;
				case 10:
					slider5 = slider3;
					num4 = -2146324607;
					goto IL_0250;
				case 11:
					((GameObject)(settingsPanel)).SetActive((((byte)(0))) != 0);
					goto IL_0055;
				case 8:
					if ((UnityEngine.Object)(settingsPanel) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0055;
				case 13:
				{
					((UnityEvent<float>)(((Slider)(speedSlider)).onValueChanged)).AddListener((UnityAction<float>)(new UnityAction<float>(OnSpeedChanged)));
					Slider slider2 = speedSlider;
					if (!(UnityEngine.Object)(cameraController) != (UnityEngine.Object)(null))
					{
						slider3 = slider2;
						num = 10;
					}
					else
					{
						slider3 = slider2;
						num = 1;
					}
					break;
				}
				case 14:
					((Slider)(slider)).value = (num2);
					goto IL_00c5;
				case 0:
					if ((UnityEngine.Object)(toggleSettingsButton) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0094;
				case 7:
					{
						((SceneUIController)(this)).UpdateUIValues();
						return;
					}
					IL_0277:
					num2 = num3;
					slider = slider4;
					num = 14;
					break;
					IL_00c5:
					num = 0;
					break;
					IL_0055:
					num = 7;
					break;
					IL_0094:
					num = 8;
					break;
					IL_0250:
					num5 = num4;
					slider6 = slider5;
					num = 9;
					break;
					IL_0178:
					num = 12;
					break;
				}
			}
		}

		private void Update()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((SceneUIController)(this)).ToggleSettings();
					return;
				}
				if (Input.GetKeyDown((KeyCode)(9)))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void OnSpeedChanged(float value)
		{
						goto __obf_state_1135_default;
			__obf_state_1135_1:
				((SceneCameraController)(cameraController)).SetMoveSpeed((value));
				goto IL_0052;
			__obf_state_1135_default:
				if ((UnityEngine.Object)(cameraController) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1135_1;
				}
				goto IL_0052;
			__obf_state_1135_2:
				{
					((SceneUIController)(this)).UpdateUIValues();
					return;
				}
			IL_0052:
				goto __obf_state_1135_2;


		}

		private void OnSensitivityChanged(float value)
		{
						goto __obf_state_1136_default;
			__obf_state_1136_default:
				if ((UnityEngine.Object)(cameraController) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1136_2;
				}
				goto IL_0052;
			__obf_state_1136_2:
				((SceneCameraController)(cameraController)).SetMouseSensitivity((value));
				goto IL_0052;
			__obf_state_1136_1:
				{
					((SceneUIController)(this)).UpdateUIValues();
					return;
				}
			IL_0052:
				goto __obf_state_1136_1;


		}

		private void UpdateUIValues()
		{
						goto __obf_state_1137_default;
			__obf_state_1137_1:
				((UnityEngine.UI.Text)(sensitivityValueText)).text = (string)($"{((Slider)(sensitivitySlider)).value:F1}");
				return;
			__obf_state_1137_default:
				if ((UnityEngine.Object)(speedValueText) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1137_3;
				}
				goto IL_011c;
			__obf_state_1137_4:
				((UnityEngine.UI.Text)(speedValueText)).text = (string)($"{((Slider)(speedSlider)).value:F1}");
				goto IL_011c;
			__obf_state_1137_5:
				if ((UnityEngine.Object)(sensitivitySlider) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1137_1;
				}
				return;
			__obf_state_1137_3:
				if ((UnityEngine.Object)(speedSlider) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1137_4;
				}
				goto IL_011c;
			__obf_state_1137_2:
				{
					if ((UnityEngine.Object)(sensitivityValueText) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1137_5;
					}
					return;
				}
			IL_011c:
				goto __obf_state_1137_2;


		}

		public void ToggleSettings()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					Cursor.lockState = (CursorLockMode)(0);
					Cursor.visible = (((byte)(1))) != 0;
					return;
				default:
					isSettingsVisible = (isSettingsVisible ? 1 : 0) == 0;
					if ((UnityEngine.Object)(settingsPanel) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_008b;
				case 0:
					((GameObject)(settingsPanel)).SetActive(((isSettingsVisible ? ((byte)1) : ((byte)0))) != 0);
					goto IL_008b;
				case 1:
					num = ((!isSettingsVisible) ? 4 : 3);
					break;
				case 4:
					{
						Cursor.lockState = (CursorLockMode)(1);
						Cursor.visible = (((byte)(0))) != 0;
						return;
					}
					IL_008b:
					num = 1;
					break;
				}
			}
		}

		public void ResetSettings()
		{
						goto __obf_state_1138_default;
			__obf_state_1138_0:
				((Slider)(sensitivitySlider)).value = (-1492999995);
				goto IL_0032;
			__obf_state_1138_default:
				if ((UnityEngine.Object)(speedSlider) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1138_1;
				}
				goto IL_0022;
			__obf_state_1138_1:
				((Slider)(speedSlider)).value = (-2146324607);
				goto IL_0022;
			__obf_state_1138_2:
				if ((UnityEngine.Object)(sensitivitySlider) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1138_0;
				}
				goto IL_0032;
			__obf_state_1138_4:
				{
					((SceneUIController)(this)).UpdateUIValues();
					return;
				}
			IL_0032:
				goto __obf_state_1138_4;
			IL_0022:
				goto __obf_state_1138_2;


		}

		public void ApplySettings()
		{
			((SceneUIController)(this)).ToggleSettings();
		}
	}
}
