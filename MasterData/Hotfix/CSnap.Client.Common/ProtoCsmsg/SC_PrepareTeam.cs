using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_PrepareTeam : IMessage<SC_PrepareTeam>, IMessage, IEquatable<SC_PrepareTeam>, IDeepCloneable<SC_PrepareTeam>
{
	private static readonly MessageParser<SC_PrepareTeam> _parser = new MessageParser<SC_PrepareTeam>(() => new SC_PrepareTeam());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int TeamIdFieldNumber = 2;

	private ulong teamId_;

	public const int PrepareFieldNumber = 3;

	private bool prepare_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_PrepareTeam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(7);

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
	public ulong TeamId
	{
		get
		{
			return teamId_;
		}
		set
		{
			teamId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Prepare
	{
		get
		{
			return prepare_;
		}
		set
		{
			prepare_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_PrepareTeam()
	{
	}

	[DebuggerNonUserCode]
	public SC_PrepareTeam(SC_PrepareTeam other)
		: this()
	{
		errorCode_ = other.errorCode_;
		teamId_ = other.teamId_;
		prepare_ = other.prepare_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_PrepareTeam Clone()
	{
		return new SC_PrepareTeam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_PrepareTeam);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_PrepareTeam other)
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
		if (TeamId != other.TeamId)
		{
			return false;
		}
		if (Prepare != other.Prepare)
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
		if (TeamId != 0L)
		{
			num ^= TeamId.GetHashCode();
		}
		if (Prepare)
		{
			num ^= Prepare.GetHashCode();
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
		if (TeamId != 0L)
		{
			output.WriteRawTag(16);
			output.WriteUInt64(TeamId);
		}
		if (Prepare)
		{
			output.WriteRawTag(24);
			output.WriteBool(Prepare);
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
		if (TeamId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(TeamId);
		}
		if (Prepare)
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
	public void MergeFrom(SC_PrepareTeam other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.TeamId != 0L)
			{
				TeamId = other.TeamId;
			}
			if (other.Prepare)
			{
				Prepare = other.Prepare;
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
				TeamId = input.ReadUInt64();
				break;
			case 24u:
				Prepare = input.ReadBool();
				break;
			}
		}
	}
}
