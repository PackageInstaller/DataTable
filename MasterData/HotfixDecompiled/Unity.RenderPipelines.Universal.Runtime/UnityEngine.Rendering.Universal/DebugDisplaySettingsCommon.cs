namespace UnityEngine.Rendering.Universal
{
	internal class DebugDisplaySettingsCommon : IDebugDisplaySettingsData, IDebugDisplaySettingsQuery
	{
		internal static class WidgetFactory
		{
			internal static DebugUI.Widget CreateMissingDebugShadersWarning()
			{
				if (WrappersManagerImpl.IsPatched(1147))
				{
					return WrappersManagerImpl.GetPatch(1147).__Gen_Wrap_421();
				}
				return new DebugUI.MessageBox
				{
					displayName = "Warning: the debug shader variants are missing. Ensure that the \"Strip Debug Variants\" option is disabled in URP Global Settings.",
					style = DebugUI.MessageBox.Style.Warning,
					isHiddenCallback = () => !(UniversalRenderPipelineGlobalSettings.instance != null) || !UniversalRenderPipelineGlobalSettings.instance.stripDebugVariants
				};
			}
		}

		[DisplayInfo(name = "Frequently Used", order = -1)]
		private class SettingsPanel : DebugDisplaySettingsPanel
		{
			private const string k_GoToSectionString = "Go to Section...";

			public override DebugUI.Flags Flags
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(1152))
					{
						return WrappersManagerImpl.GetPatch(1152).__Gen_Wrap_422(this);
					}
					return DebugUI.Flags.FrequentlyUsed;
				}
			}

			public SettingsPanel()
			{
				AddWidget(WidgetFactory.CreateMissingDebugShadersWarning());
				DebugUI.Widget[] items = DebugManager.instance.GetItems(DebugUI.Flags.FrequentlyUsed);
				foreach (DebugUI.Widget widget in items)
				{
					DebugUI.Foldout foldout = widget as DebugUI.Foldout;
					if (foldout != null)
					{
						if (foldout.contextMenuItems == null)
						{
							foldout.contextMenuItems = new List<DebugUI.Foldout.ContextMenuItem>();
						}
						foldout.contextMenuItems.Add(new DebugUI.Foldout.ContextMenuItem
						{
							displayName = "Go to Section...",
							action = () =>
							{
								int num = DebugManager.instance.PanelIndex(foldout.panel.displayName);
								if (num >= 0)
								{
									DebugManager.instance.RequestEditorWindowPanelIndex(num);
								}
							}
						});
					}
					AddWidget(widget);
				}
			}

			public DebugUI.Flags <>iFixBaseProxy_get_Flags()
			{
				return base.Flags;
			}
		}

		public bool AreAnySettingsActive
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1142))
				{
					return WrappersManagerImpl.GetPatch(1142).__Gen_Wrap_0(this);
				}
				return false;
			}
		}

		public bool IsPostProcessingAllowed
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1143))
				{
					return WrappersManagerImpl.GetPatch(1143).__Gen_Wrap_0(this);
				}
				return true;
			}
		}

		public bool IsLightingActive
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1144))
				{
					return WrappersManagerImpl.GetPatch(1144).__Gen_Wrap_0(this);
				}
				return true;
			}
		}

		public bool TryGetScreenClearColor(ref Color _)
		{
			if (WrappersManagerImpl.IsPatched(1145))
			{
				return WrappersManagerImpl.GetPatch(1145).__Gen_Wrap_419(this, ref _);
			}
			return false;
		}

		public IDebugDisplaySettingsPanelDisposable CreatePanel()
		{
			if (WrappersManagerImpl.IsPatched(1146))
			{
				return WrappersManagerImpl.GetPatch(1146).__Gen_Wrap_420(this);
			}
			return new SettingsPanel();
		}
	}
}
