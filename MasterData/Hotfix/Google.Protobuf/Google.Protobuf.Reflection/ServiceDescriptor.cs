using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

public sealed class ServiceDescriptor : DescriptorBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0 : Object
	{
		public FileDescriptor file;

		public ServiceDescriptor _003C_003E4__this;

		public _003C_003Ec__DisplayClass2_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		internal MethodDescriptor _003C_002Ector_003Eb__0(MethodDescriptorProto method, int i)
		{
			return new MethodDescriptor(method, file, _003C_003E4__this, i);
		}
	}

	private readonly ServiceDescriptorProto proto;

	private readonly IList<MethodDescriptor> methods;

	public override string Name => proto.Name;

	internal ServiceDescriptorProto Proto => proto;

	public IList<MethodDescriptor> Methods => methods;

	[Obsolete("CustomOptions are obsolete. Use the GetOptions() method.")]
	public CustomOptions CustomOptions => new CustomOptions((IDictionary<int, IExtensionValue>)(object)Proto.Options?._extensions?.ValuesByNumber);

	internal ServiceDescriptor(ServiceDescriptorProto proto, FileDescriptor file, int index)
	{
		_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass2_0
		{
			file = file
		};
		base._002Ector(CS_0024_003C_003E8__locals6.file, CS_0024_003C_003E8__locals6.file.ComputeFullName(null, proto.Name), index);
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		this.proto = proto;
		methods = DescriptorUtil.ConvertAndMakeReadOnly(proto.Method, (MethodDescriptorProto method, int i) => new MethodDescriptor(method, CS_0024_003C_003E8__locals6.file, CS_0024_003C_003E8__locals6._003C_003E4__this, i));
		CS_0024_003C_003E8__locals6.file.DescriptorPool.AddSymbol(this);
	}

	internal override IReadOnlyList<DescriptorBase> GetNestedDescriptorListForField(int fieldNumber)
	{
		if (fieldNumber == 2)
		{
			return (IReadOnlyList<DescriptorBase>)(object)methods;
		}
		return null;
	}

	public ServiceDescriptorProto ToProto()
	{
		return Proto.Clone();
	}

	public MethodDescriptor FindMethodByName(string name)
	{
		return File.DescriptorPool.FindSymbol<MethodDescriptor>(String.Concat(FullName, ".", name));
	}

	public ServiceOptions GetOptions()
	{
		return Proto.Options?.Clone();
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public T GetOption<T>(Extension<ServiceOptions, T> extension)
	{
		T extension2 = Proto.Options.GetExtension(extension);
		if (!(extension2 is IDeepCloneable<T>))
		{
			return extension2;
		}
		return (extension2 as IDeepCloneable<T>).Clone();
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public RepeatedField<T> GetOption<T>(RepeatedExtension<ServiceOptions, T> extension)
	{
		return Proto.Options.GetExtension(extension).Clone();
	}

	internal void CrossLink()
	{
		IEnumerator<MethodDescriptor> enumerator = ((IEnumerable<MethodDescriptor>)(object)methods).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				enumerator.Current.CrossLink();
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
	}
}
