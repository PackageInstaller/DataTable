using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulFilterPlanExportReq : IMessage<SoulFilterPlanExportReq>, IMessage, IEquatable<SoulFilterPlanExportReq>, IDeepCloneable<SoulFilterPlanExportReq>
{
	private static readonly MessageParser<SoulFilterPlanExportReq> _parser = new MessageParser<SoulFilterPlanExportReq>(() => new SoulFilterPlanExportReq());

	private UnknownFieldSet _unknownFields;

	public const int ExportIndexesFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_ExportIndexes_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> ExportIndexes_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SoulFilterPlanExportReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SoulPlanReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> ExportIndexes => ExportIndexes_;

	[DebuggerNonUserCode]
	public SoulFilterPlanExportReq()
	{
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanExportReq(SoulFilterPlanExportReq p1)
		: this()
	{
		ExportIndexes_ = p1.ExportIndexes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanExportReq Clone()
	{
		return new SoulFilterPlanExportReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulFilterPlanExportReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulFilterPlanExportReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!ExportIndexes_.Equals(p1.ExportIndexes_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ExportIndexes_.GetHashCode();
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
		ExportIndexes_.WriteTo(p1, _repeated_ExportIndexes_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += ExportIndexes_.CalculateSize(_repeated_ExportIndexes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulFilterPlanExportReq p1)
	{
		if (p1 != null)
		{
			ExportIndexes_.Add(p1.ExportIndexes_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				ExportIndexes_.AddEntriesFrom(p1, _repeated_ExportIndexes_codec);
			}
		}
	}
}
