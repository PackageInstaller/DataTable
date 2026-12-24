namespace Google.Protobuf.Reflection
{
	public sealed class GeneratedClrTypeInfo
	{
		private static readonly string[] EmptyNames = new string[0];

		private static readonly GeneratedClrTypeInfo[] EmptyCodeInfo = new GeneratedClrTypeInfo[0];

		private static readonly Extension[] EmptyExtensions = new Extension[0];

		public System.Type ClrType { get; private set; }

		public MessageParser Parser { get; }

		public string[] PropertyNames { get; }

		public Extension[] Extensions { get; }

		public string[] OneofNames { get; }

		public GeneratedClrTypeInfo[] NestedTypes { get; }

		public System.Type[] NestedEnums { get; }

		public GeneratedClrTypeInfo(System.Type clrType, MessageParser parser, string[] propertyNames, string[] oneofNames, System.Type[] nestedEnums, Extension[] extensions, GeneratedClrTypeInfo[] nestedTypes)
		{
			NestedTypes = nestedTypes ?? EmptyCodeInfo;
			NestedEnums = nestedEnums ?? ReflectionUtil.EmptyTypes;
			ClrType = clrType;
			Extensions = extensions ?? EmptyExtensions;
			Parser = parser;
			PropertyNames = propertyNames ?? EmptyNames;
			OneofNames = oneofNames ?? EmptyNames;
		}

		public GeneratedClrTypeInfo(System.Type clrType, MessageParser parser, string[] propertyNames, string[] oneofNames, System.Type[] nestedEnums, GeneratedClrTypeInfo[] nestedTypes)
			: this(clrType, parser, propertyNames, oneofNames, nestedEnums, null, nestedTypes)
		{
		}

		public GeneratedClrTypeInfo(System.Type[] nestedEnums, Extension[] extensions, GeneratedClrTypeInfo[] nestedTypes)
			: this(null, null, null, null, nestedEnums, extensions, nestedTypes)
		{
		}

		public GeneratedClrTypeInfo(System.Type[] nestedEnums, GeneratedClrTypeInfo[] nestedTypes)
			: this(null, null, null, null, nestedEnums, nestedTypes)
		{
		}
	}
}
