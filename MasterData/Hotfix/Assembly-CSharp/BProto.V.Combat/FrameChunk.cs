using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BProto.V.Combat;

public sealed class FrameChunk : IMessage<FrameChunk>, IMessage, IEquatable<FrameChunk>, IDeepCloneable<FrameChunk>
{
	private static readonly MessageParser<FrameChunk> _parser = new MessageParser<FrameChunk>(() => new FrameChunk());

	private UnknownFieldSet _unknownFields;

	public const int ChunksFieldNumber = 1;

	private static readonly FieldCodec<FrameInfo> _repeated_chunks_codec = FieldCodec.ForMessage(10u, FrameInfo.Parser);

	private readonly RepeatedField<FrameInfo> chunks_ = new RepeatedField<FrameInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<FrameChunk> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CombatReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<FrameInfo> Chunks => chunks_;

	[DebuggerNonUserCode]
	public FrameChunk()
	{
	}

	[DebuggerNonUserCode]
	public FrameChunk(FrameChunk other)
		: this()
	{
		chunks_ = other.chunks_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public FrameChunk Clone()
	{
		return new FrameChunk(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as FrameChunk);
	}

	[DebuggerNonUserCode]
	public bool Equals(FrameChunk other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!chunks_.Equals(other.chunks_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= chunks_.GetHashCode();
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream output)
	{
		chunks_.WriteTo(output, _repeated_chunks_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += chunks_.CalculateSize(_repeated_chunks_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FrameChunk other)
	{
		if (other != null)
		{
			chunks_.Add(other.chunks_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				chunks_.AddEntriesFrom(input, _repeated_chunks_codec);
			}
		}
	}
}
