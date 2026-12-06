using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Google.Protobuf.Reflection;

public sealed class OneofAccessor : Object
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0 : Object
	{
		public OneofDescriptor descriptor;

		public _003C_003Ec__DisplayClass4_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		internal int _003CForSyntheticOneof_003Eb__0(IMessage message)
		{
			if (!descriptor.Fields[0].Accessor.HasValue(message))
			{
				return 0;
			}
			return descriptor.Fields[0].FieldNumber;
		}

		internal void _003CForSyntheticOneof_003Eb__1(IMessage message)
		{
			descriptor.Fields[0].Accessor.Clear(message);
		}
	}

	private readonly Func<IMessage, int> caseDelegate;

	private readonly Action<IMessage> clearDelegate;

	public OneofDescriptor Descriptor { get; }

	private OneofAccessor(OneofDescriptor descriptor, Func<IMessage, int> caseDelegate, Action<IMessage> clearDelegate)
	{
		Descriptor = descriptor;
		this.caseDelegate = caseDelegate;
		this.clearDelegate = clearDelegate;
	}

	internal static OneofAccessor ForRegularOneof(OneofDescriptor descriptor, PropertyInfo caseProperty, MethodInfo clearMethod)
	{
		return new OneofAccessor(descriptor, ReflectionUtil.CreateFuncIMessageInt32(caseProperty.GetGetMethod()), ReflectionUtil.CreateActionIMessage(clearMethod));
	}

	internal static OneofAccessor ForSyntheticOneof(OneofDescriptor descriptor)
	{
		_003C_003Ec__DisplayClass4_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass4_0();
		CS_0024_003C_003E8__locals5.descriptor = descriptor;
		return new OneofAccessor(CS_0024_003C_003E8__locals5.descriptor, (IMessage message) => CS_0024_003C_003E8__locals5.descriptor.Fields[0].Accessor.HasValue(message) ? CS_0024_003C_003E8__locals5.descriptor.Fields[0].FieldNumber : 0, (IMessage message) =>
		{
			CS_0024_003C_003E8__locals5.descriptor.Fields[0].Accessor.Clear(message);
		});
	}

	public void Clear(IMessage message)
	{
		clearDelegate.Invoke(message);
	}

	public FieldDescriptor GetCaseFieldDescriptor(IMessage message)
	{
		int num = caseDelegate.Invoke(message);
		if (num <= 0)
		{
			return null;
		}
		return Descriptor.ContainingType.FindFieldByNumber(num);
	}
}
