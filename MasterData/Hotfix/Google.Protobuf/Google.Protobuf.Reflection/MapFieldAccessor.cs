using System;
using System.Collections;
using System.Reflection;

namespace Google.Protobuf.Reflection;

internal sealed class MapFieldAccessor : FieldAccessorBase
{
	internal MapFieldAccessor(PropertyInfo property, FieldDescriptor descriptor)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Unknown opcode: 0xFD*/;
	}

	public override void Clear(IMessage message)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		((IDictionary)GetValue(message)).Clear();
	}

	public override bool HasValue(IMessage message)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		throw new InvalidOperationException("HasValue is not implemented for map fields");
	}

	public override void SetValue(IMessage message, object value)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		throw new InvalidOperationException("SetValue is not implemented for map fields");
	}
}
