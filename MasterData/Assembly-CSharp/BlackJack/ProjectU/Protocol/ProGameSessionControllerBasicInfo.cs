using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGameSessionControllerBasicInfo : IMessage<ProGameSessionControllerBasicInfo>, IMessage, IEquatable<ProGameSessionControllerBasicInfo>, IDeepCloneable<ProGameSessionControllerBasicInfo>
{
	private static readonly MessageParser<ProGameSessionControllerBasicInfo> _parser = new MessageParser<ProGameSessionControllerBasicInfo>(() => new ProGameSessionControllerBasicInfo());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int UserIdFieldNumber = 2;

	private string UserId_ = "";

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int HeadIconFieldNumber = 4;

	private long HeadIcon_;

	public const int LevelFieldNumber = 5;

	private int Level_;

	public const int IsRobotFieldNumber = 6;

	private bool IsRobot_;

	public const int EquipTitleIdFieldNumber = 7;

	private int EquipTitleId_;

	public const int BattleShowIconFieldNumber = 8;

	private long BattleShowIcon_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGameSessionControllerBasicInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(123);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ControllerId
	{
		get
		{
			return ControllerId_;
		}
		set
		{
			ControllerId_ = value;
		}
	}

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
	public bool IsRobot
	{
		get
		{
			return IsRobot_;
		}
		set
		{
			IsRobot_ = value;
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
	public ProGameSessionControllerBasicInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGameSessionControllerBasicInfo(ProGameSessionControllerBasicInfo _1)
		: this()
	{
		ControllerId_ = _1.ControllerId_;
		UserId_ = _1.UserId_;
		Name_ = _1.Name_;
		HeadIcon_ = _1.HeadIcon_;
		Level_ = _1.Level_;
		IsRobot_ = _1.IsRobot_;
		EquipTitleId_ = _1.EquipTitleId_;
		BattleShowIcon_ = _1.BattleShowIcon_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGameSessionControllerBasicInfo Clone()
	{
		return new ProGameSessionControllerBasicInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGameSessionControllerBasicInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGameSessionControllerBasicInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ControllerId != _1.ControllerId)
		{
			return false;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (Name != _1.Name)
		{
			return false;
		}
		if (HeadIcon != _1.HeadIcon)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (IsRobot != _1.IsRobot)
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
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ControllerId != 0)
		{
			num ^= ControllerId.GetHashCode();
		}
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (HeadIcon != 0L)
		{
			num ^= HeadIcon.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (IsRobot)
		{
			num ^= IsRobot.GetHashCode();
		}
		if (EquipTitleId != 0)
		{
			num ^= EquipTitleId.GetHashCode();
		}
		if (BattleShowIcon != 0L)
		{
			num ^= BattleShowIcon.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ControllerId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ControllerId);
		}
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(UserId);
		}
		if (Name.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Name);
		}
		if (HeadIcon != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(HeadIcon);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Level);
		}
		if (IsRobot)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsRobot);
		}
		if (EquipTitleId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(EquipTitleId);
		}
		if (BattleShowIcon != 0L)
		{
			_1.WriteRawTag(64);
			_1.WriteInt64(BattleShowIcon);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ControllerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ControllerId);
		}
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (HeadIcon != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HeadIcon);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (IsRobot)
		{
			num += 2;
		}
		if (EquipTitleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EquipTitleId);
		}
		if (BattleShowIcon != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BattleShowIcon);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGameSessionControllerBasicInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ControllerId != 0)
			{
				ControllerId = _1.ControllerId;
			}
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
			}
			if (_1.HeadIcon != 0L)
			{
				HeadIcon = _1.HeadIcon;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.IsRobot)
			{
				IsRobot = _1.IsRobot;
			}
			if (_1.EquipTitleId != 0)
			{
				EquipTitleId = _1.EquipTitleId;
			}
			if (_1.BattleShowIcon != 0L)
			{
				BattleShowIcon = _1.BattleShowIcon;
			}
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
			case 8u:
				ControllerId = _1.ReadInt32();
				break;
			case 18u:
				UserId = _1.ReadString();
				break;
			case 26u:
				Name = _1.ReadString();
				break;
			case 32u:
				HeadIcon = _1.ReadInt64();
				break;
			case 40u:
				Level = _1.ReadInt32();
				break;
			case 48u:
				IsRobot = _1.ReadBool();
				break;
			case 56u:
				EquipTitleId = _1.ReadInt32();
				break;
			case 64u:
				BattleShowIcon = _1.ReadInt64();
				break;
			}
		}
	}
}
