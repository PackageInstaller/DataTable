namespace VGame.YIUI.Common
{
	public sealed class Item_ExpCard_Record_Slot : Item_ExpCard_Record_SlotBase
	{
		public enum EDropVisual
		{
			Normal,
			Highlight,
			Hover,
			Dimmed
		}

		private const float DragThreshold = 10f;

		private const float LongPressTime = 0.5f;

		private CanvasGroup _canvasGroup;

		private Empty4Raycast _hitArea;

		private ReflectionInheritController _controller;

		private int _bagID = -1;

		private int _slotIndex = -1;

		private string _entryID;

		private bool _hasCard;

		private bool _locked;

		private bool _interactable;

		private bool _dragging;

		private EDropVisual _dropVisual;

		private bool _pointerDown;

		private bool _longPressTriggered;

		private bool _cardDragging;

		private float _pointerDownTime;

		private Vector2 _pressPosition;

		public string EntryID => _entryID;

		private bool CanInteract
		{
			get
			{
								goto __obf_state_1254_default;
				__obf_state_1254_4:
					if (_controller != null)
					{
						goto __obf_state_1254_1;
					}
					goto IL_0054;
				__obf_state_1254_default:
					if (_interactable)
					{
						goto __obf_state_1254_5;
					}
					goto IL_0054;
				__obf_state_1254_5:
					if (_hasCard)
					{
						goto __obf_state_1254_0;
					}
					goto IL_0054;
				__obf_state_1254_1:
					return (((ReflectionInheritController)(_controller)).IsBusy ? 1 : 0) == 0;
				__obf_state_1254_0:
					if (!_locked)
					{
						goto __obf_state_1254_4;
					}
					goto IL_0054;
				__obf_state_1254_3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_0054:
					goto __obf_state_1254_3;


			}
		}

		protected override void Initialize()
		{
			int num = 0;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot = default;
			CanvasGroup canvasGroup = default;
			while (true)
			{
				Item_ExpCard_Record_Slot item_ExpCard_Record_Slot2;
				CanvasGroup canvasGroup2;
				switch (num)
				{
				case 1:
					item_ExpCard_Record_Slot2 = item_ExpCard_Record_Slot;
					canvasGroup2 = ((GameObject)(OwnerGameObject)).AddComponent<CanvasGroup>();
					goto IL_0062;
				default:
					((UIBase)(this)).Initialize();
					item_ExpCard_Record_Slot2 = this;
					canvasGroup2 = ((GameObject)(OwnerGameObject)).GetComponent<CanvasGroup>();
					if ((object)canvasGroup2 == null)
					{
						canvasGroup = canvasGroup2;
						item_ExpCard_Record_Slot = item_ExpCard_Record_Slot2;
						num = 1;
						break;
					}
					goto IL_0062;
				case 2:
					{
						item_ExpCard_Record_Slot._canvasGroup = canvasGroup;
						_hitArea = ((UnityEngine.Component)(((Item_ExpCard_Record_SlotBase)(this)).u_ComCEdgeDetectRectTransform)).GetOrAddComponent<Empty4Raycast>();
						((Item_ExpCard_Record_SlotBase)(this)).ApplyStateSwitchBg((Item_ExpCard_Record_SlotBase.ESwitchBg)(0));
						((Item_ExpCard_Record_Slot)(this)).BindEvents();
						((Item_ExpCard_Record_Slot)(this)).SetInputEnabled((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((Item_ExpCard_Record_Slot)(this)).SetDropVisual((Item_ExpCard_Record_Slot.EDropVisual)(ExprUtility.Multiply((-1691519837), (0))));
						return;
					}
					IL_0062:
					canvasGroup = canvasGroup2;
					item_ExpCard_Record_Slot = item_ExpCard_Record_Slot2;
					num = 2;
					break;
				}
			}
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			((Item_ExpCard_Record_Slot)(this)).ResetGesture();
		}

		protected override void OnDestroy()
		{
			((Item_ExpCard_Record_Slot)(this)).ResetGesture();
			((Item_ExpCard_Record_Slot)(this)).UnbindEdgeDetect();
			_controller = null;
			((UIBase)(this)).OnDestroy();
		}

		public void Render(ReflectionInheritEntryData entry, ReflectionInheritCardTag tag, ReflectionInheritController controller, int bagID, int slotIndex, bool interactable)
		{
			int num = 12;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot9 = default;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot11 = default;
			int locked = default;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot7 = default;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot5 = default;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot13 = default;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot3 = default;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot14 = default;
			object entryID = default;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot10 = default;
			object obj2 = default;
			Item_ExpCard_Record_Slot item_ExpCard_Record_Slot = default;
			int num2 = default;
			while (true)
			{
				Item_ExpCard_Record_Slot item_ExpCard_Record_Slot8;
				int num4;
				Item_ExpCard_Record_Slot item_ExpCard_Record_Slot4;
				object obj;
				Item_ExpCard_Record_Slot item_ExpCard_Record_Slot12;
				object obj3;
				Item_ExpCard_Record_Slot item_ExpCard_Record_Slot2;
				int num3;
				switch (num)
				{
				case 5:
					item_ExpCard_Record_Slot8 = item_ExpCard_Record_Slot9;
					num4 = 0;
					goto IL_01d2;
				case 10:
					item_ExpCard_Record_Slot11._locked = (byte)locked != 0;
					_interactable = interactable;
					((Item_ExpCard_Record)(((Item_ExpCard_Record_SlotBase)(this)).u_UIItem_ExpCard_Record)).Render((ReflectionInheritEntryData)(entry), (ReflectionInheritCardTag)((int)tag));
					if (!_locked)
					{
						item_ExpCard_Record_Slot7 = this;
						num = 13;
					}
					else
					{
						item_ExpCard_Record_Slot7 = this;
						num = 1;
					}
					continue;
				case 6:
					item_ExpCard_Record_Slot4 = item_ExpCard_Record_Slot5;
					obj = null;
					goto IL_0182;
				case 14:
					item_ExpCard_Record_Slot12 = item_ExpCard_Record_Slot13;
					obj3 = entry.Card;
					goto IL_01a9;
				case 11:
					item_ExpCard_Record_Slot2 = item_ExpCard_Record_Slot3;
					num3 = 1;
					goto IL_0215;
				case 1:
					item_ExpCard_Record_Slot2 = item_ExpCard_Record_Slot7;
					num3 = 4;
					goto IL_0215;
				case 3:
					item_ExpCard_Record_Slot8 = item_ExpCard_Record_Slot9;
					num4 = (entry.Locked ? 1 : 0);
					goto IL_01d2;
				case 8:
					item_ExpCard_Record_Slot14._entryID = (string)entryID;
					if (entry == null)
					{
						item_ExpCard_Record_Slot13 = this;
						num = 7;
					}
					else
					{
						item_ExpCard_Record_Slot13 = this;
						num = 14;
					}
					continue;
				case 7:
					item_ExpCard_Record_Slot12 = item_ExpCard_Record_Slot13;
					obj3 = null;
					goto IL_01a9;
				case 4:
					item_ExpCard_Record_Slot10._hasCard = obj2 != null;
					if (entry != null)
					{
						item_ExpCard_Record_Slot9 = this;
						num = 3;
					}
					else
					{
						item_ExpCard_Record_Slot9 = this;
						num = 5;
					}
					continue;
				case 13:
				{
					Item_ExpCard_Record_Slot item_ExpCard_Record_Slot6 = item_ExpCard_Record_Slot7;
					if (!_hasCard)
					{
						item_ExpCard_Record_Slot3 = item_ExpCard_Record_Slot6;
						num = 11;
					}
					else
					{
						item_ExpCard_Record_Slot3 = item_ExpCard_Record_Slot6;
						num = 2;
					}
					continue;
				}
				case 9:
					item_ExpCard_Record_Slot4 = item_ExpCard_Record_Slot5;
					obj = entry.EntryID;
					goto IL_0182;
				case 2:
					item_ExpCard_Record_Slot2 = item_ExpCard_Record_Slot3;
					num3 = 0;
					goto IL_0215;
				case 0:
					{
						((Item_ExpCard_Record_SlotBase)(item_ExpCard_Record_Slot)).ApplyStateTypeStatus((Item_ExpCard_Record_SlotBase.ETypeStatus)(num2));
						((Item_ExpCard_Record_Slot)(this)).SetDropVisual((Item_ExpCard_Record_Slot.EDropVisual)(0));
						((Item_ExpCard_Record_Slot)(this)).BindEdgeDetect();
						((Item_ExpCard_Record_Slot)(this)).SetInputEnabled(((interactable ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_01d2:
					locked = num4;
					item_ExpCard_Record_Slot11 = item_ExpCard_Record_Slot8;
					num = 10;
					continue;
					IL_0182:
					entryID = obj;
					item_ExpCard_Record_Slot14 = item_ExpCard_Record_Slot4;
					num = 8;
					continue;
					IL_0215:
					num2 = num3;
					item_ExpCard_Record_Slot = item_ExpCard_Record_Slot2;
					num = 0;
					continue;
					IL_01a9:
					obj2 = obj3;
					item_ExpCard_Record_Slot10 = item_ExpCard_Record_Slot12;
					num = 4;
					continue;
				}
				((Item_ExpCard_Record_Slot)(this)).ResetGesture();
				_controller = controller;
				_bagID = bagID;
				_slotIndex = slotIndex;
				if (entry == null)
				{
					item_ExpCard_Record_Slot5 = this;
					num = 6;
				}
				else
				{
					item_ExpCard_Record_Slot5 = this;
					num = 9;
				}
			}
		}

		public void SetDropVisual(EDropVisual visual)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					num3 = ((visual == (EDropVisual)2) ? 1 : 0);
					goto IL_0064;
				case 0:
					num3 = 1;
					goto IL_0064;
				default:
					_dropVisual = visual;
					num = ((visual == (EDropVisual)(1)) ? 0 : 3);
					break;
				case 1:
					{
						bool flag = (byte)num2 != 0;
						((GameObject)(((UnityEngine.Component)(((Item_ExpCard_Record_SlotBase)(this)).u_ComNode_HighLightRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
						((GameObject)(((UnityEngine.Component)(((Item_ExpCard_Record_SlotBase)(this)).u_ComNode_BlackRectTransform)).gameObject)).SetActive((((visual == (EDropVisual)3) ? ((byte)1) : ((byte)0))) != 0);
						((Item_ExpCard_Record_Slot)(this)).RefreshAlpha();
						return;
					}
					IL_0064:
					num2 = num3;
					num = 1;
					break;
				}
			}
		}

		public void SetDragPresentation(bool dragging)
		{
			_dragging = dragging;
			((Item_ExpCard_Record_Slot)(this)).RefreshAlpha();
		}

		public void SetInputEnabled(bool enabled)
		{
			int num = 2;
			bool flag = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 8:
					if ((UnityEngine.Object)(_canvasGroup) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00f8;
				default:
					_interactable = enabled;
					if (enabled)
					{
						num = 7;
						break;
					}
					goto IL_009a;
				case 3:
					num3 = 0;
					goto IL_0124;
				case 4:
					num3 = ((_controller != null) ? 1 : 0);
					goto IL_0124;
				case 0:
					((CanvasGroup)(_canvasGroup)).interactable = ((flag ? ((byte)1) : ((byte)0))) != 0;
					((CanvasGroup)(_canvasGroup)).blocksRaycasts = ((flag ? ((byte)1) : ((byte)0))) != 0;
					goto IL_00f8;
				case 7:
					if (!_locked)
					{
						num = 4;
						break;
					}
					goto IL_009a;
				case 5:
					flag = (byte)num2 != 0;
					if ((UnityEngine.Object)(_hitArea) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_003a;
				case 6:
					((Graphic)(_hitArea)).raycastTarget = ((flag ? ((byte)1) : ((byte)0))) != 0;
					goto IL_003a;
				case 1:
					{
						((Item_ExpCard_Record)(((Item_ExpCard_Record_SlotBase)(this)).u_UIItem_ExpCard_Record)).SetInputEnabled((((byte)(0))) != 0);
						return;
					}
					IL_009a:
					num = 3;
					break;
					IL_003a:
					num = 8;
					break;
					IL_0124:
					num2 = num3;
					num = 5;
					break;
					IL_00f8:
					num = 1;
					break;
				}
			}
		}

		public void SetLockedDropDetection(bool enabled)
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					if ((UnityEngine.Object)(_canvasGroup) == (UnityEngine.Object)(null))
					{
						return;
					}
					if (enabled)
					{
						num = 0;
						break;
					}
					goto IL_0035;
				case 6:
					num3 = ((_controller != null) ? 1 : 0);
					goto IL_00d1;
				case 4:
					if (!(UnityEngine.Object)(_hitArea) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 2:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d1;
				case 0:
					if (_interactable)
					{
						num = 6;
						break;
					}
					goto IL_0035;
				default:
					if (!_locked)
					{
						return;
					}
					num = 4;
					break;
				case 1:
					{
						bool flag = (byte)num2 != 0;
						((Graphic)(_hitArea)).raycastTarget = ((flag ? ((byte)1) : ((byte)0))) != 0;
						((CanvasGroup)(_canvasGroup)).blocksRaycasts = ((flag ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_00d1:
					num2 = num3;
					num = 1;
					break;
					IL_0035:
					num = 2;
					break;
				}
			}
		}

		public void Release()
		{
			((Item_ExpCard_Record_Slot)(this)).ResetGesture();
			((Item_ExpCard_Record_Slot)(this)).UnbindEdgeDetect();
			_controller = null;
			_entryID = null;
			_hasCard = (byte)(0) != 0;
			_locked = (byte)(0) != 0;
			((Item_ExpCard_Record_Slot)(this)).SetInputEnabled((((byte)(0))) != 0);
			((Item_ExpCard_Record_Slot)(this)).SetDragPresentation((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Item_ExpCard_Record_Slot)(this)).SetDropVisual((Item_ExpCard_Record_Slot.EDropVisual)(0));
			((Item_ExpCard_Record)(((Item_ExpCard_Record_SlotBase)(this)).u_UIItem_ExpCard_Record)).Release();
		}

		private void RefreshAlpha()
		{
			int num = 2;
			CanvasGroup canvasGroup4 = default;
			float num3 = default;
			CanvasGroup canvasGroup2 = default;
			while (true)
			{
				CanvasGroup canvasGroup3;
				CanvasGroup canvasGroup;
				float num2;
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_canvasGroup) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					return;
				case 5:
					((CanvasGroup)(canvasGroup4)).alpha = (num3);
					return;
				case 3:
					canvasGroup3 = _canvasGroup;
					if (!_dragging)
					{
						canvasGroup2 = canvasGroup3;
						num = 4;
						continue;
					}
					goto IL_00a1;
				case 4:
					canvasGroup3 = canvasGroup2;
					if (_dropVisual != (EDropVisual)3)
					{
						canvasGroup2 = canvasGroup3;
						num = 0;
						continue;
					}
					goto IL_00a1;
				case 0:
					canvasGroup = canvasGroup2;
					num2 = 1908845755;
					break;
				case 1:
					{
						canvasGroup = canvasGroup2;
						num2 = 1671585825;
						break;
					}
					IL_00a1:
					canvasGroup2 = canvasGroup3;
					num = 1;
					continue;
				}
				num3 = num2;
				canvasGroup4 = canvasGroup;
				num = 5;
			}
		}

		private void BindEdgeDetect()
		{
			int num = 3;
			CEdgeDetect cEdgeDetect3 = default;
			CEdgeDetect cEdgeDetect = default;
			int num2 = default;
			while (true)
			{
				CEdgeDetect cEdgeDetect2;
				int num3;
				switch (num)
				{
				case 0:
					cEdgeDetect2 = cEdgeDetect3;
					num3 = 0;
					goto IL_00fe;
				case 1:
					cEdgeDetect2 = cEdgeDetect3;
					num3 = (((_locked ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00fe;
				case 2:
					{
						((CEdgeDetect)(cEdgeDetect)).SetInteract((((byte)num2)) != 0);
						return;
					}
					IL_00fe:
					num2 = num3;
					cEdgeDetect = cEdgeDetect2;
					num = 2;
					continue;
				}
				((CEdgeDetect)(((Item_ExpCard_Record_SlotBase)(this)).u_ComCEdgeDetectCEdgeDetect)).OnEnterArea -= (System.Action)(new System.Action(OnEnterArea));
				((CEdgeDetect)(((Item_ExpCard_Record_SlotBase)(this)).u_ComCEdgeDetectCEdgeDetect)).OnExitArea -= (System.Action)(new System.Action(OnExitArea));
				((CEdgeDetect)(((Item_ExpCard_Record_SlotBase)(this)).u_ComCEdgeDetectCEdgeDetect)).OnEnterArea += (System.Action)(new System.Action(OnEnterArea));
				((CEdgeDetect)(((Item_ExpCard_Record_SlotBase)(this)).u_ComCEdgeDetectCEdgeDetect)).OnExitArea += (System.Action)(new System.Action(OnExitArea));
				CEdgeDetect cEdgeDetect4 = ((Item_ExpCard_Record_SlotBase)(this)).u_ComCEdgeDetectCEdgeDetect;
				if (_controller != null)
				{
					cEdgeDetect3 = cEdgeDetect4;
					num = 1;
				}
				else
				{
					cEdgeDetect3 = cEdgeDetect4;
					num = 0;
				}
			}
		}

		private void UnbindEdgeDetect()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Item_ExpCard_Record_SlotBase)(this)).u_ComCEdgeDetectCEdgeDetect) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((CEdgeDetect)(((Item_ExpCard_Record_SlotBase)(this)).u_ComCEdgeDetectCEdgeDetect)).OnEnterArea -= (System.Action)(new System.Action(OnEnterArea));
					((CEdgeDetect)(((Item_ExpCard_Record_SlotBase)(this)).u_ComCEdgeDetectCEdgeDetect)).OnExitArea -= (System.Action)(new System.Action(OnExitArea));
					return;
				}
				num = 1;
			}
		}

		private void OnEnterArea()
		{
			int num = 2;
			ReflectionInheritController reflectionInheritController = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((ReflectionInheritController)(reflectionInheritController)).EnterSlotArea((_bagID), (_slotIndex));
					return;
				}
				ReflectionInheritController controller = _controller;
				if (controller == null)
				{
					reflectionInheritController = controller;
					num = 1;
				}
				else
				{
					reflectionInheritController = controller;
					num = 0;
				}
			}
		}

		private void OnExitArea()
		{
			int num = 2;
			ReflectionInheritController reflectionInheritController = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((ReflectionInheritController)(reflectionInheritController)).ExitSlotArea((_bagID), (_slotIndex));
					return;
				}
				ReflectionInheritController controller = _controller;
				if (controller == null)
				{
					reflectionInheritController = controller;
					num = 1;
				}
				else
				{
					reflectionInheritController = controller;
					num = 0;
				}
			}
		}

		private void BindEvents()
		{
			int num = 0;
			EventTrigger eventTrigger2 = default;
			while (true)
			{
				EventTrigger eventTrigger3;
				switch (num)
				{
				case 1:
					eventTrigger3 = ((GameObject)(OwnerGameObject)).AddComponent<EventTrigger>();
					goto IL_0054;
				default:
					eventTrigger3 = ((GameObject)(OwnerGameObject)).GetComponent<EventTrigger>();
					if ((object)eventTrigger3 == null)
					{
						eventTrigger2 = eventTrigger3;
						num = 1;
						break;
					}
					goto IL_0054;
				case 2:
					{
						EventTrigger eventTrigger = eventTrigger2;
						((EventTrigger)(eventTrigger)).triggers.Clear();
						Item_ExpCard_Record_Slot.AddTrigger((EventTrigger)(eventTrigger), (EventTriggerType)(2), (Action<BaseEventData>)((Action<BaseEventData>)((BaseEventData e) =>
						{
							((Item_ExpCard_Record_Slot)(this)).OnPointerDown((PointerEventData)((PointerEventData)e));
						})));
						Item_ExpCard_Record_Slot.AddTrigger((EventTrigger)(eventTrigger), (EventTriggerType)(3), (Action<BaseEventData>)((Action<BaseEventData>)((BaseEventData e) =>
						{
							((Item_ExpCard_Record_Slot)(this)).OnPointerUp((PointerEventData)((PointerEventData)e));
						})));
						Item_ExpCard_Record_Slot.AddTrigger((EventTrigger)(eventTrigger), (EventTriggerType)(13), (Action<BaseEventData>)((Action<BaseEventData>)((BaseEventData e) =>
						{
							((Item_ExpCard_Record_Slot)(this)).OnBeginDrag((PointerEventData)((PointerEventData)e));
						})));
						Item_ExpCard_Record_Slot.AddTrigger((EventTrigger)(eventTrigger), (EventTriggerType)(5), (Action<BaseEventData>)((Action<BaseEventData>)((BaseEventData e) =>
						{
							((Item_ExpCard_Record_Slot)(this)).OnDrag((PointerEventData)((PointerEventData)e));
						})));
						Item_ExpCard_Record_Slot.AddTrigger((EventTrigger)(eventTrigger), (EventTriggerType)(ExprUtility.Add((1343776737), (-1343776723))), (Action<BaseEventData>)((Action<BaseEventData>)((BaseEventData e) =>
						{
							((Item_ExpCard_Record_Slot)(this)).OnEndDrag((PointerEventData)((PointerEventData)e));
						})));
						return;
					}
					IL_0054:
					eventTrigger2 = eventTrigger3;
					num = 2;
					break;
				}
			}
		}

		private static void AddTrigger(EventTrigger trigger, EventTriggerType type, Action<BaseEventData> callback)
		{
			EventTrigger.Entry entry = new EventTrigger.Entry
			{
				eventID = type
			};
			((UnityEvent<BaseEventData>)(entry.callback)).AddListener((UnityAction<BaseEventData>)(new UnityAction<BaseEventData>(callback.Invoke)));
			((EventTrigger)(trigger)).triggers.Add(entry);
		}

		private void OnPointerDown(PointerEventData pointer)
		{
						goto __obf_state_1255_default;
			__obf_state_1255_2:
				if (((PointerEventData)(pointer)).button == PointerEventData.InputButton.Left)
				{
					goto __obf_state_1255_3;
				}
				return;
			__obf_state_1255_3:
				if (!((ReflectionInheritController)(_controller)).IsDragging)
				{
					goto __obf_state_1255_0;
				}
				return;
			__obf_state_1255_default:
				if (!((Item_ExpCard_Record_Slot)(this)).CanInteract)
				{
					return;
				}
				goto __obf_state_1255_2;
			__obf_state_1255_0:
				_pointerDown = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				_longPressTriggered = (byte)(0) != 0;
				_pointerDownTime = Time.unscaledTime;
				_pressPosition = ((PointerEventData)(pointer)).position;
				YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Tick)));
				return;


		}

		private unsafe void OnPointerUp(PointerEventData pointer)
		{
			int num = 4;
			ReflectionInheritController reflectionInheritController = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					ReflectionInheritController controller = _controller;
					if (controller == null)
					{
						reflectionInheritController = controller;
						num = 2;
					}
					else
					{
						reflectionInheritController = controller;
						num = 1;
					}
					break;
				}
				case 1:
				{
					ReflectionInheritController reflectionInheritController2 = reflectionInheritController;
					RaycastResult raycastResult = ((PointerEventData)(pointer)).pointerCurrentRaycast;
					((ReflectionInheritController)(reflectionInheritController2)).EndDrag((GameObject)(((RaycastResult*)((nint)(&raycastResult)))->gameObject));
					goto case 2;
				}
				case 2:
					num = 0;
					break;
				default:
					_pointerDown = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_longPressTriggered = (byte)(0) != 0;
					if (_cardDragging)
					{
						num = 3;
						break;
					}
					goto case 2;
				case 0:
					((Item_ExpCard_Record_Slot)(this)).ResetGesture();
					return;
				}
			}
		}

		private void Tick()
		{
						goto __obf_state_1256_default;
			__obf_state_1256_0:
				if (Time.unscaledTime - _pointerDownTime < 1671585825)
				{
					return;
				}
				goto __obf_state_1256_1;
			__obf_state_1256_2:
				if (_cardDragging)
				{
					return;
				}
				goto __obf_state_1256_4;
			__obf_state_1256_default:
				if (!_pointerDown)
				{
					return;
				}
				goto __obf_state_1256_6;
			__obf_state_1256_5:
				if (Vector2.Distance(((Vector2)(Input.mousePosition)), (_pressPosition)) >= -649406715)
				{
					return;
				}
				goto __obf_state_1256_0;
			__obf_state_1256_3:
				if (!((ReflectionInheritController)(_controller)).IsDragging)
				{
					goto __obf_state_1256_5;
				}
				return;
			__obf_state_1256_6:
				if (!_longPressTriggered)
				{
					goto __obf_state_1256_2;
				}
				return;
			__obf_state_1256_4:
				if (_controller != null)
				{
					goto __obf_state_1256_3;
				}
				return;
			__obf_state_1256_1:
				_longPressTriggered = (byte)(1) != 0;
				((ReflectionInheritController)(_controller)).ShowDetails((string)(_entryID), (RectTransform)(OwnerRectTransform), (((byte)(0))) != 0);
				return;


		}

		private void OnBeginDrag(PointerEventData pointer)
		{
						goto __obf_state_1257_default;
			__obf_state_1257_5:
				_pointerDown = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				if (((ReflectionInheritController)(_controller)).BeginDrag((string)(_entryID), (((PointerEventData)(pointer)).position), (Camera)(((PointerEventData)(pointer)).pressEventCamera)))
				{
					goto __obf_state_1257_0;
				}
				return;
			__obf_state_1257_2:
				if (((PointerEventData)(pointer)).button != PointerEventData.InputButton.Left)
				{
					return;
				}
				goto __obf_state_1257_4;
			__obf_state_1257_default:
				if (((Item_ExpCard_Record_Slot)(this)).CanInteract)
				{
					goto __obf_state_1257_2;
				}
				return;
			__obf_state_1257_0:
				_cardDragging = (byte)(1) != 0;
				return;
			__obf_state_1257_1:
				if (((ReflectionInheritController)(_controller)).IsDragging)
				{
					return;
				}
				goto __obf_state_1257_5;
			__obf_state_1257_4:
				if (_longPressTriggered)
				{
					return;
				}
				goto __obf_state_1257_1;


		}

		private void OnDrag(PointerEventData pointer)
		{
			int num = 2;
			ReflectionInheritController reflectionInheritController = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((ReflectionInheritController)(reflectionInheritController)).MoveDrag((((PointerEventData)(pointer)).position), (Camera)(((PointerEventData)(pointer)).pressEventCamera));
					return;
				case 1:
				{
					ReflectionInheritController controller = _controller;
					if (controller == null)
					{
						reflectionInheritController = controller;
						num = 0;
					}
					else
					{
						reflectionInheritController = controller;
						num = 3;
					}
					break;
				}
				default:
					if (_cardDragging)
					{
						num = 1;
						break;
					}
					return;
				case 0:
					return;
				}
			}
		}

		private unsafe void OnEndDrag(PointerEventData pointer)
		{
			int num = 3;
			ReflectionInheritController reflectionInheritController = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 0;
					break;
				case 1:
				{
					ReflectionInheritController reflectionInheritController2 = reflectionInheritController;
					RaycastResult raycastResult = ((PointerEventData)(pointer)).pointerCurrentRaycast;
					((ReflectionInheritController)(reflectionInheritController2)).EndDrag((GameObject)(((RaycastResult*)((nint)(&raycastResult)))->gameObject));
					goto case 2;
				}
				case 4:
				{
					ReflectionInheritController controller = _controller;
					if (controller == null)
					{
						reflectionInheritController = controller;
						num = 2;
					}
					else
					{
						reflectionInheritController = controller;
						num = 1;
					}
					break;
				}
				default:
					if (_cardDragging)
					{
						num = 4;
						break;
					}
					goto case 2;
				case 0:
					((Item_ExpCard_Record_Slot)(this)).ResetGesture();
					return;
				}
			}
		}

		private void ResetGesture()
		{
			_pointerDown = (byte)(0) != 0;
			_longPressTriggered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_cardDragging = (byte)(0) != 0;
			YIUIUpdateHelper.UnListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Tick)));
		}
	}
}
