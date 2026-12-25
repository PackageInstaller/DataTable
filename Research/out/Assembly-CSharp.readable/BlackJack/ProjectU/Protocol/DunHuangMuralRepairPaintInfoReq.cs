using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DunHuangMuralRepairPaintInfoReq : IMessage<DunHuangMuralRepairPaintInfoReq>, IMessage, IEquatable<DunHuangMuralRepairPaintInfoReq>, IDeepCloneable<DunHuangMuralRepairPaintInfoReq>
{
	private static readonly MessageParser<DunHuangMuralRepairPaintInfoReq> _parser = new MessageParser<DunHuangMuralRepairPaintInfoReq>(() => new DunHuangMuralRepairPaintInfoReq());

	private UnknownFieldSet _unknownFields;

	public const int PaintIdFieldNumber = 1;

	private int PaintId_;

	public const int PaintRegionInfosFieldNumber = 2;

	private static readonly FieldCodec<ProDunHuangMuralRegionInfo> _repeated_PaintRegionInfos_codec = FieldCodec.ForMessage(18u, ProDunHuangMuralRegionInfo.Parser);

	private readonly RepeatedField<ProDunHuangMuralRegionInfo> PaintRegionInfos_ = new RepeatedField<ProDunHuangMuralRegionInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<DunHuangMuralRepairPaintInfoReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DunHuangMuralReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public DunHuangMuralRepairPaintInfoReq()
	{
	}

	[DebuggerNonUserCode]
	public DunHuangMuralRepairPaintInfoReq(DunHuangMuralRepairPaintInfoReq p1)
		: this()
	{
		PaintId_ = p1.PaintId_;
		PaintRegionInfos_ = p1.PaintRegionInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DunHuangMuralRepairPaintInfoReq Clone()
	{
		return new DunHuangMuralRepairPaintInfoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DunHuangMuralRepairPaintInfoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(DunHuangMuralRepairPaintInfoReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PaintId != p1.PaintId)
		{
			return false;
		}
		if (!PaintRegionInfos_.Equals(p1.PaintRegionInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (PaintId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(PaintId);
		}
		PaintRegionInfos_.WriteTo(p1, _repeated_PaintRegionInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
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
	public void MergeFrom(DunHuangMuralRepairPaintInfoReq p1)
	{
		if (p1 != null)
		{
			if (p1.PaintId != 0)
			{
				PaintId = p1.PaintId;
			}
			PaintRegionInfos_.Add(p1.PaintRegionInfos_);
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
				PaintId = p1.ReadInt32();
				break;
			case 18u:
				PaintRegionInfos_.AddEntriesFrom(p1, _repeated_PaintRegionInfos_codec);
				break;
			}
		}
	}
}
