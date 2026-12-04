using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class RankUserData : IMessage<RankUserData>, IMessage, IEquatable<RankUserData>, IDeepCloneable<RankUserData>
{
	private static readonly MessageParser<RankUserData> _parser = new MessageParser<RankUserData>(() => new RankUserData());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private uint userId_;

	public const int BaseInfoFieldNumber = 2;

	private UserBaseSimpleShow baseInfo_;

	public const int RoleInfoFieldNumber = 3;

	private UserTroopRoleShowInfo roleInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<RankUserData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RankReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint UserId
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
	public UserBaseSimpleShow BaseInfo
	{
		get
		{
			return baseInfo_;
		}
		set
		{
			baseInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserTroopRoleShowInfo RoleInfo
	{
		get
		{
			return roleInfo_;
		}
		set
		{
			roleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RankUserData()
	{
	}

	[DebuggerNonUserCode]
	public RankUserData(RankUserData other)
		: this()
	{
		userId_ = other.userId_;
		baseInfo_ = ((other.baseInfo_ != null) ? other.baseInfo_.Clone() : null);
		roleInfo_ = ((other.roleInfo_ != null) ? other.roleInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public RankUserData Clone()
	{
		return new RankUserData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as RankUserData);
	}

	[DebuggerNonUserCode]
	public bool Equals(RankUserData other)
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
		if (!object.Equals(BaseInfo, other.BaseInfo))
		{
			return false;
		}
		if (!object.Equals(RoleInfo, other.RoleInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (baseInfo_ != null)
		{
			num ^= BaseInfo.GetHashCode();
		}
		if (roleInfo_ != null)
		{
			num ^= RoleInfo.GetHashCode();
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
		if (UserId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(UserId);
		}
		if (baseInfo_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(BaseInfo);
		}
		if (roleInfo_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(RoleInfo);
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
		if (UserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UserId);
		}
		if (baseInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BaseInfo);
		}
		if (roleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RoleInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RankUserData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.UserId != 0)
		{
			UserId = other.UserId;
		}
		if (other.baseInfo_ != null)
		{
			if (baseInfo_ == null)
			{
				BaseInfo = new UserBaseSimpleShow();
			}
			BaseInfo.MergeFrom(other.BaseInfo);
		}
		if (other.roleInfo_ != null)
		{
			if (roleInfo_ == null)
			{
				RoleInfo = new UserTroopRoleShowInfo();
			}
			RoleInfo.MergeFrom(other.RoleInfo);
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
				UserId = input.ReadUInt32();
				break;
			case 18u:
				if (baseInfo_ == null)
				{
					BaseInfo = new UserBaseSimpleShow();
				}
				input.ReadMessage(BaseInfo);
				break;
			case 26u:
				if (roleInfo_ == null)
				{
					RoleInfo = new UserTroopRoleShowInfo();
				}
				input.ReadMessage(RoleInfo);
				break;
			}
		}
	}
}
