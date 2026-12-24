namespace VGame.FunctionView
{
	public class DisplayInteractableTrigger : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		public int slotIndex;

		private static readonly List<DisplayInteractableTrigger> ActiveTriggers = new List<DisplayInteractableTrigger>();

		private static int s_LastSyncFrame = -1;

		private void OnEnable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					ActiveTriggers.Add(this);
					return;
				}
				if (!ActiveTriggers.Contains(this))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnDisable()
		{
			ActiveTriggers.Remove(this);
		}

		public static DisplayInteractableTrigger FindActive(int slotIndex)
		{
			DisplayInteractableTrigger displayInteractableTrigger = default;
			int num2 = default;
						goto __obf_state_192_default;
			__obf_state_192_0:
				displayInteractableTrigger = ActiveTriggers[num2];
				if ((UnityEngine.Object)(displayInteractableTrigger) != (UnityEngine.Object)(null))
				{
					goto __obf_state_192_1;
				}
				goto IL_008e;
			__obf_state_192_3:
				if (num2 < ActiveTriggers.Count)
				{
					goto __obf_state_192_0;
				}
				return null;
			__obf_state_192_4:
				if (((Behaviour)(displayInteractableTrigger)).isActiveAndEnabled)
				{
					return displayInteractableTrigger;
				}
				goto IL_008e;
			__obf_state_192_1:
				if (displayInteractableTrigger.slotIndex == slotIndex)
				{
					goto __obf_state_192_4;
				}
				goto IL_008e;
			__obf_state_192_2:
				num2 += 1;
				goto IL_006b;
			__obf_state_192_default:
				{
					num2 = 0;
					goto IL_006b;
				}
			IL_006b:
				goto __obf_state_192_3;
			IL_008e:
				goto __obf_state_192_2;


		}

		private void LateUpdate()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = Time.frameCount;
					if (s_LastSyncFrame == num2)
					{
						return;
					}
					break;
				case 0:
					s_LastSyncFrame = num2;
					Physics.SyncTransforms();
					return;
				}
				num = 0;
			}
		}

		public unsafe void OnPointerClick(PointerEventData eventData)
		{
			int num = 13;
			int num3 = default;
			DisplayContext displayContext = default;
			object obj = default;
			DisplayComponent displayComponent2 = default;
			LobbySlotPlan lobbySlotPlan = default;
			LobbySlotPlan.SlotData slotData = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				object obj2;
				int num2;
				switch (num)
				{
				case 5:
					if (num3 != 0)
					{
						num = 3;
						break;
					}
					goto IL_01dc;
				case 14:
					return;
				case 17:
					displayContext = (DisplayContext)obj;
					if (displayContext == null)
					{
						return;
					}
					num = 6;
					break;
				default:
				{
					DisplayComponent displayComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<DisplayComponent>();
					if (displayComponent == null)
					{
						displayComponent2 = displayComponent;
						num = 2;
					}
					else
					{
						displayComponent2 = displayComponent;
						num = 0;
					}
					break;
				}
				case 2:
					obj2 = null;
					goto IL_0263;
				case 6:
					if (DisplayUtility.IsTouchBlockedByCameraOut())
					{
						return;
					}
					num = 10;
					break;
				case 11:
					lobbySlotPlan = ((DisplayContext)(displayContext)).GetExtra<LobbySlotPlan>();
					if (lobbySlotPlan != null)
					{
						num = 15;
						break;
					}
					goto IL_01f5;
				case 0:
					obj2 = ((DisplayComponent)(displayComponent2)).GetActiveContext();
					goto IL_0263;
				case 7:
					num2 = 0;
					goto IL_0271;
				case 12:
					if (!((DisplayContext)(displayContext)).FocusSlotIndices.Contains(slotIndex))
					{
						return;
					}
					goto IL_0201;
				case 4:
					num = ((!DisplayUtility.IsLiveSlot((DisplayContext)(displayContext), (slotIndex))) ? 11 : 16);
					break;
				case 10:
					if (((DisplayContext)(displayContext)).FocusSlotIndices.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 12;
						break;
					}
					goto IL_0201;
				case 15:
					if (((LobbySlotPlan)(lobbySlotPlan)).TryGetSlot((slotIndex), out *(LobbySlotPlan.SlotData*)((UIntPtr)(&slotData))))
					{
						num = 1;
						break;
					}
					goto IL_01f5;
				case 16:
					DisplayUtility.ShowTouchLiveCharacterTips();
					return;
				case 9:
				{
					EventDispatcherComponent eventDispatcherComponent3 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent3 == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent3;
						num = 14;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent3;
						num = 8;
					}
					break;
				}
				case 1:
					num2 = (((LobbySlotPlan.SlotData*)((nint)(&slotData)))->IsStoryAvatar ? 1 : 0);
					goto IL_0271;
				case 3:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = "ClickLobbyStoryAvatar"
					}));
					goto IL_01dc;
				case 8:
					{
						EventDispatcherComponent eventDispatcherComponent = eventDispatcherComponent2;
						int eventType = ExprUtility.Multiply((-1691519837), (0));
						int[] array = new int[ExprUtility.Xor((-2097817526), (-2097817525))];
						array[ExprUtility.Multiply((-1691519837), (0))] = slotIndex;
						((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((new DisplayEvent((DisplayEventType)eventType, array)));
						return;
					}
					IL_0263:
					obj = obj2;
					num = 17;
					break;
					IL_01dc:
					num = 9;
					break;
					IL_0201:
					num = 4;
					break;
					IL_0271:
					num3 = num2;
					num = 5;
					break;
					IL_01f5:
					num = 7;
					break;
				}
			}
		}
	}
}
