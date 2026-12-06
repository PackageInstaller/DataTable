using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

public sealed class OneofDescriptor : DescriptorBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3_0 : Object
	{
		public int index;

		public _003C_003Ec__DisplayClass3_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		internal bool _003C_002Ector_003Eb__0(FieldDescriptorProto fieldProto)
		{
			if (fieldProto.HasOneofIndex)
			{
				return fieldProto.OneofIndex == index;
			}
			return false;
		}
	}

	private MessageDescriptor containingType;

	private IList<FieldDescriptor> fields;

	private readonly OneofAccessor accessor;

	public override string Name => Proto.Name;

	internal OneofDescriptorProto Proto { get; }

	public MessageDescriptor ContainingType => containingType;

	public IList<FieldDescriptor> Fields => fields;

	public bool IsSynthetic { get; }

	public OneofAccessor Accessor => accessor;

	[Obsolete("CustomOptions are obsolete. Use the GetOptions method.")]
	public CustomOptions CustomOptions => new CustomOptions((IDictionary<int, IExtensionValue>)(object)Proto.Options?._extensions?.ValuesByNumber);

	internal OneofDescriptor(OneofDescriptorProto proto, FileDescriptor file, MessageDescriptor parent, int index, string clrName)
	{
		_003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass3_0
		{
			index = index
		};
		base._002Ector(file, file.ComputeFullName(parent, proto.Name), CS_0024_003C_003E8__locals2.index);
		Proto = proto;
		containingType = parent;
		file.DescriptorPool.AddSymbol(this);
		IsSynthetic = Enumerable.FirstOrDefault<FieldDescriptorProto>((IEnumerable<FieldDescriptorProto>)parent.Proto.Field, (Func<FieldDescriptorProto, bool>)((FieldDescriptorProto fieldProto) => fieldProto.HasOneofIndex && fieldProto.OneofIndex == CS_0024_003C_003E8__locals2.index))?.Proto3Optional ?? false;
		accessor = CreateAccessor(clrName);
	}

	public OneofDescriptorProto ToProto()
	{
		return Proto.Clone();
	}

	public OneofOptions GetOptions()
	{
		return Proto.Options?.Clone();
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public T GetOption<T>(Extension<OneofOptions, T> extension)
	{
		T extension2 = Proto.Options.GetExtension(extension);
		if (!(extension2 is IDeepCloneable<T>))
		{
			return extension2;
		}
		return (extension2 as IDeepCloneable<T>).Clone();
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public RepeatedField<T> GetOption<T>(RepeatedExtension<OneofOptions, T> extension)
	{
		return Proto.Options.GetExtension(extension).Clone();
	}

	internal void CrossLink()
	{
		List<FieldDescriptor> val = new List<FieldDescriptor>();
		IEnumerator<FieldDescriptor> enumerator = ((IEnumerable<FieldDescriptor>)(object)ContainingType.Fields.InDeclarationOrder()).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				FieldDescriptor current = enumerator.Current;
				if (current.ContainingOneof == this)
				{
					val.Add(current);
				}
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
		fields = (IList<FieldDescriptor>)(object)new ReadOnlyCollection<FieldDescriptor>((IList<FieldDescriptor>)(object)val);
	}

	private OneofAccessor CreateAccessor(string clrName)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (clrName == null)
		{
			return null;
		}
		if (IsSynthetic)
		{
			return OneofAccessor.ForSyntheticOneof(this);
		}
		PropertyInfo property = containingType.ClrType.GetProperty(String.Concat(clrName, "Case"));
		if (property == (PropertyInfo)null)
		{
			throw new DescriptorValidationException(this, String.Format("Property {0}Case not found in {1}", (object)clrName, (object)containingType.ClrType));
		}
		if (!property.CanRead)
		{
			throw new ArgumentException(String.Format("Cannot read from property {0}Case in {1}", (object)clrName, (object)containingType.ClrType));
		}
		MethodInfo method = containingType.ClrType.GetMethod(String.Concat("Clear", clrName));
		if (method == (MethodInfo)null)
		{
			throw new DescriptorValidationException(this, String.Format("Method Clear{0} not found in {1}", (object)clrName, (object)containingType.ClrType));
		}
		return OneofAccessor.ForRegularOneof(this, property, method);
	}
}
