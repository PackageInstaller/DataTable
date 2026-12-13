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
	public ProInnerForceRefinedInfo(ProInnerForceRefinedInfo _1)
		: this()
	{
		TempStageConfId_ = _1.TempStageConfId_;
		TotalCount_ = _1.TotalCount_;
		CurrCount_ = _1.CurrCount_;
		UnitInfos_ = _1.UnitInfos_.Clone();
		InstanceId_ = _1.InstanceId_;
		TotalPropertiesSnap_ = _1.TotalPropertiesSnap_.Clone();
		PointSnap_ = _1.PointSnap_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProInnerForceRefinedInfo Clone()
	{
		return new ProInnerForceRefinedInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProInnerForceRefinedInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProInnerForceRefinedInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TempStageConfId != _1.TempStageConfId)
		{
			return false;
		}
		if (TotalCount != _1.TotalCount)
		{
			return false;
		}
		if (CurrCount != _1.CurrCount)
		{
			return false;
		}
		if (!UnitInfos_.Equals(_1.UnitInfos_))
		{
			return false;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (!TotalPropertiesSnap.Equals(_1.TotalPropertiesSnap))
		{
			return false;
		}
		if (PointSnap != _1.PointSnap)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (TempStageConfId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TempStageConfId);
		}
		if (TotalCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TotalCount);
		}
		if (CurrCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CurrCount);
		}
		UnitInfos_.WriteTo(_1, _repeated_UnitInfos_codec);
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(40);
			_1.WriteInt64(InstanceId);
		}
		TotalPropertiesSnap_.WriteTo(_1, _map_TotalPropertiesSnap_codec);
		if (PointSnap != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(PointSnap);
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
	public void MergeFrom(ProInnerForceRefinedInfo _1)
	{
		if (_1 != null)
		{
			if (_1.TempStageConfId != 0)
			{
				TempStageConfId = _1.TempStageConfId;
			}
			if (_1.TotalCount != 0)
			{
				TotalCount = _1.TotalCount;
			}
			if (_1.CurrCount != 0)
			{
				CurrCount = _1.CurrCount;
			}
			UnitInfos_.Add(_1.UnitInfos_);
			if (_1.InstanceId != 0L)
			{
				InstanceId = _1.InstanceId;
			}
			TotalPropertiesSnap_.Add(_1.TotalPropertiesSnap_);
			if (_1.PointSnap != 0)
			{
				PointSnap = _1.PointSnap;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 8u:
				TempStageConfId = _1.ReadInt32();
				break;
			case 16u:
				TotalCount = _1.ReadInt32();
				break;
			case 24u:
				CurrCount = _1.ReadInt32();
				break;
			case 34u:
				UnitInfos_.AddEntriesFrom(_1, _repeated_UnitInfos_codec);
				break;
			case 40u:
				InstanceId = _1.ReadInt64();
				break;
			case 66u:
				TotalPropertiesSnap_.AddEntriesFrom(_1, _map_TotalPropertiesSnap_codec);
				break;
			case 72u:
				PointSnap = _1.ReadInt32();
				break;
			}
		}
	}
}
