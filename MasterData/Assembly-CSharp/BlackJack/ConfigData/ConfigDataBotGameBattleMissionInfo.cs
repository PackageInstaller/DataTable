using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBotGameBattleMissionInfo : IMessage<ConfigDataBotGameBattleMissionInfo>, IMessage, IEquatable<ConfigDataBotGameBattleMissionInfo>, IDeepCloneable<ConfigDataBotGameBattleMissionInfo>
{
	private static readonly MessageParser<ConfigDataBotGameBattleMissionInfo> _parser = new MessageParser<ConfigDataBotGameBattleMissionInfo>(() => new ConfigDataBotGameBattleMissionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IconFieldNumber = 3;

	private string Icon_ = "";

	public const int AchCond1FieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_AchCond1_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> AchCond1_ = CommonFields.DefaultInts;

	public const int ArchCond2FieldNumber = 5;

	private int ArchCond2_;

	public const int RewardDropIdFieldNumber = 6;

	private int RewardDropId_;

	public const int MissionDescStrKeyFieldNumber = 7;

	private string MissionDescStrKey_ = "";

	public const int MissionTitleStrKeyFieldNumber = 8;

	private string MissionTitleStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBotGameBattleMissionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBotGameBattleMissionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> AchCond1 => AchCond1_;

	[DebuggerNonUserCode]
	public int ArchCond2
	{
		get
		{
			return ArchCond2_;
		}
		set
		{
			ArchCond2_ = value;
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
	public ConfigDataBotGameBattleMissionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameBattleMissionInfo(ConfigDataBotGameBattleMissionInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Icon_ = _1.Icon_;
		AchCond1_ = _1.AchCond1_.Clone();
		ArchCond2_ = _1.ArchCond2_;
		RewardDropId_ = _1.RewardDropId_;
		MissionDescStrKey_ = _1.MissionDescStrKey_;
		MissionTitleStrKey_ = _1.MissionTitleStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameBattleMissionInfo Clone()
	{
		return new ConfigDataBotGameBattleMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBotGameBattleMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBotGameBattleMissionInfo _1)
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
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (!AchCond1_.Equals(_1.AchCond1_))
		{
			return false;
		}
		if (ArchCond2 != _1.ArchCond2)
		{
			return false;
		}
		if (RewardDropId != _1.RewardDropId)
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
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		num ^= AchCond1_.GetHashCode();
		if (ArchCond2 != 0)
		{
			num ^= ArchCond2.GetHashCode();
		}
		if (RewardDropId != 0)
		{
			num ^= RewardDropId.GetHashCode();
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
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Icon);
		}
		AchCond1_.WriteTo(_1, _repeated_AchCond1_codec);
		if (ArchCond2 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ArchCond2);
		}
		if (RewardDropId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(RewardDropId);
		}
		if (MissionDescStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(MissionDescStrKey);
		}
		if (MissionTitleStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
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
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		num += AchCond1_.CalculateSize(_repeated_AchCond1_codec);
		if (ArchCond2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArchCond2);
		}
		if (RewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardDropId);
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
	public void MergeFrom(ConfigDataBotGameBattleMissionInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (AchCond1_ == CommonFields.DefaultInts)
		{
			AchCond1_ = CommonFields.TempInts;
			AchCond1_.Add(_1.AchCond1_);
			if (AchCond1_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AchCond1_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AchCond1_.Add(_1.AchCond1_);
		}
		if (_1.ArchCond2 != 0)
		{
			ArchCond2 = _1.ArchCond2;
		}
		if (_1.RewardDropId != 0)
		{
			RewardDropId = _1.RewardDropId;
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
				Icon = string.Intern(_1.ReadString());
				break;
			case 32u:
			case 34u:
				if (AchCond1_ == CommonFields.DefaultInts)
				{
					AchCond1_ = CommonFields.TempInts;
					AchCond1_.AddEntriesFrom(_1, _repeated_AchCond1_codec);
					if (AchCond1_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AchCond1_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AchCond1_.AddEntriesFrom(_1, _repeated_AchCond1_codec);
				}
				break;
			case 40u:
				ArchCond2 = _1.ReadInt32();
				break;
			case 48u:
				RewardDropId = _1.ReadInt32();
				break;
			case 58u:
				MissionDescStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				MissionTitleStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
