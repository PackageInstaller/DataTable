using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRiftReviewInfo : IMessage<ConfigDataRiftReviewInfo>, IMessage, IEquatable<ConfigDataRiftReviewInfo>, IDeepCloneable<ConfigDataRiftReviewInfo>
{
	private static readonly MessageParser<ConfigDataRiftReviewInfo> _parser = new MessageParser<ConfigDataRiftReviewInfo>(() => new ConfigDataRiftReviewInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityIdFieldNumber = 3;

	private int ActivityId_;

	public const int SectionIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_SectionIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> SectionIds_ = CommonFields.DefaultInts;

	public const int HardSectionIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_HardSectionIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> HardSectionIds_ = CommonFields.DefaultInts;

	public const int RealSectionIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_RealSectionIds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> RealSectionIds_ = CommonFields.DefaultInts;

	public const int YongHeroIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_YongHeroIds_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> YongHeroIds_ = CommonFields.DefaultInts;

	public const int LimitHeroIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_LimitHeroIds_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> LimitHeroIds_ = CommonFields.DefaultInts;

	public const int YouChengHeroIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_YouChengHeroIds_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> YouChengHeroIds_ = CommonFields.DefaultInts;

	public const int ShowRewardFieldNumber = 10;

	private static readonly FieldCodec<RiftShowReward> _repeated_ShowReward_codec = FieldCodec.ForMessage(82u, RiftShowReward.Parser);

	private RepeatedField<RiftShowReward> ShowReward_ = CommonFields.DefaultRiftShowRewards;

	public const int NameStrKeyFieldNumber = 11;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRiftReviewInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRiftReviewInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SectionIds => SectionIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> HardSectionIds => HardSectionIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RealSectionIds => RealSectionIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> YongHeroIds => YongHeroIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> LimitHeroIds => LimitHeroIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> YouChengHeroIds => YouChengHeroIds_;

	[DebuggerNonUserCode]
	public RepeatedField<RiftShowReward> ShowReward => ShowReward_;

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
	public ConfigDataRiftReviewInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftReviewInfo(ConfigDataRiftReviewInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActivityId_ = p1.ActivityId_;
		SectionIds_ = p1.SectionIds_.Clone();
		HardSectionIds_ = p1.HardSectionIds_.Clone();
		RealSectionIds_ = p1.RealSectionIds_.Clone();
		YongHeroIds_ = p1.YongHeroIds_.Clone();
		LimitHeroIds_ = p1.LimitHeroIds_.Clone();
		YouChengHeroIds_ = p1.YouChengHeroIds_.Clone();
		ShowReward_ = p1.ShowReward_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftReviewInfo Clone()
	{
		return new ConfigDataRiftReviewInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRiftReviewInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRiftReviewInfo p1)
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
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (!SectionIds_.Equals(p1.SectionIds_))
		{
			return false;
		}
		if (!HardSectionIds_.Equals(p1.HardSectionIds_))
		{
			return false;
		}
		if (!RealSectionIds_.Equals(p1.RealSectionIds_))
		{
			return false;
		}
		if (!YongHeroIds_.Equals(p1.YongHeroIds_))
		{
			return false;
		}
		if (!LimitHeroIds_.Equals(p1.LimitHeroIds_))
		{
			return false;
		}
		if (!YouChengHeroIds_.Equals(p1.YouChengHeroIds_))
		{
			return false;
		}
		if (!ShowReward_.Equals(p1.ShowReward_))
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		num ^= SectionIds_.GetHashCode();
		num ^= HardSectionIds_.GetHashCode();
		num ^= RealSectionIds_.GetHashCode();
		num ^= YongHeroIds_.GetHashCode();
		num ^= LimitHeroIds_.GetHashCode();
		num ^= YouChengHeroIds_.GetHashCode();
		num ^= ShowReward_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (ActivityId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ActivityId);
		}
		SectionIds_.WriteTo(p1, _repeated_SectionIds_codec);
		HardSectionIds_.WriteTo(p1, _repeated_HardSectionIds_codec);
		RealSectionIds_.WriteTo(p1, _repeated_RealSectionIds_codec);
		YongHeroIds_.WriteTo(p1, _repeated_YongHeroIds_codec);
		LimitHeroIds_.WriteTo(p1, _repeated_LimitHeroIds_codec);
		YouChengHeroIds_.WriteTo(p1, _repeated_YouChengHeroIds_codec);
		ShowReward_.WriteTo(p1, _repeated_ShowReward_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(NameStrKey);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		num += SectionIds_.CalculateSize(_repeated_SectionIds_codec);
		num += HardSectionIds_.CalculateSize(_repeated_HardSectionIds_codec);
		num += RealSectionIds_.CalculateSize(_repeated_RealSectionIds_codec);
		num += YongHeroIds_.CalculateSize(_repeated_YongHeroIds_codec);
		num += LimitHeroIds_.CalculateSize(_repeated_LimitHeroIds_codec);
		num += YouChengHeroIds_.CalculateSize(_repeated_YouChengHeroIds_codec);
		num += ShowReward_.CalculateSize(_repeated_ShowReward_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRiftReviewInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ActivityId != 0)
		{
			ActivityId = p1.ActivityId;
		}
		if (SectionIds_ == CommonFields.DefaultInts)
		{
			SectionIds_ = CommonFields.TempInts;
			SectionIds_.Add(p1.SectionIds_);
			if (SectionIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SectionIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SectionIds_.Add(p1.SectionIds_);
		}
		if (HardSectionIds_ == CommonFields.DefaultInts)
		{
			HardSectionIds_ = CommonFields.TempInts;
			HardSectionIds_.Add(p1.HardSectionIds_);
			if (HardSectionIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				HardSectionIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			HardSectionIds_.Add(p1.HardSectionIds_);
		}
		if (RealSectionIds_ == CommonFields.DefaultInts)
		{
			RealSectionIds_ = CommonFields.TempInts;
			RealSectionIds_.Add(p1.RealSectionIds_);
			if (RealSectionIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RealSectionIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RealSectionIds_.Add(p1.RealSectionIds_);
		}
		if (YongHeroIds_ == CommonFields.DefaultInts)
		{
			YongHeroIds_ = CommonFields.TempInts;
			YongHeroIds_.Add(p1.YongHeroIds_);
			if (YongHeroIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				YongHeroIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			YongHeroIds_.Add(p1.YongHeroIds_);
		}
		if (LimitHeroIds_ == CommonFields.DefaultInts)
		{
			LimitHeroIds_ = CommonFields.TempInts;
			LimitHeroIds_.Add(p1.LimitHeroIds_);
			if (LimitHeroIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LimitHeroIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LimitHeroIds_.Add(p1.LimitHeroIds_);
		}
		if (YouChengHeroIds_ == CommonFields.DefaultInts)
		{
			YouChengHeroIds_ = CommonFields.TempInts;
			YouChengHeroIds_.Add(p1.YouChengHeroIds_);
			if (YouChengHeroIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				YouChengHeroIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			YouChengHeroIds_.Add(p1.YouChengHeroIds_);
		}
		if (ShowReward_ == CommonFields.DefaultRiftShowRewards)
		{
			ShowReward_ = CommonFields.TempRiftShowRewards;
			ShowReward_.Add(p1.ShowReward_);
			if (ShowReward_.Count != 0)
			{
				CommonFields.TempRiftShowRewards = new RepeatedField<RiftShowReward>();
			}
			else
			{
				ShowReward_ = CommonFields.DefaultRiftShowRewards;
			}
		}
		else
		{
			ShowReward_.Add(p1.ShowReward_);
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				ActivityId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (SectionIds_ == CommonFields.DefaultInts)
				{
					SectionIds_ = CommonFields.TempInts;
					SectionIds_.AddEntriesFrom(p1, _repeated_SectionIds_codec);
					if (SectionIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SectionIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SectionIds_.AddEntriesFrom(p1, _repeated_SectionIds_codec);
				}
				break;
			case 40u:
			case 42u:
				if (HardSectionIds_ == CommonFields.DefaultInts)
				{
					HardSectionIds_ = CommonFields.TempInts;
					HardSectionIds_.AddEntriesFrom(p1, _repeated_HardSectionIds_codec);
					if (HardSectionIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						HardSectionIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					HardSectionIds_.AddEntriesFrom(p1, _repeated_HardSectionIds_codec);
				}
				break;
			case 48u:
			case 50u:
				if (RealSectionIds_ == CommonFields.DefaultInts)
				{
					RealSectionIds_ = CommonFields.TempInts;
					RealSectionIds_.AddEntriesFrom(p1, _repeated_RealSectionIds_codec);
					if (RealSectionIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RealSectionIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RealSectionIds_.AddEntriesFrom(p1, _repeated_RealSectionIds_codec);
				}
				break;
			case 56u:
			case 58u:
				if (YongHeroIds_ == CommonFields.DefaultInts)
				{
					YongHeroIds_ = CommonFields.TempInts;
					YongHeroIds_.AddEntriesFrom(p1, _repeated_YongHeroIds_codec);
					if (YongHeroIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						YongHeroIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					YongHeroIds_.AddEntriesFrom(p1, _repeated_YongHeroIds_codec);
				}
				break;
			case 64u:
			case 66u:
				if (LimitHeroIds_ == CommonFields.DefaultInts)
				{
					LimitHeroIds_ = CommonFields.TempInts;
					LimitHeroIds_.AddEntriesFrom(p1, _repeated_LimitHeroIds_codec);
					if (LimitHeroIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LimitHeroIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LimitHeroIds_.AddEntriesFrom(p1, _repeated_LimitHeroIds_codec);
				}
				break;
			case 72u:
			case 74u:
				if (YouChengHeroIds_ == CommonFields.DefaultInts)
				{
					YouChengHeroIds_ = CommonFields.TempInts;
					YouChengHeroIds_.AddEntriesFrom(p1, _repeated_YouChengHeroIds_codec);
					if (YouChengHeroIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						YouChengHeroIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					YouChengHeroIds_.AddEntriesFrom(p1, _repeated_YouChengHeroIds_codec);
				}
				break;
			case 82u:
				if (ShowReward_ == CommonFields.DefaultRiftShowRewards)
				{
					ShowReward_ = CommonFields.TempRiftShowRewards;
					ShowReward_.AddEntriesFrom(p1, _repeated_ShowReward_codec);
					if (ShowReward_.Count != 0)
					{
						CommonFields.TempRiftShowRewards = new RepeatedField<RiftShowReward>();
					}
					else
					{
						ShowReward_ = CommonFields.DefaultRiftShowRewards;
					}
				}
				else
				{
					ShowReward_.AddEntriesFrom(p1, _repeated_ShowReward_codec);
				}
				break;
			case 90u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
