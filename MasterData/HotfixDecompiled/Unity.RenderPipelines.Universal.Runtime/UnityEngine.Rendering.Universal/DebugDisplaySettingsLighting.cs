namespace UnityEngine.Rendering.Universal
{
	public class DebugDisplaySettingsLighting : IDebugDisplaySettingsData, IDebugDisplaySettingsQuery
	{
		internal static class Strings
		{
			public static readonly DebugUI.Widget.NameAndTooltip LightingDebugMode = new DebugUI.Widget.NameAndTooltip
			{
				name = "Lighting Debug Mode",
				tooltip = "Use the drop-down to select which lighting and shadow debug information to overlay on the screen."
			};

			public static readonly DebugUI.Widget.NameAndTooltip LightingFeatures = new DebugUI.Widget.NameAndTooltip
			{
				name = "Lighting Features",
				tooltip = "Filter and debug selected lighting features in the system."
			};

			public static readonly DebugUI.Widget.NameAndTooltip HDRDebugMode = new DebugUI.Widget.NameAndTooltip
			{
				name = "HDR Debug Mode",
				tooltip = "Select which HDR brightness debug information to overlay on the screen."
			};
		}

		internal static class WidgetFactory
		{
			internal static DebugUI.Widget CreateLightingDebugMode(SettingsPanel panel)
			{
				if (WrappersManagerImpl.IsPatched(1160))
				{
					return WrappersManagerImpl.GetPatch(1160).__Gen_Wrap_424(panel);
				}
				SettingsPanel panel2 = panel;
				return new DebugUI.EnumField
				{
					nameAndTooltip = Strings.LightingDebugMode,
					autoEnum = typeof(DebugLightingMode),
					getter = () => (int)panel2.data.lightingDebugMode,
					setter = (int value) =>
					{
						panel2.data.lightingDebugMode = (DebugLightingMode)value;
					},
					getIndex = () => (int)panel2.data.lightingDebugMode,
					setIndex = (int value) =>
					{
						panel2.data.lightingDebugMode = (DebugLightingMode)value;
					}
				};
			}

			internal static DebugUI.Widget CreateLightingFeatures(SettingsPanel panel)
			{
				if (WrappersManagerImpl.IsPatched(1167))
				{
					return WrappersManagerImpl.GetPatch(1167).__Gen_Wrap_424(panel);
				}
				SettingsPanel panel2 = panel;
				return new DebugUI.BitField
				{
					nameAndTooltip = Strings.LightingFeatures,
					getter = () => panel2.data.lightingFeatureFlags,
					setter = (Enum value) =>
					{
						panel2.data.lightingFeatureFlags = (DebugLightingFeatureFlags)(object)value;
					},
					enumType = typeof(DebugLightingFeatureFlags)
				};
			}

			internal static DebugUI.Widget CreateHDRDebugMode(SettingsPanel panel)
			{
				if (WrappersManagerImpl.IsPatched(1172))
				{
					return WrappersManagerImpl.GetPatch(1172).__Gen_Wrap_424(panel);
				}
				SettingsPanel panel2 = panel;
				return new DebugUI.EnumField
				{
					nameAndTooltip = Strings.HDRDebugMode,
					autoEnum = typeof(HDRDebugMode),
					getter = () => (int)panel2.data.hdrDebugMode,
					setter = (int value) =>
					{
						panel2.data.hdrDebugMode = (HDRDebugMode)value;
					},
					getIndex = () => (int)panel2.data.hdrDebugMode,
					setIndex = (int value) =>
					{
						panel2.data.hdrDebugMode = (HDRDebugMode)value;
					}
				};
			}
		}

		[DisplayInfo(name = "Lighting", order = 3)]
		internal class SettingsPanel : DebugDisplaySettingsPanel<DebugDisplaySettingsLighting>
		{
			public SettingsPanel(DebugDisplaySettingsLighting data)
				: base(data)
			{
				AddWidget(DebugDisplaySettingsCommon.WidgetFactory.CreateMissingDebugShadersWarning());
				AddWidget(new DebugUI.Foldout
				{
					displayName = "Lighting Debug Modes",
					flags = DebugUI.Flags.FrequentlyUsed,
					isHeader = true,
					opened = true,
					children = 
					{
						WidgetFactory.CreateLightingDebugMode(this),
						WidgetFactory.CreateHDRDebugMode(this),
						WidgetFactory.CreateLightingFeatures(this)
					}
				});
			}
		}

		public DebugLightingMode lightingDebugMode { get; set; }

		public DebugLightingFeatureFlags lightingFeatureFlags { get; set; }

		public HDRDebugMode hdrDebugMode { get; set; }

		public bool AreAnySettingsActive
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1153))
				{
					return WrappersManagerImpl.GetPatch(1153).__Gen_Wrap_0(this);
				}
				if (lightingDebugMode == DebugLightingMode.None && lightingFeatureFlags == DebugLightingFeatureFlags.None)
				{
					return hdrDebugMode != HDRDebugMode.None;
				}
				return true;
			}
		}

		public bool IsPostProcessingAllowed
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1156))
				{
					return WrappersManagerImpl.GetPatch(1156).__Gen_Wrap_0(this);
				}
				if (lightingDebugMode != DebugLightingMode.Reflections)
				{
					return lightingDebugMode != DebugLightingMode.ReflectionsWithSmoothness;
				}
				return false;
			}
		}

		public bool IsLightingActive
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1157))
				{
					return WrappersManagerImpl.GetPatch(1157).__Gen_Wrap_0(this);
				}
				return true;
			}
		}

		public bool TryGetScreenClearColor(ref Color color)
		{
			if (WrappersManagerImpl.IsPatched(1158))
			{
				return WrappersManagerImpl.GetPatch(1158).__Gen_Wrap_419(this, ref color);
			}
			return false;
		}

		IDebugDisplaySettingsPanelDisposable IDebugDisplaySettingsData.CreatePanel()
		{
			if (WrappersManagerImpl.IsPatched(1159))
			{
				return WrappersManagerImpl.GetPatch(1159).__Gen_Wrap_420(this);
			}
			return new SettingsPanel(this);
		}
	}
}
