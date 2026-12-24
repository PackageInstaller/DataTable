namespace Google.Protobuf.Reflection
{
	public sealed class OneofDescriptor : DescriptorBase
	{
		private readonly OneofDescriptorProto proto;

		private MessageDescriptor containingType;

		private IList<FieldDescriptor> fields;

		private readonly OneofAccessor accessor;

		public override string Name => proto.Name;

		public MessageDescriptor ContainingType => containingType;

		public IList<FieldDescriptor> Fields => fields;

		public bool IsSynthetic { get; }

		public OneofAccessor Accessor => accessor;

		[Obsolete("CustomOptions are obsolete. Use the GetOptions method.")]
		public CustomOptions CustomOptions => new CustomOptions(proto.Options?._extensions?.ValuesByNumber);

		internal OneofDescriptor(OneofDescriptorProto proto, FileDescriptor file, MessageDescriptor parent, int index, string clrName)
			: base(file, file.ComputeFullName(parent, proto.Name), index)
		{
			this.proto = proto;
			containingType = parent;
			file.DescriptorPool.AddSymbol(this);
			IsSynthetic = parent.Proto.Field.FirstOrDefault((FieldDescriptorProto fieldProto) => fieldProto.HasOneofIndex && fieldProto.OneofIndex == index)?.Proto3Optional ?? false;
			accessor = CreateAccessor(clrName);
		}

		public OneofOptions GetOptions()
		{
			return proto.Options?.Clone();
		}

		[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
		public T GetOption<T>(Extension<OneofOptions, T> extension)
		{
			T extension2 = proto.Options.GetExtension(extension);
			if (!(extension2 is IDeepCloneable<T>))
			{
				return extension2;
			}
			return (extension2 as IDeepCloneable<T>).Clone();
		}

		[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
		public RepeatedField<T> GetOption<T>(RepeatedExtension<OneofOptions, T> extension)
		{
			return proto.Options.GetExtension(extension).Clone();
		}

		internal void CrossLink()
		{
			List<FieldDescriptor> list = new List<FieldDescriptor>();
			foreach (FieldDescriptor item in ContainingType.Fields.InDeclarationOrder())
			{
				if (item.ContainingOneof == this)
				{
					list.Add(item);
				}
			}
			fields = new ReadOnlyCollection<FieldDescriptor>(list);
		}

		private OneofAccessor CreateAccessor(string clrName)
		{
			if (clrName == null)
			{
				return null;
			}
			if (IsSynthetic)
			{
				return OneofAccessor.ForSyntheticOneof(this);
			}
			PropertyInfo property = containingType.ClrType.GetProperty(clrName + "Case");
			if (property == null)
			{
				throw new DescriptorValidationException(this, $"Property {clrName}Case not found in {containingType.ClrType}");
			}
			if (!property.CanRead)
			{
				throw new ArgumentException($"Cannot read from property {clrName}Case in {containingType.ClrType}");
			}
			MethodInfo method = containingType.ClrType.GetMethod("Clear" + clrName);
			if (method == null)
			{
				throw new DescriptorValidationException(this, $"Method Clear{clrName} not found in {containingType.ClrType}");
			}
			return OneofAccessor.ForRegularOneof(this, property, method);
		}
	}
}
