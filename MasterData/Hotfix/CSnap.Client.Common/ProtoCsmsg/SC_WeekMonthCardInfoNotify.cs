using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_WeekMonthCardInfoNotify : IMessage<SC_WeekMonthCardInfoNotify>, IMessage, IEquatable<SC_WeekMonthCardInfoNotify>, IDeepCloneable<SC_WeekMonthCardInfoNotify>
{
	private static readonly MessageParser<SC_WeekMonthCardInfoNotify> _parser = new MessageParser<SC_WeekMonthCardInfoNotify>(() => new SC_WeekMonthCardInfoNotify());

	private UnknownFieldSet _unknownFields;

	public const int CardsFieldNumber = 1;

	private static readonly FieldCodec<WeekMonthCardInfo> _repeated_cards_codec = FieldCodec.ForMessage(10u, WeekMonthCardInfo.Parser);

	private readonly RepeatedField<WeekMonthCardInfo> cards_ = new RepeatedField<WeekMonthCardInfo>();

	public const int IsPopupFieldNumber = 2;

	private bool isPopup_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_WeekMonthCardInfoNotify> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WeekMonthCardReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<WeekMonthCardInfo> Cards => cards_;

	[DebuggerNonUserCode]
	public bool IsPopup
	{
		get
		{
			return isPopup_;
		}
		set
		{
			isPopup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_WeekMonthCardInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	public SC_WeekMonthCardInfoNotify(SC_WeekMonthCardInfoNotify other)
		: this()
	{
		cards_ = other.cards_.Clone();
		isPopup_ = other.isPopup_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_WeekMonthCardInfoNotify Clone()
	{
		return new SC_WeekMonthCardInfoNotify(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_WeekMonthCardInfoNotify);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_WeekMonthCardInfoNotify other)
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
		if (IsPopup != other.IsPopup)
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
		if (IsPopup)
		{
			num ^= IsPopup.GetHashCode();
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
		cards_.WriteTo(output, _repeated_cards_codec);
		if (IsPopup)
		{
			output.WriteRawTag(16);
			output.WriteBool(IsPopup);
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
		num += cards_.CalculateSize(_repeated_cards_codec);
		if (IsPopup)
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
	public void MergeFrom(SC_WeekMonthCardInfoNotify other)
	{
		if (other != null)
		{
			cards_.Add(other.cards_);
			if (other.IsPopup)
			{
				IsPopup = other.IsPopup;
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
			case 10u:
				cards_.AddEntriesFrom(input, _repeated_cards_codec);
				break;
			case 16u:
				IsPopup = input.ReadBool();
				break;
			}
		}
	}
}
