using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;

namespace Google.Protobuf;

public sealed class JsonFormatter : Object
{
	public sealed class Settings : Object
	{
		public static Settings Default { get; }

		public bool FormatDefaultValues { get; }

		public TypeRegistry TypeRegistry { get; }

		public bool FormatEnumsAsIntegers { get; }

		public bool PreserveProtoFieldNames { get; }

		static Settings()
		{
			Default = new Settings(formatDefaultValues: false);
		}

		public Settings(bool formatDefaultValues)
			: this(formatDefaultValues, TypeRegistry.Empty)
		{
		}

		public Settings(bool formatDefaultValues, TypeRegistry typeRegistry)
			: this(formatDefaultValues, typeRegistry, formatEnumsAsIntegers: false, preserveProtoFieldNames: false)
		{
		}

		private Settings(bool formatDefaultValues, TypeRegistry typeRegistry, bool formatEnumsAsIntegers, bool preserveProtoFieldNames)
		{
			FormatDefaultValues = formatDefaultValues;
			TypeRegistry = typeRegistry ?? TypeRegistry.Empty;
			FormatEnumsAsIntegers = formatEnumsAsIntegers;
			PreserveProtoFieldNames = preserveProtoFieldNames;
		}

		public Settings WithFormatDefaultValues(bool formatDefaultValues)
		{
			return new Settings(formatDefaultValues, TypeRegistry, FormatEnumsAsIntegers, PreserveProtoFieldNames);
		}

		public Settings WithTypeRegistry(TypeRegistry typeRegistry)
		{
			return new Settings(FormatDefaultValues, typeRegistry, FormatEnumsAsIntegers, PreserveProtoFieldNames);
		}

		public Settings WithFormatEnumsAsIntegers(bool formatEnumsAsIntegers)
		{
			return new Settings(FormatDefaultValues, TypeRegistry, formatEnumsAsIntegers, PreserveProtoFieldNames);
		}

		public Settings WithPreserveProtoFieldNames(bool preserveProtoFieldNames)
		{
			return new Settings(FormatDefaultValues, TypeRegistry, FormatEnumsAsIntegers, preserveProtoFieldNames);
		}
	}

	private static class OriginalEnumValueHelper : Object
	{
		private static readonly Dictionary<Type, Dictionary<object, string>> dictionaries = new Dictionary<Type, Dictionary<object, string>>();

		[UnconditionalSuppressMessage("Trimming", "IL2072", Justification = "The field for the value must still be present. It will be returned by reflection, will be in this collection, and its name can be resolved.")]
		internal static string GetOriginalName(object value)
		{
			Type type = value.GetType();
			Dictionary<object, string> nameMapping = default;
			lock (dictionaries)
			{
				if (!dictionaries.TryGetValue(type, ref nameMapping))
				{
					nameMapping = GetNameMapping(type);
					dictionaries[type] = nameMapping;
				}
			}
			string result = default;
			nameMapping.TryGetValue(value, ref result);
			return result;
		}

		private static Dictionary<object, string> GetNameMapping([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields | DynamicallyAccessedMemberTypes.NonPublicFields)] Type enumType)
		{
			return Enumerable.ToDictionary<FieldInfo, object, string>(Enumerable.Where<FieldInfo>(Enumerable.Where<FieldInfo>(IntrospectionExtensions.GetTypeInfo(enumType).DeclaredFields, (Func<FieldInfo, bool>)((FieldInfo f) => f.IsStatic)), (Func<FieldInfo, bool>)((FieldInfo f) => Enumerable.FirstOrDefault<OriginalNameAttribute>(CustomAttributeExtensions.GetCustomAttributes<OriginalNameAttribute>((MemberInfo)(object)f))?.PreferredAlias ?? true)), (Func<FieldInfo, object>)((FieldInfo f) => f.GetValue((object)null)), (Func<FieldInfo, string>)((FieldInfo f) => Enumerable.FirstOrDefault<OriginalNameAttribute>(CustomAttributeExtensions.GetCustomAttributes<OriginalNameAttribute>((MemberInfo)(object)f))?.Name ?? ((MemberInfo)f).Name));
		}
	}

	internal const string AnyTypeUrlField = "@type";

	internal const string AnyDiagnosticValueField = "@value";

	internal const string AnyWellKnownTypeValueField = "value";

	private const string TypeUrlPrefix = "type.googleapis.com";

	private const string NameValueSeparator = ": ";

	private const string PropertySeparator = ", ";

	private static readonly JsonFormatter diagnosticFormatter;

	private static readonly string[] CommonRepresentations;

	private readonly Settings settings;

	private const string Hex = "0123456789abcdef";

	public static JsonFormatter Default { get; }

	private bool DiagnosticOnly => this == diagnosticFormatter;

	unsafe static JsonFormatter()
	{
		Default = new JsonFormatter(Settings.Default);
		diagnosticFormatter = new JsonFormatter(Settings.Default);
		CommonRepresentations = (string[])(object)new String[160]
		{
			"\\u0000", "\\u0001", "\\u0002", "\\u0003", "\\u0004", "\\u0005", "\\u0006", "\\u0007", "\\b", "\\t",
			"\\n", "\\u000b", "\\f", "\\r", "\\u000e", "\\u000f", "\\u0010", "\\u0011", "\\u0012", "\\u0013",
			"\\u0014", "\\u0015", "\\u0016", "\\u0017", "\\u0018", "\\u0019", "\\u001a", "\\u001b", "\\u001c", "\\u001d",
			"\\u001e", "\\u001f", "", "", "\\\"", "", "", "", "", "",
			"", "", "", "", "", "", "", "", "", "",
			"", "", "", "", "", "", "", "", "", "",
			"\\u003c", "", "\\u003e", "", "", "", "", "", "", "",
			"", "", "", "", "", "", "", "", "", "",
			"", "", "", "", "", "", "", "", "", "",
			"", "", "\\\\", "", "", "", "", "", "", "",
			"", "", "", "", "", "", "", "", "", "",
			"", "", "", "", "", "", "", "", "", "",
			"", "", "", "", "", "", "", "\\u007f", "\\u0080", "\\u0081",
			"\\u0082", "\\u0083", "\\u0084", "\\u0085", "\\u0086", "\\u0087", "\\u0088", "\\u0089", "\\u008a", "\\u008b",
			"\\u008c", "\\u008d", "\\u008e", "\\u008f", "\\u0090", "\\u0091", "\\u0092", "\\u0093", "\\u0094", "\\u0095",
			"\\u0096", "\\u0097", "\\u0098", "\\u0099", "\\u009a", "\\u009b", "\\u009c", "\\u009d", "\\u009e", "\\u009f"
		};
		for (int i = 0; i < CommonRepresentations.Length; i++)
		{
			if (CommonRepresentations[i] == "")
			{
				string[] commonRepresentations = CommonRepresentations;
				int num = i;
				char c = (char)i;
				commonRepresentations[num] = ((Char*)(&c))->ToString();
			}
		}
	}

	public JsonFormatter(Settings settings)
	{
		this.settings = ProtoPreconditions.CheckNotNull(settings, "settings");
	}

	public string Format(IMessage message)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		StringWriter val = new StringWriter();
		Format(message, (TextWriter)(object)val);
		return ((Object)val).ToString();
	}

	public void Format(IMessage message, TextWriter writer)
	{
		ProtoPreconditions.CheckNotNull(message, "message");
		ProtoPreconditions.CheckNotNull<TextWriter>(writer, "writer");
		if (message.Descriptor.IsWellKnownType)
		{
			WriteWellKnownTypeValue(writer, message.Descriptor, message);
		}
		else
		{
			WriteMessage(writer, message);
		}
	}

	public static string ToDiagnosticString(IMessage message)
	{
		ProtoPreconditions.CheckNotNull(message, "message");
		return diagnosticFormatter.Format(message);
	}

	private void WriteMessage(TextWriter writer, IMessage message)
	{
		if (message == null)
		{
			WriteNull(writer);
			return;
		}
		if (DiagnosticOnly && message is ICustomDiagnosticMessage customDiagnosticMessage)
		{
			writer.Write(customDiagnosticMessage.ToDiagnosticString());
			return;
		}
		writer.Write("{ ");
		bool flag = WriteMessageFields(writer, message, assumeFirstFieldWritten: false);
		writer.Write(flag ? " }" : "}");
	}

	private bool WriteMessageFields(TextWriter writer, IMessage message, bool assumeFirstFieldWritten)
	{
		MessageDescriptor.FieldCollection fields = message.Descriptor.Fields;
		bool flag = !assumeFirstFieldWritten;
		IEnumerator<FieldDescriptor> enumerator = ((IEnumerable<FieldDescriptor>)(object)fields.InFieldNumberOrder()).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				FieldDescriptor current = enumerator.Current;
				IFieldAccessor accessor = current.Accessor;
				object value = accessor.GetValue(message);
				if (ShouldFormatFieldValue(message, current, value))
				{
					if (!flag)
					{
						writer.Write(", ");
					}
					if (settings.PreserveProtoFieldNames)
					{
						WriteString(writer, accessor.Descriptor.Name);
					}
					else
					{
						WriteString(writer, accessor.Descriptor.JsonName);
					}
					writer.Write(": ");
					WriteValue(writer, value);
					flag = false;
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
		return !flag;
	}

	private bool ShouldFormatFieldValue(IMessage message, FieldDescriptor field, object value)
	{
		if (!field.HasPresence)
		{
			if (!settings.FormatDefaultValues)
			{
				return !IsDefaultValue(field, value);
			}
			return true;
		}
		return field.Accessor.HasValue(message);
	}

	internal static string ToJsonName(string name)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		StringBuilder val = new StringBuilder(name.Length);
		bool flag = false;
		foreach (char c in name)
		{
			if (c == '_')
			{
				flag = true;
			}
			else if (flag)
			{
				val.Append(Char.ToUpperInvariant(c));
				flag = false;
			}
			else
			{
				val.Append(c);
			}
		}
		return ((Object)val).ToString();
	}

	internal static string FromJsonName(string name)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		StringBuilder val = new StringBuilder(name.Length);
		foreach (char c in name)
		{
			if (Char.IsUpper(c))
			{
				val.Append('_');
				val.Append(Char.ToLowerInvariant(c));
			}
			else
			{
				val.Append(c);
			}
		}
		return ((Object)val).ToString();
	}

	private static void WriteNull(TextWriter writer)
	{
		writer.Write("null");
	}

	private static bool IsDefaultValue(FieldDescriptor descriptor, object value)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Invalid comparison between Unknown and F8
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Invalid comparison between Unknown and F4
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Invalid comparison between Unknown and I8
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Invalid comparison between Unknown and I8
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Invalid comparison between Unknown and I4
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Invalid comparison between Unknown and I4
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Invalid comparison between Unknown and I4
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		if (descriptor.IsMap)
		{
			return ((ICollection)(IDictionary)value).Count == 0;
		}
		if (descriptor.IsRepeated)
		{
			return ((ICollection)(IList)value).Count == 0;
		}
		switch (descriptor.FieldType)
		{
		case FieldType.Bool:
			return (int)(Boolean)value == 0;
		case FieldType.Bytes:
			return (ByteString)value == ByteString.Empty;
		case FieldType.String:
			return (string)(String)value == "";
		case FieldType.Double:
			return (double)(Double)value == 0.0;
		case FieldType.Int32:
		case FieldType.SFixed32:
		case FieldType.SInt32:
		case FieldType.Enum:
			return (int)(Int32)value == 0;
		case FieldType.Fixed32:
		case FieldType.UInt32:
			return (int)(UInt32)value == 0;
		case FieldType.UInt64:
		case FieldType.Fixed64:
			return (long)(UInt64)value == 0;
		case FieldType.Int64:
		case FieldType.SFixed64:
		case FieldType.SInt64:
			return (long)(Int64)value == 0;
		case FieldType.Float:
			return (float)(Single)value == 0f;
		case FieldType.Group:
		case FieldType.Message:
			return value == null;
		default:
			throw new ArgumentException("Invalid field type");
		}
	}

	public void WriteValue(TextWriter writer, object value)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected Obj, but got Unknown
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		if (value == null || value is NullValue)
		{
			WriteNull(writer);
		}
		else if (value is Boolean)
		{
			writer.Write(((int)(Boolean)value != 0) ? "true" : "false");
		}
		else if (value is ByteString)
		{
			writer.Write('"');
			writer.Write(((ByteString)value).ToBase64());
			writer.Write('"');
		}
		else if (value is String)
		{
			WriteString(writer, (string)(String)value);
		}
		else if (value is IDictionary)
		{
			WriteDictionary(writer, (IDictionary)value);
		}
		else if (value is IList)
		{
			WriteList(writer, (IList)value);
		}
		else if (value is Int32 || value is UInt32)
		{
			IFormattable val = (IFormattable)value;
			writer.Write(val.ToString("d", (IFormatProvider)(object)CultureInfo.InvariantCulture));
		}
		else if (value is Int64 || value is UInt64)
		{
			writer.Write('"');
			IFormattable val2 = (IFormattable)value;
			writer.Write(val2.ToString("d", (IFormatProvider)(object)CultureInfo.InvariantCulture));
			writer.Write('"');
		}
		else if (value is Enum)
		{
			if (settings.FormatEnumsAsIntegers)
			{
				WriteValue(writer, (object)(Int32)value);
				return;
			}
			string originalName = OriginalEnumValueHelper.GetOriginalName(value);
			if (originalName != null)
			{
				WriteString(writer, originalName);
			}
			else
			{
				WriteValue(writer, (object)(Int32)value);
			}
		}
		else if (value is Single || value is Double)
		{
			string text = ((IFormattable)value).ToString("r", (IFormatProvider)(object)CultureInfo.InvariantCulture);
			if (text == "NaN" || text == "Infinity" || text == "-Infinity")
			{
				writer.Write('"');
				writer.Write(text);
				writer.Write('"');
			}
			else
			{
				writer.Write(text);
			}
		}
		else
		{
			if (!(value is IMessage))
			{
				Type type = value.GetType();
				throw new ArgumentException(String.Concat("Unable to format value of type ", (type != null) ? ((Object)type).ToString() : null));
			}
			Format((IMessage)value, writer);
		}
	}

	private void WriteWellKnownTypeValue(TextWriter writer, MessageDescriptor descriptor, object value)
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected Obj, but got Unknown
		if (value == null)
		{
			WriteNull(writer);
		}
		else if (descriptor.IsWrapperType)
		{
			if (value is IMessage)
			{
				IMessage message = (IMessage)value;
				value = message.Descriptor.Fields[1].Accessor.GetValue(message);
			}
			WriteValue(writer, value);
		}
		else if (descriptor.FullName == Timestamp.Descriptor.FullName)
		{
			WriteTimestamp(writer, (IMessage)value);
		}
		else if (descriptor.FullName == Duration.Descriptor.FullName)
		{
			WriteDuration(writer, (IMessage)value);
		}
		else if (descriptor.FullName == FieldMask.Descriptor.FullName)
		{
			WriteFieldMask(writer, (IMessage)value);
		}
		else if (descriptor.FullName == Struct.Descriptor.FullName)
		{
			WriteStruct(writer, (IMessage)value);
		}
		else if (descriptor.FullName == ListValue.Descriptor.FullName)
		{
			IFieldAccessor accessor = descriptor.Fields[1].Accessor;
			WriteList(writer, (IList)accessor.GetValue((IMessage)value));
		}
		else if (descriptor.FullName == Value.Descriptor.FullName)
		{
			WriteStructFieldValue(writer, (IMessage)value);
		}
		else if (descriptor.FullName == Any.Descriptor.FullName)
		{
			WriteAny(writer, (IMessage)value);
		}
		else
		{
			WriteMessage(writer, (IMessage)value);
		}
	}

	private void WriteTimestamp(TextWriter writer, IMessage value)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected I8, but got Unknown
		int nanoseconds = (int)(Int32)value.Descriptor.Fields[2].Accessor.GetValue(value);
		long seconds = (long)(Int64)value.Descriptor.Fields[1].Accessor.GetValue(value);
		writer.Write(Timestamp.ToJson(seconds, nanoseconds, DiagnosticOnly));
	}

	private void WriteDuration(TextWriter writer, IMessage value)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected I8, but got Unknown
		int nanoseconds = (int)(Int32)value.Descriptor.Fields[2].Accessor.GetValue(value);
		long seconds = (long)(Int64)value.Descriptor.Fields[1].Accessor.GetValue(value);
		writer.Write(Duration.ToJson(seconds, nanoseconds, DiagnosticOnly));
	}

	private void WriteFieldMask(TextWriter writer, IMessage value)
	{
		IList<string> paths = (IList<string>)value.Descriptor.Fields[1].Accessor.GetValue(value);
		writer.Write(FieldMask.ToJson(paths, DiagnosticOnly));
	}

	private void WriteAny(TextWriter writer, IMessage value)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (DiagnosticOnly)
		{
			WriteDiagnosticOnlyAny(writer, value);
			return;
		}
		string text = (string)(String)value.Descriptor.Fields[1].Accessor.GetValue(value);
		ByteString data = (ByteString)value.Descriptor.Fields[2].Accessor.GetValue(value);
		string typeName = Any.GetTypeName(text);
		MessageDescriptor messageDescriptor = settings.TypeRegistry.Find(typeName);
		if (messageDescriptor == null)
		{
			throw new InvalidOperationException(String.Concat("Type registry has no descriptor for type name '", typeName, "'"));
		}
		IMessage message = messageDescriptor.Parser.ParseFrom(data);
		writer.Write("{ ");
		WriteString(writer, "@type");
		writer.Write(": ");
		WriteString(writer, text);
		if (messageDescriptor.IsWellKnownType)
		{
			writer.Write(", ");
			WriteString(writer, "value");
			writer.Write(": ");
			WriteWellKnownTypeValue(writer, messageDescriptor, message);
		}
		else
		{
			WriteMessageFields(writer, message, assumeFirstFieldWritten: true);
		}
		writer.Write(" }");
	}

	private void WriteDiagnosticOnlyAny(TextWriter writer, IMessage value)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		string text = (string)(String)value.Descriptor.Fields[1].Accessor.GetValue(value);
		ByteString byteString = (ByteString)value.Descriptor.Fields[2].Accessor.GetValue(value);
		writer.Write("{ ");
		WriteString(writer, "@type");
		writer.Write(": ");
		WriteString(writer, text);
		writer.Write(", ");
		WriteString(writer, "@value");
		writer.Write(": ");
		writer.Write('"');
		writer.Write(byteString.ToBase64());
		writer.Write('"');
		writer.Write(" }");
	}

	private void WriteStruct(TextWriter writer, IMessage message)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		writer.Write("{ ");
		IDictionary val = (IDictionary)message.Descriptor.Fields[1].Accessor.GetValue(message);
		bool flag = true;
		IDictionaryEnumerator enumerator = val.GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				DictionaryEntry val2 = (DictionaryEntry)((IEnumerator)enumerator).Current;
				string text = (string)(String)val2.Key;
				IMessage message2 = (IMessage)val2.Value;
				if (String.IsNullOrEmpty(text) || message2 == null)
				{
					throw new InvalidOperationException("Struct fields cannot have an empty key or a null value.");
				}
				if (!flag)
				{
					writer.Write(", ");
				}
				WriteString(writer, text);
				writer.Write(": ");
				WriteStructFieldValue(writer, message2);
				flag = false;
			}
		}
		finally
		{
			IDisposable val3 = (IDisposable)(object)((enumerator is IDisposable) ? enumerator : null);
			if (val3 != null)
			{
				val3.Dispose();
			}
		}
		writer.Write(flag ? "}" : " }");
	}

	private unsafe void WriteStructFieldValue(TextWriter writer, IMessage message)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		FieldDescriptor caseFieldDescriptor = message.Descriptor.Oneofs[0].Accessor.GetCaseFieldDescriptor(message);
		if (caseFieldDescriptor == null)
		{
			throw new InvalidOperationException("Value message must contain a value for the oneof.");
		}
		object value = caseFieldDescriptor.Accessor.GetValue(message);
		switch (caseFieldDescriptor.FieldNumber)
		{
		case 2:
		case 3:
		case 4:
			WriteValue(writer, value);
			break;
		case 5:
		case 6:
		{
			IMessage message2 = (IMessage)caseFieldDescriptor.Accessor.GetValue(message);
			WriteWellKnownTypeValue(writer, message2.Descriptor, message2);
			break;
		}
		case 1:
			WriteNull(writer);
			break;
		default:
		{
			int fieldNumber = caseFieldDescriptor.FieldNumber;
			throw new InvalidOperationException(String.Concat("Unexpected case in struct field: ", ((Int32*)(&fieldNumber))->ToString()));
		}
		}
	}

	internal void WriteList(TextWriter writer, IList list)
	{
		writer.Write("[ ");
		bool flag = true;
		IEnumerator enumerator = ((IEnumerable)list).GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				object current = enumerator.Current;
				if (!flag)
				{
					writer.Write(", ");
				}
				WriteValue(writer, current);
				flag = false;
			}
		}
		finally
		{
			IDisposable val = (IDisposable)(object)((enumerator is IDisposable) ? enumerator : null);
			if (val != null)
			{
				val.Dispose();
			}
		}
		writer.Write(flag ? "]" : " ]");
	}

	internal void WriteDictionary(TextWriter writer, IDictionary dictionary)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		writer.Write("{ ");
		bool flag = true;
		IDictionaryEnumerator enumerator = dictionary.GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				DictionaryEntry val = (DictionaryEntry)((IEnumerator)enumerator).Current;
				if (!flag)
				{
					writer.Write(", ");
				}
				string text;
				if (val.Key is String)
				{
					text = (string)(String)val.Key;
				}
				else if (val.Key is Boolean)
				{
					text = (((int)(Boolean)val.Key != 0) ? "true" : "false");
				}
				else
				{
					if (!(val.Key is Int32) && !((val.Key is UInt32) | (val.Key is Int64)) && !(val.Key is UInt64))
					{
						if (val.Key == null)
						{
							throw new ArgumentException("Dictionary has entry with null key");
						}
						Type type = val.Key.GetType();
						throw new ArgumentException(String.Concat("Unhandled dictionary key type: ", (type != null) ? ((Object)type).ToString() : null));
					}
					text = ((IFormattable)val.Key).ToString("d", (IFormatProvider)(object)CultureInfo.InvariantCulture);
				}
				WriteString(writer, text);
				writer.Write(": ");
				WriteValue(writer, val.Value);
				flag = false;
			}
		}
		finally
		{
			IDisposable val2 = (IDisposable)(object)((enumerator is IDisposable) ? enumerator : null);
			if (val2 != null)
			{
				val2.Dispose();
			}
		}
		writer.Write(flag ? "}" : " }");
	}

	internal static void WriteString(TextWriter writer, string text)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		writer.Write('"');
		for (int i = 0; i < text.Length; i++)
		{
			char c = text[i];
			if (c < '\u00a0')
			{
				writer.Write(CommonRepresentations[(uint)c]);
				continue;
			}
			if (Char.IsHighSurrogate(c))
			{
				i++;
				if (i == text.Length || !Char.IsLowSurrogate(text[i]))
				{
					throw new ArgumentException("String contains low surrogate not followed by high surrogate");
				}
				HexEncodeUtf16CodeUnit(writer, c);
				HexEncodeUtf16CodeUnit(writer, text[i]);
				continue;
			}
			if (Char.IsLowSurrogate(c))
			{
				throw new ArgumentException("String contains high surrogate not preceded by low surrogate");
			}
			switch ((uint)c)
			{
			case 173u:
			case 1757u:
			case 1807u:
			case 6068u:
			case 6069u:
			case 65279u:
			case 65529u:
			case 65530u:
			case 65531u:
				HexEncodeUtf16CodeUnit(writer, c);
				continue;
			}
			if ((c >= '\u0600' && c <= '\u0603') || (c >= '\u200b' && c <= '\u200f') || (c >= '\u2028' && c <= '\u202e') || (c >= '\u2060' && c <= '\u2064') || (c >= '\u206a' && c <= '\u206f'))
			{
				HexEncodeUtf16CodeUnit(writer, c);
			}
			else
			{
				writer.Write(c);
			}
		}
		writer.Write('"');
	}

	private static void HexEncodeUtf16CodeUnit(TextWriter writer, char c)
	{
		writer.Write("\\u");
		writer.Write("0123456789abcdef"[((int)c >> 12) & 0xF]);
		writer.Write("0123456789abcdef"[((int)c >> 8) & 0xF]);
		writer.Write("0123456789abcdef"[((int)c >> 4) & 0xF]);
		writer.Write("0123456789abcdef"[c & 0xF]);
	}
}
