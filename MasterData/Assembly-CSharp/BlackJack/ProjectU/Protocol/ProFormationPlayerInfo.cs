using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFormationPlayerInfo : IMessage<ProFormationPlayerInfo>, IMessage, IEquatable<ProFormationPlayerInfo>, IDeepCloneable<ProFormationPlayerInfo>
{
	private static readonly MessageParser<ProFormationPlayerInfo> _parser = new MessageParser<ProFormationPlayerInfo>(() => new ProFormationPlayerInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int NameFieldNumber = 2;

	private string Name_ = "";

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int HeadIconFieldNumber = 4;

	private long HeadIcon_;

	public const int EquipTitleIdFieldNumber = 5;

	private int EquipTitleId_;

	public const int BattleShowIconFieldNumber = 6;

	private long BattleShowIcon_;

	public const int AchieveTagIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_AchieveTagIds_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> AchieveTagIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProFormationPlayerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long HeadIcon
	{
		get
		{
			return HeadIcon_;
		}
		set
		{
			HeadIcon_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EquipTitleId
	{
		get
		{
			return EquipTitleId_;
		}
		set
		{
			EquipTitleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long BattleShowIcon
	{
		get
		{
			return BattleShowIcon_;
		}
		set
		{
			BattleShowIcon_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AchieveTagIds => AchieveTagIds_;

	[DebuggerNonUserCode]
	public ProFormationPlayerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFormationPlayerInfo(ProFormationPlayerInfo _1)
		: this()
	{
		UserId_ = _1.UserId_;
		Name_ = _1.Name_;
		Level_ = _1.Level_;
		HeadIcon_ = _1.HeadIcon_;
		EquipTitleId_ = _1.EquipTitleId_;
		BattleShowIcon_ = _1.BattleShowIcon_;
		AchieveTagIds_ = _1.AchieveTagIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFormationPlayerInfo Clone()
	{
		return new ProFormationPlayerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFormationPlayerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFormationPlayerInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (Name != _1.Name)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (HeadIcon != _1.HeadIcon)
		{
			return false;
		}
		if (EquipTitleId != _1.EquipTitleId)
		{
			return false;
		}
		if (BattleShowIcon != _1.BattleShowIcon)
		{
			return false;
		}
		if (!AchieveTagIds_.Equals(_1.AchieveTagIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (HeadIcon != 0L)
		{
			num ^= HeadIcon.GetHashCode();
		}
		if (EquipTitleId != 0)
		{
			num ^= EquipTitleId.GetHashCode();
		}
		if (BattleShowIcon != 0L)
		{
			num ^= BattleShowIcon.GetHashCode();
		}
		num ^= AchieveTagIds_.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(UserId);
		}
		if (Name.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(Name);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Level);
		}
		if (HeadIcon != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(HeadIcon);
		}
		if (EquipTitleId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(EquipTitleId);
		}
		if (BattleShowIcon != 0L)
		{
			_1.WriteRawTag(48);
			_1.WriteInt64(BattleShowIcon);
		}
		AchieveTagIds_.WriteTo(_1, _repeated_AchieveTagIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (HeadIcon != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HeadIcon);
		}
		if (EquipTitleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EquipTitleId);
		}
		if (BattleShowIcon != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BattleShowIcon);
		}
		num += AchieveTagIds_.CalculateSize(_repeated_AchieveTagIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFormationPlayerInfo _1)
	{
		if (_1 != null)
		{
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.HeadIcon != 0L)
			{
				HeadIcon = _1.HeadIcon;
			}
			if (_1.EquipTitleId != 0)
			{
				EquipTitleId = _1.EquipTitleId;
			}
			if (_1.BattleShowIcon != 0L)
			{
				BattleShowIcon = _1.BattleShowIcon;
			}
			AchieveTagIds_.Add(_1.AchieveTagIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 10u:
				UserId = _1.ReadString();
				break;
			case 18u:
				Name = _1.ReadString();
				break;
			case 24u:
				Level = _1.ReadInt32();
				break;
			case 32u:
				HeadIcon = _1.ReadInt64();
				break;
			case 40u:
				EquipTitleId = _1.ReadInt32();
				break;
			case 48u:
				BattleShowIcon = _1.ReadInt64();
				break;
			case 56u:
			case 58u:
				AchieveTagIds_.AddEntriesFrom(_1, _repeated_AchieveTagIds_codec);
				break;
			}
		}
	}
}
