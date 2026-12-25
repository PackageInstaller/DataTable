using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBuddhaLevelGroupInfo : IMessage<ConfigDataBuddhaLevelGroupInfo>, IMessage, IEquatable<ConfigDataBuddhaLevelGroupInfo>, IDeepCloneable<ConfigDataBuddhaLevelGroupInfo>
{
	public Dictionary<int, ConfigDataBuddhaAffixLevelInfo> LevelId2Infos = new Dictionary<int, ConfigDataBuddhaAffixLevelInfo>();

	private static readonly MessageParser<ConfigDataBuddhaLevelGroupInfo> _parser = new MessageParser<ConfigDataBuddhaLevelGroupInfo>(() => new ConfigDataBuddhaLevelGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BuddhaIdFieldNumber = 3;

	private int BuddhaId_;

	public const int TypeFieldNumber = 4;

	private BuddhaLevelType Type_;

	public const int TypeParamFieldNumber = 5;

	private int TypeParam_;

	public const int DelayDaysFromStartFieldNumber = 6;

	private int DelayDaysFromStart_;

	public const int DurationFieldNumber = 7;

	private int Duration_;

	public const int CharActorListFieldNumber = 8;

	private static readonly FieldCodec<CharActorList> _repeated_CharActorList_codec = FieldCodec.ForMessage(66u, BlackJack.ConfigData.CharActorList.Parser);

	private RepeatedField<CharActorList> CharActorList_ = CommonFields.DefaultCharActorLists;

	public const int MiniMapFieldNumber = 9;

	private string MiniMap_ = "";

	public const int NameStrKeyFieldNumber = 10;

	private string NameStrKey_ = "";

	public const int StrategyStrKeyFieldNumber = 11;

	private string StrategyStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBuddhaLevelGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBuddhaLevelGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BuddhaId
	{
		get
		{
			return BuddhaId_;
		}
		set
		{
			BuddhaId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BuddhaLevelType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TypeParam
	{
		get
		{
			return TypeParam_;
		}
		set
		{
			TypeParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DelayDaysFromStart
	{
		get
		{
			return DelayDaysFromStart_;
		}
		set
		{
			DelayDaysFromStart_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Duration
	{
		get
		{
			return Duration_;
		}
		set
		{
			Duration_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CharActorList> CharActorList => CharActorList_;

	[DebuggerNonUserCode]
	public string MiniMap
	{
		get
		{
			return MiniMap_;
		}
		set
		{
			MiniMap_ = ProtoPreconditions.CheckNotNull(value, "value");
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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public string StrategyStrKey
	{
		get
		{
			return StrategyStrKey_;
		}
		set
		{
			StrategyStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Strategy => ConfigDataUtils._0024Shb(StrategyStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBuddhaLevelGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaLevelGroupInfo(ConfigDataBuddhaLevelGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BuddhaId_ = p1.BuddhaId_;
		Type_ = p1.Type_;
		TypeParam_ = p1.TypeParam_;
		DelayDaysFromStart_ = p1.DelayDaysFromStart_;
		Duration_ = p1.Duration_;
		CharActorList_ = p1.CharActorList_.Clone();
		MiniMap_ = p1.MiniMap_;
		NameStrKey_ = p1.NameStrKey_;
		StrategyStrKey_ = p1.StrategyStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaLevelGroupInfo Clone()
	{
		return new ConfigDataBuddhaLevelGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBuddhaLevelGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBuddhaLevelGroupInfo p1)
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
		if (BuddhaId != p1.BuddhaId)
		{
			return false;
		}
		if (Type != p1.Type)
		{
			return false;
		}
		if (TypeParam != p1.TypeParam)
		{
			return false;
		}
		if (DelayDaysFromStart != p1.DelayDaysFromStart)
		{
			return false;
		}
		if (Duration != p1.Duration)
		{
			return false;
		}
		if (!CharActorList_.Equals(p1.CharActorList_))
		{
			return false;
		}
		if (MiniMap != p1.MiniMap)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (StrategyStrKey != p1.StrategyStrKey)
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
		if (BuddhaId != 0)
		{
			num ^= BuddhaId.GetHashCode();
		}
		if (Type != BuddhaLevelType.BuddhaLevelType_Unknow)
		{
			num ^= Type.GetHashCode();
		}
		if (TypeParam != 0)
		{
			num ^= TypeParam.GetHashCode();
		}
		if (DelayDaysFromStart != 0)
		{
			num ^= DelayDaysFromStart.GetHashCode();
		}
		if (Duration != 0)
		{
			num ^= Duration.GetHashCode();
		}
		num ^= CharActorList_.GetHashCode();
		if (MiniMap.Length != 0)
		{
			num ^= MiniMap.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (StrategyStrKey.Length != 0)
		{
			num ^= StrategyStrKey.GetHashCode();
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
		if (BuddhaId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BuddhaId);
		}
		if (Type != BuddhaLevelType.BuddhaLevelType_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)Type);
		}
		if (TypeParam != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(TypeParam);
		}
		if (DelayDaysFromStart != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DelayDaysFromStart);
		}
		if (Duration != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Duration);
		}
		CharActorList_.WriteTo(p1, _repeated_CharActorList_codec);
		if (MiniMap.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(MiniMap);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(NameStrKey);
		}
		if (StrategyStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(StrategyStrKey);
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
		if (BuddhaId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuddhaId);
		}
		if (Type != BuddhaLevelType.BuddhaLevelType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (TypeParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TypeParam);
		}
		if (DelayDaysFromStart != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DelayDaysFromStart);
		}
		if (Duration != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Duration);
		}
		num += CharActorList_.CalculateSize(_repeated_CharActorList_codec);
		if (MiniMap.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MiniMap);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (StrategyStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StrategyStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBuddhaLevelGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.BuddhaId != 0)
		{
			BuddhaId = p1.BuddhaId;
		}
		if (p1.Type != BuddhaLevelType.BuddhaLevelType_Unknow)
		{
			Type = p1.Type;
		}
		if (p1.TypeParam != 0)
		{
			TypeParam = p1.TypeParam;
		}
		if (p1.DelayDaysFromStart != 0)
		{
			DelayDaysFromStart = p1.DelayDaysFromStart;
		}
		if (p1.Duration != 0)
		{
			Duration = p1.Duration;
		}
		if (CharActorList_ == CommonFields.DefaultCharActorLists)
		{
			CharActorList_ = CommonFields.TempCharActorLists;
			CharActorList_.Add(p1.CharActorList_);
			if (CharActorList_.Count != 0)
			{
				CommonFields.TempCharActorLists = new RepeatedField<CharActorList>();
			}
			else
			{
				CharActorList_ = CommonFields.DefaultCharActorLists;
			}
		}
		else
		{
			CharActorList_.Add(p1.CharActorList_);
		}
		if (p1.MiniMap.Length != 0)
		{
			MiniMap = p1.MiniMap;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.StrategyStrKey.Length != 0)
		{
			StrategyStrKey = p1.StrategyStrKey;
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
				BuddhaId = p1.ReadInt32();
				break;
			case 32u:
				Type_ = (BuddhaLevelType)p1.ReadEnum();
				break;
			case 40u:
				TypeParam = p1.ReadInt32();
				break;
			case 48u:
				DelayDaysFromStart = p1.ReadInt32();
				break;
			case 56u:
				Duration = p1.ReadInt32();
				break;
			case 66u:
				if (CharActorList_ == CommonFields.DefaultCharActorLists)
				{
					CharActorList_ = CommonFields.TempCharActorLists;
					CharActorList_.AddEntriesFrom(p1, _repeated_CharActorList_codec);
					if (CharActorList_.Count != 0)
					{
						CommonFields.TempCharActorLists = new RepeatedField<CharActorList>();
					}
					else
					{
						CharActorList_ = CommonFields.DefaultCharActorLists;
					}
				}
				else
				{
					CharActorList_.AddEntriesFrom(p1, _repeated_CharActorList_codec);
				}
				break;
			case 74u:
				MiniMap = string.Intern(p1.ReadString());
				break;
			case 82u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 90u:
				StrategyStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
