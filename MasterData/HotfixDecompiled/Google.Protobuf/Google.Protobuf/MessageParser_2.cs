namespace Google.Protobuf
{
	public sealed class MessageParser<T> : MessageParser where T : IMessage<T>
	{
		private readonly Func<T> factory;

		public MessageParser(Func<T> factory)
			: this(factory, false, (ExtensionRegistry)null)
		{
		}

		internal MessageParser(Func<T> factory, bool discardUnknownFields, ExtensionRegistry extensions)
			: base(() => factory(), discardUnknownFields, extensions)
		{
			this.factory = factory;
		}

		internal new T CreateTemplate()
		{
			return factory();
		}

		public new T ParseFrom(byte[] data)
		{
			T val = factory();
			val.MergeFrom(data, DiscardUnknownFields, Extensions);
			return val;
		}

		public new T ParseFrom(byte[] data, int offset, int length)
		{
			T val = factory();
			val.MergeFrom(data, offset, length, DiscardUnknownFields, Extensions);
			return val;
		}

		public new T ParseFrom(ByteString data)
		{
			T val = factory();
			val.MergeFrom(data, DiscardUnknownFields, Extensions);
			return val;
		}

		public new T ParseFrom(Stream input)
		{
			T val = factory();
			val.MergeFrom(input, DiscardUnknownFields, Extensions);
			return val;
		}

		public new T ParseFrom(ReadOnlySequence<byte> data)
		{
			T val = factory();
			val.MergeFrom(data, DiscardUnknownFields, Extensions);
			return val;
		}

		public new T ParseDelimitedFrom(Stream input)
		{
			T val = factory();
			val.MergeDelimitedFrom(input, DiscardUnknownFields, Extensions);
			return val;
		}

		public new T ParseFrom(CodedInputStream input)
		{
			T val = factory();
			MergeFrom(val, input);
			return val;
		}

		public new T ParseJson(string json)
		{
			T val = factory();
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
}
