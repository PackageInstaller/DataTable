using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataArenaLevelInfo : IMessage<ConfigDataArenaLevelInfo>, IMessage, IEquatable<ConfigDataArenaLevelInfo>, IDeepCloneable<ConfigDataArenaLevelInfo>
{
	private static readonly MessageParser<ConfigDataArenaLevelInfo> _parser = new MessageParser<ConfigDataArenaLevelInfo>(() => new ConfigDataArenaLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UpgradePointsFieldNumber = 3;

	private int UpgradePoints_;

	public const int LevelMaxPointsFieldNumber = 4;

	private int LevelMaxPoints_;

	public const int DowngradePointsFieldNumber = 5;

	private int DowngradePoints_;

	public const int LevelRewardMailTemplateIdFieldNumber = 6;

	private int LevelRewardMailTemplateId_;

	public const int DecreasePointsPerWeekFieldNumber = 7;

	private int DecreasePointsPerWeek_;

	public const int IconFieldNumber = 8;

	private string Icon_ = "";

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataArenaLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataArenaLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UpgradePoints
	{
		get
		{
			return UpgradePoints_;
		}
		set
		{
			UpgradePoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelMaxPoints
	{
		get
		{
			return LevelMaxPoints_;
		}
		set
		{
			LevelMaxPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DowngradePoints
	{
		get
		{
			return DowngradePoints_;
		}
		set
		{
			DowngradePoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelRewardMailTemplateId
	{
		get
		{
			return LevelRewardMailTemplateId_;
		}
		set
		{
			LevelRewardMailTemplateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DecreasePointsPerWeek
	{
		get
		{
			return DecreasePointsPerWeek_;
		}
		set
		{
			DecreasePointsPerWeek_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataArenaLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaLevelInfo(ConfigDataArenaLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UpgradePoints_ = p1.UpgradePoints_;
		LevelMaxPoints_ = p1.LevelMaxPoints_;
		DowngradePoints_ = p1.DowngradePoints_;
		LevelRewardMailTemplateId_ = p1.LevelRewardMailTemplateId_;
		DecreasePointsPerWeek_ = p1.DecreasePointsPerWeek_;
		Icon_ = p1.Icon_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaLevelInfo Clone()
	{
		return new ConfigDataArenaLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataArenaLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataArenaLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (UpgradePoints != p1.UpgradePoints)
		{
			return false;
		}
		if (LevelMaxPoints != p1.LevelMaxPoints)
		{
			return false;
		}
		if (DowngradePoints != p1.DowngradePoints)
		{
			return false;
		}
		if (LevelRewardMailTemplateId != p1.LevelRewardMailTemplateId)
		{
			return false;
		}
		if (DecreasePointsPerWeek != p1.DecreasePointsPerWeek)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (UpgradePoints != 0)
		{
			num ^= UpgradePoints.GetHashCode();
		}
		if (LevelMaxPoints != 0)
		{
			num ^= LevelMaxPoints.GetHashCode();
		}
		if (DowngradePoints != 0)
		{
			num ^= DowngradePoints.GetHashCode();
		}
		if (LevelRewardMailTemplateId != 0)
		{
			num ^= LevelRewardMailTemplateId.GetHashCode();
		}
		if (DecreasePointsPerWeek != 0)
		{
			num ^= DecreasePointsPerWeek.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (UpgradePoints != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(UpgradePoints);
		}
		if (LevelMaxPoints != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(LevelMaxPoints);
		}
		if (DowngradePoints != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DowngradePoints);
		}
		if (LevelRewardMailTemplateId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(LevelRewardMailTemplateId);
		}
		if (DecreasePointsPerWeek != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(DecreasePointsPerWeek);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(NameStrKey);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (UpgradePoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UpgradePoints);
		}
		if (LevelMaxPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelMaxPoints);
		}
		if (DowngradePoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DowngradePoints);
		}
		if (LevelRewardMailTemplateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelRewardMailTemplateId);
		}
		if (DecreasePointsPerWeek != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DecreasePointsPerWeek);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataArenaLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.UpgradePoints != 0)
			{
				UpgradePoints = p1.UpgradePoints;
			}
			if (p1.LevelMaxPoints != 0)
			{
				LevelMaxPoints = p1.LevelMaxPoints;
			}
			if (p1.DowngradePoints != 0)
			{
				DowngradePoints = p1.DowngradePoints;
			}
			if (p1.LevelRewardMailTemplateId != 0)
			{
				LevelRewardMailTemplateId = p1.LevelRewardMailTemplateId;
			}
			if (p1.DecreasePointsPerWeek != 0)
			{
				DecreasePointsPerWeek = p1.DecreasePointsPerWeek;
			}
			if (p1.Icon.Length != 0)
			{
				Icon = p1.Icon;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				UpgradePoints = p1.ReadInt32();
				break;
			case 32u:
				LevelMaxPoints = p1.ReadInt32();
				break;
			case 40u:
				DowngradePoints = p1.ReadInt32();
				break;
			case 48u:
				LevelRewardMailTemplateId = p1.ReadInt32();
				break;
			case 56u:
				DecreasePointsPerWeek = p1.ReadInt32();
				break;
			case 66u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 74u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
