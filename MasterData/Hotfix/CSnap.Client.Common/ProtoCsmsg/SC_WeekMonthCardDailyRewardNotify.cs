using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_WeekMonthCardDailyRewardNotify : IMessage<SC_WeekMonthCardDailyRewardNotify>, IMessage, IEquatable<SC_WeekMonthCardDailyRewardNotify>, IDeepCloneable<SC_WeekMonthCardDailyRewardNotify>
{
	private static readonly MessageParser<SC_WeekMonthCardDailyRewardNotify> _parser = new MessageParser<SC_WeekMonthCardDailyRewardNotify>(() => new SC_WeekMonthCardDailyRewardNotify());

	private UnknownFieldSet _unknownFields;

	public const int CardsFieldNumber = 1;

	private static readonly FieldCodec<WeekMonthCardReward> _repeated_cards_codec = FieldCodec.ForMessage(10u, WeekMonthCardReward.Parser);

	private readonly RepeatedField<WeekMonthCardReward> cards_ = new RepeatedField<WeekMonthCardReward>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_WeekMonthCardDailyRewardNotify> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WeekMonthCardReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<WeekMonthCardReward> Cards => cards_;

	[DebuggerNonUserCode]
	public SC_WeekMonthCardDailyRewardNotify()
	{
	}

	[DebuggerNonUserCode]
	public SC_WeekMonthCardDailyRewardNotify(SC_WeekMonthCardDailyRewardNotify other)
		: this()
	{
		cards_ = other.cards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_WeekMonthCardDailyRewardNotify Clone()
	{
		return new SC_WeekMonthCardDailyRewardNotify(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_WeekMonthCardDailyRewardNotify);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_WeekMonthCardDailyRewardNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!cards_.Equals(other.cards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= cards_.GetHashCode();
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
		cards_.WriteTo(output, _repeated_cards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += cards_.CalculateSize(_repeated_cards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_WeekMonthCardDailyRewardNotify other)
	{
		if (other != null)
		{
			cards_.Add(other.cards_);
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
				cards_.AddEntriesFrom(input, _repeated_cards_codec);
			}
		}
	}
}
