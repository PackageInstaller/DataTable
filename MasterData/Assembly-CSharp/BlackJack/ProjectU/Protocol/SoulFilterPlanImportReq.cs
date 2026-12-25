using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulFilterPlanImportReq : IMessage<SoulFilterPlanImportReq>, IMessage, IEquatable<SoulFilterPlanImportReq>, IDeepCloneable<SoulFilterPlanImportReq>
{
	private static readonly MessageParser<SoulFilterPlanImportReq> _parser = new MessageParser<SoulFilterPlanImportReq>(() => new SoulFilterPlanImportReq());

	private UnknownFieldSet _unknownFields;

	public const int FilterPlanInfosFieldNumber = 1;

	private static readonly FieldCodec<ProSoulFilterPlanInfo> _repeated_FilterPlanInfos_codec = FieldCodec.ForMessage(10u, ProSoulFilterPlanInfo.Parser);

	private readonly RepeatedField<ProSoulFilterPlanInfo> FilterPlanInfos_ = new RepeatedField<ProSoulFilterPlanInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SoulFilterPlanImportReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SoulPlanReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProSoulFilterPlanInfo> FilterPlanInfos => FilterPlanInfos_;

	[DebuggerNonUserCode]
	public SoulFilterPlanImportReq()
	{
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanImportReq(SoulFilterPlanImportReq p1)
		: this()
	{
		FilterPlanInfos_ = p1.FilterPlanInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanImportReq Clone()
	{
		return new SoulFilterPlanImportReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulFilterPlanImportReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulFilterPlanImportReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!FilterPlanInfos_.Equals(p1.FilterPlanInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FilterPlanInfos_.GetHashCode();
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
		FilterPlanInfos_.WriteTo(p1, _repeated_FilterPlanInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += FilterPlanInfos_.CalculateSize(_repeated_FilterPlanInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulFilterPlanImportReq p1)
	{
		if (p1 != null)
		{
			FilterPlanInfos_.Add(p1.FilterPlanInfos_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				FilterPlanInfos_.AddEntriesFrom(p1, _repeated_FilterPlanInfos_codec);
			}
		}
	}
}
