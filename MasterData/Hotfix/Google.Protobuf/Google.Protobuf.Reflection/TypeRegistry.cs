using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Google.Protobuf.Reflection;

public sealed class TypeRegistry : Object
{
	private class Builder : Object
	{
		private readonly Dictionary<string, MessageDescriptor> types;

		private readonly HashSet<string> fileDescriptorNames;

		internal Builder()
		{
			types = new Dictionary<string, MessageDescriptor>();
			fileDescriptorNames = new HashSet<string>();
		}

		internal void AddFile(FileDescriptor fileDescriptor)
		{
			if (!fileDescriptorNames.Add(fileDescriptor.Name))
			{
				return;
			}
			IEnumerator<FileDescriptor> enumerator = ((IEnumerable<FileDescriptor>)(object)fileDescriptor.Dependencies).GetEnumerator();
			try
			{
				while (((IEnumerator)enumerator).MoveNext())
				{
					FileDescriptor current = enumerator.Current;
					AddFile(current);
				}
			}
			finally
			{
				if (enumerator != null)
				{
					((IDisposable)enumerator).Dispose();
				}
			}
			IEnumerator<MessageDescriptor> enumerator2 = ((IEnumerable<MessageDescriptor>)(object)fileDescriptor.MessageTypes).GetEnumerator();
			try
			{
				while (((IEnumerator)enumerator2).MoveNext())
				{
					MessageDescriptor current2 = enumerator2.Current;
					AddMessage(current2);
				}
			}
			finally
			{
				if (enumerator2 != null)
				{
					((IDisposable)enumerator2).Dispose();
				}
			}
		}

		private void AddMessage(MessageDescriptor messageDescriptor)
		{
			IEnumerator<MessageDescriptor> enumerator = ((IEnumerable<MessageDescriptor>)(object)messageDescriptor.NestedTypes).GetEnumerator();
			try
			{
				while (((IEnumerator)enumerator).MoveNext())
				{
					MessageDescriptor current = enumerator.Current;
					AddMessage(current);
				}
			}
			finally
			{
				if (enumerator != null)
				{
					((IDisposable)enumerator).Dispose();
				}
			}
			types[messageDescriptor.FullName] = messageDescriptor;
		}

		internal TypeRegistry Build()
		{
			return new TypeRegistry(types);
		}
	}

	private readonly Dictionary<string, MessageDescriptor> fullNameToMessageMap;

	public static TypeRegistry Empty { get; } = new TypeRegistry(new Dictionary<string, MessageDescriptor>());

	private TypeRegistry(Dictionary<string, MessageDescriptor> fullNameToMessageMap)
	{
		this.fullNameToMessageMap = fullNameToMessageMap;
	}

	public MessageDescriptor Find(string fullName)
	{
		MessageDescriptor result = default;
		fullNameToMessageMap.TryGetValue(fullName, ref result);
		return result;
	}

	public static TypeRegistry FromFiles(params FileDescriptor[] fileDescriptors)
	{
		return FromFiles((IEnumerable<FileDescriptor>)(object)fileDescriptors);
	}

	public static TypeRegistry FromFiles(IEnumerable<FileDescriptor> fileDescriptors)
	{
		ProtoPreconditions.CheckNotNull<IEnumerable<FileDescriptor>>(fileDescriptors, "fileDescriptors");
		Builder builder = new Builder();
		IEnumerator<FileDescriptor> enumerator = fileDescriptors.GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				FileDescriptor current = enumerator.Current;
				builder.AddFile(current);
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
		return builder.Build();
	}

	public static TypeRegistry FromMessages(params MessageDescriptor[] messageDescriptors)
	{
		return FromMessages((IEnumerable<MessageDescriptor>)(object)messageDescriptors);
	}

	public static TypeRegistry FromMessages(IEnumerable<MessageDescriptor> messageDescriptors)
	{
		ProtoPreconditions.CheckNotNull<IEnumerable<MessageDescriptor>>(messageDescriptors, "messageDescriptors");
		return FromFiles(Enumerable.Select<MessageDescriptor, FileDescriptor>(messageDescriptors, (Func<MessageDescriptor, FileDescriptor>)((MessageDescriptor md) => md.File)));
	}
}
