namespace System.Reflection.Emit
{
	public sealed class DynamicMethod : MethodInfo
	{
		public override MethodAttributes Attributes
		{
			get
			{
				throw new PlatformNotSupportedException();
			}
		}

		public override CallingConventions CallingConvention
		{
			get
			{
				throw new PlatformNotSupportedException();
			}
		}

		public override Type DeclaringType
		{
			get
			{
				throw new PlatformNotSupportedException();
			}
		}

		public override Module Module
		{
			get
			{
				throw new PlatformNotSupportedException();
			}
		}

		public override string Name
		{
			get
			{
				throw new PlatformNotSupportedException();
			}
		}

		public override ParameterInfo ReturnParameter
		{
			get
			{
				throw new PlatformNotSupportedException();
			}
		}

		public override Type ReturnType
		{
			get
			{
				throw new PlatformNotSupportedException();
			}
		}

		public override RuntimeMethodHandle MethodHandle
		{
			get
			{
				throw new PlatformNotSupportedException();
			}
		}

		public override Type ReflectedType
		{
			get
			{
				throw new PlatformNotSupportedException();
			}
		}

		public override ICustomAttributeProvider ReturnTypeCustomAttributes
		{
			get
			{
				throw new PlatformNotSupportedException();
			}
		}

		public DynamicMethod(string name, MethodAttributes attributes, CallingConventions callingConvention, Type returnType, Type[] parameterTypes, Type owner, bool skipVisibility)
		{
			throw new PlatformNotSupportedException();
		}

		public ILGenerator GetILGenerator(int streamSize)
		{
			throw new PlatformNotSupportedException();
		}

		public override ParameterInfo[] GetParameters()
		{
			throw new PlatformNotSupportedException();
		}

		public sealed override Delegate CreateDelegate(Type delegateType)
		{
			throw new PlatformNotSupportedException();
		}

		public sealed override Delegate CreateDelegate(Type delegateType, object target)
		{
			throw new PlatformNotSupportedException();
		}

		public override object[] GetCustomAttributes(bool inherit)
		{
			throw new PlatformNotSupportedException();
		}

		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			throw new PlatformNotSupportedException();
		}

		public override MethodImplAttributes GetMethodImplementationFlags()
		{
			throw new PlatformNotSupportedException();
		}

		public override MethodInfo GetBaseDefinition()
		{
			throw new PlatformNotSupportedException();
		}

		public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			throw new PlatformNotSupportedException();
		}

		public override bool IsDefined(Type attributeType, bool inherit)
		{
			throw new PlatformNotSupportedException();
		}

		public override string ToString()
		{
			throw new PlatformNotSupportedException();
		}
	}
}
