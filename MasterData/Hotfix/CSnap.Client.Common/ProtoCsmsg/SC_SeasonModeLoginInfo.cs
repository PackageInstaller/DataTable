using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_SeasonModeLoginInfo : IMessage<SC_SeasonModeLoginInfo>, IMessage, IEquatable<SC_SeasonModeLoginInfo>, IDeepCloneable<SC_SeasonModeLoginInfo>
{
	private static readonly MessageParser<SC_SeasonModeLoginInfo> _parser = new MessageParser<SC_SeasonModeLoginInfo>(() => new SC_SeasonModeLoginInfo());

	private UnknownFieldSet _unknownFields;

	public const int SeasonModeInfoFieldNumber = 1;

	private static readonly FieldCodec<SeasonModeBaseInfo> _repeated_seasonModeInfo_codec = FieldCodec.ForMessage(10u, SeasonModeBaseInfo.Parser);

	private readonly RepeatedField<SeasonModeBaseInfo> seasonModeInfo_ = new RepeatedField<SeasonModeBaseInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_SeasonModeLoginInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleSeasonReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<SeasonModeBaseInfo> SeasonModeInfo => seasonModeInfo_;

	[DebuggerNonUserCode]
	public SC_SeasonModeLoginInfo()
	{
	}

	[DebuggerNonUserCode]
	public SC_SeasonModeLoginInfo(SC_SeasonModeLoginInfo other)
		: this()
	{
		seasonModeInfo_ = other.seasonModeInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_SeasonModeLoginInfo Clone()
	{
		return new SC_SeasonModeLoginInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_SeasonModeLoginInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_SeasonModeLoginInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!seasonModeInfo_.Equals(other.seasonModeInfo_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= seasonModeInfo_.GetHashCode();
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
		seasonModeInfo_.WriteTo(output, _repeated_seasonModeInfo_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += seasonModeInfo_.CalculateSize(_repeated_seasonModeInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_SeasonModeLoginInfo other)
	{
		if (other != null)
		{
			seasonModeInfo_.Add(other.seasonModeInfo_);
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
				seasonModeInfo_.AddEntriesFrom(input, _repeated_seasonModeInfo_codec);
			}
		}
	}
}
