namespace VGame.AutoTest
{
	public static class AutoTestProjectHooks
	{
		private sealed class BlockerName
		{
			public string Name;

			public bool AllowAffix;
		}

		private const string DefaultUiRoot = "YIUILayerRoot";

		private static string s_uiRoot = "YIUILayerRoot";

		private static readonly List<BlockerName> s_blockerNames = new List<BlockerName>
		{
			new BlockerName
			{
				Name = "LayerBlock",
				AllowAffix = true
			},
			new BlockerName
			{
				Name = "FullScreenBlock",
				AllowAffix = false
			}
		};

		private static string s_dialoguePanel = "DialoguePanel";

		private static string s_dialogueOptionMarker = "ChoseButton";

		private static string s_dialogueContinueNode = "ClickSkip";

		private static string s_chatSendText = "发送";

		private static string s_chatGroupNode = "ChatMsgGroup";

		private static Func<string, bool> s_eventNoiseFilter;

		private static readonly string[] s_defaultNoisyEvents = new string[5] { "InputVKey", "Tick", "Update", "Heartbeat", "TimeScale" };

		private static Func<bool> s_uiLockProbe;

		private static Func<bool?> s_chatDrainEndSignalProbe;

		public static string UiRootName => s_uiRoot;

		public static string DialoguePanelName => s_dialoguePanel;

		public static string DialogueOptionMarker => s_dialogueOptionMarker;

		public static string DialogueContinueNode => s_dialogueContinueNode;

		public static string ChatSendButtonText => s_chatSendText;

		public static string ChatGroupNode => s_chatGroupNode;

		public static bool HasUiLockProbe => s_uiLockProbe != null;

		public static void RegisterUiRoot(string name)
		{
			if (!string.IsNullOrEmpty(name))
			{
				s_uiRoot = name;
			}
		}

		public static void RegisterBlockerNames(params string[] names)
		{
			RegisterBlockerNamesWithAffix(allowAffix: false, names);
		}

		public static void RegisterBlockerNamesWithAffix(bool allowAffix, params string[] names)
		{
			if (names == null || names.Length == 0)
			{
				return;
			}
			s_blockerNames.Clear();
			for (int i = 0; i < names.Length; i++)
			{
				if (!string.IsNullOrEmpty(names[i]))
				{
					s_blockerNames.Add(new BlockerName
					{
						Name = names[i],
						AllowAffix = allowAffix
					});
				}
			}
		}

		public static bool IsBlockerName(string leafName)
		{
			if (string.IsNullOrEmpty(leafName))
			{
				return false;
			}
			for (int i = 0; i < s_blockerNames.Count; i++)
			{
				BlockerName blockerName = s_blockerNames[i];
				if (leafName.Equals(blockerName.Name, StringComparison.Ordinal))
				{
					return true;
				}
				if (blockerName.AllowAffix && (leafName.StartsWith(blockerName.Name, StringComparison.Ordinal) || leafName.EndsWith(blockerName.Name, StringComparison.Ordinal)))
				{
					return true;
				}
			}
			return false;
		}

		public static void RegisterDialogue(string panelName, string optionMarker, string continueNode)
		{
			if (!string.IsNullOrEmpty(panelName))
			{
				s_dialoguePanel = panelName;
			}
			if (!string.IsNullOrEmpty(optionMarker))
			{
				s_dialogueOptionMarker = optionMarker;
			}
			if (!string.IsNullOrEmpty(continueNode))
			{
				s_dialogueContinueNode = continueNode;
			}
		}

		public static bool IsDialogueChoicePath(string targetPath)
		{
			if (string.IsNullOrEmpty(targetPath))
			{
				return false;
			}
			if (targetPath.IndexOf(s_dialoguePanel, StringComparison.Ordinal) < 0)
			{
				return false;
			}
			int num = targetPath.LastIndexOf('/');
			string text = ((num >= 0) ? targetPath.Substring(num + 1) : targetPath);
			if (!string.IsNullOrEmpty(text))
			{
				return text.StartsWith(s_dialogueOptionMarker, StringComparison.Ordinal);
			}
			return false;
		}

		public static bool IsDialoguePanelActive()
		{
			Transform[] array = UnityEngine.Object.FindObjectsOfType<Transform>(includeInactive: true);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != null && array[i].name.StartsWith(s_dialoguePanel, StringComparison.Ordinal) && array[i].gameObject.activeInHierarchy)
				{
					return true;
				}
			}
			return false;
		}

		public static void RegisterChatSend(string buttonText, string groupNode)
		{
			if (!string.IsNullOrEmpty(buttonText))
			{
				s_chatSendText = buttonText;
			}
			if (!string.IsNullOrEmpty(groupNode))
			{
				s_chatGroupNode = groupNode;
			}
		}

		public static void RegisterEventNoiseFilter(Func<string, bool> isNoise)
		{
			s_eventNoiseFilter = isNoise;
		}

		public static bool IsNoisyEvent(string eventTypeName)
		{
			if (string.IsNullOrEmpty(eventTypeName))
			{
				return true;
			}
			if (s_eventNoiseFilter != null)
			{
				try
				{
					if (s_eventNoiseFilter(eventTypeName))
					{
						return true;
					}
				}
				catch (Exception ex)
				{
					AutoTestLog.Warn("ProjectHooks: event noise filter threw: " + ex.Message);
				}
			}
			for (int i = 0; i < s_defaultNoisyEvents.Length; i++)
			{
				if (eventTypeName.IndexOf(s_defaultNoisyEvents[i], StringComparison.Ordinal) >= 0)
				{
					return true;
				}
			}
			return false;
		}

		public static void RegisterUiLockProbe(Func<bool> isLocked)
		{
			s_uiLockProbe = isLocked;
		}

		public static void TryEnableHostUiLock(string typeShortName = "AutoTestUiLock")
		{
			if (s_uiLockProbe != null)
			{
				return;
			}
			try
			{
				Type type = FindTypeByShortName(typeShortName);
				if (type == null)
				{
					return;
				}
				FieldInfo field = type.GetField("Enabled", BindingFlags.Static | BindingFlags.Public);
				PropertyInfo isLockedProp = type.GetProperty("IsLocked", BindingFlags.Static | BindingFlags.Public);
				if (field == null || isLockedProp == null)
				{
					return;
				}
				field.SetValue(null, true);
				s_uiLockProbe = () =>
				{
					object value = isLockedProp.GetValue(null);
					bool flag = default;
					int num;
					if (value is bool)
					{
						flag = (bool)value;
						num = 1;
					}
					else
					{
						num = 0;
					}
					return (byte)((uint)num & (flag ? 1u : 0u)) != 0;
				};
				AutoTestLog.Info("ProjectHooks: UI input-lock gate '" + typeShortName + "' enabled.");
			}
			catch (Exception ex)
			{
				AutoTestLog.Warn("ProjectHooks: failed to enable host UI lock: " + ex.Message);
			}
		}

		public static void DisableHostUiLock(string typeShortName = "AutoTestUiLock")
		{
			s_uiLockProbe = null;
			try
			{
				Type type = FindTypeByShortName(typeShortName);
				if (!(type == null))
				{
					type.GetField("Enabled", BindingFlags.Static | BindingFlags.Public)?.SetValue(null, false);
					type.GetMethod("Reset", BindingFlags.Static | BindingFlags.Public)?.Invoke(null, null);
				}
			}
			catch
			{
			}
		}

		private static Type FindTypeByShortName(string shortName)
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				Type[] types;
				try
				{
					types = assembly.GetTypes();
				}
				catch (ReflectionTypeLoadException ex)
				{
					types = ex.Types;
				}
				catch
				{
					continue;
				}
				if (types == null)
				{
					continue;
				}
				Type[] array = types;
				foreach (Type type in array)
				{
					if (type != null && type.Name == shortName)
					{
						return type;
					}
				}
			}
			return null;
		}

		public static bool IsUiInputLocked()
		{
			if (s_uiLockProbe == null)
			{
				return false;
			}
			try
			{
				return s_uiLockProbe();
			}
			catch (Exception ex)
			{
				AutoTestLog.Warn("ProjectHooks: UI lock probe threw: " + ex.Message);
				return false;
			}
		}

		public static void RegisterChatDrainEndSignal(Func<bool?> probe)
		{
			s_chatDrainEndSignalProbe = probe;
		}

		public static void TryEnableHostChatDrainSignal()
		{
			if (s_chatDrainEndSignalProbe != null)
			{
				return;
			}
			try
			{
				Type type = FindTypeByShortName("YIUIComponent");
				Type storyComponentType = FindTypeByShortName("StoryComponent");
				if (type == null || storyComponentType == null)
				{
					return;
				}
				FieldInfo clientSceneField = type.GetField("ClientScene", BindingFlags.Static | BindingFlags.Public);
				if (clientSceneField == null)
				{
					return;
				}
				MethodInfo getComponentOpen = null;
				FieldInfo phoneInfoField = storyComponentType.GetField("PhoneStoryInfo", BindingFlags.Instance | BindingFlags.Public);
				if (phoneInfoField == null)
				{
					return;
				}
				FieldInfo statusField = phoneInfoField.FieldType.GetField("Status", BindingFlags.Instance | BindingFlags.Public);
				if (statusField == null)
				{
					return;
				}
				s_chatDrainEndSignalProbe = () =>
				{
					object value = clientSceneField.GetValue(null);
					if (value == null)
					{
						return (bool?)null;
					}
					if (getComponentOpen == null)
					{
						MethodInfo[] methods = value.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public);
						foreach (MethodInfo methodInfo in methods)
						{
							if (methodInfo.Name == "GetComponent" && methodInfo.IsGenericMethodDefinition && methodInfo.GetGenericArguments().Length == 1 && methodInfo.GetParameters().Length == 0)
							{
								getComponentOpen = methodInfo;
								break;
							}
						}
						if (getComponentOpen == null)
						{
							return (bool?)null;
						}
					}
					object obj = getComponentOpen.MakeGenericMethod(storyComponentType).Invoke(value, null);
					if (obj == null)
					{
						return (bool?)null;
					}
					object value2 = phoneInfoField.GetValue(obj);
					if (value2 == null)
					{
						return (bool?)null;
					}
					object value3 = statusField.GetValue(value2);
					return (value3 == null || !(value3.ToString() == "Finish")) ? new bool?(false) : new bool?(true);
				};
				AutoTestLog.Info("ProjectHooks: chat drain end signal (StoryComponent.PhoneStoryInfo.Status) enabled.");
			}
			catch (Exception ex)
			{
				AutoTestLog.Warn("ProjectHooks: failed to enable chat drain end signal: " + ex.Message);
				s_chatDrainEndSignalProbe = null;
			}
		}

		public static bool? GetChatDrainEndSignal()
		{
			if (s_chatDrainEndSignalProbe == null)
			{
				return null;
			}
			try
			{
				return s_chatDrainEndSignalProbe();
			}
			catch (Exception ex)
			{
				AutoTestLog.Warn("ProjectHooks: chat drain end signal probe threw: " + ex.Message);
				return null;
			}
		}
	}
}
