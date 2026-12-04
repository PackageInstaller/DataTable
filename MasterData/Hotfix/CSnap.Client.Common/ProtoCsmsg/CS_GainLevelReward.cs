using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_GainLevelReward : IMessage<CS_GainLevelReward>, IMessage, IEquatable<CS_GainLevelReward>, IDeepCloneable<CS_GainLevelReward>
{
	private static readonly MessageParser<CS_GainLevelReward> _parser = new MessageParser<CS_GainLevelReward>(() => new CS_GainLevelReward());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_levelIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> levelIds_ = new RepeatedField<int>();

	public const int GainAllFieldNumber = 2;

	private bool gainAll_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_GainLevelReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> LevelIds => levelIds_;

	[DebuggerNonUserCode]
	public bool GainAll
	{
		get
		{
			return gainAll_;
		}
		set
		{
			gainAll_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_GainLevelReward()
	{
	}

	[DebuggerNonUserCode]
	public CS_GainLevelReward(CS_GainLevelReward other)
		: this()
	{
		levelIds_ = other.levelIds_.Clone();
		gainAll_ = other.gainAll_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_GainLevelReward Clone()
	{
		return new CS_GainLevelReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_GainLevelReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_GainLevelReward other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!levelIds_.Equals(other.levelIds_))
		{
			return false;
		}
		if (GainAll != other.GainAll)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= levelIds_.GetHashCode();
		if (GainAll)
		{
			num ^= GainAll.GetHashCode();
		}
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
		levelIds_.WriteTo(output, _repeated_levelIds_codec);
		if (GainAll)
		{
			output.WriteRawTag(16);
			output.WriteBool(GainAll);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += levelIds_.CalculateSize(_repeated_levelIds_codec);
		if (GainAll)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_GainLevelReward other)
	{
		if (other != null)
		{
			levelIds_.Add(other.levelIds_);
			if (other.GainAll)
			{
				GainAll = other.GainAll;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
			case 10u:
				levelIds_.AddEntriesFrom(input, _repeated_levelIds_codec);
				break;
			case 16u:
				GainAll = input.ReadBool();
				break;
			}
		}
	}
}
