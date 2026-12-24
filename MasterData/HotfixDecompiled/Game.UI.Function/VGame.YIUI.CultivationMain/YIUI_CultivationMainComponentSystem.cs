namespace VGame.YIUI.CultivationMain
{
	[FriendOf(typeof(YIUI_CultivationMainComponent))]
	public static class YIUI_CultivationMainComponentSystem
	{
		public static GameObject GetCharacterModelByPosition(this YIUI_CultivationMainComponent self, int characterPosition)
		{
			int num = 1;
			StoryComponent storyComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return null;
				case 2:
					return ((StoryComponent)(storyComponent)).GetCharacterGameObject((characterPosition));
				}
				StoryComponent storyComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
				if (storyComponent2 == null)
				{
					storyComponent = storyComponent2;
					num = 0;
				}
				else
				{
					storyComponent = storyComponent2;
					num = 2;
				}
			}
		}

		public static GameObject GetCharacterModelByID(this YIUI_CultivationMainComponent self, int storyCharacterID)
		{
			return DialogueUtil.GetStoryObjectCache((storyCharacterID));
		}

		public static void SetCharacterPerspectiveRemovalEnable(this YIUI_CultivationMainComponent self, int characterPosition, bool enable)
		{
			PerspectiveRemoval perspectiveRemoval = default;
			GameObject gameObject = default;
						goto __obf_state_797_default;
			__obf_state_797_0:
				((Behaviour)(perspectiveRemoval)).enabled = ((enable ? ((byte)1) : ((byte)0))) != 0;
				return;
			__obf_state_797_default:
				gameObject = ((YIUI_CultivationMainComponent)(self)).GetCharacterModelByPosition((characterPosition));
				if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_797_1;
			__obf_state_797_1:
				perspectiveRemoval = ((GameObject)(gameObject)).GetComponentInChildren<PerspectiveRemoval>();
				if ((UnityEngine.Object)(perspectiveRemoval) != (UnityEngine.Object)(null))
				{
					goto __obf_state_797_0;
				}
				return;


		}

		public static void SetCharactersInteractTriggerEnable(this YIUI_CultivationMainComponent self, bool enable)
		{
			switch (0)
			{
			default:
			{
				using IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(((Entity)(self)).ClientScene())).CultivationComp())).ScriptComp())).GetCharacters((Func<CultivationCharacterData, bool>)(null)).GetEnumerator();
				GameObject gameObject = default;
				CultivationCharacterData current = default;
				CultivationInteractableTrigger cultivationInteractableTrigger = default;
				while (true)
				{
					int num = 3;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
							{
								num = 4;
								continue;
							}
							break;
						default:
							current = enumerator.Current;
							gameObject = ((YIUI_CultivationMainComponent)(self)).GetCharacterModelByPosition((current.Position));
							if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
							{
								num = 0;
								continue;
							}
							goto IL_00fd;
						case 3:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 5;
							continue;
						case 0:
							gameObject = ((YIUI_CultivationMainComponent)(self)).GetCharacterModelByID((current.StoryCharacterID));
							goto IL_00fd;
						case 2:
							((Behaviour)(cultivationInteractableTrigger)).enabled = ((enable ? ((byte)1) : ((byte)0))) != 0;
							break;
						case 4:
							{
								cultivationInteractableTrigger = ((GameObject)(gameObject)).GetComponent<CultivationInteractableTrigger>();
								if ((UnityEngine.Object)(cultivationInteractableTrigger) != (UnityEngine.Object)(null))
								{
									num = 2;
									continue;
								}
								break;
							}
							IL_00fd:
							num = 1;
							continue;
						}
						break;
					}
				}
			}
			}
		}

		public static void SetCharactersModelVisible(this YIUI_CultivationMainComponent self, bool visible)
		{
			switch (0)
			{
			default:
			{
				using IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(((Entity)(self)).ClientScene())).CultivationComp())).ScriptComp())).GetVisibleCharacters().GetEnumerator();
				GameObject gameObject = default;
				CultivationCharacterData current = default;
				while (true)
				{
					int num = 3;
					while (true)
					{
						switch (num)
						{
						case 3:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 4;
							continue;
						case 0:
							gameObject = ((YIUI_CultivationMainComponent)(self)).GetCharacterModelByID((current.StoryCharacterID));
							goto IL_00d4;
						case 2:
							if ((UnityEngine.Object)(((Transform)(((GameObject)(gameObject)).transform)).parent) != (UnityEngine.Object)(null))
							{
								num = 1;
								continue;
							}
							break;
						case 5:
							if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
							{
								num = 2;
								continue;
							}
							break;
						case 1:
							((GameObject)(((UnityEngine.Component)(((Transform)(((GameObject)(gameObject)).transform)).parent)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
							break;
						default:
							{
								current = enumerator.Current;
								gameObject = ((YIUI_CultivationMainComponent)(self)).GetCharacterModelByPosition((current.Position));
								if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
								{
									num = 0;
									continue;
								}
								goto IL_00d4;
							}
							IL_00d4:
							num = 5;
							continue;
						}
						break;
					}
				}
			}
			}
		}
	}
}
