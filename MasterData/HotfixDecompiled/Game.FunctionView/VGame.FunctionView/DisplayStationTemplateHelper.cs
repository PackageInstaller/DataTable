namespace VGame.FunctionView
{
	public static class DisplayStationTemplateHelper
	{
		private static Dictionary<string, int> s_stationTemplateIDByPath;

		private static object s_stationTemplateTable;

		public static void RegisterActorToSlot(int slotIndex, GameObject actor, int characterID)
		{
			int num = 16;
			ActorSlotInfo actorSlotInfo7 = default;
			List<string> list = default;
			ActorSlotInfo actorSlotInfo8 = default;
			Dictionary<string, Transform> dictionary = default;
			ActorSlotInfo actorSlotInfo = default;
			List<ActorSlotInfo> actorSlots = default;
			ActorSlotInfo actorSlotInfo5 = default;
			Dictionary<string, Transform> dictionary2 = default;
			List<Transform> list2 = default;
			ActorSlotInfo actorSlotInfo11 = default;
			ActorSlotInfo actorSlotInfo4 = default;
			while (true)
			{
				ActorSlotInfo actorSlotInfo9;
				ActorSlotInfo actorSlotInfo2;
				ActorSlotInfo actorSlotInfo10;
				switch (num)
				{
				case 4:
					actorSlotInfo9 = actorSlotInfo7;
					list.Clear();
					goto IL_0238;
				case 7:
					actorSlotInfo9 = actorSlotInfo7;
					goto IL_0238;
				case 9:
				{
					ActorSlotInfo actorSlotInfo13 = actorSlotInfo8;
					actorSlotInfo13.actor = actor;
					actorSlotInfo13.characterID = characterID;
					Dictionary<string, Transform> boneCacheMap = actorSlotInfo13.boneCacheMap;
					if (boneCacheMap == null)
					{
						dictionary = boneCacheMap;
						num = 14;
					}
					else
					{
						dictionary = boneCacheMap;
						num = 5;
					}
					break;
				}
				case 15:
				{
					ActorSlotInfo actorSlotInfo6 = actorSlotInfo;
					List<string> relativeLogicCameraGroupSlogTag = actorSlotInfo6.relativeLogicCameraGroupSlogTag;
					if (relativeLogicCameraGroupSlogTag == null)
					{
						list = relativeLogicCameraGroupSlogTag;
						actorSlotInfo7 = actorSlotInfo6;
						num = 7;
					}
					else
					{
						list = relativeLogicCameraGroupSlogTag;
						actorSlotInfo7 = actorSlotInfo6;
						num = 4;
					}
					break;
				}
				case 11:
					actorSlots = StationTemplateManager.instance.actorSlots;
					goto IL_0063;
				case 6:
					actorSlotInfo2 = actorSlotInfo5;
					dictionary2.Clear();
					goto IL_020d;
				case 12:
				{
					ActorSlotInfo actorSlotInfo12 = actorSlots[slotIndex];
					List<Transform> initPoseHanging = actorSlotInfo12.initPoseHanging;
					if (initPoseHanging == null)
					{
						list2 = initPoseHanging;
						actorSlotInfo11 = actorSlotInfo12;
						num = 10;
					}
					else
					{
						list2 = initPoseHanging;
						actorSlotInfo11 = actorSlotInfo12;
						num = 8;
					}
					break;
				}
				case 10:
					actorSlotInfo10 = actorSlotInfo11;
					goto IL_01e2;
				case 8:
					actorSlotInfo10 = actorSlotInfo11;
					list2.Clear();
					goto IL_01e2;
				case 0:
					actorSlotInfo2 = actorSlotInfo5;
					goto IL_020d;
				case 13:
					actorSlots.Add(new ActorSlotInfo
					{
						slot = null,
						actor = null,
						relativeLogicCameraGroupSlogTag = new List<string>(),
						boneCacheMap = new Dictionary<string, Transform>(),
						initBoneCacheMap = new Dictionary<string, Transform>(),
						initPoseHanging = new List<Transform>()
					});
					goto IL_0063;
				case 2:
					num = ((actorSlots.Count > slotIndex) ? 12 : 13);
					break;
				case 14:
					return;
				case 1:
					if (!(UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					return;
				case 3:
				{
					ActorSlotInfo actorSlotInfo3 = actorSlotInfo4;
					Dictionary<string, Transform> initBoneCacheMap = actorSlotInfo3.initBoneCacheMap;
					if (initBoneCacheMap == null)
					{
						dictionary2 = initBoneCacheMap;
						actorSlotInfo5 = actorSlotInfo3;
						num = 0;
					}
					else
					{
						dictionary2 = initBoneCacheMap;
						actorSlotInfo5 = actorSlotInfo3;
						num = 6;
					}
					break;
				}
				default:
					if (!(UnityEngine.Object)(StationTemplateManager.instance) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 5:
					{
						dictionary.Clear();
						return;
					}
					IL_020d:
					actorSlotInfo = actorSlotInfo2;
					num = 15;
					break;
					IL_0063:
					num = 2;
					break;
					IL_0238:
					actorSlotInfo8 = actorSlotInfo9;
					num = 9;
					break;
					IL_01e2:
					actorSlotInfo4 = actorSlotInfo10;
					num = 3;
					break;
				}
			}
		}

		public static int GetStationTemplateIDByPath(string stationTemplatePath)
		{
			int num = 0;
			TbCEditorStationTemplate tbCEditorStationTemplate = default;
			CEditorStationTemplate current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (s_stationTemplateTable == tbCEditorStationTemplate)
					{
						break;
					}
					goto IL_0029;
				default:
					if (!string.IsNullOrEmpty(stationTemplatePath))
					{
						num = 3;
						continue;
					}
					return -1;
				case 3:
					tbCEditorStationTemplate = ((Tables)(CfgManager.tables)).TbCEditorStationTemplate;
					if (s_stationTemplateIDByPath != null)
					{
						num = 1;
						continue;
					}
					goto IL_0029;
				case 2:
					{
						s_stationTemplateIDByPath = new Dictionary<string, int>();
						List<CEditorStationTemplate>.Enumerator enumerator = ((TbCEditorStationTemplate)(tbCEditorStationTemplate)).DataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_012b:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 3:
										s_stationTemplateIDByPath.TryAdd(((CEditorStationTemplate)(current)).FileName, ((CEditorStationTemplate)(current)).ID);
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										if (!string.IsNullOrEmpty(((CEditorStationTemplate)(current)).FileName))
										{
											num = 3;
											continue;
										}
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_00a6;
									}
									goto IL_012b;
									continue;
									end_IL_00a6:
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
						s_stationTemplateTable = tbCEditorStationTemplate;
						break;
					}
					IL_0029:
					num = 2;
					continue;
				}
				break;
			}
			switch (0)
			{
			default:
			{
				if (!s_stationTemplateIDByPath.TryGetValue(stationTemplatePath, out var value))
				{
					return -1;
				}
				return value;
			}
			}
		}

		public static void UnregisterActorFromSlot(int slotIndex)
		{
			int num = 3;
			List<ActorSlotInfo> actorSlots = default;
			Dictionary<string, Transform> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 5:
					if (slotIndex < actorSlots.Count)
					{
						num = 2;
						break;
					}
					return;
				case 1:
					dictionary.Clear();
					return;
				case 4:
					actorSlots = StationTemplateManager.instance.actorSlots;
					if (slotIndex >= 0)
					{
						num = 5;
						break;
					}
					return;
				case 2:
				{
					ActorSlotInfo actorSlotInfo = actorSlots[slotIndex];
					actorSlotInfo.actor = null;
					actorSlotInfo.characterID = ExprUtility.Multiply((-1691519837), (0));
					Dictionary<string, Transform> boneCacheMap = actorSlotInfo.boneCacheMap;
					if (boneCacheMap == null)
					{
						dictionary = boneCacheMap;
						num = 0;
					}
					else
					{
						dictionary = boneCacheMap;
						num = 1;
					}
					break;
				}
				default:
					if (!(UnityEngine.Object)(StationTemplateManager.instance) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				}
			}
		}

		public static GameObject TryGetActor(int slotIndex)
		{
			int num = 5;
			List<ActorSlotInfo> list = default;
			object obj = default;
			StorySceneManager storySceneManager = default;
			ActorSlotInfo actorSlotInfo = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					if (StationTemplateManager.HasInstance())
					{
						num = 7;
						break;
					}
					goto IL_0064;
				case 6:
					obj2 = null;
					goto IL_00dd;
				case 0:
					list = (List<ActorSlotInfo>)obj;
					if (list != null)
					{
						num = 1;
						break;
					}
					goto IL_006d;
				case 8:
				{
					StorySceneManager storySceneManager2 = StationTemplateManager.instance;
					if ((object)storySceneManager2 == null)
					{
						storySceneManager = storySceneManager2;
						num = 6;
					}
					else
					{
						storySceneManager = storySceneManager2;
						num = 4;
					}
					break;
				}
				case 1:
					if (slotIndex < list.Count)
					{
						num = 2;
						break;
					}
					goto IL_006d;
				case 4:
					obj2 = storySceneManager.actorSlots;
					goto IL_00dd;
				case 7:
					if (slotIndex < 0)
					{
						goto IL_0064;
					}
					num = 8;
					break;
				case 2:
				{
					ActorSlotInfo actorSlotInfo2 = list[slotIndex];
					if (actorSlotInfo2 == null)
					{
						actorSlotInfo = actorSlotInfo2;
						num = 9;
					}
					else
					{
						actorSlotInfo = actorSlotInfo2;
						num = 3;
					}
					break;
				}
				case 9:
					return null;
				case 3:
					{
						return actorSlotInfo.actor;
					}
					IL_0064:
					return null;
					IL_006d:
					return null;
					IL_00dd:
					obj = obj2;
					num = 0;
					break;
				}
			}
		}

		public static void ClearAllActorSlots()
		{
			int num = 3;
			StorySceneManager storySceneManager = default;
			bool flag = default;
			int num3 = default;
			GameObject gameObject = default;
			object obj2 = default;
			ActorSlotInfo actorSlotInfo = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					storySceneManager = StationTemplateManager.instance;
					if ((UnityEngine.Object)(storySceneManager) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 7;
					break;
				default:
					if (StationTemplateManager.HasInstance())
					{
						num = 1;
						break;
					}
					return;
				case 2:
					num2 = ((UnityEngine.Object)(storySceneManager.stationTemplate.stationTemplate) != (UnityEngine.Object)(null) ? 1 : 0);
					goto IL_00f3;
				case 0:
					if (storySceneManager.actorSlots.Count == 0)
					{
						return;
					}
					goto IL_00a5;
				case 6:
					num2 = 0;
					goto IL_00f3;
				case 7:
					num = ((storySceneManager.stationTemplate == null) ? 6 : 2);
					break;
				case 5:
					flag = (byte)num3 != 0;
					if (!flag)
					{
						num = 0;
						break;
					}
					goto IL_00a5;
				case 4:
					{
						Transform transform = DialogueManager.Actors;
						List<ActorSlotInfo>.Enumerator enumerator = storySceneManager.actorSlots.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0149:
								num = 3;
								while (true)
								{
									object obj;
									switch (num)
									{
									case 6:
										((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(transform), (((byte)(1))) != 0);
										break;
									case 2:
										gameObject = (GameObject)obj2;
										if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) && flag)
										{
											num = 0;
											continue;
										}
										break;
									case 4:
										obj = actorSlotInfo.actor;
										goto IL_0230;
									default:
									{
										ActorSlotInfo current = enumerator.Current;
										if (current == null)
										{
											actorSlotInfo = current;
											num = 5;
										}
										else
										{
											actorSlotInfo = current;
											num = 4;
										}
										continue;
									}
									case 0:
										if (((Transform)(((GameObject)(gameObject)).transform)).IsChildOf((Transform)(((GameObject)(storySceneManager.stationTemplate.stationTemplate)).transform)))
										{
											num = 6;
											continue;
										}
										break;
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0124;
										}
										num = 1;
										continue;
									case 5:
										{
											obj = null;
											goto IL_0230;
										}
										IL_0230:
										obj2 = obj;
										num = 2;
										continue;
									}
									goto IL_0149;
									continue;
									end_IL_0124:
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
						((StorySceneManager)(storySceneManager)).CleanUpRuntimeDataRelevantToStationTemplate();
						return;
					}
					IL_00f3:
					num3 = num2;
					num = 5;
					break;
					IL_00a5:
					num = 4;
					break;
				}
			}
		}
	}
}
