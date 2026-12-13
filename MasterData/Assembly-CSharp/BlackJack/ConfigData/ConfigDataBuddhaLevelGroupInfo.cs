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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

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

	public string Strategy => ConfigDataUtils._0024kGb(StrategyStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBuddhaLevelGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaLevelGroupInfo(ConfigDataBuddhaLevelGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BuddhaId_ = _1.BuddhaId_;
		Type_ = _1.Type_;
		TypeParam_ = _1.TypeParam_;
		DelayDaysFromStart_ = _1.DelayDaysFromStart_;
		Duration_ = _1.Duration_;
		CharActorList_ = _1.CharActorList_.Clone();
		MiniMap_ = _1.MiniMap_;
		NameStrKey_ = _1.NameStrKey_;
		StrategyStrKey_ = _1.StrategyStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaLevelGroupInfo Clone()
	{
		return new ConfigDataBuddhaLevelGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBuddhaLevelGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBuddhaLevelGroupInfo _1)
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
		if (BuddhaId != _1.BuddhaId)
		{
			return false;
		}
		if (Type != _1.Type)
		{
			return false;
		}
		if (TypeParam != _1.TypeParam)
		{
			return false;
		}
		if (DelayDaysFromStart != _1.DelayDaysFromStart)
		{
			return false;
		}
		if (Duration != _1.Duration)
		{
			return false;
		}
		if (!CharActorList_.Equals(_1.CharActorList_))
		{
			return false;
		}
		if (MiniMap != _1.MiniMap)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (StrategyStrKey != _1.StrategyStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (BuddhaId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BuddhaId);
		}
		if (Type != BuddhaLevelType.BuddhaLevelType_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)Type);
		}
		if (TypeParam != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(TypeParam);
		}
		if (DelayDaysFromStart != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(DelayDaysFromStart);
		}
		if (Duration != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Duration);
		}
		CharActorList_.WriteTo(_1, _repeated_CharActorList_codec);
		if (MiniMap.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(MiniMap);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(NameStrKey);
		}
		if (StrategyStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(StrategyStrKey);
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
	public void MergeFrom(ConfigDataBuddhaLevelGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.BuddhaId != 0)
		{
			BuddhaId = _1.BuddhaId;
		}
		if (_1.Type != BuddhaLevelType.BuddhaLevelType_Unknow)
		{
			Type = _1.Type;
		}
		if (_1.TypeParam != 0)
		{
			TypeParam = _1.TypeParam;
		}
		if (_1.DelayDaysFromStart != 0)
		{
			DelayDaysFromStart = _1.DelayDaysFromStart;
		}
		if (_1.Duration != 0)
		{
			Duration = _1.Duration;
		}
		if (CharActorList_ == CommonFields.DefaultCharActorLists)
		{
			CharActorList_ = CommonFields.TempCharActorLists;
			CharActorList_.Add(_1.CharActorList_);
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
			CharActorList_.Add(_1.CharActorList_);
		}
		if (_1.MiniMap.Length != 0)
		{
			MiniMap = _1.MiniMap;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.StrategyStrKey.Length != 0)
		{
			StrategyStrKey = _1.StrategyStrKey;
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
				BuddhaId = _1.ReadInt32();
				break;
			case 32u:
				Type_ = (BuddhaLevelType)_1.ReadEnum();
				break;
			case 40u:
				TypeParam = _1.ReadInt32();
				break;
			case 48u:
				DelayDaysFromStart = _1.ReadInt32();
				break;
			case 56u:
				Duration = _1.ReadInt32();
				break;
			case 66u:
				if (CharActorList_ == CommonFields.DefaultCharActorLists)
				{
					CharActorList_ = CommonFields.TempCharActorLists;
					CharActorList_.AddEntriesFrom(_1, _repeated_CharActorList_codec);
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
					CharActorList_.AddEntriesFrom(_1, _repeated_CharActorList_codec);
				}
				break;
			case 74u:
				MiniMap = string.Intern(_1.ReadString());
				break;
			case 82u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 90u:
				StrategyStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
