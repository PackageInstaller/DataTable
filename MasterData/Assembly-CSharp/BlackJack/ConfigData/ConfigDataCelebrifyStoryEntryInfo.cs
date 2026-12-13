using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCelebrifyStoryEntryInfo : IMessage<ConfigDataCelebrifyStoryEntryInfo>, IMessage, IEquatable<ConfigDataCelebrifyStoryEntryInfo>, IDeepCloneable<ConfigDataCelebrifyStoryEntryInfo>
{
	private static readonly MessageParser<ConfigDataCelebrifyStoryEntryInfo> _parser = new MessageParser<ConfigDataCelebrifyStoryEntryInfo>(() => new ConfigDataCelebrifyStoryEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int OriginGroupIdFieldNumber = 3;

	private int OriginGroupId_;

	public const int OriginNumMaxFieldNumber = 4;

	private int OriginNumMax_;

	public const int InitOrginPointsFieldNumber = 5;

	private int InitOrginPoints_;

	public const int InitOriginPropMaxFieldNumber = 6;

	private static readonly FieldCodec<OriginPropMaxInfo> _repeated_InitOriginPropMax_codec = FieldCodec.ForMessage(50u, OriginPropMaxInfo.Parser);

	private RepeatedField<OriginPropMaxInfo> InitOriginPropMax_ = CommonFields.DefaultOriginPropMaxInfos;

	public const int DefaultSouMinFieldNumber = 7;

	private int DefaultSouMin_;

	public const int BackGroupPicIdFieldNumber = 8;

	private int BackGroupPicId_;

	public const int EventGroupIdFieldNumber = 9;

	private int EventGroupId_;

	public const int SpineGroupIdFieldNumber = 10;

	private int SpineGroupId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCelebrifyStoryEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCelebrifyStoryEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int OriginGroupId
	{
		get
		{
			return OriginGroupId_;
		}
		set
		{
			OriginGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OriginNumMax
	{
		get
		{
			return OriginNumMax_;
		}
		set
		{
			OriginNumMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitOrginPoints
	{
		get
		{
			return InitOrginPoints_;
		}
		set
		{
			InitOrginPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<OriginPropMaxInfo> InitOriginPropMax => InitOriginPropMax_;

	[DebuggerNonUserCode]
	public int DefaultSouMin
	{
		get
		{
			return DefaultSouMin_;
		}
		set
		{
			DefaultSouMin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BackGroupPicId
	{
		get
		{
			return BackGroupPicId_;
		}
		set
		{
			BackGroupPicId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EventGroupId
	{
		get
		{
			return EventGroupId_;
		}
		set
		{
			EventGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpineGroupId
	{
		get
		{
			return SpineGroupId_;
		}
		set
		{
			SpineGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryEntryInfo(ConfigDataCelebrifyStoryEntryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		OriginGroupId_ = _1.OriginGroupId_;
		OriginNumMax_ = _1.OriginNumMax_;
		InitOrginPoints_ = _1.InitOrginPoints_;
		InitOriginPropMax_ = _1.InitOriginPropMax_.Clone();
		DefaultSouMin_ = _1.DefaultSouMin_;
		BackGroupPicId_ = _1.BackGroupPicId_;
		EventGroupId_ = _1.EventGroupId_;
		SpineGroupId_ = _1.SpineGroupId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryEntryInfo Clone()
	{
		return new ConfigDataCelebrifyStoryEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCelebrifyStoryEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCelebrifyStoryEntryInfo _1)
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
		if (OriginGroupId != _1.OriginGroupId)
		{
			return false;
		}
		if (OriginNumMax != _1.OriginNumMax)
		{
			return false;
		}
		if (InitOrginPoints != _1.InitOrginPoints)
		{
			return false;
		}
		if (!InitOriginPropMax_.Equals(_1.InitOriginPropMax_))
		{
			return false;
		}
		if (DefaultSouMin != _1.DefaultSouMin)
		{
			return false;
		}
		if (BackGroupPicId != _1.BackGroupPicId)
		{
			return false;
		}
		if (EventGroupId != _1.EventGroupId)
		{
			return false;
		}
		if (SpineGroupId != _1.SpineGroupId)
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
		if (OriginGroupId != 0)
		{
			num ^= OriginGroupId.GetHashCode();
		}
		if (OriginNumMax != 0)
		{
			num ^= OriginNumMax.GetHashCode();
		}
		if (InitOrginPoints != 0)
		{
			num ^= InitOrginPoints.GetHashCode();
		}
		num ^= InitOriginPropMax_.GetHashCode();
		if (DefaultSouMin != 0)
		{
			num ^= DefaultSouMin.GetHashCode();
		}
		if (BackGroupPicId != 0)
		{
			num ^= BackGroupPicId.GetHashCode();
		}
		if (EventGroupId != 0)
		{
			num ^= EventGroupId.GetHashCode();
		}
		if (SpineGroupId != 0)
		{
			num ^= SpineGroupId.GetHashCode();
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
		if (OriginGroupId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(OriginGroupId);
		}
		if (OriginNumMax != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(OriginNumMax);
		}
		if (InitOrginPoints != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(InitOrginPoints);
		}
		InitOriginPropMax_.WriteTo(_1, _repeated_InitOriginPropMax_codec);
		if (DefaultSouMin != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(DefaultSouMin);
		}
		if (BackGroupPicId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(BackGroupPicId);
		}
		if (EventGroupId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(EventGroupId);
		}
		if (SpineGroupId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(SpineGroupId);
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
		if (OriginGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OriginGroupId);
		}
		if (OriginNumMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OriginNumMax);
		}
		if (InitOrginPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitOrginPoints);
		}
		num += InitOriginPropMax_.CalculateSize(_repeated_InitOriginPropMax_codec);
		if (DefaultSouMin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefaultSouMin);
		}
		if (BackGroupPicId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BackGroupPicId);
		}
		if (EventGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventGroupId);
		}
		if (SpineGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpineGroupId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCelebrifyStoryEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.OriginGroupId != 0)
		{
			OriginGroupId = _1.OriginGroupId;
		}
		if (_1.OriginNumMax != 0)
		{
			OriginNumMax = _1.OriginNumMax;
		}
		if (_1.InitOrginPoints != 0)
		{
			InitOrginPoints = _1.InitOrginPoints;
		}
		if (InitOriginPropMax_ == CommonFields.DefaultOriginPropMaxInfos)
		{
			InitOriginPropMax_ = CommonFields.TempOriginPropMaxInfos;
			InitOriginPropMax_.Add(_1.InitOriginPropMax_);
			if (InitOriginPropMax_.Count != 0)
			{
				CommonFields.TempOriginPropMaxInfos = new RepeatedField<OriginPropMaxInfo>();
			}
			else
			{
				InitOriginPropMax_ = CommonFields.DefaultOriginPropMaxInfos;
			}
		}
		else
		{
			InitOriginPropMax_.Add(_1.InitOriginPropMax_);
		}
		if (_1.DefaultSouMin != 0)
		{
			DefaultSouMin = _1.DefaultSouMin;
		}
		if (_1.BackGroupPicId != 0)
		{
			BackGroupPicId = _1.BackGroupPicId;
		}
		if (_1.EventGroupId != 0)
		{
			EventGroupId = _1.EventGroupId;
		}
		if (_1.SpineGroupId != 0)
		{
			SpineGroupId = _1.SpineGroupId;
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
				OriginGroupId = _1.ReadInt32();
				break;
			case 32u:
				OriginNumMax = _1.ReadInt32();
				break;
			case 40u:
				InitOrginPoints = _1.ReadInt32();
				break;
			case 50u:
				if (InitOriginPropMax_ == CommonFields.DefaultOriginPropMaxInfos)
				{
					InitOriginPropMax_ = CommonFields.TempOriginPropMaxInfos;
					InitOriginPropMax_.AddEntriesFrom(_1, _repeated_InitOriginPropMax_codec);
					if (InitOriginPropMax_.Count != 0)
					{
						CommonFields.TempOriginPropMaxInfos = new RepeatedField<OriginPropMaxInfo>();
					}
					else
					{
						InitOriginPropMax_ = CommonFields.DefaultOriginPropMaxInfos;
					}
				}
				else
				{
					InitOriginPropMax_.AddEntriesFrom(_1, _repeated_InitOriginPropMax_codec);
				}
				break;
			case 56u:
				DefaultSouMin = _1.ReadInt32();
				break;
			case 64u:
				BackGroupPicId = _1.ReadInt32();
				break;
			case 72u:
				EventGroupId = _1.ReadInt32();
				break;
			case 80u:
				SpineGroupId = _1.ReadInt32();
				break;
			}
		}
	}
}
