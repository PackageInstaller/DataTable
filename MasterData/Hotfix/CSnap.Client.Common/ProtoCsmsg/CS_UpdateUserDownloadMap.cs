using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_UpdateUserDownloadMap : IMessage<CS_UpdateUserDownloadMap>, IMessage, IEquatable<CS_UpdateUserDownloadMap>, IDeepCloneable<CS_UpdateUserDownloadMap>
{
	private static readonly MessageParser<CS_UpdateUserDownloadMap> _parser = new MessageParser<CS_UpdateUserDownloadMap>(() => new CS_UpdateUserDownloadMap());

	private UnknownFieldSet _unknownFields;

	public const int WaitingDownloadMapFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_waitingDownloadMap_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> waitingDownloadMap_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<CS_UpdateUserDownloadMap> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(49);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> WaitingDownloadMap => waitingDownloadMap_;

	[DebuggerNonUserCode]
	public CS_UpdateUserDownloadMap()
	{
	}

	[DebuggerNonUserCode]
	public CS_UpdateUserDownloadMap(CS_UpdateUserDownloadMap other)
		: this()
	{
		waitingDownloadMap_ = other.waitingDownloadMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_UpdateUserDownloadMap Clone()
	{
		return new CS_UpdateUserDownloadMap(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_UpdateUserDownloadMap);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_UpdateUserDownloadMap other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!waitingDownloadMap_.Equals(other.waitingDownloadMap_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= waitingDownloadMap_.GetHashCode();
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
		waitingDownloadMap_.WriteTo(output, _repeated_waitingDownloadMap_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += waitingDownloadMap_.CalculateSize(_repeated_waitingDownloadMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_UpdateUserDownloadMap other)
	{
		if (other != null)
		{
			waitingDownloadMap_.Add(other.waitingDownloadMap_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				waitingDownloadMap_.AddEntriesFrom(input, _repeated_waitingDownloadMap_codec);
			}
		}
	}
}
