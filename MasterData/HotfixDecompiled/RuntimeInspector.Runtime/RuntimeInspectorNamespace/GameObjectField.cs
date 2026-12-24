namespace RuntimeInspectorNamespace
{
	public class GameObjectField : ExpandableInspectorField
	{
		private string currentTag;

		private Getter isActiveGetter;

		private Getter nameGetter;

		private Getter tagGetter;

		private Setter isActiveSetter;

		private Setter nameSetter;

		private Setter tagSetter;

		private PropertyInfo layerProp;

		private readonly List<UnityEngine.Component> components = new List<UnityEngine.Component>(8);

		private readonly List<bool> componentsExpandedStates = new List<bool>();

		private Type[] addComponentTypes;

		internal static ExposedMethod addComponentMethod = new ExposedMethod(typeof(GameObjectField).GetMethod("AddComponentButtonClicked", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic), new RuntimeInspectorButtonAttribute("Add Component", isInitializer: false, ButtonVisibility.InitializedObjects), isExtensionMethod: false);

		internal static ExposedMethod removeComponentMethod = new ExposedMethod(typeof(GameObjectField).GetMethod("RemoveComponentButtonClicked", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic), new RuntimeInspectorButtonAttribute("Remove Component", isInitializer: false, ButtonVisibility.InitializedObjects), isExtensionMethod: true);

		protected override int Length => components.Count + 4;

		public override void Initialize()
		{
			base.Initialize();
			isActiveGetter = () => ((GameObject)Value).activeSelf;
			isActiveSetter = (object value) =>
			{
				((GameObject)Value).SetActive((bool)value);
			};
			nameGetter = () => ((GameObject)Value).name;
			nameSetter = (object value) =>
			{
				((GameObject)Value).name = (string)value;
				NameRaw = Value.GetNameWithType();
				RuntimeHierarchy connectedHierarchy = Inspector.ConnectedHierarchy;
				if ((bool)connectedHierarchy)
				{
					connectedHierarchy.RefreshNameOf(((GameObject)Value).transform);
				}
			};
			tagGetter = () =>
			{
				GameObject gameObject = (GameObject)Value;
				if (!gameObject.CompareTag(currentTag))
				{
					currentTag = gameObject.tag;
				}
				return currentTag;
			};
			tagSetter = (object value) =>
			{
				((GameObject)Value).tag = (string)value;
			};
			layerProp = typeof(GameObject).GetProperty("layer");
		}

		public override bool SupportsType(Type type)
		{
			return type == typeof(GameObject);
		}

		protected override void OnBound(MemberInfo variable)
		{
			base.OnBound(variable);
			currentTag = ((GameObject)Value).tag;
		}

		protected override void OnUnbound()
		{
			base.OnUnbound();
			components.Clear();
			componentsExpandedStates.Clear();
		}

		protected override void ClearElements()
		{
			componentsExpandedStates.Clear();
			for (int i = 0; i < elements.Count; i++)
			{
				if (elements[i] is ExpandableInspectorField && (bool)(elements[i].Value as UnityEngine.Object))
				{
					componentsExpandedStates.Add(((ExpandableInspectorField)elements[i]).IsExpanded);
				}
			}
			base.ClearElements();
		}

		protected override void GenerateElements()
		{
			if (components.Count == 0)
			{
				return;
			}
			CreateDrawer(typeof(bool), "Is Active", isActiveGetter, isActiveSetter);
			StringField stringField = CreateDrawer(typeof(string), "Name", nameGetter, nameSetter) as StringField;
			StringField stringField2 = CreateDrawer(typeof(string), "Tag", tagGetter, tagSetter) as StringField;
			CreateDrawerForVariable(layerProp, "Layer");
			int i = 0;
			int num = 0;
			for (; i < components.Count; i++)
			{
				InspectorField inspectorField = CreateDrawerForComponent(components[i]);
				if ((bool)(inspectorField as ExpandableInspectorField) && num < componentsExpandedStates.Count && componentsExpandedStates[num++])
				{
					((ExpandableInspectorField)inspectorField).IsExpanded = true;
				}
			}
			if ((bool)stringField)
			{
				stringField.SetterMode = StringField.Mode.OnSubmit;
			}
			if ((bool)stringField2)
			{
				stringField2.SetterMode = StringField.Mode.OnSubmit;
			}
			if (Inspector.ShowAddComponentButton)
			{
				CreateExposedMethodButton(addComponentMethod, () => this, (object value) =>
				{
				});
			}
			componentsExpandedStates.Clear();
		}

		public override void Refresh()
		{
			components.Clear();
			GameObject gameObject = Value as GameObject;
			if ((bool)gameObject)
			{
				gameObject.GetComponents(components);
				for (int num = components.Count - 1; num >= 0; num--)
				{
					if (!components[num])
					{
						components.RemoveAt(num);
					}
				}
				if (Inspector.ComponentFilter != null)
				{
					Inspector.ComponentFilter(gameObject, components);
				}
			}
			base.Refresh();
		}

		[Preserve]
		private void AddComponentButtonClicked()
		{
			GameObject target = (GameObject)Value;
			if (!target)
			{
				return;
			}
			if (addComponentTypes == null)
			{
				List<Type> list = new List<Type>(128);
				Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
				foreach (Assembly assembly in assemblies)
				{
					if (assembly.IsDynamic)
					{
						continue;
					}
					try
					{
						Type[] exportedTypes = assembly.GetExportedTypes();
						foreach (Type type in exportedTypes)
						{
							if (typeof(UnityEngine.Component).IsAssignableFrom(type) && !type.IsGenericType && !type.IsAbstract)
							{
								list.Add(type);
							}
						}
					}
					catch (NotSupportedException)
					{
					}
					catch (FileNotFoundException)
					{
					}
					catch (Exception ex3)
					{
						UnityEngine.Debug.LogError("Couldn't search assembly for Component types: " + assembly.GetName().Name + "\n" + ex3.ToString());
					}
				}
				addComponentTypes = list.ToArray();
			}
			ObjectReferencePicker.Instance.Skin = Inspector.Skin;
			ObjectReferencePicker instance = ObjectReferencePicker.Instance;
			ObjectReferencePicker.ReferenceCallback onSelectionConfirmed = (object obj) =>
			{
				if (obj != null && (bool)target && (bool)Inspector && Inspector.InspectedObject as GameObject == target)
				{
					target.AddComponent((Type)obj);
					Inspector.Refresh();
				}
			};
			ObjectReferencePicker.NameGetter referenceNameGetter = (object obj) => ((Type)obj).FullName;
			ObjectReferencePicker.NameGetter referenceDisplayNameGetter = (object obj) => ((Type)obj).FullName;
			object[] references = addComponentTypes;
			instance.Show(null, onSelectionConfirmed, referenceNameGetter, referenceDisplayNameGetter, references, null, includeNullReference: false, "Add Component", Inspector.Canvas);
		}

		[Preserve]
		private static void RemoveComponentButtonClicked(ExpandableInspectorField componentDrawer)
		{
			if ((bool)componentDrawer && (bool)componentDrawer.Inspector)
			{
				UnityEngine.Component component = componentDrawer.Value as UnityEngine.Component;
				if ((bool)component && !(component is Transform))
				{
					componentDrawer.StartCoroutine(RemoveComponentCoroutine(component, componentDrawer.Inspector));
				}
			}
		}

		private static IEnumerator RemoveComponentCoroutine(UnityEngine.Component component, RuntimeInspector inspector)
		{
			UnityEngine.Object.Destroy(component);
			yield return null;
			inspector.Refresh();
			inspector.EnsureScrollViewIsWithinBounds();
		}
	}
}
