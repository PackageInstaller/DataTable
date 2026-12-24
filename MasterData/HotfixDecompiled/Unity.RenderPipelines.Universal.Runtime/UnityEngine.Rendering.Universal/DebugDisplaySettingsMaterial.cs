namespace UnityEngine.Rendering.Universal
{
	public class DebugDisplaySettingsMaterial : IDebugDisplaySettingsData, IDebugDisplaySettingsQuery
	{
		public enum AlbedoDebugValidationPreset
		{
			DefaultLuminance,
			BlackAcrylicPaint,
			DarkSoil,
			WornAsphalt,
			DryClaySoil,
			GreenGrass,
			OldConcrete,
			RedClayTile,
			DrySand,
			NewConcrete,
			WhiteAcrylicPaint,
			FreshSnow,
			BlueSky,
			Foliage,
			Custom
		}

		private struct AlbedoDebugValidationPresetData
		{
			public string name;

			public Color color;

			public float minLuminance;

			public float maxLuminance;
		}

		private static class Strings
		{
			public const string AlbedoSettingsContainerName = "Albedo Settings";

			public const string MetallicSettingsContainerName = "Metallic Settings";

			public static readonly DebugUI.Widget.NameAndTooltip MaterialOverride = new DebugUI.Widget.NameAndTooltip
			{
				name = "Material Override",
				tooltip = "Use the drop-down to select a Material property to visualize on every GameObject on screen."
			};

			public static readonly DebugUI.Widget.NameAndTooltip VertexAttribute = new DebugUI.Widget.NameAndTooltip
			{
				name = "Vertex Attribute",
				tooltip = "Use the drop-down to select a 3D GameObject attribute, like Texture Coordinates or Vertex Color, to visualize on screen."
			};

			public static readonly DebugUI.Widget.NameAndTooltip TextureChannelOverride = new DebugUI.Widget.NameAndTooltip
			{
				name = "Texture Channel Override",
				tooltip = "todo."
			};

			public static readonly DebugUI.Widget.NameAndTooltip MaterialValidationMode = new DebugUI.Widget.NameAndTooltip
			{
				name = "Material Validation Mode",
				tooltip = "Debug and validate material properties."
			};

			public static readonly DebugUI.Widget.NameAndTooltip ValidationPreset = new DebugUI.Widget.NameAndTooltip
			{
				name = "Validation Preset",
				tooltip = "Validate using a list of preset surfaces and inputs based on real-world surfaces."
			};

			public static readonly DebugUI.Widget.NameAndTooltip AlbedoCustomColor = new DebugUI.Widget.NameAndTooltip
			{
				name = "Target Color",
				tooltip = "Custom target color for albedo validation."
			};

			public static readonly DebugUI.Widget.NameAndTooltip AlbedoMinLuminance = new DebugUI.Widget.NameAndTooltip
			{
				name = "Min Luminance",
				tooltip = "Any values set below this field are invalid and appear red on screen."
			};

			public static readonly DebugUI.Widget.NameAndTooltip AlbedoMaxLuminance = new DebugUI.Widget.NameAndTooltip
			{
				name = "Max Luminance",
				tooltip = "Any values set above this field are invalid and appear blue on screen."
			};

			public static readonly DebugUI.Widget.NameAndTooltip AlbedoHueTolerance = new DebugUI.Widget.NameAndTooltip
			{
				name = "Hue Tolerance",
				tooltip = "Validate a material based on a specific hue."
			};

			public static readonly DebugUI.Widget.NameAndTooltip AlbedoSaturationTolerance = new DebugUI.Widget.NameAndTooltip
			{
				name = "Saturation Tolerance",
				tooltip = "Validate a material based on a specific Saturation."
			};

			public static readonly DebugUI.Widget.NameAndTooltip MetallicMinValue = new DebugUI.Widget.NameAndTooltip
			{
				name = "Min Value",
				tooltip = "Any values set below this field are invalid and appear red on screen."
			};

			public static readonly DebugUI.Widget.NameAndTooltip MetallicMaxValue = new DebugUI.Widget.NameAndTooltip
			{
				name = "Max Value",
				tooltip = "Any values set above this field are invalid and appear blue on screen."
			};
		}

		internal static class WidgetFactory
		{
			internal static DebugUI.Widget CreateMaterialOverride(SettingsPanel panel)
			{
				if (WrappersManagerImpl.IsPatched(1195))
				{
					return WrappersManagerImpl.GetPatch(1195).__Gen_Wrap_424(panel);
				}
				SettingsPanel panel2 = panel;
				return new DebugUI.EnumField
				{
					nameAndTooltip = Strings.MaterialOverride,
					autoEnum = typeof(DebugMaterialMode),
					getter = () => (int)panel2.data.materialDebugMode,
					setter = (int value) =>
					{
						panel2.data.materialDebugMode = (DebugMaterialMode)value;
					},
					getIndex = () => (int)panel2.data.materialDebugMode,
					setIndex = (int value) =>
					{
						panel2.data.materialDebugMode = (DebugMaterialMode)value;
					}
				};
			}

			internal static DebugUI.Widget CreateVertexAttribute(SettingsPanel panel)
			{
				if (WrappersManagerImpl.IsPatched(1202))
				{
					return WrappersManagerImpl.GetPatch(1202).__Gen_Wrap_424(panel);
				}
				SettingsPanel panel2 = panel;
				return new DebugUI.EnumField
				{
					nameAndTooltip = Strings.VertexAttribute,
					autoEnum = typeof(DebugVertexAttributeMode),
					getter = () => (int)panel2.data.vertexAttributeDebugMode,
					setter = (int value) =>
					{
						panel2.data.vertexAttributeDebugMode = (DebugVertexAttributeMode)value;
					},
					getIndex = () => (int)panel2.data.vertexAttributeDebugMode,
					setIndex = (int value) =>
					{
						panel2.data.vertexAttributeDebugMode = (DebugVertexAttributeMode)value;
					}
				};
			}

			internal static DebugUI.Widget CreateMaterialValidationMode(SettingsPanel panel)
			{
				if (WrappersManagerImpl.IsPatched(1209))
				{
					return WrappersManagerImpl.GetPatch(1209).__Gen_Wrap_424(panel);
				}
				SettingsPanel panel2 = panel;
				return new DebugUI.EnumField
				{
					nameAndTooltip = Strings.MaterialValidationMode,
					autoEnum = typeof(DebugMaterialValidationMode),
					getter = () => (int)panel2.data.materialValidationMode,
					setter = (int value) =>
					{
						panel2.data.materialValidationMode = (DebugMaterialValidationMode)value;
					},
					getIndex = () => (int)panel2.data.materialValidationMode,
					setIndex = (int value) =>
					{
						panel2.data.materialValidationMode = (DebugMaterialValidationMode)value;
					},
					onValueChanged = (DebugUI.Field<int> _, int _) =>
					{
						DebugManager.instance.ReDrawOnScreenDebug();
					}
				};
			}

			internal static DebugUI.Widget CreateAlbedoPreset(SettingsPanel panel)
			{
				if (WrappersManagerImpl.IsPatched(1220))
				{
					return WrappersManagerImpl.GetPatch(1220).__Gen_Wrap_424(panel);
				}
				SettingsPanel panel2 = panel;
				return new DebugUI.EnumField
				{
					nameAndTooltip = Strings.ValidationPreset,
					autoEnum = typeof(AlbedoDebugValidationPreset),
					getter = () => (int)panel2.data.albedoValidationPreset,
					setter = (int value) =>
					{
						panel2.data.albedoValidationPreset = (AlbedoDebugValidationPreset)value;
					},
					getIndex = () => (int)panel2.data.albedoValidationPreset,
					setIndex = (int value) =>
					{
						panel2.data.albedoValidationPreset = (AlbedoDebugValidationPreset)value;
					},
					onValueChanged = (DebugUI.Field<int> _, int _) =>
					{
						DebugManager.instance.ReDrawOnScreenDebug();
					}
				};
			}

			internal static DebugUI.Widget CreateAlbedoCustomColor(SettingsPanel panel)
			{
				if (WrappersManagerImpl.IsPatched(1226))
				{
					return WrappersManagerImpl.GetPatch(1226).__Gen_Wrap_424(panel);
				}
				SettingsPanel panel2 = panel;
				return new DebugUI.ColorField
				{
					nameAndTooltip = Strings.AlbedoCustomColor,
					getter = () => panel2.data.albedoCompareColor,
					setter = (Color value) =>
					{
						panel2.data.albedoCompareColor = value;
					},
					isHiddenCallback = () => panel2.data.albedoValidationPreset != AlbedoDebugValidationPreset.Custom
				};
			}

			internal static DebugUI.Widget CreateAlbedoMinLuminance(SettingsPanel panel)
			{
				if (WrappersManagerImpl.IsPatched(1232))
				{
					return WrappersManagerImpl.GetPatch(1232).__Gen_Wrap_424(panel);
				}
				SettingsPanel panel2 = panel;
				return new DebugUI.FloatField
				{
					nameAndTooltip = Strings.AlbedoMinLuminance,
					getter = () => panel2.data.albedoMinLuminance,
					setter = (float value) =>
					{
						panel2.data.albedoMinLuminance = value;
					},
					incStep = 0.01f
				};
			}

			internal static DebugUI.Widget CreateAlbedoMaxLuminance(SettingsPanel panel)
			{
				if (WrappersManagerImpl.IsPatched(1237))
				{
					return WrappersManagerImpl.GetPatch(1237).__Gen_Wrap_424(panel);
				}
				SettingsPanel panel2 = panel;
				return new DebugUI.FloatField
				{
					nameAndTooltip = Strings.AlbedoMaxLuminance,
					getter = () => panel2.data.albedoMaxLuminance,
					setter = (float value) =>
					{
						panel2.data.albedoMaxLuminance = value;
					},
					incStep = 0.01f
				};
			}

			internal static DebugUI.Widget CreateAlbedoHueTolerance(SettingsPanel panel)
			{
				if (WrappersManagerImpl.IsPatched(1242))
				{
					return WrappersManagerImpl.GetPatch(1242).__Gen_Wrap_424(panel);
				}
				SettingsPanel panel2 = panel;
				return new DebugUI.FloatField
				{
					nameAndTooltip = Strings.AlbedoHueTolerance,
					getter = () => panel2.data.albedoHueTolerance,
					setter = (float value) =>
					{
						panel2.data.albedoHueTolerance = value;
					},
					incStep = 0.01f,
					isHiddenCallback = () => panel2.data.albedoValidationPreset == AlbedoDebugValidationPreset.DefaultLuminance
				};
			}

			internal static DebugUI.Widget CreateAlbedoSaturationTolerance(SettingsPanel panel)
			{
				if (WrappersManagerImpl.IsPatched(1247))
				{
					return WrappersManagerImpl.GetPatch(1247).__Gen_Wrap_424(panel);
				}
				SettingsPanel panel2 = panel;
				return new DebugUI.FloatField
				{
					nameAndTooltip = Strings.AlbedoSaturationTolerance,
					getter = () => panel2.data.albedoSaturationTolerance,
					setter = (float value) =>
					{
						panel2.data.albedoSaturationTolerance = value;
					},
					incStep = 0.01f,
					isHiddenCallback = () => panel2.data.albedoValidationPreset == AlbedoDebugValidationPreset.DefaultLuminance
				};
			}

			internal static DebugUI.Widget CreateMetallicMinValue(SettingsPanel panel)
			{
				if (WrappersManagerImpl.IsPatched(1252))
				{
					return WrappersManagerImpl.GetPatch(1252).__Gen_Wrap_424(panel);
				}
				SettingsPanel panel2 = panel;
				return new DebugUI.FloatField
				{
					nameAndTooltip = Strings.MetallicMinValue,
					getter = () => panel2.data.metallicMinValue,
					setter = (float value) =>
					{
						panel2.data.metallicMinValue = value;
					},
					incStep = 0.01f
				};
			}

			internal static DebugUI.Widget CreateMetallicMaxValue(SettingsPanel panel)
			{
				if (WrappersManagerImpl.IsPatched(1258))
				{
					return WrappersManagerImpl.GetPatch(1258).__Gen_Wrap_424(panel);
				}
				SettingsPanel panel2 = panel;
				return new DebugUI.FloatField
				{
					nameAndTooltip = Strings.MetallicMaxValue,
					getter = () => panel2.data.metallicMaxValue,
					setter = (float value) =>
					{
						panel2.data.metallicMaxValue = value;
					},
					incStep = 0.01f
				};
			}

			internal static DebugUI.Widget CreateTextureChannels(SettingsPanel panel)
			{
				if (WrappersManagerImpl.IsPatched(1264))
				{
					return WrappersManagerImpl.GetPatch(1264).__Gen_Wrap_424(panel);
				}
				SettingsPanel panel2 = panel;
				return new DebugUI.EnumField
				{
					nameAndTooltip = Strings.TextureChannelOverride,
					autoEnum = typeof(PixelValidationChannels),
					getter = () => (int)panel2.data.textureChannelsDebugMode,
					setter = (int value) =>
					{
						panel2.data.textureChannelsDebugMode = (DebugTextureChannels)value;
					},
					getIndex = () => (int)panel2.data.textureChannelsDebugMode,
					setIndex = (int value) =>
					{
						panel2.data.textureChannelsDebugMode = (DebugTextureChannels)value;
					}
				};
			}
		}

		[DisplayInfo(name = "Material", order = 2)]
		internal class SettingsPanel : DebugDisplaySettingsPanel<DebugDisplaySettingsMaterial>
		{
			public SettingsPanel(DebugDisplaySettingsMaterial data)
				: base(data)
			{
				AddWidget(DebugDisplaySettingsCommon.WidgetFactory.CreateMissingDebugShadersWarning());
				AddWidget(new DebugUI.Foldout
				{
					displayName = "Material Filters",
					flags = DebugUI.Flags.FrequentlyUsed,
					isHeader = true,
					opened = true,
					children = 
					{
						WidgetFactory.CreateMaterialOverride(this),
						WidgetFactory.CreateVertexAttribute(this),
						WidgetFactory.CreateTextureChannels(this)
					}
				});
				AddWidget(new DebugUI.Foldout
				{
					displayName = "Material Validation",
					isHeader = true,
					opened = true,
					children = 
					{
						WidgetFactory.CreateMaterialValidationMode(this),
						(DebugUI.Widget)new DebugUI.Container
						{
							displayName = "Albedo Settings",
							isHiddenCallback = () => data.materialValidationMode != DebugMaterialValidationMode.Albedo,
							children = 
							{
								WidgetFactory.CreateAlbedoPreset(this),
								WidgetFactory.CreateAlbedoCustomColor(this),
								WidgetFactory.CreateAlbedoMinLuminance(this),
								WidgetFactory.CreateAlbedoMaxLuminance(this),
								WidgetFactory.CreateAlbedoHueTolerance(this),
								WidgetFactory.CreateAlbedoSaturationTolerance(this)
							}
						},
						(DebugUI.Widget)new DebugUI.Container
						{
							displayName = "Metallic Settings",
							isHiddenCallback = () => data.materialValidationMode != DebugMaterialValidationMode.Metallic,
							children = 
							{
								WidgetFactory.CreateMetallicMinValue(this),
								WidgetFactory.CreateMetallicMaxValue(this)
							}
						}
					}
				});
			}
		}

		private AlbedoDebugValidationPresetData[] m_AlbedoDebugValidationPresetData = new AlbedoDebugValidationPresetData[15]
		{
			new AlbedoDebugValidationPresetData
			{
				name = "Default Luminance",
				color = new Color(127f / 255f, 127f / 255f, 127f / 255f),
				minLuminance = 0.01f,
				maxLuminance = 0.9f
			},
			new AlbedoDebugValidationPresetData
			{
				name = "Black Acrylic Paint",
				color = new Color(56f / 255f, 56f / 255f, 56f / 255f),
				minLuminance = 0.03f,
				maxLuminance = 0.07f
			},
			new AlbedoDebugValidationPresetData
			{
				name = "Dark Soil",
				color = new Color(1f / 3f, 61f / 255f, 49f / 255f),
				minLuminance = 0.05f,
				maxLuminance = 0.14f
			},
			new AlbedoDebugValidationPresetData
			{
				name = "Worn Asphalt",
				color = new Color(91f / 255f, 91f / 255f, 91f / 255f),
				minLuminance = 0.1f,
				maxLuminance = 0.15f
			},
			new AlbedoDebugValidationPresetData
			{
				name = "Dry Clay Soil",
				color = new Color(137f / 255f, 120f / 255f, 0.4f),
				minLuminance = 0.15f,
				maxLuminance = 0.35f
			},
			new AlbedoDebugValidationPresetData
			{
				name = "Green Grass",
				color = new Color(123f / 255f, 131f / 255f, 74f / 255f),
				minLuminance = 0.16f,
				maxLuminance = 0.26f
			},
			new AlbedoDebugValidationPresetData
			{
				name = "Old Concrete",
				color = new Color(135f / 255f, 8f / 15f, 131f / 255f),
				minLuminance = 0.17f,
				maxLuminance = 0.3f
			},
			new AlbedoDebugValidationPresetData
			{
				name = "Red Clay Tile",
				color = new Color(197f / 255f, 125f / 255f, 100f / 255f),
				minLuminance = 0.23f,
				maxLuminance = 0.33f
			},
			new AlbedoDebugValidationPresetData
			{
				name = "Dry Sand",
				color = new Color(177f / 255f, 167f / 255f, 132f / 255f),
				minLuminance = 0.2f,
				maxLuminance = 0.45f
			},
			new AlbedoDebugValidationPresetData
			{
				name = "New Concrete",
				color = new Color(185f / 255f, 182f / 255f, 175f / 255f),
				minLuminance = 0.32f,
				maxLuminance = 0.55f
			},
			new AlbedoDebugValidationPresetData
			{
				name = "White Acrylic Paint",
				color = new Color(227f / 255f, 227f / 255f, 227f / 255f),
				minLuminance = 0.75f,
				maxLuminance = 0.85f
			},
			new AlbedoDebugValidationPresetData
			{
				name = "Fresh Snow",
				color = new Color(243f / 255f, 243f / 255f, 243f / 255f),
				minLuminance = 0.85f,
				maxLuminance = 0.95f
			},
			new AlbedoDebugValidationPresetData
			{
				name = "Blue Sky",
				color = new Color(93f / 255f, 123f / 255f, 157f / 255f),
				minLuminance = new Color(93f / 255f, 123f / 255f, 157f / 255f).linear.maxColorComponent - 0.05f,
				maxLuminance = new Color(93f / 255f, 123f / 255f, 157f / 255f).linear.maxColorComponent + 0.05f
			},
			new AlbedoDebugValidationPresetData
			{
				name = "Foliage",
				color = new Color(91f / 255f, 108f / 255f, 65f / 255f),
				minLuminance = new Color(91f / 255f, 108f / 255f, 65f / 255f).linear.maxColorComponent - 0.05f,
				maxLuminance = new Color(91f / 255f, 108f / 255f, 65f / 255f).linear.maxColorComponent + 0.05f
			},
			new AlbedoDebugValidationPresetData
			{
				name = "Custom",
				color = new Color(127f / 255f, 127f / 255f, 127f / 255f),
				minLuminance = 0.01f,
				maxLuminance = 0.9f
			}
		};

		private AlbedoDebugValidationPreset m_AlbedoValidationPreset;

		private float m_AlbedoHueTolerance = 0.104f;

		private float m_AlbedoSaturationTolerance = 0.214f;

		public AlbedoDebugValidationPreset albedoValidationPreset
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1179))
				{
					return WrappersManagerImpl.GetPatch(1179).__Gen_Wrap_427(this);
				}
				return m_AlbedoValidationPreset;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1180))
				{
					WrappersManagerImpl.GetPatch(1180).__Gen_Wrap_428(this, value);
					return;
				}
				m_AlbedoValidationPreset = value;
				AlbedoDebugValidationPresetData albedoDebugValidationPresetData = m_AlbedoDebugValidationPresetData[(int)value];
				albedoMinLuminance = albedoDebugValidationPresetData.minLuminance;
				albedoMaxLuminance = albedoDebugValidationPresetData.maxLuminance;
				albedoCompareColor = albedoDebugValidationPresetData.color;
			}
		}

		public float albedoMinLuminance { get; set; } = 0.01f;

		public float albedoMaxLuminance { get; set; } = 0.9f;

		public float albedoHueTolerance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1184))
				{
					return WrappersManagerImpl.GetPatch(1184).__Gen_Wrap_7(this);
				}
				if (m_AlbedoValidationPreset != AlbedoDebugValidationPreset.DefaultLuminance)
				{
					return m_AlbedoHueTolerance;
				}
				return 1f;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1185))
				{
					WrappersManagerImpl.GetPatch(1185).__Gen_Wrap_13(this, value);
				}
				else
				{
					m_AlbedoHueTolerance = value;
				}
			}
		}

		public float albedoSaturationTolerance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1186))
				{
					return WrappersManagerImpl.GetPatch(1186).__Gen_Wrap_7(this);
				}
				if (m_AlbedoValidationPreset != AlbedoDebugValidationPreset.DefaultLuminance)
				{
					return m_AlbedoSaturationTolerance;
				}
				return 1f;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1187))
				{
					WrappersManagerImpl.GetPatch(1187).__Gen_Wrap_13(this, value);
				}
				else
				{
					m_AlbedoSaturationTolerance = value;
				}
			}
		}

		public Color albedoCompareColor { get; set; } = new Color(127f / 255f, 127f / 255f, 127f / 255f, 1f);

		public float metallicMinValue { get; set; }

		public float metallicMaxValue { get; set; } = 0.9f;

		public DebugMaterialValidationMode materialValidationMode { get; set; }

		public DebugMaterialMode materialDebugMode { get; set; }

		public DebugVertexAttributeMode vertexAttributeDebugMode { get; set; }

		public DebugTextureChannels textureChannelsDebugMode { get; set; }

		public bool AreAnySettingsActive
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1188))
				{
					return WrappersManagerImpl.GetPatch(1188).__Gen_Wrap_0(this);
				}
				if (materialDebugMode == DebugMaterialMode.None && vertexAttributeDebugMode == DebugVertexAttributeMode.None)
				{
					return materialValidationMode != DebugMaterialValidationMode.None;
				}
				return true;
			}
		}

		public bool IsPostProcessingAllowed
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1191))
				{
					return WrappersManagerImpl.GetPatch(1191).__Gen_Wrap_0(this);
				}
				return !AreAnySettingsActive;
			}
		}

		public bool IsLightingActive
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1192))
				{
					return WrappersManagerImpl.GetPatch(1192).__Gen_Wrap_0(this);
				}
				return !AreAnySettingsActive;
			}
		}

		public bool TryGetScreenClearColor(ref Color color)
		{
			if (WrappersManagerImpl.IsPatched(1193))
			{
				return WrappersManagerImpl.GetPatch(1193).__Gen_Wrap_419(this, ref color);
			}
			return false;
		}

		IDebugDisplaySettingsPanelDisposable IDebugDisplaySettingsData.CreatePanel()
		{
			if (WrappersManagerImpl.IsPatched(1194))
			{
				return WrappersManagerImpl.GetPatch(1194).__Gen_Wrap_420(this);
			}
			return new SettingsPanel(this);
		}
	}
}
