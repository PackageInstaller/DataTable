namespace VGame.AutoTest
{
	public static class AutoTestBootListener
	{
		private const string TriggerEventTypeName = "Evt_ShowUIPanel";

		private const string PanelNameField = "PanelName";

		private const string TriggerPanelName = "LoginPanel";

		private const bool AutoRunOnLogin = true;

		private static bool s_armed;

		private static bool s_listening;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Arm()
		{
			if (s_armed)
			{
				return;
			}
			s_armed = true;
			try
			{
				if (!AutoTestAutoRunner.IsFeatureEnabled())
				{
					AutoTestLog.Info("BootListener: feature disabled by config — not subscribing.");
					return;
				}
				if (!AutoTestEventTap.IsAvailable)
				{
					AutoTestLog.Info("BootListener: AutoTestEventHook not found, auto-run-on-login disabled.");
					return;
				}
				AutoTestEventTap.Acquire(typeof(AutoTestBootListener));
				AutoTestEventTap.OnEventDetailed += OnHostEvent;
				s_listening = true;
			}
			catch (Exception ex)
			{
				AutoTestLog.Warn("BootListener: failed to arm: " + ex.Message);
			}
		}

		private static void OnHostEvent(Type eventType, object evt, string channel)
		{
			try
			{
				if (!(eventType == null) && !(eventType.Name != "Evt_ShowUIPanel"))
				{
					FieldInfo field = eventType.GetField("PanelName", BindingFlags.Instance | BindingFlags.Public);
					if (!(field == null) && !(field.GetValue(evt) as string != "LoginPanel"))
					{
						Unsubscribe();
						AutoTestLog.Info("BootListener: login panel shown — triggering auto-run.");
						AutoTestAutoRunner.TryRunOnce();
					}
				}
			}
			catch (Exception ex)
			{
				AutoTestLog.Warn("BootListener: error handling event: " + ex.Message);
			}
		}

		private static void Unsubscribe()
		{
			if (s_listening)
			{
				try
				{
					AutoTestEventTap.OnEventDetailed -= OnHostEvent;
					AutoTestEventTap.Release(typeof(AutoTestBootListener));
				}
				catch
				{
				}
				s_listening = false;
			}
		}
	}
}
