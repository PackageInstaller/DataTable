using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class RankDataEntity : IMessage<RankDataEntity>, IMessage, IEquatable<RankDataEntity>, IDeepCloneable<RankDataEntity>
{
	private static readonly MessageParser<RankDataEntity> _parser = new MessageParser<RankDataEntity>(() => new RankDataEntity());

	private UnknownFieldSet _unknownFields;

	public const int UserDataFieldNumber = 4;

	private RankUserData userData_;

	public const int GuildDataFieldNumber = 5;

	private RankGuildData guildData_;

	public const int RoleDataFieldNumber = 6;

	private RankRoleData roleData_;

	[DebuggerNonUserCode]
	public static MessageParser<RankDataEntity> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RankReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RankUserData UserData
	{
		get
		{
			return userData_;
		}
		set
		{
			userData_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RankGuildData GuildData
	{
		get
		{
			return guildData_;
		}
		set
		{
			guildData_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RankRoleData RoleData
	{
		get
		{
			return roleData_;
		}
		set
		{
			roleData_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RankDataEntity()
	{
	}

	[DebuggerNonUserCode]
	public RankDataEntity(RankDataEntity other)
		: this()
	{
		userData_ = ((other.userData_ != null) ? other.userData_.Clone() : null);
		guildData_ = ((other.guildData_ != null) ? other.guildData_.Clone() : null);
		roleData_ = ((other.roleData_ != null) ? other.roleData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public RankDataEntity Clone()
	{
		return new RankDataEntity(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as RankDataEntity);
	}

	[DebuggerNonUserCode]
	public bool Equals(RankDataEntity other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(UserData, other.UserData))
		{
			return false;
		}
		if (!object.Equals(GuildData, other.GuildData))
		{
			return false;
		}
		if (!object.Equals(RoleData, other.RoleData))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (userData_ != null)
		{
			num ^= UserData.GetHashCode();
		}
		if (guildData_ != null)
		{
			num ^= GuildData.GetHashCode();
		}
		if (roleData_ != null)
		{
			num ^= RoleData.GetHashCode();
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
		if (userData_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(UserData);
		}
		if (guildData_ != null)
		{
			output.WriteRawTag(42);
			output.WriteMessage(GuildData);
		}
		if (roleData_ != null)
		{
			output.WriteRawTag(50);
			output.WriteMessage(RoleData);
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
		if (userData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserData);
		}
		if (guildData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GuildData);
		}
		if (roleData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RoleData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RankDataEntity other)
	{
		if (other == null)
		{
			return;
		}
		if (other.userData_ != null)
		{
			if (userData_ == null)
			{
				UserData = new RankUserData();
			}
			UserData.MergeFrom(other.UserData);
		}
		if (other.guildData_ != null)
		{
			if (guildData_ == null)
			{
				GuildData = new RankGuildData();
			}
			GuildData.MergeFrom(other.GuildData);
		}
		if (other.roleData_ != null)
		{
			if (roleData_ == null)
			{
				RoleData = new RankRoleData();
			}
			RoleData.MergeFrom(other.RoleData);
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
			case 34u:
				if (userData_ == null)
				{
					UserData = new RankUserData();
				}
				input.ReadMessage(UserData);
				break;
			case 42u:
				if (guildData_ == null)
				{
					GuildData = new RankGuildData();
				}
				input.ReadMessage(GuildData);
				break;
			case 50u:
				if (roleData_ == null)
				{
					RoleData = new RankRoleData();
				}
				input.ReadMessage(RoleData);
				break;
			}
		}
	}
}
