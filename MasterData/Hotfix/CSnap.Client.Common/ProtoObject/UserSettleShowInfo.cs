using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserSettleShowInfo : IMessage<UserSettleShowInfo>, IMessage, IEquatable<UserSettleShowInfo>, IDeepCloneable<UserSettleShowInfo>
{
	private static readonly MessageParser<UserSettleShowInfo> _parser = new MessageParser<UserSettleShowInfo>(() => new UserSettleShowInfo());

	private UnknownFieldSet _unknownFields;

	public const int TroopFieldNumber = 2;

	private UserTroop troop_;

	public const int UserSettlementFieldNumber = 3;

	private UserSettlement userSettlement_;

	public const int LikeCountFieldNumber = 4;

	private int likeCount_;

	public const int CampFieldNumber = 5;

	private int camp_;

	public const int IsAiFieldNumber = 6;

	private bool isAi_;

	public const int UserBaseSimpleShowFieldNumber = 7;

	private UserBaseSimpleShow userBaseSimpleShow_;

	[DebuggerNonUserCode]
	public static MessageParser<UserSettleShowInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public UserTroop Troop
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
	public UserSettlement UserSettlement
	{
		get
		{
			return userSettlement_;
		}
		set
		{
			userSettlement_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LikeCount
	{
		get
		{
			return likeCount_;
		}
		set
		{
			likeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Camp
	{
		get
		{
			return camp_;
		}
		set
		{
			camp_ = value;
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
	public UserSettleShowInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserSettleShowInfo(UserSettleShowInfo other)
		: this()
	{
		troop_ = ((other.troop_ != null) ? other.troop_.Clone() : null);
		userSettlement_ = ((other.userSettlement_ != null) ? other.userSettlement_.Clone() : null);
		likeCount_ = other.likeCount_;
		camp_ = other.camp_;
		isAi_ = other.isAi_;
		userBaseSimpleShow_ = ((other.userBaseSimpleShow_ != null) ? other.userBaseSimpleShow_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserSettleShowInfo Clone()
	{
		return new UserSettleShowInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserSettleShowInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserSettleShowInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Troop, other.Troop))
		{
			return false;
		}
		if (!object.Equals(UserSettlement, other.UserSettlement))
		{
			return false;
		}
		if (LikeCount != other.LikeCount)
		{
			return false;
		}
		if (Camp != other.Camp)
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
		if (troop_ != null)
		{
			num ^= Troop.GetHashCode();
		}
		if (userSettlement_ != null)
		{
			num ^= UserSettlement.GetHashCode();
		}
		if (LikeCount != 0)
		{
			num ^= LikeCount.GetHashCode();
		}
		if (Camp != 0)
		{
			num ^= Camp.GetHashCode();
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
		if (troop_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(Troop);
		}
		if (userSettlement_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(UserSettlement);
		}
		if (LikeCount != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(LikeCount);
		}
		if (Camp != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(Camp);
		}
		if (IsAi)
		{
			output.WriteRawTag(48);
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
		if (troop_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Troop);
		}
		if (userSettlement_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserSettlement);
		}
		if (LikeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LikeCount);
		}
		if (Camp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Camp);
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
	public void MergeFrom(UserSettleShowInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.troop_ != null)
		{
			if (troop_ == null)
			{
				Troop = new UserTroop();
			}
			Troop.MergeFrom(other.Troop);
		}
		if (other.userSettlement_ != null)
		{
			if (userSettlement_ == null)
			{
				UserSettlement = new UserSettlement();
			}
			UserSettlement.MergeFrom(other.UserSettlement);
		}
		if (other.LikeCount != 0)
		{
			LikeCount = other.LikeCount;
		}
		if (other.Camp != 0)
		{
			Camp = other.Camp;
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
			case 18u:
				if (troop_ == null)
				{
					Troop = new UserTroop();
				}
				input.ReadMessage(Troop);
				break;
			case 26u:
				if (userSettlement_ == null)
				{
					UserSettlement = new UserSettlement();
				}
				input.ReadMessage(UserSettlement);
				break;
			case 32u:
				LikeCount = input.ReadInt32();
				break;
			case 40u:
				Camp = input.ReadInt32();
				break;
			case 48u:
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
