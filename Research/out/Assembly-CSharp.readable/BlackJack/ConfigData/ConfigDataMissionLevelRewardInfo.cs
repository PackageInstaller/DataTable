using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMissionLevelRewardInfo : IMessage<ConfigDataMissionLevelRewardInfo>, IMessage, IEquatable<ConfigDataMissionLevelRewardInfo>, IDeepCloneable<ConfigDataMissionLevelRewardInfo>
{
	private static readonly MessageParser<ConfigDataMissionLevelRewardInfo> _parser = new MessageParser<ConfigDataMissionLevelRewardInfo>(() => new ConfigDataMissionLevelRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_Level_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> Level_ = CommonFields.DefaultInts;

	public const int DropRewardFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_DropReward_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> DropReward_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMissionLevelRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMissionLevelRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> Level => Level_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DropReward => DropReward_;

	[DebuggerNonUserCode]
	public ConfigDataMissionLevelRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMissionLevelRewardInfo(ConfigDataMissionLevelRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Level_ = p1.Level_.Clone();
		DropReward_ = p1.DropReward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMissionLevelRewardInfo Clone()
	{
		return new ConfigDataMissionLevelRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMissionLevelRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMissionLevelRewardInfo p1)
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
		if (!Level_.Equals(p1.Level_))
		{
			return false;
		}
		if (!DropReward_.Equals(p1.DropReward_))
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
		num ^= Level_.GetHashCode();
		num ^= DropReward_.GetHashCode();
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
		Level_.WriteTo(p1, _repeated_Level_codec);
		DropReward_.WriteTo(p1, _repeated_DropReward_codec);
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
		num += Level_.CalculateSize(_repeated_Level_codec);
		num += DropReward_.CalculateSize(_repeated_DropReward_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMissionLevelRewardInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Level_ == CommonFields.DefaultInts)
		{
			Level_ = CommonFields.TempInts;
			Level_.Add(p1.Level_);
			if (Level_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Level_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Level_.Add(p1.Level_);
		}
		if (DropReward_ == CommonFields.DefaultInts)
		{
			DropReward_ = CommonFields.TempInts;
			DropReward_.Add(p1.DropReward_);
			if (DropReward_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DropReward_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DropReward_.Add(p1.DropReward_);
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
			case 26u:
				if (Level_ == CommonFields.DefaultInts)
				{
					Level_ = CommonFields.TempInts;
					Level_.AddEntriesFrom(p1, _repeated_Level_codec);
					if (Level_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Level_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Level_.AddEntriesFrom(p1, _repeated_Level_codec);
				}
				break;
			case 32u:
			case 34u:
				if (DropReward_ == CommonFields.DefaultInts)
				{
					DropReward_ = CommonFields.TempInts;
					DropReward_.AddEntriesFrom(p1, _repeated_DropReward_codec);
					if (DropReward_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DropReward_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DropReward_.AddEntriesFrom(p1, _repeated_DropReward_codec);
				}
				break;
			}
		}
	}
}
