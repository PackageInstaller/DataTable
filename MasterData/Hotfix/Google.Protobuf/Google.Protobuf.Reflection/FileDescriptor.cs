using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Google.Protobuf.Collections;
using Google.Protobuf.WellKnownTypes;

namespace Google.Protobuf.Reflection;

public sealed class FileDescriptor : Object, IDescriptor
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0 : Object
	{
		public FileDescriptor _003C_003E4__this;

		public GeneratedClrTypeInfo generatedCodeInfo;

		public _003C_003Ec__DisplayClass2_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		internal MessageDescriptor _003C_002Ector_003Eb__0(DescriptorProto message, int index)
		{
			FileDescriptor file = _003C_003E4__this;
			GeneratedClrTypeInfo generatedClrTypeInfo = generatedCodeInfo;
			return new MessageDescriptor(message, file, null, index, (generatedClrTypeInfo != null) ? generatedClrTypeInfo.NestedTypes[index] : null);
		}

		internal EnumDescriptor _003C_002Ector_003Eb__1(EnumDescriptorProto enumType, int index)
		{
			FileDescriptor file = _003C_003E4__this;
			GeneratedClrTypeInfo generatedClrTypeInfo = generatedCodeInfo;
			return new EnumDescriptor(enumType, file, null, index, (generatedClrTypeInfo != null) ? generatedClrTypeInfo.NestedEnums[index] : null);
		}

		internal ServiceDescriptor _003C_002Ector_003Eb__2(ServiceDescriptorProto service, int index)
		{
			return new ServiceDescriptor(service, _003C_003E4__this, index);
		}
	}

	private readonly Lazy<Dictionary<IDescriptor, DescriptorDeclaration>> declarations;

	internal FileDescriptorProto Proto { get; }

	public Syntax Syntax { get; }

	public string Name => Proto.Name;

	public string Package => Proto.Package;

	public IList<MessageDescriptor> MessageTypes { get; }

	public IList<EnumDescriptor> EnumTypes { get; }

	public IList<ServiceDescriptor> Services { get; }

	public ExtensionCollection Extensions { get; }

	public IList<FileDescriptor> Dependencies { get; }

	public IList<FileDescriptor> PublicDependencies { get; }

	public ByteString SerializedData { get; }

	string IDescriptor.FullName => Name;

	FileDescriptor IDescriptor.File => this;

	internal DescriptorPool DescriptorPool { get; }

	public static FileDescriptor DescriptorProtoFileDescriptor => DescriptorReflection.Descriptor;

	[Obsolete("CustomOptions are obsolete. Use the GetOptions() method.")]
	public CustomOptions CustomOptions => new CustomOptions((IDictionary<int, IExtensionValue>)(object)Proto.Options?._extensions?.ValuesByNumber);

	static FileDescriptor()
	{
		ForceReflectionInitialization<Syntax>();
		ForceReflectionInitialization<NullValue>();
		ForceReflectionInitialization<Field.Types.Cardinality>();
		ForceReflectionInitialization<Field.Types.Kind>();
		ForceReflectionInitialization<Value.KindOneofCase>();
	}

	private FileDescriptor(ByteString descriptorData, FileDescriptorProto proto, IEnumerable<FileDescriptor> dependencies, DescriptorPool pool, bool allowUnknownDependencies, GeneratedClrTypeInfo generatedCodeInfo)
	{
		_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass2_0
		{
			generatedCodeInfo = generatedCodeInfo
		};
		((Object)this)._002Ector();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		SerializedData = descriptorData;
		DescriptorPool = pool;
		Proto = proto;
		Dependencies = (IList<FileDescriptor>)(object)new ReadOnlyCollection<FileDescriptor>((IList<FileDescriptor>)(object)Enumerable.ToList<FileDescriptor>(dependencies));
		PublicDependencies = DeterminePublicDependencies(this, proto, dependencies, allowUnknownDependencies);
		pool.AddPackage(Package, this);
		MessageTypes = DescriptorUtil.ConvertAndMakeReadOnly(proto.MessageType, (DescriptorProto message, int index) =>
		{
			FileDescriptor file = CS_0024_003C_003E8__locals7._003C_003E4__this;
			GeneratedClrTypeInfo generatedClrTypeInfo = CS_0024_003C_003E8__locals7.generatedCodeInfo;
			return new MessageDescriptor(message, file, null, index, (generatedClrTypeInfo != null) ? generatedClrTypeInfo.NestedTypes[index] : null);
		});
		EnumTypes = DescriptorUtil.ConvertAndMakeReadOnly(proto.EnumType, (EnumDescriptorProto enumType, int index) =>
		{
			FileDescriptor file = CS_0024_003C_003E8__locals7._003C_003E4__this;
			GeneratedClrTypeInfo generatedClrTypeInfo = CS_0024_003C_003E8__locals7.generatedCodeInfo;
			return new EnumDescriptor(enumType, file, null, index, (generatedClrTypeInfo != null) ? generatedClrTypeInfo.NestedEnums[index] : null);
		});
		Services = DescriptorUtil.ConvertAndMakeReadOnly(proto.Service, (ServiceDescriptorProto service, int index) => new ServiceDescriptor(service, CS_0024_003C_003E8__locals7._003C_003E4__this, index));
		Extensions = new ExtensionCollection(this, CS_0024_003C_003E8__locals7.generatedCodeInfo?.Extensions);
		declarations = new Lazy<Dictionary<IDescriptor, DescriptorDeclaration>>((Func<Dictionary<IDescriptor, DescriptorDeclaration>>)CreateDeclarationMap, (LazyThreadSafetyMode)2);
		if (!proto.HasSyntax || proto.Syntax == "proto2")
		{
			Syntax = Syntax.Proto2;
		}
		else if (proto.Syntax == "proto3")
		{
			Syntax = Syntax.Proto3;
		}
		else
		{
			Syntax = Syntax.Unknown;
		}
	}

	private Dictionary<IDescriptor, DescriptorDeclaration> CreateDeclarationMap()
	{
		Dictionary<IDescriptor, DescriptorDeclaration> val = new Dictionary<IDescriptor, DescriptorDeclaration>();
		IEnumerable<SourceCodeInfo.Types.Location> val2 = Proto.SourceCodeInfo?.Location;
		IEnumerator<SourceCodeInfo.Types.Location> enumerator = (val2 ?? Enumerable.Empty<SourceCodeInfo.Types.Location>()).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				SourceCodeInfo.Types.Location current = enumerator.Current;
				IDescriptor descriptor = FindDescriptorForPath(current.Path);
				if (descriptor != null)
				{
					val[descriptor] = DescriptorDeclaration.FromProto(descriptor, current);
				}
			}
			return val;
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
	}

	private IDescriptor FindDescriptorForPath(IList<int> path)
	{
		if (((ICollection<int>)(object)path).Count == 0 || (((ICollection<int>)(object)path).Count & 1) != 0)
		{
			return null;
		}
		IReadOnlyList<DescriptorBase> nestedDescriptorListForField = GetNestedDescriptorListForField(path[0]);
		DescriptorBase descriptorFromList = GetDescriptorFromList(nestedDescriptorListForField, path[1]);
		int num = 2;
		while (descriptorFromList != null && num < ((ICollection<int>)(object)path).Count)
		{
			IReadOnlyList<DescriptorBase> nestedDescriptorListForField2 = descriptorFromList.GetNestedDescriptorListForField(path[num]);
			descriptorFromList = GetDescriptorFromList(nestedDescriptorListForField2, path[num + 1]);
			num += 2;
		}
		return descriptorFromList;
	}

	private DescriptorBase GetDescriptorFromList(IReadOnlyList<DescriptorBase> list, int index)
	{
		if (list == null)
		{
			return null;
		}
		if (index < 0 || index >= ((IReadOnlyCollection<DescriptorBase>)(object)list).Count)
		{
			throw new InvalidProtocolBufferException("Invalid descriptor location path: index out of range");
		}
		return list[index];
	}

	private IReadOnlyList<DescriptorBase> GetNestedDescriptorListForField(int fieldNumber)
	{
		return fieldNumber switch
		{
			6 => (IReadOnlyList<DescriptorBase>)(object)Services, 
			4 => (IReadOnlyList<DescriptorBase>)(object)MessageTypes, 
			5 => (IReadOnlyList<DescriptorBase>)(object)EnumTypes, 
			_ => (IReadOnlyList<DescriptorBase>)null, 
		};
	}

	internal DescriptorDeclaration GetDeclaration(IDescriptor descriptor)
	{
		DescriptorDeclaration result = default;
		declarations.Value.TryGetValue(descriptor, ref result);
		return result;
	}

	internal string ComputeFullName(MessageDescriptor parent, string name)
	{
		if (parent != null)
		{
			return String.Concat(parent.FullName, ".", name);
		}
		if (Package.Length > 0)
		{
			return String.Concat(Package, ".", name);
		}
		return name;
	}

	private static IList<FileDescriptor> DeterminePublicDependencies(FileDescriptor @this, FileDescriptorProto proto, IEnumerable<FileDescriptor> dependencies, bool allowUnknownDependencies)
	{
		Dictionary<string, FileDescriptor> val = Enumerable.ToDictionary<FileDescriptor, string>(dependencies, (Func<FileDescriptor, string>)((FileDescriptor file) => file.Name));
		List<FileDescriptor> val2 = new List<FileDescriptor>();
		FileDescriptor fileDescriptor = default;
		for (int num = 0; num < proto.PublicDependency.Count; num++)
		{
			int num2 = proto.PublicDependency[num];
			if (num2 < 0 || num2 >= proto.Dependency.Count)
			{
				throw new DescriptorValidationException(@this, "Invalid public dependency index.");
			}
			string text = proto.Dependency[num2];
			if (!val.TryGetValue(text, ref fileDescriptor))
			{
				if (!allowUnknownDependencies)
				{
					throw new DescriptorValidationException(@this, String.Concat("Invalid public dependency: ", text));
				}
			}
			else
			{
				val2.Add(fileDescriptor);
			}
		}
		return (IList<FileDescriptor>)(object)new ReadOnlyCollection<FileDescriptor>((IList<FileDescriptor>)(object)val2);
	}

	public FileDescriptorProto ToProto()
	{
		return Proto.Clone();
	}

	public T FindTypeByName<T>(string name) where T : class, IDescriptor
	{
		if (name.IndexOf('.') != -1)
		{
			return null;
		}
		if (Package.Length > 0)
		{
			name = String.Concat(Package, ".", name);
		}
		T val = DescriptorPool.FindSymbol<T>(name);
		if (val != null && val.File == this)
		{
			return val;
		}
		return null;
	}

	private static FileDescriptor BuildFrom(ByteString descriptorData, FileDescriptorProto proto, FileDescriptor[] dependencies, bool allowUnknownDependencies, GeneratedClrTypeInfo generatedCodeInfo)
	{
		if (dependencies == null)
		{
			dependencies = new FileDescriptor[0];
		}
		DescriptorPool pool = new DescriptorPool((IEnumerable<FileDescriptor>)(object)dependencies);
		FileDescriptor fileDescriptor = new FileDescriptor(descriptorData, proto, (IEnumerable<FileDescriptor>)(object)dependencies, pool, allowUnknownDependencies, generatedCodeInfo);
		if (dependencies.Length != proto.Dependency.Count)
		{
			throw new DescriptorValidationException(fileDescriptor, "Dependencies passed to FileDescriptor.BuildFrom() don't match those listed in the FileDescriptorProto.");
		}
		fileDescriptor.CrossLink();
		return fileDescriptor;
	}

	private void CrossLink()
	{
		IEnumerator<MessageDescriptor> enumerator = ((IEnumerable<MessageDescriptor>)(object)MessageTypes).GetEnumerator();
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
		IEnumerator<ServiceDescriptor> enumerator2 = ((IEnumerable<ServiceDescriptor>)(object)Services).GetEnumerator();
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
		Extensions.CrossLink();
	}

	public static FileDescriptor FromGeneratedCode(byte[] descriptorData, FileDescriptor[] dependencies, GeneratedClrTypeInfo generatedCodeInfo)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		ExtensionRegistry extensionRegistry = new ExtensionRegistry();
		extensionRegistry.AddRange(GetAllExtensions(dependencies, generatedCodeInfo));
		FileDescriptorProto fileDescriptorProto;
		try
		{
			fileDescriptorProto = FileDescriptorProto.Parser.WithExtensionRegistry(extensionRegistry).ParseFrom(descriptorData);
		}
		catch (InvalidProtocolBufferException ex)
		{
			throw new ArgumentException("Failed to parse protocol buffer descriptor for generated code.", (Exception)(object)ex);
		}
		try
		{
			return BuildFrom(ByteString.CopyFrom(descriptorData), fileDescriptorProto, dependencies, allowUnknownDependencies: true, generatedCodeInfo);
		}
		catch (DescriptorValidationException ex2)
		{
			throw new ArgumentException(String.Concat("Invalid embedded descriptor for \"", fileDescriptorProto.Name, "\"."), (Exception)(object)ex2);
		}
	}

	private static IEnumerable<Extension> GetAllExtensions(FileDescriptor[] dependencies, GeneratedClrTypeInfo generatedInfo)
	{
		return Enumerable.Concat<Extension>(Enumerable.Distinct<Extension>(Enumerable.SelectMany<FileDescriptor, Extension>((IEnumerable<FileDescriptor>)(object)dependencies, (Func<FileDescriptor, IEnumerable<Extension>>)GetAllDependedExtensions), (IEqualityComparer<Extension>)ExtensionRegistry.ExtensionComparer.Instance), GetAllGeneratedExtensions(generatedInfo));
	}

	private static IEnumerable<Extension> GetAllGeneratedExtensions(GeneratedClrTypeInfo generated)
	{
		return Enumerable.Concat<Extension>((IEnumerable<Extension>)(object)generated.Extensions, Enumerable.SelectMany<GeneratedClrTypeInfo, Extension>(Enumerable.Where<GeneratedClrTypeInfo>((IEnumerable<GeneratedClrTypeInfo>)(object)generated.NestedTypes, (Func<GeneratedClrTypeInfo, bool>)((GeneratedClrTypeInfo t) => t != null)), (Func<GeneratedClrTypeInfo, IEnumerable<Extension>>)GetAllGeneratedExtensions));
	}

	private static IEnumerable<Extension> GetAllDependedExtensions(FileDescriptor descriptor)
	{
		return Enumerable.Concat<Extension>(Enumerable.Concat<Extension>(Enumerable.Where<Extension>(Enumerable.Select<FieldDescriptor, Extension>((IEnumerable<FieldDescriptor>)(object)descriptor.Extensions.UnorderedExtensions, (Func<FieldDescriptor, Extension>)((FieldDescriptor s) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEA*/;
		})), (Func<Extension, bool>)((Extension e) => e != null)), Enumerable.SelectMany<FileDescriptor, Extension>(Enumerable.Concat<FileDescriptor>((IEnumerable<FileDescriptor>)(object)descriptor.Dependencies, (IEnumerable<FileDescriptor>)(object)descriptor.PublicDependencies), (Func<FileDescriptor, IEnumerable<Extension>>)GetAllDependedExtensions)), Enumerable.SelectMany<MessageDescriptor, Extension>((IEnumerable<MessageDescriptor>)(object)descriptor.MessageTypes, (Func<MessageDescriptor, IEnumerable<Extension>>)GetAllDependedExtensionsFromMessage));
	}

	private static IEnumerable<Extension> GetAllDependedExtensionsFromMessage(MessageDescriptor descriptor)
	{
		return Enumerable.Concat<Extension>(Enumerable.Where<Extension>(Enumerable.Select<FieldDescriptor, Extension>((IEnumerable<FieldDescriptor>)(object)descriptor.Extensions.UnorderedExtensions, (Func<FieldDescriptor, Extension>)((FieldDescriptor s) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEA*/;
		})), (Func<Extension, bool>)((Extension e) => e != null)), Enumerable.SelectMany<MessageDescriptor, Extension>((IEnumerable<MessageDescriptor>)(object)descriptor.NestedTypes, (Func<MessageDescriptor, IEnumerable<Extension>>)GetAllDependedExtensionsFromMessage));
	}

	public static IReadOnlyList<FileDescriptor> BuildFromByteStrings(IEnumerable<ByteString> descriptorData, ExtensionRegistry registry)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		ProtoPreconditions.CheckNotNull<IEnumerable<ByteString>>(descriptorData, "descriptorData");
		MessageParser<FileDescriptorProto> messageParser = FileDescriptorProto.Parser.WithExtensionRegistry(registry);
		List<FileDescriptor> val = new List<FileDescriptor>();
		Dictionary<string, FileDescriptor> val2 = new Dictionary<string, FileDescriptor>();
		IEnumerator<ByteString> enumerator = descriptorData.GetEnumerator();
		try
		{
			FileDescriptor fileDescriptor = default;
			while (((IEnumerator)enumerator).MoveNext())
			{
				ByteString current = enumerator.Current;
				FileDescriptorProto fileDescriptorProto = messageParser.ParseFrom(current);
				List<FileDescriptor> val3 = new List<FileDescriptor>();
				IEnumerator<string> enumerator2 = fileDescriptorProto.Dependency.GetEnumerator();
				try
				{
					while (((IEnumerator)enumerator2).MoveNext())
					{
						string current2 = enumerator2.Current;
						if (!val2.TryGetValue(current2, ref fileDescriptor))
						{
							throw new ArgumentException(String.Concat("Dependency missing: ", current2));
						}
						val3.Add(fileDescriptor);
					}
				}
				finally
				{
					if (enumerator2 != null)
					{
						((IDisposable)enumerator2).Dispose();
					}
				}
				DescriptorPool pool = new DescriptorPool((IEnumerable<FileDescriptor>)(object)val3);
				FileDescriptor fileDescriptor2 = new FileDescriptor(current, fileDescriptorProto, (IEnumerable<FileDescriptor>)(object)val3, pool, allowUnknownDependencies: false, null);
				fileDescriptor2.CrossLink();
				val.Add(fileDescriptor2);
				if (val2.ContainsKey(fileDescriptor2.Name))
				{
					throw new ArgumentException(String.Concat("Duplicate descriptor name: ", fileDescriptor2.Name));
				}
				val2.Add(fileDescriptor2.Name, fileDescriptor2);
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
		return (IReadOnlyList<FileDescriptor>)(object)new ReadOnlyCollection<FileDescriptor>((IList<FileDescriptor>)(object)val);
	}

	public static IReadOnlyList<FileDescriptor> BuildFromByteStrings(IEnumerable<ByteString> descriptorData)
	{
		return BuildFromByteStrings(descriptorData, null);
	}

	public override string ToString()
	{
		return String.Concat("FileDescriptor for ", Name);
	}

	public FileOptions GetOptions()
	{
		return Proto.Options?.Clone();
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public T GetOption<T>(Extension<FileOptions, T> extension)
	{
		T extension2 = Proto.Options.GetExtension(extension);
		if (!(extension2 is IDeepCloneable<T>))
		{
			return extension2;
		}
		return (extension2 as IDeepCloneable<T>).Clone();
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public RepeatedField<T> GetOption<T>(RepeatedExtension<FileOptions, T> extension)
	{
		return Proto.Options.GetExtension(extension).Clone();
	}

	public static void ForceReflectionInitialization<T>()
	{
		ReflectionUtil.ForceInitialize<T>();
	}
}
