using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security;
using Google.Protobuf.Reflection;

namespace Google.Protobuf;

public static class MessageExtensions : Object
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0 : Object
	{
		public IMessage message;

		public _003C_003Ec__DisplayClass12_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		internal bool _003CIsInitialized_003Eb__0(FieldDescriptor f)
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Expected Obj, but got Unknown
			if (f.IsMap)
			{
				if (f.MessageType.Fields[2].FieldType == FieldType.Message)
				{
					return Enumerable.All<IMessage>(Enumerable.Cast<IMessage>((IEnumerable)(object)((IDictionary)f.Accessor.GetValue(message)).Values), (Func<IMessage, bool>)IsInitialized);
				}
				return true;
			}
			if ((f.IsRepeated && f.FieldType == FieldType.Message) || f.FieldType == FieldType.Group)
			{
				return Enumerable.All<IMessage>(Enumerable.Cast<IMessage>((IEnumerable)f.Accessor.GetValue(message)), (Func<IMessage, bool>)IsInitialized);
			}
			if (f.FieldType == FieldType.Message || f.FieldType == FieldType.Group)
			{
				if (f.Accessor.HasValue(message))
				{
					return ((IMessage)f.Accessor.GetValue(message)).IsInitialized();
				}
				return !f.IsRequired;
			}
			if (f.IsRequired)
			{
				return f.Accessor.HasValue(message);
			}
			return true;
		}
	}

	public static void MergeFrom(this IMessage message, byte[] data)
	{
		message.MergeFrom(data, discardUnknownFields: false, null);
	}

	public static void MergeFrom(this IMessage message, byte[] data, int offset, int length)
	{
		message.MergeFrom(data, offset, length, discardUnknownFields: false, null);
	}

	public static void MergeFrom(this IMessage message, ByteString data)
	{
		message.MergeFrom(data, discardUnknownFields: false, null);
	}

	public static void MergeFrom(this IMessage message, Stream input)
	{
		message.MergeFrom(input, discardUnknownFields: false, null);
	}

	[SecuritySafeCritical]
	public static void MergeFrom(this IMessage message, ReadOnlySpan<byte> span)
	{
		message.MergeFrom(span, discardUnknownFields: false, null);
	}

	public static void MergeDelimitedFrom(this IMessage message, Stream input)
	{
		message.MergeDelimitedFrom(input, discardUnknownFields: false, null);
	}

	public static byte[] ToByteArray(this IMessage message)
	{
		ProtoPreconditions.CheckNotNull(message, "message");
		Byte[] array = new Byte[message.CalculateSize()];
		CodedOutputStream codedOutputStream = new CodedOutputStream((byte[])(object)array);
		message.WriteTo(codedOutputStream);
		codedOutputStream.CheckNoSpaceLeft();
		return (byte[])(object)array;
	}

	public static void WriteTo(this IMessage message, Stream output)
	{
		ProtoPreconditions.CheckNotNull(message, "message");
		ProtoPreconditions.CheckNotNull<Stream>(output, "output");
		CodedOutputStream codedOutputStream = new CodedOutputStream(output);
		message.WriteTo(codedOutputStream);
		codedOutputStream.Flush();
	}

	public static void WriteDelimitedTo(this IMessage message, Stream output)
	{
		ProtoPreconditions.CheckNotNull(message, "message");
		ProtoPreconditions.CheckNotNull<Stream>(output, "output");
		CodedOutputStream codedOutputStream = new CodedOutputStream(output);
		codedOutputStream.WriteLength(message.CalculateSize());
		message.WriteTo(codedOutputStream);
		codedOutputStream.Flush();
	}

	public static ByteString ToByteString(this IMessage message)
	{
		ProtoPreconditions.CheckNotNull(message, "message");
		return ByteString.AttachBytes(message.ToByteArray());
	}

	[SecuritySafeCritical]
	public static void WriteTo(this IMessage message, IBufferWriter<byte> output)
	{
		ProtoPreconditions.CheckNotNull(message, "message");
		ProtoPreconditions.CheckNotNull(output, "output");
		WriteContext.Initialize(output, out var ctx);
		WritingPrimitivesMessages.WriteRawMessage(ref ctx, message);
		ctx.Flush();
	}

	[SecuritySafeCritical]
	public static void WriteTo(this IMessage message, Span<byte> output)
	{
		ProtoPreconditions.CheckNotNull(message, "message");
		WriteContext.Initialize(ref output, out var ctx);
		WritingPrimitivesMessages.WriteRawMessage(ref ctx, message);
		ctx.CheckNoSpaceLeft();
	}

	public static bool IsInitialized(this IMessage message)
	{
		_003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals10 = new _003C_003Ec__DisplayClass12_0();
		CS_0024_003C_003E8__locals10.message = message;
		if (CS_0024_003C_003E8__locals10.message.Descriptor.File.Syntax == Syntax.Proto3)
		{
			return true;
		}
		if (!CS_0024_003C_003E8__locals10.message.Descriptor.IsExtensionsInitialized(CS_0024_003C_003E8__locals10.message))
		{
			return false;
		}
		return Enumerable.All<FieldDescriptor>((IEnumerable<FieldDescriptor>)(object)CS_0024_003C_003E8__locals10.message.Descriptor.Fields.InDeclarationOrder(), (Func<FieldDescriptor, bool>)((FieldDescriptor f) =>
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Expected Obj, but got Unknown
			if (f.IsMap)
			{
				if (f.MessageType.Fields[2].FieldType == FieldType.Message)
				{
					return Enumerable.All<IMessage>(Enumerable.Cast<IMessage>((IEnumerable)(object)((IDictionary)f.Accessor.GetValue(CS_0024_003C_003E8__locals10.message)).Values), (Func<IMessage, bool>)IsInitialized);
				}
				return true;
			}
			if ((f.IsRepeated && f.FieldType == FieldType.Message) || f.FieldType == FieldType.Group)
			{
				return Enumerable.All<IMessage>(Enumerable.Cast<IMessage>((IEnumerable)f.Accessor.GetValue(CS_0024_003C_003E8__locals10.message)), (Func<IMessage, bool>)IsInitialized);
			}
			if (f.FieldType == FieldType.Message || f.FieldType == FieldType.Group)
			{
				if (f.Accessor.HasValue(CS_0024_003C_003E8__locals10.message))
				{
					return ((IMessage)f.Accessor.GetValue(CS_0024_003C_003E8__locals10.message)).IsInitialized();
				}
				return !f.IsRequired;
			}
			return !f.IsRequired || f.Accessor.HasValue(CS_0024_003C_003E8__locals10.message);
		}));
	}

	internal static void MergeFrom(this IMessage message, byte[] data, bool discardUnknownFields, ExtensionRegistry registry)
	{
		ProtoPreconditions.CheckNotNull(message, "message");
		ProtoPreconditions.CheckNotNull(data, "data");
		CodedInputStream codedInputStream = new CodedInputStream(data);
		codedInputStream.DiscardUnknownFields = discardUnknownFields;
		codedInputStream.ExtensionRegistry = registry;
		message.MergeFrom(codedInputStream);
		codedInputStream.CheckReadEndOfStreamTag();
	}

	internal static void MergeFrom(this IMessage message, byte[] data, int offset, int length, bool discardUnknownFields, ExtensionRegistry registry)
	{
		ProtoPreconditions.CheckNotNull(message, "message");
		ProtoPreconditions.CheckNotNull(data, "data");
		CodedInputStream codedInputStream = new CodedInputStream(data, offset, length);
		codedInputStream.DiscardUnknownFields = discardUnknownFields;
		codedInputStream.ExtensionRegistry = registry;
		message.MergeFrom(codedInputStream);
		codedInputStream.CheckReadEndOfStreamTag();
	}

	internal static void MergeFrom(this IMessage message, ByteString data, bool discardUnknownFields, ExtensionRegistry registry)
	{
		ProtoPreconditions.CheckNotNull(message, "message");
		ProtoPreconditions.CheckNotNull(data, "data");
		CodedInputStream codedInputStream = data.CreateCodedInput();
		codedInputStream.DiscardUnknownFields = discardUnknownFields;
		codedInputStream.ExtensionRegistry = registry;
		message.MergeFrom(codedInputStream);
		codedInputStream.CheckReadEndOfStreamTag();
	}

	internal static void MergeFrom(this IMessage message, Stream input, bool discardUnknownFields, ExtensionRegistry registry)
	{
		ProtoPreconditions.CheckNotNull(message, "message");
		ProtoPreconditions.CheckNotNull<Stream>(input, "input");
		CodedInputStream codedInputStream = new CodedInputStream(input);
		codedInputStream.DiscardUnknownFields = discardUnknownFields;
		codedInputStream.ExtensionRegistry = registry;
		message.MergeFrom(codedInputStream);
		codedInputStream.CheckReadEndOfStreamTag();
	}

	[SecuritySafeCritical]
	internal static void MergeFrom(this IMessage message, ReadOnlySequence<byte> data, bool discardUnknownFields, ExtensionRegistry registry)
	{
		ParseContext.Initialize(data, out var ctx);
		ctx.DiscardUnknownFields = discardUnknownFields;
		ctx.ExtensionRegistry = registry;
		ParsingPrimitivesMessages.ReadRawMessage(ref ctx, message);
		ParsingPrimitivesMessages.CheckReadEndOfStreamTag(ref ctx.state);
	}

	[SecuritySafeCritical]
	internal static void MergeFrom(this IMessage message, ReadOnlySpan<byte> data, bool discardUnknownFields, ExtensionRegistry registry)
	{
		ParseContext.Initialize(data, out var ctx);
		ctx.DiscardUnknownFields = discardUnknownFields;
		ctx.ExtensionRegistry = registry;
		ParsingPrimitivesMessages.ReadRawMessage(ref ctx, message);
		ParsingPrimitivesMessages.CheckReadEndOfStreamTag(ref ctx.state);
	}

	internal static void MergeDelimitedFrom(this IMessage message, Stream input, bool discardUnknownFields, ExtensionRegistry registry)
	{
		ProtoPreconditions.CheckNotNull(message, "message");
		ProtoPreconditions.CheckNotNull<Stream>(input, "input");
		int size = (int)CodedInputStream.ReadRawVarint32(input);
		Stream input2 = (Stream)(object)new LimitedInputStream(input, size);
		message.MergeFrom(input2, discardUnknownFields, registry);
	}
}
