namespace UnityEngine.Rendering
{
	public class DebugDisplaySettingsVolume : IDebugDisplaySettingsData, IDebugDisplaySettingsQuery
	{
		private static class Styles
		{
			public static readonly GUIContent none = new GUIContent("None");

			public static readonly GUIContent editorCamera = new GUIContent("Editor Camera");
		}

		private static class Strings
		{
			public static readonly string none = "None";

			public static readonly string camera = "Camera";

			public static readonly string parameter = "Parameter";

			public static readonly string component = "Component";

			public static readonly string debugViewNotSupported = "Debug view not supported";

			public static readonly string volumeInfo = "Volume Info";

			public static readonly string interpolatedValue = "Interpolated Value";

			public static readonly string defaultValue = "Default Value";

			public static readonly string global = "Global";

			public static readonly string local = "Local";
		}

		internal static class WidgetFactory
		{
			public static DebugUI.EnumField CreateComponentSelector(SettingsPanel panel, Action<DebugUI.Field<int>, int> refresh)
			{
				if (WrappersManagerImpl.IsPatched(572))
				{
					return WrappersManagerImpl.GetPatch(572).__Gen_Wrap_232(panel, refresh);
				}
				SettingsPanel panel2 = panel;
				int num = 0;
				List<GUIContent> list = new List<GUIContent> { Styles.none };
				List<int> list2 = new List<int> { num++ };
				foreach (var item in panel2.data.volumeDebugSettings.volumeComponentsPathAndType)
				{
					GUIContent gUIContent = new GUIContent();
					(gUIContent.text, _) = item;
					list.Add(gUIContent);
					list2.Add(num++);
				}
				return new DebugUI.EnumField
				{
					displayName = Strings.component,
					getter = () => panel2.data.volumeDebugSettings.selectedComponent,
					setter = (int value) =>
					{
						panel2.data.volumeDebugSettings.selectedComponent = value;
					},
					enumNames = list.ToArray(),
					enumValues = list2.ToArray(),
					getIndex = () => panel2.data.volumeComponentEnumIndex,
					setIndex = (int value) =>
					{
						panel2.data.volumeComponentEnumIndex = value;
					},
					onValueChanged = refresh
				};
			}

			public static DebugUI.ObjectPopupField CreateCameraSelector(SettingsPanel panel, Action<DebugUI.Field<Object>, Object> refresh)
			{
				if (WrappersManagerImpl.IsPatched(579))
				{
					return WrappersManagerImpl.GetPatch(579).__Gen_Wrap_236(panel, refresh);
				}
				SettingsPanel panel2 = panel;
				return new DebugUI.ObjectPopupField
				{
					displayName = Strings.camera,
					getter = () => panel2.data.volumeDebugSettings.selectedCamera,
					setter = (Object value) =>
					{
						Camera[] array = panel2.data.volumeDebugSettings.cameras.ToArray();
						panel2.data.volumeDebugSettings.selectedCameraIndex = Array.IndexOf(array, value as Camera);
					},
					getObjects = () => panel2.data.volumeDebugSettings.cameras,
					onValueChanged = refresh
				};
			}

			private static DebugUI.Widget CreateVolumeParameterWidget(string name, VolumeParameter param, Func<bool> isHiddenCallback = null)
			{
				if (WrappersManagerImpl.IsPatched(585))
				{
					return WrappersManagerImpl.GetPatch(585).__Gen_Wrap_241(name, param, isHiddenCallback);
				}
				VolumeParameter param2 = param;
				if (param2 == null)
				{
					return new DebugUI.Value
					{
						displayName = name,
						getter = () => "-"
					};
				}
				Type parameterType = param2.GetType();
				if (parameterType == typeof(ColorParameter))
				{
					ColorParameter p = (ColorParameter)param2;
					return new DebugUI.ColorField
					{
						displayName = name,
						hdr = p.hdr,
						showAlpha = p.showAlpha,
						getter = () => p.value,
						setter = (Color value) =>
						{
							p.value = value;
						},
						isHiddenCallback = isHiddenCallback
					};
				}
				if (parameterType == typeof(BoolParameter))
				{
					BoolParameter p2 = (BoolParameter)param2;
					return new DebugUI.BoolField
					{
						displayName = name,
						getter = () => p2.value,
						setter = (bool value) =>
						{
							p2.value = value;
						},
						isHiddenCallback = isHiddenCallback
					};
				}
				Type[] genericTypeArguments = parameterType.GetTypeInfo().BaseType.GenericTypeArguments;
				if (genericTypeArguments.Length != 0 && genericTypeArguments[0].IsArray)
				{
					return new DebugUI.ObjectListField
					{
						displayName = name,
						getter = () => (Object[])parameterType.GetProperty("value").GetValue(param2, null),
						type = parameterType
					};
				}
				PropertyInfo property = param2.GetType().GetProperty("value");
				MethodInfo method = property.PropertyType.GetMethod("ToString", Type.EmptyTypes);
				if (method == null || method.DeclaringType == typeof(object) || method.DeclaringType == typeof(Object))
				{
					PropertyInfo nameProp = property.PropertyType.GetProperty("name");
					if (nameProp == null)
					{
						return new DebugUI.Value
						{
							displayName = name,
							getter = () => Strings.debugViewNotSupported
						};
					}
					return new DebugUI.Value
					{
						displayName = name,
						getter = () =>
						{
							object value = property.GetValue(param2);
							return (value == null || value.Equals(null)) ? Strings.none : (nameProp.GetValue(value) ?? Strings.none);
						},
						isHiddenCallback = isHiddenCallback
					};
				}
				return new DebugUI.Value
				{
					displayName = name,
					getter = () =>
					{
						object value = property.GetValue(param2);
						return (value != null) ? value.ToString() : Strings.none;
					},
					isHiddenCallback = isHiddenCallback
				};
			}

			public static DebugUI.Table CreateVolumeTable(DebugDisplaySettingsVolume data)
			{
				if (WrappersManagerImpl.IsPatched(609))
				{
					return WrappersManagerImpl.GetPatch(609).__Gen_Wrap_249(data);
				}
				DebugDisplaySettingsVolume data2 = data;
				DebugUI.Table table = new DebugUI.Table
				{
					displayName = Strings.parameter,
					isReadOnly = true
				};
				Type selectedType = data2.volumeDebugSettings.selectedComponentType;
				if (selectedType == null)
				{
					return table;
				}
				VolumeStack volumeStack = data2.volumeDebugSettings.selectedCameraVolumeStack ?? VolumeManager.instance.stack;
				VolumeComponent stackComponent = volumeStack.GetComponent(selectedType);
				if (stackComponent == null)
				{
					return table;
				}
				Volume[] volumes = data2.volumeDebugSettings.GetVolumes();
				VolumeComponent inst = (VolumeComponent)ScriptableObject.CreateInstance(selectedType);
				DebugUI.Table.Row row = new DebugUI.Table.Row
				{
					displayName = Strings.volumeInfo,
					opened = true,
					children = { (DebugUI.Widget)new DebugUI.Value
					{
						displayName = Strings.interpolatedValue,
						getter = () => string.Empty
					} }
				};
				DebugUI.Table.Row row2 = new DebugUI.Table.Row
				{
					displayName = "GameObject",
					children = { (DebugUI.Widget)new DebugUI.Value
					{
						getter = () => string.Empty
					} }
				};
				Volume[] array = volumes;
				foreach (Volume volume in array)
				{
					VolumeProfile volumeProfile = (volume.HasInstantiatedProfile() ? volume.profile : volume.sharedProfile);
					row.children.Add(new DebugUI.Value
					{
						displayName = volumeProfile.name,
						getter = () =>
						{
							string text = (volume.isGlobal ? Strings.global : Strings.local);
							float volumeWeight = data2.volumeDebugSettings.GetVolumeWeight(volume);
							return text + " (" + volumeWeight * 100f + "%)";
						}
					});
					row2.children.Add(new DebugUI.ObjectField
					{
						displayName = volumeProfile.name,
						getter = () => volume
					});
				}
				row.children.Add(new DebugUI.Value
				{
					displayName = Strings.defaultValue,
					getter = () => string.Empty
				});
				table.children.Add(row);
				row2.children.Add(new DebugUI.Value
				{
					getter = () => string.Empty
				});
				table.children.Add(row2);
				List<DebugUI.Table.Row> rows = new List<DebugUI.Table.Row>();
				AddParameterRows(selectedType);
				foreach (DebugUI.Table.Row item in rows.OrderBy((DebugUI.Table.Row t) => t.displayName))
				{
					table.children.Add(item);
				}
				data2.volumeDebugSettings.RefreshVolumes(volumes);
				for (int num2 = 0; num2 < volumes.Length; num2++)
				{
					table.SetColumnVisibility(num2 + 1, data2.volumeDebugSettings.VolumeHasInfluence(volumes[num2]));
				}
				float timer = 0f;
				float refreshRate = 0.2f;
				table.isHiddenCallback = () =>
				{
					timer += Time.deltaTime;
					if (timer >= refreshRate)
					{
						if (data2.volumeDebugSettings.selectedCamera != null)
						{
							Volume[] volumes2 = data2.volumeDebugSettings.GetVolumes();
							if (!data2.volumeDebugSettings.RefreshVolumes(volumes2))
							{
								for (int i = 0; i < volumes2.Length; i++)
								{
									bool visible = data2.volumeDebugSettings.VolumeHasInfluence(volumes2[i]);
									table.SetColumnVisibility(i + 1, visible);
								}
							}
							if (!Enumerable.SequenceEqual(volumes, volumes2))
							{
								volumes = volumes2;
								DebugManager.instance.ReDrawOnScreenDebug();
							}
						}
						timer = 0f;
					}
					return false;
				};
				return table;
				int AddParameterRows(Type type, string baseName = null, int skip = 0)
				{
					foreach (FieldInfo item2 in from t in type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
						orderby t.MetadataToken
						select t)
					{
						if (item2.GetCustomAttributes(typeof(ObsoleteAttribute), inherit: false).Length != 0)
						{
							skip++;
						}
						else
						{
							Type fieldType = item2.FieldType;
							if (fieldType.IsSubclassOf(typeof(VolumeParameter)))
							{
								AddRow(item2, baseName ?? string.Empty, skip);
							}
							else if (!fieldType.IsArray && fieldType.IsClass)
							{
								skip += AddParameterRows(fieldType, baseName ?? (item2.Name + " "), skip);
							}
						}
					}
					return skip;
				}
				void AddRow(FieldInfo f, string prefix, int skip)
				{
					string displayName = prefix + f.Name;
					DisplayInfoAttribute[] array2 = (DisplayInfoAttribute[])f.GetCustomAttributes(typeof(DisplayInfoAttribute), inherit: true);
					if (array2.Length != 0)
					{
						displayName = prefix + array2[0].name;
					}
					int currentParam = rows.Count + skip;
					row = new DebugUI.Table.Row
					{
						displayName = displayName,
						children = { CreateVolumeParameterWidget(Strings.interpolatedValue, stackComponent.parameterList[currentParam]) }
					};
					Volume[] array3 = volumes;
					foreach (Volume volume2 in array3)
					{
						VolumeParameter param = null;
						VolumeProfile volumeProfile2 = (volume2.HasInstantiatedProfile() ? volume2.profile : volume2.sharedProfile);
						if (volumeProfile2.TryGet<VolumeComponent>(selectedType, out var component))
						{
							param = component.parameterList[currentParam];
						}
						row.children.Add(CreateVolumeParameterWidget(volume2.name + " (" + volumeProfile2.name + ")", param, () => !component.parameterList[currentParam].overrideState));
					}
					row.children.Add(CreateVolumeParameterWidget(Strings.defaultValue, inst.parameterList[currentParam]));
					rows.Add(row);
				}
			}
		}

		[DisplayInfo(name = "Volume", order = int.MaxValue)]
		internal class SettingsPanel : DebugDisplaySettingsPanel<DebugDisplaySettingsVolume>
		{
			private DebugUI.Table m_VolumeTable;

			public SettingsPanel(DebugDisplaySettingsVolume data)
				: base(data)
			{
				AddWidget(WidgetFactory.CreateComponentSelector(this, (DebugUI.Field<int> _, int __) =>
				{
					Refresh();
				}));
				AddWidget(WidgetFactory.CreateCameraSelector(this, (DebugUI.Field<Object> _, Object __) =>
				{
					Refresh();
				}));
			}

			private void Refresh()
			{
				if (WrappersManagerImpl.IsPatched(631))
				{
					WrappersManagerImpl.GetPatch(631).__Gen_Wrap_12(this);
					return;
				}
				DebugUI.Panel panel = DebugManager.instance.GetPanel(PanelName);
				if (panel != null)
				{
					bool flag = false;
					if (m_VolumeTable != null)
					{
						flag = true;
						panel.children.Remove(m_VolumeTable);
					}
					if (m_Data.volumeDebugSettings.selectedComponent > 0 && m_Data.volumeDebugSettings.selectedCamera != null)
					{
						flag = true;
						m_VolumeTable = WidgetFactory.CreateVolumeTable(m_Data);
						AddWidget(m_VolumeTable);
						panel.children.Add(m_VolumeTable);
					}
					if (flag)
					{
						DebugManager.instance.ReDrawOnScreenDebug();
					}
				}
			}
		}

		internal int volumeComponentEnumIndex;

		public IVolumeDebugSettings2 volumeDebugSettings { get; }

		public bool AreAnySettingsActive
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(567))
				{
					return WrappersManagerImpl.GetPatch(567).__Gen_Wrap_17(this);
				}
				return false;
			}
		}

		public bool IsPostProcessingAllowed
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(568))
				{
					return WrappersManagerImpl.GetPatch(568).__Gen_Wrap_17(this);
				}
				return true;
			}
		}

		public bool IsLightingActive
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(569))
				{
					return WrappersManagerImpl.GetPatch(569).__Gen_Wrap_17(this);
				}
				return true;
			}
		}

		public DebugDisplaySettingsVolume(IVolumeDebugSettings2 volumeDebugSettings)
		{
			this.volumeDebugSettings = volumeDebugSettings;
		}

		public bool TryGetScreenClearColor(ref Color color)
		{
			if (WrappersManagerImpl.IsPatched(570))
			{
				return WrappersManagerImpl.GetPatch(570).__Gen_Wrap_230(this, ref color);
			}
			return false;
		}

		public IDebugDisplaySettingsPanelDisposable CreatePanel()
		{
			if (WrappersManagerImpl.IsPatched(571))
			{
				return WrappersManagerImpl.GetPatch(571).__Gen_Wrap_231(this);
			}
			return new SettingsPanel(this);
		}
	}
}
