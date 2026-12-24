namespace UnityEngine.Rendering
{
	public class DebugUI
	{
		public class Container : Widget, IContainer
		{
			private const string k_IDToken = "#";

			internal bool hideDisplayName
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(775))
					{
						return WrappersManagerImpl.GetPatch(775).__Gen_Wrap_17(this);
					}
					if (!string.IsNullOrEmpty(displayName))
					{
						return displayName.StartsWith("#");
					}
					return true;
				}
			}

			public ObservableList<Widget> children { get; private set; }

			public override Panel panel
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(776))
					{
						return WrappersManagerImpl.GetPatch(776).__Gen_Wrap_191(this);
					}
					return m_Panel;
				}
				internal set
				{
					if (WrappersManagerImpl.IsPatched(777))
					{
						WrappersManagerImpl.GetPatch(777).__Gen_Wrap_7(this, value);
					}
					else if (value == null || !value.flags.HasFlag(Flags.FrequentlyUsed))
					{
						m_Panel = value;
						int count = children.Count;
						for (int i = 0; i < count; i++)
						{
							children[i].panel = value;
						}
					}
				}
			}

			public Container()
				: this(string.Empty, new ObservableList<Widget>())
			{
			}

			public Container(string id)
				: this("#" + id, new ObservableList<Widget>())
			{
			}

			public Container(string displayName, ObservableList<Widget> children)
			{
				base.displayName = displayName;
				this.children = children;
				children.ItemAdded += OnItemAdded;
				children.ItemRemoved += OnItemRemoved;
				for (int i = 0; i < this.children.Count; i++)
				{
					OnItemAdded(this.children, new ListChangedEventArgs<Widget>(i, this.children[i]));
				}
			}

			internal override void GenerateQueryPath()
			{
				if (WrappersManagerImpl.IsPatched(780))
				{
					WrappersManagerImpl.GetPatch(780).__Gen_Wrap_12(this);
					return;
				}
				base.GenerateQueryPath();
				int count = children.Count;
				for (int i = 0; i < count; i++)
				{
					children[i].GenerateQueryPath();
				}
			}

			protected virtual void OnItemAdded(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e)
			{
				if (WrappersManagerImpl.IsPatched(783))
				{
					WrappersManagerImpl.GetPatch(783).__Gen_Wrap_21(this, sender, e);
					return;
				}
				if (e.item != null)
				{
					e.item.panel = m_Panel;
					e.item.parent = this;
				}
				if (m_Panel != null)
				{
					m_Panel.SetDirty();
				}
			}

			protected virtual void OnItemRemoved(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e)
			{
				if (WrappersManagerImpl.IsPatched(786))
				{
					WrappersManagerImpl.GetPatch(786).__Gen_Wrap_21(this, sender, e);
					return;
				}
				if (e.item != null)
				{
					e.item.panel = null;
					e.item.parent = null;
				}
				if (m_Panel != null)
				{
					m_Panel.SetDirty();
				}
			}

			public override int GetHashCode()
			{
				if (WrappersManagerImpl.IsPatched(787))
				{
					return WrappersManagerImpl.GetPatch(787).__Gen_Wrap_18(this);
				}
				int num = 17;
				num = num * 23 + queryPath.GetHashCode();
				num = num * 23 + isHidden.GetHashCode();
				int count = children.Count;
				for (int i = 0; i < count; i++)
				{
					num = num * 23 + children[i].GetHashCode();
				}
				return num;
			}

			public Panel <>iFixBaseProxy_get_panel()
			{
				return base.panel;
			}

			public void <>iFixBaseProxy_set_panel(Panel P0)
			{
				base.panel = P0;
			}

			public void <>iFixBaseProxy_GenerateQueryPath()
			{
				base.GenerateQueryPath();
			}

			public new int <>iFixBaseProxy_GetHashCode()
			{
				return base.GetHashCode();
			}
		}

		public class Foldout : Container, IValueField
		{
			public struct ContextMenuItem
			{
				public string displayName;

				public Action action;
			}

			public bool opened;

			public bool isHeader;

			public List<ContextMenuItem> contextMenuItems;

			public bool isReadOnly
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(789))
					{
						return WrappersManagerImpl.GetPatch(789).__Gen_Wrap_17(this);
					}
					return false;
				}
			}

			public string[] columnLabels { get; set; }

			public string[] columnTooltips { get; set; }

			public Foldout()
			{
			}

			public Foldout(string displayName, ObservableList<Widget> children, string[] columnLabels = null, string[] columnTooltips = null)
				: base(displayName, children)
			{
				this.columnLabels = columnLabels;
				this.columnTooltips = columnTooltips;
			}

			public bool GetValue()
			{
				if (WrappersManagerImpl.IsPatched(790))
				{
					return WrappersManagerImpl.GetPatch(790).__Gen_Wrap_17(this);
				}
				return opened;
			}

			object IValueField.GetValue()
			{
				if (WrappersManagerImpl.IsPatched(791))
				{
					return WrappersManagerImpl.GetPatch(791).__Gen_Wrap_276(this);
				}
				return GetValue();
			}

			[IDTag(1)]
			public void SetValue(object value)
			{
				if (WrappersManagerImpl.IsPatched(792))
				{
					WrappersManagerImpl.GetPatch(792).__Gen_Wrap_7(this, value);
				}
				else
				{
					SetValue((bool)value);
				}
			}

			public object ValidateValue(object value)
			{
				if (WrappersManagerImpl.IsPatched(794))
				{
					return WrappersManagerImpl.GetPatch(794).__Gen_Wrap_277(this, value);
				}
				return value;
			}

			[IDTag(0)]
			public void SetValue(bool value)
			{
				if (WrappersManagerImpl.IsPatched(793))
				{
					WrappersManagerImpl.GetPatch(793).__Gen_Wrap_101(this, value);
				}
				else
				{
					opened = value;
				}
			}
		}

		public class HBox : Container
		{
			public HBox()
			{
				displayName = "HBox";
			}
		}

		public class VBox : Container
		{
			public VBox()
			{
				displayName = "VBox";
			}
		}

		public class Table : Container
		{
			public class Row : Foldout
			{
				public Row()
				{
					displayName = "Row";
				}
			}

			public bool isReadOnly;

			private bool[] m_Header;

			public bool[] VisibleColumns
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(621))
					{
						return WrappersManagerImpl.GetPatch(621).__Gen_Wrap_244(this);
					}
					if (m_Header != null)
					{
						return m_Header;
					}
					int num = 0;
					if (children.Count != 0)
					{
						num = ((Container)children[0]).children.Count;
						for (int i = 1; i < children.Count; i++)
						{
							if (((Container)children[i]).children.Count != num)
							{
								Debug.LogError("All rows must have the same number of children.");
								return null;
							}
						}
					}
					m_Header = new bool[num];
					for (int j = 0; j < num; j++)
					{
						m_Header[j] = true;
					}
					return m_Header;
				}
			}

			public Table()
			{
				displayName = "Array";
			}

			public void SetColumnVisibility(int index, bool visible)
			{
				if (WrappersManagerImpl.IsPatched(620))
				{
					WrappersManagerImpl.GetPatch(620).__Gen_Wrap_245(this, index, visible);
					return;
				}
				bool[] visibleColumns = VisibleColumns;
				if (index >= 0 && index <= visibleColumns.Length)
				{
					visibleColumns[index] = visible;
				}
			}

			public bool GetColumnVisibility(int index)
			{
				if (WrappersManagerImpl.IsPatched(795))
				{
					return WrappersManagerImpl.GetPatch(795).__Gen_Wrap_278(this, index);
				}
				bool[] visibleColumns = VisibleColumns;
				if (index < 0 || index > visibleColumns.Length)
				{
					return false;
				}
				return visibleColumns[index];
			}

			protected override void OnItemAdded(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e)
			{
				if (WrappersManagerImpl.IsPatched(796))
				{
					WrappersManagerImpl.GetPatch(796).__Gen_Wrap_21(this, sender, e);
					return;
				}
				base.OnItemAdded(sender, e);
				m_Header = null;
			}

			protected override void OnItemRemoved(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e)
			{
				if (WrappersManagerImpl.IsPatched(797))
				{
					WrappersManagerImpl.GetPatch(797).__Gen_Wrap_21(this, sender, e);
					return;
				}
				base.OnItemRemoved(sender, e);
				m_Header = null;
			}

			public void <>iFixBaseProxy_OnItemAdded(ObservableList<Widget> P0, ListChangedEventArgs<Widget> P1)
			{
				base.OnItemAdded(P0, P1);
			}

			public void <>iFixBaseProxy_OnItemRemoved(ObservableList<Widget> P0, ListChangedEventArgs<Widget> P1)
			{
				base.OnItemRemoved(P0, P1);
			}
		}

		[Flags]
		public enum Flags
		{
			None = 0,
			EditorOnly = 2,
			RuntimeOnly = 4,
			EditorForceUpdate = 8,
			FrequentlyUsed = 0x10
		}

		public abstract class Widget
		{
			public struct NameAndTooltip
			{
				public string name;

				public string tooltip;
			}

			protected Panel m_Panel;

			protected IContainer m_Parent;

			public Func<bool> isHiddenCallback;

			public virtual Panel panel
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(476))
					{
						return WrappersManagerImpl.GetPatch(476).__Gen_Wrap_191(this);
					}
					return m_Panel;
				}
				internal set
				{
					if (WrappersManagerImpl.IsPatched(779))
					{
						WrappersManagerImpl.GetPatch(779).__Gen_Wrap_7(this, value);
					}
					else
					{
						m_Panel = value;
					}
				}
			}

			public virtual IContainer parent
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(720))
					{
						return WrappersManagerImpl.GetPatch(720).__Gen_Wrap_262(this);
					}
					return m_Parent;
				}
				internal set
				{
					if (WrappersManagerImpl.IsPatched(784))
					{
						WrappersManagerImpl.GetPatch(784).__Gen_Wrap_7(this, value);
					}
					else
					{
						m_Parent = value;
					}
				}
			}

			public Flags flags { get; set; }

			public string displayName { get; set; }

			public string tooltip { get; set; }

			public string queryPath { get; private set; }

			public bool isEditorOnly
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(798))
					{
						return WrappersManagerImpl.GetPatch(798).__Gen_Wrap_17(this);
					}
					return flags.HasFlag(Flags.EditorOnly);
				}
			}

			public bool isRuntimeOnly
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(799))
					{
						return WrappersManagerImpl.GetPatch(799).__Gen_Wrap_17(this);
					}
					return flags.HasFlag(Flags.RuntimeOnly);
				}
			}

			public bool isInactiveInEditor
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(800))
					{
						return WrappersManagerImpl.GetPatch(800).__Gen_Wrap_17(this);
					}
					if (isRuntimeOnly)
					{
						return !Application.isPlaying;
					}
					return false;
				}
			}

			public bool isHidden
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(788))
					{
						return WrappersManagerImpl.GetPatch(788).__Gen_Wrap_17(this);
					}
					return isHiddenCallback?.Invoke() ?? false;
				}
			}

			public NameAndTooltip nameAndTooltip
			{
				set
				{
					if (WrappersManagerImpl.IsPatched(229))
					{
						WrappersManagerImpl.GetPatch(229).__Gen_Wrap_103(this, value);
						return;
					}
					displayName = value.name;
					tooltip = value.tooltip;
				}
			}

			internal virtual void GenerateQueryPath()
			{
				if (WrappersManagerImpl.IsPatched(781))
				{
					WrappersManagerImpl.GetPatch(781).__Gen_Wrap_12(this);
					return;
				}
				queryPath = displayName.Trim();
				if (m_Parent != null)
				{
					queryPath = m_Parent.queryPath + " -> " + queryPath;
				}
			}

			public override int GetHashCode()
			{
				if (WrappersManagerImpl.IsPatched(801))
				{
					return WrappersManagerImpl.GetPatch(801).__Gen_Wrap_18(this);
				}
				return queryPath.GetHashCode() ^ isHidden.GetHashCode();
			}

			public int <>iFixBaseProxy_GetHashCode()
			{
				return base.GetHashCode();
			}
		}

		public interface IContainer
		{
			ObservableList<Widget> children { get; }

			string displayName { get; set; }

			string queryPath { get; }
		}

		public interface IValueField
		{
			object GetValue();

			void SetValue(object value);

			object ValidateValue(object value);
		}

		public class Button : Widget
		{
			public Action action { get; set; }
		}

		public class Value : Widget
		{
			public float refreshRate = 0.1f;

			public string formatString;

			public Func<object> getter { get; set; }

			public Value()
			{
				displayName = "";
			}

			public virtual object GetValue()
			{
				if (WrappersManagerImpl.IsPatched(802))
				{
					return WrappersManagerImpl.GetPatch(802).__Gen_Wrap_276(this);
				}
				return getter();
			}

			public virtual string FormatString(object value)
			{
				if (WrappersManagerImpl.IsPatched(804))
				{
					return WrappersManagerImpl.GetPatch(804).__Gen_Wrap_158(this, value);
				}
				if (!string.IsNullOrEmpty(formatString))
				{
					return string.Format(formatString, value);
				}
				return $"{value}";
			}
		}

		public class ProgressBarValue : Value
		{
			public float min;

			public float max = 1f;

			public override string FormatString(object value)
			{
				if (WrappersManagerImpl.IsPatched(805))
				{
					return WrappersManagerImpl.GetPatch(805).__Gen_Wrap_158(this, value);
				}
				float num = Remap(Mathf.Clamp((float)value, min, max), min, max);
				return $"{num:P1}";
				static float Remap(float v, float x0, float y0)
				{
					return (v - x0) / (y0 - x0);
				}
			}

			public string <>iFixBaseProxy_FormatString(object P0)
			{
				return base.FormatString(P0);
			}
		}

		public class ValueTuple : Widget
		{
			public Value[] values;

			public int pinnedElementIndex = -1;

			public int numElements
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(719))
					{
						return WrappersManagerImpl.GetPatch(719).__Gen_Wrap_18(this);
					}
					return values.Length;
				}
			}

			public float refreshRate
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(807))
					{
						return WrappersManagerImpl.GetPatch(807).__Gen_Wrap_0(this);
					}
					return values.FirstOrDefault()?.refreshRate ?? 0.1f;
				}
			}
		}

		public abstract class Field<T> : Widget, IValueField
		{
			public Action<Field<T>, T> onValueChanged;

			public Func<T> getter { get; set; }

			public Action<T> setter { get; set; }

			object IValueField.ValidateValue(object value)
			{
				return ValidateValue((T)value);
			}

			public virtual T ValidateValue(T value)
			{
				return value;
			}

			object IValueField.GetValue()
			{
				return GetValue();
			}

			public T GetValue()
			{
				return getter();
			}

			public void SetValue(object value)
			{
				SetValue((T)value);
			}

			public virtual void SetValue(T value)
			{
				T val = ValidateValue(value);
				if (val == null || !val.Equals(getter()))
				{
					setter(val);
					onValueChanged?.Invoke(this, val);
				}
			}
		}

		public class BoolField : Field<bool>
		{
		}

		public class HistoryBoolField : BoolField
		{
			public Func<bool>[] historyGetter { get; set; }

			public int historyDepth
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(808))
					{
						return WrappersManagerImpl.GetPatch(808).__Gen_Wrap_18(this);
					}
					return historyGetter?.Length ?? 0;
				}
			}

			public bool GetHistoryValue(int historyIndex)
			{
				if (WrappersManagerImpl.IsPatched(810))
				{
					return WrappersManagerImpl.GetPatch(810).__Gen_Wrap_278(this, historyIndex);
				}
				return historyGetter[historyIndex]();
			}
		}

		public class IntField : Field<int>
		{
			public Func<int> min;

			public Func<int> max;

			public int incStep = 1;

			public int intStepMult = 10;

			public override int ValidateValue(int value)
			{
				if (WrappersManagerImpl.IsPatched(811))
				{
					return WrappersManagerImpl.GetPatch(811).__Gen_Wrap_24(this, value);
				}
				if (min != null)
				{
					value = Mathf.Max(value, min());
				}
				if (max != null)
				{
					value = Mathf.Min(value, max());
				}
				return value;
			}
		}

		public class UIntField : Field<uint>
		{
			public Func<uint> min;

			public Func<uint> max;

			public uint incStep = 1u;

			public uint intStepMult = 10u;

			public override uint ValidateValue(uint value)
			{
				if (WrappersManagerImpl.IsPatched(812))
				{
					return WrappersManagerImpl.GetPatch(812).__Gen_Wrap_279(this, value);
				}
				if (min != null)
				{
					value = (uint)Mathf.Max((int)value, (int)min());
				}
				if (max != null)
				{
					value = (uint)Mathf.Min((int)value, (int)max());
				}
				return value;
			}
		}

		public class FloatField : Field<float>
		{
			public Func<float> min;

			public Func<float> max;

			public float incStep = 0.1f;

			public float incStepMult = 10f;

			public int decimals = 3;

			public override float ValidateValue(float value)
			{
				if (WrappersManagerImpl.IsPatched(813))
				{
					return WrappersManagerImpl.GetPatch(813).__Gen_Wrap_219(this, value);
				}
				if (min != null)
				{
					value = Mathf.Max(value, min());
				}
				if (max != null)
				{
					value = Mathf.Min(value, max());
				}
				return value;
			}
		}

		public abstract class EnumField<T> : Field<T>
		{
			public GUIContent[] enumNames;

			private int[] m_EnumValues;

			private static Regex s_NicifyRegEx = new Regex("([a-z](?=[A-Z])|[A-Z](?=[A-Z][a-z]))", RegexOptions.Compiled);

			public int[] enumValues
			{
				get
				{
					return m_EnumValues;
				}
				set
				{
					if (value?.Distinct().Count() != value?.Count())
					{
						Debug.LogWarning(displayName + " - The values of the enum are duplicated, this might lead to a errors displaying the enum");
					}
					m_EnumValues = value;
				}
			}

			protected void AutoFillFromType(Type enumType)
			{
				if (enumType == null || !enumType.IsEnum)
				{
					throw new ArgumentException("enumType must not be null and it must be an Enum type");
				}
				List<GUIContent> value;
				using (ListPool<GUIContent>.Get(out value))
				{
					List<int> value2;
					using (ListPool<int>.Get(out value2))
					{
						foreach (FieldInfo item2 in from fieldInfo in enumType.GetFields(BindingFlags.Static | BindingFlags.Public)
							where !fieldInfo.IsDefined(typeof(ObsoleteAttribute)) && !fieldInfo.IsDefined(typeof(HideInInspector))
							select fieldInfo)
						{
							InspectorNameAttribute customAttribute = item2.GetCustomAttribute<InspectorNameAttribute>();
							GUIContent item = new GUIContent((customAttribute == null) ? s_NicifyRegEx.Replace(item2.Name, "$1 ") : customAttribute.displayName);
							value.Add(item);
							value2.Add((int)Enum.Parse(enumType, item2.Name));
						}
						enumNames = value.ToArray();
						enumValues = value2.ToArray();
					}
				}
			}
		}

		public class EnumField : EnumField<int>
		{
			internal int[] quickSeparators;

			private int[] m_Indexes;

			internal int[] indexes
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(814))
					{
						return WrappersManagerImpl.GetPatch(814).__Gen_Wrap_280(this);
					}
					return m_Indexes ?? (m_Indexes = Enumerable.Range(0, enumNames?.Length ?? 0).ToArray());
				}
			}

			public Func<int> getIndex { get; set; }

			public Action<int> setIndex { get; set; }

			public int currentIndex
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(815))
					{
						return WrappersManagerImpl.GetPatch(815).__Gen_Wrap_18(this);
					}
					return getIndex();
				}
				set
				{
					if (WrappersManagerImpl.IsPatched(817))
					{
						WrappersManagerImpl.GetPatch(817).__Gen_Wrap_53(this, value);
					}
					else
					{
						setIndex(value);
					}
				}
			}

			public Type autoEnum
			{
				set
				{
					if (WrappersManagerImpl.IsPatched(819))
					{
						WrappersManagerImpl.GetPatch(819).__Gen_Wrap_7(this, value);
						return;
					}
					AutoFillFromType(value);
					InitQuickSeparators();
				}
			}

			internal void InitQuickSeparators()
			{
				if (WrappersManagerImpl.IsPatched(820))
				{
					WrappersManagerImpl.GetPatch(820).__Gen_Wrap_12(this);
					return;
				}
				IEnumerable<string> source = enumNames.Select((GUIContent x) =>
				{
					string[] array = x.text.Split('/');
					return (array.Length == 1) ? "" : array[0];
				});
				quickSeparators = new int[source.Distinct().Count()];
				string text = null;
				int num = 0;
				int num2 = 0;
				for (; num < quickSeparators.Length; num++)
				{
					string text2 = source.ElementAt(num2);
					while (text == text2)
					{
						text2 = source.ElementAt(++num2);
					}
					text = text2;
					quickSeparators[num] = num2++;
				}
			}

			public override void SetValue(int value)
			{
				if (WrappersManagerImpl.IsPatched(824))
				{
					WrappersManagerImpl.GetPatch(824).__Gen_Wrap_53(this, value);
					return;
				}
				int num = ValidateValue(value);
				int num2 = Array.IndexOf(enumValues, num);
				if (currentIndex != num2 && !num.Equals(getter()))
				{
					setter(num);
					onValueChanged?.Invoke(this, num);
					if (num2 > -1)
					{
						currentIndex = num2;
					}
				}
			}
		}

		public class ObjectPopupField : Field<Object>
		{
			public Func<IEnumerable<Object>> getObjects { get; set; }
		}

		public class HistoryEnumField : EnumField
		{
			public Func<int>[] historyIndexGetter { get; set; }

			public int historyDepth
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(825))
					{
						return WrappersManagerImpl.GetPatch(825).__Gen_Wrap_18(this);
					}
					return historyIndexGetter?.Length ?? 0;
				}
			}

			public int GetHistoryValue(int historyIndex)
			{
				if (WrappersManagerImpl.IsPatched(827))
				{
					return WrappersManagerImpl.GetPatch(827).__Gen_Wrap_24(this, historyIndex);
				}
				return historyIndexGetter[historyIndex]();
			}
		}

		public class BitField : EnumField<Enum>
		{
			private Type m_EnumType;

			public Type enumType
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(828))
					{
						return WrappersManagerImpl.GetPatch(828).__Gen_Wrap_282(this);
					}
					return m_EnumType;
				}
				set
				{
					if (WrappersManagerImpl.IsPatched(829))
					{
						WrappersManagerImpl.GetPatch(829).__Gen_Wrap_7(this, value);
						return;
					}
					m_EnumType = value;
					AutoFillFromType(value);
				}
			}
		}

		public class ColorField : Field<Color>
		{
			public bool hdr;

			public bool showAlpha = true;

			public bool showPicker = true;

			public float incStep = 0.025f;

			public float incStepMult = 5f;

			public int decimals = 3;

			public override Color ValidateValue(Color value)
			{
				if (WrappersManagerImpl.IsPatched(830))
				{
					return WrappersManagerImpl.GetPatch(830).__Gen_Wrap_283(this, value);
				}
				if (!hdr)
				{
					value.r = Mathf.Clamp01(value.r);
					value.g = Mathf.Clamp01(value.g);
					value.b = Mathf.Clamp01(value.b);
					value.a = Mathf.Clamp01(value.a);
				}
				return value;
			}
		}

		public class Vector2Field : Field<Vector2>
		{
			public float incStep = 0.025f;

			public float incStepMult = 10f;

			public int decimals = 3;
		}

		public class Vector3Field : Field<Vector3>
		{
			public float incStep = 0.025f;

			public float incStepMult = 10f;

			public int decimals = 3;
		}

		public class Vector4Field : Field<Vector4>
		{
			public float incStep = 0.025f;

			public float incStepMult = 10f;

			public int decimals = 3;
		}

		public class ObjectField : Field<Object>
		{
			public Type type = typeof(Object);
		}

		public class ObjectListField : Field<Object[]>
		{
			public Type type = typeof(Object);
		}

		public class MessageBox : Widget
		{
			public enum Style
			{
				Info,
				Warning,
				Error
			}

			public Style style;
		}

		public class Panel : IContainer, IComparable<Panel>
		{
			public Flags flags { get; set; }

			public string displayName { get; set; }

			public int groupIndex { get; set; }

			public string queryPath
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(831))
					{
						return WrappersManagerImpl.GetPatch(831).__Gen_Wrap_70(this);
					}
					return displayName;
				}
			}

			public bool isEditorOnly
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(832))
					{
						return WrappersManagerImpl.GetPatch(832).__Gen_Wrap_17(this);
					}
					return (flags & Flags.EditorOnly) != 0;
				}
			}

			public bool isRuntimeOnly
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(833))
					{
						return WrappersManagerImpl.GetPatch(833).__Gen_Wrap_17(this);
					}
					return (flags & Flags.RuntimeOnly) != 0;
				}
			}

			public bool isInactiveInEditor
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(834))
					{
						return WrappersManagerImpl.GetPatch(834).__Gen_Wrap_17(this);
					}
					if (isRuntimeOnly)
					{
						return !Application.isPlaying;
					}
					return false;
				}
			}

			public bool editorForceUpdate
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(835))
					{
						return WrappersManagerImpl.GetPatch(835).__Gen_Wrap_17(this);
					}
					return (flags & Flags.EditorForceUpdate) != 0;
				}
			}

			public ObservableList<Widget> children { get; private set; }

			public event Action<Panel> onSetDirty = delegate
			{
			};

			public Panel()
			{
				children = new ObservableList<Widget>();
				children.ItemAdded += OnItemAdded;
				children.ItemRemoved += OnItemRemoved;
			}

			protected virtual void OnItemAdded(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e)
			{
				if (WrappersManagerImpl.IsPatched(836))
				{
					WrappersManagerImpl.GetPatch(836).__Gen_Wrap_21(this, sender, e);
					return;
				}
				if (e.item != null)
				{
					e.item.panel = this;
					e.item.parent = this;
				}
				SetDirty();
			}

			protected virtual void OnItemRemoved(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e)
			{
				if (WrappersManagerImpl.IsPatched(837))
				{
					WrappersManagerImpl.GetPatch(837).__Gen_Wrap_21(this, sender, e);
					return;
				}
				if (e.item != null)
				{
					e.item.panel = null;
					e.item.parent = null;
				}
				SetDirty();
			}

			public void SetDirty()
			{
				if (WrappersManagerImpl.IsPatched(785))
				{
					WrappersManagerImpl.GetPatch(785).__Gen_Wrap_12(this);
					return;
				}
				int count = children.Count;
				for (int i = 0; i < count; i++)
				{
					children[i].GenerateQueryPath();
				}
				onSetDirty(this);
			}

			public override int GetHashCode()
			{
				if (WrappersManagerImpl.IsPatched(838))
				{
					return WrappersManagerImpl.GetPatch(838).__Gen_Wrap_18(this);
				}
				int num = 17;
				num = num * 23 + displayName.GetHashCode();
				int count = children.Count;
				for (int i = 0; i < count; i++)
				{
					num = num * 23 + children[i].GetHashCode();
				}
				return num;
			}

			int IComparable<Panel>.CompareTo(Panel other)
			{
				if (WrappersManagerImpl.IsPatched(839))
				{
					return WrappersManagerImpl.GetPatch(839).__Gen_Wrap_106(this, other);
				}
				if (other != null)
				{
					return groupIndex.CompareTo(other.groupIndex);
				}
				return 1;
			}

			public int <>iFixBaseProxy_GetHashCode()
			{
				return base.GetHashCode();
			}
		}
	}
}
