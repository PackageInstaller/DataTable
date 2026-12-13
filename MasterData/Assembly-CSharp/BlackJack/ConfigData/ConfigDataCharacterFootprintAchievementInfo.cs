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
	public ConfigDataCharacterFootprintAchievementInfo(ConfigDataCharacterFootprintAchievementInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		VersionTag_ = _1.VersionTag_;
		AchievementGroups_ = _1.AchievementGroups_.Clone();
		STARPOS_ = _1.STARPOS_;
		AchieveLevel_ = _1.AchieveLevel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterFootprintAchievementInfo Clone()
	{
		return new ConfigDataCharacterFootprintAchievementInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharacterFootprintAchievementInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterFootprintAchievementInfo _1)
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
		if (VersionTag != _1.VersionTag)
		{
			return false;
		}
		if (!AchievementGroups_.Equals(_1.AchievementGroups_))
		{
			return false;
		}
		if (STARPOS != _1.STARPOS)
		{
			return false;
		}
		if (AchieveLevel != _1.AchieveLevel)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (VersionTag != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(VersionTag);
		}
		AchievementGroups_.WriteTo(_1, _repeated_AchievementGroups_codec);
		if (STARPOS != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(STARPOS);
		}
		if (AchieveLevel != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(AchieveLevel);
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
	public void MergeFrom(ConfigDataCharacterFootprintAchievementInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.VersionTag != 0)
		{
			VersionTag = _1.VersionTag;
		}
		if (AchievementGroups_ == CommonFields.DefaultInts)
		{
			AchievementGroups_ = CommonFields.TempInts;
			AchievementGroups_.Add(_1.AchievementGroups_);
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
			AchievementGroups_.Add(_1.AchievementGroups_);
		}
		if (_1.STARPOS != 0)
		{
			STARPOS = _1.STARPOS;
		}
		if (_1.AchieveLevel != 0)
		{
			AchieveLevel = _1.AchieveLevel;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				VersionTag = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (AchievementGroups_ == CommonFields.DefaultInts)
				{
					AchievementGroups_ = CommonFields.TempInts;
					AchievementGroups_.AddEntriesFrom(_1, _repeated_AchievementGroups_codec);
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
					AchievementGroups_.AddEntriesFrom(_1, _repeated_AchievementGroups_codec);
				}
				break;
			case 40u:
				STARPOS = _1.ReadInt32();
				break;
			case 48u:
				AchieveLevel = _1.ReadInt32();
				break;
			}
		}
	}
}
