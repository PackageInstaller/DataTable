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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataArenaLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaLevelInfo(ConfigDataArenaLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UpgradePoints_ = _1.UpgradePoints_;
		LevelMaxPoints_ = _1.LevelMaxPoints_;
		DowngradePoints_ = _1.DowngradePoints_;
		LevelRewardMailTemplateId_ = _1.LevelRewardMailTemplateId_;
		DecreasePointsPerWeek_ = _1.DecreasePointsPerWeek_;
		Icon_ = _1.Icon_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaLevelInfo Clone()
	{
		return new ConfigDataArenaLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataArenaLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataArenaLevelInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (UpgradePoints != _1.UpgradePoints)
		{
			return false;
		}
		if (LevelMaxPoints != _1.LevelMaxPoints)
		{
			return false;
		}
		if (DowngradePoints != _1.DowngradePoints)
		{
			return false;
		}
		if (LevelRewardMailTemplateId != _1.LevelRewardMailTemplateId)
		{
			return false;
		}
		if (DecreasePointsPerWeek != _1.DecreasePointsPerWeek)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (UpgradePoints != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(UpgradePoints);
		}
		if (LevelMaxPoints != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(LevelMaxPoints);
		}
		if (DowngradePoints != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DowngradePoints);
		}
		if (LevelRewardMailTemplateId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(LevelRewardMailTemplateId);
		}
		if (DecreasePointsPerWeek != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(DecreasePointsPerWeek);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataArenaLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.UpgradePoints != 0)
			{
				UpgradePoints = _1.UpgradePoints;
			}
			if (_1.LevelMaxPoints != 0)
			{
				LevelMaxPoints = _1.LevelMaxPoints;
			}
			if (_1.DowngradePoints != 0)
			{
				DowngradePoints = _1.DowngradePoints;
			}
			if (_1.LevelRewardMailTemplateId != 0)
			{
				LevelRewardMailTemplateId = _1.LevelRewardMailTemplateId;
			}
			if (_1.DecreasePointsPerWeek != 0)
			{
				DecreasePointsPerWeek = _1.DecreasePointsPerWeek;
			}
			if (_1.Icon.Length != 0)
			{
				Icon = _1.Icon;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				UpgradePoints = _1.ReadInt32();
				break;
			case 32u:
				LevelMaxPoints = _1.ReadInt32();
				break;
			case 40u:
				DowngradePoints = _1.ReadInt32();
				break;
			case 48u:
				LevelRewardMailTemplateId = _1.ReadInt32();
				break;
			case 56u:
				DecreasePointsPerWeek = _1.ReadInt32();
				break;
			case 66u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 74u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
