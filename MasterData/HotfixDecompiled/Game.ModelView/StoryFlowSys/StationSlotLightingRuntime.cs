namespace StoryFlowSys
{
	public static class StationSlotLightingRuntime
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public CutsceneCultivationCondition condition;

			internal (EWeatherType weather, EScheduleMomentType moment) <ApplyStationSlotLight>b__0()
			{
				return (weather: condition.WeatherType, moment: condition.ScheduleMomentType);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			public EScheduleMomentType moment;

			internal (EWeatherType weather, EScheduleMomentType moment) <ApplyDisplayStationSlotLight>b__0()
			{
				return (weather: (EWeatherType)(0), moment: moment);
			}
		}

		private static bool initialized;

		public static void Initialize()
		{
			if (!initialized)
			{
				switch (0)
				{
				}
				StorySceneManager.ActorBoundToStationSlot = (Action<int, int, GameObject, GameObject>)Delegate.Combine(StorySceneManager.ActorBoundToStationSlot, new Action<int, int, GameObject, GameObject>(ApplyStationSlotLight));
				StorySceneManager.ActorUnbindingFromStationSlot = (Action<int, int, GameObject>)Delegate.Combine(StorySceneManager.ActorUnbindingFromStationSlot, new Action<int, int, GameObject>(ClearStationSlotLightInternal));
				initialized = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
		}

		public static void Shutdown()
		{
			if (initialized)
			{
				switch (0)
				{
				}
				StorySceneManager.ActorBoundToStationSlot = (Action<int, int, GameObject, GameObject>)Delegate.Remove(StorySceneManager.ActorBoundToStationSlot, new Action<int, int, GameObject, GameObject>(ApplyStationSlotLight));
				StorySceneManager.ActorUnbindingFromStationSlot = (Action<int, int, GameObject>)Delegate.Remove(StorySceneManager.ActorUnbindingFromStationSlot, new Action<int, int, GameObject>(ClearStationSlotLightInternal));
				initialized = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
		}

		private static void ApplyStationSlotLight(int stationTemplateID, int slotIndex, GameObject slot, GameObject actor)
		{
			int num = 8;
			int num4 = default;
			CharacterLightData characterLightData = default;
			StationSlotLightingBinding stationSlotLightingBinding = default;
			<>c__DisplayClass3_0 obj4 = default;
			object obj6 = default;
			CharMaterialController charMaterialController = default;
			<>c__DisplayClass3_0 obj3 = default;
			CutsceneCultivationCondition cutsceneCultivationCondition2 = default;
			<>c__DisplayClass3_0 obj2 = default;
			while (true)
			{
				object obj7;
				int num2;
				<>c__DisplayClass3_0 obj;
				CutsceneCultivationCondition cutsceneCultivationCondition;
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(slot) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					obj7 = null;
					goto IL_01ea;
				default:
					if ((UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 9:
				{
					int num3 = num4;
					characterLightData = StationSlotLightingRuntime.ResolveLightData((StationSlotLightingBinding)(stationSlotLightingBinding), (num3), ((((obj4.condition.LocalMomentOnly ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0, (Func<(EWeatherType weather, EScheduleMomentType moment)>)(new Func<(EWeatherType, EScheduleMomentType)>(obj4.<ApplyStationSlotLight>b__0)));
					goto IL_0165;
				}
				case 2:
					stationSlotLightingBinding = (StationSlotLightingBinding)obj6;
					characterLightData = null;
					if ((UnityEngine.Object)(stationSlotLightingBinding) != (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_0165;
				case 7:
					((CharMaterialController)(charMaterialController)).SetStationLightLayer((stationTemplateID), (slotIndex), (CharacterLightData)(characterLightData));
					if ((object)stationSlotLightingBinding != null)
					{
						num = 5;
						break;
					}
					return;
				case 10:
					obj3.condition = cutsceneCultivationCondition2;
					if (obj4.condition.LocalMomentOnly)
					{
						num = 11;
						break;
					}
					num2 = stationTemplateID;
					goto IL_0224;
				case 4:
					charMaterialController = CharMaterialController.FindBodyController((GameObject)(actor));
					if ((UnityEngine.Object)(charMaterialController) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 1:
					obj7 = ((GameObject)(slot)).GetComponent<StationSlotLightingBinding>();
					goto IL_01ea;
				case 12:
				{
					obj4 = new <>c__DisplayClass3_0();
					<>c__DisplayClass3_0 obj5 = obj4;
					if (!StationSlotLightingRuntime.HasConditionedTemplates((StationSlotLightingBinding)(stationSlotLightingBinding)))
					{
						obj2 = obj5;
						num = 6;
					}
					else
					{
						obj2 = obj5;
						num = 3;
					}
					break;
				}
				case 5:
					((StationSlotLightingBinding)(stationSlotLightingBinding)).RefreshRealtimeLightState();
					return;
				case 3:
					obj = obj2;
					cutsceneCultivationCondition = CutsceneCultivationCondition.Resolve((Cutscene)(null));
					goto IL_0214;
				case 6:
					obj = obj2;
					cutsceneCultivationCondition = default;
					goto IL_0214;
				case 11:
					{
						num2 = 0;
						goto IL_0224;
					}
					IL_0214:
					cutsceneCultivationCondition2 = cutsceneCultivationCondition;
					obj3 = obj;
					num = 10;
					break;
					IL_0165:
					num = 7;
					break;
					IL_0224:
					num4 = num2;
					num = 9;
					break;
					IL_01ea:
					obj6 = obj7;
					num = 2;
					break;
				}
			}
		}

		public static CharacterLightData ResolveLightData(StationSlotLightingBinding binding, int camTemplateID, bool matchWeather, Func<(EWeatherType weather, EScheduleMomentType moment)> getCondition)
		{
			int num = 3;
			CamTemplateConditionedLightTemplate current = default;
			CharacterLightData result = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (camTemplateID > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						continue;
					}
					break;
				default:
					if ((UnityEngine.Object)(binding) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 0;
					continue;
				case 2:
					if (binding.CamTemplateConditionedLightTemplates != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
				{
					List<CamTemplateConditionedLightTemplate>.Enumerator enumerator = binding.CamTemplateConditionedLightTemplates.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0127:
							num = 5;
							while (true)
							{
								CharacterLightData characterLightData;
								switch (num)
								{
								case 3:
									if (CamTemplateGroupUtility.IsSameGroup((current.CamTemplateID), (camTemplateID)))
									{
										num = 4;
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
								case 4:
								{
									ConditionedLightTemplate conditionedLightTemplate = StationSlotLightingRuntime.MatchConditioned((List<ConditionedLightTemplate>)(current.ConditionedLightTemplates), ((matchWeather ? ((byte)1) : ((byte)0))) != 0, (Func<(EWeatherType weather, EScheduleMomentType moment)>)(getCondition));
									if (conditionedLightTemplate != null)
									{
										characterLightData = conditionedLightTemplate.CharacterLightData;
										goto IL_0148;
									}
									num = 1;
									continue;
								}
								case 5:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0094;
									}
									num = 2;
									continue;
								case 1:
									characterLightData = current.CharacterLightData;
									goto IL_0148;
								case 0:
									{
										return result;
									}
									IL_0148:
									result = characterLightData;
									num = 0;
									continue;
								}
								goto IL_0127;
								continue;
								end_IL_0094:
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
					break;
				}
				}
				break;
			}
			num = 1;
			ConditionedLightTemplate conditionedLightTemplate2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return binding.CharacterLightData;
				case 2:
					return conditionedLightTemplate2.CharacterLightData;
				}
				conditionedLightTemplate2 = StationSlotLightingRuntime.MatchConditioned((List<ConditionedLightTemplate>)(binding.ConditionedLightTemplates), ((matchWeather ? ((byte)1) : ((byte)0))) != 0, (Func<(EWeatherType weather, EScheduleMomentType moment)>)(getCondition));
				num = ((conditionedLightTemplate2 != null) ? 2 : 0);
			}
		}

		private static bool HasConditionedTemplates(StationSlotLightingBinding binding)
		{
			int num = 1;
			CamTemplateConditionedLightTemplate current = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 5:
					if (binding.CamTemplateConditionedLightTemplates != null)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					num = ((UnityEngine.Object)(binding) == (UnityEngine.Object)(null) ? 2 : 0);
					continue;
				case 6:
					if (binding.ConditionedLightTemplates.Count > 0)
					{
						num = 3;
						continue;
					}
					goto IL_0077;
				case 0:
					if (binding.ConditionedLightTemplates != null)
					{
						num = 6;
						continue;
					}
					goto IL_0077;
				case 4:
					{
						List<CamTemplateConditionedLightTemplate>.Enumerator enumerator = binding.CamTemplateConditionedLightTemplates.GetEnumerator();
						try
						{
							while (true)
							{
								IL_013a:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (current.ConditionedLightTemplates.Count > 0)
										{
											num = 4;
											continue;
										}
										break;
									case 4:
										return (byte)(1) != 0;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00d8;
										}
										num = 2;
										continue;
									case 3:
										if (obj != null)
										{
											num = 1;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										obj = current?.ConditionedLightTemplates;
										num = 3;
										continue;
									}
									goto IL_013a;
									continue;
									end_IL_00d8:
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
						break;
					}
					IL_0077:
					num = 5;
					continue;
				}
				break;
			}
			return 0 switch
			{
				_ => (byte)(0) != 0, 
			};
		}

		private static ConditionedLightTemplate MatchConditioned(List<ConditionedLightTemplate> list, bool matchWeather, Func<(EWeatherType weather, EScheduleMomentType moment)> getCondition)
		{
			if (list != null)
			{
				int num = 1;
				ConditionedLightTemplate current = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						(EWeatherType, EScheduleMomentType) tuple = getCondition();
						EWeatherType item = tuple.Item1;
						EScheduleMomentType item2 = tuple.Item2;
						List<ConditionedLightTemplate>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00e0:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0065;
										}
										num = 1;
										continue;
									default:
										current = enumerator.Current;
										if (current == null)
										{
											break;
										}
										if (matchWeather)
										{
											num = 3;
											continue;
										}
										goto IL_00ba;
									case 3:
										if (current.WeatherType != item)
										{
											break;
										}
										goto IL_00ba;
									case 0:
										return current;
									case 4:
										{
											if (current.ScheduleMomentType == item2)
											{
												num = 0;
												continue;
											}
											break;
										}
										IL_00ba:
										num = 4;
										continue;
									}
									goto IL_00e0;
									continue;
									end_IL_0065:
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
					if (list.Count != 0 && getCondition != null)
					{
						num = 0;
						continue;
					}
					break;
				}
			}
			return null;
		}

		public static bool ApplyDisplayStationSlotLight(int stationTemplateID, int slotIndex, Transform slot, GameObject actor, EScheduleMomentType moment)
		{
			int num = 3;
			CharMaterialController charMaterialController = default;
			StationSlotLightingBinding stationSlotLightingBinding = default;
			<>c__DisplayClass7_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 7:
					charMaterialController = CharMaterialController.FindBodyController((GameObject)(actor));
					num = ((UnityEngine.Object)(charMaterialController) == (UnityEngine.Object)(null) ? 1 : 5);
					break;
				case 0:
					stationSlotLightingBinding = ((UnityEngine.Component)(slot)).GetComponent<StationSlotLightingBinding>();
					num = ((!(UnityEngine.Object)(stationSlotLightingBinding) == (UnityEngine.Object)(null)) ? 7 : 2);
					break;
				case 4:
					if (!(UnityEngine.Object)(slot) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0105;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					obj = new <>c__DisplayClass7_0();
					obj.moment = moment;
					if (!(UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0105;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					{
						CharacterLightData characterLightData = StationSlotLightingRuntime.ResolveLightData((StationSlotLightingBinding)(stationSlotLightingBinding), (0), (((byte)(0))) != 0, (Func<(EWeatherType weather, EScheduleMomentType moment)>)(new Func<(EWeatherType, EScheduleMomentType)>(obj.<ApplyDisplayStationSlotLight>b__0)));
						((CharMaterialController)(charMaterialController)).SetStationLightLayer((stationTemplateID), (slotIndex), (CharacterLightData)(characterLightData));
						((StationSlotLightingBinding)(stationSlotLightingBinding)).RefreshRealtimeLightState();
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0105:
					num = 6;
					break;
				}
			}
		}

		public static void ClearStationSlotLight(int stationTemplateID, int slotIndex, GameObject actor)
		{
			StationSlotLightingRuntime.ClearStationSlotLightInternal((stationTemplateID), (slotIndex), (GameObject)(actor));
		}

		private static void ClearStationSlotLightInternal(int stationTemplateID, int slotIndex, GameObject actor)
		{
			int num = 3;
			CharMaterialController charMaterialController = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 0:
				{
					CharMaterialController charMaterialController2 = CharMaterialController.FindBodyController((GameObject)(actor));
					if ((object)charMaterialController2 == null)
					{
						charMaterialController = charMaterialController2;
						num = 2;
					}
					else
					{
						charMaterialController = charMaterialController2;
						num = 1;
					}
					break;
				}
				case 2:
					return;
				case 1:
					((CharMaterialController)(charMaterialController)).ClearStationLightLayer((stationTemplateID), (slotIndex));
					return;
				}
			}
		}

		public static void ApplyActorCurrentStationLight(GameObject actor, int fallbackLogicalSlotID, int cultivationPosition = -1, bool hasCultivationPosition = false)
		{
			int num = 7;
			int num7 = default;
			int num8 = default;
			ActorSlotInfo actorSlotInfo = default;
			StorySceneManager storySceneManager = default;
			int num4 = default;
			int num10 = default;
			int num2 = default;
			int num3 = default;
			object obj = default;
			while (true)
			{
				int num6;
				int num5;
				object obj2;
				int num12;
				switch (num)
				{
				case 0:
					num6 = num7;
					num5 = num8;
					obj2 = actorSlotInfo.slot;
					goto IL_0215;
				case 14:
					actorSlotInfo = storySceneManager.actorSlots[num4];
					if (storySceneManager.stationTemplate == null)
					{
						num12 = -1;
						goto IL_01ea;
					}
					num = 4;
					break;
				case 4:
					num12 = storySceneManager.stationTemplate.ID;
					goto IL_01ea;
				case 11:
					num4 = StationSlotLightingRuntime.LogicalSlotIDToIndex((fallbackLogicalSlotID));
					goto IL_0145;
				case 10:
					storySceneManager = StationTemplateManager.GetInstance();
					num4 = ((StorySceneManager)(storySceneManager)).GetActorIndexByGameObject((GameObject)(actor));
					if ((num4 < ExprUtility.Multiply((-1691519837), (0))) & hasCultivationPosition)
					{
						num = 12;
						break;
					}
					goto IL_0150;
				case 12:
					if (cultivationPosition >= 0)
					{
						num4 = cultivationPosition;
					}
					goto IL_0150;
				case 3:
					if (num4 >= storySceneManager.actorSlots.Count)
					{
						return;
					}
					num = 14;
					break;
				case 6:
				{
					int num9 = num10;
					int num11 = num4;
					if (actorSlotInfo == null)
					{
						num8 = num11;
						num7 = num9;
						num = 5;
					}
					else
					{
						num8 = num11;
						num7 = num9;
						num = 0;
					}
					break;
				}
				default:
					if (!(UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					return;
				case 9:
					if (num4 < 0)
					{
						num = 11;
						break;
					}
					goto IL_0145;
				case 13:
					if (num4 >= 0)
					{
						num = 1;
						break;
					}
					return;
				case 5:
					num6 = num7;
					num5 = num8;
					obj2 = null;
					goto IL_0215;
				case 8:
					if (!StationTemplateManager.HasInstance())
					{
						return;
					}
					num = 10;
					break;
				case 1:
					if (storySceneManager.actorSlots != null)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					{
						StationSlotLightingRuntime.ApplyStationSlotLight((num2), (num3), (GameObject)(obj), (GameObject)(actor));
						return;
					}
					IL_0215:
					obj = obj2;
					num3 = num5;
					num2 = num6;
					num = 2;
					break;
					IL_0150:
					num = 9;
					break;
					IL_0145:
					num = 13;
					break;
					IL_01ea:
					num10 = num12;
					num = 6;
					break;
				}
			}
		}

		public static void ApplyCurrentStationSlotLight(int logicalSlotID, GameObject actor)
		{
			StationSlotLightingRuntime.ApplyActorCurrentStationLight((GameObject)(actor), (logicalSlotID), (-1), (((byte)(0))) != 0);
		}

		public static int LogicalSlotIDToIndex(int logicalSlotID)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (logicalSlotID <= 18)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					return ExprUtility.Subtract((logicalSlotID), (ExprUtility.Xor((-2097817526), (-2097817525))));
				case 3:
					if (logicalSlotID >= 13)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					if (logicalSlotID <= 4)
					{
						num = 2;
						continue;
					}
					goto IL_006d;
				default:
					if (logicalSlotID >= (1))
					{
						num = 1;
						continue;
					}
					goto IL_006d;
				case 0:
					{
						return ExprUtility.Subtract((logicalSlotID), (9));
					}
					IL_006d:
					num = 3;
					continue;
				}
				break;
			}
			return -1;
		}
	}
}
