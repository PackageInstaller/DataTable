using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

public sealed class EnumDescriptor : DescriptorBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0 : Object
	{
		public FileDescriptor file;

		public EnumDescriptor _003C_003E4__this;

		public _003C_003Ec__DisplayClass4_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		internal EnumValueDescriptor _003C_002Ector_003Eb__0(EnumValueDescriptorProto value, int i)
		{
			return new EnumValueDescriptor(value, file, _003C_003E4__this, i);
		}
	}

	private readonly EnumDescriptorProto proto;

	private readonly MessageDescriptor containingType;

	private readonly IList<EnumValueDescriptor> values;

	private readonly Type clrType;

	internal EnumDescriptorProto Proto => proto;

	public override string Name => proto.Name;

	public Type ClrType => clrType;

	public MessageDescriptor ContainingType => containingType;

	public IList<EnumValueDescriptor> Values => values;

	[Obsolete("CustomOptions are obsolete. Use the GetOptions() method.")]
	public CustomOptions CustomOptions => new CustomOptions((IDictionary<int, IExtensionValue>)(object)Proto.Options?._extensions?.ValuesByNumber);

	internal EnumDescriptor(EnumDescriptorProto proto, FileDescriptor file, MessageDescriptor parent, int index, Type clrType)
	{
		_003C_003Ec__DisplayClass4_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass4_0
		{
			file = file
		};
		base._002Ector(CS_0024_003C_003E8__locals5.file, CS_0024_003C_003E8__locals5.file.ComputeFullName(parent, proto.Name), index);
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		this.proto = proto;
		this.clrType = clrType;
		containingType = parent;
		if (proto.Value.Count == 0)
		{
			throw new DescriptorValidationException(this, "Enums must contain at least one value.");
		}
		values = DescriptorUtil.ConvertAndMakeReadOnly(proto.Value, (EnumValueDescriptorProto value, int i) => new EnumValueDescriptor(value, CS_0024_003C_003E8__locals5.file, CS_0024_003C_003E8__locals5._003C_003E4__this, i));
		File.DescriptorPool.AddSymbol(this);
	}

	public EnumDescriptorProto ToProto()
	{
		return Proto.Clone();
	}

	internal override IReadOnlyList<DescriptorBase> GetNestedDescriptorListForField(int fieldNumber)
	{
		if (fieldNumber == 2)
		{
			return (IReadOnlyList<DescriptorBase>)(object)Values;
		}
		return null;
	}

	public EnumValueDescriptor FindValueByNumber(int number)
	{
		return File.DescriptorPool.FindEnumValueByNumber(this, number);
	}

	public EnumValueDescriptor FindValueByName(string name)
	{
		return File.DescriptorPool.FindSymbol<EnumValueDescriptor>(String.Concat(FullName, ".", name));
	}

	public EnumOptions GetOptions()
	{
		return Proto.Options?.Clone();
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public T GetOption<T>(Extension<EnumOptions, T> extension)
	{
		T extension2 = Proto.Options.GetExtension(extension);
		if (!(extension2 is IDeepCloneable<T>))
		{
			return extension2;
		}
		return (extension2 as IDeepCloneable<T>).Clone();
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public RepeatedField<T> GetOption<T>(RepeatedExtension<EnumOptions, T> extension)
	{
		return Proto.Options.GetExtension(extension).Clone();
	}
}
