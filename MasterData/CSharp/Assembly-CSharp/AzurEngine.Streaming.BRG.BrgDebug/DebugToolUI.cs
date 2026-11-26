using System;
using System.Collections.Generic;
using System.Linq;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.UIElements;

namespace AzurEngine.Streaming.BRG.BrgDebug;

public class DebugToolUI
{
	private class DebugToolUIDisplay
	{
		private readonly struct GroupKey(string menuItemName, string groupName) : IEquatable<GroupKey>
		{
			public readonly string MenuItemName = menuItemName;

			public readonly string GroupName = groupName;

			public bool Equals(GroupKey other)
			{
				if (string.Equals(MenuItemName, other.MenuItemName, StringComparison.Ordinal))
				{
					return string.Equals(GroupName, other.GroupName, StringComparison.Ordinal);
				}
				return false;
			}

			public override bool Equals(object obj)
			{
				if (obj is GroupKey other)
				{
					return Equals(other);
				}
				return false;
			}

			public override int GetHashCode()
			{
				return (((MenuItemName != null) ? StringComparer.Ordinal.GetHashCode(MenuItemName) : 0) * 397) ^ ((GroupName != null) ? StringComparer.Ordinal.GetHashCode(GroupName) : 0);
			}
		}

		private readonly struct ControlKey(GroupKey group, string contextName, string controlType) : IEquatable<ControlKey>
		{
			public readonly GroupKey Group = group;

			public readonly string ContextName = contextName;

			public readonly string ControlType = controlType;

			public bool Equals(ControlKey other)
			{
				if (Group.Equals(other.Group) && string.Equals(ContextName, other.ContextName, StringComparison.Ordinal))
				{
					return string.Equals(ControlType, other.ControlType, StringComparison.Ordinal);
				}
				return false;
			}

			public override bool Equals(object obj)
			{
				if (obj is ControlKey other)
				{
					return Equals(other);
				}
				return false;
			}

			public override int GetHashCode()
			{
				return (((Group.GetHashCode() * 397) ^ ((ContextName != null) ? StringComparer.Ordinal.GetHashCode(ContextName) : 0)) * 397) ^ ((ControlType != null) ? StringComparer.Ordinal.GetHashCode(ControlType) : 0);
			}
		}

		private class ControlRegistration
		{
			public VisualElement RootElement;

			public Action Cleanup;
		}

		private class VectorControlElements
		{
			public VisualElement Container;

			public List<FloatField> Fields;
		}

		private class ListControlElements<T>
		{
			public VisualElement Container;

			public VisualElement ItemsContainer;

			public List<T> CurrentValues;

			public List<VisualElement> ItemElements;

			public List<FloatField> AllFloatFields;
		}

		private readonly DebugToolUI owner;

		public bool InEditorWindow { get; }

		public VisualElement RootElement { get; }

		public VisualElement OverlayMask { get; }

		public VisualElement DebugUIContainer { get; }

		public ScrollView LeftPanelScrollView { get; }

		public VisualElement LeftPanelContent { get; }

		public VisualElement LeftInfoContainer { get; }

		public VisualElement LeftMenuContainer { get; }

		public VisualElement RightPanel { get; }

		public ScrollView RightPanelScrollView { get; private set; }

		public bool IsExpanded { get; private set; }

		public string ActiveMenuItem { get; private set; }

		private Button CloseButton { get; set; }

		private bool CloseButtonAttached { get; set; }

		private Dictionary<GroupKey, VisualElement> FoldableGroups { get; } = new Dictionary<GroupKey, VisualElement>();

		private Dictionary<GroupKey, bool> FoldoutStates { get; } = new Dictionary<GroupKey, bool>();

		private Dictionary<GroupKey, List<VisualElement>> SavedGroupContents { get; } = new Dictionary<GroupKey, List<VisualElement>>();

		private Dictionary<GroupKey, VisualElement> GroupDescriptions { get; } = new Dictionary<GroupKey, VisualElement>();

		public Dictionary<string, Button> MenuItems { get; } = new Dictionary<string, Button>();

		private Dictionary<string, HashSet<GroupKey>> MenuItemGroups { get; } = new Dictionary<string, HashSet<GroupKey>>();

		private Dictionary<ControlKey, ControlRegistration> RegisteredControls { get; } = new Dictionary<ControlKey, ControlRegistration>();

		public Dictionary<Toggle, Func<bool>> ToggleGetters { get; } = new Dictionary<Toggle, Func<bool>>();

		public Dictionary<DropdownField, Func<int>> DropdownGetters { get; } = new Dictionary<DropdownField, Func<int>>();

		public Dictionary<TextField, Func<string>> TextFieldGetters { get; } = new Dictionary<TextField, Func<string>>();

		public Dictionary<Slider, Func<float>> SliderGetters { get; } = new Dictionary<Slider, Func<float>>();

		public Dictionary<FloatField, Func<float>> FloatFieldGetters { get; } = new Dictionary<FloatField, Func<float>>();

		private Dictionary<ControlKey, Toggle> ControlKeyToToggle { get; } = new Dictionary<ControlKey, Toggle>();

		private Dictionary<ControlKey, VisualElement> ControlKeyToWrapper { get; } = new Dictionary<ControlKey, VisualElement>();

		private Dictionary<ControlKey, ControlKey> ChildToParent { get; } = new Dictionary<ControlKey, ControlKey>();

		private Dictionary<ControlKey, List<ControlKey>> ParentToChildren { get; } = new Dictionary<ControlKey, List<ControlKey>>();

		private void ReplaceExistingControl(ControlKey key)
		{
			if (RegisteredControls.TryGetValue(key, out var value))
			{
				value.RootElement?.RemoveFromHierarchy();
				value.Cleanup?.Invoke();
				RegisteredControls.Remove(key);
			}
		}

		private void TrackControl(ControlKey key, VisualElement element, Action cleanup)
		{
			RegisteredControls.set_Item(key, new ControlRegistration
			{
				RootElement = element,
				Cleanup = cleanup
			});
		}

		public DebugToolUIDisplay(DebugToolUI owner, bool inEditorWindow)
		{
			this.owner = owner;
			InEditorWindow = inEditorWindow;
			RootElement = new VisualElement();
			RootElement.style.flexDirection = FlexDirection.Row;
			RootElement.style.position = Position.Absolute;
			RootElement.style.top = 0f;
			RootElement.style.left = 0f;
			RootElement.style.right = 0f;
			RootElement.style.bottom = 0f;
			RootElement.style.width = new StyleLength(new Length(100f, LengthUnit.Percent));
			RootElement.style.height = new StyleLength(new Length(100f, LengthUnit.Percent));
			OverlayMask = new VisualElement();
			OverlayMask.name = "DebugUI-OverlayMask";
			OverlayMask.style.position = Position.Absolute;
			OverlayMask.style.top = 0f;
			OverlayMask.style.left = 0f;
			OverlayMask.style.right = 0f;
			OverlayMask.style.bottom = 0f;
			OverlayMask.style.backgroundColor = (InEditorWindow ? ((StyleColor)StyleKeyword.Null) : new StyleColor(new Color(0f, 0f, 0f, 0.1f)));
			OverlayMask.pickingMode = (InEditorWindow ? PickingMode.Ignore : PickingMode.Position);
			DebugUIContainer = new VisualElement();
			DebugUIContainer.name = "DebugUI-Container";
			DebugUIContainer.style.flexDirection = FlexDirection.Row;
			DebugUIContainer.style.height = new StyleLength(new Length(100f, LengthUnit.Percent));
			LeftPanelScrollView = new ScrollView();
			LeftPanelScrollView.name = "DebugUI-LeftPanel";
			LeftPanelScrollView.style.width = new StyleLength(new Length(200f, LengthUnit.Pixel));
			LeftPanelContent = new VisualElement();
			LeftPanelContent.style.flexDirection = FlexDirection.Column;
			LeftPanelContent.style.flexGrow = 1f;
			LeftInfoContainer = new VisualElement();
			LeftInfoContainer.style.flexDirection = FlexDirection.Column;
			LeftInfoContainer.style.flexGrow = 0f;
			LeftMenuContainer = new VisualElement();
			LeftMenuContainer.style.flexDirection = FlexDirection.Column;
			LeftMenuContainer.style.flexGrow = 0f;
			LeftMenuContainer.style.marginTop = 5f;
			LeftPanelContent.Add(LeftInfoContainer);
			LeftPanelContent.Add(LeftMenuContainer);
			LeftPanelScrollView.Add(LeftPanelContent);
			if (InEditorWindow)
			{
				LeftPanelScrollView.style.borderRightWidth = 1f;
				LeftPanelScrollView.style.borderRightColor = new StyleColor(new Color(0.5f, 0.5f, 0.5f));
			}
			else
			{
				LeftPanelScrollView.style.backgroundColor = new StyleColor(new Color(0.8f, 0.8f, 0.8f));
			}
			RightPanel = new VisualElement();
			RightPanel.name = "DebugUI-RightPanel";
			RightPanel.style.width = new StyleLength(new Length(20f, LengthUnit.Pixel));
			if (InEditorWindow)
			{
				RightPanel.style.borderLeftWidth = 1f;
				RightPanel.style.borderLeftColor = new StyleColor(new Color(0.5f, 0.5f, 0.5f));
				RightPanel.style.backgroundColor = StyleKeyword.Null;
			}
			else
			{
				RightPanel.style.backgroundColor = new StyleColor(new Color(0.7f, 0.9f, 1f));
			}
			DebugUIContainer.Add(LeftPanelScrollView);
			DebugUIContainer.Add(RightPanel);
			AddCloseButton();
			RootElement.Add(OverlayMask);
			RootElement.Add(DebugUIContainer);
			InitializeExpandButton();
			SetVisible(visible: false);
		}

		public void SetVisible(bool visible)
		{
			bool flag = InEditorWindow || visible;
			RootElement.style.display = ((!flag) ? DisplayStyle.None : DisplayStyle.Flex);
			if (flag)
			{
				if (!InEditorWindow)
				{
					OverlayMask.Focus();
				}
				EnsureCloseButtonFallback();
				RefreshControls();
			}
		}

		public void RefreshControls()
		{
			foreach (KeyValuePair<Toggle, Func<bool>> toggleGetter in ToggleGetters)
			{
				Toggle key = toggleGetter.Key;
				Func<bool> value = toggleGetter.Value;
				if (key != null && value != null)
				{
					key.SetValueWithoutNotify(value());
				}
			}
			foreach (KeyValuePair<DropdownField, Func<int>> dropdownGetter in DropdownGetters)
			{
				DropdownField key2 = dropdownGetter.Key;
				Func<int> value2 = dropdownGetter.Value;
				if (key2 != null && value2 != null)
				{
					int num = value2();
					if (num >= 0 && num < key2.choices.Count)
					{
						key2.index = num;
					}
				}
			}
			foreach (KeyValuePair<TextField, Func<string>> textFieldGetter in TextFieldGetters)
			{
				TextField key3 = textFieldGetter.Key;
				Func<string> value3 = textFieldGetter.Value;
				if (key3 != null && value3 != null)
				{
					key3.SetValueWithoutNotify(value3() ?? string.Empty);
				}
			}
			foreach (KeyValuePair<Slider, Func<float>> sliderGetter in SliderGetters)
			{
				Slider key4 = sliderGetter.Key;
				Func<float> value4 = sliderGetter.Value;
				if (key4 != null && value4 != null)
				{
					key4.SetValueWithoutNotify(value4());
				}
			}
			foreach (KeyValuePair<FloatField, Func<float>> floatFieldGetter in FloatFieldGetters)
			{
				FloatField key5 = floatFieldGetter.Key;
				Func<float> value5 = floatFieldGetter.Value;
				if (key5 != null && value5 != null)
				{
					key5.SetValueWithoutNotify(value5());
				}
			}
			RefreshAllChildToggleStates();
		}

		public void RegisterLeftLabel(string text)
		{
			Label label = new Label(text);
			label.style.marginLeft = 10f;
			label.style.marginTop = 5f;
			label.style.marginRight = 5f;
			label.style.alignSelf = Align.FlexStart;
			if (!CloseButtonAttached && CloseButton != null && text.IndexOf("版本", StringComparison.Ordinal) >= 0)
			{
				AttachCloseButtonToVersionRow(label);
			}
			else
			{
				LeftInfoContainer.Add(label);
			}
		}

		public Button RegisterMenuItem(string menuItemName)
		{
			if (MenuItems.TryGetValue(menuItemName, out var value))
			{
				return value;
			}
			Button button = new Button();
			button.text = menuItemName;
			button.style.marginTop = 5f;
			button.style.marginLeft = 5f;
			button.style.marginRight = 5f;
			button.style.alignSelf = Align.Stretch;
			button.clicked += () =>
			{
				ExpandUI(menuItemName);
			};
			LeftMenuContainer.Add(button);
			MenuItems.set_Item(menuItemName, button);
			return button;
		}

		private VisualElement GetOrCreateGroup(GroupKey groupKey)
		{
			if (string.IsNullOrEmpty(groupKey.MenuItemName))
			{
				Debug.LogError("必须为组 '" + groupKey.GroupName + "' 指定一个菜单项");
				return null;
			}
			if (FoldableGroups.TryGetValue(groupKey, out var value))
			{
				return value;
			}
			Foldout foldout = new Foldout
			{
				text = groupKey.GroupName,
				value = true
			};
			VisualElement visualElement = new VisualElement();
			visualElement.style.marginLeft = 10f;
			foldout.Add(visualElement);
			FoldableGroups.set_Item(groupKey, visualElement);
			if (!MenuItemGroups.TryGetValue(groupKey.MenuItemName, out var value2))
			{
				value2 = new HashSet<GroupKey>();
				MenuItemGroups.set_Item(groupKey.MenuItemName, value2);
			}
			value2.Add(groupKey);
			return visualElement;
		}

		public void SaveFoldoutGroups()
		{
			FoldoutStates.Clear();
			SavedGroupContents.Clear();
			foreach (KeyValuePair<GroupKey, VisualElement> foldableGroup in FoldableGroups)
			{
				GroupKey key = foldableGroup.Key;
				VisualElement value = foldableGroup.Value;
				Foldout foldout = null;
				for (VisualElement parent = value.parent; parent != null; parent = parent.parent)
				{
					if (parent is Foldout foldout2)
					{
						foldout = foldout2;
						break;
					}
				}
				if (foldout == null)
				{
					continue;
				}
				FoldoutStates.set_Item(key, foldout.value);
				List<VisualElement> list = new List<VisualElement>();
				foreach (VisualElement item in value.Children().ToList())
				{
					list.Add(item);
				}
				SavedGroupContents.set_Item(key, list);
			}
		}

		private void SaveSingleFoldoutGroup(GroupKey groupKey, VisualElement groupContainer)
		{
			if (groupContainer == null)
			{
				return;
			}
			Foldout foldout = null;
			for (VisualElement parent = groupContainer.parent; parent != null; parent = parent.parent)
			{
				if (parent is Foldout foldout2)
				{
					foldout = foldout2;
					break;
				}
			}
			if (foldout == null)
			{
				return;
			}
			FoldoutStates.set_Item(groupKey, foldout.value);
			List<VisualElement> list = new List<VisualElement>();
			foreach (VisualElement item in groupContainer.Children().ToList())
			{
				list.Add(item);
			}
			SavedGroupContents.set_Item(groupKey, list);
		}

		public void RestoreFoldoutGroups(string menuItemName)
		{
			if (string.IsNullOrEmpty(menuItemName) || !MenuItemGroups.TryGetValue(menuItemName, out var value) || RightPanelScrollView == null)
			{
				return;
			}
			RightPanelScrollView.Clear();
			foreach (KeyValuePair<GroupKey, List<VisualElement>> savedGroupContent in SavedGroupContents)
			{
				GroupKey key = savedGroupContent.Key;
				if (!value.Contains(key))
				{
					continue;
				}
				List<VisualElement> value2 = savedGroupContent.Value;
				Foldout foldout = new Foldout
				{
					text = key.GroupName,
					value = (!FoldoutStates.ContainsKey(key) || FoldoutStates.get_Item(key))
				};
				VisualElement visualElement = new VisualElement();
				visualElement.style.marginLeft = 10f;
				foreach (VisualElement item in value2)
				{
					visualElement.Add(item);
				}
				foldout.Add(visualElement);
				RightPanelScrollView.Add(foldout);
				FoldableGroups.set_Item(key, visualElement);
			}
		}

		public void ExpandUI(string menuItemName = null)
		{
			IsExpanded = true;
			if (RightPanelScrollView == null)
			{
				RightPanelScrollView = new ScrollView();
				RightPanelScrollView.style.width = new StyleLength(new Length(500f, LengthUnit.Pixel));
				if (InEditorWindow)
				{
					RightPanelScrollView.style.backgroundColor = StyleKeyword.Null;
				}
				else
				{
					RightPanelScrollView.style.backgroundColor = new StyleColor(new Color(0.85f, 0.85f, 0.85f));
				}
			}
			else
			{
				RightPanelScrollView.Clear();
			}
			if (DebugUIContainer.IndexOf(RightPanelScrollView) < 0)
			{
				DebugUIContainer.Insert(1, RightPanelScrollView);
			}
			if (!string.IsNullOrEmpty(menuItemName))
			{
				ActiveMenuItem = menuItemName;
				HighlightMenuItem(menuItemName);
				RestoreFoldoutGroups(menuItemName);
				RefreshControls();
			}
			DebugUIContainer.Remove(RightPanel);
			DebugUIContainer.Add(RightPanel);
			UpdateExpandHint("点击收起");
		}

		public void CollapseUI()
		{
			IsExpanded = false;
			SaveFoldoutGroups();
			if (RightPanelScrollView != null)
			{
				DebugUIContainer.Remove(RightPanelScrollView);
			}
			UpdateExpandHint("点击展开");
		}

		private void HighlightMenuItem(string menuItemName)
		{
			foreach (KeyValuePair<string, Button> menuItem in MenuItems)
			{
				if (menuItem.Key == menuItemName)
				{
					menuItem.Value.AddToClassList("selected-menu-item");
					menuItem.Value.style.backgroundColor = new StyleColor(new Color(0.6f, 0.8f, 1f));
				}
				else
				{
					menuItem.Value.RemoveFromClassList("selected-menu-item");
					menuItem.Value.style.backgroundColor = StyleKeyword.Null;
				}
			}
		}

		private void UpdateExpandHint(string text)
		{
			if (RightPanel.childCount > 0 && RightPanel.ElementAt(0) is Label label)
			{
				label.text = text;
			}
		}

		public void ToggleExpandState()
		{
			if (IsExpanded)
			{
				CollapseUI();
			}
			else
			{
				ExpandUI(ActiveMenuItem);
			}
		}

		public void InitializeExpandButton()
		{
			if (RightPanel == null)
			{
				return;
			}
			RightPanel.Clear();
			RightPanel.RegisterCallback((ClickEvent _) =>
			{
				ToggleExpandState();
			});
			RightPanel.style.cursor = StyleKeyword.Initial;
			Color normalColor = new Color(0.7f, 0.9f, 1f);
			Color hoverColor = new Color(0.5f, 0.8f, 1f);
			RightPanel.RegisterCallback((MouseEnterEvent _) =>
			{
				RightPanel.style.backgroundColor = new StyleColor(hoverColor);
			});
			RightPanel.RegisterCallback((MouseLeaveEvent _) =>
			{
				if (InEditorWindow)
				{
					RightPanel.style.backgroundColor = StyleKeyword.Null;
				}
				else
				{
					RightPanel.style.backgroundColor = new StyleColor(normalColor);
				}
			});
			if (!InEditorWindow)
			{
				RightPanel.style.backgroundColor = new StyleColor(normalColor);
			}
			Label label = new Label("点击展开");
			label.style.fontSize = 10f;
			label.style.unityTextAlign = TextAnchor.MiddleCenter;
			label.style.position = Position.Absolute;
			label.style.top = new StyleLength(new Length(50f, LengthUnit.Percent));
			label.style.left = new StyleLength(new Length(50f, LengthUnit.Percent));
			Label label2 = label;
			label2.style.rotate = new StyleRotate(new Rotate(90f));
			label2.style.translate = new StyleTranslate(new Translate(0f, -50f, 0f));
			RightPanel.Add(label2);
		}

		private void AddCloseButton()
		{
			CloseButton = new Button(() =>
			{
				owner.SetVisible(visible: false);
			});
			CloseButton.text = "×";
			CloseButton.tooltip = "关闭调试面板";
			CloseButton.style.position = Position.Relative;
			CloseButton.style.width = 26f;
			CloseButton.style.height = 26f;
			CloseButton.style.fontSize = 16f;
			CloseButton.style.backgroundColor = new StyleColor(new Color(0.8f, 0.2f, 0.2f));
			CloseButton.style.color = new StyleColor(Color.white);
			CloseButton.style.borderBottomLeftRadius = 13f;
			CloseButton.style.borderBottomRightRadius = 13f;
			CloseButton.style.borderTopLeftRadius = 13f;
			CloseButton.style.borderTopRightRadius = 13f;
			CloseButton.style.marginLeft = 6f;
			CloseButton.style.marginRight = 6f;
			CloseButton.style.flexShrink = 0f;
		}

		private Label CreateDescriptionLabel(string description)
		{
			if (string.IsNullOrEmpty(description))
			{
				return null;
			}
			Label label = new Label(description);
			label.style.fontSize = 11f;
			label.style.color = new StyleColor(new Color(0.45f, 0.45f, 0.45f));
			label.style.marginTop = 3f;
			label.style.marginLeft = 2f;
			label.style.marginRight = 2f;
			label.style.whiteSpace = WhiteSpace.Normal;
			label.style.unityTextAlign = TextAnchor.UpperLeft;
			label.style.alignSelf = Align.Stretch;
			label.style.flexGrow = 1f;
			label.style.flexShrink = 1f;
			label.style.minWidth = 0f;
			return label;
		}

		private VisualElement CreateControlWrapper(string description)
		{
			VisualElement visualElement = new VisualElement();
			visualElement.style.flexDirection = FlexDirection.Column;
			visualElement.style.marginTop = 5f;
			visualElement.style.alignSelf = Align.Stretch;
			visualElement.style.flexGrow = 0f;
			visualElement.style.flexShrink = 0f;
			return visualElement;
		}

		private void AddDescriptionIfNeeded(VisualElement wrapper, string description)
		{
			if (wrapper != null)
			{
				Label label = CreateDescriptionLabel(description);
				if (label != null)
				{
					wrapper.Add(label);
				}
			}
		}

		private void AttachCloseButtonToVersionRow(Label versionLabel)
		{
			if (CloseButton == null || versionLabel == null)
			{
				return;
			}
			VisualElement parent = CloseButton.parent;
			if (parent != null)
			{
				CloseButton.RemoveFromHierarchy();
				if (parent.childCount == 0)
				{
					parent.RemoveFromHierarchy();
				}
			}
			VisualElement visualElement = new VisualElement();
			visualElement.style.flexDirection = FlexDirection.Row;
			visualElement.style.alignItems = Align.Center;
			visualElement.style.marginTop = versionLabel.style.marginTop;
			versionLabel.style.marginTop = 0f;
			versionLabel.style.flexGrow = 1f;
			versionLabel.style.flexShrink = 1f;
			versionLabel.style.minWidth = 0f;
			visualElement.Add(versionLabel);
			visualElement.Add(CloseButton);
			LeftInfoContainer.Add(visualElement);
			CloseButtonAttached = true;
		}

		private void EnsureCloseButtonFallback()
		{
			if (CloseButton != null && !CloseButtonAttached)
			{
				VisualElement visualElement = new VisualElement();
				visualElement.style.flexDirection = FlexDirection.Row;
				visualElement.style.justifyContent = Justify.FlexEnd;
				visualElement.style.marginTop = 5f;
				visualElement.style.marginRight = 6f;
				visualElement.Add(CloseButton);
				LeftInfoContainer.Add(visualElement);
				CloseButtonAttached = true;
			}
		}

		public void RegisterToggle(string menuItemName, string groupName, string contextName, Func<bool> actionGet, Action<bool> actionSet, string description = null)
		{
			RegisterMenuItem(menuItemName);
			GroupKey groupKey = new GroupKey(menuItemName, groupName);
			VisualElement orCreateGroup = GetOrCreateGroup(groupKey);
			if (orCreateGroup != null)
			{
				ControlKey controlKey = new ControlKey(groupKey, contextName, "Toggle");
				ReplaceExistingControl(controlKey);
				VisualElement visualElement = CreateControlWrapper(description);
				VisualElement container = new VisualElement();
				container.style.flexDirection = FlexDirection.Row;
				container.style.marginTop = 0f;
				Toggle toggle = new Toggle
				{
					value = (actionGet?.Invoke() ?? false),
					focusable = false
				};
				toggle.RegisterValueChangedCallback((ChangeEvent<bool> evt) =>
				{
					actionSet?.Invoke(evt.newValue);
					UpdateChildToggleStates(controlKey);
				});
				ToggleGetters.set_Item(toggle, actionGet);
				Label label = new Label(contextName);
				label.style.minWidth = 120f;
				label.RegisterCallback((ClickEvent _) =>
				{
					toggle.value = !toggle.value;
				});
				container.RegisterCallback((MouseEnterEvent _) =>
				{
					container.style.backgroundColor = new StyleColor(new Color(0.9f, 0.9f, 0.9f, 0.3f));
				});
				container.RegisterCallback((MouseLeaveEvent _) =>
				{
					container.style.backgroundColor = StyleKeyword.Initial;
				});
				container.Add(toggle);
				container.Add(label);
				visualElement.Insert(0, container);
				AddDescriptionIfNeeded(visualElement, description);
				orCreateGroup.Add(visualElement);
				SaveSingleFoldoutGroup(groupKey, orCreateGroup);
				ControlKeyToToggle.set_Item(controlKey, toggle);
				ControlKeyToWrapper.set_Item(controlKey, visualElement);
				TrackControl(controlKey, visualElement, () =>
				{
					ToggleGetters.Remove(toggle);
					ControlKeyToToggle.Remove(controlKey);
					ControlKeyToWrapper.Remove(controlKey);
					CleanupChildRelationships(controlKey);
				});
				EnsureEditorDisplay(menuItemName);
			}
		}

		public void RegisterChildToggle(string menuItemName, string groupName, string parentContextName, string contextName, Func<bool> actionGet, Action<bool> actionSet, string description = null)
		{
			RegisterMenuItem(menuItemName);
			GroupKey groupKey = new GroupKey(menuItemName, groupName);
			VisualElement orCreateGroup = GetOrCreateGroup(groupKey);
			if (orCreateGroup == null)
			{
				return;
			}
			ControlKey controlKey = new ControlKey(groupKey, parentContextName, "Toggle");
			if (!ControlKeyToToggle.TryGetValue(controlKey, out var _))
			{
				Debug.LogError("RegisterChildToggle: 父Toggle '" + parentContextName + "' 在 '" + menuItemName + "/" + groupName + "' 中未找到，请确保先注册父Toggle");
				return;
			}
			ControlKey controlKey2 = new ControlKey(groupKey, contextName, "Toggle");
			ReplaceExistingControl(controlKey2);
			ChildToParent.set_Item(controlKey2, controlKey);
			if (!ParentToChildren.TryGetValue(controlKey, out var value2))
			{
				value2 = new List<ControlKey>();
				ParentToChildren.set_Item(controlKey, value2);
			}
			if (!value2.Contains(controlKey2))
			{
				value2.Add(controlKey2);
			}
			VisualElement visualElement = CreateControlWrapper(description);
			int num = GetToggleDepth(controlKey2) * 20;
			VisualElement container = new VisualElement();
			container.style.flexDirection = FlexDirection.Row;
			container.style.marginTop = 0f;
			container.style.marginLeft = num;
			Toggle toggle = new Toggle
			{
				value = (actionGet?.Invoke() ?? false),
				focusable = false
			};
			toggle.RegisterValueChangedCallback((ChangeEvent<bool> evt) =>
			{
				actionSet?.Invoke(evt.newValue);
				UpdateChildToggleStates(controlKey2);
			});
			ToggleGetters.set_Item(toggle, actionGet);
			Label label = new Label(contextName);
			label.style.minWidth = 100f;
			label.RegisterCallback((ClickEvent _) =>
			{
				toggle.value = !toggle.value;
			});
			Label label2 = new Label("└");
			label2.style.width = 16f;
			label2.style.minWidth = 16f;
			label2.style.fontSize = 12f;
			label2.style.color = new StyleColor(new Color(0.55f, 0.55f, 0.55f));
			label2.style.unityTextAlign = TextAnchor.MiddleCenter;
			label2.style.marginRight = 2f;
			container.RegisterCallback((MouseEnterEvent _) =>
			{
				container.style.backgroundColor = new StyleColor(new Color(0.9f, 0.9f, 0.9f, 0.3f));
			});
			container.RegisterCallback((MouseLeaveEvent _) =>
			{
				container.style.backgroundColor = StyleKeyword.Initial;
			});
			container.Add(label2);
			container.Add(toggle);
			container.Add(label);
			visualElement.Insert(0, container);
			AddDescriptionIfNeeded(visualElement, description);
			orCreateGroup.Add(visualElement);
			SaveSingleFoldoutGroup(groupKey, orCreateGroup);
			ControlKeyToToggle.set_Item(controlKey2, toggle);
			ControlKeyToWrapper.set_Item(controlKey2, visualElement);
			bool enabled = IsToggleEffectivelyEnabled(controlKey);
			visualElement.SetEnabled(enabled);
			TrackControl(controlKey2, visualElement, () =>
			{
				ToggleGetters.Remove(toggle);
				ControlKeyToToggle.Remove(controlKey2);
				ControlKeyToWrapper.Remove(controlKey2);
				CleanupChildRelationships(controlKey2);
			});
			EnsureEditorDisplay(menuItemName);
		}

		private int GetToggleDepth(ControlKey key)
		{
			int num = 0;
			ControlKey key2 = key;
			ControlKey value;
			while (ChildToParent.TryGetValue(key2, out value))
			{
				num++;
				key2 = value;
			}
			return num;
		}

		private bool IsToggleEffectivelyEnabled(ControlKey key)
		{
			if (!ControlKeyToToggle.TryGetValue(key, out var value))
			{
				return true;
			}
			if (!value.value)
			{
				return false;
			}
			if (ChildToParent.TryGetValue(key, out var value2))
			{
				return IsToggleEffectivelyEnabled(value2);
			}
			return true;
		}

		private void UpdateChildToggleStates(ControlKey parentKey)
		{
			if (!ParentToChildren.TryGetValue(parentKey, out var value))
			{
				return;
			}
			bool enabled = IsToggleEffectivelyEnabled(parentKey);
			foreach (ControlKey item in value)
			{
				if (ControlKeyToWrapper.TryGetValue(item, out var value2))
				{
					value2.SetEnabled(enabled);
				}
				UpdateChildToggleStates(item);
			}
		}

		private void RefreshAllChildToggleStates()
		{
			foreach (KeyValuePair<ControlKey, ControlKey> item in ChildToParent)
			{
				ControlKey key = item.Key;
				ControlKey value = item.Value;
				bool enabled = IsToggleEffectivelyEnabled(value);
				if (ControlKeyToWrapper.TryGetValue(key, out var value2))
				{
					value2.SetEnabled(enabled);
				}
			}
		}

		private void CleanupChildRelationships(ControlKey key)
		{
			if (ChildToParent.TryGetValue(key, out var value))
			{
				if (ParentToChildren.TryGetValue(value, out var value2))
				{
					value2.Remove(key);
					if (value2.Count == 0)
					{
						ParentToChildren.Remove(value);
					}
				}
				ChildToParent.Remove(key);
			}
			if (!ParentToChildren.TryGetValue(key, out var value3))
			{
				return;
			}
			foreach (ControlKey item in value3)
			{
				ChildToParent.Remove(item);
			}
			ParentToChildren.Remove(key);
		}

		public void RegisterRadioToggle(string groupName, string[] contextNames, Func<int> actionGet, Action<int> actionSet, string menuItemName, string[] optionDescriptions = null, string description = null)
		{
			RegisterMenuItem(menuItemName);
			GroupKey groupKey = new GroupKey(menuItemName, groupName);
			VisualElement orCreateGroup = GetOrCreateGroup(groupKey);
			if (orCreateGroup == null)
			{
				return;
			}
			List<Toggle> toggles = new List<Toggle>();
			int num = actionGet?.Invoke() ?? 0;
			for (int i = 0; i < contextNames.Length; i++)
			{
				int index = i;
				string description2 = ((optionDescriptions != null && index < optionDescriptions.Length) ? optionDescriptions[index] : null);
				VisualElement visualElement = CreateControlWrapper(description2);
				if (index > 0)
				{
					visualElement.style.marginTop = 3f;
				}
				VisualElement visualElement2 = new VisualElement();
				visualElement2.style.flexDirection = FlexDirection.Row;
				visualElement2.style.marginTop = 0f;
				visualElement2.style.alignItems = Align.Center;
				Label label = new Label(contextNames[i]);
				label.style.minWidth = 120f;
				Toggle toggle = new Toggle
				{
					value = (index == num),
					focusable = false
				};
				toggle.RegisterValueChangedCallback((ChangeEvent<bool> evt) =>
				{
					if (evt.newValue)
					{
						for (int j = 0; j < toggles.Count; j++)
						{
							if (j != index)
							{
								toggles.get_Item(j).value = false;
							}
						}
						actionSet?.Invoke(index);
					}
					else if (!toggles.Exists((Toggle t) => t.value))
					{
						toggle.value = true;
					}
				});
				int capturedIndex = index;
				ToggleGetters.set_Item(toggle, (Func<bool>)(() => (actionGet?.Invoke() ?? 0) == capturedIndex));
				toggles.Add(toggle);
				visualElement2.Add(label);
				visualElement2.Add(toggle);
				visualElement.Insert(0, visualElement2);
				AddDescriptionIfNeeded(visualElement, description2);
				orCreateGroup.Add(visualElement);
			}
			if (!string.IsNullOrEmpty(description))
			{
				VisualElement visualElement3 = new VisualElement();
				visualElement3.style.flexDirection = FlexDirection.Column;
				visualElement3.style.marginTop = 4f;
				Label label2 = CreateDescriptionLabel(description);
				if (label2 != null)
				{
					visualElement3.Add(label2);
				}
				orCreateGroup.Add(visualElement3);
			}
			SaveSingleFoldoutGroup(groupKey, orCreateGroup);
			EnsureEditorDisplay(menuItemName);
		}

		public void RegisterButton(string menuItemName, string groupName, string contextName, Action action, string description = null)
		{
			RegisterMenuItem(menuItemName);
			GroupKey groupKey = new GroupKey(menuItemName, groupName);
			VisualElement orCreateGroup = GetOrCreateGroup(groupKey);
			if (orCreateGroup != null)
			{
				ControlKey key = new ControlKey(groupKey, contextName, "Button");
				ReplaceExistingControl(key);
				VisualElement visualElement = CreateControlWrapper(description);
				Button button = new Button(action)
				{
					text = contextName
				};
				button.focusable = false;
				button.style.marginTop = 0f;
				visualElement.Insert(0, button);
				AddDescriptionIfNeeded(visualElement, description);
				orCreateGroup.Add(visualElement);
				SaveSingleFoldoutGroup(groupKey, orCreateGroup);
				TrackControl(key, visualElement, null);
				EnsureEditorDisplay(menuItemName);
			}
		}

		public void RegisterInput(string menuItemName, string groupName, string contextName, Func<string> actionGet, Action<string> actionSet, string description = null)
		{
			RegisterMenuItem(menuItemName);
			GroupKey groupKey = new GroupKey(menuItemName, groupName);
			VisualElement orCreateGroup = GetOrCreateGroup(groupKey);
			if (orCreateGroup == null)
			{
				return;
			}
			ControlKey key = new ControlKey(groupKey, contextName, "TextField");
			ReplaceExistingControl(key);
			VisualElement visualElement = CreateControlWrapper(description);
			VisualElement visualElement2 = new VisualElement();
			visualElement2.style.flexDirection = FlexDirection.Row;
			visualElement2.style.marginTop = 0f;
			visualElement2.style.overflow = Overflow.Hidden;
			Label label = new Label(contextName);
			label.style.minWidth = 120f;
			label.style.flexShrink = 0f;
			TextField textField = new TextField
			{
				value = (actionGet?.Invoke() ?? string.Empty)
			};
			textField.style.flexGrow = 1f;
			textField.style.flexShrink = 1f;
			textField.style.minWidth = 0f;
			TextFieldGetters.set_Item(textField, actionGet);
			textField.RegisterCallback((KeyDownEvent evt) =>
			{
				if (evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter)
				{
					actionSet?.Invoke(textField.value);
					Color originalColor = textField.style.backgroundColor.value;
					textField.style.backgroundColor = new StyleColor(new Color(0.7f, 1f, 0.7f));
					DebugUIContainer.schedule.Execute(() =>
					{
						textField.style.backgroundColor = new StyleColor(originalColor);
					}).StartingIn(500L);
					evt.StopPropagation();
				}
			});
			Button button = new Button(() =>
			{
				actionSet?.Invoke(textField.value);
			})
			{
				text = "提交"
			};
			button.focusable = false;
			button.style.marginLeft = 5f;
			textField.RegisterCallback((FocusEvent _) =>
			{
				textField.SelectAll();
			});
			visualElement2.Add(label);
			visualElement2.Add(textField);
			visualElement2.Add(button);
			visualElement.Insert(0, visualElement2);
			AddDescriptionIfNeeded(visualElement, description);
			orCreateGroup.Add(visualElement);
			SaveSingleFoldoutGroup(groupKey, orCreateGroup);
			TrackControl(key, visualElement, () =>
			{
				TextFieldGetters.Remove(textField);
			});
			EnsureEditorDisplay(menuItemName);
		}

		public void RegisterSlideBar(string groupName, string contextName, bool continuous, Action<float> action, string menuItemName, string description = null)
		{
			RegisterMenuItem(menuItemName);
			GroupKey groupKey = new GroupKey(menuItemName, groupName);
			VisualElement orCreateGroup = GetOrCreateGroup(groupKey);
			if (orCreateGroup == null)
			{
				return;
			}
			ControlKey key = new ControlKey(groupKey, contextName, "Slider");
			ReplaceExistingControl(key);
			VisualElement visualElement = CreateControlWrapper(description);
			VisualElement visualElement2 = new VisualElement();
			visualElement2.style.flexDirection = FlexDirection.Row;
			visualElement2.style.marginTop = 0f;
			Label label = new Label(contextName);
			label.style.minWidth = 120f;
			Slider slider = new Slider(0f, 1f);
			slider.focusable = false;
			slider.style.flexGrow = 1f;
			Func<float> value = () => slider.value;
			if (continuous)
			{
				slider.RegisterValueChangedCallback((ChangeEvent<float> evt) =>
				{
					action?.Invoke(evt.newValue);
				});
			}
			else
			{
				slider.RegisterCallback((ChangeEvent<float> _) =>
				{
				});
				slider.RegisterCallback((PointerCaptureOutEvent _) =>
				{
					action?.Invoke(slider.value);
				});
			}
			SliderGetters.set_Item(slider, value);
			visualElement2.Add(label);
			visualElement2.Add(slider);
			visualElement.Insert(0, visualElement2);
			AddDescriptionIfNeeded(visualElement, description);
			orCreateGroup.Add(visualElement);
			SaveSingleFoldoutGroup(groupKey, orCreateGroup);
			TrackControl(key, visualElement, () =>
			{
				SliderGetters.Remove(slider);
			});
			EnsureEditorDisplay(menuItemName);
		}

		public void RegisterEnum<T>(string groupName, string contextName, Func<int> actionGet, Action<int> actionSet, string menuItemName, string description = null) where T : Enum
		{
			RegisterMenuItem(menuItemName);
			GroupKey groupKey = new GroupKey(menuItemName, groupName);
			VisualElement orCreateGroup = GetOrCreateGroup(groupKey);
			if (orCreateGroup != null)
			{
				ControlKey key = new ControlKey(groupKey, contextName, "DropdownField");
				ReplaceExistingControl(key);
				VisualElement visualElement = CreateControlWrapper(description);
				VisualElement visualElement2 = new VisualElement();
				visualElement2.style.flexDirection = FlexDirection.Row;
				visualElement2.style.marginTop = 0f;
				Label label = new Label(contextName);
				label.style.minWidth = 120f;
				DropdownField dropdown = new DropdownField
				{
					choices = new List<string>(Enum.GetNames(typeof(T))),
					focusable = false
				};
				int num = actionGet?.Invoke() ?? 0;
				if (num >= 0 && num < dropdown.choices.Count)
				{
					dropdown.index = num;
				}
				dropdown.RegisterValueChangedCallback((ChangeEvent<string> evt) =>
				{
					int obj = dropdown.choices.IndexOf(evt.newValue);
					actionSet?.Invoke(obj);
				});
				DropdownGetters.set_Item(dropdown, actionGet);
				visualElement2.Add(label);
				visualElement2.Add(dropdown);
				visualElement.Insert(0, visualElement2);
				AddDescriptionIfNeeded(visualElement, description);
				orCreateGroup.Add(visualElement);
				SaveSingleFoldoutGroup(groupKey, orCreateGroup);
				TrackControl(key, visualElement, () =>
				{
					DropdownGetters.Remove(dropdown);
				});
				EnsureEditorDisplay(menuItemName);
			}
		}

		public void RegisterVector2(string menuItemName, string groupName, string contextName, Func<Vector2> actionGet, Action<Vector2> actionSet, string description = null)
		{
			RegisterMenuItem(menuItemName);
			GroupKey groupKey = new GroupKey(menuItemName, groupName);
			VisualElement orCreateGroup = GetOrCreateGroup(groupKey);
			if (orCreateGroup != null)
			{
				ControlKey key = new ControlKey(groupKey, contextName, "Vector2");
				ReplaceExistingControl(key);
				Func<Vector3> getter = () =>
				{
					Vector2 vector = ((actionGet != null) ? actionGet() : Vector2.zero);
					return new Vector3(vector.x, vector.y, 0f);
				};
				VectorControlElements elements = CreateVectorControl(contextName, 2, getter, (float[] values) =>
				{
					actionSet?.Invoke(new Vector2(values[0], values[1]));
				});
				VisualElement visualElement = CreateControlWrapper(description);
				visualElement.Insert(0, elements.Container);
				AddDescriptionIfNeeded(visualElement, description);
				orCreateGroup.Add(visualElement);
				SaveSingleFoldoutGroup(groupKey, orCreateGroup);
				TrackControl(key, visualElement, () =>
				{
					RemoveVectorFieldBindings(elements.Fields);
				});
				EnsureEditorDisplay(menuItemName);
			}
		}

		public void RegisterVector3(string menuItemName, string groupName, string contextName, Func<Vector3> actionGet, Action<Vector3> actionSet, string description = null)
		{
			RegisterMenuItem(menuItemName);
			GroupKey groupKey = new GroupKey(menuItemName, groupName);
			VisualElement orCreateGroup = GetOrCreateGroup(groupKey);
			if (orCreateGroup != null)
			{
				ControlKey key = new ControlKey(groupKey, contextName, "Vector3");
				ReplaceExistingControl(key);
				Func<Vector3> getter = () => (actionGet == null) ? Vector3.zero : actionGet();
				VectorControlElements elements = CreateVectorControl(contextName, 3, getter, (float[] values) =>
				{
					actionSet?.Invoke(new Vector3(values[0], values[1], values[2]));
				});
				VisualElement visualElement = CreateControlWrapper(description);
				visualElement.Insert(0, elements.Container);
				AddDescriptionIfNeeded(visualElement, description);
				orCreateGroup.Add(visualElement);
				SaveSingleFoldoutGroup(groupKey, orCreateGroup);
				TrackControl(key, visualElement, () =>
				{
					RemoveVectorFieldBindings(elements.Fields);
				});
				EnsureEditorDisplay(menuItemName);
			}
		}

		private VectorControlElements CreateVectorControl(string contextName, int componentCount, Func<Vector3> getter, Action<float[]> submitAction)
		{
			if (getter == null)
			{
				getter = () => Vector3.zero;
			}
			VisualElement visualElement = new VisualElement();
			visualElement.style.flexDirection = FlexDirection.Row;
			visualElement.style.marginTop = 0f;
			visualElement.style.alignItems = Align.Center;
			Label label = new Label(contextName);
			label.style.minWidth = 120f;
			label.style.maxWidth = 160f;
			label.style.flexShrink = 0f;
			VisualElement visualElement2 = new VisualElement();
			visualElement2.style.flexDirection = FlexDirection.Row;
			visualElement2.style.flexGrow = 1f;
			visualElement2.style.flexShrink = 1f;
			visualElement2.style.minWidth = 0f;
			Vector3 vector = getter();
			string[] array = new string[3] { "X", "Y", "Z" };
			List<FloatField> floatFields = new List<FloatField>(componentCount);
			for (int num = 0; num < componentCount; num++)
			{
				VisualElement visualElement3 = new VisualElement();
				visualElement3.style.flexDirection = FlexDirection.Row;
				visualElement3.style.alignItems = Align.Center;
				visualElement3.style.flexGrow = 1f;
				visualElement3.style.flexShrink = 1f;
				visualElement3.style.minWidth = 0f;
				visualElement3.style.marginLeft = ((num != 0) ? 5 : 0);
				Label label2 = new Label(array[num]);
				label2.style.width = 14f;
				label2.style.minWidth = 14f;
				label2.style.maxWidth = 14f;
				label2.style.unityTextAlign = TextAnchor.MiddleLeft;
				float value = num switch
				{
					0 => vector.x, 
					1 => vector.y, 
					_ => vector.z, 
				};
				FloatField floatField = new FloatField(array[num])
				{
					value = value
				};
				floatField.labelElement.style.display = DisplayStyle.None;
				floatField.style.flexGrow = 1f;
				floatField.style.flexShrink = 1f;
				floatField.style.minWidth = 0f;
				floatField.style.marginLeft = 2f;
				int axisIndex = num;
				FloatFieldGetters.set_Item(floatField, (Func<float>)(() =>
				{
					Vector3 vector2 = getter();
					if (axisIndex == 0)
					{
						return vector2.x;
					}
					return (axisIndex == 1) ? vector2.y : vector2.z;
				}));
				floatFields.Add(floatField);
				visualElement3.Add(label2);
				visualElement3.Add(floatField);
				visualElement2.Add(visualElement3);
			}
			Button button = new Button(() =>
			{
				float[] array2 = new float[componentCount];
				for (int i = 0; i < componentCount; i++)
				{
					array2[i] = floatFields.get_Item(i).value;
				}
				submitAction?.Invoke(array2);
				HighlightVectorFields(floatFields);
			})
			{
				text = "提交"
			};
			button.style.marginLeft = 5f;
			button.style.flexShrink = 0f;
			visualElement.Add(label);
			visualElement.Add(visualElement2);
			visualElement.Add(button);
			return new VectorControlElements
			{
				Container = visualElement,
				Fields = floatFields
			};
		}

		private void RemoveVectorFieldBindings(IEnumerable<FloatField> fields)
		{
			if (fields == null)
			{
				return;
			}
			foreach (FloatField field in fields)
			{
				FloatFieldGetters.Remove(field);
			}
		}

		private void HighlightVectorFields(IEnumerable<FloatField> fields)
		{
			if (fields == null)
			{
				return;
			}
			foreach (FloatField field in fields)
			{
				if (field != null)
				{
					Color originalColor = field.resolvedStyle.backgroundColor;
					field.style.backgroundColor = new StyleColor(new Color(0.7f, 1f, 0.7f));
					DebugUIContainer.schedule.Execute(() =>
					{
						field.style.backgroundColor = new StyleColor(originalColor);
					}).StartingIn(500L);
				}
			}
		}

		public void RegisterFloatList(string menuItemName, string groupName, string contextName, Func<List<float>> actionGet, Action<List<float>> actionSet, string description = null)
		{
			RegisterMenuItem(menuItemName);
			GroupKey groupKey = new GroupKey(menuItemName, groupName);
			VisualElement orCreateGroup = GetOrCreateGroup(groupKey);
			if (orCreateGroup != null)
			{
				ControlKey key = new ControlKey(groupKey, contextName, "FloatList");
				ReplaceExistingControl(key);
				VisualElement visualElement = CreateControlWrapper(description);
				ListControlElements<float> listElements = CreateFloatListControl(contextName, actionGet, actionSet);
				visualElement.Insert(0, listElements.Container);
				AddDescriptionIfNeeded(visualElement, description);
				orCreateGroup.Add(visualElement);
				SaveSingleFoldoutGroup(groupKey, orCreateGroup);
				TrackControl(key, visualElement, () =>
				{
					RemoveVectorFieldBindings(listElements.AllFloatFields);
				});
				EnsureEditorDisplay(menuItemName);
			}
		}

		private ListControlElements<float> CreateFloatListControl(string contextName, Func<List<float>> getter, Action<List<float>> submitAction)
		{
			ListControlElements<float> elements = new ListControlElements<float>
			{
				CurrentValues = ((getter?.Invoke() != null) ? new List<float>(getter()) : new List<float>()),
				ItemElements = new List<VisualElement>(),
				AllFloatFields = new List<FloatField>()
			};
			VisualElement visualElement = new VisualElement();
			visualElement.style.flexDirection = FlexDirection.Column;
			visualElement.style.marginTop = 0f;
			elements.Container = visualElement;
			VisualElement visualElement2 = new VisualElement();
			visualElement2.style.flexDirection = FlexDirection.Row;
			visualElement2.style.alignItems = Align.Center;
			visualElement2.style.marginBottom = 5f;
			Label label = new Label(contextName);
			label.style.minWidth = 120f;
			label.style.flexShrink = 0f;
			Label countLabel = new Label($"[{elements.CurrentValues.Count}]");
			countLabel.style.marginLeft = 5f;
			countLabel.style.marginRight = 10f;
			countLabel.style.color = new StyleColor(new Color(0.5f, 0.5f, 0.5f));
			Button button = new Button(() =>
			{
				elements.CurrentValues.Add(0f);
				RebuildFloatListItems(elements, countLabel);
			})
			{
				text = "+"
			};
			button.focusable = false;
			button.style.width = 26f;
			button.style.height = 22f;
			button.style.fontSize = 14f;
			button.style.marginLeft = 5f;
			button.style.backgroundColor = new StyleColor(new Color(0.6f, 0.9f, 0.6f));
			Button button2 = new Button(() =>
			{
				if (elements.CurrentValues.Count > 0)
				{
					elements.CurrentValues.RemoveAt(elements.CurrentValues.Count - 1);
					RebuildFloatListItems(elements, countLabel);
				}
			})
			{
				text = "-"
			};
			button2.focusable = false;
			button2.style.width = 26f;
			button2.style.height = 22f;
			button2.style.fontSize = 14f;
			button2.style.marginLeft = 2f;
			button2.style.backgroundColor = new StyleColor(new Color(0.9f, 0.6f, 0.6f));
			Button button3 = new Button(() =>
			{
				submitAction?.Invoke(new List<float>(elements.CurrentValues));
				HighlightVectorFields(elements.AllFloatFields);
			})
			{
				text = "提交"
			};
			button3.focusable = false;
			button3.style.marginLeft = 10f;
			button3.style.flexShrink = 0f;
			visualElement2.Add(label);
			visualElement2.Add(countLabel);
			visualElement2.Add(button);
			visualElement2.Add(button2);
			visualElement2.Add(button3);
			visualElement.Add(visualElement2);
			VisualElement visualElement3 = new VisualElement();
			visualElement3.style.flexDirection = FlexDirection.Column;
			visualElement3.style.marginLeft = 20f;
			elements.ItemsContainer = visualElement3;
			visualElement.Add(visualElement3);
			RebuildFloatListItems(elements, countLabel);
			return elements;
		}

		private void RebuildFloatListItems(ListControlElements<float> elements, Label countLabel)
		{
			elements.ItemsContainer.Clear();
			foreach (FloatField allFloatField in elements.AllFloatFields)
			{
				FloatFieldGetters.Remove(allFloatField);
			}
			elements.AllFloatFields.Clear();
			elements.ItemElements.Clear();
			countLabel.text = $"[{elements.CurrentValues.Count}]";
			for (int i = 0; i < elements.CurrentValues.Count; i++)
			{
				int index = i;
				VisualElement visualElement = new VisualElement();
				visualElement.style.flexDirection = FlexDirection.Row;
				visualElement.style.alignItems = Align.Center;
				visualElement.style.marginTop = 2f;
				Label label = new Label($"[{index}]");
				label.style.width = 30f;
				label.style.minWidth = 30f;
				label.style.unityTextAlign = TextAnchor.MiddleRight;
				label.style.marginRight = 5f;
				label.style.color = new StyleColor(new Color(0.5f, 0.5f, 0.5f));
				FloatField floatField = new FloatField
				{
					value = elements.CurrentValues.get_Item(index)
				};
				floatField.style.flexGrow = 1f;
				floatField.style.flexShrink = 1f;
				floatField.style.minWidth = 60f;
				floatField.RegisterValueChangedCallback((ChangeEvent<float> evt) =>
				{
					if (index < elements.CurrentValues.Count)
					{
						elements.CurrentValues.set_Item(index, evt.newValue);
					}
				});
				FloatFieldGetters.set_Item(floatField, (Func<float>)(() => (index >= elements.CurrentValues.Count) ? 0f : elements.CurrentValues.get_Item(index)));
				elements.AllFloatFields.Add(floatField);
				visualElement.Add(label);
				visualElement.Add(floatField);
				elements.ItemElements.Add(visualElement);
				elements.ItemsContainer.Add(visualElement);
			}
		}

		public void RegisterVector3List(string menuItemName, string groupName, string contextName, Func<List<Vector3>> actionGet, Action<List<Vector3>> actionSet, string description = null)
		{
			RegisterMenuItem(menuItemName);
			GroupKey groupKey = new GroupKey(menuItemName, groupName);
			VisualElement orCreateGroup = GetOrCreateGroup(groupKey);
			if (orCreateGroup != null)
			{
				ControlKey key = new ControlKey(groupKey, contextName, "Vector3List");
				ReplaceExistingControl(key);
				VisualElement visualElement = CreateControlWrapper(description);
				ListControlElements<Vector3> listElements = CreateVector3ListControl(contextName, actionGet, actionSet);
				visualElement.Insert(0, listElements.Container);
				AddDescriptionIfNeeded(visualElement, description);
				orCreateGroup.Add(visualElement);
				SaveSingleFoldoutGroup(groupKey, orCreateGroup);
				TrackControl(key, visualElement, () =>
				{
					RemoveVectorFieldBindings(listElements.AllFloatFields);
				});
				EnsureEditorDisplay(menuItemName);
			}
		}

		private ListControlElements<Vector3> CreateVector3ListControl(string contextName, Func<List<Vector3>> getter, Action<List<Vector3>> submitAction)
		{
			ListControlElements<Vector3> elements = new ListControlElements<Vector3>
			{
				CurrentValues = ((getter?.Invoke() != null) ? new List<Vector3>(getter()) : new List<Vector3>()),
				ItemElements = new List<VisualElement>(),
				AllFloatFields = new List<FloatField>()
			};
			VisualElement visualElement = new VisualElement();
			visualElement.style.flexDirection = FlexDirection.Column;
			visualElement.style.marginTop = 0f;
			elements.Container = visualElement;
			VisualElement visualElement2 = new VisualElement();
			visualElement2.style.flexDirection = FlexDirection.Row;
			visualElement2.style.alignItems = Align.Center;
			visualElement2.style.marginBottom = 5f;
			Label label = new Label(contextName);
			label.style.minWidth = 120f;
			label.style.flexShrink = 0f;
			Label countLabel = new Label($"[{elements.CurrentValues.Count}]");
			countLabel.style.marginLeft = 5f;
			countLabel.style.marginRight = 10f;
			countLabel.style.color = new StyleColor(new Color(0.5f, 0.5f, 0.5f));
			Button button = new Button(() =>
			{
				elements.CurrentValues.Add(Vector3.zero);
				RebuildVector3ListItems(elements, countLabel);
			})
			{
				text = "+"
			};
			button.focusable = false;
			button.style.width = 26f;
			button.style.height = 22f;
			button.style.fontSize = 14f;
			button.style.marginLeft = 5f;
			button.style.backgroundColor = new StyleColor(new Color(0.6f, 0.9f, 0.6f));
			Button button2 = new Button(() =>
			{
				if (elements.CurrentValues.Count > 0)
				{
					elements.CurrentValues.RemoveAt(elements.CurrentValues.Count - 1);
					RebuildVector3ListItems(elements, countLabel);
				}
			})
			{
				text = "-"
			};
			button2.focusable = false;
			button2.style.width = 26f;
			button2.style.height = 22f;
			button2.style.fontSize = 14f;
			button2.style.marginLeft = 2f;
			button2.style.backgroundColor = new StyleColor(new Color(0.9f, 0.6f, 0.6f));
			Button button3 = new Button(() =>
			{
				submitAction?.Invoke(new List<Vector3>(elements.CurrentValues));
				HighlightVectorFields(elements.AllFloatFields);
			})
			{
				text = "提交"
			};
			button3.focusable = false;
			button3.style.marginLeft = 10f;
			button3.style.flexShrink = 0f;
			visualElement2.Add(label);
			visualElement2.Add(countLabel);
			visualElement2.Add(button);
			visualElement2.Add(button2);
			visualElement2.Add(button3);
			visualElement.Add(visualElement2);
			VisualElement visualElement3 = new VisualElement();
			visualElement3.style.flexDirection = FlexDirection.Column;
			visualElement3.style.marginLeft = 20f;
			elements.ItemsContainer = visualElement3;
			visualElement.Add(visualElement3);
			RebuildVector3ListItems(elements, countLabel);
			return elements;
		}

		private void RebuildVector3ListItems(ListControlElements<Vector3> elements, Label countLabel)
		{
			elements.ItemsContainer.Clear();
			foreach (FloatField allFloatField in elements.AllFloatFields)
			{
				FloatFieldGetters.Remove(allFloatField);
			}
			elements.AllFloatFields.Clear();
			elements.ItemElements.Clear();
			countLabel.text = $"[{elements.CurrentValues.Count}]";
			string[] array = new string[3] { "X", "Y", "Z" };
			for (int i = 0; i < elements.CurrentValues.Count; i++)
			{
				int index = i;
				VisualElement visualElement = new VisualElement();
				visualElement.style.flexDirection = FlexDirection.Row;
				visualElement.style.alignItems = Align.Center;
				visualElement.style.marginTop = 2f;
				Label label = new Label($"[{index}]");
				label.style.width = 30f;
				label.style.minWidth = 30f;
				label.style.unityTextAlign = TextAnchor.MiddleRight;
				label.style.marginRight = 5f;
				label.style.color = new StyleColor(new Color(0.5f, 0.5f, 0.5f));
				visualElement.Add(label);
				Vector3 vector = elements.CurrentValues.get_Item(index);
				for (int j = 0; j < 3; j++)
				{
					int axisIndex = j;
					VisualElement visualElement2 = new VisualElement();
					visualElement2.style.flexDirection = FlexDirection.Row;
					visualElement2.style.alignItems = Align.Center;
					visualElement2.style.flexGrow = 1f;
					visualElement2.style.flexShrink = 1f;
					visualElement2.style.minWidth = 0f;
					visualElement2.style.marginLeft = ((j != 0) ? 5 : 0);
					Label label2 = new Label(array[j]);
					label2.style.width = 14f;
					label2.style.minWidth = 14f;
					label2.style.maxWidth = 14f;
					label2.style.unityTextAlign = TextAnchor.MiddleLeft;
					float value;
					if (axisIndex != 0)
					{
						value = ((axisIndex != 1) ? vector.z : vector.y);
					}
					else
					{
						value = vector.x;
					}
					FloatField floatField = new FloatField(array[axisIndex])
					{
						value = value
					};
					floatField.labelElement.style.display = DisplayStyle.None;
					floatField.style.flexGrow = 1f;
					floatField.style.flexShrink = 1f;
					floatField.style.minWidth = 0f;
					floatField.style.marginLeft = 2f;
					floatField.RegisterValueChangedCallback((ChangeEvent<float> evt) =>
					{
						if (index < elements.CurrentValues.Count)
						{
							Vector3 value2 = elements.CurrentValues.get_Item(index);
							if (axisIndex == 0)
							{
								value2.x = evt.newValue;
							}
							else if (axisIndex == 1)
							{
								value2.y = evt.newValue;
							}
							else
							{
								value2.z = evt.newValue;
							}
							elements.CurrentValues.set_Item(index, value2);
						}
					});
					FloatFieldGetters.set_Item(floatField, (Func<float>)(() =>
					{
						if (index >= elements.CurrentValues.Count)
						{
							return 0f;
						}
						Vector3 vector2 = elements.CurrentValues.get_Item(index);
						if (axisIndex == 0)
						{
							return vector2.x;
						}
						return (axisIndex == 1) ? vector2.y : vector2.z;
					}));
					elements.AllFloatFields.Add(floatField);
					visualElement2.Add(label2);
					visualElement2.Add(floatField);
					visualElement.Add(visualElement2);
				}
				elements.ItemElements.Add(visualElement);
				elements.ItemsContainer.Add(visualElement);
			}
		}

		private void EnsureEditorDisplay(string menuItemName)
		{
			if (InEditorWindow && !string.IsNullOrEmpty(menuItemName) && (string.IsNullOrEmpty(ActiveMenuItem) || ActiveMenuItem == menuItemName))
			{
				ExpandUI(menuItemName);
			}
		}

		public void AddGroupDescription(string menuItemName, string groupName, string description)
		{
			if (string.IsNullOrEmpty(menuItemName) || string.IsNullOrEmpty(groupName) || string.IsNullOrEmpty(description))
			{
				return;
			}
			GroupKey groupKey = new GroupKey(menuItemName, groupName);
			VisualElement orCreateGroup = GetOrCreateGroup(groupKey);
			if (orCreateGroup != null)
			{
				if (GroupDescriptions.TryGetValue(groupKey, out var value))
				{
					value.RemoveFromHierarchy();
					GroupDescriptions.Remove(groupKey);
				}
				Label label = CreateDescriptionLabel(description);
				if (label != null)
				{
					label.style.marginTop = 2f;
					label.style.marginBottom = 4f;
					orCreateGroup.Insert(0, label);
					GroupDescriptions.set_Item(groupKey, (VisualElement)label);
					SaveSingleFoldoutGroup(groupKey, orCreateGroup);
				}
			}
		}

		public void RemoveGroup(string menuItemName, string groupName)
		{
			if (string.IsNullOrEmpty(menuItemName) || string.IsNullOrEmpty(groupName))
			{
				return;
			}
			GroupKey groupKey = new GroupKey(menuItemName, groupName);
			foreach (ControlKey item in RegisteredControls.Keys.Where((ControlKey k) => k.Group.Equals(groupKey)).ToList())
			{
				if (RegisteredControls.TryGetValue(item, out var value))
				{
					value.RootElement?.RemoveFromHierarchy();
					value.Cleanup?.Invoke();
				}
				RegisteredControls.Remove(item);
			}
			if (FoldableGroups.TryGetValue(groupKey, out var value2))
			{
				value2.parent?.RemoveFromHierarchy();
				FoldableGroups.Remove(groupKey);
			}
			SavedGroupContents.Remove(groupKey);
			FoldoutStates.Remove(groupKey);
			GroupDescriptions.Remove(groupKey);
			if (MenuItemGroups.TryGetValue(menuItemName, out var value3))
			{
				value3.Remove(groupKey);
				if (value3.Count == 0)
				{
					MenuItemGroups.Remove(menuItemName);
				}
			}
		}
	}

	private class BuildStep
	{
		public string MenuItemName { get; }

		public string GroupName { get; }

		public Action<DebugToolUIDisplay> Apply { get; }

		public BuildStep(string menuItemName, string groupName, Action<DebugToolUIDisplay> apply)
		{
			MenuItemName = menuItemName;
			GroupName = groupName;
			Apply = apply;
		}
	}

	private static DebugToolUI instance;

	private readonly List<DebugToolUIDisplay> displays = new List<DebugToolUIDisplay>();

	private readonly List<BuildStep> buildSteps = new List<BuildStep>();

	private bool isVisible;

	private bool autoRefreshEnabled;

	private float autoRefreshInterval = 1f;

	private float lastRefreshTime;

	public static DebugToolUI Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new DebugToolUI();
			}
			return instance;
		}
	}

	public bool IsVisible
	{
		get
		{
			if (!isVisible)
			{
				return displays.Exists((DebugToolUIDisplay d) => d.InEditorWindow);
			}
			return true;
		}
	}

	public event Action<bool> OnVisibilityChanged;

	public VisualElement CreateUI(bool inEditorWindow)
	{
		DebugToolUIDisplay debugToolUIDisplay = new DebugToolUIDisplay(this, inEditorWindow);
		displays.Add(debugToolUIDisplay);
		foreach (BuildStep buildStep in buildSteps)
		{
			buildStep.Apply(debugToolUIDisplay);
		}
		debugToolUIDisplay.SetVisible(isVisible);
		return debugToolUIDisplay.RootElement;
	}

	public void ReleaseUI(VisualElement rootElement)
	{
		if (rootElement == null)
		{
			return;
		}
		for (int num = displays.Count - 1; num >= 0; num--)
		{
			if (displays.get_Item(num).RootElement == rootElement)
			{
				displays.RemoveAt(num);
				break;
			}
		}
	}

	private void ForEachDisplay(Action<DebugToolUIDisplay> action)
	{
		foreach (DebugToolUIDisplay display in displays)
		{
			action(display);
		}
	}

	public VisualElement GetRootElement()
	{
		DebugToolUIDisplay debugToolUIDisplay = displays.FirstOrDefault((DebugToolUIDisplay d) => !d.InEditorWindow);
		if (debugToolUIDisplay != null)
		{
			return debugToolUIDisplay.RootElement;
		}
		return displays.FirstOrDefault()?.RootElement;
	}

	public void SetVisible(bool visible)
	{
		if (isVisible == visible)
		{
			return;
		}
		isVisible = visible;
		ForEachDisplay((DebugToolUIDisplay display) =>
		{
			display.SetVisible(visible);
		});
		if (displays.Exists((DebugToolUIDisplay d) => !d.InEditorWindow))
		{
			if (visible)
			{
				InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.AirWall);
				InputManager.ForbidPlayerActions(forbid: true);
				CameraManager.SetCursor(isShow: true);
				CameraManager.SetControlCameraWithMouse(value: false);
			}
			else
			{
				InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.AirWall);
				InputManager.ForbidPlayerActions(forbid: false);
				CameraManager.SetControlCameraWithMouse(value: true);
			}
		}
		OnVisibilityChanged?.Invoke(visible);
	}

	public void ToggleVisibility()
	{
		SetVisible(!isVisible);
	}

	public void RefreshAllControls()
	{
		ForEachDisplay((DebugToolUIDisplay display) =>
		{
			display.RefreshControls();
		});
	}

	public void RegisterLeftLabel(string text)
	{
		BuildStep buildStep = new BuildStep(null, null, Apply);
		buildSteps.Add(buildStep);
		ForEachDisplay(buildStep.Apply);
		void Apply(DebugToolUIDisplay display)
		{
			display.RegisterLeftLabel(text);
		}
	}

	public void RegisterToggle(string menuItemName, string groupName, string contextName, Func<bool> actionGet, Action<bool> actionSet, string description = null)
	{
		BuildStep buildStep = new BuildStep(menuItemName, groupName, Apply);
		buildSteps.Add(buildStep);
		ForEachDisplay(buildStep.Apply);
		void Apply(DebugToolUIDisplay display)
		{
			display.RegisterToggle(menuItemName, groupName, contextName, actionGet, actionSet, description);
		}
	}

	public void RegisterChildToggle(string menuItemName, string groupName, string parentContextName, string contextName, Func<bool> actionGet, Action<bool> actionSet, string description = null)
	{
		BuildStep buildStep = new BuildStep(menuItemName, groupName, Apply);
		buildSteps.Add(buildStep);
		ForEachDisplay(buildStep.Apply);
		void Apply(DebugToolUIDisplay display)
		{
			display.RegisterChildToggle(menuItemName, groupName, parentContextName, contextName, actionGet, actionSet, description);
		}
	}

	public void RegisterRadioToggle(string groupName, string[] contextNames, Func<int> actionGet, Action<int> actionSet, string menuItemName, string[] optionDescriptions = null, string description = null)
	{
		BuildStep buildStep = new BuildStep(menuItemName, groupName, Apply);
		buildSteps.Add(buildStep);
		ForEachDisplay(buildStep.Apply);
		void Apply(DebugToolUIDisplay display)
		{
			display.RegisterRadioToggle(groupName, contextNames, actionGet, actionSet, menuItemName, optionDescriptions, description);
		}
	}

	public void RegisterButton(string menuItemName, string groupName, string contextName, Action action, string description = null)
	{
		BuildStep buildStep = new BuildStep(menuItemName, groupName, Apply);
		buildSteps.Add(buildStep);
		ForEachDisplay(buildStep.Apply);
		void Apply(DebugToolUIDisplay display)
		{
			display.RegisterButton(menuItemName, groupName, contextName, action, description);
		}
	}

	public void RegisterInput(string menuItemName, string groupName, string contextName, Func<string> actionGet, Action<string> actionSet, string description = null)
	{
		BuildStep buildStep = new BuildStep(menuItemName, groupName, Apply);
		buildSteps.Add(buildStep);
		ForEachDisplay(buildStep.Apply);
		void Apply(DebugToolUIDisplay display)
		{
			display.RegisterInput(menuItemName, groupName, contextName, actionGet, actionSet, description);
		}
	}

	public void RegisterSlideBar(string groupName, string contextName, bool continuous, Action<float> action, string menuItemName, string description = null)
	{
		BuildStep buildStep = new BuildStep(menuItemName, groupName, Apply);
		buildSteps.Add(buildStep);
		ForEachDisplay(buildStep.Apply);
		void Apply(DebugToolUIDisplay display)
		{
			display.RegisterSlideBar(groupName, contextName, continuous, action, menuItemName, description);
		}
	}

	public void RegisterEnum<T>(string groupName, string contextName, Func<int> actionGet, Action<int> actionSet, string menuItemName, string description = null) where T : Enum
	{
		BuildStep buildStep = new BuildStep(menuItemName, groupName, Apply);
		buildSteps.Add(buildStep);
		ForEachDisplay(buildStep.Apply);
		void Apply(DebugToolUIDisplay display)
		{
			display.RegisterEnum<T>(groupName, contextName, actionGet, actionSet, menuItemName, description);
		}
	}

	public void RegisterVector2(string menuItemName, string groupName, string contextName, Func<Vector2> actionGet, Action<Vector2> actionSet, string description = null)
	{
		BuildStep buildStep = new BuildStep(menuItemName, groupName, Apply);
		buildSteps.Add(buildStep);
		ForEachDisplay(buildStep.Apply);
		void Apply(DebugToolUIDisplay display)
		{
			display.RegisterVector2(menuItemName, groupName, contextName, actionGet, actionSet, description);
		}
	}

	public void RegisterVector3(string menuItemName, string groupName, string contextName, Func<Vector3> actionGet, Action<Vector3> actionSet, string description = null)
	{
		BuildStep buildStep = new BuildStep(menuItemName, groupName, Apply);
		buildSteps.Add(buildStep);
		ForEachDisplay(buildStep.Apply);
		void Apply(DebugToolUIDisplay display)
		{
			display.RegisterVector3(menuItemName, groupName, contextName, actionGet, actionSet, description);
		}
	}

	public void RegisterFloatList(string menuItemName, string groupName, string contextName, Func<List<float>> actionGet, Action<List<float>> actionSet, string description = null)
	{
		BuildStep buildStep = new BuildStep(menuItemName, groupName, Apply);
		buildSteps.Add(buildStep);
		ForEachDisplay(buildStep.Apply);
		void Apply(DebugToolUIDisplay display)
		{
			display.RegisterFloatList(menuItemName, groupName, contextName, actionGet, actionSet, description);
		}
	}

	public void RegisterVector3List(string menuItemName, string groupName, string contextName, Func<List<Vector3>> actionGet, Action<List<Vector3>> actionSet, string description = null)
	{
		BuildStep buildStep = new BuildStep(menuItemName, groupName, Apply);
		buildSteps.Add(buildStep);
		ForEachDisplay(buildStep.Apply);
		void Apply(DebugToolUIDisplay display)
		{
			display.RegisterVector3List(menuItemName, groupName, contextName, actionGet, actionSet, description);
		}
	}

	public void AddRefreshButton(string menuItemName, string groupName = "控制")
	{
		RegisterButton(menuItemName, groupName, "刷新UI状态", RefreshAllControls);
	}

	public void AddGroupDescription(string menuItemName, string groupName, string description)
	{
		BuildStep buildStep = new BuildStep(menuItemName, groupName, Apply);
		buildSteps.Add(buildStep);
		ForEachDisplay(buildStep.Apply);
		void Apply(DebugToolUIDisplay display)
		{
			display.AddGroupDescription(menuItemName, groupName, description);
		}
	}

	public void RemoveGroup(string menuItemName, string groupName)
	{
		if (!string.IsNullOrEmpty(menuItemName) && !string.IsNullOrEmpty(groupName))
		{
			buildSteps.RemoveAll((BuildStep step) => string.Equals(step.MenuItemName, menuItemName, StringComparison.Ordinal) && string.Equals(step.GroupName, groupName, StringComparison.Ordinal));
			ForEachDisplay((DebugToolUIDisplay display) =>
			{
				display.RemoveGroup(menuItemName, groupName);
			});
		}
	}

	public void EnableAutoRefresh(bool enable, float interval = 1f)
	{
		autoRefreshEnabled = enable;
		autoRefreshInterval = interval;
		lastRefreshTime = Time.time;
	}

	public void Update()
	{
		if (isVisible && displays.Exists((DebugToolUIDisplay d) => !d.InEditorWindow))
		{
			try
			{
				if (!CameraManager.showCursor)
				{
					CameraManager.SetCursor(isShow: true);
				}
			}
			catch (Exception)
			{
			}
		}
		if (autoRefreshEnabled && isVisible && Time.time - lastRefreshTime >= autoRefreshInterval)
		{
			RefreshAllControls();
			lastRefreshTime = Time.time;
		}
	}
}
