namespace UnityEngine.Rendering
{
	public class DebugDisplaySettingsUI : IDebugData
	{
		private IEnumerable<IDebugDisplaySettingsPanelDisposable> m_DisposablePanels;

		private IDebugDisplaySettings m_Settings;

		private void Reset()
		{
			if (WrappersManagerImpl.IsPatched(555))
			{
				WrappersManagerImpl.GetPatch(555).__Gen_Wrap_12(this);
			}
			else if (m_Settings != null)
			{
				m_Settings.Reset();
				UnregisterDebug();
				RegisterDebug(m_Settings);
				DebugManager.instance.RefreshEditor();
			}
		}

		public void RegisterDebug(IDebugDisplaySettings settings)
		{
			if (WrappersManagerImpl.IsPatched(559))
			{
				WrappersManagerImpl.GetPatch(559).__Gen_Wrap_7(this, settings);
				return;
			}
			DebugManager debugManager = DebugManager.instance;
			List<IDebugDisplaySettingsPanelDisposable> panels = new List<IDebugDisplaySettingsPanelDisposable>();
			debugManager.RegisterData(this);
			m_Settings = settings;
			m_DisposablePanels = panels;
			Action<IDebugDisplaySettingsData> onExecute = (IDebugDisplaySettingsData data) =>
			{
				IDebugDisplaySettingsPanelDisposable debugDisplaySettingsPanelDisposable = data.CreatePanel();
				DebugUI.Widget[] widgets = debugDisplaySettingsPanelDisposable.Widgets;
				DebugUI.Panel panel = debugManager.GetPanel(debugDisplaySettingsPanelDisposable.PanelName, createIfNull: true, (debugDisplaySettingsPanelDisposable is DebugDisplaySettingsPanel debugDisplaySettingsPanel) ? debugDisplaySettingsPanel.Order : 0);
				ObservableList<DebugUI.Widget> children = panel.children;
				panel.flags = debugDisplaySettingsPanelDisposable.Flags;
				panels.Add(debugDisplaySettingsPanelDisposable);
				children.Add(widgets);
			};
			m_Settings.ForEach(onExecute);
		}

		public void UnregisterDebug()
		{
			if (WrappersManagerImpl.IsPatched(556))
			{
				WrappersManagerImpl.GetPatch(556).__Gen_Wrap_12(this);
				return;
			}
			DebugManager instance = DebugManager.instance;
			foreach (IDebugDisplaySettingsPanelDisposable disposablePanel in m_DisposablePanels)
			{
				DebugUI.Widget[] widgets = disposablePanel.Widgets;
				string panelName = disposablePanel.PanelName;
				ObservableList<DebugUI.Widget> children = instance.GetPanel(panelName, createIfNull: true).children;
				disposablePanel.Dispose();
				children.Remove(widgets);
			}
			m_DisposablePanels = null;
			instance.UnregisterData(this);
		}

		public Action GetReset()
		{
			if (WrappersManagerImpl.IsPatched(566))
			{
				return WrappersManagerImpl.GetPatch(566).__Gen_Wrap_229(this);
			}
			return Reset;
		}
	}
}
