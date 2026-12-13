using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBotGameMissionInfo : IMessage<ConfigDataBotGameMissionInfo>, IMessage, IEquatable<ConfigDataBotGameMissionInfo>, IDeepCloneable<ConfigDataBotGameMissionInfo>
{
	private static readonly MessageParser<ConfigDataBotGameMissionInfo> _parser = new MessageParser<ConfigDataBotGameMissionInfo>(() => new ConfigDataBotGameMissionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TitleCond1FieldNumber = 3;

	private static readonly FieldCodec<BotTitleCondInfo> _repeated_TitleCond1_codec = FieldCodec.ForMessage(26u, BotTitleCondInfo.Parser);

	private RepeatedField<BotTitleCondInfo> TitleCond1_ = CommonFields.DefaultBotTitleCondInfos;

	public const int TitleWeightFieldNumber = 4;

	private int TitleWeight_;

	public const int RewardCond2FieldNumber = 5;

	private int RewardCond2_;

	public const int RewardDropIdFieldNumber = 6;

	private int RewardDropId_;

	public const int IconFieldNumber = 7;

	private string Icon_ = "";

	public const int MissionIconFieldNumber = 8;

	private string MissionIcon_ = "";

	public const int MissionDescStrKeyFieldNumber = 9;

	private string MissionDescStrKey_ = "";

	public const int MissionTitleStrKeyFieldNumber = 10;

	private string MissionTitleStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBotGameMissionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBotGameMissionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<BotTitleCondInfo> TitleCond1 => TitleCond1_;

	[DebuggerNonUserCode]
	public int TitleWeight
	{
		get
		{
			return TitleWeight_;
		}
		set
		{
			TitleWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardCond2
	{
		get
		{
			return RewardCond2_;
		}
		set
		{
			RewardCond2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardDropId
	{
		get
		{
			return RewardDropId_;
		}
		set
		{
			RewardDropId_ = value;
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
	public string MissionIcon
	{
		get
		{
			return MissionIcon_;
		}
		set
		{
			MissionIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MissionDescStrKey
	{
		get
		{
			return MissionDescStrKey_;
		}
		set
		{
			MissionDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string MissionDesc => ConfigDataUtils._0024kGb(MissionDescStrKey);

	[DebuggerNonUserCode]
	public string MissionTitleStrKey
	{
		get
		{
			return MissionTitleStrKey_;
		}
		set
		{
			MissionTitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string MissionTitle => ConfigDataUtils._0024kGb(MissionTitleStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBotGameMissionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameMissionInfo(ConfigDataBotGameMissionInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		TitleCond1_ = _1.TitleCond1_.Clone();
		TitleWeight_ = _1.TitleWeight_;
		RewardCond2_ = _1.RewardCond2_;
		RewardDropId_ = _1.RewardDropId_;
		Icon_ = _1.Icon_;
		MissionIcon_ = _1.MissionIcon_;
		MissionDescStrKey_ = _1.MissionDescStrKey_;
		MissionTitleStrKey_ = _1.MissionTitleStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameMissionInfo Clone()
	{
		return new ConfigDataBotGameMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBotGameMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBotGameMissionInfo _1)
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
		if (!TitleCond1_.Equals(_1.TitleCond1_))
		{
			return false;
		}
		if (TitleWeight != _1.TitleWeight)
		{
			return false;
		}
		if (RewardCond2 != _1.RewardCond2)
		{
			return false;
		}
		if (RewardDropId != _1.RewardDropId)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (MissionIcon != _1.MissionIcon)
		{
			return false;
		}
		if (MissionDescStrKey != _1.MissionDescStrKey)
		{
			return false;
		}
		if (MissionTitleStrKey != _1.MissionTitleStrKey)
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
		num ^= TitleCond1_.GetHashCode();
		if (TitleWeight != 0)
		{
			num ^= TitleWeight.GetHashCode();
		}
		if (RewardCond2 != 0)
		{
			num ^= RewardCond2.GetHashCode();
		}
		if (RewardDropId != 0)
		{
			num ^= RewardDropId.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (MissionIcon.Length != 0)
		{
			num ^= MissionIcon.GetHashCode();
		}
		if (MissionDescStrKey.Length != 0)
		{
			num ^= MissionDescStrKey.GetHashCode();
		}
		if (MissionTitleStrKey.Length != 0)
		{
			num ^= MissionTitleStrKey.GetHashCode();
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
		TitleCond1_.WriteTo(_1, _repeated_TitleCond1_codec);
		if (TitleWeight != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TitleWeight);
		}
		if (RewardCond2 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(RewardCond2);
		}
		if (RewardDropId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(RewardDropId);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(Icon);
		}
		if (MissionIcon.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(MissionIcon);
		}
		if (MissionDescStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(MissionDescStrKey);
		}
		if (MissionTitleStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(MissionTitleStrKey);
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
		num += TitleCond1_.CalculateSize(_repeated_TitleCond1_codec);
		if (TitleWeight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TitleWeight);
		}
		if (RewardCond2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardCond2);
		}
		if (RewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardDropId);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (MissionIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MissionIcon);
		}
		if (MissionDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MissionDescStrKey);
		}
		if (MissionTitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MissionTitleStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBotGameMissionInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (TitleCond1_ == CommonFields.DefaultBotTitleCondInfos)
		{
			TitleCond1_ = CommonFields.TempBotTitleCondInfos;
			TitleCond1_.Add(_1.TitleCond1_);
			if (TitleCond1_.Count != 0)
			{
				CommonFields.TempBotTitleCondInfos = new RepeatedField<BotTitleCondInfo>();
			}
			else
			{
				TitleCond1_ = CommonFields.DefaultBotTitleCondInfos;
			}
		}
		else
		{
			TitleCond1_.Add(_1.TitleCond1_);
		}
		if (_1.TitleWeight != 0)
		{
			TitleWeight = _1.TitleWeight;
		}
		if (_1.RewardCond2 != 0)
		{
			RewardCond2 = _1.RewardCond2;
		}
		if (_1.RewardDropId != 0)
		{
			RewardDropId = _1.RewardDropId;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.MissionIcon.Length != 0)
		{
			MissionIcon = _1.MissionIcon;
		}
		if (_1.MissionDescStrKey.Length != 0)
		{
			MissionDescStrKey = _1.MissionDescStrKey;
		}
		if (_1.MissionTitleStrKey.Length != 0)
		{
			MissionTitleStrKey = _1.MissionTitleStrKey;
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
			case 26u:
				if (TitleCond1_ == CommonFields.DefaultBotTitleCondInfos)
				{
					TitleCond1_ = CommonFields.TempBotTitleCondInfos;
					TitleCond1_.AddEntriesFrom(_1, _repeated_TitleCond1_codec);
					if (TitleCond1_.Count != 0)
					{
						CommonFields.TempBotTitleCondInfos = new RepeatedField<BotTitleCondInfo>();
					}
					else
					{
						TitleCond1_ = CommonFields.DefaultBotTitleCondInfos;
					}
				}
				else
				{
					TitleCond1_.AddEntriesFrom(_1, _repeated_TitleCond1_codec);
				}
				break;
			case 32u:
				TitleWeight = _1.ReadInt32();
				break;
			case 40u:
				RewardCond2 = _1.ReadInt32();
				break;
			case 48u:
				RewardDropId = _1.ReadInt32();
				break;
			case 58u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 66u:
				MissionIcon = string.Intern(_1.ReadString());
				break;
			case 74u:
				MissionDescStrKey = string.Intern(_1.ReadString());
				break;
			case 82u:
				MissionTitleStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
