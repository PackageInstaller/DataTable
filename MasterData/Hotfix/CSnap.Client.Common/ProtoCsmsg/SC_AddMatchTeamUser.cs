using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_AddMatchTeamUser : IMessage<SC_AddMatchTeamUser>, IMessage, IEquatable<SC_AddMatchTeamUser>, IDeepCloneable<SC_AddMatchTeamUser>
{
	private static readonly MessageParser<SC_AddMatchTeamUser> _parser = new MessageParser<SC_AddMatchTeamUser>(() => new SC_AddMatchTeamUser());

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int index_;

	public const int UserFieldNumber = 2;

	private UserMatchBattleInfo user_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_AddMatchTeamUser> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserMatchBattleInfo User
	{
		get
		{
			return user_;
		}
		set
		{
			user_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_AddMatchTeamUser()
	{
	}

	[DebuggerNonUserCode]
	public SC_AddMatchTeamUser(SC_AddMatchTeamUser other)
		: this()
	{
		index_ = other.index_;
		user_ = ((other.user_ != null) ? other.user_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_AddMatchTeamUser Clone()
	{
		return new SC_AddMatchTeamUser(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_AddMatchTeamUser);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_AddMatchTeamUser other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (!object.Equals(User, other.User))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (user_ != null)
		{
			num ^= User.GetHashCode();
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
		if (Index != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Index);
		}
		if (user_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(User);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (user_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(User);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_AddMatchTeamUser other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Index != 0)
		{
			Index = other.Index;
		}
		if (other.user_ != null)
		{
			if (user_ == null)
			{
				User = new UserMatchBattleInfo();
			}
			User.MergeFrom(other.User);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				Index = input.ReadInt32();
				break;
			case 18u:
				if (user_ == null)
				{
					User = new UserMatchBattleInfo();
				}
				input.ReadMessage(User);
				break;
			}
		}
	}
}
