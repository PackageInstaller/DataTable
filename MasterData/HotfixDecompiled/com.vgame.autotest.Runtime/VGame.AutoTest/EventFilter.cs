namespace VGame.AutoTest
{
	public static class EventFilter
	{
		private static readonly HashSet<string> s_userActionTypes = new HashSet<string>
		{
			"Evt_OnTap", "Evt_OnBeginHold", "Evt_OnEndHold", "Evt_KeyTap", "Evt_InputVKey", "Evt_OnPress", "Evt_OnEnemyTap", "Evt_ShowUIPanel", "Evt_CloseUIPanel", "Evt_PlayUIAnimation",
			"Evt_PlayCloseUITween"
		};

		private static readonly Dictionary<string, bool> s_resultCache = new Dictionary<string, bool>(64);

		public static bool ShouldRecord(string eventTypeName)
		{
			if (s_resultCache.TryGetValue(eventTypeName, out var value))
			{
				return value;
			}
			value = s_userActionTypes.Contains(eventTypeName);
			s_resultCache[eventTypeName] = value;
			return value;
		}

		public static void AddUserActionType(string eventTypeName)
		{
			s_userActionTypes.Add(eventTypeName);
			s_resultCache.Remove(eventTypeName);
		}

		public static void RemoveUserActionType(string eventTypeName)
		{
			s_userActionTypes.Remove(eventTypeName);
			s_resultCache.Remove(eventTypeName);
		}

		public static IReadOnlyCollection<string> GetUserActionTypes()
		{
			return s_userActionTypes;
		}
	}
}
