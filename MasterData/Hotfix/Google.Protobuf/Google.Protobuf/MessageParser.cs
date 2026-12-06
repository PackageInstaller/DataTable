using System;
using System.Buffers;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security;

namespace Google.Protobuf;

public class MessageParser : Object
{
	private Func<IMessage> factory;

	internal bool DiscardUnknownFields { get; }

	internal ExtensionRegistry Extensions { get; }

	internal MessageParser(Func<IMessage> factory, bool discardUnknownFields, ExtensionRegistry extensions)
	{
		this.factory = factory;
		DiscardUnknownFields = discardUnknownFields;
		Extensions = extensions;
	}

	internal IMessage CreateTemplate()
	{
		return factory.Invoke();
	}

	public IMessage ParseFrom(byte[] data)
	{
		IMessage message = factory.Invoke();
		message.MergeFrom(data, DiscardUnknownFields, Extensions);
		return message;
	}

	public IMessage ParseFrom(byte[] data, int offset, int length)
	{
		IMessage message = factory.Invoke();
		message.MergeFrom(data, offset, length, DiscardUnknownFields, Extensions);
		return message;
	}

	public IMessage ParseFrom(ByteString data)
	{
		IMessage message = factory.Invoke();
		message.MergeFrom(data, DiscardUnknownFields, Extensions);
		return message;
	}

	public IMessage ParseFrom(Stream input)
	{
		IMessage message = factory.Invoke();
		message.MergeFrom(input, DiscardUnknownFields, Extensions);
		return message;
	}

	[SecuritySafeCritical]
	public IMessage ParseFrom(ReadOnlySequence<byte> data)
	{
		IMessage message = factory.Invoke();
		message.MergeFrom(data, DiscardUnknownFields, Extensions);
		return message;
	}

	[SecuritySafeCritical]
	public IMessage ParseFrom(ReadOnlySpan<byte> data)
	{
		IMessage message = factory.Invoke();
		message.MergeFrom(data, DiscardUnknownFields, Extensions);
		return message;
	}

	public IMessage ParseDelimitedFrom(Stream input)
	{
		IMessage message = factory.Invoke();
		message.MergeDelimitedFrom(input, DiscardUnknownFields, Extensions);
		return message;
	}

	public IMessage ParseFrom(CodedInputStream input)
	{
		IMessage message = factory.Invoke();
		MergeFrom(message, input);
		return message;
	}

	public IMessage ParseJson(string json)
	{
		IMessage message = factory.Invoke();
		JsonParser.Default.Merge(message, json);
		return message;
	}

	internal void MergeFrom(IMessage message, CodedInputStream codedInput)
	{
		bool discardUnknownFields = codedInput.DiscardUnknownFields;
		ExtensionRegistry extensionRegistry = codedInput.ExtensionRegistry;
		try
		{
			codedInput.DiscardUnknownFields = DiscardUnknownFields;
			codedInput.ExtensionRegistry = Extensions;
			message.MergeFrom(codedInput);
		}
		finally
		{
			codedInput.DiscardUnknownFields = discardUnknownFields;
			codedInput.ExtensionRegistry = extensionRegistry;
		}
	}

	public MessageParser WithDiscardUnknownFields(bool discardUnknownFields)
	{
		return new MessageParser(factory, discardUnknownFields, Extensions);
	}

	public MessageParser WithExtensionRegistry(ExtensionRegistry registry)
	{
		return new MessageParser(factory, DiscardUnknownFields, registry);
	}
}
public sealed class MessageParser<T> : MessageParser where T : IMessage<T>
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0 : Object
	{
		public Func<T> factory;

		public _003C_003Ec__DisplayClass2_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		internal IMessage _003C_002Ector_003Eb__0()
		{
			return factory.Invoke();
		}
	}

	private readonly Func<T> factory;

	public MessageParser(Func<T> factory)
		: this(factory, false, (ExtensionRegistry)null)
	{
	}

	internal MessageParser(Func<T> factory, bool discardUnknownFields, ExtensionRegistry extensions)
	{
		_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass2_0
		{
			factory = factory
		};
		base._002Ector(() => CS_0024_003C_003E8__locals2.factory.Invoke(), discardUnknownFields, extensions);
		this.factory = CS_0024_003C_003E8__locals2.factory;
	}

	internal new T CreateTemplate()
	{
		return factory.Invoke();
	}

	public new T ParseFrom(byte[] data)
	{
		T val = factory.Invoke();
		val.MergeFrom(data, DiscardUnknownFields, Extensions);
		return val;
	}

	public new T ParseFrom(byte[] data, int offset, int length)
	{
		T val = factory.Invoke();
		val.MergeFrom(data, offset, length, DiscardUnknownFields, Extensions);
		return val;
	}

	public new T ParseFrom(ByteString data)
	{
		T val = factory.Invoke();
		val.MergeFrom(data, DiscardUnknownFields, Extensions);
		return val;
	}

	public new T ParseFrom(Stream input)
	{
		T val = factory.Invoke();
		val.MergeFrom(input, DiscardUnknownFields, Extensions);
		return val;
	}

	[SecuritySafeCritical]
	public new T ParseFrom(ReadOnlySequence<byte> data)
	{
		T val = factory.Invoke();
		val.MergeFrom(data, DiscardUnknownFields, Extensions);
		return val;
	}

	[SecuritySafeCritical]
	public new T ParseFrom(ReadOnlySpan<byte> data)
	{
		T val = factory.Invoke();
		val.MergeFrom(data, DiscardUnknownFields, Extensions);
		return val;
	}

	public new T ParseDelimitedFrom(Stream input)
	{
		T val = factory.Invoke();
		val.MergeDelimitedFrom(input, DiscardUnknownFields, Extensions);
		return val;
	}

	public new T ParseFrom(CodedInputStream input)
	{
		T val = factory.Invoke();
		MergeFrom(val, input);
		return val;
	}

	public new T ParseJson(string json)
	{
		T val = factory.Invoke();
		JsonParser.Default.Merge(val, json);
		return val;
	}

	public new MessageParser<T> WithDiscardUnknownFields(bool discardUnknownFields)
	{
		return new MessageParser<T>(factory, discardUnknownFields, Extensions);
	}

	public new MessageParser<T> WithExtensionRegistry(ExtensionRegistry registry)
	{
		return new MessageParser<T>(factory, DiscardUnknownFields, registry);
	}
}
