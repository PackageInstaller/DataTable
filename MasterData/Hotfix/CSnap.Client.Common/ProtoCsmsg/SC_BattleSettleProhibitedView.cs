using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_BattleSettleProhibitedView : IMessage<SC_BattleSettleProhibitedView>, IMessage, IEquatable<SC_BattleSettleProhibitedView>, IDeepCloneable<SC_BattleSettleProhibitedView>
{
	private static readonly MessageParser<SC_BattleSettleProhibitedView> _parser = new MessageParser<SC_BattleSettleProhibitedView>(() => new SC_BattleSettleProhibitedView());

	private UnknownFieldSet _unknownFields;

	public const int BanFieldNumber = 1;

	private bool ban_;

	public const int ErrorCodeFieldNumber = 2;

	private int errorCode_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_BattleSettleProhibitedView> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(42);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool Ban
	{
		get
		{
			return ban_;
		}
		set
		{
			ban_ = value;
		}
	}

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
	public SC_BattleSettleProhibitedView()
	{
	}

	[DebuggerNonUserCode]
	public SC_BattleSettleProhibitedView(SC_BattleSettleProhibitedView other)
		: this()
	{
		ban_ = other.ban_;
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_BattleSettleProhibitedView Clone()
	{
		return new SC_BattleSettleProhibitedView(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_BattleSettleProhibitedView);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_BattleSettleProhibitedView other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Ban != other.Ban)
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Ban)
		{
			num ^= Ban.GetHashCode();
		}
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (Ban)
		{
			output.WriteRawTag(8);
			output.WriteBool(Ban);
		}
		if (ErrorCode != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(ErrorCode);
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
		if (Ban)
		{
			num += 2;
		}
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_BattleSettleProhibitedView other)
	{
		if (other != null)
		{
			if (other.Ban)
			{
				Ban = other.Ban;
			}
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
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
				Ban = input.ReadBool();
				break;
			case 16u:
				ErrorCode = input.ReadInt32();
				break;
			}
		}
	}
}
