using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProInnerForceRefinedInfo : IMessage<ProInnerForceRefinedInfo>, IMessage, IEquatable<ProInnerForceRefinedInfo>, IDeepCloneable<ProInnerForceRefinedInfo>
{
	private static readonly MessageParser<ProInnerForceRefinedInfo> _parser = new MessageParser<ProInnerForceRefinedInfo>(() => new ProInnerForceRefinedInfo());

	private UnknownFieldSet _unknownFields;

	public const int TempStageConfIdFieldNumber = 1;

	private int TempStageConfId_;

	public const int TotalCountFieldNumber = 2;

	private int TotalCount_;

	public const int CurrCountFieldNumber = 3;

	private int CurrCount_;

	public const int UnitInfosFieldNumber = 4;

	private static readonly FieldCodec<ProInnerForceRefinedUnitInfo> _repeated_UnitInfos_codec = FieldCodec.ForMessage(34u, ProInnerForceRefinedUnitInfo.Parser);

	private readonly RepeatedField<ProInnerForceRefinedUnitInfo> UnitInfos_ = new RepeatedField<ProInnerForceRefinedUnitInfo>();

	public const int InstanceIdFieldNumber = 5;

	private long InstanceId_;

	public const int TotalPropertiesSnapFieldNumber = 8;

	private static readonly MapField<int, int>.Codec _map_TotalPropertiesSnap_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 66u);

	private readonly MapField<int, int> TotalPropertiesSnap_ = new MapField<int, int>();

	public const int PointSnapFieldNumber = 9;

	private int PointSnap_;

	[DebuggerNonUserCode]
	public static MessageParser<ProInnerForceRefinedInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(300);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TempStageConfId
	{
		get
		{
			return TempStageConfId_;
		}
		set
		{
			TempStageConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalCount
	{
		get
		{
			return TotalCount_;
		}
		set
		{
			TotalCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurrCount
	{
		get
		{
			return CurrCount_;
		}
		set
		{
			CurrCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProInnerForceRefinedUnitInfo> UnitInfos => UnitInfos_;

	[DebuggerNonUserCode]
	public long InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> TotalPropertiesSnap => TotalPropertiesSnap_;

	[DebuggerNonUserCode]
	public int PointSnap
	{
		get
		{
			return PointSnap_;
		}
		set
		{
			PointSnap_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProInnerForceRefinedInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProInnerForceRefinedInfo(ProInnerForceRefinedInfo p1)
		: this()
	{
		TempStageConfId_ = p1.TempStageConfId_;
		TotalCount_ = p1.TotalCount_;
		CurrCount_ = p1.CurrCount_;
		UnitInfos_ = p1.UnitInfos_.Clone();
		InstanceId_ = p1.InstanceId_;
		TotalPropertiesSnap_ = p1.TotalPropertiesSnap_.Clone();
		PointSnap_ = p1.PointSnap_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProInnerForceRefinedInfo Clone()
	{
		return new ProInnerForceRefinedInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProInnerForceRefinedInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProInnerForceRefinedInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TempStageConfId != p1.TempStageConfId)
		{
			return false;
		}
		if (TotalCount != p1.TotalCount)
		{
			return false;
		}
		if (CurrCount != p1.CurrCount)
		{
			return false;
		}
		if (!UnitInfos_.Equals(p1.UnitInfos_))
		{
			return false;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (!TotalPropertiesSnap.Equals(p1.TotalPropertiesSnap))
		{
			return false;
		}
		if (PointSnap != p1.PointSnap)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TempStageConfId != 0)
		{
			num ^= TempStageConfId.GetHashCode();
		}
		if (TotalCount != 0)
		{
			num ^= TotalCount.GetHashCode();
		}
		if (CurrCount != 0)
		{
			num ^= CurrCount.GetHashCode();
		}
		num ^= UnitInfos_.GetHashCode();
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		num ^= TotalPropertiesSnap.GetHashCode();
		if (PointSnap != 0)
		{
			num ^= PointSnap.GetHashCode();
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
		if (TempStageConfId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TempStageConfId);
		}
		if (TotalCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TotalCount);
		}
		if (CurrCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CurrCount);
		}
		UnitInfos_.WriteTo(p1, _repeated_UnitInfos_codec);
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteInt64(InstanceId);
		}
		TotalPropertiesSnap_.WriteTo(p1, _map_TotalPropertiesSnap_codec);
		if (PointSnap != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(PointSnap);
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
		if (TempStageConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TempStageConfId);
		}
		if (TotalCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalCount);
		}
		if (CurrCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrCount);
		}
		num += UnitInfos_.CalculateSize(_repeated_UnitInfos_codec);
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InstanceId);
		}
		num += TotalPropertiesSnap_.CalculateSize(_map_TotalPropertiesSnap_codec);
		if (PointSnap != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PointSnap);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProInnerForceRefinedInfo p1)
	{
		if (p1 != null)
		{
			if (p1.TempStageConfId != 0)
			{
				TempStageConfId = p1.TempStageConfId;
			}
			if (p1.TotalCount != 0)
			{
				TotalCount = p1.TotalCount;
			}
			if (p1.CurrCount != 0)
			{
				CurrCount = p1.CurrCount;
			}
			UnitInfos_.Add(p1.UnitInfos_);
			if (p1.InstanceId != 0L)
			{
				InstanceId = p1.InstanceId;
			}
			TotalPropertiesSnap_.Add(p1.TotalPropertiesSnap_);
			if (p1.PointSnap != 0)
			{
				PointSnap = p1.PointSnap;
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
			case 8u:
				TempStageConfId = p1.ReadInt32();
				break;
			case 16u:
				TotalCount = p1.ReadInt32();
				break;
			case 24u:
				CurrCount = p1.ReadInt32();
				break;
			case 34u:
				UnitInfos_.AddEntriesFrom(p1, _repeated_UnitInfos_codec);
				break;
			case 40u:
				InstanceId = p1.ReadInt64();
				break;
			case 66u:
				TotalPropertiesSnap_.AddEntriesFrom(p1, _map_TotalPropertiesSnap_codec);
				break;
			case 72u:
				PointSnap = p1.ReadInt32();
				break;
			}
		}
	}
}
