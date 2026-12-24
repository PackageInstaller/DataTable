namespace Slate
{
	[Description("只引用对话角色槽位（SlotID），不指向任何 Actor。子 Clip 可据此获取该槽位运行时对应的角色。")]
	public class DialogueActorRefGroup : CutsceneGroup
	{
		public int SlotID;

		private const string GroupName = "DialogueActorRef";

		public override string name
		{
			get
			{
				return "DialogueActorRef";
			}
			set
			{
			}
		}

		public override GameObject actor
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override ActorReferenceMode referenceMode
		{
			get
			{
				return (ActorReferenceMode)(0);
			}
			set
			{
			}
		}

		public override ActorInitialTransformation initialTransformation
		{
			get
			{
				return (ActorInitialTransformation)ExprUtility.Multiply((-1691519837), (0));
			}
			set
			{
			}
		}

		public override Vector3 initialLocalPosition
		{
			get
			{
				return Vector3.zero;
			}
			set
			{
			}
		}

		public override Vector3 initialLocalRotation
		{
			get
			{
				return Vector3.zero;
			}
			set
			{
			}
		}

		public override bool displayVirtualMeshGizmo
		{
			get
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			set
			{
			}
		}

		public override string Tag { get; set; }

		protected override bool RequiresActor => (byte)(0) != 0;

		public bool TryGetDialogueActorGroup(out DialogueActorGroup result)
		{
						goto __obf_state_303_default;
			__obf_state_303_3:
				result = ((DialogueActorRefGroup)(this)).FindDialogueActorGroup((Cutscene)(((CutsceneGroup)(this)).parentCutscene as Cutscene));
				goto IL_006f;
			__obf_state_303_1:
				if (((CutsceneGroup)(this)).parentCutscene != ((CutsceneGroup)(this)).root)
				{
					goto __obf_state_303_3;
				}
				goto IL_006f;
			__obf_state_303_default:
				result = ((DialogueActorRefGroup)(this)).FindDialogueActorGroup((Cutscene)(((CutsceneGroup)(this)).root as Cutscene));
				if ((UnityEngine.Object)(result) == (UnityEngine.Object)(null))
				{
					goto __obf_state_303_1;
				}
				goto IL_006f;
			__obf_state_303_2:
				{
					return (UnityEngine.Object)(result) != (UnityEngine.Object)(null);
				}
			IL_006f:
				goto __obf_state_303_2;


		}

		public unsafe int GetRuntimeCharacterId()
		{
			int num = 5;
			CharacterTeamSlot characterTeamSlot2 = default;
			object obj5 = default;
			object obj2 = default;
			DialogueActorGroup dialogueActorGroup = default;
			ET.Scene scene = default;
			List<CharacterTeamSlot> list = default;
			object obj3 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				object obj4;
				object obj;
				switch (num)
				{
				case 8:
					num4 = ((CharacterTeamSlot)(characterTeamSlot2)).GetCurrentCharacterID();
					goto IL_025b;
				case 9:
				{
					object obj6 = obj5;
					if (obj6 == null)
					{
						obj2 = obj6;
						num = 0;
					}
					else
					{
						obj2 = obj6;
						num = 11;
					}
					break;
				}
				case 16:
					obj4 = null;
					goto IL_020d;
				default:
					if (((DialogueActorRefGroup)(this)).TryGetDialogueActorGroup(out *(DialogueActorGroup*)((UIntPtr)(&dialogueActorGroup))))
					{
						num = 10;
						break;
					}
					goto IL_01a9;
				case 11:
					obj = ((StoryComponent)(obj2)).CharacterSlots;
					goto IL_0234;
				case 0:
					obj = null;
					goto IL_0234;
				case 6:
					return ((CharacterHostActorGroup)(dialogueActorGroup)).CharacterId;
				case 15:
				{
					ET.Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 16;
					}
					else
					{
						scene = clientScene;
						num = 1;
					}
					break;
				}
				case 7:
					if (SlotID - (1) < list.Count)
					{
						num = 2;
						break;
					}
					goto IL_01b4;
				case 10:
					if (((CharacterHostActorGroup)(dialogueActorGroup)).CharacterId > 0)
					{
						num = 6;
						break;
					}
					goto IL_01a9;
				case 13:
					if (Application.isPlaying)
					{
						num = 17;
						break;
					}
					goto IL_01b4;
				case 1:
					obj4 = ((Entity)(scene)).GetComponent<StoryComponent>();
					goto IL_020d;
				case 4:
					list = (List<CharacterTeamSlot>)obj3;
					if (list != null)
					{
						num = 7;
						break;
					}
					goto IL_01b4;
				case 2:
				{
					CharacterTeamSlot characterTeamSlot = list[SlotID - (1)];
					if (characterTeamSlot == null)
					{
						characterTeamSlot2 = characterTeamSlot;
						num = 12;
					}
					else
					{
						characterTeamSlot2 = characterTeamSlot;
						num = 8;
					}
					break;
				}
				case 17:
					if (SlotID > 0)
					{
						num = 15;
						break;
					}
					goto IL_01b4;
				case 12:
					num4 = 0;
					goto IL_025b;
				case 14:
				{
					int num2 = num3;
					if (num2 > 0)
					{
						return num2;
					}
					goto IL_01b4;
				}
				case 3:
					{
						return 0;
					}
					IL_0234:
					obj3 = obj;
					num = 4;
					break;
					IL_025b:
					num3 = num4;
					num = 14;
					break;
					IL_01a9:
					num = 13;
					break;
					IL_020d:
					obj5 = obj4;
					num = 9;
					break;
					IL_01b4:
					num = 3;
					break;
				}
			}
		}

		private DialogueActorGroup FindDialogueActorGroup(Cutscene cutscene)
		{
			int num = 1;
			int num2 = default;
			DialogueActorGroup dialogueActorGroup2 = default;
			DialogueActorGroup dialogueActorGroup = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (num2 < cutscene.groups.Count)
					{
						num = 5;
						continue;
					}
					return dialogueActorGroup2;
				case 6:
					if (dialogueActorGroup.SlotID == SlotID)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00a8;
				case 3:
					dialogueActorGroup2 = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a8;
				case 5:
					dialogueActorGroup = cutscene.groups[num2] as DialogueActorGroup;
					if ((object)dialogueActorGroup != null)
					{
						num = 6;
						continue;
					}
					break;
				default:
					if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_00cc;
				case 0:
					if (cutscene.groups != null)
					{
						num = 3;
						continue;
					}
					goto IL_00cc;
				case 4:
					{
						if (((CharacterHostActorGroup)(dialogueActorGroup)).CharacterId > 0)
						{
							return dialogueActorGroup;
						}
						if ((object)dialogueActorGroup2 == null)
						{
							dialogueActorGroup2 = dialogueActorGroup;
						}
						break;
					}
					IL_00a8:
					num = 7;
					continue;
					IL_00cc:
					return null;
				}
				num = 2;
			}
		}
	}
}
