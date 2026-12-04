using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_SetWeekMonthCardInfo : IMessage<SC_SetWeekMonthCardInfo>, IMessage, IEquatable<SC_SetWeekMonthCardInfo>, IDeepCloneable<SC_SetWeekMonthCardInfo>
{
	private static readonly MessageParser<SC_SetWeekMonthCardInfo> _parser = new MessageParser<SC_SetWeekMonthCardInfo>(() => new SC_SetWeekMonthCardInfo());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int IsPopupFieldNumber = 2;

	private bool isPopup_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_SetWeekMonthCardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WeekMonthCardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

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
	public SC_SetWeekMonthCardInfo()
	{
	}

	[DebuggerNonUserCode]
	public SC_SetWeekMonthCardInfo(SC_SetWeekMonthCardInfo other)
		: this()
	{
		errorCode_ = other.errorCode_;
		isPopup_ = other.isPopup_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_SetWeekMonthCardInfo Clone()
	{
		return new SC_SetWeekMonthCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_SetWeekMonthCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_SetWeekMonthCardInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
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
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrorCode);
		}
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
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
	public void MergeFrom(SC_SetWeekMonthCardInfo other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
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
			case 8u:
				ErrorCode = input.ReadInt32();
				break;
			case 16u:
				IsPopup = input.ReadBool();
				break;
			}
		}
	}
}
