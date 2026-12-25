using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGDTribulationResidentRewardInfo : IMessage<ConfigDataGDTribulationResidentRewardInfo>, IMessage, IEquatable<ConfigDataGDTribulationResidentRewardInfo>, IDeepCloneable<ConfigDataGDTribulationResidentRewardInfo>
{
	private static readonly MessageParser<ConfigDataGDTribulationResidentRewardInfo> _parser = new MessageParser<ConfigDataGDTribulationResidentRewardInfo>(() => new ConfigDataGDTribulationResidentRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EntryIdFieldNumber = 3;

	private int EntryId_;

	public const int RewardItemIdFieldNumber = 4;

	private int RewardItemId_;

	public const int BindLevelListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_BindLevelList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> BindLevelList_ = CommonFields.DefaultInts;

	public const int LevelFieldNumber = 6;

	private int Level_;

	public const int DescStrKeyFieldNumber = 7;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGDTribulationResidentRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGDTribulationResidentRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardItemId
	{
		get
		{
			return RewardItemId_;
		}
		set
		{
			RewardItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BindLevelList => BindLevelList_;

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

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
	public ConfigDataGDTribulationResidentRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationResidentRewardInfo(ConfigDataGDTribulationResidentRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EntryId_ = p1.EntryId_;
		RewardItemId_ = p1.RewardItemId_;
		BindLevelList_ = p1.BindLevelList_.Clone();
		Level_ = p1.Level_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationResidentRewardInfo Clone()
	{
		return new ConfigDataGDTribulationResidentRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGDTribulationResidentRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationResidentRewardInfo p1)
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
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (RewardItemId != p1.RewardItemId)
		{
			return false;
		}
		if (!BindLevelList_.Equals(p1.BindLevelList_))
		{
			return false;
		}
		if (Level != p1.Level)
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
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (RewardItemId != 0)
		{
			num ^= RewardItemId.GetHashCode();
		}
		num ^= BindLevelList_.GetHashCode();
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EntryId);
		}
		if (RewardItemId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RewardItemId);
		}
		BindLevelList_.WriteTo(p1, _repeated_BindLevelList_codec);
		if (Level != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Level);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (RewardItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardItemId);
		}
		num += BindLevelList_.CalculateSize(_repeated_BindLevelList_codec);
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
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
	public void MergeFrom(ConfigDataGDTribulationResidentRewardInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.EntryId != 0)
		{
			EntryId = p1.EntryId;
		}
		if (p1.RewardItemId != 0)
		{
			RewardItemId = p1.RewardItemId;
		}
		if (BindLevelList_ == CommonFields.DefaultInts)
		{
			BindLevelList_ = CommonFields.TempInts;
			BindLevelList_.Add(p1.BindLevelList_);
			if (BindLevelList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BindLevelList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BindLevelList_.Add(p1.BindLevelList_);
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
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
			case 24u:
				EntryId = p1.ReadInt32();
				break;
			case 32u:
				RewardItemId = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (BindLevelList_ == CommonFields.DefaultInts)
				{
					BindLevelList_ = CommonFields.TempInts;
					BindLevelList_.AddEntriesFrom(p1, _repeated_BindLevelList_codec);
					if (BindLevelList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BindLevelList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BindLevelList_.AddEntriesFrom(p1, _repeated_BindLevelList_codec);
				}
				break;
			case 48u:
				Level = p1.ReadInt32();
				break;
			case 58u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
