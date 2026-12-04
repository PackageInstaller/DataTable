using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_LevelRewardInfo : IMessage<SC_LevelRewardInfo>, IMessage, IEquatable<SC_LevelRewardInfo>, IDeepCloneable<SC_LevelRewardInfo>
{
	private static readonly MessageParser<SC_LevelRewardInfo> _parser = new MessageParser<SC_LevelRewardInfo>(() => new SC_LevelRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int GainLevelIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_gainLevelIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> gainLevelIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_LevelRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> GainLevelIds => gainLevelIds_;

	[DebuggerNonUserCode]
	public SC_LevelRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public SC_LevelRewardInfo(SC_LevelRewardInfo other)
		: this()
	{
		gainLevelIds_ = other.gainLevelIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_LevelRewardInfo Clone()
	{
		return new SC_LevelRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_LevelRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_LevelRewardInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!gainLevelIds_.Equals(other.gainLevelIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= gainLevelIds_.GetHashCode();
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
		gainLevelIds_.WriteTo(output, _repeated_gainLevelIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += gainLevelIds_.CalculateSize(_repeated_gainLevelIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_LevelRewardInfo other)
	{
		if (other != null)
		{
			gainLevelIds_.Add(other.gainLevelIds_);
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
				gainLevelIds_.AddEntriesFrom(input, _repeated_gainLevelIds_codec);
			}
		}
	}
}
