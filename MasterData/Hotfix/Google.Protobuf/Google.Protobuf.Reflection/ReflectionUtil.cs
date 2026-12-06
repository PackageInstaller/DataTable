using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Google.Protobuf.Reflection;

internal static class ReflectionUtil : Object
{
	private interface IReflectionHelper
	{
		Func<IMessage, int> CreateFuncIMessageInt32(MethodInfo method);

		Action<IMessage> CreateActionIMessage(MethodInfo method);

		Func<IMessage, object> CreateFuncIMessageObject(MethodInfo method);

		Action<IMessage, object> CreateActionIMessageObject(MethodInfo method);

		Func<IMessage, bool> CreateFuncIMessageBool(MethodInfo method);
	}

	internal interface IExtensionReflectionHelper
	{
		object GetExtension(IMessage message);

		void SetExtension(IMessage message, object value);

		bool HasExtension(IMessage message);

		void ClearExtension(IMessage message);
	}

	private interface IExtensionSetReflector
	{
		Func<IMessage, bool> CreateIsInitializedCaller();
	}

	private class ReflectionHelper<T1, T2> : Object, IReflectionHelper
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass0_0 : Object
		{
			public Func<T1, int> del;

			public _003C_003Ec__DisplayClass0_0()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0x78*/;
			}

			internal int _003CCreateFuncIMessageInt32_003Eb__0(IMessage message)
			{
				return del.Invoke((T1)message);
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass0_1 : Object
		{
			public Func<T1, T2> del;

			public _003C_003Ec__DisplayClass0_1()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0x78*/;
			}

			internal int _003CCreateFuncIMessageInt32_003Eb__1(IMessage message)
			{
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Expected I4, but got Unknown
				return (int)(Int32)(object)del.Invoke((T1)message);
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass1_0 : Object
		{
			public Action<T1> del;

			public _003C_003Ec__DisplayClass1_0()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0x78*/;
			}

			internal void _003CCreateActionIMessage_003Eb__0(IMessage message)
			{
				del.Invoke((T1)message);
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass2_0 : Object
		{
			public Func<T1, T2> del;

			public _003C_003Ec__DisplayClass2_0()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0x78*/;
			}

			internal object _003CCreateFuncIMessageObject_003Eb__0(IMessage message)
			{
				return del.Invoke((T1)message);
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass3_0 : Object
		{
			public Action<T1, T2> del;

			public _003C_003Ec__DisplayClass3_0()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0x78*/;
			}

			internal void _003CCreateActionIMessageObject_003Eb__0(IMessage message, object arg)
			{
				del.Invoke((T1)message, (T2)arg);
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass4_0 : Object
		{
			public Func<T1, bool> del;

			public _003C_003Ec__DisplayClass4_0()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0x78*/;
			}

			internal bool _003CCreateFuncIMessageBool_003Eb__0(IMessage message)
			{
				return del.Invoke((T1)message);
			}
		}

		public Func<IMessage, int> CreateFuncIMessageInt32(MethodInfo method)
		{
			if (CanConvertEnumFuncToInt32Func)
			{
				return new _003C_003Ec__DisplayClass0_0
				{
					del = (Func<T1, int>)(object)method.CreateDelegate(typeof(Func<T1, int>))
				}._003CCreateFuncIMessageInt32_003Eb__0;
			}
			return new _003C_003Ec__DisplayClass0_1
			{
				del = (Func<T1, T2>)(object)method.CreateDelegate(typeof(Func<T1, T2>))
			}._003CCreateFuncIMessageInt32_003Eb__1;
		}

		public Action<IMessage> CreateActionIMessage(MethodInfo method)
		{
			return new _003C_003Ec__DisplayClass1_0
			{
				del = (Action<T1>)(object)method.CreateDelegate(typeof(Action<T1>))
			}._003CCreateActionIMessage_003Eb__0;
		}

		public Func<IMessage, object> CreateFuncIMessageObject(MethodInfo method)
		{
			return new _003C_003Ec__DisplayClass2_0
			{
				del = (Func<T1, T2>)(object)method.CreateDelegate(typeof(Func<T1, T2>))
			}._003CCreateFuncIMessageObject_003Eb__0;
		}

		public Action<IMessage, object> CreateActionIMessageObject(MethodInfo method)
		{
			return new _003C_003Ec__DisplayClass3_0
			{
				del = (Action<T1, T2>)(object)method.CreateDelegate(typeof(Action<T1, T2>))
			}._003CCreateActionIMessageObject_003Eb__0;
		}

		public Func<IMessage, bool> CreateFuncIMessageBool(MethodInfo method)
		{
			return new _003C_003Ec__DisplayClass4_0
			{
				del = (Func<T1, bool>)(object)method.CreateDelegate(typeof(Func<T1, bool>))
			}._003CCreateFuncIMessageBool_003Eb__0;
		}

		public ReflectionHelper()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}
	}

	private class ExtensionReflectionHelper<T1, T3> : Object, IExtensionReflectionHelper where T1 : IExtendableMessage<T1>
	{
		private readonly Extension extension;

		public ExtensionReflectionHelper(Extension extension)
		{
			this.extension = extension;
		}

		public object GetExtension(IMessage message)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			if (!(message is T1 val))
			{
				throw new InvalidCastException("Cannot access extension on message that isn't IExtensionMessage");
			}
			if (extension is Extension<T1, T3>)
			{
				Extension<T1, T3> obj = extension as Extension<T1, T3>;
				return val.GetExtension(obj);
			}
			if (extension is RepeatedExtension<T1, T3>)
			{
				RepeatedExtension<T1, T3> obj2 = extension as RepeatedExtension<T1, T3>;
				return val.GetOrInitializeExtension(obj2);
			}
			throw new InvalidCastException("The provided extension is not a valid extension identifier type");
		}

		public bool HasExtension(IMessage message)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			if (!(message is T1 val))
			{
				throw new InvalidCastException("Cannot access extension on message that isn't IExtensionMessage");
			}
			if (extension is Extension<T1, T3>)
			{
				return val.HasExtension(extension as Extension<T1, T3>);
			}
			if (extension is RepeatedExtension<T1, T3>)
			{
				throw new InvalidOperationException("HasValue is not implemented for repeated extensions");
			}
			throw new InvalidCastException("The provided extension is not a valid extension identifier type");
		}

		public void SetExtension(IMessage message, object value)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			if (!(message is T1 val))
			{
				throw new InvalidCastException("Cannot access extension on message that isn't IExtensionMessage");
			}
			if (extension is Extension<T1, T3>)
			{
				val.SetExtension(extension as Extension<T1, T3>, (T3)value);
				return;
			}
			if (extension is RepeatedExtension<T1, T3>)
			{
				throw new InvalidOperationException("SetValue is not implemented for repeated extensions");
			}
			throw new InvalidCastException("The provided extension is not a valid extension identifier type");
		}

		public void ClearExtension(IMessage message)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			if (!(message is T1 val))
			{
				throw new InvalidCastException("Cannot access extension on message that isn't IExtensionMessage");
			}
			if (extension is Extension<T1, T3>)
			{
				Extension<T1, T3> obj = extension as Extension<T1, T3>;
				val.ClearExtension(obj);
				return;
			}
			if (extension is RepeatedExtension<T1, T3>)
			{
				RepeatedExtension<T1, T3> obj2 = extension as RepeatedExtension<T1, T3>;
				val.GetExtension(obj2).Clear();
				return;
			}
			throw new InvalidCastException("The provided extension is not a valid extension identifier type");
		}
	}

	private class ExtensionSetReflector<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.NonPublicProperties)] T1> : Object, IExtensionSetReflector where T1 : IExtendableMessage<T1>
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass0_0 : Object
		{
			public Func<T1, ExtensionSet<T1>> getFunc;

			public Func<ExtensionSet<T1>, bool> initializedFunc;

			public _003C_003Ec__DisplayClass0_0()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0x78*/;
			}

			internal bool _003CCreateIsInitializedCaller_003Eb__0(IMessage m)
			{
				ExtensionSet<T1> extensionSet = getFunc.Invoke((T1)m);
				if (extensionSet != null)
				{
					return ((Func<ExtensionSet<ExtensionSet<T1>>, bool>)(object)initializedFunc).Invoke((ExtensionSet<ExtensionSet<T1>>)(object)extensionSet);
				}
				return true;
			}
		}

		public Func<IMessage, bool> CreateIsInitializedCaller()
		{
			_003C_003Ec__DisplayClass0_0 obj = new _003C_003Ec__DisplayClass0_0();
			PropertyInfo declaredProperty = IntrospectionExtensions.GetTypeInfo(typeof(T1)).GetDeclaredProperty("_Extensions");
			obj.getFunc = (Func<T1, ExtensionSet<T1>>)(object)declaredProperty.GetMethod.CreateDelegate(typeof(Func<T1, ExtensionSet<T1>>));
			obj.initializedFunc = (Func<ExtensionSet<T1>, bool>)(object)IntrospectionExtensions.GetTypeInfo(typeof(ExtensionSet<T1>)).GetDeclaredMethod("IsInitialized").CreateDelegate(typeof(Func<ExtensionSet<T1>, bool>));
			return (IMessage m) =>
			{
				ExtensionSet<T1> extensionSet = obj.getFunc.Invoke((T1)m);
				return extensionSet == null || ((Func<ExtensionSet<ExtensionSet<T1>>, bool>)(object)obj.initializedFunc).Invoke((ExtensionSet<ExtensionSet<T1>>)(object)extensionSet);
			};
		}

		public ExtensionSetReflector()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}
	}

	public enum SampleEnum : Enum
	{
		X
	}

	internal static readonly Type[] EmptyTypes;

	private static bool CanConvertEnumFuncToInt32Func { get; }

	static ReflectionUtil()
	{
		EmptyTypes = new Type[0];
		CanConvertEnumFuncToInt32Func = CheckCanConvertEnumFuncToInt32Func();
		ForceInitialize<string>();
		ForceInitialize<int>();
		ForceInitialize<long>();
		ForceInitialize<uint>();
		ForceInitialize<ulong>();
		ForceInitialize<float>();
		ForceInitialize<double>();
		ForceInitialize<bool>();
		ForceInitialize<Nullable<int>>();
		ForceInitialize<Nullable<long>>();
		ForceInitialize<Nullable<uint>>();
		ForceInitialize<Nullable<ulong>>();
		ForceInitialize<Nullable<float>>();
		ForceInitialize<Nullable<double>>();
		ForceInitialize<Nullable<bool>>();
		ForceInitialize<SampleEnum>();
		SampleEnumMethod();
	}

	internal static void ForceInitialize<T>()
	{
		new ReflectionHelper<IMessage, T>();
	}

	internal static Func<IMessage, object> CreateFuncIMessageObject(MethodInfo method)
	{
		return GetReflectionHelper(((MemberInfo)method).DeclaringType, method.ReturnType).CreateFuncIMessageObject(method);
	}

	internal static Func<IMessage, int> CreateFuncIMessageInt32(MethodInfo method)
	{
		return GetReflectionHelper(((MemberInfo)method).DeclaringType, method.ReturnType).CreateFuncIMessageInt32(method);
	}

	internal static Action<IMessage, object> CreateActionIMessageObject(MethodInfo method)
	{
		return GetReflectionHelper(((MemberInfo)method).DeclaringType, ((MethodBase)method).GetParameters()[0].ParameterType).CreateActionIMessageObject(method);
	}

	internal static Action<IMessage> CreateActionIMessage(MethodInfo method)
	{
		return GetReflectionHelper(((MemberInfo)method).DeclaringType, typeof(Object)).CreateActionIMessage(method);
	}

	internal static Func<IMessage, bool> CreateFuncIMessageBool(MethodInfo method)
	{
		return GetReflectionHelper(((MemberInfo)method).DeclaringType, method.ReturnType).CreateFuncIMessageBool(method);
	}

	[UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Type parameter members are preserved with DynamicallyAccessedMembers on GeneratedClrTypeInfo.ctor clrType parameter.")]
	internal static Func<IMessage, bool> CreateIsInitializedCaller([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicMethods | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.NonPublicProperties)] Type msg)
	{
		return ((IExtensionSetReflector)Activator.CreateInstance(typeof(ExtensionSetReflector<>).MakeGenericType(new Type[1] { msg }))).CreateIsInitializedCaller();
	}

	[UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Type parameter members are preserved with DynamicallyAccessedMembers on GeneratedClrTypeInfo.ctor clrType parameter.")]
	internal static IExtensionReflectionHelper CreateExtensionHelper(Extension extension)
	{
		return (IExtensionReflectionHelper)Activator.CreateInstance(typeof(ExtensionReflectionHelper<, >).MakeGenericType(new Type[2]
		{
			extension.TargetType,
			((Object)extension).GetType().GenericTypeArguments[1]
		}), (object[])(object)new Object[1] { extension });
	}

	[UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Type parameter members are preserved with DynamicallyAccessedMembers on GeneratedClrTypeInfo.ctor clrType parameter.")]
	private static IReflectionHelper GetReflectionHelper(Type t1, Type t2)
	{
		return (IReflectionHelper)Activator.CreateInstance(typeof(ReflectionHelper<, >).MakeGenericType(new Type[2] { t1, t2 }));
	}

	private static bool CheckCanConvertEnumFuncToInt32Func()
	{
		try
		{
			typeof(ReflectionUtil).GetMethod("SampleEnumMethod").CreateDelegate(typeof(Func<int>));
			return true;
		}
		catch (ArgumentException)
		{
			return false;
		}
	}

	public static SampleEnum SampleEnumMethod()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}
}
