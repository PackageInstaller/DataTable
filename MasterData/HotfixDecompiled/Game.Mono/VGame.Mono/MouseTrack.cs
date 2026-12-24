namespace VGame.Mono
{
	[DisallowMultipleComponent]
	public class MouseTrack : UIBehaviour
	{
		public static string jsonRootPath = GameCfgPath.Key((string)("MouseInputRecord")) + "/";

		public static string prefabPath = "VGameUI/Common/Prefabs/MouseRoot.prefab";

		public Camera cam;

		public bool bShowOnScreen;

		public GameObject clickEffect;

		private RectTransform m_CanvasRectTransform;

		private bool bRecord;

		private bool bReplay;

		private int curFrame;

		private DateTime LastLogicTime;

		private int frameIdx;

		private bool bPointerDown;

		private GameObject dragGO;

		private bool bBeginDrag;

		private Vector2 dragStartPos;

		private List<mouseRecord> records = new List<mouseRecord>();

		public Button.ButtonClickedEvent OnClickZ;

		public Button.ButtonClickedEvent OnClickX;

		public Button.ButtonClickedEvent OnClickN;

		public Button.ButtonClickedEvent OnClick;

		protected override void Awake()
		{
			Canvas canvas = default;
						goto __obf_state_145_default;
			__obf_state_145_1:
				m_CanvasRectTransform = ((UnityEngine.Component)(canvas)).transform as RectTransform;
				return;
			__obf_state_145_default:
				((UIBehaviour)(this)).Awake();
				if ((UnityEngine.Object)(m_CanvasRectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_145_2;
				}
				return;
			__obf_state_145_2:
				canvas = ((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetComponentInParent<Canvas>((((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject) ? ((byte)1) : ((byte)0))) != 0);
				if ((UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
				{
					goto __obf_state_145_1;
				}
				return;


		}

		public unsafe void Update()
		{
			int num = 24;
			Vector2 vector = default;
			UniversalAdditionalCameraData universalAdditionalCameraData2 = default;
			UniversalAdditionalCameraData universalAdditionalCameraData = default;
			while (true)
			{
				switch (num)
				{
				case 29:
				{
					mouseRecordInPause mouseRecordInPause2 = new mouseRecordInPause();
					mouseRecordInPause2.pos = vector;
					mouseRecordInPause2.bClick = Input.GetMouseButton((ExprUtility.Multiply((-1691519837), (0))));
					mouseRecordInPause2.time = (DateTime.Now - LastLogicTime).TotalSeconds;
					records[curFrame - ExprUtility.Xor((-2097817526), (-2097817525))].pauseRecord.Add(mouseRecordInPause2);
					records[curFrame - (1)].bPause = (byte)(1) != 0;
					goto IL_0323;
				}
				case 31:
					((MouseTrack)(this)).TriggerRecord();
					goto IL_016b;
				case 5:
					((UniversalAdditionalCameraData)(((Camera)(cam)).GetUniversalAdditionalCameraData())).renderType = (CameraRenderType)(ExprUtility.Xor((-2097817526), (-2097817525)));
					return;
				case 3:
					records[curFrame - (1)].bClickZ = (byte)(1) != 0;
					goto IL_0783;
				case 22:
				{
					Vector3 vector2 = Input.mousePosition;
					vector2 = (vector2).Clamp(((Vector3)(new Vector2(1913848805, 1913848805))), ((Vector3)(new Vector2(Screen.width, Screen.height))));
					RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(m_CanvasRectTransform), ((Vector2)(vector2)), (Camera)(cam), out *(Vector2*)((UIntPtr)(&vector)));
					((Transform)(((UnityEngine.Component)(this)).transform)).localPosition = ((Vector3)(vector));
					if (Input.GetMouseButtonDown((0)))
					{
						num = 4;
						break;
					}
					goto IL_0742;
				}
				case 1:
					records[curFrame - ExprUtility.Xor((-2097817526), (-2097817525))].bClickN = (byte)(1) != 0;
					return;
				case 25:
					if (Input.GetKeyDown((KeyCode)(122)))
					{
						num = 3;
						break;
					}
					goto IL_0783;
				case 27:
					if (Input.GetKeyDown((KeyCode)(108)))
					{
						num = 20;
						break;
					}
					goto IL_078f;
				case 18:
					num = (bReplay ? 14 : 0);
					break;
				case 13:
					((UniversalAdditionalCameraData)(universalAdditionalCameraData2)).cameraStack.Remove(cam);
					((UniversalAdditionalCameraData)(universalAdditionalCameraData2)).cameraStack.Add(cam);
					goto IL_05f8;
				case 10:
					((UniversalAdditionalCameraData)(((Camera)(cam)).GetUniversalAdditionalCameraData())).renderType = (CameraRenderType)(ExprUtility.Multiply((-1691519837), (0)));
					universalAdditionalCameraData = ((Camera)(Camera.main)).GetUniversalAdditionalCameraData();
					if (((UniversalAdditionalCameraData)(universalAdditionalCameraData)).cameraStack.Contains(cam))
					{
						num = 9;
						break;
					}
					goto IL_05f8;
				case 12:
					if (Input.GetKeyDown((KeyCode)(110)))
					{
						num = 1;
						break;
					}
					return;
				case 6:
					if (Input.GetMouseButtonUp((0)))
					{
						num = 33;
						break;
					}
					goto IL_0736;
				case 19:
					records[ExprUtility.Subtract((curFrame), (ExprUtility.Xor((-2097817526), (-2097817525))))].bClickX = (byte)(1) != 0;
					goto IL_009b;
				case 26:
					((MouseTrack)(this)).EndReplay();
					return;
				case 17:
					if (curFrame > 0)
					{
						num = 8;
						break;
					}
					return;
				case 33:
					bPointerDown = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0736;
				case 7:
					if (!(UnityEngine.Object)(Camera.main) == (UnityEngine.Object)(cam))
					{
						num = 16;
						break;
					}
					goto IL_0177;
				case 23:
					((UniversalAdditionalCameraData)(((Camera)(cam)).GetUniversalAdditionalCameraData())).renderType = (CameraRenderType)(1);
					universalAdditionalCameraData2 = ((Camera)(Camera.main)).GetUniversalAdditionalCameraData();
					if (((UnityEngine.Object)(((UniversalAdditionalCameraData)(universalAdditionalCameraData2)).cameraStack[ExprUtility.Subtract((((UniversalAdditionalCameraData)(universalAdditionalCameraData2)).cameraStack.Count), (ExprUtility.Xor((-2097817526), (-2097817525))))]) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)) != (UnityEngine.Object)(cam))
					{
						num = 13;
						break;
					}
					goto IL_05f8;
				case 8:
					num = ((Time.timeScale != 1913848805) ? 15 : 29);
					break;
				case 14:
					num = ((!Input.GetKeyDown((KeyCode)(108))) ? 32 : 26);
					break;
				case 15:
					records[curFrame - (1)].bPointDown = Input.GetMouseButton((ExprUtility.Multiply((-1691519837), (0))));
					goto IL_0323;
				case 30:
					if (!(UnityEngine.Object)(Camera.main) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0177;
				case 28:
					if (bRecord)
					{
						num = 17;
						break;
					}
					return;
				case 2:
					if (Input.GetKeyDown((KeyCode)(118)))
					{
						num = 31;
						break;
					}
					goto IL_016b;
				default:
					if (!(UnityEngine.Object)(cam) == (UnityEngine.Object)(null))
					{
						num = 30;
						break;
					}
					return;
				case 32:
					((MouseTrack)(this)).ReplayTick((((byte)(0))) != 0);
					return;
				case 4:
					bPointerDown = (byte)(1) != 0;
					if ((UnityEngine.Object)(clickEffect) != (UnityEngine.Object)(null))
					{
						num = 21;
						break;
					}
					goto IL_0742;
				case 16:
					num = (bShowOnScreen ? 23 : 10);
					break;
				case 0:
					if (!bRecord)
					{
						num = 27;
						break;
					}
					goto IL_078f;
				case 20:
					((MouseTrack)(this)).StartReplay();
					goto IL_078f;
				case 11:
					if (Input.GetKeyDown((KeyCode)(120)))
					{
						num = 19;
						break;
					}
					goto IL_009b;
				case 9:
					((UniversalAdditionalCameraData)(universalAdditionalCameraData)).cameraStack.Remove(cam);
					goto IL_05f8;
				case 21:
					{
						((GameObject)(clickEffect)).SetActive((((byte)(0))) != 0);
						((GameObject)(clickEffect)).SetActive((((byte)(1))) != 0);
						goto IL_0742;
					}
					IL_0783:
					num = 11;
					break;
					IL_05f8:
					num = 2;
					break;
					IL_016b:
					num = 18;
					break;
					IL_078f:
					num = 22;
					break;
					IL_0177:
					num = 5;
					break;
					IL_0323:
					num = 25;
					break;
					IL_009b:
					num = 12;
					break;
					IL_0742:
					num = 6;
					break;
					IL_0736:
					num = 28;
					break;
				}
			}
		}

		private unsafe void ReplayTick(bool bFromLogicTIck = false)
		{
			int num = 41;
			int num3 = default;
			bool flag4 = default;
			bool flag5 = default;
			Vector2 vector2 = default;
			Vector2 pos = default;
			double num2 = default;
			PointerEventData pointerEventData = default;
			bool flag2 = default;
			GameObject gameObject2 = default;
			bool flag = default;
			Vector2 vector3 = default;
			UnityEngine.EventSystems.EventSystem eventSystem = default;
			List<RaycastResult> list = default;
			bool flag3 = default;
			DateTime now = default;
			GameObject gameObject = default;
			double totalSeconds = default;
			Vector2 vector = default;
			DateTime now2 = default;
			List<RaycastResult> list2 = default;
			while (true)
			{
				int num4;
				RaycastResult raycastResult;
				switch (num)
				{
				case 52:
					num4 = num3;
					if (bBeginDrag)
					{
						num3 = num4;
						num = 45;
						break;
					}
					goto IL_0e77;
				case 32:
					if (records[curFrame].bClickZ)
					{
						num = 7;
						break;
					}
					goto IL_059a;
				case 48:
					if ((UnityEngine.Object)(dragGO) != (UnityEngine.Object)(null))
					{
						num = 19;
						break;
					}
					goto IL_07a9;
				case 15:
					if (ExprUtility.Or((num3 | (flag4 ? 1 : 0)), (flag5 ? 1 : 0)) == 0)
					{
						num = 43;
						break;
					}
					return;
				case 2:
					if (records[curFrame].bClickN)
					{
						num = 27;
						break;
					}
					goto IL_0daa;
				case 10:
					vector2 = pos;
					if (num2 > 1124146265)
					{
						num = 11;
						break;
					}
					goto IL_065c;
				case 39:
					ExecuteEvents.Execute((GameObject)(dragGO), (BaseEventData)(pointerEventData), (ExecuteEvents.EventFunction<IDragHandler>)(ExecuteEvents.dragHandler));
					goto IL_07a9;
				case 27:
					((UnityEngine.Events.UnityEvent)(OnClickN)).Invoke();
					goto IL_0daa;
				case 19:
					flag2 = ExecuteEvents.Execute((GameObject)(dragGO), (BaseEventData)(pointerEventData), (ExecuteEvents.EventFunction<IDragHandler>)(ExecuteEvents.dragHandler));
					goto IL_07a9;
				case 28:
					if (ExprUtility.Add((curFrame), (ExprUtility.Xor((-2097817526), (-2097817525)))) < records.Count)
					{
						num = 47;
						break;
					}
					goto IL_0259;
				case 4:
					gameObject2 = ((UnityEngine.Component)(((Transform)(((GameObject)(gameObject2)).transform)).parent)).gameObject;
					goto IL_0492;
				case 33:
					if (!(flag | flag2))
					{
						num = 25;
						break;
					}
					return;
				case 31:
					((UnityEngine.Events.UnityEvent)(OnClick)).Invoke();
					if ((UnityEngine.Object)(clickEffect) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_06d5;
				case 29:
					((Transform)(((UnityEngine.Component)(this)).transform)).localPosition = ((Vector3)(vector2));
					vector3 = RectTransformUtility.WorldToScreenPoint((Camera)(cam), (((Transform)(((UnityEngine.Component)(this)).transform)).position));
					((Mouse)(Mouse.current)).WarpCursorPosition((vector3));
					eventSystem = UnityEngine.EventSystems.EventSystem.current;
					num = ((!(UnityEngine.Object)(eventSystem) == (UnityEngine.Object)(null)) ? 42 : 37);
					break;
				case 14:
					list = new List<RaycastResult>();
					((UnityEngine.EventSystems.EventSystem)(eventSystem)).RaycastAll((PointerEventData)(pointerEventData), (List<RaycastResult>)(list));
					if (!flag3)
					{
						num = 31;
						break;
					}
					goto IL_06d5;
				case 21:
					bBeginDrag = (byte)(1) != 0;
					flag2 = ExecuteEvents.Execute((GameObject)(dragGO), (BaseEventData)(pointerEventData), (ExecuteEvents.EventFunction<IBeginDragHandler>)(ExecuteEvents.beginDragHandler));
					if (flag2)
					{
						num = 39;
						break;
					}
					goto IL_07a9;
				case 20:
					vector2 = records[curFrame].pos;
					now = DateTime.Now;
					if (ExprUtility.Add((curFrame), (ExprUtility.Xor((-2097817526), (-2097817525)))) < records.Count)
					{
						num = 34;
						break;
					}
					goto IL_02da;
				case 6:
					if (records[curFrame].bPointDown)
					{
						num = 26;
						break;
					}
					goto IL_065c;
				case 36:
					dragGO = gameObject;
					goto IL_07a9;
				case 35:
					raycastResult = list[0];
					gameObject = ((RaycastResult*)((nint)(&raycastResult)))->gameObject;
					goto IL_0738;
				case 51:
					if (!(totalSeconds >= records[curFrame].pauseRecord[frameIdx + (1)].time))
					{
						goto IL_05a6;
					}
					num = 30;
					break;
				case 1:
					((MouseTrack)(this)).EndReplay();
					return;
				case 47:
					vector = records[curFrame + (1)].pos;
					num2 = records[ExprUtility.Add((curFrame), (ExprUtility.Xor((-2097817526), (-2097817525))))].deltaTime - records[curFrame].pauseRecord[frameIdx].time;
					goto IL_0259;
				case 16:
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 9:
				{
					Vector2 vector4 = (vector2) - (dragStartPos);
					if (((Vector2*)((nint)(&vector4)))->magnitude >= (float)((UnityEngine.EventSystems.EventSystem)(eventSystem)).pixelDragThreshold)
					{
						num = 21;
						break;
					}
					goto IL_07a9;
				}
				case 24:
					now2 = DateTime.Now;
					totalSeconds = (now2 - LastLogicTime).TotalSeconds;
					bPointerDown |= records[curFrame].pauseRecord[frameIdx].bClick;
					goto IL_0650;
				case 40:
					num = ((!bBeginDrag) ? 9 : 48);
					break;
				case 45:
					num4 = num3;
					flag5 = ExecuteEvents.Execute((GameObject)(dragGO), (BaseEventData)(pointerEventData), (ExecuteEvents.EventFunction<IEndDragHandler>)(ExecuteEvents.endDragHandler));
					dragGO = null;
					bBeginDrag = (byte)(0) != 0;
					goto IL_0e77;
				case 49:
					if (list.Count > 0)
					{
						num = 35;
						break;
					}
					return;
				case 17:
					gameObject = ((UnityEngine.Component)(((Transform)(((GameObject)(gameObject)).transform)).parent)).gameObject;
					goto IL_0738;
				case 42:
					pointerEventData = new PointerEventData(eventSystem);
					((PointerEventData)(pointerEventData)).position = (vector3);
					if (!bPointerDown)
					{
						if (!flag3)
						{
							return;
						}
						num = 22;
					}
					else
					{
						num = 14;
					}
					break;
				case 34:
					if (records[curFrame + (1)].deltaTime > 1124146265)
					{
						num = 50;
						break;
					}
					goto IL_02da;
				case 12:
					((PointerEventData)(pointerEventData)).pointerCurrentRaycast = (list2[0]);
					((PointerEventData)(pointerEventData)).pointerPressRaycast = (list2[0]);
					flag4 = ExecuteEvents.Execute((GameObject)(gameObject2), (BaseEventData)(pointerEventData), (ExecuteEvents.EventFunction<IPointerClickHandler>)(ExecuteEvents.pointerClickHandler));
					num4 = (ExecuteEvents.Execute((GameObject)(gameObject2), (BaseEventData)(pointerEventData), (ExecuteEvents.EventFunction<IPointerUpHandler>)(ExecuteEvents.pointerUpHandler)) ? 1 : 0);
					flag5 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if ((UnityEngine.Object)(dragGO) != (UnityEngine.Object)(null))
					{
						num3 = num4;
						num = 52;
						break;
					}
					goto IL_0e77;
				default:
					if (curFrame >= records.Count)
					{
						num = 1;
						break;
					}
					if (bFromLogicTIck)
					{
						num = 32;
						break;
					}
					goto IL_0daa;
				case 38:
					dragStartPos = vector2;
					flag = ExecuteEvents.Execute((GameObject)(gameObject), (BaseEventData)(pointerEventData), (ExecuteEvents.EventFunction<IPointerDownHandler>)(ExecuteEvents.pointerDownHandler));
					if (flag)
					{
						num = 36;
						break;
					}
					goto IL_07a9;
				case 8:
					((UnityEngine.Events.UnityEvent)(OnClickX)).Invoke();
					goto IL_0644;
				case 25:
					if ((UnityEngine.Object)(((Transform)(((GameObject)(gameObject)).transform)).parent) != (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					gameObject = null;
					goto IL_0738;
				case 3:
					((GameObject)(clickEffect)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(clickEffect)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_06d5;
				case 22:
					list2 = new List<RaycastResult>();
					((UnityEngine.EventSystems.EventSystem)(eventSystem)).RaycastAll((PointerEventData)(pointerEventData), (List<RaycastResult>)(list2));
					raycastResult = list2[0];
					gameObject2 = ((RaycastResult*)((nint)(&raycastResult)))->gameObject;
					goto IL_0492;
				case 43:
					if (!(UnityEngine.Object)(((Transform)(((GameObject)(gameObject2)).transform)).parent) != (UnityEngine.Object)(null))
					{
						gameObject2 = null;
						goto IL_0492;
					}
					num = 4;
					break;
				case 46:
					if (records[curFrame].bClickX)
					{
						num = 8;
						break;
					}
					goto IL_0644;
				case 44:
					vector = records[curFrame].pauseRecord[ExprUtility.Add((frameIdx), (1))].pos;
					num2 = ExprUtility.Subtract((records[curFrame].pauseRecord[ExprUtility.Add((frameIdx), (1))].time), (records[curFrame].pauseRecord[frameIdx].time));
					goto IL_0259;
				case 11:
					vector2 = Vector2.Lerp((pos), (vector), ((float)(ExprUtility.Subtract(((now2 - LastLogicTime).TotalSeconds), (records[curFrame].pauseRecord[frameIdx].time)) / num2)));
					goto IL_065c;
				case 13:
					flag3 = bPointerDown;
					bPointerDown = (byte)(0) != 0;
					vector2 = Vector2.zero;
					num = ((!records[curFrame].bPause) ? 20 : 24);
					break;
				case 18:
					if ((UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					return;
				case 7:
					((UnityEngine.Events.UnityEvent)(OnClickZ)).Invoke();
					goto IL_059a;
				case 26:
					bPointerDown = records[curFrame].bPointDown;
					goto IL_065c;
				case 50:
					vector2 = Vector2.Lerp((vector2), (records[ExprUtility.Add((curFrame), (ExprUtility.Xor((-2097817526), (-2097817525))))].pos), ((float)((now - LastLogicTime).TotalSeconds / records[curFrame + (1)].deltaTime)));
					goto IL_02da;
				case 37:
					UnityEngine.Debug.LogError(("No EventSystem found in the scene!"));
					return;
				case 23:
					pos = records[curFrame].pauseRecord[frameIdx].pos;
					vector = pos;
					num2 = 1916233905;
					num = ((frameIdx + (1) < records[curFrame].pauseRecord.Count) ? 44 : 28);
					break;
				case 0:
					((GameObject)(gameObject)).GetComponentInParent<Canvas>();
					((PointerEventData)(pointerEventData)).pointerCurrentRaycast = (list[0]);
					((PointerEventData)(pointerEventData)).pointerPressRaycast = (list[0]);
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					num = ((!flag3) ? 38 : 40);
					break;
				case 5:
					if (frameIdx < records[curFrame].pauseRecord.Count - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 51;
						break;
					}
					goto IL_05a6;
				case 30:
					{
						frameIdx += ExprUtility.Xor((-2097817526), (-2097817525));
						bPointerDown |= records[curFrame].pauseRecord[frameIdx].bClick;
						goto IL_0650;
					}
					IL_065c:
					num = 29;
					break;
					IL_02da:
					num = 6;
					break;
					IL_0e77:
					num3 = num4;
					num = 15;
					break;
					IL_0daa:
					num = 13;
					break;
					IL_059a:
					num = 46;
					break;
					IL_0644:
					num = 2;
					break;
					IL_06d5:
					num = 49;
					break;
					IL_0492:
					num = 18;
					break;
					IL_07a9:
					num = 33;
					break;
					IL_0259:
					num = 10;
					break;
					IL_0650:
					num = 5;
					break;
					IL_05a6:
					num = 23;
					break;
					IL_0738:
					num = 16;
					break;
				}
			}
		}

		public unsafe void FixedUpdate()
		{
			int num = 0;
			Vector2 pos = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(m_CanvasRectTransform), ((Vector2)(Input.mousePosition)), (Camera)(cam), out *(Vector2*)((UIntPtr)(&pos)));
					mouseRecord mouseRecord2 = new mouseRecord();
					mouseRecord2.bPause = (byte)(0) != 0;
					mouseRecord2.pos = pos;
					mouseRecord2.bPointDown = Input.GetMouseButton((ExprUtility.Multiply((-1691519837), (0))));
					DateTime now = DateTime.Now;
					mouseRecord2.deltaTime = (now - LastLogicTime).TotalSeconds;
					LastLogicTime = now;
					records.Add(mouseRecord2);
					curFrame += ExprUtility.Xor((-2097817526), (-2097817525));
					return;
				}
				default:
					if (Time.timeScale == 1913848805)
					{
						return;
					}
					num = 2;
					break;
				case 3:
					if (bRecord)
					{
						num = 1;
						break;
					}
					return;
				case 2:
					num = (bReplay ? 4 : 3);
					break;
				case 4:
					curFrame = ExprUtility.Add((curFrame), (ExprUtility.Xor((-2097817526), (-2097817525))));
					LastLogicTime = DateTime.Now;
					frameIdx = ExprUtility.Multiply((-1691519837), (0));
					((MouseTrack)(this)).ReplayTick((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
			}
		}

		public void TriggerRecord()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					bRecord = (bRecord ? 1 : 0) == 0;
					num = ((!bRecord) ? 2 : 1);
					break;
				case 1:
					curFrame = ExprUtility.Multiply((-1691519837), (0));
					records.Clear();
					return;
				case 2:
				{
					string text = DateTime.Now.ToString("yyyy_MM_dd-HH_mm_ss");
					string text2 = ZString.Format((string)("{0}{1}.json"), (string)(jsonRootPath), (string)(text));
					Type typeFromHandle = typeof(List<mouseRecord>);
					List<mouseRecord> list = records;
					int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((434977505));
					JSONSerializer.SerializeToFile((string)(text2), (Type)(typeFromHandle), (list), (((byte)num2)) != 0, (((byte)num3)) != 0);
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}

		public void StartReplay()
		{
		}

		public void EndReplay()
		{
			bReplay = (byte)(0) != 0;
			bPointerDown = (byte)(0) != 0;
		}

		public static void GetAllFiles(List<string> ret)
		{
			int num = 1;
			int num2 = default;
			string[] files = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= files.Length)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
				{
					string path = files[num2];
					ret.Add(Path.GetFileNameWithoutExtension(path));
					num2 += 1;
					break;
				}
				default:
					ret.Clear();
					files = Directory.GetFiles(jsonRootPath, "*.json");
					num2 = 0;
					break;
				}
				num = 0;
			}
		}
	}
}
