using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPlayerSimplestInfo : IMessage<ProPlayerSimplestInfo>, IMessage, IEquatable<ProPlayerSimplestInfo>, IDeepCloneable<ProPlayerSimplestInfo>
{
	private static readonly MessageParser<ProPlayerSimplestInfo> _parser = new MessageParser<ProPlayerSimplestInfo>(() => new ProPlayerSimplestInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int PlayerNameFieldNumber = 2;

	private string PlayerName_ = "";

	public const int PlayerLevelFieldNumber = 3;

	private int PlayerLevel_;

	public const int HeadIconFieldNumber = 4;

	private long HeadIcon_;

	public const int EquipTitleIdFieldNumber = 5;

	private int EquipTitleId_;

	public const int BattleShowIconFieldNumber = 6;

	private long BattleShowIcon_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPlayerSimplestInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(85);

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
	public string PlayerName
	{
		get
		{
			return PlayerName_;
		}
		set
		{
			PlayerName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int PlayerLevel
	{
		get
		{
			return PlayerLevel_;
		}
		set
		{
			PlayerLevel_ = value;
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
	public ProPlayerSimplestInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPlayerSimplestInfo(ProPlayerSimplestInfo _1)
		: this()
	{
		UserId_ = _1.UserId_;
		PlayerName_ = _1.PlayerName_;
		PlayerLevel_ = _1.PlayerLevel_;
		HeadIcon_ = _1.HeadIcon_;
		EquipTitleId_ = _1.EquipTitleId_;
		BattleShowIcon_ = _1.BattleShowIcon_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerSimplestInfo Clone()
	{
		return new ProPlayerSimplestInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPlayerSimplestInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerSimplestInfo _1)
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
		if (PlayerName != _1.PlayerName)
		{
			return false;
		}
		if (PlayerLevel != _1.PlayerLevel)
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
		if (PlayerName.Length != 0)
		{
			num ^= PlayerName.GetHashCode();
		}
		if (PlayerLevel != 0)
		{
			num ^= PlayerLevel.GetHashCode();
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
		if (PlayerName.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(PlayerName);
		}
		if (PlayerLevel != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PlayerLevel);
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
		if (PlayerName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PlayerName);
		}
		if (PlayerLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerLevel);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPlayerSimplestInfo _1)
	{
		if (_1 != null)
		{
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.PlayerName.Length != 0)
			{
				PlayerName = _1.PlayerName;
			}
			if (_1.PlayerLevel != 0)
			{
				PlayerLevel = _1.PlayerLevel;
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
				PlayerName = _1.ReadString();
				break;
			case 24u:
				PlayerLevel = _1.ReadInt32();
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
			}
		}
	}
}
