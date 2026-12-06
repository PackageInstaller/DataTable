using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Google.Protobuf.Reflection;

internal sealed class SingleFieldAccessor : FieldAccessorBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3_0 : Object
	{
		public SingleFieldAccessor _003C_003E4__this;

		public FieldDescriptor descriptor;

		public _003C_003Ec__DisplayClass3_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		internal bool _003C_002Ector_003Eb__0(IMessage message)
		{
			return _003C_003E4__this.GetValue(message) != null;
		}

		internal void _003C_002Ector_003Eb__1(IMessage message)
		{
			_003C_003E4__this.SetValue(message, null);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3_1 : Object
	{
		public OneofAccessor oneofAccessor;

		public _003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass3_1()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		internal bool _003C_002Ector_003Eb__2(IMessage message)
		{
			return oneofAccessor.GetCaseFieldDescriptor(message) == CS_0024_003C_003E8__locals1.descriptor;
		}

		internal void _003C_002Ector_003Eb__3(IMessage message)
		{
			if (oneofAccessor.GetCaseFieldDescriptor(message) == CS_0024_003C_003E8__locals1.descriptor)
			{
				oneofAccessor.Clear(message);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3_2 : Object
	{
		public object defaultValue;

		public _003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals2;

		public _003C_003Ec__DisplayClass3_2()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		internal void _003C_002Ector_003Eb__5(IMessage message)
		{
			CS_0024_003C_003E8__locals2._003C_003E4__this.SetValue(message, defaultValue);
		}
	}

	private readonly Action<IMessage, object> setValueDelegate;

	private readonly Action<IMessage> clearDelegate;

	private readonly Func<IMessage, bool> hasDelegate;

	internal SingleFieldAccessor([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicMethods | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.NonPublicProperties)] Type messageType, PropertyInfo property, FieldDescriptor descriptor)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals17 = new _003C_003Ec__DisplayClass3_0
		{
			descriptor = descriptor
		};
		base._002Ector(property, CS_0024_003C_003E8__locals17.descriptor);
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		if (!property.CanWrite)
		{
			throw new ArgumentException("Not all required properties/methods available");
		}
		setValueDelegate = ReflectionUtil.CreateActionIMessageObject(property.GetSetMethod());
		if (CS_0024_003C_003E8__locals17.descriptor.FieldType == FieldType.Message)
		{
			hasDelegate = (IMessage message) => CS_0024_003C_003E8__locals17._003C_003E4__this.GetValue(message) != null;
			clearDelegate = (IMessage message) =>
			{
				CS_0024_003C_003E8__locals17._003C_003E4__this.SetValue(message, null);
			};
		}
		else if (CS_0024_003C_003E8__locals17.descriptor.RealContainingOneof != null)
		{
			_003C_003Ec__DisplayClass3_1 CS_0024_003C_003E8__locals22 = new _003C_003Ec__DisplayClass3_1();
			CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals17;
			CS_0024_003C_003E8__locals22.oneofAccessor = CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals1.descriptor.RealContainingOneof.Accessor;
			hasDelegate = (IMessage message) => CS_0024_003C_003E8__locals22.oneofAccessor.GetCaseFieldDescriptor(message) == CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals1.descriptor;
			clearDelegate = (IMessage message) =>
			{
				if (CS_0024_003C_003E8__locals22.oneofAccessor.GetCaseFieldDescriptor(message) == CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals1.descriptor)
				{
					CS_0024_003C_003E8__locals22.oneofAccessor.Clear(message);
				}
			};
		}
		else if (CS_0024_003C_003E8__locals17.descriptor.File.Syntax == Syntax.Proto2 || CS_0024_003C_003E8__locals17.descriptor.Proto.Proto3Optional)
		{
			MethodInfo getMethod = RuntimeReflectionExtensions.GetRuntimeProperty(messageType, String.Concat("Has", ((MemberInfo)property).Name)).GetMethod;
			if (getMethod == (MethodInfo)null)
			{
				throw new ArgumentException("Not all required properties/methods are available");
			}
			hasDelegate = ReflectionUtil.CreateFuncIMessageBool(getMethod);
			MethodInfo runtimeMethod = RuntimeReflectionExtensions.GetRuntimeMethod(messageType, String.Concat("Clear", ((MemberInfo)property).Name), ReflectionUtil.EmptyTypes);
			if (runtimeMethod == (MethodInfo)null)
			{
				throw new ArgumentException("Not all required properties/methods are available");
			}
			clearDelegate = ReflectionUtil.CreateActionIMessage(runtimeMethod);
		}
		else
		{
			_003C_003Ec__DisplayClass3_2 CS_0024_003C_003E8__locals24 = new _003C_003Ec__DisplayClass3_2
			{
				CS_0024_003C_003E8__locals2 = CS_0024_003C_003E8__locals17
			};
			hasDelegate = (IMessage message) =>
			{
				//IL_0005: Unknown result type (might be due to invalid IL or missing references)
				throw new InvalidOperationException("Presence is not implemented for this field");
			};
			CS_0024_003C_003E8__locals24.defaultValue = GetDefaultValue(CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals2.descriptor);
			clearDelegate = (IMessage message) =>
			{
				CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals2._003C_003E4__this.SetValue(message, CS_0024_003C_003E8__locals24.defaultValue);
			};
		}
	}

	private static object GetDefaultValue(FieldDescriptor descriptor)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		switch (descriptor.FieldType)
		{
		case FieldType.Bool:
			return (object)(Boolean)0;
		case FieldType.Bytes:
			return ByteString.Empty;
		case FieldType.String:
			return "";
		case FieldType.Double:
			return 0.0;
		case FieldType.Int32:
		case FieldType.SFixed32:
		case FieldType.SInt32:
		case FieldType.Enum:
			return 0;
		case FieldType.Fixed32:
		case FieldType.UInt32:
			return (object)(UInt32)0;
		case FieldType.UInt64:
		case FieldType.Fixed64:
			return (object)(UInt64)0;
		case FieldType.Int64:
		case FieldType.SFixed64:
		case FieldType.SInt64:
			return (object)(Int64)0;
		case FieldType.Float:
			return 0f;
		case FieldType.Group:
		case FieldType.Message:
			return null;
		default:
			throw new ArgumentException("Invalid field type");
		}
	}

	public override void Clear(IMessage message)
	{
		clearDelegate.Invoke(message);
	}

	public override bool HasValue(IMessage message)
	{
		return hasDelegate.Invoke(message);
	}

	public override void SetValue(IMessage message, object value)
	{
		setValueDelegate.Invoke(message, value);
	}
}
