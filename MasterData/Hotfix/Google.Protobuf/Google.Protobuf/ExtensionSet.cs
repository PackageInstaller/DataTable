using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using Google.Protobuf.Collections;

namespace Google.Protobuf;

public static class ExtensionSet : Object
{
	private static bool TryGetValue<TTarget>(ref ExtensionSet<TTarget> set, Extension extension, out IExtensionValue value) where TTarget : IExtendableMessage<TTarget>
	{
		if (set == null)
		{
			value = null;
			return false;
		}
		return set.ValuesByNumber.TryGetValue(extension.FieldNumber, ref value);
	}

	public static TValue Get<TTarget, TValue>(ref ExtensionSet<TTarget> set, Extension<TTarget, TValue> extension) where TTarget : IExtendableMessage<TTarget>
	{
		if (TryGetValue(ref set, extension, out var value))
		{
			return ((ExtensionValue<TValue>)value).GetValue();
		}
		return extension.DefaultValue;
	}

	public static RepeatedField<TValue> Get<TTarget, TValue>(ref ExtensionSet<TTarget> set, RepeatedExtension<TTarget, TValue> extension) where TTarget : IExtendableMessage<TTarget>
	{
		if (TryGetValue(ref set, extension, out var value))
		{
			return ((RepeatedExtensionValue<TValue>)value).GetValue();
		}
		return null;
	}

	public static RepeatedField<TValue> GetOrInitialize<TTarget, TValue>(ref ExtensionSet<TTarget> set, RepeatedExtension<TTarget, TValue> extension) where TTarget : IExtendableMessage<TTarget>
	{
		IExtensionValue extensionValue = default;
		if (set == null)
		{
			extensionValue = extension.CreateValue();
			set = new ExtensionSet<TTarget>();
			set.ValuesByNumber.Add(extension.FieldNumber, extensionValue);
		}
		else if (!set.ValuesByNumber.TryGetValue(extension.FieldNumber, ref extensionValue))
		{
			extensionValue = extension.CreateValue();
			set.ValuesByNumber.Add(extension.FieldNumber, extensionValue);
		}
		return ((RepeatedExtensionValue<TValue>)extensionValue).GetValue();
	}

	public static void Set<TTarget, TValue>(ref ExtensionSet<TTarget> set, Extension<TTarget, TValue> extension, TValue value) where TTarget : IExtendableMessage<TTarget>
	{
		ProtoPreconditions.CheckNotNullUnconstrained(value, "value");
		IExtensionValue extensionValue = default;
		if (set == null)
		{
			extensionValue = extension.CreateValue();
			set = new ExtensionSet<TTarget>();
			set.ValuesByNumber.Add(extension.FieldNumber, extensionValue);
		}
		else if (!set.ValuesByNumber.TryGetValue(extension.FieldNumber, ref extensionValue))
		{
			extensionValue = extension.CreateValue();
			set.ValuesByNumber.Add(extension.FieldNumber, extensionValue);
		}
		((ExtensionValue<TValue>)extensionValue).SetValue(value);
	}

	public static bool Has<TTarget, TValue>(ref ExtensionSet<TTarget> set, Extension<TTarget, TValue> extension) where TTarget : IExtendableMessage<TTarget>
	{
		IExtensionValue value;
		return TryGetValue(ref set, extension, out value);
	}

	public static void Clear<TTarget, TValue>(ref ExtensionSet<TTarget> set, Extension<TTarget, TValue> extension) where TTarget : IExtendableMessage<TTarget>
	{
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected Obj, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ < 6)
		{
			if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((object[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/] = /*Error near IL_0008: Stack underflow*/& /*Error near IL_0008: Stack underflow*/;
			/*Error near IL_0009: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0027: Stack underflow*/ <= 4)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0027: Read out of bounds.*/;
	}

	public static void Clear<TTarget, TValue>(ref ExtensionSet<TTarget> set, RepeatedExtension<TTarget, TValue> extension) where TTarget : IExtendableMessage<TTarget>
	{
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected Obj, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ < 6)
		{
			if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((object[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/] = /*Error near IL_0008: Stack underflow*/& /*Error near IL_0008: Stack underflow*/;
			/*Error near IL_0009: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0027: Stack underflow*/ <= 4)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0027: Read out of bounds.*/;
	}

	public static bool TryMergeFieldFrom<TTarget>(ref ExtensionSet<TTarget> set, CodedInputStream stream) where TTarget : IExtendableMessage<TTarget>
	{
		ParseContext.Initialize(stream, out var ctx);
		try
		{
			return TryMergeFieldFrom(ref set, ref ctx);
		}
		finally
		{
			ctx.CopyStateTo(stream);
		}
	}

	public static bool TryMergeFieldFrom<TTarget>(ref ExtensionSet<TTarget> set, ref ParseContext ctx) where TTarget : IExtendableMessage<TTarget>
	{
		int tagFieldNumber = WireFormat.GetTagFieldNumber(ctx.LastTag);
		IExtensionValue extensionValue = default;
		if (set != null && set.ValuesByNumber.TryGetValue(tagFieldNumber, ref extensionValue))
		{
			extensionValue.MergeFrom(ref ctx);
			return true;
		}
		if (ctx.ExtensionRegistry != null && ctx.ExtensionRegistry.ContainsInputField(ctx.LastTag, typeof(TTarget), out var extension))
		{
			IExtensionValue extensionValue2 = extension.CreateValue();
			extensionValue2.MergeFrom(ref ctx);
			set = set ?? new ExtensionSet<TTarget>();
			set.ValuesByNumber.Add(extension.FieldNumber, extensionValue2);
			return true;
		}
		return false;
	}

	public static void MergeFrom<TTarget>(ref ExtensionSet<TTarget> first, ExtensionSet<TTarget> second) where TTarget : IExtendableMessage<TTarget>
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (second == null)
		{
			return;
		}
		if (first == null)
		{
			first = new ExtensionSet<TTarget>();
		}
		Enumerator<int, IExtensionValue> enumerator = second.ValuesByNumber.GetEnumerator();
		try
		{
			IExtensionValue extensionValue = default;
			while (enumerator.MoveNext())
			{
				KeyValuePair<int, IExtensionValue> current = enumerator.Current;
				if (first.ValuesByNumber.TryGetValue(current.Key, ref extensionValue))
				{
					extensionValue.MergeFrom(current.Value);
					continue;
				}
				IExtensionValue extensionValue2 = current.Value.Clone();
				first.ValuesByNumber[current.Key] = extensionValue2;
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public static ExtensionSet<TTarget> Clone<TTarget>(ExtensionSet<TTarget> set) where TTarget : IExtendableMessage<TTarget>
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (set == null)
		{
			return null;
		}
		ExtensionSet<TTarget> extensionSet = new ExtensionSet<TTarget>();
		Enumerator<int, IExtensionValue> enumerator = set.ValuesByNumber.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				KeyValuePair<int, IExtensionValue> current = enumerator.Current;
				IExtensionValue extensionValue = current.Value.Clone();
				extensionSet.ValuesByNumber[current.Key] = extensionValue;
			}
			return extensionSet;
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}
}
public sealed class ExtensionSet<TTarget> : Object where TTarget : IExtendableMessage<TTarget>
{
	internal Dictionary<int, IExtensionValue> ValuesByNumber { get; } = new Dictionary<int, IExtensionValue>();

	public unsafe override int GetHashCode()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		int num = ((Object)typeof(TTarget)).GetHashCode();
		Enumerator<int, IExtensionValue> enumerator = ValuesByNumber.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				KeyValuePair<int, IExtensionValue> current = enumerator.Current;
				int key = current.Key;
				int num2 = ((Int32*)(&key))->GetHashCode() ^ ((Object)current.Value).GetHashCode();
				num ^= num2;
			}
			return num;
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public override bool Equals(object other)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (this == other)
		{
			return true;
		}
		ExtensionSet<TTarget> extensionSet = other as ExtensionSet<TTarget>;
		if (ValuesByNumber.Count != extensionSet.ValuesByNumber.Count)
		{
			return false;
		}
		Enumerator<int, IExtensionValue> enumerator = ValuesByNumber.GetEnumerator();
		try
		{
			IExtensionValue extensionValue = default;
			while (enumerator.MoveNext())
			{
				KeyValuePair<int, IExtensionValue> current = enumerator.Current;
				if (!extensionSet.ValuesByNumber.TryGetValue(current.Key, ref extensionValue))
				{
					return false;
				}
				if (!((IEquatable<IExtensionValue>)current.Value).Equals(extensionValue))
				{
					return false;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		return true;
	}

	public int CalculateSize()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		Enumerator<int, IExtensionValue> enumerator = ValuesByNumber.Values.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				IExtensionValue current = enumerator.Current;
				num += current.CalculateSize();
			}
			return num;
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public void WriteTo(CodedOutputStream stream)
	{
		WriteContext.Initialize(stream, out var ctx);
		try
		{
			WriteTo(ref ctx);
		}
		finally
		{
			ctx.CopyStateTo(stream);
		}
	}

	[SecuritySafeCritical]
	public void WriteTo(ref WriteContext ctx)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<int, IExtensionValue> enumerator = ValuesByNumber.Values.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.WriteTo(ref ctx);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	internal bool IsInitialized()
	{
		return Enumerable.All<IExtensionValue>((IEnumerable<IExtensionValue>)(object)ValuesByNumber.Values, (Func<IExtensionValue, bool>)((IExtensionValue v) => v.IsInitialized()));
	}
}
