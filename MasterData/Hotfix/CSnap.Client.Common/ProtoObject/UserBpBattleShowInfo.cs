using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserBpBattleShowInfo : IMessage<UserBpBattleShowInfo>, IMessage, IEquatable<UserBpBattleShowInfo>, IDeepCloneable<UserBpBattleShowInfo>
{
	private static readonly MessageParser<UserBpBattleShowInfo> _parser = new MessageParser<UserBpBattleShowInfo>(() => new UserBpBattleShowInfo());

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int index_;

	public const int PickRoleIdFieldNumber = 2;

	private int pickRoleId_;

	public const int IsAiFieldNumber = 3;

	private bool isAi_;

	public const int UserBaseSimpleShowFieldNumber = 7;

	private UserBaseSimpleShow userBaseSimpleShow_;

	[DebuggerNonUserCode]
	public static MessageParser<UserBpBattleShowInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleBanPickReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int PickRoleId
	{
		get
		{
			return pickRoleId_;
		}
		set
		{
			pickRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsAi
	{
		get
		{
			return isAi_;
		}
		set
		{
			isAi_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserBaseSimpleShow UserBaseSimpleShow
	{
		get
		{
			return userBaseSimpleShow_;
		}
		set
		{
			userBaseSimpleShow_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserBpBattleShowInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserBpBattleShowInfo(UserBpBattleShowInfo other)
		: this()
	{
		index_ = other.index_;
		pickRoleId_ = other.pickRoleId_;
		isAi_ = other.isAi_;
		userBaseSimpleShow_ = ((other.userBaseSimpleShow_ != null) ? other.userBaseSimpleShow_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserBpBattleShowInfo Clone()
	{
		return new UserBpBattleShowInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserBpBattleShowInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserBpBattleShowInfo other)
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
		if (PickRoleId != other.PickRoleId)
		{
			return false;
		}
		if (IsAi != other.IsAi)
		{
			return false;
		}
		if (!object.Equals(UserBaseSimpleShow, other.UserBaseSimpleShow))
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
		if (PickRoleId != 0)
		{
			num ^= PickRoleId.GetHashCode();
		}
		if (IsAi)
		{
			num ^= IsAi.GetHashCode();
		}
		if (userBaseSimpleShow_ != null)
		{
			num ^= UserBaseSimpleShow.GetHashCode();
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
		if (PickRoleId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(PickRoleId);
		}
		if (IsAi)
		{
			output.WriteRawTag(24);
			output.WriteBool(IsAi);
		}
		if (userBaseSimpleShow_ != null)
		{
			output.WriteRawTag(58);
			output.WriteMessage(UserBaseSimpleShow);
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
		if (PickRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PickRoleId);
		}
		if (IsAi)
		{
			num += 2;
		}
		if (userBaseSimpleShow_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserBaseSimpleShow);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserBpBattleShowInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Index != 0)
		{
			Index = other.Index;
		}
		if (other.PickRoleId != 0)
		{
			PickRoleId = other.PickRoleId;
		}
		if (other.IsAi)
		{
			IsAi = other.IsAi;
		}
		if (other.userBaseSimpleShow_ != null)
		{
			if (userBaseSimpleShow_ == null)
			{
				UserBaseSimpleShow = new UserBaseSimpleShow();
			}
			UserBaseSimpleShow.MergeFrom(other.UserBaseSimpleShow);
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
			case 16u:
				PickRoleId = input.ReadInt32();
				break;
			case 24u:
				IsAi = input.ReadBool();
				break;
			case 58u:
				if (userBaseSimpleShow_ == null)
				{
					UserBaseSimpleShow = new UserBaseSimpleShow();
				}
				input.ReadMessage(UserBaseSimpleShow);
				break;
			}
		}
	}
}
