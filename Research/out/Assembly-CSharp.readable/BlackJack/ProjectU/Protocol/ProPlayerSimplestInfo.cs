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
	public ProPlayerSimplestInfo(ProPlayerSimplestInfo p1)
		: this()
	{
		UserId_ = p1.UserId_;
		PlayerName_ = p1.PlayerName_;
		PlayerLevel_ = p1.PlayerLevel_;
		HeadIcon_ = p1.HeadIcon_;
		EquipTitleId_ = p1.EquipTitleId_;
		BattleShowIcon_ = p1.BattleShowIcon_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerSimplestInfo Clone()
	{
		return new ProPlayerSimplestInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPlayerSimplestInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerSimplestInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (PlayerName != p1.PlayerName)
		{
			return false;
		}
		if (PlayerLevel != p1.PlayerLevel)
		{
			return false;
		}
		if (HeadIcon != p1.HeadIcon)
		{
			return false;
		}
		if (EquipTitleId != p1.EquipTitleId)
		{
			return false;
		}
		if (BattleShowIcon != p1.BattleShowIcon)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(UserId);
		}
		if (PlayerName.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(PlayerName);
		}
		if (PlayerLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PlayerLevel);
		}
		if (HeadIcon != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(HeadIcon);
		}
		if (EquipTitleId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(EquipTitleId);
		}
		if (BattleShowIcon != 0L)
		{
			p1.WriteRawTag(48);
			p1.WriteInt64(BattleShowIcon);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProPlayerSimplestInfo p1)
	{
		if (p1 != null)
		{
			if (p1.UserId.Length != 0)
			{
				UserId = p1.UserId;
			}
			if (p1.PlayerName.Length != 0)
			{
				PlayerName = p1.PlayerName;
			}
			if (p1.PlayerLevel != 0)
			{
				PlayerLevel = p1.PlayerLevel;
			}
			if (p1.HeadIcon != 0L)
			{
				HeadIcon = p1.HeadIcon;
			}
			if (p1.EquipTitleId != 0)
			{
				EquipTitleId = p1.EquipTitleId;
			}
			if (p1.BattleShowIcon != 0L)
			{
				BattleShowIcon = p1.BattleShowIcon;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 10u:
				UserId = p1.ReadString();
				break;
			case 18u:
				PlayerName = p1.ReadString();
				break;
			case 24u:
				PlayerLevel = p1.ReadInt32();
				break;
			case 32u:
				HeadIcon = p1.ReadInt64();
				break;
			case 40u:
				EquipTitleId = p1.ReadInt32();
				break;
			case 48u:
				BattleShowIcon = p1.ReadInt64();
				break;
			}
		}
	}
}
