using System.ComponentModel;
using ProtoBuf;

namespace Google.Protobuf.Reflection;

[ProtoContract]
public class FieldDescriptorProto : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public enum Type
	{
		[ProtoEnum(Name = "TYPE_DOUBLE")]
		TypeDouble = 1,
		[ProtoEnum(Name = "TYPE_FLOAT")]
		TypeFloat,
		[ProtoEnum(Name = "TYPE_INT64")]
		TypeInt64,
		[ProtoEnum(Name = "TYPE_UINT64")]
		TypeUint64,
		[ProtoEnum(Name = "TYPE_INT32")]
		TypeInt32,
		[ProtoEnum(Name = "TYPE_FIXED64")]
		TypeFixed64,
		[ProtoEnum(Name = "TYPE_FIXED32")]
		TypeFixed32,
		[ProtoEnum(Name = "TYPE_BOOL")]
		TypeBool,
		[ProtoEnum(Name = "TYPE_STRING")]
		TypeString,
		[ProtoEnum(Name = "TYPE_GROUP")]
		TypeGroup,
		[ProtoEnum(Name = "TYPE_MESSAGE")]
		TypeMessage,
		[ProtoEnum(Name = "TYPE_BYTES")]
		TypeBytes,
		[ProtoEnum(Name = "TYPE_UINT32")]
		TypeUint32,
		[ProtoEnum(Name = "TYPE_ENUM")]
		TypeEnum,
		[ProtoEnum(Name = "TYPE_SFIXED32")]
		TypeSfixed32,
		[ProtoEnum(Name = "TYPE_SFIXED64")]
		TypeSfixed64,
		[ProtoEnum(Name = "TYPE_SINT32")]
		TypeSint32,
		[ProtoEnum(Name = "TYPE_SINT64")]
		TypeSint64
	}

	[ProtoContract]
	public enum Label
	{
		[ProtoEnum(Name = "LABEL_OPTIONAL")]
		LabelOptional = 1,
		[ProtoEnum(Name = "LABEL_REQUIRED")]
		LabelRequired,
		[ProtoEnum(Name = "LABEL_REPEATED")]
		LabelRepeated
	}

	private IExtension __pbn__extensionData;

	private string __pbn__name;

	private int? __pbn__number;

	private Label? __pbn__label;

	private Type? __pbn__type;

	private string __pbn__typeName;

	private string __pbn__extendee;

	private string __pbn__defaultValue;

	private int? __pbn__oneofIndex;

	private string __pbn__jsonName;

	[ProtoMember(1, Name = "name")]
	[DefaultValue("")]
	public string name
	{
		get
		{
			return __pbn__name ?? "";
		}
		set
		{
			__pbn__name = value;
		}
	}

	[ProtoMember(3, Name = "number")]
	public int number
	{
		get
		{
			return __pbn__number.GetValueOrDefault();
		}
		set
		{
			__pbn__number = value;
		}
	}

	[ProtoMember(4)]
	[DefaultValue(Label.LabelOptional)]
	public Label label
	{
		get
		{
			return __pbn__label ?? Label.LabelOptional;
		}
		set
		{
			__pbn__label = value;
		}
	}

	[ProtoMember(5)]
	[DefaultValue(Type.TypeDouble)]
	public Type type
	{
		get
		{
			return __pbn__type ?? Type.TypeDouble;
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(6, Name = "type_name")]
	[DefaultValue("")]
	public string typeName
	{
		get
		{
			return __pbn__typeName ?? "";
		}
		set
		{
			__pbn__typeName = value;
		}
	}

	[ProtoMember(2, Name = "extendee")]
	[DefaultValue("")]
	public string extendee
	{
		get
		{
			return __pbn__extendee ?? "";
		}
		set
		{
			__pbn__extendee = value;
		}
	}

	[ProtoMember(7, Name = "default_value")]
	[DefaultValue("")]
	public string defaultValue
	{
		get
		{
			return __pbn__defaultValue ?? "";
		}
		set
		{
			__pbn__defaultValue = value;
		}
	}

	[ProtoMember(9, Name = "oneof_index")]
	public int oneofIndex
	{
		get
		{
			return __pbn__oneofIndex.GetValueOrDefault();
		}
		set
		{
			__pbn__oneofIndex = value;
		}
	}

	[ProtoMember(10, Name = "json_name")]
	[DefaultValue("")]
	public string jsonName
	{
		get
		{
			return __pbn__jsonName ?? "";
		}
		set
		{
			__pbn__jsonName = value;
		}
	}

	[ProtoMember(8, Name = "options")]
	public FieldOptions options { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetName(string name)
	{
		if (!ProtoPoolBase.CheckDefault(name))
		{
			this.name = name;
		}
	}

	public bool ShouldSerializeName()
	{
		return __pbn__name != null;
	}

	public void ResetName()
	{
		__pbn__name = null;
	}

	public void SetNumber(int number)
	{
		if (!ProtoPoolBase.CheckDefault(number))
		{
			this.number = number;
		}
	}

	public bool ShouldSerializeNumber()
	{
		return __pbn__number.HasValue;
	}

	public void ResetNumber()
	{
		__pbn__number = null;
	}

	public void SetLabel(Label label)
	{
		if (!ProtoPoolBase.CheckDefault(in label))
		{
			this.label = label;
		}
	}

	public bool ShouldSerializeLabel()
	{
		return __pbn__label.HasValue;
	}

	public void ResetLabel()
	{
		__pbn__label = null;
	}

	public void SetType(Type type)
	{
		if (!ProtoPoolBase.CheckDefault(in type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetTypeName(string typeName)
	{
		if (!ProtoPoolBase.CheckDefault(typeName))
		{
			this.typeName = typeName;
		}
	}

	public bool ShouldSerializeTypeName()
	{
		return __pbn__typeName != null;
	}

	public void ResetTypeName()
	{
		__pbn__typeName = null;
	}

	public void SetExtendee(string extendee)
	{
		if (!ProtoPoolBase.CheckDefault(extendee))
		{
			this.extendee = extendee;
		}
	}

	public bool ShouldSerializeExtendee()
	{
		return __pbn__extendee != null;
	}

	public void ResetExtendee()
	{
		__pbn__extendee = null;
	}

	public void SetDefaultValue(string defaultValue)
	{
		if (!ProtoPoolBase.CheckDefault(defaultValue))
		{
			this.defaultValue = defaultValue;
		}
	}

	public bool ShouldSerializeDefaultValue()
	{
		return __pbn__defaultValue != null;
	}

	public void ResetDefaultValue()
	{
		__pbn__defaultValue = null;
	}

	public void SetOneofIndex(int oneofIndex)
	{
		if (!ProtoPoolBase.CheckDefault(oneofIndex))
		{
			this.oneofIndex = oneofIndex;
		}
	}

	public bool ShouldSerializeOneofIndex()
	{
		return __pbn__oneofIndex.HasValue;
	}

	public void ResetOneofIndex()
	{
		__pbn__oneofIndex = null;
	}

	public void SetJsonName(string jsonName)
	{
		if (!ProtoPoolBase.CheckDefault(jsonName))
		{
			this.jsonName = jsonName;
		}
	}

	public bool ShouldSerializeJsonName()
	{
		return __pbn__jsonName != null;
	}

	public void ResetJsonName()
	{
		__pbn__jsonName = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetName();
		ResetNumber();
		ResetLabel();
		ResetType();
		ResetTypeName();
		ResetExtendee();
		ResetDefaultValue();
		ResetOneofIndex();
		ResetJsonName();
		if (options != null)
		{
			ProtoFactory.Recycle(options);
			options = null;
		}
	}
}
