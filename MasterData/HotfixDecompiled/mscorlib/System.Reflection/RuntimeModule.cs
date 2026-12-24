namespace System.Reflection
{
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	[ComDefaultInterface(typeof(_Module))]
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.None)]
	internal class RuntimeModule : Module
	{
		internal IntPtr _impl;

		internal Assembly assembly;

		internal string fqname;

		internal string name;

		internal string scopename;

		internal bool is_resource;

		internal int token;

		public override Assembly Assembly => assembly;

		public override string Name => name;

		public override string ScopeName => scopename;

		public override Guid ModuleVersionId => GetModuleVersionId();

		internal IntPtr MonoModule => _impl;

		public override bool IsResource()
		{
			return is_resource;
		}

		public override object[] GetCustomAttributes(bool inherit)
		{
			return MonoCustomAttrs.GetCustomAttributes(this, inherit);
		}

		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return MonoCustomAttrs.GetCustomAttributes(this, attributeType, inherit);
		}

		internal override ModuleHandle GetModuleHandleImpl()
		{
			return new ModuleHandle(_impl);
		}

		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return MonoCustomAttrs.IsDefined(this, attributeType, inherit);
		}

		public override MemberInfo ResolveMember(int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments)
		{
			return ResolveMember(this, _impl, metadataToken, genericTypeArguments, genericMethodArguments);
		}

		internal static MemberInfo ResolveMember(Module module, IntPtr monoModule, int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments)
		{
			MemberInfo memberInfo = ResolveMemberToken(monoModule, metadataToken, ptrs_from_types(genericTypeArguments), ptrs_from_types(genericMethodArguments), out var error);
			if (memberInfo == null)
			{
				throw resolve_token_exception(module.Name, metadataToken, error, "MemberInfo");
			}
			return memberInfo;
		}

		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			UnitySerializationHolder.GetUnitySerializationInfo(info, 5, ScopeName, GetRuntimeAssembly());
		}

		internal RuntimeAssembly GetRuntimeAssembly()
		{
			return (RuntimeAssembly)assembly;
		}

		internal override Guid GetModuleVersionId()
		{
			byte[] array = new byte[16];
			GetGuidInternal(_impl, array);
			return new Guid(array);
		}

		internal static Exception resolve_token_exception(string name, int metadataToken, ResolveTokenError error, string tokenType)
		{
			if (error == ResolveTokenError.OutOfRange)
			{
				return new ArgumentOutOfRangeException("metadataToken", $"Token 0x{metadataToken:x} is not valid in the scope of module {name}");
			}
			return new ArgumentException($"Token 0x{metadataToken:x} is not a valid {tokenType} token in the scope of module {name}", "metadataToken");
		}

		internal static IntPtr[] ptrs_from_types(Type[] types)
		{
			if (types == null)
			{
				return null;
			}
			IntPtr[] array = new IntPtr[types.Length];
			for (int i = 0; i < types.Length; i++)
			{
				if (types[i] == null)
				{
					throw new ArgumentException();
				}
				array[i] = types[i].TypeHandle.Value;
			}
			return array;
		}

		[MethodImpl((MethodImplOptions)4096)]
		internal static extern IntPtr GetHINSTANCE(IntPtr module);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void GetGuidInternal(IntPtr module, byte[] guid);

		[MethodImpl((MethodImplOptions)4096)]
		internal static extern MemberInfo ResolveMemberToken(IntPtr module, int token, IntPtr[] type_args, IntPtr[] method_args, out ResolveTokenError error);
	}
}
