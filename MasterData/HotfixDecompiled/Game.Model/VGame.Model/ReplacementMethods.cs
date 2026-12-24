namespace VGame.Model
{
	[FriendOf(typeof(StoryComponent))]
	public class ReplacementMethods
	{
		private readonly IBlackboard _blackboard;

		private StoryComponent _storyComponent;

		private static StringReplacer _cacheReplacerInstance;

		public ReplacementMethods(IBlackboard blackboard)
		{
			_blackboard = blackboard;
		}

		public ReplacementMethods(StoryComponent storyComponent, IBlackboard blackboard)
		{
			_storyComponent = storyComponent;
			_blackboard = blackboard;
		}

		[Placeholder("selfname")]
		public string ReplaceSelfName()
		{
			return "gongjuren";
		}

		[Placeholder("tps")]
		public string ReplaceTps()
		{
			return "ta";
		}

		[Placeholder("value:*")]
		public string ReplaceValue(string fullPlaceholder)
		{
			int num = 1;
			Variable variable = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					string text = fullPlaceholder.Substring("value:".Length);
					variable = ((IBlackboard)(_blackboard)).GetVariable((string)(text), (Type)(null));
					num = ((variable != null) ? 3 : 2);
					continue;
				}
				case 3:
					return variable.ToString();
				case 2:
					return ZString.Format((string)("{0} not found in bb"), (string)(fullPlaceholder));
				}
				if (_blackboard == null)
				{
					return "bb==null";
				}
				num = 0;
			}
		}

		[Placeholder("text:*")]
		public string ReplaceText(string fullPlaceholder)
		{
			int num = 1;
			Text text = default;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((Text)(text)).Zh;
				case 0:
					text = ((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((result));
					if (text != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					if (int.TryParse(fullPlaceholder.Substring("text:".Length), out result))
					{
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
			return "";
		}

		[Placeholder("icon:*")]
		public string ReplaceIcon(string fullPlaceholder)
		{
			int num = 0;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ZString.Format((string)("<sprite={0}>"), (result));
				}
				if (int.TryParse(fullPlaceholder.Substring("icon:".Length), out result))
				{
					num = 1;
					continue;
				}
				return "";
			}
		}

		[Placeholder("spname:*")]
		public string ReplaceSpName(string fullPlaceholder)
		{
			int num = 1;
			int num2 = default;
			CCharacter cCharacter = default;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					int num3 = ((CharacterTeamSlot)(((StoryComponent)(_storyComponent)).CharacterSlots[num2])).GetCurrentCharacterID();
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((num3));
					if (cCharacter != null)
					{
						num = 3;
						continue;
					}
					break;
				}
				case 0:
					if (int.TryParse(fullPlaceholder.Substring("spname:".Length), out result))
					{
						num = 4;
						continue;
					}
					break;
				default:
					if (_storyComponent != null)
					{
						num = 0;
						continue;
					}
					return "storyComp not found";
				case 3:
					return ((cfg.ip_character.CIPCharacter)(((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)((CCharacter)(cCharacter)).IpId)))).Name;
				case 4:
					num2 = result - ExprUtility.Xor((-2097817526), (-2097817525));
					if (num2 >= 0)
					{
						num = 5;
						continue;
					}
					goto IL_014d;
				case 5:
					{
						if (num2 >= ((StoryComponent)(_storyComponent)).CharacterSlots.Count)
						{
							goto IL_014d;
						}
						num = 2;
						continue;
					}
					IL_014d:
					return "slotID is out of range";
				}
				break;
			}
			return "sp-parse-error";
		}

		public static string ReplacePlaceholders(string inString, IBlackboard bb)
		{
			ReplacementMethods replacementMethods = default;
			StringReplacer stringReplacer = default;
						goto __obf_state_1216_default;
			__obf_state_1216_3:
				if (replacementMethods._blackboard == bb)
				{
					stringReplacer = _cacheReplacerInstance;
				}
				goto IL_0052;
			__obf_state_1216_4:
				replacementMethods = _cacheReplacerInstance.ReplacementMethodsInstance as ReplacementMethods;
				if (replacementMethods != null)
				{
					goto __obf_state_1216_3;
				}
				goto IL_0052;
			__obf_state_1216_1:
				stringReplacer = (_cacheReplacerInstance = new StringReplacer(new ReplacementMethods(bb)));
				goto IL_002a;
			__obf_state_1216_default:
				stringReplacer = null;
				if (_cacheReplacerInstance != null)
				{
					goto __obf_state_1216_4;
				}
				goto IL_0052;
			__obf_state_1216_2:
				{
					return ((StringReplacer)(stringReplacer)).ReplacePlaceholders((string)(inString));
				}
			IL_002a:
				goto __obf_state_1216_2;
			IL_0052:
				if (stringReplacer == null)
				{
					goto __obf_state_1216_1;
				}
				goto IL_002a;


		}
	}
}
