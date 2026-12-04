using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class Character : IMessage<Character>, IMessage, IEquatable<Character>, IDeepCloneable<Character>
{
	private static readonly MessageParser<Character> _parser = new MessageParser<Character>(() => new Character());

	private UnknownFieldSet _unknownFields;

	public const int ServerIdFieldNumber = 1;

	private int serverId_;

	public const int GuidFieldNumber = 2;

	private ulong guid_;

	public const int NameFieldNumber = 3;

	private string name_ = "";

	public const int CreateTsFieldNumber = 4;

	private long createTs_;

	public const int LastLoginFieldNumber = 5;

	private bool lastLogin_;

	public const int LevelFieldNumber = 6;

	private int level_;

	public const int GuildNameFieldNumber = 7;

	private string guildName_ = "";

	public const int PowerFieldNumber = 8;

	private long power_;

	public const int AvatarFieldNumber = 9;

	private int avatar_;

	public const int IsNewFieldNumber = 10;

	private bool isNew_;

	[DebuggerNonUserCode]
	public static MessageParser<Character> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ServerId
	{
		get
		{
			return serverId_;
		}
		set
		{
			serverId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong Guid
	{
		get
		{
			return guid_;
		}
		set
		{
			guid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Name
	{
		get
		{
			return name_;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long CreateTs
	{
		get
		{
			return createTs_;
		}
		set
		{
			createTs_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool LastLogin
	{
		get
		{
			return lastLogin_;
		}
		set
		{
			lastLogin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string GuildName
	{
		get
		{
			return guildName_;
		}
		set
		{
			guildName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long Power
	{
		get
		{
			return power_;
		}
		set
		{
			power_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Avatar
	{
		get
		{
			return avatar_;
		}
		set
		{
			avatar_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsNew
	{
		get
		{
			return isNew_;
		}
		set
		{
			isNew_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Character()
	{
	}

	[DebuggerNonUserCode]
	public Character(Character other)
		: this()
	{
		serverId_ = other.serverId_;
		guid_ = other.guid_;
		name_ = other.name_;
		createTs_ = other.createTs_;
		lastLogin_ = other.lastLogin_;
		level_ = other.level_;
		guildName_ = other.guildName_;
		power_ = other.power_;
		avatar_ = other.avatar_;
		isNew_ = other.isNew_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public Character Clone()
	{
		return new Character(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as Character);
	}

	[DebuggerNonUserCode]
	public bool Equals(Character other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ServerId != other.ServerId)
		{
			return false;
		}
		if (Guid != other.Guid)
		{
			return false;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (CreateTs != other.CreateTs)
		{
			return false;
		}
		if (LastLogin != other.LastLogin)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (GuildName != other.GuildName)
		{
			return false;
		}
		if (Power != other.Power)
		{
			return false;
		}
		if (Avatar != other.Avatar)
		{
			return false;
		}
		if (IsNew != other.IsNew)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ServerId != 0)
		{
			num ^= ServerId.GetHashCode();
		}
		if (Guid != 0L)
		{
			num ^= Guid.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (CreateTs != 0L)
		{
			num ^= CreateTs.GetHashCode();
		}
		if (LastLogin)
		{
			num ^= LastLogin.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (GuildName.Length != 0)
		{
			num ^= GuildName.GetHashCode();
		}
		if (Power != 0L)
		{
			num ^= Power.GetHashCode();
		}
		if (Avatar != 0)
		{
			num ^= Avatar.GetHashCode();
		}
		if (IsNew)
		{
			num ^= IsNew.GetHashCode();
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
		if (ServerId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ServerId);
		}
		if (Guid != 0L)
		{
			output.WriteRawTag(16);
			output.WriteUInt64(Guid);
		}
		if (Name.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(Name);
		}
		if (CreateTs != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(CreateTs);
		}
		if (LastLogin)
		{
			output.WriteRawTag(40);
			output.WriteBool(LastLogin);
		}
		if (Level != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(Level);
		}
		if (GuildName.Length != 0)
		{
			output.WriteRawTag(58);
			output.WriteString(GuildName);
		}
		if (Power != 0L)
		{
			output.WriteRawTag(64);
			output.WriteInt64(Power);
		}
		if (Avatar != 0)
		{
			output.WriteRawTag(72);
			output.WriteInt32(Avatar);
		}
		if (IsNew)
		{
			output.WriteRawTag(80);
			output.WriteBool(IsNew);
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
		if (ServerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ServerId);
		}
		if (Guid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Guid);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (CreateTs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CreateTs);
		}
		if (LastLogin)
		{
			num += 2;
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (GuildName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GuildName);
		}
		if (Power != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Power);
		}
		if (Avatar != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Avatar);
		}
		if (IsNew)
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
	public void MergeFrom(Character other)
	{
		if (other != null)
		{
			if (other.ServerId != 0)
			{
				ServerId = other.ServerId;
			}
			if (other.Guid != 0L)
			{
				Guid = other.Guid;
			}
			if (other.Name.Length != 0)
			{
				Name = other.Name;
			}
			if (other.CreateTs != 0L)
			{
				CreateTs = other.CreateTs;
			}
			if (other.LastLogin)
			{
				LastLogin = other.LastLogin;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.GuildName.Length != 0)
			{
				GuildName = other.GuildName;
			}
			if (other.Power != 0L)
			{
				Power = other.Power;
			}
			if (other.Avatar != 0)
			{
				Avatar = other.Avatar;
			}
			if (other.IsNew)
			{
				IsNew = other.IsNew;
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
			case 8u:
				ServerId = input.ReadInt32();
				break;
			case 16u:
				Guid = input.ReadUInt64();
				break;
			case 26u:
				Name = input.ReadString();
				break;
			case 32u:
				CreateTs = input.ReadInt64();
				break;
			case 40u:
				LastLogin = input.ReadBool();
				break;
			case 48u:
				Level = input.ReadInt32();
				break;
			case 58u:
				GuildName = input.ReadString();
				break;
			case 64u:
				Power = input.ReadInt64();
				break;
			case 72u:
				Avatar = input.ReadInt32();
				break;
			case 80u:
				IsNew = input.ReadBool();
				break;
			}
		}
	}
}
