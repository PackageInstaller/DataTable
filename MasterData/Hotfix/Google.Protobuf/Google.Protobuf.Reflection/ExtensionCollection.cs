using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Google.Protobuf.Reflection;

public sealed class ExtensionCollection : Object
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0 : Object
	{
		public Extension[] extensions;

		public FileDescriptor file;

		public _003C_003Ec__DisplayClass2_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		internal FieldDescriptor _003C_002Ector_003Eb__0(FieldDescriptorProto extension, int i)
		{
			Extension[] array = extensions;
			if (array == null || array.Length != 0)
			{
				FileDescriptor fileDescriptor = file;
				Extension[] array2 = extensions;
				return new FieldDescriptor(extension, fileDescriptor, null, i, null, (array2 != null) ? array2[i] : null);
			}
			return new FieldDescriptor(extension, file, null, i, null, null);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3_0 : Object
	{
		public Extension[] extensions;

		public MessageDescriptor message;

		public _003C_003Ec__DisplayClass3_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		internal FieldDescriptor _003C_002Ector_003Eb__0(FieldDescriptorProto extension, int i)
		{
			Extension[] array = extensions;
			if (array == null || array.Length != 0)
			{
				FileDescriptor file = message.File;
				MessageDescriptor parent = message;
				Extension[] array2 = extensions;
				return new FieldDescriptor(extension, file, parent, i, null, (array2 != null) ? array2[i] : null);
			}
			return new FieldDescriptor(extension, message.File, message, i, null, null);
		}
	}

	private IDictionary<MessageDescriptor, IList<FieldDescriptor>> extensionsByTypeInDeclarationOrder;

	private IDictionary<MessageDescriptor, IList<FieldDescriptor>> extensionsByTypeInNumberOrder;

	public IList<FieldDescriptor> UnorderedExtensions { get; }

	internal ExtensionCollection(FileDescriptor file, Extension[] extensions)
	{
		_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass2_0
		{
			extensions = extensions,
			file = file
		};
		((Object)this)._002Ector();
		UnorderedExtensions = DescriptorUtil.ConvertAndMakeReadOnly(CS_0024_003C_003E8__locals5.file.Proto.Extension, (FieldDescriptorProto extension, int i) =>
		{
			Extension[] array = CS_0024_003C_003E8__locals5.extensions;
			if (array == null || array.Length != 0)
			{
				FileDescriptor file2 = CS_0024_003C_003E8__locals5.file;
				Extension[] array2 = CS_0024_003C_003E8__locals5.extensions;
				return new FieldDescriptor(extension, file2, null, i, null, (array2 != null) ? array2[i] : null);
			}
			return new FieldDescriptor(extension, CS_0024_003C_003E8__locals5.file, null, i, null, null);
		});
	}

	internal ExtensionCollection(MessageDescriptor message, Extension[] extensions)
	{
		_003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass3_0
		{
			extensions = extensions,
			message = message
		};
		((Object)this)._002Ector();
		UnorderedExtensions = DescriptorUtil.ConvertAndMakeReadOnly(CS_0024_003C_003E8__locals7.message.Proto.Extension, (FieldDescriptorProto extension, int i) =>
		{
			Extension[] array = CS_0024_003C_003E8__locals7.extensions;
			if (array == null || array.Length != 0)
			{
				FileDescriptor file = CS_0024_003C_003E8__locals7.message.File;
				MessageDescriptor parent = CS_0024_003C_003E8__locals7.message;
				Extension[] array2 = CS_0024_003C_003E8__locals7.extensions;
				return new FieldDescriptor(extension, file, parent, i, null, (array2 != null) ? array2[i] : null);
			}
			return new FieldDescriptor(extension, CS_0024_003C_003E8__locals7.message.File, CS_0024_003C_003E8__locals7.message, i, null, null);
		});
	}

	public IList<FieldDescriptor> GetExtensionsInDeclarationOrder(MessageDescriptor descriptor)
	{
		return extensionsByTypeInDeclarationOrder[descriptor];
	}

	public IList<FieldDescriptor> GetExtensionsInNumberOrder(MessageDescriptor descriptor)
	{
		return extensionsByTypeInNumberOrder[descriptor];
	}

	internal void CrossLink()
	{
		Dictionary<MessageDescriptor, IList<FieldDescriptor>> val = new Dictionary<MessageDescriptor, IList<FieldDescriptor>>();
		IEnumerator<FieldDescriptor> enumerator = ((IEnumerable<FieldDescriptor>)(object)UnorderedExtensions).GetEnumerator();
		try
		{
			IList<FieldDescriptor> val2 = default;
			while (((IEnumerator)enumerator).MoveNext())
			{
				FieldDescriptor current = enumerator.Current;
				current.CrossLink();
				if (!val.TryGetValue(current.ExtendeeType, ref val2))
				{
					val2 = (IList<FieldDescriptor>)(object)new List<FieldDescriptor>();
					val.Add(current.ExtendeeType, val2);
				}
				((ICollection<FieldDescriptor>)(object)val2).Add(current);
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
		extensionsByTypeInDeclarationOrder = (IDictionary<MessageDescriptor, IList<FieldDescriptor>>)(object)Enumerable.ToDictionary<KeyValuePair<MessageDescriptor, IList<FieldDescriptor>>, MessageDescriptor, IList<FieldDescriptor>>((IEnumerable<KeyValuePair<MessageDescriptor, IList<FieldDescriptor>>>)(object)val, (Func<KeyValuePair<MessageDescriptor, IList<FieldDescriptor>>, MessageDescriptor>)((KeyValuePair<MessageDescriptor, IList<FieldDescriptor>> kvp) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Invalid branch target*/;
		}), (Func<KeyValuePair<MessageDescriptor, IList<FieldDescriptor>>, IList<FieldDescriptor>>)((KeyValuePair<MessageDescriptor, IList<FieldDescriptor>> kvp) => (IList<FieldDescriptor>)(object)new ReadOnlyCollection<FieldDescriptor>(kvp.Value)));
		extensionsByTypeInNumberOrder = (IDictionary<MessageDescriptor, IList<FieldDescriptor>>)(object)Enumerable.ToDictionary<KeyValuePair<MessageDescriptor, IList<FieldDescriptor>>, MessageDescriptor, IList<FieldDescriptor>>((IEnumerable<KeyValuePair<MessageDescriptor, IList<FieldDescriptor>>>)(object)val, (Func<KeyValuePair<MessageDescriptor, IList<FieldDescriptor>>, MessageDescriptor>)((KeyValuePair<MessageDescriptor, IList<FieldDescriptor>> kvp) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Invalid branch target*/;
		}), (Func<KeyValuePair<MessageDescriptor, IList<FieldDescriptor>>, IList<FieldDescriptor>>)((KeyValuePair<MessageDescriptor, IList<FieldDescriptor>> kvp) => (IList<FieldDescriptor>)(object)new ReadOnlyCollection<FieldDescriptor>((IList<FieldDescriptor>)(object)Enumerable.ToArray<FieldDescriptor>((IEnumerable<FieldDescriptor>)(object)Enumerable.OrderBy<FieldDescriptor, int>((IEnumerable<FieldDescriptor>)(object)kvp.Value, (Func<FieldDescriptor, int>)checked((FieldDescriptor field) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Invalid branch target*/;
		}))))));
	}
}
