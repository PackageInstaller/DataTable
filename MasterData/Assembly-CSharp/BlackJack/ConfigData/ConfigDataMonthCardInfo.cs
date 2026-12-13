using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMonthCardInfo : IMessage<ConfigDataMonthCardInfo>, IMessage, IEquatable<ConfigDataMonthCardInfo>, IDeepCloneable<ConfigDataMonthCardInfo>
{
	private static readonly MessageParser<ConfigDataMonthCardInfo> _parser = new MessageParser<ConfigDataMonthCardInfo>(() => new ConfigDataMonthCardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int NeedItemsFieldNumber = 4;

	private static readonly FieldCodec<ItemInfo> _repeated_NeedItems_codec = FieldCodec.ForMessage(34u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> NeedItems_ = CommonFields.DefaultItemInfos;

	public const int DailyMissionIdFieldNumber = 5;

	private int DailyMissionId_;

	public const int EffectInfoListFieldNumber = 6;

	private static readonly FieldCodec<MonthCardEffectInfo> _repeated_EffectInfoList_codec = FieldCodec.ForMessage(50u, MonthCardEffectInfo.Parser);

	private RepeatedField<MonthCardEffectInfo> EffectInfoList_ = CommonFields.DefaultMonthCardEffectInfos;

	public const int SpineFieldNumber = 7;

	private string Spine_ = "";

	public const int DescStrKeyFieldNumber = 8;

	private string DescStrKey_ = "";

	public const int SimpleDescStrKeyFieldNumber = 9;

	private string SimpleDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMonthCardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMonthCardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> NeedItems => NeedItems_;

	[DebuggerNonUserCode]
	public int DailyMissionId
	{
		get
		{
			return DailyMissionId_;
		}
		set
		{
			DailyMissionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<MonthCardEffectInfo> EffectInfoList => EffectInfoList_;

	[DebuggerNonUserCode]
	public string Spine
	{
		get
		{
			return Spine_;
		}
		set
		{
			Spine_ = ProtoPreconditions.CheckNotNull(value, "value");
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

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public string SimpleDescStrKey
	{
		get
		{
			return SimpleDescStrKey_;
		}
		set
		{
			SimpleDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SimpleDesc => ConfigDataUtils._0024kGb(SimpleDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMonthCardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMonthCardInfo(ConfigDataMonthCardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		NeedItems_ = _1.NeedItems_.Clone();
		DailyMissionId_ = _1.DailyMissionId_;
		EffectInfoList_ = _1.EffectInfoList_.Clone();
		Spine_ = _1.Spine_;
		DescStrKey_ = _1.DescStrKey_;
		SimpleDescStrKey_ = _1.SimpleDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMonthCardInfo Clone()
	{
		return new ConfigDataMonthCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMonthCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMonthCardInfo _1)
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
		if (Name != _1.Name)
		{
			return false;
		}
		if (!NeedItems_.Equals(_1.NeedItems_))
		{
			return false;
		}
		if (DailyMissionId != _1.DailyMissionId)
		{
			return false;
		}
		if (!EffectInfoList_.Equals(_1.EffectInfoList_))
		{
			return false;
		}
		if (Spine != _1.Spine)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		if (SimpleDescStrKey != _1.SimpleDescStrKey)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		num ^= NeedItems_.GetHashCode();
		if (DailyMissionId != 0)
		{
			num ^= DailyMissionId.GetHashCode();
		}
		num ^= EffectInfoList_.GetHashCode();
		if (Spine.Length != 0)
		{
			num ^= Spine.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (SimpleDescStrKey.Length != 0)
		{
			num ^= SimpleDescStrKey.GetHashCode();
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
		if (Name.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Name);
		}
		NeedItems_.WriteTo(_1, _repeated_NeedItems_codec);
		if (DailyMissionId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DailyMissionId);
		}
		EffectInfoList_.WriteTo(_1, _repeated_EffectInfoList_codec);
		if (Spine.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(Spine);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(DescStrKey);
		}
		if (SimpleDescStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(SimpleDescStrKey);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		num += NeedItems_.CalculateSize(_repeated_NeedItems_codec);
		if (DailyMissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyMissionId);
		}
		num += EffectInfoList_.CalculateSize(_repeated_EffectInfoList_codec);
		if (Spine.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Spine);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (SimpleDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SimpleDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMonthCardInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Name.Length != 0)
		{
			Name = _1.Name;
		}
		if (NeedItems_ == CommonFields.DefaultItemInfos)
		{
			NeedItems_ = CommonFields.TempItemInfos;
			NeedItems_.Add(_1.NeedItems_);
			if (NeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				NeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			NeedItems_.Add(_1.NeedItems_);
		}
		if (_1.DailyMissionId != 0)
		{
			DailyMissionId = _1.DailyMissionId;
		}
		if (EffectInfoList_ == CommonFields.DefaultMonthCardEffectInfos)
		{
			EffectInfoList_ = CommonFields.TempMonthCardEffectInfos;
			EffectInfoList_.Add(_1.EffectInfoList_);
			if (EffectInfoList_.Count != 0)
			{
				CommonFields.TempMonthCardEffectInfos = new RepeatedField<MonthCardEffectInfo>();
			}
			else
			{
				EffectInfoList_ = CommonFields.DefaultMonthCardEffectInfos;
			}
		}
		else
		{
			EffectInfoList_.Add(_1.EffectInfoList_);
		}
		if (_1.Spine.Length != 0)
		{
			Spine = _1.Spine;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
		}
		if (_1.SimpleDescStrKey.Length != 0)
		{
			SimpleDescStrKey = _1.SimpleDescStrKey;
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
				Name = string.Intern(_1.ReadString());
				break;
			case 34u:
				if (NeedItems_ == CommonFields.DefaultItemInfos)
				{
					NeedItems_ = CommonFields.TempItemInfos;
					NeedItems_.AddEntriesFrom(_1, _repeated_NeedItems_codec);
					if (NeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						NeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					NeedItems_.AddEntriesFrom(_1, _repeated_NeedItems_codec);
				}
				break;
			case 40u:
				DailyMissionId = _1.ReadInt32();
				break;
			case 50u:
				if (EffectInfoList_ == CommonFields.DefaultMonthCardEffectInfos)
				{
					EffectInfoList_ = CommonFields.TempMonthCardEffectInfos;
					EffectInfoList_.AddEntriesFrom(_1, _repeated_EffectInfoList_codec);
					if (EffectInfoList_.Count != 0)
					{
						CommonFields.TempMonthCardEffectInfos = new RepeatedField<MonthCardEffectInfo>();
					}
					else
					{
						EffectInfoList_ = CommonFields.DefaultMonthCardEffectInfos;
					}
				}
				else
				{
					EffectInfoList_.AddEntriesFrom(_1, _repeated_EffectInfoList_codec);
				}
				break;
			case 58u:
				Spine = string.Intern(_1.ReadString());
				break;
			case 66u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 74u:
				SimpleDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
