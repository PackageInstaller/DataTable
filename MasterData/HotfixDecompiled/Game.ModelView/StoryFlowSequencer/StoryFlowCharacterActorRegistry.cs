namespace StoryFlowSequencer
{
	internal sealed class StoryFlowCharacterActorRegistry
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<StoryFlowCharacterManager.RegisteredSlotInfo> <>9__23_0;

			internal int <SortSlotInfos>b__23_0(StoryFlowCharacterManager.RegisteredSlotInfo left, StoryFlowCharacterManager.RegisteredSlotInfo right)
			{
				return StoryFlowCharacterActorRegistry.GetSortSlotId((StoryFlowCharacterManager.RegisteredSlotInfo)(left)).CompareTo(StoryFlowCharacterActorRegistry.GetSortSlotId((StoryFlowCharacterManager.RegisteredSlotInfo)(right)));
			}
		}

		private readonly List<StoryFlowCharacterManager.RegisteredSlotInfo> _registeredSlotInfos;

		private readonly Action<StoryFlowCharacterManager.RegisteredSlotInfo> _slotInfoRemoved;

		private readonly List<StoryFlowCharacterManager.RegisteredSlotInfo> _scratchRemovedInfos = new List<StoryFlowCharacterManager.RegisteredSlotInfo>();

		public StoryFlowCharacterActorRegistry(List<StoryFlowCharacterManager.RegisteredSlotInfo> registeredSlotInfos, Action<StoryFlowCharacterManager.RegisteredSlotInfo> slotInfoRemoved)
		{
			_registeredSlotInfos = registeredSlotInfos;
			_slotInfoRemoved = slotInfoRemoved;
		}

		public StoryFlowCharacterRuntimeComponent RegisterActor(GameObject actor, int characterId = 0, int slotId = 0, bool? isSignBoard = null)
		{
			StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo = default;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
						goto __obf_state_163_default;
			__obf_state_163_default:
				if (!StoryFlowCharacterRuntimeComponent.CanAttachToActor((GameObject)(actor), (((byte)(1))) != 0))
				{
					return null;
				}
				goto __obf_state_163_7;
			__obf_state_163_3:
				((StoryFlowCharacterActorRegistry)(this)).UpdateCharacterId((StoryFlowCharacterManager.RegisteredSlotInfo)(registeredSlotInfo), (characterId));
				if (slotId != 0)
				{
					goto __obf_state_163_4;
				}
				goto IL_014a;
			__obf_state_163_4:
				((StoryFlowCharacterActorRegistry)(this)).AssignSlotId((StoryFlowCharacterManager.RegisteredSlotInfo)(registeredSlotInfo), (slotId));
				registeredSlotInfo.registrationSource = (StoryFlowCharacterManager.ActorRegistrationSource)(0);
				goto IL_014a;
			__obf_state_163_1:
				registeredSlotInfo.isSignBoard = isSignBoard.Value;
				goto IL_013f;
			__obf_state_163_7:
				storyFlowCharacterRuntimeComponent = StoryFlowCharacterRuntimeComponent.GetOrAdd((GameObject)(actor));
				if (!(UnityEngine.Object)(storyFlowCharacterRuntimeComponent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_163_8;
				}
				return null;
			__obf_state_163_0:
				registeredSlotInfo = ((StoryFlowCharacterActorRegistry)(this)).AddSlotInfo((GameObject)(actor));
				goto IL_006f;
			__obf_state_163_8:
				registeredSlotInfo = ((StoryFlowCharacterActorRegistry)(this)).FindInfoByActor((GameObject)(actor));
				if (registeredSlotInfo == null)
				{
					if (slotId == 0)
					{
						return storyFlowCharacterRuntimeComponent;
					}
					goto __obf_state_163_0;
				}
				goto IL_006f;
			__obf_state_163_2:
				if (isSignBoard.HasValue)
				{
					goto __obf_state_163_1;
				}
				goto IL_013f;
			__obf_state_163_6:
				{
					registeredSlotInfo.runtime = storyFlowCharacterRuntimeComponent;
					StoryFlowCharacterActorRegistry.EnsureAnchorCollection((StoryFlowCharacterManager.RegisteredSlotInfo)(registeredSlotInfo));
					((StoryFlowCharacterActorRegistry)(this)).RemoveStaleEntries();
					((StoryFlowCharacterActorRegistry)(this)).SortSlotInfos();
					return storyFlowCharacterRuntimeComponent;
				}
			IL_013f:
				goto __obf_state_163_6;
			IL_006f:
				goto __obf_state_163_3;
			IL_014a:
				goto __obf_state_163_2;


		}

		public StoryFlowCharacterRuntimeComponent RegisterDirectCharacter(GameObject actor, int characterId)
		{
			StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo = default;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
						goto __obf_state_164_default;
			__obf_state_164_2:
				registeredSlotInfo = ((StoryFlowCharacterActorRegistry)(this)).AddSlotInfo((GameObject)(actor));
				goto IL_003b;
			__obf_state_164_default:
				if (StoryFlowCharacterRuntimeComponent.CanAttachToActor((GameObject)(actor), (((byte)(1))) != 0))
				{
					goto __obf_state_164_1;
				}
				return null;
			__obf_state_164_0:
				registeredSlotInfo = ((StoryFlowCharacterActorRegistry)(this)).FindInfoByActor((GameObject)(actor));
				if (registeredSlotInfo == null)
				{
					goto __obf_state_164_2;
				}
				goto IL_003b;
			__obf_state_164_1:
				storyFlowCharacterRuntimeComponent = StoryFlowCharacterRuntimeComponent.GetOrAdd((GameObject)(actor));
				if ((UnityEngine.Object)(storyFlowCharacterRuntimeComponent) == (UnityEngine.Object)(null))
				{
					return null;
				}
				goto __obf_state_164_0;
			__obf_state_164_3:
				{
					((StoryFlowCharacterActorRegistry)(this)).UpdateCharacterId((StoryFlowCharacterManager.RegisteredSlotInfo)(registeredSlotInfo), (characterId));
					registeredSlotInfo.registrationSource = (StoryFlowCharacterManager.ActorRegistrationSource)(1);
					registeredSlotInfo.isSignBoard = (byte)(0) != 0;
					registeredSlotInfo.runtime = storyFlowCharacterRuntimeComponent;
					StoryFlowCharacterActorRegistry.EnsureAnchorCollection((StoryFlowCharacterManager.RegisteredSlotInfo)(registeredSlotInfo));
					((StoryFlowCharacterActorRegistry)(this)).RemoveStaleEntries();
					((StoryFlowCharacterActorRegistry)(this)).SortSlotInfos();
					return storyFlowCharacterRuntimeComponent;
				}
			IL_003b:
				goto __obf_state_164_3;


		}

		public void RegisterCharacterIdentity(GameObject actor, int characterId)
		{
			int num = 3;
			StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo2 = default;
			while (true)
			{
				StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo3;
				switch (num)
				{
				case 2:
					registeredSlotInfo3 = ((StoryFlowCharacterActorRegistry)(this)).FindInfoByActor((GameObject)(actor));
					if (registeredSlotInfo3 == null)
					{
						registeredSlotInfo2 = registeredSlotInfo3;
						num = 1;
						break;
					}
					goto IL_006e;
				default:
					if ((UnityEngine.Object)(actor) == (UnityEngine.Object)(null) || characterId == 0)
					{
						return;
					}
					num = 2;
					break;
				case 1:
					registeredSlotInfo3 = ((StoryFlowCharacterActorRegistry)(this)).AddSlotInfo((GameObject)(actor));
					goto IL_006e;
				case 0:
					{
						StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo = registeredSlotInfo2;
						((StoryFlowCharacterActorRegistry)(this)).UpdateCharacterId((StoryFlowCharacterManager.RegisteredSlotInfo)(registeredSlotInfo), (characterId));
						((StoryFlowCharacterActorRegistry)(this)).SortSlotInfos();
						return;
					}
					IL_006e:
					registeredSlotInfo2 = registeredSlotInfo3;
					num = 0;
					break;
				}
			}
		}

		public bool TryGetRuntime(GameObject actor, out StoryFlowCharacterRuntimeComponent runtime)
		{
			int num = 8;
			StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					runtime = ((GameObject)(actor)).GetComponent<StoryFlowCharacterRuntimeComponent>();
					if ((UnityEngine.Object)(runtime) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					if (registeredSlotInfo != null)
					{
						num = 0;
						break;
					}
					goto IL_00ba;
				default:
					runtime = null;
					num = ((!(UnityEngine.Object)(actor) == (UnityEngine.Object)(null)) ? 6 : 2);
					break;
				case 3:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 7:
					runtime = registeredSlotInfo.runtime;
					return (byte)(1) != 0;
				case 5:
					if ((UnityEngine.Object)(registeredSlotInfo.runtime) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0102;
				case 6:
					registeredSlotInfo = ((StoryFlowCharacterActorRegistry)(this)).FindInfoByActor((GameObject)(actor));
					if (registeredSlotInfo != null)
					{
						num = 5;
						break;
					}
					goto IL_0102;
				case 0:
					registeredSlotInfo.runtime = runtime;
					StoryFlowCharacterActorRegistry.EnsureAnchorCollection((StoryFlowCharacterManager.RegisteredSlotInfo)(registeredSlotInfo));
					goto IL_00ba;
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_00ba:
					num = 1;
					break;
					IL_0102:
					num = 4;
					break;
				}
			}
		}

		public bool TryGetSlotInfo(GameObject actor, out StoryFlowCharacterManager.RegisteredSlotInfo info)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					info = ((StoryFlowCharacterActorRegistry)(this)).FindInfoByActor((GameObject)(actor));
					num = ((info != null) ? 1 : 0);
					break;
				case 1:
					StoryFlowCharacterActorRegistry.EnsureAnchorCollection((StoryFlowCharacterManager.RegisteredSlotInfo)(info));
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public void GetAvailableSlotOptions(List<StoryFlowCharacterManager.SlotOption> results)
		{
			if (results == null)
			{
				return;
			}
			int num = 4;
			int num2 = default;
			StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 >= _registeredSlotInfos.Count)
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				case 0:
					registeredSlotInfo = _registeredSlotInfos[num2];
					if (registeredSlotInfo != null)
					{
						num = 1;
						continue;
					}
					goto IL_004b;
				case 1:
					StoryFlowCharacterActorRegistry.AddSlotOption((List<StoryFlowCharacterManager.SlotOption>)(results), (registeredSlotInfo.slotId));
					goto IL_004b;
				default:
					{
						results.Clear();
						((StoryFlowCharacterActorRegistry)(this)).RemoveStaleEntries();
						num2 = ExprUtility.Multiply((-1691519837), (0));
						break;
					}
					IL_004b:
					num = 2;
					continue;
				}
				num = 3;
			}
		}

		public bool TryResolveActorBySlotId(int slotId, out GameObject actor)
		{
			int num = 1;
			StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!(UnityEngine.Object)(registeredSlotInfo.actor) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0070;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					registeredSlotInfo = ((StoryFlowCharacterActorRegistry)(this)).FindInfoBySlotId((slotId));
					if (registeredSlotInfo != null)
					{
						num = 2;
						break;
					}
					goto IL_0070;
				default:
					actor = null;
					num = ((slotId != 0) ? 5 : 0);
					break;
				case 3:
					return (byte)(0) != 0;
				case 4:
					{
						actor = registeredSlotInfo.actor;
						return (byte)(1) != 0;
					}
					IL_0070:
					num = 3;
					break;
				}
			}
		}

		public void Clear()
		{
			int num2 = default;
						goto __obf_state_165_default;
			__obf_state_165_default:
				if (_registeredSlotInfos != null)
				{
					goto __obf_state_165_2;
				}
				goto IL_006f;
			__obf_state_165_2:
				num2 = ExprUtility.Subtract((_registeredSlotInfos.Count), (1));
				goto IL_0067;
			__obf_state_165_3:
				((StoryFlowCharacterActorRegistry)(this)).RemoveSlotInfoAt((num2));
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_0067;
			__obf_state_165_1:
				if (num2 >= 0)
				{
					goto __obf_state_165_3;
				}
				goto IL_006f;
			__obf_state_165_4:
				{
					_scratchRemovedInfos.Clear();
					return;
				}
			IL_006f:
				goto __obf_state_165_4;
			IL_0067:
				goto __obf_state_165_1;


		}

		public void RefreshRegisteredDebugInfo()
		{
			((StoryFlowCharacterActorRegistry)(this)).RemoveStaleEntries();
			((StoryFlowCharacterActorRegistry)(this)).SortSlotInfos();
		}

		public static void GetAvailableSlotOptionsWithoutManager(List<StoryFlowCharacterManager.SlotOption> results)
		{
			if (results != null)
			{
				switch (0)
				{
				}
				results.Clear();
			}
		}

		private StoryFlowCharacterManager.RegisteredSlotInfo AddSlotInfo(GameObject actor)
		{
			int num = 4;
			StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo6 = default;
			StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo8 = default;
			StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo10 = default;
			StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo12 = default;
			StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo14 = default;
			StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo15 = default;
			object runtime = default;
			StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo2 = default;
			StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo3 = default;
			object anchorCollection = default;
			while (true)
			{
				StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo5;
				StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo7;
				object obj;
				StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo9;
				StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo11;
				object obj2;
				switch (num)
				{
				case 2:
					registeredSlotInfo5 = registeredSlotInfo6;
					registeredSlotInfo7 = registeredSlotInfo8;
					obj = ((GameObject)(actor)).GetComponent<StoryFlowCharacterRuntimeComponent>();
					goto IL_00f9;
				case 6:
					registeredSlotInfo9 = registeredSlotInfo10;
					registeredSlotInfo11 = registeredSlotInfo12;
					obj2 = null;
					goto IL_0128;
				case 5:
				{
					StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo13 = registeredSlotInfo14;
					registeredSlotInfo15.runtime = (StoryFlowCharacterRuntimeComponent)runtime;
					if (!(UnityEngine.Object)(actor) != (UnityEngine.Object)(null))
					{
						registeredSlotInfo12 = registeredSlotInfo13;
						registeredSlotInfo10 = registeredSlotInfo13;
						num = 6;
					}
					else
					{
						registeredSlotInfo12 = registeredSlotInfo13;
						registeredSlotInfo10 = registeredSlotInfo13;
						num = 0;
					}
					continue;
				}
				case 0:
					registeredSlotInfo9 = registeredSlotInfo10;
					registeredSlotInfo11 = registeredSlotInfo12;
					obj2 = ((GameObject)(actor)).GetComponentInChildren<StoryFlowCharacterAnchorCollection>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0128;
				case 3:
					registeredSlotInfo5 = registeredSlotInfo6;
					registeredSlotInfo7 = registeredSlotInfo8;
					obj = null;
					goto IL_00f9;
				case 1:
					{
						StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo = registeredSlotInfo2;
						registeredSlotInfo3.anchorCollection = (StoryFlowCharacterAnchorCollection)anchorCollection;
						StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo4 = registeredSlotInfo;
						_registeredSlotInfos.Add(registeredSlotInfo4);
						return registeredSlotInfo4;
					}
					IL_00f9:
					runtime = obj;
					registeredSlotInfo15 = registeredSlotInfo7;
					registeredSlotInfo14 = registeredSlotInfo5;
					num = 5;
					continue;
					IL_0128:
					anchorCollection = obj2;
					registeredSlotInfo3 = registeredSlotInfo11;
					registeredSlotInfo2 = registeredSlotInfo9;
					num = 1;
					continue;
				}
				StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo16 = new StoryFlowCharacterManager.RegisteredSlotInfo
				{
					actor = actor,
					characterId = 0,
					slotId = ExprUtility.Multiply((-1691519837), (0))
				};
				if (!(UnityEngine.Object)(actor) != (UnityEngine.Object)(null))
				{
					registeredSlotInfo8 = registeredSlotInfo16;
					registeredSlotInfo6 = registeredSlotInfo16;
					num = 3;
				}
				else
				{
					registeredSlotInfo8 = registeredSlotInfo16;
					registeredSlotInfo6 = registeredSlotInfo16;
					num = 2;
				}
			}
		}

		private void UpdateCharacterId(StoryFlowCharacterManager.RegisteredSlotInfo info, int characterId)
		{
			if (info == null || characterId == 0)
			{
				return;
			}
			int num = 1;
			Action<StoryFlowCharacterManager.RegisteredSlotInfo> action = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 8:
					info.anchorCollection = null;
					goto IL_0063;
				default:
					num = ((info.characterId == 0) ? 2 : 5);
					break;
				case 7:
				{
					Action<StoryFlowCharacterManager.RegisteredSlotInfo> slotInfoRemoved = _slotInfoRemoved;
					if (slotInfoRemoved == null)
					{
						action = slotInfoRemoved;
						num = 0;
					}
					else
					{
						action = slotInfoRemoved;
						num = 6;
					}
					break;
				}
				case 4:
					if (num3 != 0)
					{
						num = 7;
						break;
					}
					goto IL_0063;
				case 2:
					num2 = 0;
					goto IL_00df;
				case 5:
					num2 = ((((info.characterId == characterId) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_00df;
				case 6:
					action(info);
					goto case 0;
				case 0:
					num = 8;
					break;
				case 3:
					{
						info.characterId = characterId;
						return;
					}
					IL_00df:
					num3 = num2;
					num = 4;
					break;
					IL_0063:
					num = 3;
					break;
				}
			}
		}

		private void AssignSlotId(StoryFlowCharacterManager.RegisteredSlotInfo info, int slotId)
		{
			if (info == null || slotId == 0)
			{
				return;
			}
			StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo = default;
						goto __obf_state_166_default;
			__obf_state_166_1:
				if (registeredSlotInfo != info)
				{
					goto __obf_state_166_3;
				}
				goto IL_0051;
			__obf_state_166_default:
				registeredSlotInfo = ((StoryFlowCharacterActorRegistry)(this)).FindInfoBySlotId((slotId));
				if (registeredSlotInfo != null)
				{
					goto __obf_state_166_1;
				}
				goto IL_0051;
			__obf_state_166_3:
				StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow SlotID collision. SlotID="), (slotId), (string)(", OldActor="), (string)(StoryFlowCharacterActorRegistry.GetActorName((GameObject)(registeredSlotInfo.actor))), (string)(", OldCharacterID="), (registeredSlotInfo.characterId), (string)(", NewActor="), (string)(StoryFlowCharacterActorRegistry.GetActorName((GameObject)(info.actor))), (string)(", NewCharacterID="), (info.characterId), (string)(". Upstream DialogueActorGroup slot resolution may be wrong."))), (UnityEngine.Object)(info.actor));
				((StoryFlowCharacterActorRegistry)(this)).RemoveSlotInfo((StoryFlowCharacterManager.RegisteredSlotInfo)(registeredSlotInfo));
				goto IL_0051;
			__obf_state_166_2:
				{
					info.slotId = slotId;
					return;
				}
			IL_0051:
				goto __obf_state_166_2;


		}

		private void RemoveStaleEntries()
		{
			int num = 8;
			int num3 = default;
			StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((StoryFlowCharacterActorRegistry)(this)).RemoveSlotInfo((StoryFlowCharacterManager.RegisteredSlotInfo)(_scratchRemovedInfos[num3]));
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_006a;
				default:
					_scratchRemovedInfos.Clear();
					if (_registeredSlotInfos == null)
					{
						return;
					}
					num = 0;
					break;
				case 9:
					if ((UnityEngine.Object)(registeredSlotInfo.actor) == (UnityEngine.Object)(null))
					{
						goto IL_00a2;
					}
					goto IL_0184;
				case 0:
					num2 = 0;
					goto IL_0141;
				case 3:
					_scratchRemovedInfos.Add(registeredSlotInfo);
					goto IL_0184;
				case 10:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0141;
				case 1:
					num = ((num3 >= _scratchRemovedInfos.Count) ? 6 : 4);
					break;
				case 2:
					registeredSlotInfo = _registeredSlotInfos[num2];
					if (registeredSlotInfo != null)
					{
						num = 9;
						break;
					}
					goto IL_00a2;
				case 7:
					num3 = 0;
					goto IL_006a;
				case 5:
					num = ((num2 < _registeredSlotInfos.Count) ? 2 : 7);
					break;
				case 6:
					{
						_scratchRemovedInfos.Clear();
						return;
					}
					IL_00a2:
					num = 3;
					break;
					IL_0184:
					num = 10;
					break;
					IL_006a:
					num = 1;
					break;
					IL_0141:
					num = 5;
					break;
				}
			}
		}

		private void RemoveSlotInfo(StoryFlowCharacterManager.RegisteredSlotInfo info)
		{
			if (info == null)
			{
				return;
			}
			int num2 = default;
						goto __obf_state_167_default;
			__obf_state_167_2:
				num2 = _registeredSlotInfos.IndexOf(info);
				if (num2 >= 0)
				{
					goto __obf_state_167_0;
				}
				return;
			__obf_state_167_default:
				if (_registeredSlotInfos != null)
				{
					goto __obf_state_167_2;
				}
				return;
			__obf_state_167_0:
				((StoryFlowCharacterActorRegistry)(this)).RemoveSlotInfoAt((num2));
				return;


		}

		private void RemoveSlotInfoAt(int index)
		{
			int num = 5;
			Action<StoryFlowCharacterManager.RegisteredSlotInfo> action = default;
			StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_registeredSlotInfos != null)
					{
						num = 0;
						break;
					}
					return;
				case 7:
					num = 1;
					break;
				case 2:
					if (index >= _registeredSlotInfos.Count)
					{
						return;
					}
					num = 6;
					break;
				case 0:
					if (index >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						break;
					}
					return;
				case 3:
					action(registeredSlotInfo);
					goto case 7;
				case 6:
					registeredSlotInfo = _registeredSlotInfos[index];
					if (registeredSlotInfo != null)
					{
						num = 4;
						break;
					}
					goto IL_00b3;
				case 4:
				{
					Action<StoryFlowCharacterManager.RegisteredSlotInfo> slotInfoRemoved = _slotInfoRemoved;
					if (slotInfoRemoved == null)
					{
						action = slotInfoRemoved;
						num = 7;
					}
					else
					{
						action = slotInfoRemoved;
						num = 3;
					}
					break;
				}
				case 1:
					registeredSlotInfo.slotId = 0;
					registeredSlotInfo.characterId = ExprUtility.Multiply((-1691519837), (0));
					registeredSlotInfo.isSignBoard = (byte)(0) != 0;
					registeredSlotInfo.registrationSource = (StoryFlowCharacterManager.ActorRegistrationSource)(0);
					registeredSlotInfo.runtime = null;
					registeredSlotInfo.anchorCollection = null;
					goto IL_00b3;
				case 8:
					{
						_registeredSlotInfos.RemoveAt(index);
						return;
					}
					IL_00b3:
					num = 8;
					break;
				}
			}
		}

		private StoryFlowCharacterManager.RegisteredSlotInfo FindInfoByActor(GameObject actor)
		{
			int num2 = default;
			StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo = default;
						goto __obf_state_168_default;
			__obf_state_168_1:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_00af;
			__obf_state_168_2:
				registeredSlotInfo = _registeredSlotInfos[num2];
				if (registeredSlotInfo != null)
				{
					goto __obf_state_168_6;
				}
				goto IL_0094;
			__obf_state_168_4:
				num2 = 0;
				goto IL_00af;
			__obf_state_168_6:
				if ((UnityEngine.Object)(registeredSlotInfo.actor) == (UnityEngine.Object)(actor))
				{
					return registeredSlotInfo;
				}
				goto IL_0094;
			__obf_state_168_default:
				if (!(UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
				{
					goto __obf_state_168_5;
				}
				goto IL_007d;
			__obf_state_168_0:
				if (num2 < _registeredSlotInfos.Count)
				{
					goto __obf_state_168_2;
				}
				return null;
			__obf_state_168_5:
				{
					if (_registeredSlotInfos != null)
					{
						goto __obf_state_168_4;
					}
					goto IL_007d;
				}
			IL_00af:
				goto __obf_state_168_0;
			IL_0094:
				goto __obf_state_168_1;
			IL_007d:
				return null;


		}

		private StoryFlowCharacterManager.RegisteredSlotInfo FindInfoBySlotId(int slotId)
		{
			if (slotId != 0)
			{
				int num = 5;
				int num2 = default;
				StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						num2 = 0;
						goto IL_0043;
					case 0:
						if (num2 < _registeredSlotInfos.Count)
						{
							num = 3;
							continue;
						}
						return null;
					case 1:
						num2 = ExprUtility.Add((num2), (1));
						goto IL_0043;
					case 2:
						if (registeredSlotInfo.slotId == slotId)
						{
							return registeredSlotInfo;
						}
						goto IL_00be;
					case 3:
						{
							registeredSlotInfo = _registeredSlotInfos[num2];
							if (registeredSlotInfo != null)
							{
								num = 2;
								continue;
							}
							goto IL_00be;
						}
						IL_0043:
						num = 0;
						continue;
						IL_00be:
						num = 1;
						continue;
					}
					if (_registeredSlotInfos == null)
					{
						break;
					}
					num = 4;
				}
			}
			return null;
		}

		private static void EnsureAnchorCollection(StoryFlowCharacterManager.RegisteredSlotInfo info)
		{
			if (info == null)
			{
				return;
			}
						goto __obf_state_169_default;
			__obf_state_169_default:
				if ((UnityEngine.Object)(info.actor) != (UnityEngine.Object)(null))
				{
					goto __obf_state_169_2;
				}
				return;
			__obf_state_169_2:
				if ((UnityEngine.Object)(info.anchorCollection) == (UnityEngine.Object)(null))
				{
					goto __obf_state_169_0;
				}
				return;
			__obf_state_169_0:
				info.anchorCollection = ((GameObject)(info.actor)).GetComponentInChildren<StoryFlowCharacterAnchorCollection>((((byte)(1))) != 0);
				return;


		}

		private void SortSlotInfos()
		{
			int num = 1;
			List<StoryFlowCharacterManager.RegisteredSlotInfo> list = default;
			List<StoryFlowCharacterManager.RegisteredSlotInfo> list3 = default;
			Comparison<StoryFlowCharacterManager.RegisteredSlotInfo> comparison = default;
			while (true)
			{
				List<StoryFlowCharacterManager.RegisteredSlotInfo> list2;
				Comparison<StoryFlowCharacterManager.RegisteredSlotInfo> comparison2;
				switch (num)
				{
				case 2:
					list2 = list;
					comparison2 = (<>c.<>9__23_0 = (StoryFlowCharacterManager.RegisteredSlotInfo left, StoryFlowCharacterManager.RegisteredSlotInfo right) => StoryFlowCharacterActorRegistry.GetSortSlotId((StoryFlowCharacterManager.RegisteredSlotInfo)(left)).CompareTo(StoryFlowCharacterActorRegistry.GetSortSlotId((StoryFlowCharacterManager.RegisteredSlotInfo)(right))));
					goto IL_007a;
				default:
				{
					List<StoryFlowCharacterManager.RegisteredSlotInfo> registeredSlotInfos = _registeredSlotInfos;
					if (registeredSlotInfos == null)
					{
						list3 = registeredSlotInfos;
						num = 0;
					}
					else
					{
						list3 = registeredSlotInfos;
						num = 3;
					}
					break;
				}
				case 3:
					list2 = list3;
					comparison2 = <>c.<>9__23_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_007a;
				case 0:
					return;
				case 4:
					{
						list.Sort(comparison);
						return;
					}
					IL_007a:
					comparison = comparison2;
					list = list2;
					num = 4;
					break;
				}
			}
		}

		private static int GetSortSlotId(StoryFlowCharacterManager.RegisteredSlotInfo info)
		{
			return ((info == null) ? 0 : 1) switch
			{
				1 => info.slotId, 
				_ => 2147483647, 
			};
		}

		private static string GetActorName(GameObject actor)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(actor) != (UnityEngine.Object)(null))
					{
						return "<null>";
					}
					break;
				case 1:
					return ((UnityEngine.Object)(actor)).name;
				}
				num = 1;
			}
		}

		private static void AddSlotOption(List<StoryFlowCharacterManager.SlotOption> results, int slotId)
		{
			if (results == null || slotId == 0)
			{
				return;
			}
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num2 < results.Count) ? 2 : 3);
					break;
				case 1:
					num2 += 1;
					goto IL_004b;
				case 2:
					if (StoryFlowCharacterActorRegistry.IsDuplicateSlotOption((results[num2]), (slotId)))
					{
						return;
					}
					num = 1;
					break;
				default:
					num2 = 0;
					goto IL_004b;
				case 3:
					{
						results.Add(new StoryFlowCharacterManager.SlotOption(slotId, StoryFlowCharacterActorRegistry.CreateSlotDisplayName((slotId))));
						return;
					}
					IL_004b:
					num = 4;
					break;
				}
			}
		}

		private static bool IsDuplicateSlotOption(StoryFlowCharacterManager.SlotOption existing, int slotId)
		{
			return existing.slotId == slotId;
		}

		private static string CreateSlotDisplayName(int slotId)
		{
			return StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("站位ID "), (slotId));
		}
	}
}
