using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_UpdateBattleRoomUsers : IMessage<SC_UpdateBattleRoomUsers>, IMessage, IEquatable<SC_UpdateBattleRoomUsers>, IDeepCloneable<SC_UpdateBattleRoomUsers>
{
	private static readonly MessageParser<SC_UpdateBattleRoomUsers> _parser = new MessageParser<SC_UpdateBattleRoomUsers>(() => new SC_UpdateBattleRoomUsers());

	private UnknownFieldSet _unknownFields;

	public const int AllUsersFieldNumber = 2;

	private static readonly FieldCodec<UserBattleShowInfo> _repeated_allUsers_codec = FieldCodec.ForMessage(18u, UserBattleShowInfo.Parser);

	private readonly RepeatedField<UserBattleShowInfo> allUsers_ = new RepeatedField<UserBattleShowInfo>();

	public const int AllSpectatorFieldNumber = 3;

	private static readonly FieldCodec<UserBattleShowInfo> _repeated_allSpectator_codec = FieldCodec.ForMessage(26u, UserBattleShowInfo.Parser);

	private readonly RepeatedField<UserBattleShowInfo> allSpectator_ = new RepeatedField<UserBattleShowInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_UpdateBattleRoomUsers> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<UserBattleShowInfo> AllUsers => allUsers_;

	[DebuggerNonUserCode]
	public RepeatedField<UserBattleShowInfo> AllSpectator => allSpectator_;

	[DebuggerNonUserCode]
	public SC_UpdateBattleRoomUsers()
	{
	}

	[DebuggerNonUserCode]
	public SC_UpdateBattleRoomUsers(SC_UpdateBattleRoomUsers other)
		: this()
	{
		allUsers_ = other.allUsers_.Clone();
		allSpectator_ = other.allSpectator_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UpdateBattleRoomUsers Clone()
	{
		return new SC_UpdateBattleRoomUsers(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UpdateBattleRoomUsers);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UpdateBattleRoomUsers other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!allUsers_.Equals(other.allUsers_))
		{
			return false;
		}
		if (!allSpectator_.Equals(other.allSpectator_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= allUsers_.GetHashCode();
		num ^= allSpectator_.GetHashCode();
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
		allUsers_.WriteTo(output, _repeated_allUsers_codec);
		allSpectator_.WriteTo(output, _repeated_allSpectator_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += allUsers_.CalculateSize(_repeated_allUsers_codec);
		num += allSpectator_.CalculateSize(_repeated_allSpectator_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_UpdateBattleRoomUsers other)
	{
		if (other != null)
		{
			allUsers_.Add(other.allUsers_);
			allSpectator_.Add(other.allSpectator_);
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
			case 18u:
				allUsers_.AddEntriesFrom(input, _repeated_allUsers_codec);
				break;
			case 26u:
				allSpectator_.AddEntriesFrom(input, _repeated_allSpectator_codec);
				break;
			}
		}
	}
}
