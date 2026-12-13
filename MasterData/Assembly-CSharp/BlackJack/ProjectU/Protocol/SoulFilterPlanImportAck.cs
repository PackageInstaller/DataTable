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
	public SoulFilterPlanImportAck(SoulFilterPlanImportAck _1)
		: this()
	{
		Result_ = _1.Result_;
		FilterPlanInfos_ = _1.FilterPlanInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanImportAck Clone()
	{
		return new SoulFilterPlanImportAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulFilterPlanImportAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulFilterPlanImportAck _1)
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
		if (!FilterPlanInfos_.Equals(_1.FilterPlanInfos_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		FilterPlanInfos_.WriteTo(_1, _repeated_FilterPlanInfos_codec);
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
		num += FilterPlanInfos_.CalculateSize(_repeated_FilterPlanInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulFilterPlanImportAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			FilterPlanInfos_.Add(_1.FilterPlanInfos_);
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
			case 18u:
				FilterPlanInfos_.AddEntriesFrom(_1, _repeated_FilterPlanInfos_codec);
				break;
			}
		}
	}
}
