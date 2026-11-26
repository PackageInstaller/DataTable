using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Framework.UI;

public class LStatusCtrl : MonoBehaviour
{
	[Serializable]
	public class Status
	{
		[SerializeField]
		public string name;

		[SerializeField]
		private List<StatusControl> m_controls;

		public string Name
		{
			get
			{
				return name;
			}
			set
			{
				name = value;
			}
		}

		public List<StatusControl> Controls
		{
			get
			{
				if (m_controls == null)
				{
					m_controls = new List<StatusControl>();
				}
				return m_controls;
			}
		}

		public void OnChangeStatus(BindDataComponent bind)
		{
			foreach (StatusControl control in m_controls)
			{
				control.SetValue(bind);
			}
		}
	}

	[Serializable]
	public class StatusControl : ISerializationCallbackReceiver
	{
		private class TypeDescriptor
		{
			public string TypeName;

			public int ValueLength;

			public Action<StatusControl, BindDataComponent> Apply;
		}

		public const byte TYPE_INT = 1;

		public const byte TYPE_FLOAT = 2;

		public const byte TYPE_LANG = 4;

		public const byte TYPE_BOOLEAN = 5;

		public const byte TYPE_VECTOR2 = 6;

		public const byte TYPE_VECTOR3 = 7;

		public const byte TYPE_COLOR = 8;

		public const byte TYPE_SIZE = 9;

		public const byte TYPE_GRADIENT = 10;

		private static readonly Dictionary<byte, TypeDescriptor> s_registry = new Dictionary<byte, TypeDescriptor>
		{
			{
				1,
				new TypeDescriptor
				{
					TypeName = "Int",
					ValueLength = 1,
					Apply = (StatusControl c, BindDataComponent b) =>
					{
						b.SetInt(c.key, (int)c.values[0]);
					}
				}
			},
			{
				2,
				new TypeDescriptor
				{
					TypeName = "Float",
					ValueLength = 1,
					Apply = (StatusControl c, BindDataComponent b) =>
					{
						b.SetFloat(c.key, c.values[0]);
					}
				}
			},
			{
				4,
				new TypeDescriptor
				{
					TypeName = "String",
					ValueLength = 0,
					Apply = (StatusControl c, BindDataComponent b) =>
					{
						b.SetString(c.key, TDWordsTable.Get(c.valueString));
					}
				}
			},
			{
				5,
				new TypeDescriptor
				{
					TypeName = "Bool",
					ValueLength = 1,
					Apply = (StatusControl c, BindDataComponent b) =>
					{
						b.SetBool(c.key, c.values[0] > 0f);
					}
				}
			},
			{
				6,
				new TypeDescriptor
				{
					TypeName = "Vector2",
					ValueLength = 2,
					Apply = (StatusControl c, BindDataComponent b) =>
					{
						b.SetVector2(c.key, new Vector2(c.values[0], c.values[1]));
					}
				}
			},
			{
				7,
				new TypeDescriptor
				{
					TypeName = "Vector3",
					ValueLength = 3,
					Apply = (StatusControl c, BindDataComponent b) =>
					{
						b.SetVector3(c.key, new Vector3(c.values[0], c.values[1], c.values[2]));
					}
				}
			},
			{
				8,
				new TypeDescriptor
				{
					TypeName = "Color",
					ValueLength = 4,
					Apply = (StatusControl c, BindDataComponent b) =>
					{
						b.SetColor(c.key, new Color(c.values[0], c.values[1], c.values[2], c.values[3]));
					}
				}
			},
			{
				9,
				new TypeDescriptor
				{
					TypeName = "Size",
					ValueLength = 2,
					Apply = (StatusControl c, BindDataComponent b) =>
					{
						RectTransform component = b.GetComponent<RectTransform>(c.key);
						if (component != null)
						{
							component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, c.values[0]);
							component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, c.values[1]);
						}
					}
				}
			},
			{
				10,
				new TypeDescriptor
				{
					TypeName = "Gradient",
					ValueLength = 16,
					Apply = (StatusControl c, BindDataComponent b) =>
					{
						c.ApplyGradientColors(b);
					}
				}
			}
		};

		[SerializeField]
		public string key;

		[SerializeField]
		public byte type;

		[SerializeField]
		public string valueString;

		[SerializeField]
		public float[] values;

		[SerializeField]
		[HideInInspector]
		private Vector4 valueFloat4;

		[SerializeField]
		[HideInInspector]
		private Vector4[] valueFloat4Array;

		[NonSerialized]
		private Color[] m_gradientColorCache;

		public StatusControl(byte type)
		{
			this.type = type;
			if (!s_registry.TryGetValue(type, out var value) || value.ValueLength <= 0)
			{
				return;
			}
			values = new float[value.ValueLength];
			if (type == 8)
			{
				values[3] = 1f;
			}
			if (type == 10)
			{
				for (int i = 0; i < 4; i++)
				{
					values[i * 4 + 3] = 1f;
				}
			}
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			if ((values != null && values.Length != 0) || !s_registry.TryGetValue(type, out var value) || value.ValueLength == 0)
			{
				return;
			}
			values = new float[value.ValueLength];
			if (type != 10)
			{
				if (value.ValueLength >= 1)
				{
					values[0] = valueFloat4.x;
				}
				if (value.ValueLength >= 2)
				{
					values[1] = valueFloat4.y;
				}
				if (value.ValueLength >= 3)
				{
					values[2] = valueFloat4.z;
				}
				if (value.ValueLength >= 4)
				{
					values[3] = valueFloat4.w;
				}
			}
			else if (valueFloat4Array != null)
			{
				int num = Mathf.Min(valueFloat4Array.Length, 4);
				for (int i = 0; i < num; i++)
				{
					values[i * 4] = valueFloat4Array[i].x;
					values[i * 4 + 1] = valueFloat4Array[i].y;
					values[i * 4 + 2] = valueFloat4Array[i].z;
					values[i * 4 + 3] = valueFloat4Array[i].w;
				}
			}
		}

		public void SetValue(BindDataComponent bind)
		{
			if (s_registry.TryGetValue(type, out var value))
			{
				value.Apply?.Invoke(this, bind);
			}
		}

		private void ApplyGradientColors(BindDataComponent bind)
		{
			if (m_gradientColorCache == null)
			{
				m_gradientColorCache = new Color[4];
			}
			for (int i = 0; i < 4; i++)
			{
				m_gradientColorCache[i] = new Color(values[i * 4], values[i * 4 + 1], values[i * 4 + 2], values[i * 4 + 3]);
			}
			bind.SetColors(key, m_gradientColorCache);
		}

		public static bool GetTypeCode(string typeName, out byte typeCode)
		{
			foreach (KeyValuePair<byte, TypeDescriptor> item in s_registry)
			{
				if (item.Value.TypeName == typeName)
				{
					typeCode = item.Key;
					return true;
				}
			}
			typeCode = 0;
			return false;
		}

		public static string[] GetTypeNames()
		{
			int num = 0;
			string[] array = new string[s_registry.Count];
			foreach (KeyValuePair<byte, TypeDescriptor> item in s_registry)
			{
				array[num++] = item.Value.TypeName;
			}
			return array;
		}

		public StatusControl Clone()
		{
			StatusControl statusControl = new StatusControl(type)
			{
				key = key,
				valueString = valueString
			};
			if (values != null)
			{
				statusControl.values = new float[values.Length];
				Array.Copy(values, statusControl.values, values.Length);
			}
			return statusControl;
		}
	}

	[SerializeField]
	private int curSelected;

	[SerializeField]
	private int max;

	[SerializeField]
	private UIBinding uiBinding;

	private BindDataComponent bind;

	[SerializeField]
	private List<Status> status;

	public int CurSelected => curSelected;

	public List<Status> Statuses
	{
		get
		{
			if (status == null)
			{
				status = new List<Status>();
			}
			return status;
		}
	}

	private void OnChangeStatus()
	{
		if (bind != null)
		{
			Statuses.get_Item(CurSelected).OnChangeStatus(bind);
		}
	}

	public void Bind(BindDataComponent bind)
	{
		this.bind = bind;
		OnChangeStatus();
	}

	private void EnsureBind()
	{
		if (bind == null && uiBinding != null)
		{
			bind = new BindDataComponent();
			bind.Initialize(uiBinding.gameObject);
		}
	}

	public void ChangeStatus(int index)
	{
		if (index >= 0 && index < Statuses.Count)
		{
			curSelected = index;
			EnsureBind();
			OnChangeStatus();
		}
	}

	public void ChangeNextStatus()
	{
		ChangeStatus((curSelected + 1) % Statuses.Count);
	}

	public void changeStatusByName(string name)
	{
		for (int i = 0; i < Statuses.Count; i++)
		{
			if (Statuses.get_Item(i).name == name)
			{
				ChangeStatus(i);
				break;
			}
		}
	}

	public void AddStatus()
	{
		Status status = new Status();
		if (Statuses.Count > 0)
		{
			for (int i = 0; i < Statuses.get_Item(0).Controls.Count; i++)
			{
				status.Controls.Add(Statuses.get_Item(0).Controls.get_Item(i).Clone());
			}
		}
		Statuses.Add(status);
	}

	public void RemoveStatus(int index)
	{
		Statuses.RemoveAt(index);
	}

	public void AddValue(string type)
	{
		if (StatusControl.GetTypeCode(type, out var typeCode))
		{
			Statuses.get_Item(curSelected).Controls.Add(new StatusControl(typeCode));
		}
	}
}
