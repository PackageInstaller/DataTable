using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserReadyEnterBattleInfo : IMessage<UserReadyEnterBattleInfo>, IMessage, IEquatable<UserReadyEnterBattleInfo>, IDeepCloneable<UserReadyEnterBattleInfo>
{
	private static readonly MessageParser<UserReadyEnterBattleInfo> _parser = new MessageParser<UserReadyEnterBattleInfo>(() => new UserReadyEnterBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int CampFieldNumber = 1;

	private int camp_;

	public const int UserBaseSimpleShowFieldNumber = 2;

	private UserBaseSimpleShow userBaseSimpleShow_;

	public const int UserTroopShowBaseFieldNumber = 3;

	private UserTroopShowBase userTroopShowBase_;

	[DebuggerNonUserCode]
	public static MessageParser<UserReadyEnterBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleBanPickReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public UserReadyEnterBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserReadyEnterBattleInfo(UserReadyEnterBattleInfo other)
		: this()
	{
		camp_ = other.camp_;
		userBaseSimpleShow_ = ((other.userBaseSimpleShow_ != null) ? other.userBaseSimpleShow_.Clone() : null);
		userTroopShowBase_ = ((other.userTroopShowBase_ != null) ? other.userTroopShowBase_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserReadyEnterBattleInfo Clone()
	{
		return new UserReadyEnterBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserReadyEnterBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserReadyEnterBattleInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Camp != other.Camp)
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
		if (Camp != 0)
		{
			num ^= Camp.GetHashCode();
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
		if (Camp != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Camp);
		}
		if (userBaseSimpleShow_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(UserBaseSimpleShow);
		}
		if (userTroopShowBase_ != null)
		{
			output.WriteRawTag(26);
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
		if (Camp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Camp);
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
	public void MergeFrom(UserReadyEnterBattleInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Camp != 0)
		{
			Camp = other.Camp;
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
			case 8u:
				Camp = input.ReadInt32();
				break;
			case 18u:
				if (userBaseSimpleShow_ == null)
				{
					UserBaseSimpleShow = new UserBaseSimpleShow();
				}
				input.ReadMessage(UserBaseSimpleShow);
				break;
			case 26u:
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
