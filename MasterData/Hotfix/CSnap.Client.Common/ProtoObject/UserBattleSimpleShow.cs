using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserBattleSimpleShow : IMessage<UserBattleSimpleShow>, IMessage, IEquatable<UserBattleSimpleShow>, IDeepCloneable<UserBattleSimpleShow>
{
	private static readonly MessageParser<UserBattleSimpleShow> _parser = new MessageParser<UserBattleSimpleShow>(() => new UserBattleSimpleShow());

	private UnknownFieldSet _unknownFields;

	public const int UserBaseFieldNumber = 1;

	private UserBaseSimpleShow userBase_;

	public const int TroopFieldNumber = 2;

	private UserTroopRoleBaseShowInfo troop_;

	public const int CampIdFieldNumber = 3;

	private int campId_;

	[DebuggerNonUserCode]
	public static MessageParser<UserBattleSimpleShow> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public UserBaseSimpleShow UserBase
	{
		get
		{
			return userBase_;
		}
		set
		{
			userBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserTroopRoleBaseShowInfo Troop
	{
		get
		{
			return troop_;
		}
		set
		{
			troop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CampId
	{
		get
		{
			return campId_;
		}
		set
		{
			campId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserBattleSimpleShow()
	{
	}

	[DebuggerNonUserCode]
	public UserBattleSimpleShow(UserBattleSimpleShow other)
		: this()
	{
		userBase_ = ((other.userBase_ != null) ? other.userBase_.Clone() : null);
		troop_ = ((other.troop_ != null) ? other.troop_.Clone() : null);
		campId_ = other.campId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserBattleSimpleShow Clone()
	{
		return new UserBattleSimpleShow(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserBattleSimpleShow);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserBattleSimpleShow other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(UserBase, other.UserBase))
		{
			return false;
		}
		if (!object.Equals(Troop, other.Troop))
		{
			return false;
		}
		if (CampId != other.CampId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (userBase_ != null)
		{
			num ^= UserBase.GetHashCode();
		}
		if (troop_ != null)
		{
			num ^= Troop.GetHashCode();
		}
		if (CampId != 0)
		{
			num ^= CampId.GetHashCode();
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
		if (userBase_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(UserBase);
		}
		if (troop_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(Troop);
		}
		if (CampId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(CampId);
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
		if (userBase_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserBase);
		}
		if (troop_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Troop);
		}
		if (CampId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CampId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserBattleSimpleShow other)
	{
		if (other == null)
		{
			return;
		}
		if (other.userBase_ != null)
		{
			if (userBase_ == null)
			{
				UserBase = new UserBaseSimpleShow();
			}
			UserBase.MergeFrom(other.UserBase);
		}
		if (other.troop_ != null)
		{
			if (troop_ == null)
			{
				Troop = new UserTroopRoleBaseShowInfo();
			}
			Troop.MergeFrom(other.Troop);
		}
		if (other.CampId != 0)
		{
			CampId = other.CampId;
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
			case 10u:
				if (userBase_ == null)
				{
					UserBase = new UserBaseSimpleShow();
				}
				input.ReadMessage(UserBase);
				break;
			case 18u:
				if (troop_ == null)
				{
					Troop = new UserTroopRoleBaseShowInfo();
				}
				input.ReadMessage(Troop);
				break;
			case 24u:
				CampId = input.ReadInt32();
				break;
			}
		}
	}
}
