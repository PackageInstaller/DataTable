using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserMatchBattleViewInfo : IMessage<UserMatchBattleViewInfo>, IMessage, IEquatable<UserMatchBattleViewInfo>, IDeepCloneable<UserMatchBattleViewInfo>
{
	private static readonly MessageParser<UserMatchBattleViewInfo> _parser = new MessageParser<UserMatchBattleViewInfo>(() => new UserMatchBattleViewInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserBaseSimpleShowFieldNumber = 1;

	private UserBaseSimpleShow userBaseSimpleShow_;

	public const int OwnerFieldNumber = 2;

	private bool owner_;

	[DebuggerNonUserCode]
	public static MessageParser<UserMatchBattleViewInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public UserMatchBattleViewInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserMatchBattleViewInfo(UserMatchBattleViewInfo other)
		: this()
	{
		userBaseSimpleShow_ = ((other.userBaseSimpleShow_ != null) ? other.userBaseSimpleShow_.Clone() : null);
		owner_ = other.owner_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserMatchBattleViewInfo Clone()
	{
		return new UserMatchBattleViewInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserMatchBattleViewInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserMatchBattleViewInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(UserBaseSimpleShow, other.UserBaseSimpleShow))
		{
			return false;
		}
		if (Owner != other.Owner)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (userBaseSimpleShow_ != null)
		{
			num ^= UserBaseSimpleShow.GetHashCode();
		}
		if (Owner)
		{
			num ^= Owner.GetHashCode();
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
		if (userBaseSimpleShow_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(UserBaseSimpleShow);
		}
		if (Owner)
		{
			output.WriteRawTag(16);
			output.WriteBool(Owner);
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
		if (userBaseSimpleShow_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserBaseSimpleShow);
		}
		if (Owner)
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
	public void MergeFrom(UserMatchBattleViewInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.userBaseSimpleShow_ != null)
		{
			if (userBaseSimpleShow_ == null)
			{
				UserBaseSimpleShow = new UserBaseSimpleShow();
			}
			UserBaseSimpleShow.MergeFrom(other.UserBaseSimpleShow);
		}
		if (other.Owner)
		{
			Owner = other.Owner;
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
				if (userBaseSimpleShow_ == null)
				{
					UserBaseSimpleShow = new UserBaseSimpleShow();
				}
				input.ReadMessage(UserBaseSimpleShow);
				break;
			case 16u:
				Owner = input.ReadBool();
				break;
			}
		}
	}
}
