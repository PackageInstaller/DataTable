namespace Slate.ActionClips
{
	[FriendOf(typeof(StoryComponent))]
	public class StoryCharacterSlotAction : DirectorActionClip, ICutscenePreload
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1657413863;

		public int[] CharacterIDs;

		public GameObject[] CharacterActors;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public override bool isValid => (byte)(1) != 0;

		public void GetDependencies(List<string> lstRes)
		{
			int num3 = default;
			int[] characterIDs = default;
			string text = default;
			int num2 = default;
						goto __obf_state_469_default;
			__obf_state_469_5:
				if (num3 >= characterIDs.Length)
				{
					return;
				}
				goto __obf_state_469_2;
			__obf_state_469_default:
				if (CharacterIDs == null)
				{
					return;
				}
				goto __obf_state_469_1;
			__obf_state_469_3:
				if (!lstRes.Contains(text))
				{
					goto __obf_state_469_0;
				}
				goto IL_00e8;
			__obf_state_469_1:
				characterIDs = CharacterIDs;
				num3 = 0;
				goto IL_0074;
			__obf_state_469_7:
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0074;
			__obf_state_469_6:
				text = DialogueUtil.GetCharacterPrefabPath((num2));
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_469_3;
				}
				goto IL_00e8;
			__obf_state_469_2:
				num2 = characterIDs[num3];
				if (num2 > 0)
				{
					goto __obf_state_469_6;
				}
				goto IL_00e8;
			__obf_state_469_0:
				{
					lstRes.Add(text);
					goto IL_00e8;
				}
			IL_00e8:
				goto __obf_state_469_7;
			IL_0074:
				goto __obf_state_469_5;


		}

		protected override void OnEnter()
		{
			int num = 3;
			StoryComponent storyComponent = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (storyComponent == null)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					((StoryComponent)(storyComponent)).CharacterSlots.Clear();
					num2 = 0;
					goto IL_0052;
				case 1:
					if (num2 < CharacterIDs.Length)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					{
						int characterID = CharacterIDs[num2];
						((StoryComponent)(storyComponent)).CharacterSlots.Add(new CharacterTeamSlot(characterID));
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0052;
					}
					IL_0052:
					num = 1;
					continue;
				}
				((Slate.ActionClip)(this)).OnEnter();
				Log.Info((string)("StoryCharacterSlotAction OnEnter"));
				if (YIUIComponent.ClientScene == null)
				{
					return;
				}
				num = 0;
			}
		}

		protected override void OnExit()
		{
			Log.Info((string)("StoryCharacterSlotAction OnExit"));
			((Slate.ActionClip)(this)).OnExit();
		}
	}
}
