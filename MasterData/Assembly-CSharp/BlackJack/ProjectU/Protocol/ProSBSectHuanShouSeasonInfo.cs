using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectHuanShouSeasonInfo : IMessage<ProSBSectHuanShouSeasonInfo>, IMessage, IEquatable<ProSBSectHuanShouSeasonInfo>, IDeepCloneable<ProSBSectHuanShouSeasonInfo>
{
	private static readonly MessageParser<ProSBSectHuanShouSeasonInfo> _parser = new MessageParser<ProSBSectHuanShouSeasonInfo>(() => new ProSBSectHuanShouSeasonInfo());

	private UnknownFieldSet _unknownFields;

	public const int HuanShouPrefabListFieldNumber = 1;

	private static readonly FieldCodec<ProSBSectHuanShouPrefabInfo> _repeated_HuanShouPrefabList_codec = FieldCodec.ForMessage(10u, ProSBSectHuanShouPrefabInfo.Parser);

	private readonly RepeatedField<ProSBSectHuanShouPrefabInfo> HuanShouPrefabList_ = new RepeatedField<ProSBSectHuanShouPrefabInfo>();

	public const int CrystalPlanListFieldNumber = 2;

	private static readonly FieldCodec<ProSBSectHuanShouCrystalPlanInfo> _repeated_CrystalPlanList_codec = FieldCodec.ForMessage(18u, ProSBSectHuanShouCrystalPlanInfo.Parser);

	private readonly RepeatedField<ProSBSectHuanShouCrystalPlanInfo> CrystalPlanList_ = new RepeatedField<ProSBSectHuanShouCrystalPlanInfo>();

	public const int ResourcePointStartProduceTsInfosFieldNumber = 3;

	private static readonly FieldCodec<ProInt2LongPair> _repeated_ResourcePointStartProduceTsInfos_codec = FieldCodec.ForMessage(26u, ProInt2LongPair.Parser);

	private readonly RepeatedField<ProInt2LongPair> ResourcePointStartProduceTsInfos_ = new RepeatedField<ProInt2LongPair>();

	public const int DailyPrayTimeFieldNumber = 4;

	private int DailyPrayTime_;

	public const int FormationPrefabIndexFieldNumber = 5;

	private int FormationPrefabIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectHuanShouSeasonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(72);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProSBSectHuanShouPrefabInfo> HuanShouPrefabList => HuanShouPrefabList_;

	[DebuggerNonUserCode]
	public RepeatedField<ProSBSectHuanShouCrystalPlanInfo> CrystalPlanList => CrystalPlanList_;

	[DebuggerNonUserCode]
	public RepeatedField<ProInt2LongPair> ResourcePointStartProduceTsInfos => ResourcePointStartProduceTsInfos_;

	[DebuggerNonUserCode]
	public int DailyPrayTime
	{
		get
		{
			return DailyPrayTime_;
		}
		set
		{
			DailyPrayTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FormationPrefabIndex
	{
		get
		{
			return FormationPrefabIndex_;
		}
		set
		{
			FormationPrefabIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouSeasonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouSeasonInfo(ProSBSectHuanShouSeasonInfo p1)
		: this()
	{
		HuanShouPrefabList_ = p1.HuanShouPrefabList_.Clone();
		CrystalPlanList_ = p1.CrystalPlanList_.Clone();
		ResourcePointStartProduceTsInfos_ = p1.ResourcePointStartProduceTsInfos_.Clone();
		DailyPrayTime_ = p1.DailyPrayTime_;
		FormationPrefabIndex_ = p1.FormationPrefabIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouSeasonInfo Clone()
	{
		return new ProSBSectHuanShouSeasonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectHuanShouSeasonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectHuanShouSeasonInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!HuanShouPrefabList_.Equals(p1.HuanShouPrefabList_))
		{
			return false;
		}
		if (!CrystalPlanList_.Equals(p1.CrystalPlanList_))
		{
			return false;
		}
		if (!ResourcePointStartProduceTsInfos_.Equals(p1.ResourcePointStartProduceTsInfos_))
		{
			return false;
		}
		if (DailyPrayTime != p1.DailyPrayTime)
		{
			return false;
		}
		if (FormationPrefabIndex != p1.FormationPrefabIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HuanShouPrefabList_.GetHashCode();
		num ^= CrystalPlanList_.GetHashCode();
		num ^= ResourcePointStartProduceTsInfos_.GetHashCode();
		if (DailyPrayTime != 0)
		{
			num ^= DailyPrayTime.GetHashCode();
		}
		if (FormationPrefabIndex != 0)
		{
			num ^= FormationPrefabIndex.GetHashCode();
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
		HuanShouPrefabList_.WriteTo(p1, _repeated_HuanShouPrefabList_codec);
		CrystalPlanList_.WriteTo(p1, _repeated_CrystalPlanList_codec);
		ResourcePointStartProduceTsInfos_.WriteTo(p1, _repeated_ResourcePointStartProduceTsInfos_codec);
		if (DailyPrayTime != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DailyPrayTime);
		}
		if (FormationPrefabIndex != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(FormationPrefabIndex);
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
		num += HuanShouPrefabList_.CalculateSize(_repeated_HuanShouPrefabList_codec);
		num += CrystalPlanList_.CalculateSize(_repeated_CrystalPlanList_codec);
		num += ResourcePointStartProduceTsInfos_.CalculateSize(_repeated_ResourcePointStartProduceTsInfos_codec);
		if (DailyPrayTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyPrayTime);
		}
		if (FormationPrefabIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FormationPrefabIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectHuanShouSeasonInfo p1)
	{
		if (p1 != null)
		{
			HuanShouPrefabList_.Add(p1.HuanShouPrefabList_);
			CrystalPlanList_.Add(p1.CrystalPlanList_);
			ResourcePointStartProduceTsInfos_.Add(p1.ResourcePointStartProduceTsInfos_);
			if (p1.DailyPrayTime != 0)
			{
				DailyPrayTime = p1.DailyPrayTime;
			}
			if (p1.FormationPrefabIndex != 0)
			{
				FormationPrefabIndex = p1.FormationPrefabIndex;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			case 10u:
				HuanShouPrefabList_.AddEntriesFrom(p1, _repeated_HuanShouPrefabList_codec);
				break;
			case 18u:
				CrystalPlanList_.AddEntriesFrom(p1, _repeated_CrystalPlanList_codec);
				break;
			case 26u:
				ResourcePointStartProduceTsInfos_.AddEntriesFrom(p1, _repeated_ResourcePointStartProduceTsInfos_codec);
				break;
			case 32u:
				DailyPrayTime = p1.ReadInt32();
				break;
			case 40u:
				FormationPrefabIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
