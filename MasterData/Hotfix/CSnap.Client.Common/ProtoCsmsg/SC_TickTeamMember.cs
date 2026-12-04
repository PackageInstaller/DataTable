using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_TickTeamMember : IMessage<SC_TickTeamMember>, IMessage, IEquatable<SC_TickTeamMember>, IDeepCloneable<SC_TickTeamMember>
{
	private static readonly MessageParser<SC_TickTeamMember> _parser = new MessageParser<SC_TickTeamMember>(() => new SC_TickTeamMember());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int UserIdFieldNumber = 2;

	private uint userId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_TickTeamMember> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(17);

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
	public uint UserId
	{
		get
		{
			return userId_;
		}
		set
		{
			userId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_TickTeamMember()
	{
	}

	[DebuggerNonUserCode]
	public SC_TickTeamMember(SC_TickTeamMember other)
		: this()
	{
		errorCode_ = other.errorCode_;
		userId_ = other.userId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_TickTeamMember Clone()
	{
		return new SC_TickTeamMember(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_TickTeamMember);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_TickTeamMember other)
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
		if (UserId != other.UserId)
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
		if (UserId != 0)
		{
			num ^= UserId.GetHashCode();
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
		if (UserId != 0)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(UserId);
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
		if (UserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UserId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_TickTeamMember other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.UserId != 0)
			{
				UserId = other.UserId;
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
				UserId = input.ReadUInt32();
				break;
			}
		}
	}
}
