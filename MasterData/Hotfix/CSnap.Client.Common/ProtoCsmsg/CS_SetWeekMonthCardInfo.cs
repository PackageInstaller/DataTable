using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_SetWeekMonthCardInfo : IMessage<CS_SetWeekMonthCardInfo>, IMessage, IEquatable<CS_SetWeekMonthCardInfo>, IDeepCloneable<CS_SetWeekMonthCardInfo>
{
	private static readonly MessageParser<CS_SetWeekMonthCardInfo> _parser = new MessageParser<CS_SetWeekMonthCardInfo>(() => new CS_SetWeekMonthCardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IsPopupFieldNumber = 1;

	private bool isPopup_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_SetWeekMonthCardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WeekMonthCardReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public CS_SetWeekMonthCardInfo()
	{
	}

	[DebuggerNonUserCode]
	public CS_SetWeekMonthCardInfo(CS_SetWeekMonthCardInfo other)
		: this()
	{
		isPopup_ = other.isPopup_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_SetWeekMonthCardInfo Clone()
	{
		return new CS_SetWeekMonthCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_SetWeekMonthCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_SetWeekMonthCardInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		if (IsPopup)
		{
			output.WriteRawTag(8);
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
	public void MergeFrom(CS_SetWeekMonthCardInfo other)
	{
		if (other != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				IsPopup = input.ReadBool();
			}
		}
	}
}
