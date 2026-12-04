using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class player_team : IMessage<player_team>, IMessage, IEquatable<player_team>, IDeepCloneable<player_team>
{
	private static readonly MessageParser<player_team> _parser = new MessageParser<player_team>(() => new player_team());

	private UnknownFieldSet _unknownFields;

	public const int RolesFieldNumber = 1;

	private static readonly FieldCodec<player_role> _repeated_roles_codec = FieldCodec.ForMessage(10u, player_role.Parser);

	private readonly RepeatedField<player_role> roles_ = new RepeatedField<player_role>();

	public const int MainRoleIndexFieldNumber = 2;

	private int mainRoleIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<player_team> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DsaBattleReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<player_role> Roles => roles_;

	[DebuggerNonUserCode]
	public int MainRoleIndex
	{
		get
		{
			return mainRoleIndex_;
		}
		set
		{
			mainRoleIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public player_team()
	{
	}

	[DebuggerNonUserCode]
	public player_team(player_team other)
		: this()
	{
		roles_ = other.roles_.Clone();
		mainRoleIndex_ = other.mainRoleIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public player_team Clone()
	{
		return new player_team(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as player_team);
	}

	[DebuggerNonUserCode]
	public bool Equals(player_team other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roles_.Equals(other.roles_))
		{
			return false;
		}
		if (MainRoleIndex != other.MainRoleIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= roles_.GetHashCode();
		if (MainRoleIndex != 0)
		{
			num ^= MainRoleIndex.GetHashCode();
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
		roles_.WriteTo(output, _repeated_roles_codec);
		if (MainRoleIndex != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(MainRoleIndex);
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
		num += roles_.CalculateSize(_repeated_roles_codec);
		if (MainRoleIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MainRoleIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(player_team other)
	{
		if (other != null)
		{
			roles_.Add(other.roles_);
			if (other.MainRoleIndex != 0)
			{
				MainRoleIndex = other.MainRoleIndex;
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
				roles_.AddEntriesFrom(input, _repeated_roles_codec);
				break;
			case 16u:
				MainRoleIndex = input.ReadInt32();
				break;
			}
		}
	}
}
