using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DunHuangMuralRepairPaintInfoAck : IMessage<DunHuangMuralRepairPaintInfoAck>, IMessage, IEquatable<DunHuangMuralRepairPaintInfoAck>, IDeepCloneable<DunHuangMuralRepairPaintInfoAck>
{
	private static readonly MessageParser<DunHuangMuralRepairPaintInfoAck> _parser = new MessageParser<DunHuangMuralRepairPaintInfoAck>(() => new DunHuangMuralRepairPaintInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PaintIdFieldNumber = 2;

	private int PaintId_;

	public const int PaintRegionInfosFieldNumber = 3;

	private static readonly FieldCodec<ProDunHuangMuralRegionInfo> _repeated_PaintRegionInfos_codec = FieldCodec.ForMessage(26u, ProDunHuangMuralRegionInfo.Parser);

	private readonly RepeatedField<ProDunHuangMuralRegionInfo> PaintRegionInfos_ = new RepeatedField<ProDunHuangMuralRegionInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<DunHuangMuralRepairPaintInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DunHuangMuralReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PaintId
	{
		get
		{
			return PaintId_;
		}
		set
		{
			PaintId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDunHuangMuralRegionInfo> PaintRegionInfos => PaintRegionInfos_;

	[DebuggerNonUserCode]
	public DunHuangMuralRepairPaintInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public DunHuangMuralRepairPaintInfoAck(DunHuangMuralRepairPaintInfoAck _1)
		: this()
	{
		Result_ = _1.Result_;
		PaintId_ = _1.PaintId_;
		PaintRegionInfos_ = _1.PaintRegionInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DunHuangMuralRepairPaintInfoAck Clone()
	{
		return new DunHuangMuralRepairPaintInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as DunHuangMuralRepairPaintInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(DunHuangMuralRepairPaintInfoAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (PaintId != _1.PaintId)
		{
			return false;
		}
		if (!PaintRegionInfos_.Equals(_1.PaintRegionInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (PaintId != 0)
		{
			num ^= PaintId.GetHashCode();
		}
		num ^= PaintRegionInfos_.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (PaintId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(PaintId);
		}
		PaintRegionInfos_.WriteTo(_1, _repeated_PaintRegionInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (PaintId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PaintId);
		}
		num += PaintRegionInfos_.CalculateSize(_repeated_PaintRegionInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DunHuangMuralRepairPaintInfoAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.PaintId != 0)
			{
				PaintId = _1.PaintId;
			}
			PaintRegionInfos_.Add(_1.PaintRegionInfos_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				PaintId = _1.ReadInt32();
				break;
			case 26u:
				PaintRegionInfos_.AddEntriesFrom(_1, _repeated_PaintRegionInfos_codec);
				break;
			}
		}
	}
}
