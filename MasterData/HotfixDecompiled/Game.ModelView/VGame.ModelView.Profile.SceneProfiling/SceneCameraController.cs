namespace VGame.ModelView.Profile.SceneProfiling
{
	public class SceneCameraController : MonoBehaviour
	{
		[UnityEngine.Header("平台设置")]
		public bool enableMobileControls = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public bool testMobileUIOnPC;

		[UnityEngine.Header("移动设置")]
		public float moveSpeed = -2146324607;

		public float sprintMultiplier = -1492999995;

		public float mouseSensitivity = -1492999995;

		public float touchSensitivity = 1671585825;

		[UnityEngine.Header("旋转设置")]
		public float rotationSpeed = -875652431;

		public float maxVerticalAngle = -943444452;

		public float minVerticalAngle = 590809340;

		[UnityEngine.Header("UI组件")]
		public UnityEngine.UI.Text speedText;

		public UnityEngine.UI.Text rotationText;

		public GameObject crosshair;

		public UnityEngine.UI.Text platformText;

		[UnityEngine.Header("手机控制UI")]
		public GameObject mobileControlsPanel;

		public SceneJoystick moveJoystick;

		public SceneJoystick lookJoystick;

		public Button sprintButton;

		public Button altitudeUpButton;

		public Button altitudeDownButton;

		private float currentSpeed;

		private float xRotation;

		private float yRotation;

		private bool isSprinting;

		private bool isMobilePlatform;

		private Vector2 touchLookDelta = Vector2.zero;

		private float altitudeSpeed = -875652431;

		private void Start()
		{
						goto __obf_state_1126_default;
			__obf_state_1126_1:
				Cursor.lockState = (CursorLockMode)(0);
				Cursor.visible = (((byte)(1))) != 0;
				((SceneCameraController)(this)).EnableMobileControls((((byte)(1))) != 0);
				goto IL_0073;
			__obf_state_1126_0:
				if (isMobilePlatform)
				{
					goto __obf_state_1126_2;
				}
				goto IL_007b;
			__obf_state_1126_4:
				isMobilePlatform = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				UnityEngine.Debug.Log(("测试模式：在PC上启用手机UI"));
				goto IL_00db;
			__obf_state_1126_7:
				if (!isMobilePlatform)
				{
					goto __obf_state_1126_4;
				}
				goto IL_00db;
			__obf_state_1126_2:
				if (enableMobileControls)
				{
					goto __obf_state_1126_1;
				}
				goto IL_007b;
			__obf_state_1126_6:
				Cursor.lockState = (CursorLockMode)(ExprUtility.Xor((-2097817526), (-2097817525)));
				Cursor.visible = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				((SceneCameraController)(this)).EnableMobileControls((((byte)(0))) != 0);
				goto IL_0073;
			__obf_state_1126_default:
				isMobilePlatform = ((SceneCameraController)(this)).IsMobilePlatform();
				if (testMobileUIOnPC)
				{
					goto __obf_state_1126_7;
				}
				goto IL_00db;
			__obf_state_1126_5:
				{
					currentSpeed = moveSpeed;
					((SceneCameraController)(this)).UpdateUI();
					return;
				}
			IL_0073:
				goto __obf_state_1126_5;
			IL_007b:
				goto __obf_state_1126_6;
			IL_00db:
				goto __obf_state_1126_0;


		}

		public void Init()
		{
			((GameObject)(mobileControlsPanel)).SetActive(((((SceneCameraController)(this)).IsMobilePlatform() ? ((byte)1) : ((byte)0))) != 0);
		}

		private void Update()
		{
						goto __obf_state_1127_default;
			__obf_state_1127_7:
				if (!Application.isMobilePlatform)
				{
					goto __obf_state_1127_3;
				}
				goto IL_0043;
			__obf_state_1127_5:
				if (Time.frameCount == 10)
				{
					goto __obf_state_1127_1;
				}
				goto IL_007c;
			__obf_state_1127_3:
				((SceneCameraController)(this)).HandlePCMobileTestInput();
				goto IL_0043;
			__obf_state_1127_6:
				((SceneCameraController)(this)).HandleMovement();
				((SceneCameraController)(this)).HandleRotation();
				goto IL_0043;
			__obf_state_1127_8:
				((SceneCameraController)(this)).HandleMobileMovement();
				((SceneCameraController)(this)).HandleMobileRotation();
				if (testMobileUIOnPC)
				{
					goto __obf_state_1127_7;
				}
				goto IL_0043;
			__obf_state_1127_default:
				if (isMobilePlatform)
				{
					goto __obf_state_1127_2;
				}
				goto IL_0074;
			__obf_state_1127_1:
				((SceneCameraController)(this)).EnableMobileControls((((byte)(1))) != 0);
				goto IL_007c;
			__obf_state_1127_2:
				if (enableMobileControls)
				{
					goto __obf_state_1127_5;
				}
				goto IL_0074;
			__obf_state_1127_4:
				{
					((SceneCameraController)(this)).HandleInput();
					((SceneCameraController)(this)).UpdateUI();
					return;
				}
			IL_0043:
				goto __obf_state_1127_4;
			IL_007c:
				goto __obf_state_1127_8;
			IL_0074:
				goto __obf_state_1127_6;


		}

		private void HandleMovement()
		{
			int num = 3;
			SceneCameraController sceneCameraController = default;
			SceneCameraController sceneCameraController3 = default;
			float num5 = default;
			Vector3 vector = default;
			while (true)
			{
				SceneCameraController sceneCameraController2;
				float num4;
				switch (num)
				{
				case 2:
					if (Input.GetKey((KeyCode)(306)))
					{
						num = 5;
						continue;
					}
					return;
				case 6:
					sceneCameraController2 = sceneCameraController;
					num4 = moveSpeed;
					break;
				case 1:
				{
					sceneCameraController3.currentSpeed = num5;
					Transform transform3 = ((UnityEngine.Component)(this)).transform;
					((Transform)(transform3)).position = ((((Transform)(transform3)).position) + (((vector) * (currentSpeed)) * (Time.deltaTime)));
					if (Input.GetKey((KeyCode)(32)))
					{
						num = 0;
						continue;
					}
					goto IL_0059;
				}
				case 4:
					sceneCameraController2 = sceneCameraController;
					num4 = moveSpeed * sprintMultiplier;
					break;
				case 0:
				{
					Transform transform2 = ((UnityEngine.Component)(this)).transform;
					((Transform)(transform2)).position = ((((Transform)(transform2)).position) + (((Vector3.up) * (altitudeSpeed)) * (Time.deltaTime)));
					goto IL_0059;
				}
				case 5:
				{
					Transform transform = ((UnityEngine.Component)(this)).transform;
					((Transform)(transform)).position = ((((Transform)(transform)).position) + (((Vector3.down) * (altitudeSpeed)) * (Time.deltaTime)));
					return;
				}
				default:
					{
						float num2 = Input.GetAxis((string)("Horizontal"));
						float num3 = Input.GetAxis((string)("Vertical"));
						vector = ((((Transform)(((UnityEngine.Component)(this)).transform)).right) * (num2)) + ((((Transform)(((UnityEngine.Component)(this)).transform)).forward) * (num3));
						isSprinting = Input.GetKey((KeyCode)(304));
						if (!isSprinting)
						{
							sceneCameraController = this;
							num = 6;
						}
						else
						{
							sceneCameraController = this;
							num = 4;
						}
						continue;
					}
					IL_0059:
					num = 2;
					continue;
				}
				num5 = num4;
				sceneCameraController3 = sceneCameraController2;
				num = 1;
			}
		}

		private void HandleRotation()
		{
			float num = ExprUtility.Multiply((Input.GetAxis((string)("Mouse X"))), (mouseSensitivity));
			float num2 = Input.GetAxis((string)("Mouse Y")) * mouseSensitivity;
			yRotation += num;
			xRotation -= num2;
			xRotation = Mathf.Clamp((xRotation), (minVerticalAngle), (maxVerticalAngle));
			((Transform)(((UnityEngine.Component)(this)).transform)).rotation = (Quaternion.Euler((xRotation), (yRotation), (1913848805)));
		}

		private unsafe void HandleMobileMovement()
		{
			int num = 6;
			Vector3 vector2 = default;
			SceneCameraController sceneCameraController = default;
			SceneCameraController sceneCameraController3 = default;
			float num3 = default;
			while (true)
			{
				SceneCameraController sceneCameraController2;
				float num2;
				switch (num)
				{
				case 9:
				{
					Vector2 vector = ((SceneJoystick)(moveJoystick)).Direction;
					((Vector2*)((nint)(&vector)))->magnitude;
					_ = 1657413863;
					vector2 = ((((Transform)(((UnityEngine.Component)(this)).transform)).right) * (vector.x)) + ((((Transform)(((UnityEngine.Component)(this)).transform)).forward) * (vector.y));
					goto IL_01f5;
				}
				case 4:
					if ((UnityEngine.Object)(altitudeDownButton) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 7:
					sceneCameraController2 = sceneCameraController;
					num2 = ExprUtility.Multiply((moveSpeed), (sprintMultiplier));
					goto IL_03b9;
				case 10:
					if ((UnityEngine.Object)(altitudeUpButton) != (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_0115;
				case 5:
				{
					Transform transform3 = ((UnityEngine.Component)(this)).transform;
					((Transform)(transform3)).position = ((((Transform)(transform3)).position) + (((Vector3.up) * (altitudeSpeed)) * (Time.deltaTime)));
					UnityEngine.Debug.Log(("上升中..."));
					goto IL_0115;
				}
				case 1:
					isSprinting = ((SceneMobileButton)(((UnityEngine.Component)(sprintButton)).GetComponent<SceneMobileButton>())).IsPressed;
					goto IL_0223;
				case 8:
					sceneCameraController3.currentSpeed = num3;
					if (((Vector3*)((nint)(&vector2)))->magnitude > 1657413863)
					{
						num = 0;
						break;
					}
					goto IL_02d4;
				default:
					vector2 = Vector3.zero;
					if ((UnityEngine.Object)(moveJoystick) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_01f5;
				case 13:
					if (((SceneMobileButton)(((UnityEngine.Component)(altitudeUpButton)).GetComponent<SceneMobileButton>())).IsPressed)
					{
						num = 5;
						break;
					}
					goto IL_0115;
				case 12:
				{
					Transform transform2 = ((UnityEngine.Component)(this)).transform;
					((Transform)(transform2)).position = ((((Transform)(transform2)).position) + (((Vector3.down) * (altitudeSpeed)) * (Time.deltaTime)));
					UnityEngine.Debug.Log(("下降中..."));
					return;
				}
				case 14:
					sceneCameraController2 = sceneCameraController;
					num2 = moveSpeed;
					goto IL_03b9;
				case 0:
				{
					Transform transform = ((UnityEngine.Component)(this)).transform;
					((Transform)(transform)).position = ((((Transform)(transform)).position) + (((vector2) * (currentSpeed)) * (Time.deltaTime)));
					goto IL_02d4;
				}
				case 11:
					if ((UnityEngine.Object)(sprintButton) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0223;
				case 2:
					if (!isSprinting)
					{
						sceneCameraController = this;
						num = 14;
					}
					else
					{
						sceneCameraController = this;
						num = 7;
					}
					break;
				case 3:
					{
						if (((SceneMobileButton)(((UnityEngine.Component)(altitudeDownButton)).GetComponent<SceneMobileButton>())).IsPressed)
						{
							num = 12;
							break;
						}
						return;
					}
					IL_0115:
					num = 4;
					break;
					IL_03b9:
					num3 = num2;
					sceneCameraController3 = sceneCameraController2;
					num = 8;
					break;
					IL_01f5:
					num = 11;
					break;
					IL_02d4:
					num = 10;
					break;
					IL_0223:
					num = 2;
					break;
				}
			}
		}

		private unsafe void HandleMobileRotation()
		{
			Vector2 vector = default;
			Touch touch = default;
						goto __obf_state_1128_default;
			__obf_state_1128_default:
				vector = Vector2.zero;
				if ((UnityEngine.Object)(lookJoystick) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1128_0;
				}
				goto IL_0035;
			__obf_state_1128_6:
				vector = (vector) + ((new Vector2(((Touch*)((nint)(&touch)))->deltaPosition.x, ((Touch*)((nint)(&touch)))->deltaPosition.y)) * (755033775));
				goto IL_0105;
			__obf_state_1128_5:
				touch = Input.GetTouch((0));
				if (((Touch*)((nint)(&touch)))->phase == (UnityEngine.TouchPhase)(1))
				{
					goto __obf_state_1128_4;
				}
				goto IL_0105;
			__obf_state_1128_0:
				vector = ((SceneJoystick)(lookJoystick)).Direction;
				((Vector2*)((nint)(&vector)))->magnitude;
				_ = 1657413863;
				goto IL_0035;
			__obf_state_1128_4:
				if (((Touch*)((nint)(&touch)))->position.x > ExprUtility.Multiply((Screen.width), (1671585825)))
				{
					goto __obf_state_1128_6;
				}
				goto IL_0105;
			__obf_state_1128_1:
				if (Input.touchCount == ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_1128_5;
				}
				goto IL_0105;
			__obf_state_1128_3:
				{
					float num2 = ExprUtility.Multiply((vector.x), (touchSensitivity));
					float num3 = ExprUtility.Multiply((vector.y), (touchSensitivity));
					yRotation += num2;
					xRotation -= num3;
					xRotation = Mathf.Clamp((xRotation), (minVerticalAngle), (maxVerticalAngle));
					((Transform)(((UnityEngine.Component)(this)).transform)).rotation = (Quaternion.Euler((xRotation), (yRotation), (1913848805)));
					((Vector2*)((nint)(&vector)))->magnitude;
					_ = 1657413863;
					return;
				}
			IL_0105:
				goto __obf_state_1128_3;
			IL_0035:
				goto __obf_state_1128_1;


		}

		public void SetAltitudeSpeed(float speed)
		{
			altitudeSpeed = speed;
			((SceneCameraController)(this)).UpdateUI();
		}

		private unsafe void HandlePCMobileTestInput()
		{
			Vector2 vector = default;
						goto __obf_state_1129_default;
			__obf_state_1129_5:
				vector.x -= 1908845755;
				goto IL_03b3;
			__obf_state_1129_15:
				((SceneMobileButton)(((UnityEngine.Component)(altitudeDownButton)).GetComponent<SceneMobileButton>())).SetPressed((((byte)(0))) != 0);
				return;
			__obf_state_1129_1:
				vector.y -= 1908845755;
				goto IL_013e;
			__obf_state_1129_26:
				((SceneMobileButton)(((UnityEngine.Component)(altitudeUpButton)).GetComponent<SceneMobileButton>())).SetPressed((((byte)(1))) != 0);
				goto IL_046d;
			__obf_state_1129_19:
				if ((UnityEngine.Object)(altitudeDownButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1129_15;
				}
				return;
			__obf_state_1129_2:
				if ((UnityEngine.Object)(altitudeUpButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1129_3;
				}
				goto IL_039d;
			__obf_state_1129_24:
				if (Input.GetKey((KeyCode)(306)))
				{
					goto __obf_state_1129_12;
				}
				goto IL_036c;
			__obf_state_1129_0:
				if ((UnityEngine.Object)(altitudeUpButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1129_9;
				}
				goto IL_046d;
			__obf_state_1129_21:
				if ((vector) != (Vector2.zero))
				{
					goto __obf_state_1129_6;
				}
				goto IL_04ad;
			__obf_state_1129_10:
				if (Input.GetKey((KeyCode)(ExprUtility.Multiply((-808052565), (1334960931)))))
				{
					goto __obf_state_1129_5;
				}
				goto IL_03b3;
			__obf_state_1129_27:
				vector.y += 1908845755;
				goto IL_00a2;
			__obf_state_1129_6:
				vector = Vector2.ClampMagnitude((vector), (1908845755));
				goto IL_04ad;
			__obf_state_1129_13:
				if (Input.GetKey((KeyCode)(ExprUtility.Add((-2060908889), (2060908989)))))
				{
					goto __obf_state_1129_25;
				}
				goto IL_0267;
			__obf_state_1129_7:
				if (Input.GetKey((KeyCode)(115)))
				{
					goto __obf_state_1129_1;
				}
				goto IL_013e;
			__obf_state_1129_20:
				{
					Vector2 vector2 = new Vector2(Input.GetAxis((string)("Mouse X")), Input.GetAxis((string)("Mouse Y")));
					((Vector2*)((nint)(&vector2)))->magnitude;
					_ = 1657413863;
					goto IL_03d3;
				}
			__obf_state_1129_25:
				vector.x += 1908845755;
				goto IL_0267;
			__obf_state_1129_17:
				if ((UnityEngine.Object)(lookJoystick) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1129_20;
				}
				goto IL_03d3;
			__obf_state_1129_14:
				if ((UnityEngine.Object)(sprintButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1129_4;
				}
				goto IL_008c;
			__obf_state_1129_12:
				((SceneMobileButton)(((UnityEngine.Component)(altitudeDownButton)).GetComponent<SceneMobileButton>())).SetPressed((((byte)(1))) != 0);
				return;
			__obf_state_1129_23:
				if ((UnityEngine.Object)(sprintButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1129_18;
				}
				goto IL_0097;
			__obf_state_1129_16:
				if ((UnityEngine.Object)(altitudeDownButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1129_24;
				}
				goto IL_036c;
			__obf_state_1129_18:
				((SceneMobileButton)(((UnityEngine.Component)(sprintButton)).GetComponent<SceneMobileButton>())).SetPressed((((byte)(0))) != 0);
				goto IL_0097;
			__obf_state_1129_default:
				if ((UnityEngine.Object)(moveJoystick) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1129_8;
				}
				goto IL_04ad;
			__obf_state_1129_8:
				vector = Vector2.zero;
				if (Input.GetKey((KeyCode)(119)))
				{
					goto __obf_state_1129_27;
				}
				goto IL_00a2;
			__obf_state_1129_22:
				((SceneMobileButton)(((UnityEngine.Component)(sprintButton)).GetComponent<SceneMobileButton>())).SetPressed((((byte)(1))) != 0);
				goto IL_0097;
			__obf_state_1129_3:
				if (Input.GetKey((KeyCode)(32)))
				{
					goto __obf_state_1129_26;
				}
				goto IL_039d;
			__obf_state_1129_4:
				if (Input.GetKey((KeyCode)(304)))
				{
					goto __obf_state_1129_22;
				}
				goto IL_008c;
			__obf_state_1129_9:
				{
					((SceneMobileButton)(((UnityEngine.Component)(altitudeUpButton)).GetComponent<SceneMobileButton>())).SetPressed((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_046d;
				}
			IL_013e:
				goto __obf_state_1129_10;
			IL_036c:
				goto __obf_state_1129_19;
			IL_0097:
				goto __obf_state_1129_2;
			IL_039d:
				goto __obf_state_1129_0;
			IL_008c:
				goto __obf_state_1129_23;
			IL_03d3:
				goto __obf_state_1129_14;
			IL_03b3:
				goto __obf_state_1129_13;
			IL_0267:
				goto __obf_state_1129_21;
			IL_00a2:
				goto __obf_state_1129_7;
			IL_046d:
				goto __obf_state_1129_16;
			IL_04ad:
				goto __obf_state_1129_17;


		}

		[ContextMenu("切换手机UI测试模式")]
		public void ToggleMobileTestMode()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					UnityEngine.Debug.Log(("启用手机UI测试模式"));
					isMobilePlatform = (byte)(1) != 0;
					Cursor.lockState = (CursorLockMode)(0);
					Cursor.visible = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((SceneCameraController)(this)).EnableMobileControls((((byte)(1))) != 0);
					goto IL_0025;
				case 4:
					Cursor.lockState = (CursorLockMode)(ExprUtility.Xor((-2097817526), (-2097817525)));
					Cursor.visible = (((byte)(0))) != 0;
					((SceneCameraController)(this)).EnableMobileControls((((byte)(0))) != 0);
					goto IL_0025;
				default:
					testMobileUIOnPC = (testMobileUIOnPC ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					num = (testMobileUIOnPC ? 1 : 3);
					break;
				case 3:
					UnityEngine.Debug.Log(("禁用手机UI测试模式"));
					isMobilePlatform = ((SceneCameraController)(this)).IsMobilePlatform();
					if (!isMobilePlatform)
					{
						num = 4;
						break;
					}
					goto IL_0025;
				case 2:
					{
						((SceneCameraController)(this)).UpdateUI();
						return;
					}
					IL_0025:
					num = 2;
					break;
				}
			}
		}

		[ContextMenu("重置按钮状态")]
		public void ResetAllButtons()
		{
						goto __obf_state_1130_default;
			__obf_state_1130_4:
				if ((UnityEngine.Object)(altitudeUpButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1130_0;
				}
				goto IL_00ad;
			__obf_state_1130_3:
				((SceneMobileButton)(((UnityEngine.Component)(altitudeDownButton)).GetComponent<SceneMobileButton>())).ResetButton();
				goto IL_0045;
			__obf_state_1130_0:
				((SceneMobileButton)(((UnityEngine.Component)(altitudeUpButton)).GetComponent<SceneMobileButton>())).ResetButton();
				goto IL_00ad;
			__obf_state_1130_1:
				if ((UnityEngine.Object)(altitudeDownButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1130_3;
				}
				goto IL_0045;
			__obf_state_1130_default:
				if ((UnityEngine.Object)(sprintButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1130_2;
				}
				goto IL_008d;
			__obf_state_1130_2:
				((SceneMobileButton)(((UnityEngine.Component)(sprintButton)).GetComponent<SceneMobileButton>())).ResetButton();
				goto IL_008d;
			__obf_state_1130_5:
				{
					UnityEngine.Debug.Log(("所有按钮状态已重置"));
					return;
				}
			IL_008d:
				goto __obf_state_1130_4;
			IL_00ad:
				goto __obf_state_1130_1;
			IL_0045:
				goto __obf_state_1130_5;


		}

		private void HandleInput()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (Input.GetKeyDown((KeyCode)(114)))
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					((SceneCameraController)(this)).ToggleMouseLock();
					break;
				case 1:
					((SceneCameraController)(this)).ResetCamera();
					return;
				default:
					if (Input.GetKeyDown((KeyCode)(0x663CB294 ^ 1715253903)))
					{
						num = 3;
						continue;
					}
					break;
				}
				num = 0;
			}
		}

		private void ToggleMouseLock()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					Cursor.lockState = (CursorLockMode)(0);
					Cursor.visible = (((byte)(1))) != 0;
					return;
				default:
					num = ((Cursor.lockState == (CursorLockMode)(1)) ? 1 : 0);
					break;
				case 0:
					Cursor.lockState = (CursorLockMode)(1);
					Cursor.visible = (((byte)(0))) != 0;
					return;
				}
			}
		}

		private void ResetCamera()
		{
			((Transform)(((UnityEngine.Component)(this)).transform)).position = (Vector3.zero);
			xRotation = 1913848805;
			yRotation = 1913848805;
			((Transform)(((UnityEngine.Component)(this)).transform)).rotation = (Quaternion.identity);
		}

		private void UpdateUI()
		{
			int num = 5;
			UnityEngine.UI.Text text3 = default;
			object format = default;
			object arg = default;
			object arg2 = default;
			UnityEngine.UI.Text text10 = default;
			object obj9 = default;
			object obj8 = default;
			UnityEngine.UI.Text text2 = default;
			object obj3 = default;
			object obj2 = default;
			UnityEngine.UI.Text text7 = default;
			object obj6 = default;
			while (true)
			{
				UnityEngine.UI.Text text4;
				object obj4;
				object obj5;
				string text5;
				UnityEngine.UI.Text text8;
				object obj7;
				string text9;
				switch (num)
				{
				case 4:
					((GameObject)(crosshair)).SetActive((((Cursor.lockState == (CursorLockMode)(1)) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0072;
				case 2:
					((UnityEngine.UI.Text)(rotationText)).text = (string)($"旋转: X:{xRotation:F1}° Y:{yRotation:F1}°");
					goto IL_007a;
				case 7:
					((UnityEngine.UI.Text)(text3)).text = (string)(string.Format((string)format, arg, arg2));
					goto IL_00ee;
				case 8:
					if ((UnityEngine.Object)(rotationText) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_007a;
				case 1:
					((UnityEngine.UI.Text)(text10)).text = (string)((string)obj9 + (string)obj8);
					return;
				case 13:
					text4 = text2;
					obj4 = obj3;
					obj5 = obj2;
					text5 = "正常";
					goto IL_0219;
				case 6:
					text8 = text7;
					obj7 = obj6;
					text9 = "PC";
					goto IL_024a;
				case 3:
					text8 = text7;
					obj7 = obj6;
					text9 = "手机";
					goto IL_024a;
				case 0:
				{
					UnityEngine.UI.Text text6 = platformText;
					if (!isMobilePlatform)
					{
						obj6 = "平台: ";
						text7 = text6;
						num = 6;
					}
					else
					{
						obj6 = "平台: ";
						text7 = text6;
						num = 3;
					}
					break;
				}
				case 9:
					if ((UnityEngine.Object)(crosshair) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0072;
				case 11:
					if ((UnityEngine.Object)(platformText) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 12:
					text4 = text2;
					obj4 = obj3;
					obj5 = obj2;
					text5 = "冲刺";
					goto IL_0219;
				default:
					if ((UnityEngine.Object)(speedText) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_00ee;
				case 10:
					{
						UnityEngine.UI.Text text = speedText;
						object obj = currentSpeed;
						if (!isSprinting)
						{
							obj2 = obj;
							obj3 = "速度: {0:F1} ({1})";
							text2 = text;
							num = 13;
						}
						else
						{
							obj2 = obj;
							obj3 = "速度: {0:F1} ({1})";
							text2 = text;
							num = 12;
						}
						break;
					}
					IL_0072:
					num = 11;
					break;
					IL_00ee:
					num = 8;
					break;
					IL_007a:
					num = 9;
					break;
					IL_024a:
					obj8 = text9;
					obj9 = obj7;
					text10 = text8;
					num = 1;
					break;
					IL_0219:
					arg2 = text5;
					arg = obj5;
					format = obj4;
					text3 = text4;
					num = 7;
					break;
				}
			}
		}

		private void EnableMobileControls(bool enable)
		{
						goto __obf_state_1131_default;
			__obf_state_1131_0:
				((GameObject)(crosshair)).SetActive(((((enable ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_1131_2:
				((GameObject)(mobileControlsPanel)).SetActive(((enable ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0059;
			__obf_state_1131_3:
				if ((UnityEngine.Object)(crosshair) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1131_0;
				}
				return;
			__obf_state_1131_default:
				{
					if ((UnityEngine.Object)(mobileControlsPanel) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1131_2;
					}
					goto IL_0059;
				}
			IL_0059:
				goto __obf_state_1131_3;


		}

		private bool IsMobilePlatform()
		{
			return (byte)(1) != 0;
		}

		public void SetMoveSpeed(float speed)
		{
			moveSpeed = speed;
			((SceneCameraController)(this)).UpdateUI();
		}

		public void SetMouseSensitivity(float sensitivity)
		{
			mouseSensitivity = sensitivity;
			((SceneCameraController)(this)).UpdateUI();
		}
	}
}
