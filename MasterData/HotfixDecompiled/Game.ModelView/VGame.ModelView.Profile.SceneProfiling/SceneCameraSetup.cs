namespace VGame.ModelView.Profile.SceneProfiling
{
	public class SceneCameraSetup : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <ConnectComponents>d__19 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public SceneCameraSetup <>4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <ConnectComponents>d__19(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 19;
				SceneCameraSetup sceneCameraSetup = default;
				Button button = default;
				Transform transform3 = default;
				Transform transform6 = default;
				Slider slider = default;
				Slider slider2 = default;
				UnityEngine.UI.Text text2 = default;
				Transform transform = default;
				object obj10 = default;
				Transform transform10 = default;
				object obj8 = default;
				Transform transform4 = default;
				object obj5 = default;
				UnityEngine.UI.Text text = default;
				object obj4 = default;
				object obj2 = default;
				while (true)
				{
					object obj6;
					object obj9;
					object obj;
					object obj3;
					object obj7;
					switch (num)
					{
					case 29:
						sceneCameraSetup.uiController.toggleSettingsButton = button;
						goto IL_02ac;
					default:
					{
						int num2 = <>1__state;
						sceneCameraSetup = <>4__this;
						num = num2 switch
						{
							0 => 1, 
							2 => 17, 
							1 => 18, 
							_ => 2, 
						};
						break;
					}
					case 8:
						obj6 = ((UnityEngine.Component)(transform3)).GetComponent<UnityEngine.UI.Text>();
						goto IL_054d;
					case 32:
						obj9 = ((UnityEngine.Component)(transform6)).GetComponent<Button>();
						goto IL_0577;
					case 16:
						obj9 = null;
						goto IL_0577;
					case 20:
						if ((UnityEngine.Object)(slider) != (UnityEngine.Object)(null))
						{
							num = 15;
							break;
						}
						goto IL_0430;
					case 23:
						sceneCameraSetup.uiController.speedSlider = slider2;
						goto IL_01db;
					case 10:
						sceneCameraSetup.uiController.speedValueText = text2;
						goto IL_0221;
					case 15:
						sceneCameraSetup.uiController.sensitivitySlider = slider;
						goto IL_0430;
					case 22:
						obj = ((UnityEngine.Component)(transform)).GetComponent<UnityEngine.UI.Text>();
						goto IL_0523;
					case 1:
						<>1__state = -1;
						if ((UnityEngine.Object)(sceneCameraSetup.cameraController) != (UnityEngine.Object)(null))
						{
							num = 5;
							break;
						}
						goto IL_02ac;
					case 27:
						obj = null;
						goto IL_0523;
					case 18:
						<>1__state = -1;
						if ((UnityEngine.Object)(sceneCameraSetup.uiController.settingsPanel) != (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_02ac;
					case 14:
						if ((UnityEngine.Object)(button) != (UnityEngine.Object)(null))
						{
							num = 29;
							break;
						}
						goto IL_02ac;
					case 26:
						button = (Button)obj10;
						if ((UnityEngine.Object)(slider2) != (UnityEngine.Object)(null))
						{
							num = 23;
							break;
						}
						goto IL_01db;
					case 7:
						<>2__current = null;
						<>1__state = 2;
						return (byte)(1) != 0;
					case 13:
						obj3 = null;
						goto IL_04cf;
					case 3:
						obj7 = ((UnityEngine.Component)(transform10)).GetComponent<Slider>();
						goto IL_04f9;
					case 25:
						if ((UnityEngine.Object)(text2) != (UnityEngine.Object)(null))
						{
							num = 10;
							break;
						}
						goto IL_0221;
					case 24:
					{
						slider2 = (Slider)obj8;
						Transform transform9 = ((Transform)(((GameObject)(sceneCameraSetup.uiController.settingsPanel)).transform)).Find((string)("Sensitivity Slider/Slider"));
						if ((object)transform9 == null)
						{
							transform10 = transform9;
							num = 9;
						}
						else
						{
							transform10 = transform9;
							num = 3;
						}
						break;
					}
					case 11:
						sceneCameraSetup.uiController.cameraController = sceneCameraSetup.cameraController;
						<>2__current = null;
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					case 9:
						obj7 = null;
						goto IL_04f9;
					case 0:
					{
						Transform transform8 = ((Transform)(((GameObject)(sceneCameraSetup.uiController.settingsPanel)).transform)).Find((string)("Speed Slider/Slider"));
						if ((object)transform8 == null)
						{
							transform4 = transform8;
							num = 13;
						}
						else
						{
							transform4 = transform8;
							num = 28;
						}
						break;
					}
					case 6:
						obj6 = null;
						goto IL_054d;
					case 4:
					{
						slider = (Slider)obj5;
						Transform transform7 = ((Transform)(((GameObject)(sceneCameraSetup.uiController.settingsPanel)).transform)).Find((string)("Speed Slider/Value Text"));
						if ((object)transform7 == null)
						{
							transform = transform7;
							num = 27;
						}
						else
						{
							transform = transform7;
							num = 22;
						}
						break;
					}
					case 21:
					{
						text = (UnityEngine.UI.Text)obj4;
						Transform transform5 = ((Transform)(((GameObject)(sceneCameraSetup.uiController.settingsPanel)).transform)).Find((string)("Toggle Button"));
						if ((object)transform5 == null)
						{
							transform6 = transform5;
							num = 16;
						}
						else
						{
							transform6 = transform5;
							num = 32;
						}
						break;
					}
					case 28:
						obj3 = ((UnityEngine.Component)(transform4)).GetComponent<Slider>();
						goto IL_04cf;
					case 12:
						sceneCameraSetup.uiController.sensitivityValueText = text;
						goto IL_01fe;
					case 5:
						if ((UnityEngine.Object)(sceneCameraSetup.uiController) != (UnityEngine.Object)(null))
						{
							num = 11;
							break;
						}
						goto IL_02ac;
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 30:
					{
						text2 = (UnityEngine.UI.Text)obj2;
						Transform transform2 = ((Transform)(((GameObject)(sceneCameraSetup.uiController.settingsPanel)).transform)).Find((string)("Sensitivity Slider/Value Text"));
						if ((object)transform2 == null)
						{
							transform3 = transform2;
							num = 6;
						}
						else
						{
							transform3 = transform2;
							num = 8;
						}
						break;
					}
					case 31:
						if ((UnityEngine.Object)(text) != (UnityEngine.Object)(null))
						{
							num = 12;
							break;
						}
						goto IL_01fe;
					case 17:
						{
							<>1__state = -1;
							return (byte)(0) != 0;
						}
						IL_0523:
						obj2 = obj;
						num = 30;
						break;
						IL_01fe:
						num = 14;
						break;
						IL_0221:
						num = 31;
						break;
						IL_01db:
						num = 20;
						break;
						IL_02ac:
						num = 7;
						break;
						IL_0430:
						num = 25;
						break;
						IL_0577:
						obj10 = obj9;
						num = 26;
						break;
						IL_04f9:
						obj5 = obj7;
						num = 4;
						break;
						IL_04cf:
						obj8 = obj3;
						num = 24;
						break;
						IL_054d:
						obj4 = obj6;
						num = 21;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <CreateMobileControls>d__20 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public SceneCameraSetup <>4__this;

			public GameObject canvasObj;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <CreateMobileControls>d__20(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 2;
				GameObject gameObject = default;
				SceneCameraSetup sceneCameraSetup = default;
				GameObject gameObject2 = default;
				GameObject gameObject3 = default;
				GameObject gameObject4 = default;
				GameObject gameObject5 = default;
				GameObject gameObject6 = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 5:
					{
						<>1__state = -1;
						gameObject = ((SceneCameraSetup)(sceneCameraSetup)).CreateUIPanel((GameObject)(canvasObj), (string)("Mobile Controls Panel"), (Vector2.zero), (new Vector2(Screen.width, Screen.height)), (TextAnchor)(ExprUtility.Add((2018297415), (-2018297411))));
						gameObject2 = ((SceneCameraSetup)(sceneCameraSetup)).CreateJoystick((GameObject)(gameObject), (string)("Move Joystick"), (new Vector2(-Screen.width / ExprUtility.Add((2018297415), (-2018297411)), ExprUtility.Divide((-Screen.height), (4)))));
						gameObject3 = ((SceneCameraSetup)(sceneCameraSetup)).CreateJoystick((GameObject)(gameObject), (string)("Look Joystick"), (new Vector2(Screen.width / (4), -Screen.height / (4))));
						GameObject gameObject7 = ((SceneCameraSetup)(sceneCameraSetup)).CreateUIPanel((GameObject)(gameObject), (string)("Button Panel"), (new Vector2(1913848805, -Screen.height / 3)), (new Vector2(1847522377, -1148162845)), (TextAnchor)(7));
						gameObject4 = ((SceneCameraSetup)(sceneCameraSetup)).CreateMobileButton((GameObject)(gameObject7), (string)("Sprint Button"), (string)("冲刺"), (new Vector2(-1716304675, 1913848805)), (new Vector2(-943444452, -943444452)));
						gameObject5 = ((SceneCameraSetup)(sceneCameraSetup)).CreateMobileButton((GameObject)(gameObject7), (string)("Altitude Up Button"), (string)("上升"), (new Vector2(1913848805, 1913848805)), (new Vector2(-943444452, -943444452)));
						gameObject6 = ((SceneCameraSetup)(sceneCameraSetup)).CreateMobileButton((GameObject)(gameObject7), (string)("Altitude Down Button"), (string)("下降"), (new Vector2(-1148162845, 1913848805)), (new Vector2(-943444452, -943444452)));
						if ((UnityEngine.Object)(sceneCameraSetup.cameraController) != (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_034c;
					}
					case 3:
						sceneCameraSetup.cameraController.mobileControlsPanel = gameObject;
						sceneCameraSetup.cameraController.moveJoystick = ((GameObject)(gameObject2)).GetComponent<SceneJoystick>();
						sceneCameraSetup.cameraController.lookJoystick = ((GameObject)(gameObject3)).GetComponent<SceneJoystick>();
						sceneCameraSetup.cameraController.sprintButton = ((GameObject)(gameObject4)).GetComponent<Button>();
						sceneCameraSetup.cameraController.altitudeUpButton = ((GameObject)(gameObject5)).GetComponent<Button>();
						sceneCameraSetup.cameraController.altitudeDownButton = ((GameObject)(gameObject6)).GetComponent<Button>();
						((SceneCameraController)(sceneCameraSetup.cameraController)).Init();
						goto IL_034c;
					case 6:
						num = ((num2 != (1)) ? 1 : 0);
						break;
					default:
						num2 = <>1__state;
						sceneCameraSetup = <>4__this;
						num = ((num2 == 0) ? 5 : 6);
						break;
					case 1:
						return (byte)(0) != 0;
					case 4:
						<>2__current = null;
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					case 0:
						{
							<>1__state = -1;
							return (byte)(0) != 0;
						}
						IL_034c:
						num = 4;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <CreateUIElements>d__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public SceneCameraSetup <>4__this;

			public GameObject canvasObj;

			private GameObject <settingsPanel>5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <CreateUIElements>d__12(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 20;
				SceneUIController sceneUIController11 = default;
				object speedSlider = default;
				SceneCameraSetup sceneCameraSetup = default;
				Transform transform = default;
				SceneUIController sceneUIController4 = default;
				UnityEngine.UI.Text speedText = default;
				UnityEngine.UI.Text rotationText = default;
				SceneUIController sceneUIController10 = default;
				SceneUIController sceneUIController9 = default;
				object speedValueText = default;
				Transform transform6 = default;
				SceneUIController sceneUIController8 = default;
				Transform transform4 = default;
				SceneUIController sceneUIController14 = default;
				object sensitivityValueText = default;
				Transform transform2 = default;
				SceneUIController sceneUIController6 = default;
				SceneUIController sceneUIController13 = default;
				object toggleSettingsButton = default;
				SceneUIController sceneUIController2 = default;
				Transform transform9 = default;
				SceneUIController sceneUIController7 = default;
				object sensitivitySlider = default;
				while (true)
				{
					SceneUIController sceneUIController12;
					object obj4;
					SceneUIController sceneUIController15;
					object obj5;
					SceneUIController sceneUIController5;
					object obj3;
					SceneUIController sceneUIController;
					object obj;
					SceneUIController sceneUIController3;
					object obj2;
					switch (num)
					{
					case 4:
					{
						sceneUIController11.speedSlider = (Slider)speedSlider;
						SceneUIController uiController3 = sceneCameraSetup.uiController;
						Transform transform7 = ((Transform)(((GameObject)(<settingsPanel>5__2)).transform)).Find((string)("Sensitivity Slider"));
						if ((object)transform7 == null)
						{
							transform = transform7;
							sceneUIController4 = uiController3;
							num = 12;
						}
						else
						{
							transform = transform7;
							sceneUIController4 = uiController3;
							num = 8;
						}
						break;
					}
					case 22:
					{
						<>1__state = -1;
						GameObject gameObject = ((SceneCameraSetup)(sceneCameraSetup)).CreateUIPanel((GameObject)(canvasObj), (string)("Status Panel"), (new Vector2(-649406715, -601172789)), (new Vector2(1228675885, -943444452)), (TextAnchor)(0));
						speedText = ((SceneCameraSetup)(sceneCameraSetup)).CreateUIText((GameObject)(gameObject), (string)("Speed Text"), (string)("速度: 5.0 (正常)"), (new Vector2(1913848805, -607001588)), (16), (Color.white), (TextAnchor)(0));
						rotationText = ((SceneCameraSetup)(sceneCameraSetup)).CreateUIText((GameObject)(gameObject), (string)("Rotation Text"), (string)("旋转: X:0.0° Y:0.0°"), (new Vector2(1913848805, 1227317106)), (16), (Color.white), (TextAnchor)(ExprUtility.Multiply((-1691519837), (0))));
						<settingsPanel>5__2 = ((SceneCameraSetup)(sceneCameraSetup)).CreateSettingsPanel((GameObject)(canvasObj), (string)("Settings Panel"));
						if ((UnityEngine.Object)(sceneCameraSetup.cameraController) != (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_0385;
					}
					case 5:
						sceneUIController12 = sceneUIController10;
						obj4 = null;
						goto IL_053b;
					case 6:
					{
						sceneUIController9.speedValueText = (UnityEngine.UI.Text)speedValueText;
						SceneUIController uiController2 = sceneCameraSetup.uiController;
						Transform transform5 = ((Transform)(((GameObject)(<settingsPanel>5__2)).transform)).Find((string)("Sensitivity Value Text"));
						if ((object)transform5 == null)
						{
							transform6 = transform5;
							sceneUIController10 = uiController2;
							num = 5;
						}
						else
						{
							transform6 = transform5;
							sceneUIController10 = uiController2;
							num = 18;
						}
						break;
					}
					case 3:
						sceneCameraSetup.cameraController.speedText = speedText;
						sceneCameraSetup.cameraController.rotationText = rotationText;
						goto IL_0385;
					default:
					{
						int num2 = <>1__state;
						sceneCameraSetup = <>4__this;
						num = num2 switch
						{
							2 => 15, 
							0 => 22, 
							1 => 1, 
							_ => 11, 
						};
						break;
					}
					case 18:
						sceneUIController12 = sceneUIController10;
						obj4 = ((UnityEngine.Component)(transform6)).GetComponent<UnityEngine.UI.Text>();
						goto IL_053b;
					case 16:
						<>2__current = ((MonoBehaviour)(sceneCameraSetup)).StartCoroutine((IEnumerator)(((SceneCameraSetup)(sceneCameraSetup)).CreateMobileControls((GameObject)(canvasObj))));
						<>1__state = 1;
						return (byte)(1) != 0;
					case 10:
						sceneUIController15 = sceneUIController8;
						obj5 = ((UnityEngine.Component)(transform4)).GetComponent<UnityEngine.UI.Text>();
						goto IL_050b;
					case 2:
						sceneUIController15 = sceneUIController8;
						obj5 = null;
						goto IL_050b;
					case 11:
						return (byte)(0) != 0;
					case 14:
					{
						sceneUIController14.sensitivityValueText = (UnityEngine.UI.Text)sensitivityValueText;
						SceneUIController uiController5 = sceneCameraSetup.uiController;
						Transform transform10 = ((Transform)(((GameObject)(<settingsPanel>5__2)).transform)).Find((string)("Toggle Button"));
						if ((object)transform10 == null)
						{
							transform2 = transform10;
							sceneUIController6 = uiController5;
							num = 21;
						}
						else
						{
							transform2 = transform10;
							sceneUIController6 = uiController5;
							num = 9;
						}
						break;
					}
					case 19:
						sceneUIController13.toggleSettingsButton = (Button)toggleSettingsButton;
						goto IL_030c;
					case 23:
						<>2__current = null;
						<>1__state = 2;
						return (byte)(1) != 0;
					case 21:
						sceneUIController5 = sceneUIController6;
						obj3 = null;
						goto IL_056b;
					case 7:
						sceneUIController = sceneUIController2;
						obj = ((UnityEngine.Component)(transform9)).GetComponent<Slider>();
						goto IL_04ab;
					case 0:
					{
						sceneCameraSetup.uiController.cameraController = sceneCameraSetup.cameraController;
						sceneCameraSetup.uiController.settingsPanel = <settingsPanel>5__2;
						SceneUIController uiController4 = sceneCameraSetup.uiController;
						Transform transform8 = ((Transform)(((GameObject)(<settingsPanel>5__2)).transform)).Find((string)("Speed Slider"));
						if ((object)transform8 == null)
						{
							transform9 = transform8;
							sceneUIController2 = uiController4;
							num = 13;
						}
						else
						{
							transform9 = transform8;
							sceneUIController2 = uiController4;
							num = 7;
						}
						break;
					}
					case 12:
						sceneUIController3 = sceneUIController4;
						obj2 = null;
						goto IL_04db;
					case 17:
					{
						sceneUIController7.sensitivitySlider = (Slider)sensitivitySlider;
						SceneUIController uiController = sceneCameraSetup.uiController;
						Transform transform3 = ((Transform)(((GameObject)(<settingsPanel>5__2)).transform)).Find((string)("Speed Value Text"));
						if ((object)transform3 == null)
						{
							transform4 = transform3;
							sceneUIController8 = uiController;
							num = 2;
						}
						else
						{
							transform4 = transform3;
							sceneUIController8 = uiController;
							num = 10;
						}
						break;
					}
					case 9:
						sceneUIController5 = sceneUIController6;
						obj3 = ((UnityEngine.Component)(transform2)).GetComponent<Button>();
						goto IL_056b;
					case 8:
						sceneUIController3 = sceneUIController4;
						obj2 = ((UnityEngine.Component)(transform)).GetComponent<Slider>();
						goto IL_04db;
					case 1:
						<>1__state = -1;
						if ((UnityEngine.Object)(sceneCameraSetup.uiController) != (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_030c;
					case 13:
						sceneUIController = sceneUIController2;
						obj = null;
						goto IL_04ab;
					case 15:
						{
							<>1__state = -1;
							return (byte)(0) != 0;
						}
						IL_04db:
						sensitivitySlider = obj2;
						sceneUIController7 = sceneUIController3;
						num = 17;
						break;
						IL_0385:
						num = 16;
						break;
						IL_04ab:
						speedSlider = obj;
						sceneUIController11 = sceneUIController;
						num = 4;
						break;
						IL_056b:
						toggleSettingsButton = obj3;
						sceneUIController13 = sceneUIController5;
						num = 19;
						break;
						IL_030c:
						num = 23;
						break;
						IL_053b:
						sensitivityValueText = obj4;
						sceneUIController14 = sceneUIController12;
						num = 14;
						break;
						IL_050b:
						speedValueText = obj5;
						sceneUIController9 = sceneUIController15;
						num = 6;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <SetupCameraSystem>d__9 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public SceneCameraSetup <>4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <SetupCameraSystem>d__9(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 2;
				SceneCameraSetup sceneCameraSetup = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						return (byte)(0) != 0;
					case 3:
						<>1__state = -1;
						<>2__current = ((MonoBehaviour)(sceneCameraSetup)).StartCoroutine((IEnumerator)(((SceneCameraSetup)(sceneCameraSetup)).SetupUICanvas()));
						<>1__state = 2;
						return (byte)(1) != 0;
					default:
					{
						int num2 = <>1__state;
						sceneCameraSetup = <>4__this;
						num = num2 switch
						{
							1 => 3, 
							3 => 5, 
							0 => 0, 
							2 => 1, 
							_ => 4, 
						};
						break;
					}
					case 1:
						<>1__state = -1;
						<>2__current = ((MonoBehaviour)(sceneCameraSetup)).StartCoroutine((IEnumerator)(((SceneCameraSetup)(sceneCameraSetup)).ConnectComponents()));
						<>1__state = 3;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 0:
						<>1__state = -1;
						UnityEngine.Debug.Log(("开始设置相机系统..."));
						((SceneCameraSetup)(sceneCameraSetup)).CleanupDuplicateUI();
						<>2__current = ((MonoBehaviour)(sceneCameraSetup)).StartCoroutine((IEnumerator)(((SceneCameraSetup)(sceneCameraSetup)).SetupMainCamera()));
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					case 5:
						<>1__state = -1;
						UnityEngine.Debug.Log(("相机系统设置完成！"));
						return (byte)(0) != 0;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <SetupMainCamera>d__10 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public SceneCameraSetup <>4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <SetupMainCamera>d__10(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 21;
				int num2 = default;
				Camera[] array = default;
				Camera camera2 = default;
				SceneCameraSetup sceneCameraSetup = default;
				Camera camera3 = default;
				Camera[] array2 = default;
				Camera camera = default;
				int num3 = default;
				while (true)
				{
					switch (num)
					{
					case 11:
						num = ((num2 >= array.Length) ? 5 : 1);
						break;
					case 16:
					{
						GameObject gameObject = new GameObject("Main Camera");
						camera2 = ((GameObject)(gameObject)).AddComponent<Camera>();
						((GameObject)(gameObject)).AddComponent<AudioListener>();
						((UnityEngine.Component)(camera2)).tag = (string)("MainCamera");
						((Camera)(camera2)).targetDisplay = (0);
						UnityEngine.Debug.Log(("创建了新的主相机"));
						goto IL_01fd;
					}
					case 9:
						((GameObject)(((UnityEngine.Component)(camera2)).gameObject)).SetActive((((byte)(1))) != 0);
						sceneCameraSetup.cameraController = ((UnityEngine.Component)(camera2)).GetComponent<SceneCameraController>();
						if ((UnityEngine.Object)(sceneCameraSetup.cameraController) == (UnityEngine.Object)(null))
						{
							num = 13;
							break;
						}
						goto IL_0209;
					case 5:
						if ((UnityEngine.Object)(camera2) == (UnityEngine.Object)(null))
						{
							num = 16;
							break;
						}
						goto IL_01fd;
					case 7:
						((GameObject)(((UnityEngine.Component)(camera3)).gameObject)).SetActive((((byte)(0))) != 0);
						goto IL_006f;
					case 2:
						if (num2 >= array.Length)
						{
							goto IL_02bf;
						}
						num = 22;
						break;
					case 13:
						sceneCameraSetup.cameraController = ((GameObject)(((UnityEngine.Component)(camera2)).gameObject)).AddComponent<SceneCameraController>();
						sceneCameraSetup.cameraController.testMobileUIOnPC = sceneCameraSetup.testMobileUIOnPC;
						UnityEngine.Debug.Log(("添加了SceneCameraController组件到主相机"));
						goto IL_0209;
					case 6:
						<>1__state = -1;
						array2 = UnityEngine.Object.FindObjectsOfType<Camera>();
						camera2 = null;
						array = array2;
						num2 = 0;
						goto IL_028a;
					case 1:
						camera3 = array[num2];
						if ((UnityEngine.Object)(camera3) != (UnityEngine.Object)(camera2))
						{
							num = 7;
							break;
						}
						goto IL_006f;
					case 3:
						camera2 = camera;
						goto IL_02bf;
					case 8:
						num2 = ExprUtility.Add((num2), (1));
						goto IL_02b3;
					case 10:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 0:
						if (array2.Length != 0)
						{
							num = 4;
							break;
						}
						goto IL_0416;
					case 15:
						num = ((num3 != (1)) ? 10 : 17);
						break;
					case 4:
						camera2 = array2[0];
						goto IL_0416;
					case 20:
						((Transform)(((UnityEngine.Component)(camera2)).transform)).position = (new Vector3(1913848805, 1908845755, -601172789));
						((Transform)(((UnityEngine.Component)(camera2)).transform)).rotation = (Quaternion.identity);
						<>2__current = null;
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					default:
						num3 = <>1__state;
						sceneCameraSetup = <>4__this;
						num = ((num3 == 0) ? 6 : 15);
						break;
					case 12:
						if ((UnityEngine.Object)(camera2) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_0416;
					case 18:
						if (((UnityEngine.Component)(camera)).CompareTag((string)("MainCamera")))
						{
							num = 3;
							break;
						}
						goto IL_03d1;
					case 14:
						array = array2;
						num2 = 0;
						goto IL_02b3;
					case 22:
						camera = array[num2];
						if (((Camera)(camera)).targetDisplay == 0)
						{
							num = 18;
							break;
						}
						goto IL_03d1;
					case 19:
						num2 += 1;
						goto IL_028a;
					case 17:
						{
							<>1__state = -1;
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_02bf:
						num = 12;
						break;
						IL_03d1:
						num = 19;
						break;
						IL_006f:
						num = 8;
						break;
						IL_01fd:
						num = 9;
						break;
						IL_0416:
						num = 14;
						break;
						IL_02b3:
						num = 11;
						break;
						IL_0209:
						num = 20;
						break;
						IL_028a:
						num = 2;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <SetupUICanvas>d__11 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public SceneCameraSetup <>4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <SetupUICanvas>d__11(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 4;
				SceneCameraSetup sceneCameraSetup = default;
				Canvas canvas = default;
				while (true)
				{
					switch (num)
					{
					case 10:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 12:
						<>2__current = ((MonoBehaviour)(sceneCameraSetup)).StartCoroutine((IEnumerator)(((SceneCameraSetup)(sceneCameraSetup)).CreateUIElements((GameObject)(((UnityEngine.Component)(canvas)).gameObject))));
						<>1__state = 1;
						return (byte)(1) != 0;
					case 0:
					{
						GameObject gameObject = new GameObject("Camera UI Canvas");
						canvas = ((GameObject)(gameObject)).AddComponent<Canvas>();
						((GameObject)(gameObject)).AddComponent<CanvasScaler>();
						((GameObject)(gameObject)).AddComponent<GraphicRaycaster>();
						((Canvas)(canvas)).renderMode = (RenderMode)(0);
						if ((UnityEngine.Object)(UnityEngine.Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>()) == (UnityEngine.Object)(null))
						{
							num = 13;
							break;
						}
						goto IL_0049;
					}
					case 8:
						<>2__current = null;
						<>1__state = 2;
						return (byte)(1) != 0;
					case 9:
						UnityEngine.Debug.Log(("创建了新的UI Canvas"));
						goto IL_0241;
					case 1:
						<>1__state = -1;
						canvas = null;
						if ((UnityEngine.Object)(canvas) == (UnityEngine.Object)(null))
						{
							num = 7;
							break;
						}
						goto IL_0241;
					default:
					{
						int num2 = <>1__state;
						sceneCameraSetup = <>4__this;
						num = num2 switch
						{
							0 => 1, 
							1 => 5, 
							2 => 2, 
							_ => 10, 
						};
						break;
					}
					case 3:
						sceneCameraSetup.uiController = ((GameObject)(((UnityEngine.Component)(canvas)).gameObject)).AddComponent<SceneUIController>();
						UnityEngine.Debug.Log(("添加了SceneUIController组件到Canvas"));
						goto IL_0259;
					case 13:
					{
						GameObject gameObject2 = new GameObject("EventSystem");
						((GameObject)(gameObject2)).AddComponent<UnityEngine.EventSystems.EventSystem>();
						((GameObject)(gameObject2)).AddComponent<StandaloneInputModule>();
						UnityEngine.Debug.Log(("创建了事件系统"));
						goto IL_0049;
					}
					case 7:
						if (sceneCameraSetup.createMissingUI)
						{
							num = 0;
							break;
						}
						goto IL_0241;
					case 11:
						sceneCameraSetup.uiController = ((UnityEngine.Component)(canvas)).GetComponent<SceneUIController>();
						if ((UnityEngine.Object)(sceneCameraSetup.uiController) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_0259;
					case 6:
						if ((UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
						{
							num = 11;
							break;
						}
						goto IL_026f;
					case 5:
						<>1__state = -1;
						goto IL_026f;
					case 2:
						{
							<>1__state = -1;
							return (byte)(0) != 0;
						}
						IL_026f:
						num = 8;
						break;
						IL_0049:
						num = 9;
						break;
						IL_0259:
						num = 12;
						break;
						IL_0241:
						num = 6;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[UnityEngine.Header("自动设置选项")]
		public bool autoSetupOnStart = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public bool createMissingUI = (byte)(1) != 0;

		public bool enableMobileSupport = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public bool testMobileUIOnPC;

		[UnityEngine.Header("UI预设")]
		public GameObject uiCanvasPrefab;

		private SceneCameraController cameraController;

		private SceneUIController uiController;

		private void Start()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((SceneCameraSetup)(this)).SetupCameraSystem()));
					return;
				}
				if (autoSetupOnStart)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[ContextMenu("设置相机系统")]
		public void SetupCameraSystemManual()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = (Application.isPlaying ? 2 : 1);
					break;
				case 1:
					UnityEngine.Debug.LogWarning(("请在运行模式下设置相机系统！"));
					return;
				case 2:
					((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((SceneCameraSetup)(this)).SetupCameraSystem()));
					return;
				}
			}
		}

		[IteratorStateMachine(typeof(<SetupCameraSystem>d__9))]
		private IEnumerator SetupCameraSystem()
		{
			return new <SetupCameraSystem>d__9(ExprUtility.Multiply((-1691519837), (0)))
			{
				<>4__this = this
			};
		}

		[IteratorStateMachine(typeof(<SetupMainCamera>d__10))]
		private IEnumerator SetupMainCamera()
		{
			return new <SetupMainCamera>d__10(0)
			{
				<>4__this = this
			};
		}

		[IteratorStateMachine(typeof(<SetupUICanvas>d__11))]
		private IEnumerator SetupUICanvas()
		{
			return new <SetupUICanvas>d__11(0)
			{
				<>4__this = this
			};
		}

		[IteratorStateMachine(typeof(<CreateUIElements>d__12))]
		private IEnumerator CreateUIElements(GameObject canvasObj)
		{
			return new <CreateUIElements>d__12(ExprUtility.Multiply((-1691519837), (0)))
			{
				<>4__this = this,
				canvasObj = canvasObj
			};
		}

		private GameObject CreateUIPanel(GameObject parent, string name, Vector2 position, Vector2 size, TextAnchor anchor)
		{
			int num = 1;
			RectTransform rectTransform2 = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					RectTransform rectTransform4 = rectTransform2;
					RectTransform rectTransform5 = rectTransform2;
					Vector2 vector = new Vector2(1913848805, 1913848805);
					((RectTransform)(rectTransform5)).anchorMax = (vector);
					((RectTransform)(rectTransform4)).anchorMin = (vector);
					((RectTransform)(rectTransform2)).pivot = (new Vector2(1913848805, 1913848805));
					break;
				}
				case 3:
					num = ((anchor != (TextAnchor)6) ? 6 : 0);
					continue;
				case 4:
				{
					RectTransform rectTransform8 = rectTransform2;
					RectTransform rectTransform9 = rectTransform2;
					Vector2 vector = new Vector2(1908845755, 1913848805);
					((RectTransform)(rectTransform9)).anchorMax = (vector);
					((RectTransform)(rectTransform8)).anchorMin = (vector);
					((RectTransform)(rectTransform2)).pivot = (new Vector2(1908845755, 1913848805));
					break;
				}
				default:
					gameObject = new GameObject(name);
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((GameObject)(parent)).transform));
					rectTransform2 = ((GameObject)(gameObject)).AddComponent<RectTransform>();
					((RectTransform)(rectTransform2)).anchoredPosition = (position);
					((RectTransform)(rectTransform2)).sizeDelta = (size);
					if ((int)anchor > 2)
					{
						num = 3;
					}
					else
					{
						num = ((anchor == TextAnchor.UpperLeft) ? 7 : 2);
					}
					continue;
				case 7:
				{
					RectTransform rectTransform6 = rectTransform2;
					RectTransform rectTransform7 = rectTransform2;
					Vector2 vector = new Vector2(1913848805, 1908845755);
					((RectTransform)(rectTransform7)).anchorMax = (vector);
					((RectTransform)(rectTransform6)).anchorMin = (vector);
					((RectTransform)(rectTransform2)).pivot = (new Vector2(1913848805, 1908845755));
					break;
				}
				case 6:
					if (anchor == (TextAnchor)8)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					if (anchor == (TextAnchor)2)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
				{
					RectTransform rectTransform = rectTransform2;
					RectTransform rectTransform3 = rectTransform2;
					Vector2 vector = new Vector2(1908845755, 1908845755);
					((RectTransform)(rectTransform3)).anchorMax = (vector);
					((RectTransform)(rectTransform)).anchorMin = (vector);
					((RectTransform)(rectTransform2)).pivot = (new Vector2(1908845755, 1908845755));
					break;
				}
				}
				break;
			}
			return gameObject;
		}

		private UnityEngine.UI.Text CreateUIText(GameObject parent, string name, string content, Vector2 position, int fontSize, Color color, TextAnchor alignment)
		{
			GameObject gameObject = new GameObject(name);
			((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((GameObject)(parent)).transform));
			RectTransform rectTransform = ((GameObject)(gameObject)).AddComponent<RectTransform>();
			((RectTransform)(rectTransform)).anchoredPosition = (position);
			((RectTransform)(rectTransform)).sizeDelta = (new Vector2(1228675885, 479382049));
			UnityEngine.UI.Text text = ((GameObject)(gameObject)).AddComponent<UnityEngine.UI.Text>();
			((UnityEngine.UI.Text)(text)).text = (string)(content);
			((UnityEngine.UI.Text)(text)).fontSize = (fontSize);
			((Graphic)(text)).color = (color);
			((UnityEngine.UI.Text)(text)).alignment = (TextAnchor)((int)alignment);
			((UnityEngine.UI.Text)(text)).font = (Font)(Resources.GetBuiltinResource<Font>((string)("LegacyRuntime.ttf")));
			return text;
		}

		private GameObject CreateCrosshair(GameObject parent, string name)
		{
			GameObject gameObject = new GameObject(name);
			((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((GameObject)(parent)).transform));
			RectTransform rectTransform = ((GameObject)(gameObject)).AddComponent<RectTransform>();
			Vector2 vector = new Vector2(1671585825, 1671585825);
			((RectTransform)(rectTransform)).anchorMax = (vector);
			((RectTransform)(rectTransform)).anchorMin = (vector);
			((RectTransform)(rectTransform)).pivot = (new Vector2(1671585825, 1671585825));
			((RectTransform)(rectTransform)).sizeDelta = (new Vector2(-21897952, -21897952));
			((RectTransform)(rectTransform)).anchoredPosition = (Vector2.zero);
			((Graphic)(((GameObject)(gameObject)).AddComponent<Image>())).color = (Color.white);
			return gameObject;
		}

		private GameObject CreateSettingsPanel(GameObject parent, string name)
		{
			GameObject gameObject = ((SceneCameraSetup)(this)).CreateUIPanel((GameObject)(parent), (string)(name), (Vector2.zero), (new Vector2(-946001045, 1228675885)), (TextAnchor)(ExprUtility.Add((2018297415), (-2018297411))));
			((GameObject)(gameObject)).SetActive((((byte)(0))) != 0);
			((Graphic)(((GameObject)(gameObject)).AddComponent<Image>())).color = (new Color(1657413863, 1657413863, 1657413863, 1674237483));
			((SceneCameraSetup)(this)).CreateUIText((GameObject)(gameObject), (string)("Title"), (string)("相机设置"), (new Vector2(1913848805, -943444452)), (ExprUtility.Multiply((-875938825), (1760768908))), (Color.white), (TextAnchor)(4));
			((SceneCameraSetup)(this)).CreateSlider((GameObject)(gameObject), (string)("Speed Slider"), (string)("移动速度"), (new Vector2(1913848805, 942803408)), (1908845755), (-649406715), (-2146324607));
			((SceneCameraSetup)(this)).CreateSlider((GameObject)(gameObject), (string)("Sensitivity Slider"), (string)("鼠标灵敏度"), (new Vector2(1913848805, 1913848805)), (1671585825), (-2146324607), (-1492999995));
			((SceneCameraSetup)(this)).CreateButton((GameObject)(gameObject), (string)("Toggle Button"), (string)("关闭设置"), (new Vector2(1913848805, 1605331610)), (new Vector2(-688691314, 479382049)));
			return gameObject;
		}

		private void CreateSlider(GameObject parent, string name, string label, Vector2 position, float min, float max, float value)
		{
			GameObject gameObject = new GameObject(name);
			((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((GameObject)(parent)).transform));
			RectTransform rectTransform = ((GameObject)(gameObject)).AddComponent<RectTransform>();
			((RectTransform)(rectTransform)).anchoredPosition = (position);
			((RectTransform)(rectTransform)).sizeDelta = (new Vector2(1228675885, 479382049));
			((SceneCameraSetup)(this)).CreateUIText((GameObject)(gameObject), (string)("Label"), (string)(label), (new Vector2(-1716304675, 1913848805)), (14), (Color.white), (TextAnchor)(3));
			GameObject gameObject2 = new GameObject("Slider");
			((Transform)(((GameObject)(gameObject2)).transform)).SetParent((Transform)(((GameObject)(gameObject)).transform));
			RectTransform rectTransform2 = ((GameObject)(gameObject2)).AddComponent<RectTransform>();
			((RectTransform)(rectTransform2)).anchoredPosition = (new Vector2(-1668732347, 1913848805));
			((RectTransform)(rectTransform2)).sizeDelta = (new Vector2(-599366940, -21897952));
			Slider slider = ((GameObject)(gameObject2)).AddComponent<Slider>();
			((Slider)(slider)).minValue = (min);
			((Slider)(slider)).maxValue = (max);
			((Slider)(slider)).value = (value);
			GameObject gameObject3 = new GameObject("Background");
			((Transform)(((GameObject)(gameObject3)).transform)).SetParent((Transform)(((GameObject)(gameObject2)).transform));
			RectTransform rectTransform3 = ((GameObject)(gameObject3)).AddComponent<RectTransform>();
			((RectTransform)(rectTransform3)).anchorMin = (Vector2.zero);
			((RectTransform)(rectTransform3)).anchorMax = (Vector2.one);
			((RectTransform)(rectTransform3)).sizeDelta = (Vector2.zero);
			((Graphic)(((GameObject)(gameObject3)).AddComponent<Image>())).color = (new Color(-300083321, -300083321, -300083321));
			GameObject gameObject4 = new GameObject("Fill");
			((Transform)(((GameObject)(gameObject4)).transform)).SetParent((Transform)(((GameObject)(gameObject3)).transform));
			RectTransform rectTransform4 = ((GameObject)(gameObject4)).AddComponent<RectTransform>();
			((RectTransform)(rectTransform4)).anchorMin = (Vector2.zero);
			((RectTransform)(rectTransform4)).anchorMax = (new Vector2(1671585825, 1908845755));
			((RectTransform)(rectTransform4)).sizeDelta = (Vector2.zero);
			((Graphic)(((GameObject)(gameObject4)).AddComponent<Image>())).color = (Color.blue);
			GameObject gameObject5 = new GameObject("Handle");
			((Transform)(((GameObject)(gameObject5)).transform)).SetParent((Transform)(((GameObject)(gameObject2)).transform));
			RectTransform rectTransform5 = ((GameObject)(gameObject5)).AddComponent<RectTransform>();
			Vector2 vector = new Vector2(1671585825, 1671585825);
			((RectTransform)(rectTransform5)).anchorMax = (vector);
			((RectTransform)(rectTransform5)).anchorMin = (vector);
			((RectTransform)(rectTransform5)).sizeDelta = (new Vector2(-21897952, -21897952));
			((RectTransform)(rectTransform5)).anchoredPosition = (Vector2.zero);
			Image image = ((GameObject)(gameObject5)).AddComponent<Image>();
			((Graphic)(image)).color = (Color.white);
			((Selectable)(slider)).targetGraphic = (Graphic)(image);
			((Slider)(slider)).fillRect = (RectTransform)(rectTransform4);
			((Slider)(slider)).handleRect = (RectTransform)(rectTransform5);
			((SceneCameraSetup)(this)).CreateUIText((GameObject)(gameObject), (string)("Value Text"), (string)(value.ToString("F1")), (new Vector2(452336843, 1913848805)), (14), (Color.white), (TextAnchor)(3));
		}

		private void CreateButton(GameObject parent, string name, string text, Vector2 position, Vector2 size)
		{
			GameObject gameObject = new GameObject(name);
			((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((GameObject)(parent)).transform));
			RectTransform rectTransform = ((GameObject)(gameObject)).AddComponent<RectTransform>();
			((RectTransform)(rectTransform)).anchoredPosition = (position);
			((RectTransform)(rectTransform)).sizeDelta = (size);
			((GameObject)(gameObject)).AddComponent<Button>();
			((Graphic)(((GameObject)(gameObject)).AddComponent<Image>())).color = (Color.gray);
			((SceneCameraSetup)(this)).CreateUIText((GameObject)(gameObject), (string)("Text"), (string)(text), (Vector2.zero), (14), (Color.white), (TextAnchor)(4));
		}

		[IteratorStateMachine(typeof(<ConnectComponents>d__19))]
		private IEnumerator ConnectComponents()
		{
			return new <ConnectComponents>d__19(ExprUtility.Multiply((-1691519837), (0)))
			{
				<>4__this = this
			};
		}

		[IteratorStateMachine(typeof(<CreateMobileControls>d__20))]
		private IEnumerator CreateMobileControls(GameObject canvasObj)
		{
			return new <CreateMobileControls>d__20(0)
			{
				<>4__this = this,
				canvasObj = canvasObj
			};
		}

		private GameObject CreateJoystick(GameObject parent, string name, Vector2 position)
		{
			GameObject gameObject = ((SceneCameraSetup)(this)).CreateUIPanel((GameObject)(parent), (string)(name), (position), (new Vector2(1228675885, 1228675885)), (TextAnchor)(4));
			SceneJoystick sceneJoystick = ((GameObject)(gameObject)).AddComponent<SceneJoystick>();
			GameObject gameObject2 = ((SceneCameraSetup)(this)).CreateUIPanel((GameObject)(gameObject), (string)("Background"), (Vector2.zero), (new Vector2(1228675885, 1228675885)), (TextAnchor)(4));
			Image image = ((GameObject)(gameObject2)).AddComponent<Image>();
			((Graphic)(image)).color = (new Color(1908845755, 1908845755, 1908845755, -1530698754));
			((Graphic)(image)).raycastTarget = (((byte)(1))) != 0;
			GameObject gameObject3 = ((SceneCameraSetup)(this)).CreateUIPanel((GameObject)(gameObject), (string)("Handle"), (Vector2.zero), (new Vector2(-943444452, -943444452)), (TextAnchor)(4));
			Image image2 = ((GameObject)(gameObject3)).AddComponent<Image>();
			((Graphic)(image2)).color = (new Color(1908845755, 1908845755, 1908845755, -1889653745));
			((Graphic)(image2)).raycastTarget = (((byte)(0))) != 0;
			sceneJoystick.background = ((GameObject)(gameObject2)).GetComponent<RectTransform>();
			sceneJoystick.handle = ((GameObject)(gameObject3)).GetComponent<RectTransform>();
			return gameObject;
		}

		private GameObject CreateMobileButton(GameObject parent, string name, string text, Vector2 position, Vector2 size)
		{
			GameObject gameObject = ((SceneCameraSetup)(this)).CreateUIPanel((GameObject)(parent), (string)(name), (position), (size), (TextAnchor)(4));
			((GameObject)(gameObject)).AddComponent<Button>();
			Image image = ((GameObject)(gameObject)).AddComponent<Image>();
			((Graphic)(image)).color = (new Color(-300083321, -300083321, -300083321, 1852678144));
			((Graphic)(image)).raycastTarget = (((byte)(1))) != 0;
			SceneMobileButton sceneMobileButton = ((GameObject)(gameObject)).AddComponent<SceneMobileButton>();
			sceneMobileButton.normalColor = new Color(-300083321, -300083321, -300083321, 1852678144);
			sceneMobileButton.pressedColor = new Color(-1116974225, -1116974225, -1116974225, 1852678144);
			GameObject gameObject2 = new GameObject("Text");
			((Transform)(((GameObject)(gameObject2)).transform)).SetParent((Transform)(((GameObject)(gameObject)).transform));
			RectTransform rectTransform = ((GameObject)(gameObject2)).AddComponent<RectTransform>();
			((RectTransform)(rectTransform)).anchorMin = (Vector2.zero);
			((RectTransform)(rectTransform)).anchorMax = (Vector2.one);
			((RectTransform)(rectTransform)).sizeDelta = (Vector2.zero);
			UnityEngine.UI.Text text2 = ((GameObject)(gameObject2)).AddComponent<UnityEngine.UI.Text>();
			((UnityEngine.UI.Text)(text2)).text = (string)(text);
			((Graphic)(text2)).color = (Color.white);
			((UnityEngine.UI.Text)(text2)).alignment = (TextAnchor)(4);
			((UnityEngine.UI.Text)(text2)).fontSize = (ExprUtility.Add((1343776737), (-1343776723)));
			((UnityEngine.UI.Text)(text2)).font = (Font)(Resources.GetBuiltinResource<Font>((string)("LegacyRuntime.ttf")));
			((Graphic)(text2)).raycastTarget = (((byte)(0))) != 0;
			return gameObject;
		}

		private void CleanupDuplicateUI()
		{
			int num2 = default;
			int num3 = default;
			Canvas[] array = default;
						goto __obf_state_1132_default;
			__obf_state_1132_7:
				num2 += 1;
				goto IL_0113;
			__obf_state_1132_default:
				num3 = 0;
				array = UnityEngine.Object.FindObjectsOfType<Canvas>();
				if (array.Length > (1))
				{
					goto __obf_state_1132_2;
				}
				goto IL_00c6;
			__obf_state_1132_3:
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(((UnityEngine.Component)(array[num2])).gameObject));
				num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_011e;
			__obf_state_1132_6:
				if ((UnityEngine.Object)(array[num2]) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1132_5;
				}
				goto IL_011e;
			__obf_state_1132_2:
				num2 = ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0113;
			__obf_state_1132_1:
				if (num2 < array.Length)
				{
					goto __obf_state_1132_6;
				}
				goto IL_00c6;
			__obf_state_1132_5:
				if (((UnityEngine.Object)(array[num2])).name.Contains("Camera UI Canvas"))
				{
					goto __obf_state_1132_3;
				}
				goto IL_011e;
			__obf_state_1132_0:
				{
					ExprUtility.Multiply((-1691519837), (0));
					return;
				}
			IL_0113:
				goto __obf_state_1132_1;
			IL_00c6:
				goto __obf_state_1132_0;
			IL_011e:
				goto __obf_state_1132_7;


		}
	}
}
