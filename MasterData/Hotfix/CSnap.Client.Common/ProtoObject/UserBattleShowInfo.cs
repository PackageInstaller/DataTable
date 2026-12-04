using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserBattleShowInfo : IMessage<UserBattleShowInfo>, IMessage, IEquatable<UserBattleShowInfo>, IDeepCloneable<UserBattleShowInfo>
{
	private static readonly MessageParser<UserBattleShowInfo> _parser = new MessageParser<UserBattleShowInfo>(() => new UserBattleShowInfo());

	private UnknownFieldSet _unknownFields;

	public const int StateFieldNumber = 2;

	private int state_;

	public const int OwnerFieldNumber = 3;

	private bool owner_;

	public const int IsAiFieldNumber = 5;

	private bool isAi_;

	public const int UserBaseSimpleShowFieldNumber = 7;

	private UserBaseSimpleShow userBaseSimpleShow_;

	public const int UserTroopShowBaseFieldNumber = 8;

	private UserTroopShowBase userTroopShowBase_;

	[DebuggerNonUserCode]
	public static MessageParser<UserBattleShowInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Owner
	{
		get
		{
			return owner_;
		}
		set
		{
			owner_ = value;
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
	public UserTroopShowBase UserTroopShowBase
	{
		get
		{
			return userTroopShowBase_;
		}
		set
		{
			userTroopShowBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserBattleShowInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserBattleShowInfo(UserBattleShowInfo other)
		: this()
	{
		state_ = other.state_;
		owner_ = other.owner_;
		isAi_ = other.isAi_;
		userBaseSimpleShow_ = ((other.userBaseSimpleShow_ != null) ? other.userBaseSimpleShow_.Clone() : null);
		userTroopShowBase_ = ((other.userTroopShowBase_ != null) ? other.userTroopShowBase_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserBattleShowInfo Clone()
	{
		return new UserBattleShowInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserBattleShowInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserBattleShowInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (State != other.State)
		{
			return false;
		}
		if (Owner != other.Owner)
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
		if (!object.Equals(UserTroopShowBase, other.UserTroopShowBase))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (State != 0)
		{
			num ^= State.GetHashCode();
		}
		if (Owner)
		{
			num ^= Owner.GetHashCode();
		}
		if (IsAi)
		{
			num ^= IsAi.GetHashCode();
		}
		if (userBaseSimpleShow_ != null)
		{
			num ^= UserBaseSimpleShow.GetHashCode();
		}
		if (userTroopShowBase_ != null)
		{
			num ^= UserTroopShowBase.GetHashCode();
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
		if (State != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(State);
		}
		if (Owner)
		{
			output.WriteRawTag(24);
			output.WriteBool(Owner);
		}
		if (IsAi)
		{
			output.WriteRawTag(40);
			output.WriteBool(IsAi);
		}
		if (userBaseSimpleShow_ != null)
		{
			output.WriteRawTag(58);
			output.WriteMessage(UserBaseSimpleShow);
		}
		if (userTroopShowBase_ != null)
		{
			output.WriteRawTag(66);
			output.WriteMessage(UserTroopShowBase);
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
		if (State != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(State);
		}
		if (Owner)
		{
			num += 2;
		}
		if (IsAi)
		{
			num += 2;
		}
		if (userBaseSimpleShow_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserBaseSimpleShow);
		}
		if (userTroopShowBase_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserTroopShowBase);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserBattleShowInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.State != 0)
		{
			State = other.State;
		}
		if (other.Owner)
		{
			Owner = other.Owner;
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
		if (other.userTroopShowBase_ != null)
		{
			if (userTroopShowBase_ == null)
			{
				UserTroopShowBase = new UserTroopShowBase();
			}
			UserTroopShowBase.MergeFrom(other.UserTroopShowBase);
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
			case 16u:
				State = input.ReadInt32();
				break;
			case 24u:
				Owner = input.ReadBool();
				break;
			case 40u:
				IsAi = input.ReadBool();
				break;
			case 58u:
				if (userBaseSimpleShow_ == null)
				{
					UserBaseSimpleShow = new UserBaseSimpleShow();
				}
				input.ReadMessage(UserBaseSimpleShow);
				break;
			case 66u:
				if (userTroopShowBase_ == null)
				{
					UserTroopShowBase = new UserTroopShowBase();
				}
				input.ReadMessage(UserTroopShowBase);
				break;
			}
		}
	}
}
