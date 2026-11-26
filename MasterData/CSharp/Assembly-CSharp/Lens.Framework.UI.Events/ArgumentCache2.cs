using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Framework.UI.Events;

[Serializable]
public class ArgumentCache2 : ISerializationCallbackReceiver
{
	[FormerlySerializedAs("objectArgument")]
	[SerializeField]
	private UnityEngine.Object m_ObjectArgument;

	[SerializeField]
	[FormerlySerializedAs("objectArgumentAssemblyTypeName")]
	private string m_ObjectArgumentAssemblyTypeName;

	[FormerlySerializedAs("intArgument")]
	[SerializeField]
	private int m_IntArgument;

	[FormerlySerializedAs("floatArgument")]
	[SerializeField]
	private float m_FloatArgument;

	[SerializeField]
	[FormerlySerializedAs("stringArgument")]
	private string m_StringArgument;

	[SerializeField]
	private bool m_BoolArgument;

	[SerializeField]
	[FormerlySerializedAs("enumArgument")]
	private Enum m_EnumArgument;

	[SerializeField]
	[FormerlySerializedAs("vector2Argument")]
	private Vector2 m_Vector2Argument;

	[SerializeField]
	[FormerlySerializedAs("vector2IntArgument")]
	private Vector2Int m_Vector2IntArgument;

	[SerializeField]
	[FormerlySerializedAs("vector3Argument")]
	private Vector3 m_Vector3Argument;

	[SerializeField]
	[FormerlySerializedAs("vector3IntArgument")]
	private Vector3Int m_Vector3IntArgument;

	[SerializeField]
	[FormerlySerializedAs("vector4Argument")]
	private Vector4 m_Vector4Argument;

	[SerializeField]
	[FormerlySerializedAs("layerMaskArgument")]
	private LayerMask m_LayerMaskArgument;

	[SerializeField]
	[FormerlySerializedAs("colorArgument")]
	private Color m_ColorArgument;

	public UnityEngine.Object unityObjectArgument
	{
		get
		{
			return m_ObjectArgument;
		}
		set
		{
			m_ObjectArgument = value;
			m_ObjectArgumentAssemblyTypeName = ((value == null) ? string.Empty : value.GetType().AssemblyQualifiedName);
		}
	}

	public string unityObjectArgumentAssemblyTypeName => m_ObjectArgumentAssemblyTypeName;

	public int intArgument
	{
		get
		{
			return m_IntArgument;
		}
		set
		{
			m_IntArgument = value;
			m_ObjectArgumentAssemblyTypeName = typeof(int).AssemblyQualifiedName;
		}
	}

	public float floatArgument
	{
		get
		{
			return m_FloatArgument;
		}
		set
		{
			m_FloatArgument = value;
			m_ObjectArgumentAssemblyTypeName = typeof(float).AssemblyQualifiedName;
		}
	}

	public string stringArgument
	{
		get
		{
			return m_StringArgument;
		}
		set
		{
			m_StringArgument = value;
			m_ObjectArgumentAssemblyTypeName = typeof(string).AssemblyQualifiedName;
		}
	}

	public bool boolArgument
	{
		get
		{
			return m_BoolArgument;
		}
		set
		{
			m_BoolArgument = value;
			m_ObjectArgumentAssemblyTypeName = typeof(bool).AssemblyQualifiedName;
		}
	}

	public Enum enumArgument
	{
		get
		{
			return m_EnumArgument;
		}
		set
		{
			m_EnumArgument = value;
			m_ObjectArgumentAssemblyTypeName = ((value == null) ? string.Empty : value.GetType().AssemblyQualifiedName);
		}
	}

	public Vector2 vector2Argument
	{
		get
		{
			return m_Vector2Argument;
		}
		set
		{
			m_Vector2Argument = value;
			m_ObjectArgumentAssemblyTypeName = typeof(Vector2).AssemblyQualifiedName;
		}
	}

	public Vector2Int vector2IntArgument
	{
		get
		{
			return m_Vector2IntArgument;
		}
		set
		{
			m_Vector2IntArgument = value;
			m_ObjectArgumentAssemblyTypeName = typeof(Vector2Int).AssemblyQualifiedName;
		}
	}

	public Vector3 vector3Argument
	{
		get
		{
			return m_Vector3Argument;
		}
		set
		{
			m_Vector3Argument = value;
			m_ObjectArgumentAssemblyTypeName = typeof(Vector3).AssemblyQualifiedName;
		}
	}

	public Vector3Int vector3IntArgument
	{
		get
		{
			return m_Vector3IntArgument;
		}
		set
		{
			m_Vector3IntArgument = value;
			m_ObjectArgumentAssemblyTypeName = typeof(Vector3Int).AssemblyQualifiedName;
		}
	}

	public Vector4 vector4Argument
	{
		get
		{
			return m_Vector4Argument;
		}
		set
		{
			m_Vector4Argument = value;
			m_ObjectArgumentAssemblyTypeName = typeof(Vector4).AssemblyQualifiedName;
		}
	}

	public LayerMask layerMaskArgument
	{
		get
		{
			return m_LayerMaskArgument;
		}
		set
		{
			m_LayerMaskArgument = value;
			m_ObjectArgumentAssemblyTypeName = typeof(LayerMask).AssemblyQualifiedName;
		}
	}

	public Color colorArgument
	{
		get
		{
			return m_ColorArgument;
		}
		set
		{
			m_ColorArgument = value;
			m_ObjectArgumentAssemblyTypeName = typeof(Color).AssemblyQualifiedName;
		}
	}

	public void OnBeforeSerialize()
	{
		m_ObjectArgumentAssemblyTypeName = UnityEventTools.TidyAssemblyTypeName(m_ObjectArgumentAssemblyTypeName);
	}

	public void OnAfterDeserialize()
	{
		m_ObjectArgumentAssemblyTypeName = UnityEventTools.TidyAssemblyTypeName(m_ObjectArgumentAssemblyTypeName);
	}
}
