namespace Google.Protobuf
{
	public class MessageParser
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
			return factory();
		}

		public IMessage ParseFrom(byte[] data)
		{
			IMessage message = factory();
			message.MergeFrom(data, DiscardUnknownFields, Extensions);
			return message;
		}

		public IMessage ParseFrom(byte[] data, int offset, int length)
		{
			IMessage message = factory();
			message.MergeFrom(data, offset, length, DiscardUnknownFields, Extensions);
			return message;
		}

		public IMessage ParseFrom(ByteString data)
		{
			IMessage message = factory();
			message.MergeFrom(data, DiscardUnknownFields, Extensions);
			return message;
		}

		public IMessage ParseFrom(Stream input)
		{
			IMessage message = factory();
			message.MergeFrom(input, DiscardUnknownFields, Extensions);
			return message;
		}

		public IMessage ParseFrom(ReadOnlySequence<byte> data)
		{
			IMessage message = factory();
			message.MergeFrom(data, DiscardUnknownFields, Extensions);
			return message;
		}

		public IMessage ParseDelimitedFrom(Stream input)
		{
			IMessage message = factory();
			message.MergeDelimitedFrom(input, DiscardUnknownFields, Extensions);
			return message;
		}

		public IMessage ParseFrom(CodedInputStream input)
		{
			IMessage message = factory();
			MergeFrom(message, input);
			return message;
		}

		public IMessage ParseJson(string json)
		{
			IMessage message = factory();
			JsonParser.Default.Merge(message, json);
			return message;
		}

		internal void MergeFrom(IMessage message, CodedInputStream codedInput)
		{
			bool discardUnknownFields = codedInput.DiscardUnknownFields;
			try
			{
				codedInput.DiscardUnknownFields = DiscardUnknownFields;
				message.MergeFrom(codedInput);
			}
			finally
			{
				codedInput.DiscardUnknownFields = discardUnknownFields;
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
}
