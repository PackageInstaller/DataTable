namespace VGame.FunctionView
{
	public static class LobbyAvatarCameraGuideHold
	{
		private sealed class HostedPanel
		{
			public GameObject Panel;

			public readonly List<int> Slots = new List<int>();
		}

		private const string LogTag = "[AvatarCamHold]";

		private static Transform _interactionGuidanceItemRoot;

		private static readonly List<HostedPanel> s_hostedPanels = new List<HostedPanel>();

		private static readonly Dictionary<Cutscene, List<int>> s_slotCutscenes = new Dictionary<Cutscene, List<int>>();

		private static bool _triggerListenerRegistered;

		public static DisplayVirtualCameraNode Current { get; private set; }

		public static void RegisterInteractionGuidanceItemRoot(Transform itemRoot)
		{
			_interactionGuidanceItemRoot = itemRoot;
			LobbyAvatarCameraGuideHold.TryReparentHostedPanels();
		}

		public static void UnregisterInteractionGuidanceItemRoot(Transform itemRoot)
		{
			switch (0)
			{
			}
			if ((UnityEngine.Object)(_interactionGuidanceItemRoot) == (UnityEngine.Object)(itemRoot))
			{
				_interactionGuidanceItemRoot = null;
			}
		}

		public static void RegisterSlotCutscene(Cutscene cutscene, List<int> slotIndices)
		{
			List<int> value = default;
						goto __obf_state_212_default;
			__obf_state_212_3:
				if (slotIndices.Count == 0)
				{
					return;
				}
				goto __obf_state_212_0;
			__obf_state_212_default:
				if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null) || slotIndices == null)
				{
					return;
				}
				goto __obf_state_212_3;
			__obf_state_212_0:
				if (!s_slotCutscenes.TryGetValue(cutscene, out value))
				{
					goto __obf_state_212_4;
				}
				goto IL_002a;
			__obf_state_212_4:
				value = new List<int>();
				s_slotCutscenes[cutscene] = value;
				goto IL_002a;
			__obf_state_212_2:
				{
					value.Clear();
					value.AddRange(slotIndices);
					return;
				}
			IL_002a:
				goto __obf_state_212_2;


		}

		public static void UnregisterSlotCutscene(Cutscene cutscene)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					s_slotCutscenes.Remove(cutscene);
					return;
				}
				if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static void HostGuidedInteractionPanel(GameObject panelObj, params Cutscene[] ownerCutscenes)
		{
			HostedPanel hostedPanel = default;
						goto __obf_state_213_default;
			__obf_state_213_3:
				hostedPanel = new HostedPanel
				{
					Panel = panelObj
				};
				s_hostedPanels.Add(hostedPanel);
				goto IL_0073;
			__obf_state_213_default:
				if (!(UnityEngine.Object)(panelObj) == (UnityEngine.Object)(null))
				{
					goto __obf_state_213_2;
				}
				return;
			__obf_state_213_2:
				if (LobbyAvatarCameraGuideHold.IsLobbyStoryAvatarSession())
				{
					goto __obf_state_213_1;
				}
				return;
			__obf_state_213_1:
				hostedPanel = LobbyAvatarCameraGuideHold.FindHostedPanel((GameObject)(panelObj));
				if (hostedPanel == null)
				{
					goto __obf_state_213_3;
				}
				goto IL_0073;
			__obf_state_213_4:
				{
					hostedPanel.Slots.Clear();
					LobbyAvatarCameraGuideHold.ResolveOwnerSlots((ownerCutscenes), (List<int>)(hostedPanel.Slots));
					Log.Info((string)(ZString.Format((string)("{0} 接管交互面板 {1} 所属槽位:[{2}]"), (string)("[AvatarCamHold]"), (string)(((UnityEngine.Object)(panelObj)).name), (string)(ZString.Join((string)(","), (List<int>)(hostedPanel.Slots))))));
					LobbyAvatarCameraGuideHold.TryReparentHostedPanels();
					return;
				}
			IL_0073:
				goto __obf_state_213_4;


		}

		public static void ReleaseGuidedInteractionPanel(GameObject panelObj)
		{
			int num = 2;
			GameObject panel = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!(UnityEngine.Object)(panel) == (UnityEngine.Object)(panelObj))
					{
						goto IL_006f;
					}
					goto IL_0084;
				default:
					num2 = s_hostedPanels.Count - (1);
					break;
				case 4:
					if (num2 >= 0)
					{
						num = 5;
						continue;
					}
					return;
				case 1:
					s_hostedPanels.RemoveAt(num2);
					goto IL_006f;
				case 0:
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				case 5:
					{
						panel = s_hostedPanels[num2].Panel;
						if (!(UnityEngine.Object)(panel) == (UnityEngine.Object)(null))
						{
							num = 3;
							continue;
						}
						goto IL_0084;
					}
					IL_0084:
					num = 1;
					continue;
					IL_006f:
					num = 0;
					continue;
				}
				num = 4;
			}
		}

		public static void ClearHostedInteractionPanel()
		{
			s_hostedPanels.Clear();
			s_slotCutscenes.Clear();
		}

		private static HostedPanel FindHostedPanel(GameObject panelObj)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 < s_hostedPanels.Count)
					{
						num = 3;
						break;
					}
					return null;
				default:
					num2 = 0;
					goto IL_0087;
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0087;
				case 3:
					num = ((UnityEngine.Object)(s_hostedPanels[num2].Panel) == (UnityEngine.Object)(panelObj) ? 0 : 4);
					break;
				case 0:
					{
						return s_hostedPanels[num2];
					}
					IL_0087:
					num = 1;
					break;
				}
			}
		}

		private static void ResolveOwnerSlots(Cutscene[] ownerCutscenes, List<int> result)
		{
			if (ownerCutscenes == null)
			{
				return;
			}
			int num = 8;
			Cutscene[] array = default;
			int num2 = default;
			Cutscene cutscene2 = default;
			List<int> value = default;
			Cutscene cutscene = default;
			KeyValuePair<Cutscene, List<int>> current = default;
			while (true)
			{
				switch (num)
				{
				default:
					array = ownerCutscenes;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b7;
				case 6:
					array = ownerCutscenes;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_021a;
				case 2:
					num = ((num2 < array.Length) ? 1 : 6);
					break;
				case 1:
					cutscene2 = array[num2];
					if ((UnityEngine.Object)(cutscene2) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0108;
				case 3:
					result.AddRange(value);
					return;
				case 4:
					cutscene = array[num2];
					if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0206;
				case 7:
					if (s_slotCutscenes.TryGetValue(cutscene2, out value))
					{
						num = 3;
						break;
					}
					goto IL_0108;
				case 0:
					num2 += 1;
					goto IL_00b7;
				case 5:
					{
						Dictionary<Cutscene, List<int>>.Enumerator enumerator = s_slotCutscenes.GetEnumerator();
						try
						{
							while (true)
							{
								IL_018a:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_014a;
										}
										num = 2;
										continue;
									case 0:
										result.AddRange(current.Value);
										return;
									}
									current = enumerator.Current;
									if (LobbyAvatarCameraGuideHold.ContainsSubCutsceneInst((Cutscene)(current.Key), (Cutscene)(cutscene), (0)))
									{
										num = 0;
										continue;
									}
									goto IL_018a;
									continue;
									end_IL_014a:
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
						goto IL_0206;
					}
					IL_021a:
					num = 1;
					goto IL_01f5;
					IL_01f5:
					switch (num)
					{
					case 1:
						break;
					default:
						goto IL_0223;
					}
					if (num2 < array.Length)
					{
						num = 4;
						break;
					}
					return;
					IL_0206:
					num = 0;
					goto IL_01f5;
					IL_0223:
					num2 += 1;
					goto IL_021a;
					IL_0108:
					num = 0;
					break;
					IL_00b7:
					num = 2;
					break;
				}
			}
		}

		private static bool ContainsSubCutsceneInst(Cutscene cutscene, Cutscene target, int depth)
		{
			int num = 3;
			SubCutscene subCutscene = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (depth <= 4)
					{
						num = 0;
						break;
					}
					goto IL_0022;
				case 4:
					return (byte)(0) != 0;
				case 2:
					if (((Cutscene)(cutscene)).directables != null)
					{
						num = 1;
						break;
					}
					goto IL_0022;
				default:
					if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0022;
				case 0:
					{
						List<Slate.IDirectable>.Enumerator enumerator = ((Cutscene)(cutscene)).directables.GetEnumerator();
						try
						{
							while (true)
							{
								IL_012e:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00a1;
										}
										num = 4;
										continue;
									case 1:
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									case 5:
										if (!LobbyAvatarCameraGuideHold.ContainsSubCutsceneInst((Cutscene)(((SubCutscene)(subCutscene)).SubCutsceneInst), (Cutscene)(target), (depth + (1))))
										{
											break;
										}
										goto IL_0123;
									default:
										subCutscene = enumerator.Current as SubCutscene;
										if ((object)subCutscene != null)
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										if (!(UnityEngine.Object)(((SubCutscene)(subCutscene)).SubCutsceneInst) == (UnityEngine.Object)(null))
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										{
											if (!(UnityEngine.Object)(((SubCutscene)(subCutscene)).SubCutsceneInst) == (UnityEngine.Object)(target))
											{
												num = 5;
												continue;
											}
											goto IL_0123;
										}
										IL_0123:
										num = 1;
										continue;
									}
									goto IL_012e;
									continue;
									end_IL_00a1:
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
						return 0 switch
						{
							_ => (byte)(0) != 0, 
						};
					}
					IL_0022:
					num = 4;
					break;
				}
			}
		}

		private static void TryReparentHostedPanels()
		{
			int num = 0;
			Scene scene = default;
			int num2 = default;
			bool flag = default;
			Transform transform = default;
			Transform transform2 = default;
			GameObject panel = default;
			StoryComponent storyComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 11:
					if ((UnityEngine.Object)(_interactionGuidanceItemRoot) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 12;
					continue;
				case 12:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 9;
					}
					else
					{
						scene = clientScene;
						num = 7;
					}
					continue;
				}
				case 6:
					LobbyAvatarCameraGuideHold.NotifyGuideIcon((DisplayVirtualCameraNode)(LobbyAvatarCameraGuideHold.Current), (((byte)(1))) != 0);
					return;
				case 13:
					if (num2 < 0)
					{
						if (!flag)
						{
							return;
						}
						num = 5;
					}
					else
					{
						num = 15;
					}
					continue;
				case 5:
					if (LobbyAvatarCameraGuideHold.Current != null)
					{
						num = 6;
						continue;
					}
					return;
				case 17:
					((Transform)(transform)).SetParent((Transform)(transform2), (((byte)(0))) != 0);
					LobbyAvatarCameraGuideHold.StretchFull((RectTransform)(transform as RectTransform));
					flag = (byte)(1) != 0;
					goto IL_011f;
				case 2:
					transform2 = ((Transform)(_interactionGuidanceItemRoot)).parent;
					if ((UnityEngine.Object)(transform2) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					flag = (byte)(0) != 0;
					num2 = s_hostedPanels.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0216;
				case 3:
					transform = ((GameObject)(panel)).transform;
					if (!(UnityEngine.Object)(((Transform)(transform)).parent) == (UnityEngine.Object)(transform2))
					{
						num = 17;
						continue;
					}
					goto IL_011f;
				case 8:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0216;
				case 9:
					obj = null;
					break;
				case 10:
					if (!((StoryComponent)(storyComponent)).IsRunning((((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).StoryID)))
					{
						goto IL_02b6;
					}
					num = 2;
					continue;
				default:
					if (s_hostedPanels.Count == 0)
					{
						return;
					}
					num = 11;
					continue;
				case 16:
					s_hostedPanels.RemoveAt(num2);
					goto IL_011f;
				case 14:
					s_hostedPanels.Clear();
					return;
				case 1:
					storyComponent = (StoryComponent)obj2;
					if (storyComponent != null)
					{
						num = 10;
						continue;
					}
					goto IL_02b6;
				case 15:
					panel = s_hostedPanels[num2].Panel;
					num = ((UnityEngine.Object)(panel) == (UnityEngine.Object)(null) ? 16 : 3);
					continue;
				case 7:
					{
						obj = ((Entity)(scene)).GetComponent<StoryComponent>();
						break;
					}
					IL_011f:
					num = 8;
					continue;
					IL_02b6:
					num = 14;
					continue;
					IL_0216:
					num = 13;
					continue;
				}
				obj2 = obj;
				num = 1;
			}
		}

		public static void TryMountHostedPanels()
		{
			LobbyAvatarCameraGuideHold.TryReparentHostedPanels();
		}

		private static bool IsHostedPanelMounted(HostedPanel hosted)
		{
			int num = 5;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					transform = ((Transform)(_interactionGuidanceItemRoot)).parent;
					num = ((!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null)) ? 1 : 0);
					break;
				case 4:
					if ((UnityEngine.Object)(_interactionGuidanceItemRoot) == (UnityEngine.Object)(null))
					{
						goto IL_0062;
					}
					num = 2;
					break;
				default:
					if (!(UnityEngine.Object)(hosted.Panel) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0062;
				case 0:
					return (UnityEngine.Object)(((Transform)(((GameObject)(hosted.Panel)).transform)).parent) == (UnityEngine.Object)(transform);
				case 3:
					return (byte)(0) != 0;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_0062:
					num = 3;
					break;
				}
			}
		}

		private static void StretchFull(RectTransform rect)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(rect) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((RectTransform)(rect)).anchorMin = (Vector2.zero);
					((RectTransform)(rect)).anchorMax = (Vector2.one);
					((RectTransform)(rect)).pivot = (new Vector2(1671585825, 1671585825));
					((RectTransform)(rect)).anchoredPosition3D = (Vector3.zero);
					((RectTransform)(rect)).sizeDelta = (Vector2.zero);
					((Transform)(rect)).localScale = (Vector3.one);
					((Transform)(rect)).localRotation = (Quaternion.identity);
					return;
				}
				num = 0;
			}
		}

		private unsafe static bool IsLobbyStoryAvatarSession()
		{
			int num = 0;
			DisplayContext displayContext = default;
			LobbySlotPlan lobbySlotPlan = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					obj2 = null;
					goto IL_00a8;
				case 6:
					obj2 = ((DisplayContext)(displayContext)).GetExtra<LobbySlotPlan>();
					goto IL_00a8;
				case 5:
					return ((LobbySlotPlan)(lobbySlotPlan)).TryGetStoryAvatarSlot(out *(int*)((UIntPtr)(&num2)));
				case 4:
					if (!lobbySlotPlan.AvatarTransitionRunning)
					{
						num = 5;
						continue;
					}
					goto IL_0053;
				case 2:
					lobbySlotPlan = (LobbySlotPlan)obj;
					if (lobbySlotPlan != null)
					{
						num = 4;
						continue;
					}
					goto IL_0053;
				case 1:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00a8:
					obj = obj2;
					num = 2;
					continue;
					IL_0053:
					num = 1;
					continue;
				}
				DisplayContext displayContext2 = DisplayUtility.GetActiveContext((Scene)(YIUIComponent.ClientScene));
				if (displayContext2 == null)
				{
					displayContext = displayContext2;
					num = 3;
				}
				else
				{
					displayContext = displayContext2;
					num = 6;
				}
			}
		}

		public static void Register(DisplayVirtualCameraNode node)
		{
			if (node == null)
			{
				return;
			}
						goto __obf_state_214_default;
			__obf_state_214_0:
				if (LobbyAvatarCameraGuideHold.Current != node)
				{
					goto __obf_state_214_1;
				}
				goto IL_002e;
			__obf_state_214_default:
				if (LobbyAvatarCameraGuideHold.Current != null)
				{
					goto __obf_state_214_0;
				}
				goto IL_002e;
			__obf_state_214_1:
				LobbyAvatarCameraGuideHold.Unregister((DisplayVirtualCameraNode)(LobbyAvatarCameraGuideHold.Current));
				goto IL_002e;
			__obf_state_214_3:
				{
					LobbyAvatarCameraGuideHold.Current = (DisplayVirtualCameraNode)(node);
					Log.Info((string)(ZString.Format((string)("{0} 登记替代物镜头 槽位:{1} cam:{2}"), (string)("[AvatarCamHold]"), (string)(LobbyAvatarCameraGuideHold.FormatSlots((DisplayVirtualCameraNode)(node))), (node.cameraSlotIndex))));
					LobbyAvatarCameraGuideHold.RegisterTriggerListener();
					LobbyAvatarCameraGuideHold.NotifyGuideIcon((DisplayVirtualCameraNode)(node), (((byte)(1))) != 0);
					return;
				}
			IL_002e:
				goto __obf_state_214_3;


		}

		public static void Unregister(DisplayVirtualCameraNode node)
		{
			if (node == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					LobbyAvatarCameraGuideHold.UnRegisterTriggerListener();
					LobbyAvatarCameraGuideHold.NotifyGuideIcon((DisplayVirtualCameraNode)(node), (((byte)(0))) != 0);
					LobbyAvatarCameraGuideHold.Current = (DisplayVirtualCameraNode)(null);
					return;
				}
				if (LobbyAvatarCameraGuideHold.Current == node)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private static void RegisterTriggerListener()
		{
			if (_triggerListenerRegistered)
			{
				return;
			}
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					eventDispatcherComponent = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent == null)
					{
						return;
					}
					break;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_GuidedInteractionOnTrigger>)(new Action<Evt_GuidedInteractionOnTrigger>(OnGuidedInteractionOnTrigger)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					_triggerListenerRegistered = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
				num = 0;
			}
		}

		private static void UnRegisterTriggerListener()
		{
			if (!_triggerListenerRegistered)
			{
				return;
			}
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 3;
					continue;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_GuidedInteractionOnTrigger>)(new Action<Evt_GuidedInteractionOnTrigger>(OnGuidedInteractionOnTrigger)));
					goto case 0;
				case 3:
					_triggerListenerRegistered = (byte)(0) != 0;
					return;
				}
				EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
			}
		}

		private unsafe static void OnGuidedInteractionOnTrigger(Evt_GuidedInteractionOnTrigger evt)
		{
			int num = 4;
			int num2 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (num2 < 0)
					{
						return;
					}
					num = 2;
					break;
				case 2:
				{
					EventDispatcherComponent eventDispatcherComponent5 = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent5 == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent5;
						num = 3;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent5;
						num = 1;
					}
					break;
				}
				case 8:
					((EventDispatcherComponent)(eventDispatcherComponent3)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = "ClickLobbyStoryAvatar"
					}));
					goto case 5;
				case 3:
					return;
				case 7:
				{
					EventDispatcherComponent eventDispatcherComponent4 = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent4 == null)
					{
						eventDispatcherComponent3 = eventDispatcherComponent4;
						num = 5;
					}
					else
					{
						eventDispatcherComponent3 = eventDispatcherComponent4;
						num = 8;
					}
					break;
				}
				default:
					if (!DisplayUtility.IsTouchBlockedByCameraOut())
					{
						num = 7;
						break;
					}
					return;
				case 0:
					if (!LobbyAvatarCameraGuideHold.TryGetFocusStorySlot((DisplayVirtualCameraNode)(LobbyAvatarCameraGuideHold.Current), out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3))))
					{
						return;
					}
					num = 6;
					break;
				case 5:
					num = 0;
					break;
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent = eventDispatcherComponent2;
					int eventType = 0;
					int[] array = new int[1];
					array[0] = num2;
					((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((new DisplayEvent((DisplayEventType)eventType, array)));
					return;
				}
				}
			}
		}

		public static string GetAvatarGuideIconName(int avatarStoryID)
		{
			switch (0)
			{
			default:
			{
				List<CCharacterPersonalStory>.Enumerator enumerator = ((TbCharacterPersonalStory)(((Tables)(CfgManager.tables)).TbCharacterPersonalStory)).DataList.GetEnumerator();
				try
				{
					CCharacterPersonalStory current = default;
					while (true)
					{
						IL_0093:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (((CCharacterPersonalStory)(current)).StoryID == avatarStoryID)
								{
									num = 2;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 3;
									continue;
								}
								break;
							case 2:
								return ((CCharacterPersonalStory)(current)).AvatarGuideIcon;
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0046;
								}
								num = 1;
								continue;
							}
							goto IL_0093;
							continue;
							end_IL_0046:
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
				return null;
			}
			}
		}

		public static string GetSlotGuideIconName(int slotIndex)
		{
			int num = 2;
			LobbyPersonalStoryAvatarFlow lobbyPersonalStoryAvatarFlow = default;
			LobbySlotFlow lobbySlotFlow = default;
			LobbyActivityPerformanceFlow lobbyActivityPerformanceFlow = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return LobbyAvatarCameraGuideHold.GetAvatarGuideIconName((((LobbyPersonalStoryAvatarFlow)(lobbyPersonalStoryAvatarFlow)).StoryID));
				case 3:
					lobbyPersonalStoryAvatarFlow = lobbySlotFlow as LobbyPersonalStoryAvatarFlow;
					if (lobbyPersonalStoryAvatarFlow != null)
					{
						num = 0;
						break;
					}
					return null;
				default:
					lobbySlotFlow = LobbyAvatarCameraGuideHold.GetSlotFlow((slotIndex));
					lobbyActivityPerformanceFlow = lobbySlotFlow as LobbyActivityPerformanceFlow;
					num = ((lobbyActivityPerformanceFlow != null) ? 1 : 3);
					break;
				case 1:
					return ((LobbyActivityPerformanceFlow)(lobbyActivityPerformanceFlow)).GuideIcon;
				}
			}
		}

		public unsafe static LobbySlotFlow GetSlotFlow(int slotIndex)
		{
			int num = 5;
			LobbySlotPlan lobbySlotPlan = default;
			LobbySlotPlan.SlotData slotData = default;
			DisplayContext displayContext = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					if (!((LobbySlotPlan)(lobbySlotPlan)).TryGetSlot((slotIndex), out *(LobbySlotPlan.SlotData*)((UIntPtr)(&slotData))))
					{
						goto IL_0069;
					}
					num = 2;
					continue;
				case 0:
					obj = ((DisplayContext)(displayContext)).GetExtra<LobbySlotPlan>();
					goto IL_0098;
				case 1:
					lobbySlotPlan = (LobbySlotPlan)obj2;
					if (lobbySlotPlan != null)
					{
						num = 4;
						continue;
					}
					goto IL_0069;
				case 3:
					obj = null;
					goto IL_0098;
				case 2:
					{
						return slotData.Flow;
					}
					IL_0098:
					obj2 = obj;
					num = 1;
					continue;
					IL_0069:
					return null;
				}
				DisplayContext displayContext2 = DisplayUtility.GetActiveContext((Scene)(YIUIComponent.ClientScene));
				if (displayContext2 == null)
				{
					displayContext = displayContext2;
					num = 3;
				}
				else
				{
					displayContext = displayContext2;
					num = 0;
				}
			}
		}

		private unsafe static void NotifyGuideIcon(DisplayVirtualCameraNode node, bool visible)
		{
			int num = 0;
			int slotIndex = default;
			int avatarStoryID = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_GuidedInteractionPanelVisible)(new Evt_GuidedInteractionPanelVisible
					{
						Visible = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
					}));
					return;
				case 1:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_GuidedInteractionPanelVisible)(new Evt_GuidedInteractionPanelVisible
					{
						Visible = visible,
						SlotIndex = slotIndex,
						AvatarStoryID = avatarStoryID
					}));
					return;
				}
				if (LobbyAvatarCameraGuideHold.TryGetFocusStorySlot((DisplayVirtualCameraNode)(node), out *(int*)((UIntPtr)(&slotIndex)), out *(int*)((UIntPtr)(&avatarStoryID))))
				{
					num = 1;
					continue;
				}
				if (!visible)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		public unsafe static bool? QueryInteractionPanelVisible(GameObject panelObj = null)
		{
			int num = 8;
			int num2 = default;
			int num3 = default;
			StoryComponent storyComponent = default;
			LobbySlotPlan lobbySlotPlan = default;
			object obj2 = default;
			DisplayContext displayContext = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 10:
					if (LobbyAvatarCameraGuideHold.TryGetFocusStorySlot((DisplayVirtualCameraNode)(LobbyAvatarCameraGuideHold.Current), out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3))))
					{
						num = 6;
						continue;
					}
					goto IL_007d;
				case 1:
					if (!((StoryComponent)(storyComponent)).IsRunning((((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).StoryID)))
					{
						goto IL_0058;
					}
					num = 13;
					continue;
				case 14:
					return null;
				case 5:
					lobbySlotPlan = (LobbySlotPlan)obj2;
					if (lobbySlotPlan != null)
					{
						num = 4;
						continue;
					}
					goto IL_00c2;
				case 2:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (storyComponent != null)
					{
						num = 1;
						continue;
					}
					goto IL_0058;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					obj = null;
					goto IL_0202;
				case 13:
					if (LobbyAvatarCameraGuideHold.Current != null)
					{
						num = 10;
						continue;
					}
					goto IL_007d;
				case 3:
					return null;
				case 4:
					if (!((LobbySlotPlan)(lobbySlotPlan)).TryGetStoryAvatarSlot(out *(int*)((UIntPtr)(&num3))))
					{
						goto IL_00c2;
					}
					num = 11;
					continue;
				case 11:
					num = (lobbySlotPlan.AvatarTransitionRunning ? 3 : 2);
					continue;
				case 0:
					obj = ((DisplayContext)(displayContext)).GetExtra<LobbySlotPlan>();
					goto IL_0202;
				case 9:
					return null;
				case 6:
					{
						return LobbyAvatarCameraGuideHold.IsPanelOfSlot((GameObject)(panelObj), (num2));
					}
					IL_007d:
					num = 12;
					continue;
					IL_0202:
					obj2 = obj;
					num = 5;
					continue;
					IL_0058:
					num = 9;
					continue;
					IL_00c2:
					num = 14;
					continue;
				}
				DisplayContext displayContext2 = DisplayUtility.GetActiveContext((Scene)(YIUIComponent.ClientScene));
				if (displayContext2 == null)
				{
					displayContext = displayContext2;
					num = 7;
				}
				else
				{
					displayContext = displayContext2;
					num = 0;
				}
			}
		}

		public static bool ShouldShowPanel(GameObject panelObj, Evt_GuidedInteractionPanelVisible evt)
		{
			int num;
			if (evt != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003b;
			IL_003b:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					return LobbyAvatarCameraGuideHold.IsPanelOfSlot((GameObject)(panelObj), (evt.SlotIndex));
				case 1:
					return (byte)(0) != 0;
				}
				if (!evt.Visible)
				{
					break;
				}
				num = 2;
			}
			goto IL_003b;
		}

		private static bool IsPanelOfSlot(GameObject panelObj, int slotIndex)
		{
			int num = 1;
			HostedPanel hostedPanel = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
					num = ((hostedPanel.Slots.Count == 0) ? 3 : 8);
					break;
				default:
					if (!(UnityEngine.Object)(panelObj) != (UnityEngine.Object)(null))
					{
						obj = null;
						goto IL_00ea;
					}
					num = 5;
					break;
				case 3:
					return (byte)(1) != 0;
				case 5:
					obj = LobbyAvatarCameraGuideHold.FindHostedPanel((GameObject)(panelObj));
					goto IL_00ea;
				case 6:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 4:
					hostedPanel = (HostedPanel)obj2;
					num = ((hostedPanel == null) ? 2 : 0);
					break;
				case 0:
					num = (LobbyAvatarCameraGuideHold.IsHostedPanelMounted((LobbyAvatarCameraGuideHold.HostedPanel)(hostedPanel)) ? 7 : 6);
					break;
				case 8:
					{
						return hostedPanel.Slots.Contains(slotIndex);
					}
					IL_00ea:
					obj2 = obj;
					num = 4;
					break;
				}
			}
		}

		public unsafe static bool TryGetFocusStorySlot(DisplayVirtualCameraNode node, out int slotIndex, out int avatarStoryID)
		{
			int num = 8;
			int num3 = default;
			DisplayContext displayContext2 = default;
			LobbySlotPlan.SlotData slotData = default;
			LobbySlotPlan lobbySlotPlan = default;
			object obj3 = default;
			int num2 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 15:
					return (byte)(0) != 0;
				case 5:
					if (node.slotIndices.Count == 0)
					{
						goto IL_00bf;
					}
					num = 12;
					break;
				case 1:
					num3 = 0;
					goto IL_0188;
				case 14:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0188;
				case 9:
					obj = ((DisplayContext)(displayContext2)).GetExtra<LobbySlotPlan>();
					goto IL_0244;
				case 12:
				{
					DisplayContext displayContext = DisplayUtility.GetActiveContext((Scene)(((Node)(node)).ClientScene()));
					if (displayContext == null)
					{
						displayContext2 = displayContext;
						num = 6;
					}
					else
					{
						displayContext2 = displayContext;
						num = 9;
					}
					break;
				}
				case 7:
					if (((LobbySlotPlan.SlotData*)((nint)(&slotData)))->IsStoryAvatar)
					{
						num = 2;
						break;
					}
					goto IL_00a7;
				case 10:
					lobbySlotPlan = (LobbySlotPlan)obj3;
					num = ((lobbySlotPlan != null) ? 1 : 11);
					break;
				case 2:
					slotIndex = num2;
					avatarStoryID = ((LobbySlotPlan.SlotData*)((nint)(&slotData)))->AvatarStoryID;
					return (byte)(1) != 0;
				case 13:
					num = ((num3 >= node.slotIndices.Count) ? 3 : 0);
					break;
				case 4:
					if (obj2 != null)
					{
						num = 5;
						break;
					}
					goto IL_00bf;
				case 0:
					num2 = node.slotIndices[num3];
					if (((LobbySlotPlan)(lobbySlotPlan)).TryGetSlot((num2), out *(LobbySlotPlan.SlotData*)((UIntPtr)(&slotData))))
					{
						num = 7;
						break;
					}
					goto IL_00a7;
				default:
					slotIndex = -1;
					avatarStoryID = 0;
					obj2 = node?.slotIndices;
					num = 4;
					break;
				case 6:
					obj = null;
					goto IL_0244;
				case 11:
					return (byte)(0) != 0;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00bf:
					num = 15;
					break;
					IL_00a7:
					num = 14;
					break;
					IL_0244:
					obj3 = obj;
					num = 10;
					break;
					IL_0188:
					num = 13;
					break;
				}
			}
		}

		public static bool IsHolding(Cutscene cutscene)
		{
			return DisplayCameraIdleHold.IsHolding((Cutscene)(cutscene));
		}

		public unsafe static string DumpStatus()
		{
			int num = 7;
			DisplayVirtualCameraNode displayVirtualCameraNode = default;
			BasePlayAnimationClip basePlayAnimationClip = default;
			Cutscene cutscene = default;
			BasePlayAnimationClip basePlayAnimationClip2 = default;
			float num35 = default;
			float num32 = default;
			float num30 = default;
			float num28 = default;
			int num26 = default;
			float num24 = default;
			float num22 = default;
			int num20 = default;
			int num18 = default;
			int num16 = default;
			int num14 = default;
			object obj9 = default;
			object obj7 = default;
			object obj5 = default;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			float num6 = default;
			float num7 = default;
			int num8 = default;
			float num9 = default;
			float num10 = default;
			float num11 = default;
			float num12 = default;
			while (true)
			{
				float num34;
				object obj4;
				object obj6;
				object obj8;
				int num13;
				int num15;
				int num17;
				int num19;
				float num21;
				float num23;
				int num25;
				float num27;
				float num29;
				float num31;
				float num33;
				switch (num)
				{
				default:
					displayVirtualCameraNode = LobbyAvatarCameraGuideHold.Current;
					num = ((displayVirtualCameraNode == null) ? 5 : 1);
					break;
				case 3:
					return ZString.Format((string)("{0} 替代物镜头 槽位:{1} cam:{2} cutscene/Idle clip 不可用"), (string)("[AvatarCamHold]"), (string)(LobbyAvatarCameraGuideHold.FormatSlots((DisplayVirtualCameraNode)(displayVirtualCameraNode))), (displayVirtualCameraNode.cameraSlotIndex));
				case 5:
					return ZString.Format((string)("{0} 当前镜头不是替代物镜头"), (string)("[AvatarCamHold]"));
				case 2:
					num34 = ((AnimationClip)(basePlayAnimationClip.animationClip)).length;
					goto IL_0225;
				case 4:
					if (!DisplayVirtualCameraAnimHelper.TryGetIdleOutClips((Cutscene)(cutscene), out *(BasePlayAnimationClip*)((UIntPtr)(&basePlayAnimationClip)), out *(BasePlayAnimationClip*)((UIntPtr)(&basePlayAnimationClip2))))
					{
						goto IL_019a;
					}
					num = 6;
					break;
				case 9:
				{
					float num36 = num35;
					string text = LobbyAvatarCameraGuideHold.FormatSlots((DisplayVirtualCameraNode)(displayVirtualCameraNode));
					int cameraSlotIndex = displayVirtualCameraNode.cameraSlotIndex;
					bool guideHolding = displayVirtualCameraNode.guideHolding;
					bool showHolding = displayVirtualCameraNode.showHolding;
					int holdLoops = displayVirtualCameraNode.holdLoops;
					float holdPausePoint = displayVirtualCameraNode.holdPausePoint;
					float num37 = ((Cutscene)(cutscene)).currentTime;
					bool flag = ((Cutscene)(cutscene)).isPaused;
					float num38 = ((Slate.ActionClip)(basePlayAnimationClip)).startTime;
					float num39 = ((Slate.ActionClip)(basePlayAnimationClip)).startTime + ((Slate.ActionClip)(basePlayAnimationClip)).length;
					if (!(UnityEngine.Object)(basePlayAnimationClip2) != (UnityEngine.Object)(null))
					{
						num32 = num36;
						num30 = num39;
						num28 = num38;
						num26 = (flag ? 1 : 0);
						num24 = num37;
						num22 = holdPausePoint;
						num20 = holdLoops;
						num18 = (showHolding ? 1 : 0);
						num16 = (guideHolding ? 1 : 0);
						num14 = cameraSlotIndex;
						obj9 = text;
						obj7 = "[AvatarCamHold]";
						obj5 = "{0} 槽位:{1} cam:{2} 引导扣住:{3} 交互扣住:{4} 循环:{5} 暂停点:{6:F3} | 当前:{7:F3} 暂停:{8} | Idle[{9:F3}, {10:F3}] 动画长:{11:F3} | Out起点:{12:F3} | 总长:{13:F3}";
						num = 10;
					}
					else
					{
						num32 = num36;
						num30 = num39;
						num28 = num38;
						num26 = (flag ? 1 : 0);
						num24 = num37;
						num22 = holdPausePoint;
						num20 = holdLoops;
						num18 = (showHolding ? 1 : 0);
						num16 = (guideHolding ? 1 : 0);
						num14 = cameraSlotIndex;
						obj9 = text;
						obj7 = "[AvatarCamHold]";
						obj5 = "{0} 槽位:{1} cam:{2} 引导扣住:{3} 交互扣住:{4} 循环:{5} 暂停点:{6:F3} | 当前:{7:F3} 暂停:{8} | Idle[{9:F3}, {10:F3}] 动画长:{11:F3} | Out起点:{12:F3} | 总长:{13:F3}";
						num = 0;
					}
					break;
				}
				case 0:
					obj4 = obj5;
					obj6 = obj7;
					obj8 = obj9;
					num13 = num14;
					num15 = num16;
					num17 = num18;
					num19 = num20;
					num21 = num22;
					num23 = num24;
					num25 = num26;
					num27 = num28;
					num29 = num30;
					num31 = num32;
					num33 = ((Slate.ActionClip)(basePlayAnimationClip2)).startTime;
					goto IL_027f;
				case 6:
					if (!(UnityEngine.Object)(basePlayAnimationClip.animationClip) != (UnityEngine.Object)(null))
					{
						num34 = 1913848805;
						goto IL_0225;
					}
					num = 2;
					break;
				case 10:
					obj4 = obj5;
					obj6 = obj7;
					obj8 = obj9;
					num13 = num14;
					num15 = num16;
					num17 = num18;
					num19 = num20;
					num21 = num22;
					num23 = num24;
					num25 = num26;
					num27 = num28;
					num29 = num30;
					num31 = num32;
					num33 = 943836882;
					goto IL_027f;
				case 1:
					cutscene = ((CutsceneNodeBase)(displayVirtualCameraNode)).cutscene;
					if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_019a;
				case 8:
					{
						return ZString.Format((string)(obj), (string)(obj2), (string)(obj3), (num2), (((byte)num3)) != 0, (((byte)num4)) != 0, (num5), (num6), (num7), (((byte)num8)) != 0, (num9), (num10), (num11), (num12), (((Cutscene)(cutscene)).length));
					}
					IL_0225:
					num35 = num34;
					num = 9;
					break;
					IL_027f:
					num12 = num33;
					num11 = num31;
					num10 = num29;
					num9 = num27;
					num8 = num25;
					num7 = num23;
					num6 = num21;
					num5 = num19;
					num4 = num17;
					num3 = num15;
					num2 = num13;
					obj3 = obj8;
					obj2 = obj6;
					obj = obj4;
					num = 8;
					break;
					IL_019a:
					num = 3;
					break;
				}
			}
		}

		private static string FormatSlots(DisplayVirtualCameraNode node)
		{
			return DisplayCameraIdleHold.FormatSlots((DisplayVirtualCameraNode)(node));
		}
	}
}
