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

	public string MissionDesc => ConfigDataUtils._0024Shb(MissionDescStrKey);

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

	public string MissionTitle => ConfigDataUtils._0024Shb(MissionTitleStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBotGameBattleMissionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameBattleMissionInfo(ConfigDataBotGameBattleMissionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Icon_ = p1.Icon_;
		AchCond1_ = p1.AchCond1_.Clone();
		ArchCond2_ = p1.ArchCond2_;
		RewardDropId_ = p1.RewardDropId_;
		MissionDescStrKey_ = p1.MissionDescStrKey_;
		MissionTitleStrKey_ = p1.MissionTitleStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameBattleMissionInfo Clone()
	{
		return new ConfigDataBotGameBattleMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBotGameBattleMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBotGameBattleMissionInfo p1)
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
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (!AchCond1_.Equals(p1.AchCond1_))
		{
			return false;
		}
		if (ArchCond2 != p1.ArchCond2)
		{
			return false;
		}
		if (RewardDropId != p1.RewardDropId)
		{
			return false;
		}
		if (MissionDescStrKey != p1.MissionDescStrKey)
		{
			return false;
		}
		if (MissionTitleStrKey != p1.MissionTitleStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Icon);
		}
		AchCond1_.WriteTo(p1, _repeated_AchCond1_codec);
		if (ArchCond2 != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ArchCond2);
		}
		if (RewardDropId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(RewardDropId);
		}
		if (MissionDescStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(MissionDescStrKey);
		}
		if (MissionTitleStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(MissionTitleStrKey);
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
	public void MergeFrom(ConfigDataBotGameBattleMissionInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (AchCond1_ == CommonFields.DefaultInts)
		{
			AchCond1_ = CommonFields.TempInts;
			AchCond1_.Add(p1.AchCond1_);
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
			AchCond1_.Add(p1.AchCond1_);
		}
		if (p1.ArchCond2 != 0)
		{
			ArchCond2 = p1.ArchCond2;
		}
		if (p1.RewardDropId != 0)
		{
			RewardDropId = p1.RewardDropId;
		}
		if (p1.MissionDescStrKey.Length != 0)
		{
			MissionDescStrKey = p1.MissionDescStrKey;
		}
		if (p1.MissionTitleStrKey.Length != 0)
		{
			MissionTitleStrKey = p1.MissionTitleStrKey;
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
			case 26u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 32u:
			case 34u:
				if (AchCond1_ == CommonFields.DefaultInts)
				{
					AchCond1_ = CommonFields.TempInts;
					AchCond1_.AddEntriesFrom(p1, _repeated_AchCond1_codec);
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
					AchCond1_.AddEntriesFrom(p1, _repeated_AchCond1_codec);
				}
				break;
			case 40u:
				ArchCond2 = p1.ReadInt32();
				break;
			case 48u:
				RewardDropId = p1.ReadInt32();
				break;
			case 58u:
				MissionDescStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				MissionTitleStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
