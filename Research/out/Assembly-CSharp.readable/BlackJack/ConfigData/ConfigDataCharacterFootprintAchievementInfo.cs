using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterFootprintAchievementInfo : IMessage<ConfigDataCharacterFootprintAchievementInfo>, IMessage, IEquatable<ConfigDataCharacterFootprintAchievementInfo>, IDeepCloneable<ConfigDataCharacterFootprintAchievementInfo>
{
	private static readonly MessageParser<ConfigDataCharacterFootprintAchievementInfo> _parser = new MessageParser<ConfigDataCharacterFootprintAchievementInfo>(() => new ConfigDataCharacterFootprintAchievementInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int AchievementGroupsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_AchievementGroups_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> AchievementGroups_ = CommonFields.DefaultInts;

	public const int STARPOSFieldNumber = 5;

	private int STARPOS_;

	public const int AchieveLevelFieldNumber = 6;

	private int AchieveLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterFootprintAchievementInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterFootprintAchievementInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AchievementGroups => AchievementGroups_;

	[DebuggerNonUserCode]
	public int STARPOS
	{
		get
		{
			return STARPOS_;
		}
		set
		{
			STARPOS_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AchieveLevel
	{
		get
		{
			return AchieveLevel_;
		}
		set
		{
			AchieveLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterFootprintAchievementInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterFootprintAchievementInfo(ConfigDataCharacterFootprintAchievementInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		VersionTag_ = p1.VersionTag_;
		AchievementGroups_ = p1.AchievementGroups_.Clone();
		STARPOS_ = p1.STARPOS_;
		AchieveLevel_ = p1.AchieveLevel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterFootprintAchievementInfo Clone()
	{
		return new ConfigDataCharacterFootprintAchievementInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterFootprintAchievementInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterFootprintAchievementInfo p1)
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
		if (VersionTag != p1.VersionTag)
		{
			return false;
		}
		if (!AchievementGroups_.Equals(p1.AchievementGroups_))
		{
			return false;
		}
		if (STARPOS != p1.STARPOS)
		{
			return false;
		}
		if (AchieveLevel != p1.AchieveLevel)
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
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		num ^= AchievementGroups_.GetHashCode();
		if (STARPOS != 0)
		{
			num ^= STARPOS.GetHashCode();
		}
		if (AchieveLevel != 0)
		{
			num ^= AchieveLevel.GetHashCode();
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
		if (VersionTag != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(VersionTag);
		}
		AchievementGroups_.WriteTo(p1, _repeated_AchievementGroups_codec);
		if (STARPOS != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(STARPOS);
		}
		if (AchieveLevel != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(AchieveLevel);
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
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		num += AchievementGroups_.CalculateSize(_repeated_AchievementGroups_codec);
		if (STARPOS != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(STARPOS);
		}
		if (AchieveLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AchieveLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterFootprintAchievementInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.VersionTag != 0)
		{
			VersionTag = p1.VersionTag;
		}
		if (AchievementGroups_ == CommonFields.DefaultInts)
		{
			AchievementGroups_ = CommonFields.TempInts;
			AchievementGroups_.Add(p1.AchievementGroups_);
			if (AchievementGroups_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AchievementGroups_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AchievementGroups_.Add(p1.AchievementGroups_);
		}
		if (p1.STARPOS != 0)
		{
			STARPOS = p1.STARPOS;
		}
		if (p1.AchieveLevel != 0)
		{
			AchieveLevel = p1.AchieveLevel;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				VersionTag = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (AchievementGroups_ == CommonFields.DefaultInts)
				{
					AchievementGroups_ = CommonFields.TempInts;
					AchievementGroups_.AddEntriesFrom(p1, _repeated_AchievementGroups_codec);
					if (AchievementGroups_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AchievementGroups_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AchievementGroups_.AddEntriesFrom(p1, _repeated_AchievementGroups_codec);
				}
				break;
			case 40u:
				STARPOS = p1.ReadInt32();
				break;
			case 48u:
				AchieveLevel = p1.ReadInt32();
				break;
			}
		}
	}
}
