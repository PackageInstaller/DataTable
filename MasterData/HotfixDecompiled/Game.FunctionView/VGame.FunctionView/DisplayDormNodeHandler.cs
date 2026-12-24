namespace VGame.FunctionView
{
	public class DisplayDormNodeHandler : AExecTriggerNodeHandler<DisplayDormNode>
	{
		private static readonly int[] SlotsHost = new int[ExprUtility.Xor((-2097817526), (-2097817525))];

		private static readonly int[] SlotsHostVisitor;

		private static readonly int[] SlotsNone;

		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		private static int[] GetSlotIndices(EDormRoute route)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					return SlotsHostVisitor;
				default:
					num = ((route != (EDormRoute)ExprUtility.Add((2018297415), (-2018297411))) ? 1 : 3);
					break;
				case 0:
					return SlotsNone;
				case 1:
					if (route != (EDormRoute)6)
					{
						return SlotsHost;
					}
					num = 0;
					break;
				}
			}
		}

		protected override void RegisterCustomPorts(DisplayDormNode node)
		{
			TraceRt.ViewEnter((315207390));
			FlowOutput liveOutput = ((FlowNode)(node)).AddFlowOutput((string)("Live"), (string)(""));
			TraceRt.ViewExit();
			node.liveOutput = liveOutput;
			TraceRt.ViewEnter((340847284));
			FlowOutput aShowOutput = ((FlowNode)(node)).AddFlowOutput((string)("AShow"), (string)(""));
			TraceRt.ViewExit();
			node.aShowOutput = aShowOutput;
			TraceRt.ViewEnter((343945218));
			FlowOutput aLobbyShowOutput = ((FlowNode)(node)).AddFlowOutput((string)("ALobbyShow"), (string)(""));
			TraceRt.ViewExit();
			node.aLobbyShowOutput = aLobbyShowOutput;
			TraceRt.ViewEnter((ExprUtility.Add((276743243), (-132896739))));
			FlowOutput aVisitOutput = ((FlowNode)(node)).AddFlowOutput((string)("AVisit"), (string)(""));
			TraceRt.ViewExit();
			node.aVisitOutput = aVisitOutput;
			TraceRt.ViewEnter((309934838));
			FlowOutput bShowOutput = ((FlowNode)(node)).AddFlowOutput((string)("BShow"), (string)(""));
			TraceRt.ViewExit();
			node.bShowOutput = bShowOutput;
			TraceRt.ViewEnter((220394501));
			FlowOutput emptyOutput = ((FlowNode)(node)).AddFlowOutput((string)("Empty"), (string)(""));
			TraceRt.ViewExit();
			node.emptyOutput = emptyOutput;
		}

		public override void OnGraphStoped(DisplayDormNode node)
		{
			switch (0)
			{
			}
			Dictionary<int, GameObject>.Enumerator enumerator = node.acquiredCharacters.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0080:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							goto end_IL_002e;
						}
						KeyValuePair<int, GameObject> current = enumerator.Current;
						DialogueUtil.ReturnObjectToPool((current.Key), (GameObject)(current.Value), (((byte)(1))) != 0);
						goto IL_0080;
						continue;
						end_IL_002e:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			node.acquiredCharacters.Clear();
		}

		protected unsafe override void Exec(Flow flow, DisplayDormNode node)
		{
			int num = 1;
			DisplayContext displayContext = default;
			EDormRoute eDormRoute = default;
			FlowOutput flowOutput2 = default;
			DormEntryPlan dormEntryPlan2 = default;
			EDormRoute? eDormRoute3 = default;
			List<ActorSlotSignUpInfo> list = default;
			while (true)
			{
				EDormRoute? eDormRoute2;
				switch (num)
				{
				case 12:
					DisplayDormNodeHandler.SetupStationTemplate((DisplayContext)(displayContext), (5), (List<ActorSlotSignUpInfo>)(null));
					goto IL_010e;
				case 2:
					if (!DisplayDormNodeHandler.TryFirstConnected((DisplayDormNode)(node), out *(EDormRoute*)((UIntPtr)(&eDormRoute)), out *(FlowOutput*)((UIntPtr)(&flowOutput2))))
					{
						return;
					}
					goto IL_0171;
				case 7:
					eDormRoute2 = null;
					goto IL_0214;
				case 9:
				{
					DormEntryPlan dormEntryPlan = ((DisplayContext)(displayContext)).GetExtra<DormEntryPlan>();
					if (dormEntryPlan == null)
					{
						dormEntryPlan2 = dormEntryPlan;
						num = 5;
					}
					else
					{
						dormEntryPlan2 = dormEntryPlan;
						num = 0;
					}
					break;
				}
				case 4:
				{
					EDormRoute? eDormRoute4 = eDormRoute3;
					EDormRoute valueOrDefault = eDormRoute4.GetValueOrDefault();
					if (!DisplayDormNodeHandler.TryGetOutput((DisplayDormNode)(node), (EDormRoute)((int)valueOrDefault), out *(EDormRoute*)((UIntPtr)(&eDormRoute)), out *(FlowOutput*)((UIntPtr)(&flowOutput2))))
					{
						num = 11;
						break;
					}
					goto IL_0171;
				}
				case 0:
					eDormRoute2 = dormEntryPlan2.Route;
					goto IL_0214;
				case 5:
					eDormRoute2 = null;
					goto IL_0214;
				default:
					displayContext = DisplayUtility.GetActiveContext((Scene)(((Node)(node)).ClientScene()));
					num = ((displayContext != null) ? 9 : 7);
					break;
				case 10:
					if (eDormRoute == (EDormRoute)6)
					{
						num = 12;
						break;
					}
					goto IL_010e;
				case 6:
					DisplayDormNodeHandler.SetupStationTemplate((DisplayContext)(displayContext), (3), (List<ActorSlotSignUpInfo>)(list));
					goto IL_010e;
				case 11:
					if (!DisplayDormNodeHandler.TryGetOutput((DisplayDormNode)(node), (EDormRoute)(6), out *(EDormRoute*)((UIntPtr)(&eDormRoute)), out *(FlowOutput*)((UIntPtr)(&flowOutput2))))
					{
						num = 2;
						break;
					}
					goto IL_0171;
				case 8:
					list = DisplayDormNodeHandler.AcquireCharacters((DisplayDormNode)(node), (DisplayContext)(displayContext), (DisplayDormNodeHandler.GetSlotIndices((EDormRoute)((int)eDormRoute))));
					DialogueUtil.TryCallPreExecution((ICutsceneNode)(null), (((byte)(0))) != 0);
					num = ((eDormRoute == (EDormRoute)(4)) ? 6 : 10);
					break;
				case 3:
					{
						FlowOutput flowOutput = flowOutput2;
						TraceRt.ViewEnter((305737611));
						((FlowOutput)(flowOutput)).Call((flow));
						TraceRt.ViewExit();
						return;
					}
					IL_010e:
					num = 3;
					break;
					IL_0214:
					eDormRoute3 = eDormRoute2;
					num = 4;
					break;
					IL_0171:
					if (displayContext != null)
					{
						num = 8;
						break;
					}
					goto IL_010e;
				}
			}
		}

		private static bool TryGetOutput(DisplayDormNode node, EDormRoute target, out EDormRoute route, out FlowOutput output)
		{
			int num = 3;
			FlowOutput flowOutput = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return ((Port)(output)).isConnected;
				case 8:
					flowOutput = node.aVisitOutput;
					goto IL_0074;
				case 2:
					flowOutput = node.liveOutput;
					goto IL_0074;
				case 6:
					output = flowOutput;
					num = ((output == null) ? 9 : 5);
					break;
				default:
					route = target;
					switch (target - (1))
					{
					case EDormRoute.AVisit:
						num = 0;
						goto end_IL_0007;
					case EDormRoute.BShow:
						num = 1;
						goto end_IL_0007;
					case EDormRoute.Live:
						num = 7;
						goto end_IL_0007;
					case EDormRoute.None:
						num = 2;
						goto end_IL_0007;
					case EDormRoute.AShow:
						num = 4;
						goto end_IL_0007;
					case EDormRoute.ALobbyShow:
						num = 8;
						goto end_IL_0007;
					}
					flowOutput = null;
					goto IL_0074;
				case 7:
					flowOutput = node.aShowOutput;
					goto IL_0074;
				case 4:
					flowOutput = node.aLobbyShowOutput;
					goto IL_0074;
				case 0:
					flowOutput = node.bShowOutput;
					goto IL_0074;
				case 1:
					flowOutput = node.emptyOutput;
					goto IL_0074;
				case 9:
					{
						return (byte)(0) != 0;
					}
					IL_0074:
					num = 6;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private unsafe static bool TryFirstConnected(DisplayDormNode node, out EDormRoute route, out FlowOutput output)
		{
						goto __obf_state_190_default;
			__obf_state_190_5:
				if (!DisplayDormNodeHandler.TryGetOutput((DisplayDormNode)(node), (EDormRoute)(2), out route, out output))
				{
					goto __obf_state_190_6;
				}
				goto IL_0090;
			__obf_state_190_3:
				if (!DisplayDormNodeHandler.TryGetOutput((DisplayDormNode)(node), (EDormRoute)(5), out route, out output))
				{
					goto __obf_state_190_0;
				}
				goto IL_0090;
			__obf_state_190_4:
				if (!DisplayDormNodeHandler.TryGetOutput((DisplayDormNode)(node), (EDormRoute)(4), out route, out output))
				{
					goto __obf_state_190_3;
				}
				goto IL_0090;
			__obf_state_190_6:
				if (!DisplayDormNodeHandler.TryGetOutput((DisplayDormNode)(node), (EDormRoute)(3), out route, out output))
				{
					goto __obf_state_190_4;
				}
				goto IL_0090;
			__obf_state_190_0:
				return DisplayDormNodeHandler.TryGetOutput((DisplayDormNode)(node), (EDormRoute)(6), out route, out output);
			__obf_state_190_default:
				if (!DisplayDormNodeHandler.TryGetOutput((DisplayDormNode)(node), (EDormRoute)(ExprUtility.Xor((-2097817526), (-2097817525))), out route, out output))
				{
					goto __obf_state_190_5;
				}
				goto IL_0090;
			__obf_state_190_1:
				{
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_0090:
				goto __obf_state_190_1;


		}

		private unsafe static List<ActorSlotSignUpInfo> AcquireCharacters(DisplayDormNode node, DisplayContext context, int[] slotIndices)
		{
			int num2 = default;
			int[] array = default;
			int num3 = default;
			DisplaySlotContext displaySlotContext = default;
			GameObject value = default;
			List<ActorSlotSignUpInfo> list = default;
						goto __obf_state_191_default;
			__obf_state_191_6:
				num2 = array[num3];
				if (((DisplayContext)(context)).GetSlotContext((num2), out *(DisplaySlotContext*)((UIntPtr)(&displaySlotContext))))
				{
					goto __obf_state_191_0;
				}
				goto IL_003b;
			__obf_state_191_3:
				if ((UnityEngine.Object)(value) == (UnityEngine.Object)(null))
				{
					goto IL_00a3;
				}
				goto IL_01ed;
			__obf_state_191_0:
				if (((DisplaySlotContext)(displaySlotContext)).CharacterID > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_191_4;
				}
				goto IL_003b;
			__obf_state_191_5:
				if (num3 < array.Length)
				{
					goto __obf_state_191_6;
				}
				return list;
			__obf_state_191_2:
				value = DialogueUtil.GetObjectFromPool((((DisplaySlotContext)(displaySlotContext)).CharacterID), (((byte)(1))) != 0, (ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(0))) != 0);
				if (!(UnityEngine.Object)(value) == (UnityEngine.Object)(null))
				{
					goto __obf_state_191_7;
				}
				goto IL_003b;
			__obf_state_191_default:
				list = new List<ActorSlotSignUpInfo>();
				array = slotIndices;
				num3 = 0;
				goto IL_0136;
			__obf_state_191_4:
				if (node.acquiredCharacters.TryGetValue(((DisplaySlotContext)(displaySlotContext)).CharacterID, out value))
				{
					goto __obf_state_191_3;
				}
				goto IL_00a3;
			__obf_state_191_9:
				num3 += 1;
				goto IL_0136;
			__obf_state_191_8:
				list.Add(new ActorSlotSignUpInfo
				{
					go = value,
					CharacterID = ((DisplaySlotContext)(displaySlotContext)).CharacterID,
					slotIndex = num2,
					isSignBoard = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
				});
				goto IL_003b;
			__obf_state_191_7:
				{
					node.acquiredCharacters[((DisplaySlotContext)(displaySlotContext)).CharacterID] = value;
					goto IL_01ed;
				}
			IL_0136:
				goto __obf_state_191_5;
			IL_00a3:
				goto __obf_state_191_2;
			IL_01ed:
				goto __obf_state_191_8;
			IL_003b:
				goto __obf_state_191_9;


		}

		private static void SetupStationTemplate(DisplayContext context, int cameraSlot, List<ActorSlotSignUpInfo> actorSlots)
		{
			int num = 4;
			DisplayCameraContext displayCameraContext = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					Log.LogError((string)("[DisplayDormNode] StationTemplateManager not found"));
					return;
				default:
					num = ((!(UnityEngine.Object)(StationTemplateManager.instance)) ? 3 : 2);
					break;
				case 0:
					((StorySceneManager)(StationTemplateManager.instance)).SetStationTemplateID((((DisplayCameraContext)(displayCameraContext)).StationTemplateID), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (SwitchStationTemplateMode)(ExprUtility.Multiply((-1691519837), (0))));
					((StorySceneManager)(StationTemplateManager.instance)).SetCameraRef((Camera)(Camera.main));
					((StorySceneManager)(StationTemplateManager.instance)).SetStationTemplateOriginalTransform((Vector3.zero), (Quaternion.identity));
					if (actorSlots != null)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					((StorySceneManager)(StationTemplateManager.instance)).SetCharacterSlots((List<ActorSlotSignUpInfo>)(actorSlots), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
					return;
				case 2:
					displayCameraContext = ((DisplayContext)(context)).GetCameraContext((cameraSlot));
					if (displayCameraContext == null)
					{
						return;
					}
					num = 0;
					break;
				}
			}
		}

		static DisplayDormNodeHandler()
		{
			int[] array = new int[2];
			array[1] = 1;
			SlotsHostVisitor = array;
			SlotsNone = new int[0];
		}
	}
}
