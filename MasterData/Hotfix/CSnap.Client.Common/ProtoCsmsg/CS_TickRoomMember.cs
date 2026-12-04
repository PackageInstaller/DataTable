using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_TickRoomMember : IMessage<CS_TickRoomMember>, IMessage, IEquatable<CS_TickRoomMember>, IDeepCloneable<CS_TickRoomMember>
{
	private static readonly MessageParser<CS_TickRoomMember> _parser = new MessageParser<CS_TickRoomMember>(() => new CS_TickRoomMember());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private ulong userId_;

	public const int DisallowEnterFieldNumber = 2;

	private bool disallowEnter_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_TickRoomMember> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong UserId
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
	public bool DisallowEnter
	{
		get
		{
			return disallowEnter_;
		}
		set
		{
			disallowEnter_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_TickRoomMember()
	{
	}

	[DebuggerNonUserCode]
	public CS_TickRoomMember(CS_TickRoomMember other)
		: this()
	{
		userId_ = other.userId_;
		disallowEnter_ = other.disallowEnter_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_TickRoomMember Clone()
	{
		return new CS_TickRoomMember(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_TickRoomMember);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_TickRoomMember other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UserId != other.UserId)
		{
			return false;
		}
		if (DisallowEnter != other.DisallowEnter)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId != 0L)
		{
			num ^= UserId.GetHashCode();
		}
		if (DisallowEnter)
		{
			num ^= DisallowEnter.GetHashCode();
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
		if (UserId != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(UserId);
		}
		if (DisallowEnter)
		{
			output.WriteRawTag(16);
			output.WriteBool(DisallowEnter);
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
		if (UserId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(UserId);
		}
		if (DisallowEnter)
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
	public void MergeFrom(CS_TickRoomMember other)
	{
		if (other != null)
		{
			if (other.UserId != 0L)
			{
				UserId = other.UserId;
			}
			if (other.DisallowEnter)
			{
				DisallowEnter = other.DisallowEnter;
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
				UserId = input.ReadUInt64();
				break;
			case 16u:
				DisallowEnter = input.ReadBool();
				break;
			}
		}
	}
}
