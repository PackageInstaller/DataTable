using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

public sealed class MessageDescriptor : DescriptorBase
{
	public sealed class FieldCollection : Object
	{
		private readonly MessageDescriptor messageDescriptor;

		public FieldDescriptor this[int number]
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				return messageDescriptor.FindFieldByNumber(number) ?? throw new KeyNotFoundException("No such field number");
			}
		}

		public FieldDescriptor this[string name]
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				return messageDescriptor.FindFieldByName(name) ?? throw new KeyNotFoundException("No such field name");
			}
		}

		internal FieldCollection(MessageDescriptor messageDescriptor)
		{
			this.messageDescriptor = messageDescriptor;
		}

		public IList<FieldDescriptor> InDeclarationOrder()
		{
			return messageDescriptor.fieldsInDeclarationOrder;
		}

		public IList<FieldDescriptor> InFieldNumberOrder()
		{
			return messageDescriptor.fieldsInNumberOrder;
		}

		internal IDictionary<string, FieldDescriptor> ByJsonName()
		{
			return messageDescriptor.jsonFieldMap;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0 : Object
	{
		public FileDescriptor file;

		public MessageDescriptor _003C_003E4__this;

		public GeneratedClrTypeInfo generatedCodeInfo;

		public _003C_003Ec__DisplayClass5_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		internal OneofDescriptor _003C_002Ector_003Eb__0(OneofDescriptorProto oneof, int index)
		{
			FileDescriptor fileDescriptor = file;
			MessageDescriptor parent = _003C_003E4__this;
			GeneratedClrTypeInfo generatedClrTypeInfo = generatedCodeInfo;
			return new OneofDescriptor(oneof, fileDescriptor, parent, index, (generatedClrTypeInfo != null) ? generatedClrTypeInfo.OneofNames[index] : null);
		}

		internal MessageDescriptor _003C_002Ector_003Eb__1(DescriptorProto type, int index)
		{
			FileDescriptor fileDescriptor = file;
			MessageDescriptor parent = _003C_003E4__this;
			GeneratedClrTypeInfo generatedClrTypeInfo = generatedCodeInfo;
			return new MessageDescriptor(type, fileDescriptor, parent, index, (generatedClrTypeInfo != null) ? generatedClrTypeInfo.NestedTypes[index] : null);
		}

		internal EnumDescriptor _003C_002Ector_003Eb__2(EnumDescriptorProto type, int index)
		{
			FileDescriptor fileDescriptor = file;
			MessageDescriptor parent = _003C_003E4__this;
			GeneratedClrTypeInfo generatedClrTypeInfo = generatedCodeInfo;
			return new EnumDescriptor(type, fileDescriptor, parent, index, (generatedClrTypeInfo != null) ? generatedClrTypeInfo.NestedEnums[index] : null);
		}

		internal FieldDescriptor _003C_002Ector_003Eb__3(FieldDescriptorProto field, int index)
		{
			FileDescriptor fileDescriptor = file;
			MessageDescriptor parent = _003C_003E4__this;
			GeneratedClrTypeInfo generatedClrTypeInfo = generatedCodeInfo;
			return new FieldDescriptor(field, fileDescriptor, parent, index, (generatedClrTypeInfo != null) ? generatedClrTypeInfo.PropertyNames[index] : null, null);
		}
	}

	private static readonly HashSet<string> WellKnownTypeNames;

	private readonly IList<FieldDescriptor> fieldsInDeclarationOrder;

	private readonly IList<FieldDescriptor> fieldsInNumberOrder;

	private readonly IDictionary<string, FieldDescriptor> jsonFieldMap;

	private Func<IMessage, bool> extensionSetIsInitialized;

	public override string Name => Proto.Name;

	internal DescriptorProto Proto { get; }

	[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicMethods | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.NonPublicProperties)]
	public Type ClrType { get; }

	public MessageParser Parser { get; }

	internal bool IsWellKnownType
	{
		get
		{
			if (File.Package == "google.protobuf")
			{
				return WellKnownTypeNames.Contains(File.Name);
			}
			return false;
		}
	}

	internal bool IsWrapperType
	{
		get
		{
			if (File.Package == "google.protobuf")
			{
				return File.Name == "google/protobuf/wrappers.proto";
			}
			return false;
		}
	}

	public MessageDescriptor ContainingType { get; }

	public FieldCollection Fields { get; }

	public ExtensionCollection Extensions { get; }

	public IList<MessageDescriptor> NestedTypes { get; }

	public IList<EnumDescriptor> EnumTypes { get; }

	public IList<OneofDescriptor> Oneofs { get; }

	public int RealOneofCount { get; }

	[Obsolete("CustomOptions are obsolete. Use the GetOptions() method.")]
	public CustomOptions CustomOptions => new CustomOptions((IDictionary<int, IExtensionValue>)(object)Proto.Options?._extensions?.ValuesByNumber);

	internal MessageDescriptor(DescriptorProto proto, FileDescriptor file, MessageDescriptor parent, int typeIndex, GeneratedClrTypeInfo generatedCodeInfo)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals19 = new _003C_003Ec__DisplayClass5_0
		{
			file = file,
			generatedCodeInfo = generatedCodeInfo
		};
		base._002Ector(CS_0024_003C_003E8__locals19.file, CS_0024_003C_003E8__locals19.file.ComputeFullName(parent, proto.Name), typeIndex);
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		Proto = proto;
		Parser = CS_0024_003C_003E8__locals19.generatedCodeInfo?.Parser;
		ClrType = CS_0024_003C_003E8__locals19.generatedCodeInfo?.ClrType;
		ContainingType = parent;
		Oneofs = DescriptorUtil.ConvertAndMakeReadOnly(proto.OneofDecl, (OneofDescriptorProto oneof, int index) =>
		{
			FileDescriptor file2 = CS_0024_003C_003E8__locals19.file;
			MessageDescriptor parent2 = CS_0024_003C_003E8__locals19._003C_003E4__this;
			GeneratedClrTypeInfo generatedClrTypeInfo = CS_0024_003C_003E8__locals19.generatedCodeInfo;
			return new OneofDescriptor(oneof, file2, parent2, index, (generatedClrTypeInfo != null) ? generatedClrTypeInfo.OneofNames[index] : null);
		});
		int num = 0;
		IEnumerator<OneofDescriptor> enumerator = ((IEnumerable<OneofDescriptor>)(object)Oneofs).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				if (enumerator.Current.IsSynthetic)
				{
					num++;
				}
				else if (num != 0)
				{
					throw new ArgumentException("All synthetic oneofs should come after real oneofs");
				}
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
		RealOneofCount = ((ICollection<OneofDescriptor>)(object)Oneofs).Count - num;
		NestedTypes = DescriptorUtil.ConvertAndMakeReadOnly(proto.NestedType, (DescriptorProto type, int index) =>
		{
			FileDescriptor file2 = CS_0024_003C_003E8__locals19.file;
			MessageDescriptor parent2 = CS_0024_003C_003E8__locals19._003C_003E4__this;
			GeneratedClrTypeInfo generatedClrTypeInfo = CS_0024_003C_003E8__locals19.generatedCodeInfo;
			return new MessageDescriptor(type, file2, parent2, index, (generatedClrTypeInfo != null) ? generatedClrTypeInfo.NestedTypes[index] : null);
		});
		EnumTypes = DescriptorUtil.ConvertAndMakeReadOnly(proto.EnumType, (EnumDescriptorProto type, int index) =>
		{
			FileDescriptor file2 = CS_0024_003C_003E8__locals19.file;
			MessageDescriptor parent2 = CS_0024_003C_003E8__locals19._003C_003E4__this;
			GeneratedClrTypeInfo generatedClrTypeInfo = CS_0024_003C_003E8__locals19.generatedCodeInfo;
			return new EnumDescriptor(type, file2, parent2, index, (generatedClrTypeInfo != null) ? generatedClrTypeInfo.NestedEnums[index] : null);
		});
		Extensions = new ExtensionCollection(this, CS_0024_003C_003E8__locals19.generatedCodeInfo?.Extensions);
		fieldsInDeclarationOrder = DescriptorUtil.ConvertAndMakeReadOnly(proto.Field, (FieldDescriptorProto field, int index) =>
		{
			FileDescriptor file2 = CS_0024_003C_003E8__locals19.file;
			MessageDescriptor parent2 = CS_0024_003C_003E8__locals19._003C_003E4__this;
			GeneratedClrTypeInfo generatedClrTypeInfo = CS_0024_003C_003E8__locals19.generatedCodeInfo;
			return new FieldDescriptor(field, file2, parent2, index, (generatedClrTypeInfo != null) ? generatedClrTypeInfo.PropertyNames[index] : null, null);
		});
		fieldsInNumberOrder = (IList<FieldDescriptor>)(object)new ReadOnlyCollection<FieldDescriptor>((IList<FieldDescriptor>)(object)Enumerable.ToArray<FieldDescriptor>((IEnumerable<FieldDescriptor>)(object)Enumerable.OrderBy<FieldDescriptor, int>((IEnumerable<FieldDescriptor>)(object)fieldsInDeclarationOrder, (Func<FieldDescriptor, int>)checked((FieldDescriptor field) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Invalid branch target*/;
		}))));
		jsonFieldMap = (IDictionary<string, FieldDescriptor>)(object)CreateJsonFieldMap(fieldsInNumberOrder);
		CS_0024_003C_003E8__locals19.file.DescriptorPool.AddSymbol(this);
		Fields = new FieldCollection(this);
	}

	private static ReadOnlyDictionary<string, FieldDescriptor> CreateJsonFieldMap(IList<FieldDescriptor> fields)
	{
		Dictionary<string, FieldDescriptor> val = new Dictionary<string, FieldDescriptor>();
		IEnumerator<FieldDescriptor> enumerator = ((IEnumerable<FieldDescriptor>)(object)fields).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				FieldDescriptor current = enumerator.Current;
				val[current.Name] = current;
				val[current.JsonName] = current;
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
		return new ReadOnlyDictionary<string, FieldDescriptor>((IDictionary<string, FieldDescriptor>)(object)val);
	}

	internal override IReadOnlyList<DescriptorBase> GetNestedDescriptorListForField(int fieldNumber)
	{
		return fieldNumber switch
		{
			2 => (IReadOnlyList<DescriptorBase>)(object)fieldsInDeclarationOrder, 
			3 => (IReadOnlyList<DescriptorBase>)(object)NestedTypes, 
			4 => (IReadOnlyList<DescriptorBase>)(object)EnumTypes, 
			_ => (IReadOnlyList<DescriptorBase>)null, 
		};
	}

	public DescriptorProto ToProto()
	{
		return Proto.Clone();
	}

	internal bool IsExtensionsInitialized(IMessage message)
	{
		if (Proto.ExtensionRange.Count == 0)
		{
			return true;
		}
		if (extensionSetIsInitialized == null)
		{
			extensionSetIsInitialized = ReflectionUtil.CreateIsInitializedCaller(ClrType);
		}
		return extensionSetIsInitialized.Invoke(message);
	}

	public FieldDescriptor FindFieldByName(string name)
	{
		return File.DescriptorPool.FindSymbol<FieldDescriptor>(String.Concat(FullName, ".", name));
	}

	public FieldDescriptor FindFieldByNumber(int number)
	{
		return File.DescriptorPool.FindFieldByNumber(this, number);
	}

	public T FindDescriptor<T>(string name) where T : class, IDescriptor
	{
		return File.DescriptorPool.FindSymbol<T>(String.Concat(FullName, ".", name));
	}

	public MessageOptions GetOptions()
	{
		return Proto.Options?.Clone();
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public T GetOption<T>(Extension<MessageOptions, T> extension)
	{
		T extension2 = Proto.Options.GetExtension(extension);
		if (!(extension2 is IDeepCloneable<T>))
		{
			return extension2;
		}
		return (extension2 as IDeepCloneable<T>).Clone();
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public RepeatedField<T> GetOption<T>(RepeatedExtension<MessageOptions, T> extension)
	{
		return Proto.Options.GetExtension(extension).Clone();
	}

	internal void CrossLink()
	{
		IEnumerator<MessageDescriptor> enumerator = ((IEnumerable<MessageDescriptor>)(object)NestedTypes).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				enumerator.Current.CrossLink();
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
		IEnumerator<FieldDescriptor> enumerator2 = ((IEnumerable<FieldDescriptor>)(object)fieldsInDeclarationOrder).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator2).MoveNext())
			{
				enumerator2.Current.CrossLink();
			}
		}
		finally
		{
			if (enumerator2 != null)
			{
				((IDisposable)enumerator2).Dispose();
			}
		}
		IEnumerator<OneofDescriptor> enumerator3 = ((IEnumerable<OneofDescriptor>)(object)Oneofs).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator3).MoveNext())
			{
				enumerator3.Current.CrossLink();
			}
		}
		finally
		{
			if (enumerator3 != null)
			{
				((IDisposable)enumerator3).Dispose();
			}
		}
		Extensions.CrossLink();
	}

	static MessageDescriptor()
	{
		HashSet<string> val = new HashSet<string>();
		val.Add("google/protobuf/any.proto");
		val.Add("google/protobuf/api.proto");
		val.Add("google/protobuf/duration.proto");
		val.Add("google/protobuf/empty.proto");
		val.Add("google/protobuf/wrappers.proto");
		val.Add("google/protobuf/timestamp.proto");
		val.Add("google/protobuf/field_mask.proto");
		val.Add("google/protobuf/source_context.proto");
		val.Add("google/protobuf/struct.proto");
		val.Add("google/protobuf/type.proto");
		WellKnownTypeNames = val;
	}
}
