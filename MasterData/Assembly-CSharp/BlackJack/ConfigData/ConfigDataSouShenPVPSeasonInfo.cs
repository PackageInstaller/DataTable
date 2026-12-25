using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenPVPSeasonInfo : IMessage<ConfigDataSouShenPVPSeasonInfo>, IMessage, IEquatable<ConfigDataSouShenPVPSeasonInfo>, IDeepCloneable<ConfigDataSouShenPVPSeasonInfo>
{
	private static readonly MessageParser<ConfigDataSouShenPVPSeasonInfo> _parser = new MessageParser<ConfigDataSouShenPVPSeasonInfo>(() => new ConfigDataSouShenPVPSeasonInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SeasonStartTimeFieldNumber = 3;

	private string SeasonStartTime_ = "";

	public const int SeasonEndTimeFieldNumber = 4;

	private string SeasonEndTime_ = "";

	public const int CardGroupTypeFieldNumber = 5;

	private SouShenPVPCardGroupType CardGroupType_;

	public const int AlterEffectIdFieldNumber = 6;

	private int AlterEffectId_;

	public const int PreCardGroupIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_PreCardGroupIds_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> PreCardGroupIds_ = CommonFields.DefaultInts;

	public const int DescStrKeyFieldNumber = 8;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenPVPSeasonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenPVPSeasonInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string SeasonStartTime
	{
		get
		{
			return SeasonStartTime_;
		}
		set
		{
			SeasonStartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SeasonEndTime
	{
		get
		{
			return SeasonEndTime_;
		}
		set
		{
			SeasonEndTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public SouShenPVPCardGroupType CardGroupType
	{
		get
		{
			return CardGroupType_;
		}
		set
		{
			CardGroupType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AlterEffectId
	{
		get
		{
			return AlterEffectId_;
		}
		set
		{
			AlterEffectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> PreCardGroupIds => PreCardGroupIds_;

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
	public ConfigDataSouShenPVPSeasonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenPVPSeasonInfo(ConfigDataSouShenPVPSeasonInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SeasonStartTime_ = p1.SeasonStartTime_;
		SeasonEndTime_ = p1.SeasonEndTime_;
		CardGroupType_ = p1.CardGroupType_;
		AlterEffectId_ = p1.AlterEffectId_;
		PreCardGroupIds_ = p1.PreCardGroupIds_.Clone();
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenPVPSeasonInfo Clone()
	{
		return new ConfigDataSouShenPVPSeasonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenPVPSeasonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenPVPSeasonInfo p1)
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
		if (SeasonStartTime != p1.SeasonStartTime)
		{
			return false;
		}
		if (SeasonEndTime != p1.SeasonEndTime)
		{
			return false;
		}
		if (CardGroupType != p1.CardGroupType)
		{
			return false;
		}
		if (AlterEffectId != p1.AlterEffectId)
		{
			return false;
		}
		if (!PreCardGroupIds_.Equals(p1.PreCardGroupIds_))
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
		if (SeasonStartTime.Length != 0)
		{
			num ^= SeasonStartTime.GetHashCode();
		}
		if (SeasonEndTime.Length != 0)
		{
			num ^= SeasonEndTime.GetHashCode();
		}
		if (CardGroupType != SouShenPVPCardGroupType.SouShenPVPCardGroupType_Unknow)
		{
			num ^= CardGroupType.GetHashCode();
		}
		if (AlterEffectId != 0)
		{
			num ^= AlterEffectId.GetHashCode();
		}
		num ^= PreCardGroupIds_.GetHashCode();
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
		if (SeasonStartTime.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(SeasonStartTime);
		}
		if (SeasonEndTime.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(SeasonEndTime);
		}
		if (CardGroupType != SouShenPVPCardGroupType.SouShenPVPCardGroupType_Unknow)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)CardGroupType);
		}
		if (AlterEffectId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(AlterEffectId);
		}
		PreCardGroupIds_.WriteTo(p1, _repeated_PreCardGroupIds_codec);
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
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
		if (SeasonStartTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SeasonStartTime);
		}
		if (SeasonEndTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SeasonEndTime);
		}
		if (CardGroupType != SouShenPVPCardGroupType.SouShenPVPCardGroupType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CardGroupType);
		}
		if (AlterEffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AlterEffectId);
		}
		num += PreCardGroupIds_.CalculateSize(_repeated_PreCardGroupIds_codec);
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
	public void MergeFrom(ConfigDataSouShenPVPSeasonInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.SeasonStartTime.Length != 0)
		{
			SeasonStartTime = p1.SeasonStartTime;
		}
		if (p1.SeasonEndTime.Length != 0)
		{
			SeasonEndTime = p1.SeasonEndTime;
		}
		if (p1.CardGroupType != SouShenPVPCardGroupType.SouShenPVPCardGroupType_Unknow)
		{
			CardGroupType = p1.CardGroupType;
		}
		if (p1.AlterEffectId != 0)
		{
			AlterEffectId = p1.AlterEffectId;
		}
		if (PreCardGroupIds_ == CommonFields.DefaultInts)
		{
			PreCardGroupIds_ = CommonFields.TempInts;
			PreCardGroupIds_.Add(p1.PreCardGroupIds_);
			if (PreCardGroupIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PreCardGroupIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PreCardGroupIds_.Add(p1.PreCardGroupIds_);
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
				SeasonStartTime = string.Intern(p1.ReadString());
				break;
			case 34u:
				SeasonEndTime = string.Intern(p1.ReadString());
				break;
			case 40u:
				CardGroupType_ = (SouShenPVPCardGroupType)p1.ReadEnum();
				break;
			case 48u:
				AlterEffectId = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (PreCardGroupIds_ == CommonFields.DefaultInts)
				{
					PreCardGroupIds_ = CommonFields.TempInts;
					PreCardGroupIds_.AddEntriesFrom(p1, _repeated_PreCardGroupIds_codec);
					if (PreCardGroupIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PreCardGroupIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PreCardGroupIds_.AddEntriesFrom(p1, _repeated_PreCardGroupIds_codec);
				}
				break;
			case 66u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
