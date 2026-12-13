using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataInnerForceRefinedTemplateStageInfo : IMessage<ConfigDataInnerForceRefinedTemplateStageInfo>, IMessage, IEquatable<ConfigDataInnerForceRefinedTemplateStageInfo>, IDeepCloneable<ConfigDataInnerForceRefinedTemplateStageInfo>
{
	private static readonly MessageParser<ConfigDataInnerForceRefinedTemplateStageInfo> _parser = new MessageParser<ConfigDataInnerForceRefinedTemplateStageInfo>(() => new ConfigDataInnerForceRefinedTemplateStageInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RefinedTemplateIdFieldNumber = 3;

	private int RefinedTemplateId_;

	public const int NeedInnerForcePointFieldNumber = 4;

	private int NeedInnerForcePoint_;

	public const int TotalPropertiesProgressFieldNumber = 5;

	private int TotalPropertiesProgress_;

	public const int MaterialsFieldNumber = 6;

	private static readonly FieldCodec<ItemInfo> _repeated_Materials_codec = FieldCodec.ForMessage(50u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Materials_ = CommonFields.DefaultItemInfos;

	public const int EmptySlotListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_EmptySlotList_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> EmptySlotList_ = CommonFields.DefaultInts;

	public const int FixPropertiesPointsFieldNumber = 8;

	private static readonly FieldCodec<InnerForceSlotFixPropertiesPointInfo> _repeated_FixPropertiesPoints_codec = FieldCodec.ForMessage(66u, InnerForceSlotFixPropertiesPointInfo.Parser);

	private RepeatedField<InnerForceSlotFixPropertiesPointInfo> FixPropertiesPoints_ = CommonFields.DefaultInnerForceSlotFixPropertiesPointInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataInnerForceRefinedTemplateStageInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataInnerForceRefinedTemplateStageInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int RefinedTemplateId
	{
		get
		{
			return RefinedTemplateId_;
		}
		set
		{
			RefinedTemplateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NeedInnerForcePoint
	{
		get
		{
			return NeedInnerForcePoint_;
		}
		set
		{
			NeedInnerForcePoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalPropertiesProgress
	{
		get
		{
			return TotalPropertiesProgress_;
		}
		set
		{
			TotalPropertiesProgress_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Materials => Materials_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EmptySlotList => EmptySlotList_;

	[DebuggerNonUserCode]
	public RepeatedField<InnerForceSlotFixPropertiesPointInfo> FixPropertiesPoints => FixPropertiesPoints_;

	[DebuggerNonUserCode]
	public ConfigDataInnerForceRefinedTemplateStageInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerForceRefinedTemplateStageInfo(ConfigDataInnerForceRefinedTemplateStageInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		RefinedTemplateId_ = _1.RefinedTemplateId_;
		NeedInnerForcePoint_ = _1.NeedInnerForcePoint_;
		TotalPropertiesProgress_ = _1.TotalPropertiesProgress_;
		Materials_ = _1.Materials_.Clone();
		EmptySlotList_ = _1.EmptySlotList_.Clone();
		FixPropertiesPoints_ = _1.FixPropertiesPoints_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerForceRefinedTemplateStageInfo Clone()
	{
		return new ConfigDataInnerForceRefinedTemplateStageInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataInnerForceRefinedTemplateStageInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataInnerForceRefinedTemplateStageInfo _1)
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
		if (RefinedTemplateId != _1.RefinedTemplateId)
		{
			return false;
		}
		if (NeedInnerForcePoint != _1.NeedInnerForcePoint)
		{
			return false;
		}
		if (TotalPropertiesProgress != _1.TotalPropertiesProgress)
		{
			return false;
		}
		if (!Materials_.Equals(_1.Materials_))
		{
			return false;
		}
		if (!EmptySlotList_.Equals(_1.EmptySlotList_))
		{
			return false;
		}
		if (!FixPropertiesPoints_.Equals(_1.FixPropertiesPoints_))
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
		if (RefinedTemplateId != 0)
		{
			num ^= RefinedTemplateId.GetHashCode();
		}
		if (NeedInnerForcePoint != 0)
		{
			num ^= NeedInnerForcePoint.GetHashCode();
		}
		if (TotalPropertiesProgress != 0)
		{
			num ^= TotalPropertiesProgress.GetHashCode();
		}
		num ^= Materials_.GetHashCode();
		num ^= EmptySlotList_.GetHashCode();
		num ^= FixPropertiesPoints_.GetHashCode();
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
		if (RefinedTemplateId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(RefinedTemplateId);
		}
		if (NeedInnerForcePoint != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(NeedInnerForcePoint);
		}
		if (TotalPropertiesProgress != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(TotalPropertiesProgress);
		}
		Materials_.WriteTo(_1, _repeated_Materials_codec);
		EmptySlotList_.WriteTo(_1, _repeated_EmptySlotList_codec);
		FixPropertiesPoints_.WriteTo(_1, _repeated_FixPropertiesPoints_codec);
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
		if (RefinedTemplateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefinedTemplateId);
		}
		if (NeedInnerForcePoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedInnerForcePoint);
		}
		if (TotalPropertiesProgress != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalPropertiesProgress);
		}
		num += Materials_.CalculateSize(_repeated_Materials_codec);
		num += EmptySlotList_.CalculateSize(_repeated_EmptySlotList_codec);
		num += FixPropertiesPoints_.CalculateSize(_repeated_FixPropertiesPoints_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataInnerForceRefinedTemplateStageInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.RefinedTemplateId != 0)
		{
			RefinedTemplateId = _1.RefinedTemplateId;
		}
		if (_1.NeedInnerForcePoint != 0)
		{
			NeedInnerForcePoint = _1.NeedInnerForcePoint;
		}
		if (_1.TotalPropertiesProgress != 0)
		{
			TotalPropertiesProgress = _1.TotalPropertiesProgress;
		}
		if (Materials_ == CommonFields.DefaultItemInfos)
		{
			Materials_ = CommonFields.TempItemInfos;
			Materials_.Add(_1.Materials_);
			if (Materials_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Materials_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Materials_.Add(_1.Materials_);
		}
		if (EmptySlotList_ == CommonFields.DefaultInts)
		{
			EmptySlotList_ = CommonFields.TempInts;
			EmptySlotList_.Add(_1.EmptySlotList_);
			if (EmptySlotList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EmptySlotList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EmptySlotList_.Add(_1.EmptySlotList_);
		}
		if (FixPropertiesPoints_ == CommonFields.DefaultInnerForceSlotFixPropertiesPointInfos)
		{
			FixPropertiesPoints_ = CommonFields.TempInnerForceSlotFixPropertiesPointInfos;
			FixPropertiesPoints_.Add(_1.FixPropertiesPoints_);
			if (FixPropertiesPoints_.Count != 0)
			{
				CommonFields.TempInnerForceSlotFixPropertiesPointInfos = new RepeatedField<InnerForceSlotFixPropertiesPointInfo>();
			}
			else
			{
				FixPropertiesPoints_ = CommonFields.DefaultInnerForceSlotFixPropertiesPointInfos;
			}
		}
		else
		{
			FixPropertiesPoints_.Add(_1.FixPropertiesPoints_);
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
				RefinedTemplateId = _1.ReadInt32();
				break;
			case 32u:
				NeedInnerForcePoint = _1.ReadInt32();
				break;
			case 40u:
				TotalPropertiesProgress = _1.ReadInt32();
				break;
			case 50u:
				if (Materials_ == CommonFields.DefaultItemInfos)
				{
					Materials_ = CommonFields.TempItemInfos;
					Materials_.AddEntriesFrom(_1, _repeated_Materials_codec);
					if (Materials_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Materials_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Materials_.AddEntriesFrom(_1, _repeated_Materials_codec);
				}
				break;
			case 56u:
			case 58u:
				if (EmptySlotList_ == CommonFields.DefaultInts)
				{
					EmptySlotList_ = CommonFields.TempInts;
					EmptySlotList_.AddEntriesFrom(_1, _repeated_EmptySlotList_codec);
					if (EmptySlotList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EmptySlotList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EmptySlotList_.AddEntriesFrom(_1, _repeated_EmptySlotList_codec);
				}
				break;
			case 66u:
				if (FixPropertiesPoints_ == CommonFields.DefaultInnerForceSlotFixPropertiesPointInfos)
				{
					FixPropertiesPoints_ = CommonFields.TempInnerForceSlotFixPropertiesPointInfos;
					FixPropertiesPoints_.AddEntriesFrom(_1, _repeated_FixPropertiesPoints_codec);
					if (FixPropertiesPoints_.Count != 0)
					{
						CommonFields.TempInnerForceSlotFixPropertiesPointInfos = new RepeatedField<InnerForceSlotFixPropertiesPointInfo>();
					}
					else
					{
						FixPropertiesPoints_ = CommonFields.DefaultInnerForceSlotFixPropertiesPointInfos;
					}
				}
				else
				{
					FixPropertiesPoints_.AddEntriesFrom(_1, _repeated_FixPropertiesPoints_codec);
				}
				break;
			}
		}
	}
}
