using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildMissionInfo : IMessage<ConfigDataGuildMissionInfo>, IMessage, IEquatable<ConfigDataGuildMissionInfo>, IDeepCloneable<ConfigDataGuildMissionInfo>
{
	private static readonly MessageParser<ConfigDataGuildMissionInfo> _parser = new MessageParser<ConfigDataGuildMissionInfo>(() => new ConfigDataGuildMissionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CompleteCondListFieldNumber = 3;

	private static readonly FieldCodec<GuildMissionCompleteCondInfo> _repeated_CompleteCondList_codec = FieldCodec.ForMessage(26u, GuildMissionCompleteCondInfo.Parser);

	private RepeatedField<GuildMissionCompleteCondInfo> CompleteCondList_ = CommonFields.DefaultGuildMissionCompleteCondInfos;

	public const int DropRewardFieldNumber = 4;

	private int DropReward_;

	public const int TitleStrKeyFieldNumber = 5;

	private string TitleStrKey_ = "";

	public const int DescStrKeyFieldNumber = 6;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildMissionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildMissionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<GuildMissionCompleteCondInfo> CompleteCondList => CompleteCondList_;

	[DebuggerNonUserCode]
	public int DropReward
	{
		get
		{
			return DropReward_;
		}
		set
		{
			DropReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string TitleStrKey
	{
		get
		{
			return TitleStrKey_;
		}
		set
		{
			TitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024Shb(TitleStrKey);

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGuildMissionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildMissionInfo(ConfigDataGuildMissionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CompleteCondList_ = p1.CompleteCondList_.Clone();
		DropReward_ = p1.DropReward_;
		TitleStrKey_ = p1.TitleStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildMissionInfo Clone()
	{
		return new ConfigDataGuildMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGuildMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildMissionInfo p1)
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
		if (!CompleteCondList_.Equals(p1.CompleteCondList_))
		{
			return false;
		}
		if (DropReward != p1.DropReward)
		{
			return false;
		}
		if (TitleStrKey != p1.TitleStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		num ^= CompleteCondList_.GetHashCode();
		if (DropReward != 0)
		{
			num ^= DropReward.GetHashCode();
		}
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		CompleteCondList_.WriteTo(p1, _repeated_CompleteCondList_codec);
		if (DropReward != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DropReward);
		}
		if (TitleStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(TitleStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(DescStrKey);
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
		num += CompleteCondList_.CalculateSize(_repeated_CompleteCondList_codec);
		if (DropReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropReward);
		}
		if (TitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildMissionInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (CompleteCondList_ == CommonFields.DefaultGuildMissionCompleteCondInfos)
		{
			CompleteCondList_ = CommonFields.TempGuildMissionCompleteCondInfos;
			CompleteCondList_.Add(p1.CompleteCondList_);
			if (CompleteCondList_.Count != 0)
			{
				CommonFields.TempGuildMissionCompleteCondInfos = new RepeatedField<GuildMissionCompleteCondInfo>();
			}
			else
			{
				CompleteCondList_ = CommonFields.DefaultGuildMissionCompleteCondInfos;
			}
		}
		else
		{
			CompleteCondList_.Add(p1.CompleteCondList_);
		}
		if (p1.DropReward != 0)
		{
			DropReward = p1.DropReward;
		}
		if (p1.TitleStrKey.Length != 0)
		{
			TitleStrKey = p1.TitleStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
				if (CompleteCondList_ == CommonFields.DefaultGuildMissionCompleteCondInfos)
				{
					CompleteCondList_ = CommonFields.TempGuildMissionCompleteCondInfos;
					CompleteCondList_.AddEntriesFrom(p1, _repeated_CompleteCondList_codec);
					if (CompleteCondList_.Count != 0)
					{
						CommonFields.TempGuildMissionCompleteCondInfos = new RepeatedField<GuildMissionCompleteCondInfo>();
					}
					else
					{
						CompleteCondList_ = CommonFields.DefaultGuildMissionCompleteCondInfos;
					}
				}
				else
				{
					CompleteCondList_.AddEntriesFrom(p1, _repeated_CompleteCondList_codec);
				}
				break;
			case 32u:
				DropReward = p1.ReadInt32();
				break;
			case 42u:
				TitleStrKey = string.Intern(p1.ReadString());
				break;
			case 50u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
