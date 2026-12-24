namespace Slate.ActionClips
{
	[Name("Subtitle Clip（仅字幕）")]
	[Attachable(new System.Type[] { typeof(SayActionTrack) })]
	public sealed class SubtitleClip : ActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = -875652431;

		public int DialogueID;

		[Tooltip("仅用于查找文案。留空或没有该角色的配置时，使用同 ID 的通用行。")]
		public IPCharacterEnum Speaker;

		public EDialogueSubtitleLayer SubtitleLayer;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = Mathf.Max((1913848805), (value));
			}
		}

		public bool IsTopSubtitle => SubtitleLayer == (EDialogueSubtitleLayer)ExprUtility.Xor((-2097817526), (-2097817525));

		public override bool isValid
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((Slate.ActionClip)(this)).length > 1913848805;
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((DialogueID <= 0) ? 0 : 2);
				}
			}
		}

		protected override bool OnInitialize()
		{
			return (byte)(0) != 0;
		}

		public override void OnCutsceneStopped()
		{
			int num = 1;
			DirectorGroup directorGroup = default;
			TagTrack tagTrack = default;
			Cutscene cutscene = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					TagTrack tagTrack2 = ((CutsceneGroup)(directorGroup)).FindTrack<TagTrack>();
					if ((object)tagTrack2 == null)
					{
						tagTrack = tagTrack2;
						num = 0;
					}
					else
					{
						tagTrack = tagTrack2;
						num = 4;
					}
					break;
				}
				case 2:
					return;
				case 0:
					return;
				case 3:
				{
					DirectorGroup directorGroup2 = ((Cutscene)(cutscene)).directorGroup;
					if ((object)directorGroup2 == null)
					{
						directorGroup = directorGroup2;
						num = 2;
					}
					else
					{
						directorGroup = directorGroup2;
						num = 5;
					}
					break;
				}
				default:
					cutscene = ((Slate.ActionClip)(this)).parentCutscene as Cutscene;
					if ((object)cutscene != null)
					{
						num = 3;
						break;
					}
					return;
				case 4:
					((TagTrack)(tagTrack)).StopTagMedia();
					return;
				}
			}
		}

		internal DialogueText Resolve()
		{
			int num = 1;
			DialogueText dialogueText = default;
			List<CDialogueChoice> list = default;
			TbDialogue tbDialogue = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 6:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_019d;
				case 2:
				{
					List<CDialogueChoice> list2 = ((DialogueText)(dialogueText)).Choices;
					if (list2 == null)
					{
						list = list2;
						num = 6;
					}
					else
					{
						list = list2;
						num = 0;
					}
					break;
				}
				case 7:
					if (((DialogueText)(dialogueText)).UI == (UIType)7)
					{
						num = 2;
						break;
					}
					goto IL_0183;
				case 3:
					tbDialogue = ((Tables)(CfgManager.tables)).TbDialogue;
					dialogueText = ((TbDialogue)(tbDialogue)).Get((DialogueID), (IPCharacterEnum)((int)Speaker));
					if (dialogueText == null)
					{
						num = 9;
						break;
					}
					goto IL_0094;
				default:
					if (DialogueID > 0)
					{
						num = 3;
						break;
					}
					return null;
				case 5:
					if (num3 == 0)
					{
						num = 4;
						break;
					}
					goto IL_0183;
				case 4:
					if (string.IsNullOrWhiteSpace(((DialogueText)(dialogueText)).Dialogue))
					{
						goto IL_0183;
					}
					return dialogueText;
				case 8:
					dialogueText = ((TbDialogue)(tbDialogue)).Get((DialogueID), (IPCharacterEnum)(0));
					goto IL_0094;
				case 0:
					num2 = ((list.Count > 0) ? 1 : 0);
					goto IL_019d;
				case 9:
					{
						if (Speaker != IPCharacterEnum.None)
						{
							num = 8;
							break;
						}
						goto IL_0094;
					}
					IL_0094:
					if (dialogueText != null)
					{
						num = 7;
						break;
					}
					goto IL_0183;
					IL_019d:
					num3 = num2;
					num = 5;
					break;
					IL_0183:
					return null;
				}
			}
		}
	}
}
