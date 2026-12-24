namespace StoryFlowSequencer
{
	public static class StoryFlowDialogueActorResolver
	{
		public enum SlotIdSource
		{
			SerializedSlotId,
			CultivationPosition
		}

		public readonly struct ActorInfo(GameObject actor, int characterId, int slotId, bool isSignBoard, SlotIdSource slotIdSource)
		{
			public readonly GameObject actor = actor;

			public readonly int characterId = characterId;

			public readonly int slotId = slotId;

			public readonly bool isSignBoard = isSignBoard;

			public readonly SlotIdSource slotIdSource = slotIdSource;
		}

		public unsafe static bool TryResolveActorInfo(DialogueActorGroup group, bool requireActor, out ActorInfo info)
		{
			int num = 5;
			GameObject gameObject = default;
			int num3 = default;
			SlotIdSource slotIdSource = default;
			int num2 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					info = default;
					num = ((UnityEngine.Object)(group) == (UnityEngine.Object)(null) ? 9 : 7);
					break;
				case 6:
					if (group.CharacterID > 0)
					{
						num4 = group.CharacterID;
						goto IL_01c2;
					}
					num = 4;
					break;
				case 2:
					if ((UnityEngine.Object)(((GameObject)(gameObject)).GetComponent<Cutscene>()) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_0102;
				case 8:
					gameObject = null;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_01b6;
				case 4:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01c2;
				case 9:
					return (byte)(0) != 0;
				case 3:
					gameObject = ((CutsceneGroup)(group)).actor;
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0102;
				case 7:
					num3 = StoryFlowDialogueActorResolver.ResolveSlotId((DialogueActorGroup)(group), out *(StoryFlowDialogueActorResolver.SlotIdSource*)((UIntPtr)(&slotIdSource)));
					num = ((num3 == 0) ? 0 : 3);
					break;
				case 1:
					{
						int characterId = num2;
						bool isSignBoard = group.ShowSignBoardCharId > 0;
						info = new ActorInfo(gameObject, characterId, num3, isSignBoard, slotIdSource);
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_01c2:
					num2 = num4;
					num = 1;
					break;
					IL_01b6:
					num = 6;
					break;
					IL_0102:
					if (requireActor)
					{
						num = 11;
						break;
					}
					goto IL_01b6;
				}
			}
		}

		public static bool TryResolveSerializedSlotId(CutsceneGroup group, out int slotId)
		{
			DialogueActorGroup dialogueActorGroup = default;
						goto __obf_state_56_default;
			__obf_state_56_3:
				if (dialogueActorGroup.SlotID > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_56_0;
				}
				goto IL_0071;
			__obf_state_56_default:
				slotId = 0;
				dialogueActorGroup = group as DialogueActorGroup;
				if ((object)dialogueActorGroup != null)
				{
					goto __obf_state_56_3;
				}
				goto IL_0071;
			__obf_state_56_0:
				slotId = dialogueActorGroup.SlotID;
				return (byte)(1) != 0;
			__obf_state_56_2:
				{
					return (byte)(0) != 0;
				}
			IL_0071:
				goto __obf_state_56_2;


		}

		public static bool TryResolveCharacterId(CutsceneGroup group, out int characterId)
		{
			CharacterActorGroup characterActorGroup = default;
						goto __obf_state_57_default;
			__obf_state_57_1:
				if (characterActorGroup.CharacterID > 0)
				{
					goto __obf_state_57_0;
				}
				goto IL_0043;
			__obf_state_57_default:
				characterId = ExprUtility.Multiply((-1691519837), (0));
				characterActorGroup = group as CharacterActorGroup;
				if ((object)characterActorGroup != null)
				{
					goto __obf_state_57_1;
				}
				goto IL_0043;
			__obf_state_57_0:
				characterId = characterActorGroup.CharacterID;
				return (byte)(1) != 0;
			__obf_state_57_2:
				{
					return (byte)(0) != 0;
				}
			IL_0043:
				goto __obf_state_57_2;


		}

		public static bool ContainsStoryFlowSequencerTrack(IEnumerable<CutsceneGroup> groups)
		{
			return StoryFlowDialogueActorResolver.ContainsStoryFlowSequencerTrack((IEnumerable<CutsceneGroup>)(groups), (HashSet<Cutscene>)(new HashSet<Cutscene>()));
		}

		private static int ResolveSlotId(DialogueActorGroup group, out SlotIdSource source)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow DialogueActorGroup UseCultivationPosition=true but CultivationPosition is 0 (unassigned). "), (string)("Actor="), (string)(StoryFlowDialogueActorResolver.GetActorName((GameObject)(((CutsceneGroup)(group)).actor))), (string)(", SerializedSlotID="), (group.SlotID), (string)(". SlotID will resolve to 1; run through upper-layer dialogue init or fix config to avoid SlotID collision."))), (UnityEngine.Object)(((CutsceneGroup)(group)).actor));
					goto IL_008d;
				default:
					num = ((!group.UseCultivationPosition) ? 4 : 0);
					break;
				case 4:
					source = (SlotIdSource)ExprUtility.Multiply((-1691519837), (0));
					return group.SlotID;
				case 0:
					source = (SlotIdSource)ExprUtility.Xor((-2097817526), (-2097817525));
					if (group.CultivationPosition == 0)
					{
						num = 2;
						break;
					}
					goto IL_008d;
				case 1:
					{
						return ExprUtility.Add((group.CultivationPosition), (1));
					}
					IL_008d:
					num = 1;
					break;
				}
			}
		}

		private static bool ContainsStoryFlowSequencerTrack(IEnumerable<CutsceneGroup> groups, HashSet<Cutscene> visitedCutscenes)
		{
			switch ((groups != null) ? 1 : 0)
			{
			default:
				return (byte)(0) != 0;
			case 1:
			{
				using (IEnumerator<CutsceneGroup> enumerator = groups.GetEnumerator())
				{
					int num3 = default;
					CutsceneGroup current = default;
					int num2 = default;
					CutsceneTrack cutsceneTrack = default;
					SubCutscene subCutscene = default;
					while (true)
					{
						IL_00ff:
						int num = 8;
						while (true)
						{
							switch (num)
							{
							case 5:
								if (num3 >= ((CutsceneGroup)(current)).tracks.Count)
								{
									break;
								}
								num = 1;
								continue;
							case 15:
								if (num2 >= ((CutsceneTrack)(cutsceneTrack)).clips.Count)
								{
									goto IL_0241;
								}
								num = 17;
								continue;
							case 8:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0050;
								}
								num = 16;
								continue;
							case 2:
								if ((UnityEngine.Object)(subCutscene.subCutscene) != (UnityEngine.Object)(null))
								{
									num = 3;
									continue;
								}
								goto IL_0117;
							case 9:
								num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
								goto IL_02cc;
							case 14:
								num2 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_02cc;
							case 1:
								cutsceneTrack = ((CutsceneGroup)(current)).tracks[num3];
								if (!(UnityEngine.Object)(cutsceneTrack) == (UnityEngine.Object)(null))
								{
									num = 11;
									continue;
								}
								goto IL_0241;
							case 0:
								num3 = ExprUtility.Add((num3), (1));
								goto IL_00a4;
							case 3:
								if (((HashSet<Cutscene>)(visitedCutscenes)).Add((Cutscene)(subCutscene.subCutscene)))
								{
									num = 12;
									continue;
								}
								goto IL_0117;
							case 13:
								if (((CutsceneGroup)(current)).tracks != null)
								{
									num = 7;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
								{
									num = 13;
									continue;
								}
								break;
							case 11:
								num = ((cutsceneTrack is StoryFlowSequencerTrackBase) ? 6 : 10);
								continue;
							case 10:
								if (((CutsceneTrack)(cutsceneTrack)).clips != null)
								{
									num = 14;
									continue;
								}
								goto IL_0241;
							case 17:
								subCutscene = ((CutsceneTrack)(cutsceneTrack)).clips[num2] as SubCutscene;
								if ((object)subCutscene != null)
								{
									num = 2;
									continue;
								}
								goto IL_0117;
							case 7:
								num3 = 0;
								goto IL_00a4;
							case 12:
								if (StoryFlowDialogueActorResolver.ContainsStoryFlowSequencerTrack((IEnumerable<CutsceneGroup>)(subCutscene.subCutscene.groups), (HashSet<Cutscene>)(visitedCutscenes)))
								{
									num = 4;
									continue;
								}
								goto IL_0117;
							case 6:
								return (byte)(1) != 0;
							case 4:
								{
									return (byte)(1) != 0;
								}
								IL_02cc:
								num = 15;
								continue;
								IL_0241:
								num = 0;
								continue;
								IL_0117:
								num = 9;
								continue;
								IL_00a4:
								num = 5;
								continue;
							}
							goto IL_00ff;
							continue;
							end_IL_0050:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
			}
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
	}
}
