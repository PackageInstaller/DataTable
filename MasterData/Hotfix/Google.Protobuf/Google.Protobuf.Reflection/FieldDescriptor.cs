using System;
using System.Collections.Generic;
using System.Reflection;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

public sealed class FieldDescriptor : DescriptorBase, IComparable<FieldDescriptor>
{
	private EnumDescriptor enumType;

	private MessageDescriptor extendeeType;

	private MessageDescriptor messageType;

	private FieldType fieldType;

	private IFieldAccessor accessor;

	public MessageDescriptor ContainingType { get; }

	public OneofDescriptor ContainingOneof { get; }

	public OneofDescriptor RealContainingOneof
	{
		get
		{
			OneofDescriptor containingOneof = ContainingOneof;
			if (containingOneof == null || containingOneof.IsSynthetic)
			{
				return null;
			}
			return ContainingOneof;
		}
	}

	public string JsonName { get; }

	public string PropertyName { get; }

	public bool HasPresence
	{
		get
		{
			if (Extension == null)
			{
				if (!IsRepeated)
				{
					if (!IsMap)
					{
						if (FieldType != FieldType.Message)
						{
							if (ContainingOneof == null)
							{
								return File.Syntax == Syntax.Proto2;
							}
							return true;
						}
						return true;
					}
					return false;
				}
				return false;
			}
			return !Extension.IsRepeated;
		}
	}

	internal FieldDescriptorProto Proto { get; }

	public Extension Extension { get; }

	public override string Name => Proto.Name;

	public IFieldAccessor Accessor => accessor;

	public bool IsRepeated => Proto.Label == FieldDescriptorProto.Types.Label.Repeated;

	public bool IsRequired => Proto.Label == FieldDescriptorProto.Types.Label.Required;

	public bool IsMap
	{
		get
		{
			if (fieldType == FieldType.Message && messageType.Proto.Options != null)
			{
				return messageType.Proto.Options.MapEntry;
			}
			return false;
		}
	}

	public bool IsPacked
	{
		get
		{
			if (File.Syntax != Syntax.Proto3)
			{
				return Proto.Options?.Packed ?? false;
			}
			if (Proto.Options != null && Proto.Options.HasPacked)
			{
				return Proto.Options.Packed;
			}
			return true;
		}
	}

	public bool IsExtension => Proto.HasExtendee;

	public FieldType FieldType => fieldType;

	public int FieldNumber => Proto.Number;

	public EnumDescriptor EnumType
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (fieldType != FieldType.Enum)
			{
				throw new InvalidOperationException("EnumType is only valid for enum fields.");
			}
			return enumType;
		}
	}

	public MessageDescriptor MessageType
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (fieldType != FieldType.Message && fieldType != FieldType.Group)
			{
				throw new InvalidOperationException("MessageType is only valid for message or group fields.");
			}
			return messageType;
		}
	}

	public MessageDescriptor ExtendeeType
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			if (!Proto.HasExtendee)
			{
				throw new InvalidOperationException("ExtendeeType is only valid for extension fields.");
			}
			return extendeeType;
		}
	}

	[Obsolete("CustomOptions are obsolete. Use the GetOptions() method.")]
	public CustomOptions CustomOptions => new CustomOptions((IDictionary<int, IExtensionValue>)(object)Proto.Options?._extensions?.ValuesByNumber);

	public FieldDescriptorProto ToProto()
	{
		return Proto.Clone();
	}

	internal FieldDescriptor(FieldDescriptorProto proto, FileDescriptor file, MessageDescriptor parent, int index, string propertyName, Extension extension)
		: base(file, file.ComputeFullName(parent, proto.Name), index)
	{
		Proto = proto;
		if (proto.Type != 0)
		{
			fieldType = GetFieldTypeFromProtoType(proto.Type);
		}
		if (FieldNumber <= 0)
		{
			throw new DescriptorValidationException(this, "Field numbers must be positive integers.");
		}
		ContainingType = parent;
		if (proto.HasOneofIndex)
		{
			if (proto.OneofIndex < 0 || proto.OneofIndex >= parent.Proto.OneofDecl.Count)
			{
				throw new DescriptorValidationException(this, String.Concat("FieldDescriptorProto.oneof_index is out of range for type ", parent.Name));
			}
			ContainingOneof = parent.Oneofs[proto.OneofIndex];
		}
		file.DescriptorPool.AddSymbol(this);
		PropertyName = propertyName;
		Extension = extension;
		JsonName = ((Proto.JsonName == "") ? JsonFormatter.ToJsonName(Proto.Name) : Proto.JsonName);
	}

	private static FieldType GetFieldTypeFromProtoType(FieldDescriptorProto.Types.Type type)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		return type switch
		{
			FieldDescriptorProto.Types.Type.Double => FieldType.Double, 
			FieldDescriptorProto.Types.Type.Float => FieldType.Float, 
			FieldDescriptorProto.Types.Type.Int64 => FieldType.Int64, 
			FieldDescriptorProto.Types.Type.Uint64 => FieldType.UInt64, 
			FieldDescriptorProto.Types.Type.Int32 => FieldType.Int32, 
			FieldDescriptorProto.Types.Type.Fixed64 => FieldType.Fixed64, 
			FieldDescriptorProto.Types.Type.Fixed32 => FieldType.Fixed32, 
			FieldDescriptorProto.Types.Type.Bool => FieldType.Bool, 
			FieldDescriptorProto.Types.Type.String => FieldType.String, 
			FieldDescriptorProto.Types.Type.Group => FieldType.Group, 
			FieldDescriptorProto.Types.Type.Message => FieldType.Message, 
			FieldDescriptorProto.Types.Type.Bytes => FieldType.Bytes, 
			FieldDescriptorProto.Types.Type.Uint32 => FieldType.UInt32, 
			FieldDescriptorProto.Types.Type.Enum => FieldType.Enum, 
			FieldDescriptorProto.Types.Type.Sfixed32 => FieldType.SFixed32, 
			FieldDescriptorProto.Types.Type.Sfixed64 => FieldType.SFixed64, 
			FieldDescriptorProto.Types.Type.Sint32 => FieldType.SInt32, 
			FieldDescriptorProto.Types.Type.Sint64 => FieldType.SInt64, 
			_ => throw new ArgumentException("Invalid type specified"), 
		};
	}

	public int CompareTo(FieldDescriptor other)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (other.ContainingType != ContainingType)
		{
			throw new ArgumentException("FieldDescriptors can only be compared to other FieldDescriptors for fields of the same message type.");
		}
		return FieldNumber - other.FieldNumber;
	}

	public FieldOptions GetOptions()
	{
		return Proto.Options?.Clone();
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public T GetOption<T>(Extension<FieldOptions, T> extension)
	{
		T extension2 = Proto.Options.GetExtension(extension);
		if (!(extension2 is IDeepCloneable<T>))
		{
			return extension2;
		}
		return (extension2 as IDeepCloneable<T>).Clone();
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public RepeatedField<T> GetOption<T>(RepeatedExtension<FieldOptions, T> extension)
	{
		return Proto.Options.GetExtension(extension).Clone();
	}

	internal void CrossLink()
	{
		if (Proto.HasTypeName)
		{
			IDescriptor descriptor = File.DescriptorPool.LookupSymbol(Proto.TypeName, this);
			if (Proto.HasType)
			{
				if (descriptor is MessageDescriptor)
				{
					fieldType = FieldType.Message;
				}
				else
				{
					if (!(descriptor is EnumDescriptor))
					{
						throw new DescriptorValidationException(this, String.Concat("\"", Proto.TypeName, "\" is not a type."));
					}
					fieldType = FieldType.Enum;
				}
			}
			if (fieldType == FieldType.Message || fieldType == FieldType.Group)
			{
				if (!(descriptor is MessageDescriptor))
				{
					throw new DescriptorValidationException(this, String.Concat("\"", Proto.TypeName, "\" is not a message type."));
				}
				messageType = (MessageDescriptor)descriptor;
				if (Proto.HasDefaultValue)
				{
					throw new DescriptorValidationException(this, "Messages can't have default values.");
				}
			}
			else
			{
				if (fieldType != FieldType.Enum)
				{
					throw new DescriptorValidationException(this, "Field with primitive type has type_name.");
				}
				if (!(descriptor is EnumDescriptor))
				{
					throw new DescriptorValidationException(this, String.Concat("\"", Proto.TypeName, "\" is not an enum type."));
				}
				enumType = (EnumDescriptor)descriptor;
			}
		}
		else if (fieldType == FieldType.Message || fieldType == FieldType.Enum)
		{
			throw new DescriptorValidationException(this, "Field with message or enum type missing type_name.");
		}
		if (Proto.HasExtendee)
		{
			extendeeType = File.DescriptorPool.LookupSymbol(Proto.Extendee, this) as MessageDescriptor;
		}
		File.DescriptorPool.AddFieldByNumber(this);
		if (ContainingType != null && ContainingType.Proto.Options != null && ContainingType.Proto.Options.MessageSetWireFormat)
		{
			throw new DescriptorValidationException(this, "MessageSet format is not supported.");
		}
		accessor = CreateAccessor();
	}

	private IFieldAccessor CreateAccessor()
	{
		if (Extension != null)
		{
			return new ExtensionAccessor(this);
		}
		if (PropertyName == null)
		{
			return null;
		}
		PropertyInfo property = ContainingType.ClrType.GetProperty(PropertyName);
		if (property == (PropertyInfo)null)
		{
			throw new DescriptorValidationException(this, String.Format("Property {0} not found in {1}", (object)PropertyName, (object)ContainingType.ClrType));
		}
		if (!IsMap)
		{
			if (!IsRepeated)
			{
				return new SingleFieldAccessor(ContainingType.ClrType, property, this);
			}
			return new RepeatedFieldAccessor(property, this);
		}
		return new MapFieldAccessor(property, this);
	}
}
