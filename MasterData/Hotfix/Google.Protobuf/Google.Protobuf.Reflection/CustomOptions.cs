using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

public sealed class CustomOptions : Object
{
	private const string UnreferencedCodeMessage = "CustomOptions is incompatible with trimming.";

	private static readonly object[] EmptyParameters = (object[])(object)new Object[0];

	private readonly IDictionary<int, IExtensionValue> values;

	internal CustomOptions(IDictionary<int, IExtensionValue> values)
	{
		this.values = values;
	}

	[RequiresUnreferencedCode("CustomOptions is incompatible with trimming.")]
	public bool TryGetBool(int field, out bool value)
	{
		return TryGetPrimitiveValue<bool>(field, out value);
	}

	[RequiresUnreferencedCode("CustomOptions is incompatible with trimming.")]
	public unsafe bool TryGetInt32(int field, out int value)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		Unsafe.Read<object>((void*)(nint)/*Error near IL_0005: Stack underflow*/);
		/*Error near IL_0005: Invalid branch target*/;
	}

	[RequiresUnreferencedCode("CustomOptions is incompatible with trimming.")]
	public unsafe bool TryGetInt64(int field, out long value)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0005: Stack underflow*/ = /*Error near IL_0005: Stack underflow*/;
		/*Error near IL_0005: Invalid branch target*/;
	}

	[RequiresUnreferencedCode("CustomOptions is incompatible with trimming.")]
	public bool TryGetFixed32(int field, out uint value)
	{
		return TryGetUInt32(field, out value);
	}

	[RequiresUnreferencedCode("CustomOptions is incompatible with trimming.")]
	public bool TryGetFixed64(int field, out ulong value)
	{
		return TryGetUInt64(field, out value);
	}

	[RequiresUnreferencedCode("CustomOptions is incompatible with trimming.")]
	public bool TryGetSFixed32(int field, out int value)
	{
		return TryGetInt32(field, out value);
	}

	[RequiresUnreferencedCode("CustomOptions is incompatible with trimming.")]
	public bool TryGetSFixed64(int field, out long value)
	{
		return TryGetInt64(field, out value);
	}

	[RequiresUnreferencedCode("CustomOptions is incompatible with trimming.")]
	public unsafe bool TryGetSInt32(int field, out int value)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		Unsafe.Read<object>((void*)(nint)/*Error near IL_0005: Stack underflow*/);
		/*Error near IL_0005: Invalid branch target*/;
	}

	[RequiresUnreferencedCode("CustomOptions is incompatible with trimming.")]
	public unsafe bool TryGetSInt64(int field, out long value)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0005: Stack underflow*/ = /*Error near IL_0005: Stack underflow*/;
		/*Error near IL_0005: Invalid branch target*/;
	}

	[RequiresUnreferencedCode("CustomOptions is incompatible with trimming.")]
	public bool TryGetUInt32(int field, out uint value)
	{
		return TryGetPrimitiveValue<uint>(field, out value);
	}

	[RequiresUnreferencedCode("CustomOptions is incompatible with trimming.")]
	public bool TryGetUInt64(int field, out ulong value)
	{
		return TryGetPrimitiveValue<ulong>(field, out value);
	}

	[RequiresUnreferencedCode("CustomOptions is incompatible with trimming.")]
	public bool TryGetFloat(int field, out float value)
	{
		return TryGetPrimitiveValue<float>(field, out value);
	}

	[RequiresUnreferencedCode("CustomOptions is incompatible with trimming.")]
	public bool TryGetDouble(int field, out double value)
	{
		return TryGetPrimitiveValue<double>(field, out value);
	}

	[RequiresUnreferencedCode("CustomOptions is incompatible with trimming.")]
	public bool TryGetString(int field, out string value)
	{
		return TryGetPrimitiveValue<string>(field, out value);
	}

	[RequiresUnreferencedCode("CustomOptions is incompatible with trimming.")]
	public bool TryGetBytes(int field, out ByteString value)
	{
		return TryGetPrimitiveValue<ByteString>(field, out value);
	}

	[RequiresUnreferencedCode("CustomOptions is incompatible with trimming.")]
	public bool TryGetMessage<T>(int field, out T value) where T : class, IMessage, new()
	{
		if (values == null)
		{
			value = null;
			return false;
		}
		IExtensionValue extensionValue = default;
		if (values.TryGetValue(field, ref extensionValue))
		{
			if (extensionValue is ExtensionValue<T>)
			{
				ByteString data = (extensionValue as ExtensionValue<T>).GetValue().ToByteString();
				value = new T();
				value.MergeFrom(data);
				return true;
			}
			if (extensionValue is RepeatedExtensionValue<T>)
			{
				RepeatedExtensionValue<T> repeatedExtensionValue = extensionValue as RepeatedExtensionValue<T>;
				value = Enumerable.Aggregate<ByteString, T>(Enumerable.Select<T, ByteString>((IEnumerable<T>)repeatedExtensionValue.GetValue(), (Func<T, ByteString>)((T v) => v.ToByteString())), new T(), (Func<T, ByteString, T>)((T t, ByteString b) =>
				{
					t.MergeFrom(b);
					return t;
				}));
				return true;
			}
		}
		value = null;
		return false;
	}

	[RequiresUnreferencedCode("CustomOptions is incompatible with trimming.")]
	private bool TryGetPrimitiveValue<T>(int field, out T value)
	{
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected Obj, but got Unknown
		if (values == null)
		{
			value = default;
			return false;
		}
		IExtensionValue extensionValue = default;
		if (values.TryGetValue(field, ref extensionValue))
		{
			if (extensionValue is ExtensionValue<T>)
			{
				ExtensionValue<T> extensionValue2 = extensionValue as ExtensionValue<T>;
				value = extensionValue2.GetValue();
				return true;
			}
			if (extensionValue is RepeatedExtensionValue<T>)
			{
				RepeatedExtensionValue<T> repeatedExtensionValue = extensionValue as RepeatedExtensionValue<T>;
				if (repeatedExtensionValue.GetValue().Count != 0)
				{
					RepeatedField<T> value2 = repeatedExtensionValue.GetValue();
					value = value2[value2.Count - 1];
					return true;
				}
			}
			else
			{
				Type type = ((Object)extensionValue).GetType();
				if (type.GetGenericTypeDefinition() == typeof(ExtensionValue<>))
				{
					TypeInfo typeInfo = IntrospectionExtensions.GetTypeInfo(type);
					Type[] genericTypeArguments = ((Type)typeInfo).GenericTypeArguments;
					if (genericTypeArguments.Length == 1 && ((Type)IntrospectionExtensions.GetTypeInfo(genericTypeArguments[0])).IsEnum)
					{
						value = (T)((MethodBase)typeInfo.GetDeclaredMethod("GetValue")).Invoke((object)extensionValue, EmptyParameters);
						return true;
					}
				}
				else if (type.GetGenericTypeDefinition() == typeof(RepeatedExtensionValue<>))
				{
					TypeInfo typeInfo2 = IntrospectionExtensions.GetTypeInfo(type);
					Type[] genericTypeArguments2 = ((Type)typeInfo2).GenericTypeArguments;
					if (genericTypeArguments2.Length == 1 && ((Type)IntrospectionExtensions.GetTypeInfo(genericTypeArguments2[0])).IsEnum)
					{
						IList val = (IList)((MethodBase)typeInfo2.GetDeclaredMethod("GetValue")).Invoke((object)extensionValue, EmptyParameters);
						if (((ICollection)val).Count != 0)
						{
							value = (T)val[((ICollection)val).Count - 1];
							return true;
						}
					}
				}
			}
		}
		value = default;
		return false;
	}
}
