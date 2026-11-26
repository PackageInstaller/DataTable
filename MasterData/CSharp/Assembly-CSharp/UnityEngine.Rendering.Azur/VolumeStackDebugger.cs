using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using UnityEngine.UIElements;

namespace UnityEngine.Rendering.Azur;

public class VolumeStackDebugger : MonoBehaviour
{
	private struct ParamBinding
	{
		public Label valueLabel;

		public Label overrideLabel;

		public int paramListIndex;

		public int subParamIndex;

		public int indent;
	}

	[Header("Startup")]
	[SerializeField]
	private bool _showOnStart = true;

	[SerializeField]
	private float _refreshInterval = 0.5f;

	[Header("UI Toolkit")]
	[SerializeField]
	private PanelSettings _panelSettings;

	private UIDocument _document;

	private VisualElement _root;

	private VisualElement _mainContainer;

	private DropdownField _componentDropdown;

	private ScrollView _paramScrollView;

	private Label _componentInfoLabel;

	private Button _refreshButton;

	private Button _closeButton;

	private Type _selectedComponentType;

	private float _lastRefreshTime;

	private bool _isVisible;

	private Type[] _cachedComponentTypes;

	private readonly List<ParamBinding> _paramBindings = new List<ParamBinding>();

	private const string ObjectName = "[VolumeStackDebugger]";

	private Dictionary<VolumeParameter, string> _paramNameMap;

	public static GameObject Create()
	{
		GameObject gameObject = GameObject.Find("[VolumeStackDebugger]");
		if (gameObject != null)
		{
			if (gameObject.GetComponent<VolumeStackDebugger>() == null)
			{
				gameObject.AddComponent<VolumeStackDebugger>();
			}
			return gameObject;
		}
		gameObject = new GameObject("[VolumeStackDebugger]");
		Object.DontDestroyOnLoad(gameObject);
		gameObject.AddComponent<VolumeStackDebugger>();
		return gameObject;
	}

	private void Start()
	{
		if (_showOnStart)
		{
			Show();
		}
	}

	private void Update()
	{
		if (_isVisible && _paramScrollView != null && !(Time.time - _lastRefreshTime < _refreshInterval))
		{
			_lastRefreshTime = Time.time;
			RefreshValues();
		}
	}

	private void OnDestroy()
	{
		_paramBindings.Clear();
	}

	public void Show()
	{
		if (_document != null && _root != null)
		{
			_isVisible = true;
			_root.style.display = DisplayStyle.Flex;
			return;
		}
		SetupUIDocument();
		BuildUI();
		PopulateDropdown();
		_isVisible = true;
		if (_root != null)
		{
			_root.style.display = DisplayStyle.Flex;
		}
	}

	public void Hide()
	{
		if (_root != null)
		{
			_root.style.display = DisplayStyle.None;
		}
		_isVisible = false;
	}

	public void Toggle()
	{
		if (_isVisible)
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	private void SetupUIDocument()
	{
		_document = GetComponent<UIDocument>();
		if (_document == null)
		{
			_document = gameObject.AddComponent<UIDocument>();
		}
		if (_panelSettings != null)
		{
			_document.panelSettings = _panelSettings;
		}
		else if (_document.panelSettings == null)
		{
			PanelSettings panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
			panelSettings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
			panelSettings.referenceResolution = new Vector2Int(1920, 1080);
			panelSettings.referenceSpritePixelsPerUnit = 100f;
			panelSettings.sortingOrder = 1000f;
			panelSettings.clearDepthStencil = true;
			panelSettings.targetDisplay = 0;
			_document.panelSettings = panelSettings;
		}
	}

	private void BuildUI()
	{
		_root = _document.rootVisualElement;
		_root.Clear();
		_root.style.flexGrow = 1f;
		_root.style.width = Length.Percent(100f);
		_root.style.height = Length.Percent(100f);
		_root.style.position = Position.Relative;
		_root.style.justifyContent = Justify.FlexStart;
		_root.style.alignItems = Align.FlexStart;
		_mainContainer = new VisualElement();
		_mainContainer.name = "VolumeStackDebugger";
		_mainContainer.style.position = Position.Absolute;
		_mainContainer.style.left = 20f;
		_mainContainer.style.top = 20f;
		_mainContainer.style.width = 760f;
		_mainContainer.style.minHeight = 300f;
		_mainContainer.style.maxHeight = Length.Percent(88f);
		_mainContainer.style.backgroundColor = new Color(0.1f, 0.1f, 0.1f, 0.66f);
		_mainContainer.style.borderLeftWidth = 1f;
		_mainContainer.style.borderRightWidth = 1f;
		_mainContainer.style.borderTopWidth = 1f;
		_mainContainer.style.borderBottomWidth = 1f;
		_mainContainer.style.borderLeftColor = new Color(0.35f, 0.35f, 0.35f, 1f);
		_mainContainer.style.borderRightColor = new Color(0.35f, 0.35f, 0.35f, 1f);
		_mainContainer.style.borderTopColor = new Color(0.35f, 0.35f, 0.35f, 1f);
		_mainContainer.style.borderBottomColor = new Color(0.35f, 0.35f, 0.35f, 1f);
		_mainContainer.style.borderTopLeftRadius = 6f;
		_mainContainer.style.borderTopRightRadius = 6f;
		_mainContainer.style.borderBottomLeftRadius = 6f;
		_mainContainer.style.borderBottomRightRadius = 6f;
		_mainContainer.style.paddingLeft = 10f;
		_mainContainer.style.paddingRight = 10f;
		_mainContainer.style.paddingTop = 10f;
		_mainContainer.style.paddingBottom = 10f;
		_mainContainer.style.flexDirection = FlexDirection.Column;
		_mainContainer.style.overflow = Overflow.Hidden;
		BuildTitleBar();
		BuildToolbar();
		BuildInfoArea();
		BuildParameterArea();
		_root.Add(_mainContainer);
	}

	private void BuildTitleBar()
	{
		VisualElement visualElement = new VisualElement();
		visualElement.style.flexDirection = FlexDirection.Row;
		visualElement.style.alignItems = Align.Center;
		visualElement.style.justifyContent = Justify.SpaceBetween;
		visualElement.style.marginBottom = 8f;
		Label label = new Label("Volume Stack Debugger");
		label.style.fontSize = 18f;
		label.style.unityFontStyleAndWeight = FontStyle.Bold;
		label.style.color = Color.white;
		label.style.flexGrow = 1f;
		_closeButton = new Button(Hide)
		{
			text = "X"
		};
		_closeButton.style.width = 28f;
		_closeButton.style.height = 28f;
		_closeButton.style.fontSize = 14f;
		_closeButton.style.backgroundColor = new Color(0.7f, 0.2f, 0.2f, 1f);
		_closeButton.style.color = Color.white;
		_closeButton.style.borderLeftWidth = 0f;
		_closeButton.style.borderRightWidth = 0f;
		_closeButton.style.borderTopWidth = 0f;
		_closeButton.style.borderBottomWidth = 0f;
		_closeButton.style.borderTopLeftRadius = 4f;
		_closeButton.style.borderTopRightRadius = 4f;
		_closeButton.style.borderBottomLeftRadius = 4f;
		_closeButton.style.borderBottomRightRadius = 4f;
		visualElement.Add(label);
		visualElement.Add(_closeButton);
		_mainContainer.Add(visualElement);
	}

	private void BuildToolbar()
	{
		VisualElement visualElement = new VisualElement();
		visualElement.style.flexDirection = FlexDirection.Row;
		visualElement.style.alignItems = Align.Center;
		visualElement.style.marginBottom = 8f;
		visualElement.style.overflow = Overflow.Hidden;
		Label label = new Label("Component:");
		label.style.color = new Color(0.85f, 0.85f, 0.85f);
		label.style.minWidth = 90f;
		label.style.fontSize = 14f;
		label.style.unityTextAlign = TextAnchor.MiddleLeft;
		_componentDropdown = new DropdownField();
		_componentDropdown.style.flexGrow = 1f;
		_componentDropdown.style.flexShrink = 1f;
		_componentDropdown.style.marginLeft = 4f;
		_componentDropdown.style.minHeight = 24f;
		_componentDropdown.style.unityFontStyleAndWeight = FontStyle.Normal;
		_componentDropdown.style.fontSize = 14f;
		_componentDropdown.style.overflow = Overflow.Hidden;
		_componentDropdown.RegisterValueChangedCallback(OnComponentSelected);
		_componentDropdown.schedule.Execute(() =>
		{
			Label label2 = _componentDropdown.Q<Label>();
			if (label2 != null)
			{
				label2.style.fontSize = 14f;
				label2.style.color = Color.white;
				label2.style.unityTextAlign = TextAnchor.MiddleLeft;
				label2.style.overflow = Overflow.Hidden;
				label2.style.textOverflow = TextOverflow.Ellipsis;
			}
			VisualElement visualElement2 = _componentDropdown.Q(null, "unity-base-field__input");
			if (visualElement2 != null)
			{
				visualElement2.style.minHeight = 24f;
				visualElement2.style.paddingTop = 2f;
				visualElement2.style.paddingBottom = 2f;
				visualElement2.style.paddingLeft = 6f;
				visualElement2.style.paddingRight = 6f;
				visualElement2.style.overflow = Overflow.Hidden;
			}
		});
		_refreshButton = new Button(() =>
		{
			PopulateDropdown();
			RebuildParameterList();
		})
		{
			text = "R"
		};
		_refreshButton.tooltip = "Refresh component list";
		_refreshButton.style.width = 32f;
		_refreshButton.style.height = 26f;
		_refreshButton.style.marginLeft = 4f;
		_refreshButton.style.fontSize = 13f;
		_refreshButton.style.backgroundColor = new Color(0.3f, 0.5f, 0.7f, 1f);
		_refreshButton.style.color = Color.white;
		_refreshButton.style.borderLeftWidth = 0f;
		_refreshButton.style.borderRightWidth = 0f;
		_refreshButton.style.borderTopWidth = 0f;
		_refreshButton.style.borderBottomWidth = 0f;
		_refreshButton.style.borderTopLeftRadius = 3f;
		_refreshButton.style.borderTopRightRadius = 3f;
		_refreshButton.style.borderBottomLeftRadius = 3f;
		_refreshButton.style.borderBottomRightRadius = 3f;
		visualElement.Add(label);
		visualElement.Add(_componentDropdown);
		visualElement.Add(_refreshButton);
		_mainContainer.Add(visualElement);
	}

	private void BuildInfoArea()
	{
		_componentInfoLabel = new Label();
		_componentInfoLabel.style.color = new Color(0.7f, 0.8f, 0.95f);
		_componentInfoLabel.style.fontSize = 12f;
		_componentInfoLabel.style.marginBottom = 6f;
		_componentInfoLabel.style.whiteSpace = WhiteSpace.Normal;
		_componentInfoLabel.style.unityTextAlign = TextAnchor.MiddleLeft;
		_componentInfoLabel.text = "No component selected.";
		_mainContainer.Add(_componentInfoLabel);
	}

	private void BuildParameterArea()
	{
		Label label = new Label("Parameters");
		label.style.fontSize = 13f;
		label.style.unityFontStyleAndWeight = FontStyle.Bold;
		label.style.color = Color.white;
		label.style.marginTop = 2f;
		label.style.marginBottom = 4f;
		_paramScrollView = new ScrollView(ScrollViewMode.Vertical);
		_paramScrollView.style.height = 500f;
		_paramScrollView.style.maxHeight = Length.Percent(100f);
		_paramScrollView.style.backgroundColor = new Color(0.12f, 0.12f, 0.12f, 0.42f);
		_paramScrollView.style.borderLeftWidth = 1f;
		_paramScrollView.style.borderRightWidth = 1f;
		_paramScrollView.style.borderTopWidth = 1f;
		_paramScrollView.style.borderBottomWidth = 1f;
		_paramScrollView.style.borderLeftColor = new Color(0.25f, 0.25f, 0.25f, 1f);
		_paramScrollView.style.borderRightColor = new Color(0.25f, 0.25f, 0.25f, 1f);
		_paramScrollView.style.borderTopColor = new Color(0.25f, 0.25f, 0.25f, 1f);
		_paramScrollView.style.borderBottomColor = new Color(0.25f, 0.25f, 0.25f, 1f);
		_paramScrollView.style.borderTopLeftRadius = 4f;
		_paramScrollView.style.borderTopRightRadius = 4f;
		_paramScrollView.style.borderBottomLeftRadius = 4f;
		_paramScrollView.style.borderBottomRightRadius = 4f;
		_paramScrollView.style.paddingTop = 4f;
		_paramScrollView.style.paddingBottom = 4f;
		_mainContainer.Add(label);
		_mainContainer.Add(_paramScrollView);
	}

	private static void EnsureDefaultStack()
	{
		VolumeManager.instance.ResetMainStack();
	}

	private static Dictionary<VolumeParameter, string> BuildParameterNameMap(VolumeComponent component)
	{
		Dictionary<VolumeParameter, string> dictionary = new Dictionary<VolumeParameter, string>();
		CollectParameterNames(component, component.GetType(), "", dictionary);
		return dictionary;
	}

	private static void CollectParameterNames(object obj, Type declaredType, string prefix, Dictionary<VolumeParameter, string> map)
	{
		if (obj == null)
		{
			return;
		}
		foreach (FieldInfo item in from t in declaredType.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
			orderby t.MetadataToken
			select t)
		{
			if (typeof(VolumeParameter).IsAssignableFrom(item.FieldType))
			{
				if (item.GetValue(obj) is VolumeParameter key && !map.ContainsKey(key))
				{
					map.set_Item(key, string.IsNullOrEmpty(prefix) ? item.Name : (prefix + "." + item.Name));
				}
			}
			else if (!item.FieldType.IsArray && item.FieldType.IsClass && item.FieldType != typeof(string))
			{
				object value = item.GetValue(obj);
				if (value != null)
				{
					string prefix2 = (string.IsNullOrEmpty(prefix) ? item.Name : (prefix + "." + item.Name));
					CollectParameterNames(value, item.FieldType, prefix2, map);
				}
			}
		}
	}

	private static Dictionary<VolumeParameter, string> BuildObjectSubParamNames(object objParamValue)
	{
		Dictionary<VolumeParameter, string> dictionary = new Dictionary<VolumeParameter, string>();
		if (objParamValue == null)
		{
			return dictionary;
		}
		foreach (FieldInfo item in from f in objParamValue.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public)
			where typeof(VolumeParameter).IsAssignableFrom(f.FieldType)
			orderby f.MetadataToken
			select f)
		{
			if (item.GetValue(objParamValue) is VolumeParameter key)
			{
				dictionary.set_Item(key, item.Name);
			}
		}
		return dictionary;
	}

	private void PopulateDropdown()
	{
		if (_componentDropdown == null)
		{
			return;
		}
		VolumeManager instance = VolumeManager.instance;
		if (instance == null || instance.stack == null)
		{
			_componentDropdown.choices = new List<string> { "(VolumeManager not ready)" };
			_componentDropdown.index = 0;
			_selectedComponentType = null;
			_componentInfoLabel.text = "VolumeManager not ready.";
			_paramScrollView?.Clear();
			_paramBindings.Clear();
			return;
		}
		Type[] baseComponentTypeArray = instance.baseComponentTypeArray;
		if (baseComponentTypeArray == null || baseComponentTypeArray.Length == 0)
		{
			_componentDropdown.choices = new List<string> { "(No component types found)" };
			_componentDropdown.index = 0;
			_selectedComponentType = null;
			_componentInfoLabel.text = "No component types found.";
			_paramScrollView?.Clear();
			_paramBindings.Clear();
			return;
		}
		_cachedComponentTypes = baseComponentTypeArray;
		List<(string, Type)> list = new List<(string, Type)>();
		Type[] array = baseComponentTypeArray;
		foreach (Type type in array)
		{
			if (!(type == null))
			{
				string componentMenuPath = GetComponentMenuPath(type);
				string item = (string.IsNullOrEmpty(componentMenuPath) ? type.Name : (componentMenuPath + " (" + type.Name + ")"));
				list.Add((item, type));
			}
		}
		list = list.OrderBy(((string display, Type type) x) => x.display, StringComparer.Ordinal).ToList();
		List<string> list2 = list.Select(((string display, Type type) x) => x.display).ToList();
		_componentDropdown.choices = list2;
		int num = -1;
		if (_selectedComponentType != null)
		{
			num = list.FindIndex(((string display, Type type) x) => x.type == _selectedComponentType);
		}
		if (num < 0 && list2.Count > 0)
		{
			num = 0;
		}
		_componentDropdown.index = num;
		if (num >= 0 && num < list.Count)
		{
			_selectedComponentType = list.get_Item(num).Item2;
			RebuildParameterList();
			return;
		}
		_selectedComponentType = null;
		_componentInfoLabel.text = "No component selected.";
		_paramScrollView?.Clear();
		_paramBindings.Clear();
	}

	private void OnComponentSelected(ChangeEvent<string> evt)
	{
		if (!string.IsNullOrEmpty(evt.newValue))
		{
			UpdateSelectedComponent(evt.newValue);
		}
	}

	private void UpdateSelectedComponent(string choice)
	{
		EnsureDefaultStack();
		if (VolumeManager.instance?.stack == null)
		{
			return;
		}
		Type type = null;
		if (_cachedComponentTypes != null)
		{
			Type[] cachedComponentTypes = _cachedComponentTypes;
			foreach (Type type2 in cachedComponentTypes)
			{
				if (!(type2 == null))
				{
					string componentMenuPath = GetComponentMenuPath(type2);
					if ((string.IsNullOrEmpty(componentMenuPath) ? type2.Name : (componentMenuPath + " (" + type2.Name + ")")) == choice)
					{
						type = type2;
						break;
					}
				}
			}
		}
		if (type == null)
		{
			_selectedComponentType = null;
			_componentInfoLabel.text = "Component type '" + choice + "' not found.";
			_paramScrollView.Clear();
			_paramBindings.Clear();
		}
		else
		{
			_selectedComponentType = type;
			RebuildParameterList();
		}
	}

	private void RebuildParameterList()
	{
		_paramScrollView.Clear();
		_paramBindings.Clear();
		EnsureDefaultStack();
		VolumeStack volumeStack = VolumeManager.instance?.stack;
		if (volumeStack == null || _selectedComponentType == null)
		{
			_componentInfoLabel.text = "Stack or selected component type is unavailable.";
			return;
		}
		VolumeComponent component = volumeStack.GetComponent(_selectedComponentType);
		if (component == null)
		{
			_componentInfoLabel.text = "Component is null in stack.";
			return;
		}
		string arg = (component.active ? "Active" : "Inactive");
		_componentInfoLabel.text = $"Type: {_selectedComponentType.Name}  |  {arg}  |  Params: {component.parameters.Count}";
		_paramNameMap = BuildParameterNameMap(component);
		for (int i = 0; i < component.parameters.Count; i++)
		{
			VolumeParameter volumeParameter = component.parameters.get_Item(i);
			if (volumeParameter == null)
			{
				continue;
			}
			string displayName = (_paramNameMap.TryGetValue(volumeParameter, out var value) ? value : $"[{i}]");
			if (IsObjectParameter(volumeParameter.GetType()) && TryGetObjectSubParameters(volumeParameter, out var subParams))
			{
				CreateParameterRow(displayName, volumeParameter, i, -1, 0);
				Dictionary<VolumeParameter, string> dictionary = BuildObjectSubParamNames(GetObjectParameterValue(volumeParameter));
				for (int j = 0; j < subParams.Count; j++)
				{
					VolumeParameter volumeParameter2 = subParams.get_Item(j);
					string text = (dictionary.TryGetValue(volumeParameter2, out var value2) ? value2 : $"[{j}]");
					CreateParameterRow("." + text, volumeParameter2, i, j, 1);
				}
			}
			else
			{
				CreateParameterRow(displayName, volumeParameter, i, -1, 0);
			}
		}
		if (component.parameters.Count == 0)
		{
			Label label = new Label("(No parameters found)");
			label.style.color = new Color(0.7f, 0.7f, 0.7f);
			label.style.fontSize = 13f;
			label.style.marginLeft = 8f;
			label.style.marginTop = 4f;
			_paramScrollView.Add(label);
		}
	}

	private void CreateParameterRow(string displayName, VolumeParameter param, int paramListIndex, int subParamIndex, int indent)
	{
		VisualElement visualElement = new VisualElement();
		visualElement.style.flexDirection = FlexDirection.Row;
		visualElement.style.alignItems = Align.Center;
		visualElement.style.marginTop = 1f;
		visualElement.style.marginBottom = 1f;
		visualElement.style.paddingLeft = 4 + indent * 20;
		visualElement.style.paddingRight = 4f;
		visualElement.style.paddingTop = 2f;
		visualElement.style.paddingBottom = 2f;
		visualElement.style.borderBottomWidth = 1f;
		visualElement.style.borderBottomColor = new Color(0.25f, 0.25f, 0.25f, 0.8f);
		Label label = new Label(displayName);
		label.style.color = new Color(0.78f, 0.82f, 0.88f);
		label.style.fontSize = 11f;
		label.style.minWidth = 160f;
		label.style.maxWidth = 280f;
		label.style.unityTextAlign = TextAnchor.MiddleLeft;
		label.style.overflow = Overflow.Hidden;
		visualElement.Add(label);
		Label label2 = new Label(param.GetType().Name.Replace("Parameter", "").Replace("Clamped", "Clamp").Replace("NoInterp", "NoInt-"));
		label2.style.color = new Color(0.55f, 0.6f, 0.7f);
		label2.style.fontSize = 9f;
		label2.style.width = 68f;
		label2.style.unityTextAlign = TextAnchor.MiddleCenter;
		label2.style.backgroundColor = new Color(0.22f, 0.22f, 0.28f, 0.9f);
		label2.style.borderTopLeftRadius = 3f;
		label2.style.borderTopRightRadius = 3f;
		label2.style.borderBottomLeftRadius = 3f;
		label2.style.borderBottomRightRadius = 3f;
		label2.style.paddingTop = 1f;
		label2.style.paddingBottom = 1f;
		label2.style.marginLeft = 4f;
		label2.style.marginRight = 4f;
		visualElement.Add(label2);
		Label label3 = new Label();
		label3.style.width = 22f;
		label3.style.unityTextAlign = TextAnchor.MiddleCenter;
		label3.style.fontSize = 11f;
		label3.style.marginRight = 4f;
		label3.style.borderTopLeftRadius = 3f;
		label3.style.borderTopRightRadius = 3f;
		label3.style.borderBottomLeftRadius = 3f;
		label3.style.borderBottomRightRadius = 3f;
		label3.style.paddingTop = 1f;
		label3.style.paddingBottom = 1f;
		UpdateOverrideIndicator(label3, param.overrideState);
		visualElement.Add(label3);
		Label label4 = new Label(FormatParameterValue(param));
		label4.style.color = new Color(0.95f, 0.9f, 0.7f);
		label4.style.fontSize = 11f;
		label4.style.flexGrow = 1f;
		label4.style.unityTextAlign = TextAnchor.MiddleLeft;
		label4.style.marginLeft = 2f;
		label4.style.whiteSpace = WhiteSpace.Normal;
		visualElement.Add(label4);
		_paramBindings.Add(new ParamBinding
		{
			valueLabel = label4,
			overrideLabel = label3,
			paramListIndex = paramListIndex,
			subParamIndex = subParamIndex,
			indent = indent
		});
		_paramScrollView.Add(visualElement);
	}

	private void UpdateOverrideIndicator(Label indicator, bool overrideState)
	{
		if (overrideState)
		{
			indicator.text = "O";
			indicator.style.color = new Color(0.25f, 1f, 0.25f);
			indicator.style.backgroundColor = new Color(0.15f, 0.35f, 0.15f, 0.85f);
		}
		else
		{
			indicator.text = "-";
			indicator.style.color = new Color(0.55f, 0.55f, 0.55f);
			indicator.style.backgroundColor = new Color(0f, 0f, 0f, 0f);
		}
	}

	private void RefreshValues()
	{
		if (_selectedComponentType == null)
		{
			return;
		}
		EnsureDefaultStack();
		VolumeStack volumeStack = VolumeManager.instance?.stack;
		if (volumeStack == null)
		{
			return;
		}
		VolumeComponent component = volumeStack.GetComponent(_selectedComponentType);
		if (component == null)
		{
			return;
		}
		string arg = (component.active ? "Active" : "Inactive");
		_componentInfoLabel.text = $"Type: {_selectedComponentType.Name}  |  {arg}  |  Params: {component.parameters.Count}";
		ReadOnlyCollection<VolumeParameter> parameters = component.parameters;
		for (int i = 0; i < _paramBindings.Count; i++)
		{
			ParamBinding paramBinding = _paramBindings.get_Item(i);
			VolumeParameter volumeParameter = null;
			if (paramBinding.paramListIndex >= 0 && paramBinding.paramListIndex < parameters.Count)
			{
				VolumeParameter volumeParameter2 = parameters.get_Item(paramBinding.paramListIndex);
				ReadOnlyCollection<VolumeParameter> subParams;
				if (paramBinding.subParamIndex < 0)
				{
					volumeParameter = volumeParameter2;
				}
				else if (volumeParameter2 != null && IsObjectParameter(volumeParameter2.GetType()) && TryGetObjectSubParameters(volumeParameter2, out subParams) && paramBinding.subParamIndex < subParams.Count)
				{
					volumeParameter = subParams.get_Item(paramBinding.subParamIndex);
				}
			}
			if (volumeParameter != null)
			{
				string text = FormatParameterValue(volumeParameter);
				if (paramBinding.valueLabel.text != text)
				{
					paramBinding.valueLabel.text = text;
				}
				UpdateOverrideIndicator(paramBinding.overrideLabel, volumeParameter.overrideState);
			}
		}
	}

	private static bool IsObjectParameter(Type type)
	{
		if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ObjectParameter<>))
		{
			return true;
		}
		if (type.BaseType != null)
		{
			return IsObjectParameter(type.BaseType);
		}
		return false;
	}

	private static bool TryGetObjectSubParameters(VolumeParameter param, out ReadOnlyCollection<VolumeParameter> subParams)
	{
		subParams = null;
		Type type = param.GetType();
		if (!IsObjectParameter(type))
		{
			return false;
		}
		PropertyInfo property = type.GetProperty("parameters", BindingFlags.Instance | BindingFlags.NonPublic);
		if (property == null)
		{
			return false;
		}
		subParams = property.GetValue(param) as ReadOnlyCollection<VolumeParameter>;
		if (subParams != null)
		{
			return subParams.Count > 0;
		}
		return false;
	}

	private static object GetObjectParameterValue(VolumeParameter param)
	{
		Type type = param.GetType();
		Type type2 = null;
		Type type3 = type;
		while (type3 != null)
		{
			if (type3.IsGenericType && type3.GetGenericTypeDefinition() == typeof(VolumeParameter<>))
			{
				type2 = type3;
				break;
			}
			type3 = type3.BaseType;
		}
		if (type2 == null)
		{
			return null;
		}
		return type2.GetProperty("value")?.GetValue(param);
	}

	private static string GetComponentMenuPath(Type type)
	{
		return type.GetCustomAttribute<VolumeComponentMenu>()?.menu ?? string.Empty;
	}

	private static string FormatParameterValue(VolumeParameter param)
	{
		try
		{
			Type type = param.GetType();
			if (IsObjectParameter(type))
			{
				if (TryGetObjectSubParameters(param, out var subParams))
				{
					return $"[Object: {subParams.Count} sub-params]";
				}
				return "[Object: empty]";
			}
			Type type2 = null;
			Type type3 = type;
			while (type3 != null)
			{
				if (type3.IsGenericType && type3.GetGenericTypeDefinition() == typeof(VolumeParameter<>))
				{
					type2 = type3;
					break;
				}
				type3 = type3.BaseType;
			}
			if (type2 == null)
			{
				return param.ToString();
			}
			PropertyInfo property = type2.GetProperty("value");
			if (property == null)
			{
				return "<no value>";
			}
			return FormatValue(property.GetValue(param));
		}
		catch
		{
			return "<error>";
		}
	}

	private static string FormatValue(object value)
	{
		if (value == null)
		{
			return "null";
		}
		if (!(value is Color color))
		{
			if (!(value is Vector4 vector))
			{
				if (!(value is Vector3 vector2))
				{
					if (!(value is Vector2 vector3))
					{
						if (!(value is float num))
						{
							if (!(value is double num2))
							{
								if (!(value is int num3))
								{
									if (!(value is bool))
									{
										if (!(value is Enum obj))
										{
											if (!(value is Texture texture))
											{
												if (!(value is Material material))
												{
													if (!(value is AnimationCurve animationCurve))
													{
														if (value is Object obj2)
														{
															if (!(obj2 != null))
															{
																return "(null)";
															}
															return obj2.name;
														}
														return value.ToString();
													}
													if (animationCurve == null)
													{
														return "(null)";
													}
													return $"Curve[{animationCurve.length} keys]";
												}
												if (!(material != null))
												{
													return "(null)";
												}
												return material.name;
											}
											if (!(texture != null))
											{
												return "(null)";
											}
											return texture.name;
										}
										return obj.ToString();
									}
									if (!(bool)value)
									{
										return "false";
									}
									return "true";
								}
								return num3.ToString();
							}
							return num2.ToString("G6");
						}
						return num.ToString("G4");
					}
					return $"({vector3.x:F3}, {vector3.y:F3})";
				}
				return $"({vector2.x:F3}, {vector2.y:F3}, {vector2.z:F3})";
			}
			return $"({vector.x:F3}, {vector.y:F3}, {vector.z:F3}, {vector.w:F3})";
		}
		return $"({color.r:F3}, {color.g:F3}, {color.b:F3}, {color.a:F3})";
	}
}
