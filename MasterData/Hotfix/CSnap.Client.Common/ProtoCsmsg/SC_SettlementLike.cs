using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_SettlementLike : IMessage<SC_SettlementLike>, IMessage, IEquatable<SC_SettlementLike>, IDeepCloneable<SC_SettlementLike>
{
	private static readonly MessageParser<SC_SettlementLike> _parser = new MessageParser<SC_SettlementLike>(() => new SC_SettlementLike());

	private UnknownFieldSet _unknownFields;

	public const int TargetUserIdFieldNumber = 1;

	private ulong targetUserId_;

	public const int UserNameFieldNumber = 2;

	private string userName_ = "";

	public const int ErrorCodeFieldNumber = 3;

	private int errorCode_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_SettlementLike> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(31);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong TargetUserId
	{
		get
		{
			return targetUserId_;
		}
		set
		{
			targetUserId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string UserName
	{
		get
		{
			return userName_;
		}
		set
		{
			userName_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public SC_SettlementLike()
	{
	}

	[DebuggerNonUserCode]
	public SC_SettlementLike(SC_SettlementLike other)
		: this()
	{
		targetUserId_ = other.targetUserId_;
		userName_ = other.userName_;
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_SettlementLike Clone()
	{
		return new SC_SettlementLike(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_SettlementLike);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_SettlementLike other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetUserId != other.TargetUserId)
		{
			return false;
		}
		if (UserName != other.UserName)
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
		if (TargetUserId != 0L)
		{
			num ^= TargetUserId.GetHashCode();
		}
		if (UserName.Length != 0)
		{
			num ^= UserName.GetHashCode();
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
		if (TargetUserId != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(TargetUserId);
		}
		if (UserName.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(UserName);
		}
		if (ErrorCode != 0)
		{
			output.WriteRawTag(24);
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
		if (TargetUserId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(TargetUserId);
		}
		if (UserName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserName);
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
	public void MergeFrom(SC_SettlementLike other)
	{
		if (other != null)
		{
			if (other.TargetUserId != 0L)
			{
				TargetUserId = other.TargetUserId;
			}
			if (other.UserName.Length != 0)
			{
				UserName = other.UserName;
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
				TargetUserId = input.ReadUInt64();
				break;
			case 18u:
				UserName = input.ReadString();
				break;
			case 24u:
				ErrorCode = input.ReadInt32();
				break;
			}
		}
	}
}
