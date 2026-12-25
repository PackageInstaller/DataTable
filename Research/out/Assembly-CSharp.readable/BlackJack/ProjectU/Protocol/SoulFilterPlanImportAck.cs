using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulFilterPlanImportAck : IMessage<SoulFilterPlanImportAck>, IMessage, IEquatable<SoulFilterPlanImportAck>, IDeepCloneable<SoulFilterPlanImportAck>
{
	private static readonly MessageParser<SoulFilterPlanImportAck> _parser = new MessageParser<SoulFilterPlanImportAck>(() => new SoulFilterPlanImportAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int FilterPlanInfosFieldNumber = 2;

	private static readonly FieldCodec<ProSoulFilterPlanInfo> _repeated_FilterPlanInfos_codec = FieldCodec.ForMessage(18u, ProSoulFilterPlanInfo.Parser);

	private readonly RepeatedField<ProSoulFilterPlanInfo> FilterPlanInfos_ = new RepeatedField<ProSoulFilterPlanInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SoulFilterPlanImportAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SoulPlanReflection.Descriptor.MessageTypes.get_Item(21);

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
	public RepeatedField<ProSoulFilterPlanInfo> FilterPlanInfos => FilterPlanInfos_;

	[DebuggerNonUserCode]
	public SoulFilterPlanImportAck()
	{
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanImportAck(SoulFilterPlanImportAck p1)
		: this()
	{
		Result_ = p1.Result_;
		FilterPlanInfos_ = p1.FilterPlanInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanImportAck Clone()
	{
		return new SoulFilterPlanImportAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulFilterPlanImportAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulFilterPlanImportAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		num += FilterPlanInfos_.CalculateSize(_repeated_FilterPlanInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulFilterPlanImportAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 18u:
				FilterPlanInfos_.AddEntriesFrom(p1, _repeated_FilterPlanInfos_codec);
				break;
			}
		}
	}
}
