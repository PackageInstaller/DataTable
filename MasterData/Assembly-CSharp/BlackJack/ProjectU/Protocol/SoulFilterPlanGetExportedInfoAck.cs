using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulFilterPlanGetExportedInfoAck : IMessage<SoulFilterPlanGetExportedInfoAck>, IMessage, IEquatable<SoulFilterPlanGetExportedInfoAck>, IDeepCloneable<SoulFilterPlanGetExportedInfoAck>
{
	private static readonly MessageParser<SoulFilterPlanGetExportedInfoAck> _parser = new MessageParser<SoulFilterPlanGetExportedInfoAck>(() => new SoulFilterPlanGetExportedInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SharerFieldNumber = 2;

	private ProPlayerSimplestInfo Sharer_;

	public const int FilterPlanInfosFieldNumber = 3;

	private static readonly FieldCodec<ProSoulFilterPlanInfo> _repeated_FilterPlanInfos_codec = FieldCodec.ForMessage(26u, ProSoulFilterPlanInfo.Parser);

	private readonly RepeatedField<ProSoulFilterPlanInfo> FilterPlanInfos_ = new RepeatedField<ProSoulFilterPlanInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SoulFilterPlanGetExportedInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SoulPlanReflection.Descriptor.MessageTypes.get_Item(19);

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
	public ProPlayerSimplestInfo Sharer
	{
		get
		{
			return Sharer_;
		}
		set
		{
			Sharer_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSoulFilterPlanInfo> FilterPlanInfos => FilterPlanInfos_;

	[DebuggerNonUserCode]
	public SoulFilterPlanGetExportedInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanGetExportedInfoAck(SoulFilterPlanGetExportedInfoAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Sharer_ = ((_1.Sharer_ != null) ? _1.Sharer_.Clone() : null);
		FilterPlanInfos_ = _1.FilterPlanInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanGetExportedInfoAck Clone()
	{
		return new SoulFilterPlanGetExportedInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulFilterPlanGetExportedInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulFilterPlanGetExportedInfoAck _1)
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
		if (!object.Equals(Sharer, _1.Sharer))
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
		if (Sharer_ != null)
		{
			num ^= Sharer.GetHashCode();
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
		if (Sharer_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(Sharer);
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
		if (Sharer_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Sharer);
		}
		num += FilterPlanInfos_.CalculateSize(_repeated_FilterPlanInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulFilterPlanGetExportedInfoAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.Sharer_ != null)
		{
			if (Sharer_ == null)
			{
				Sharer_ = new ProPlayerSimplestInfo();
			}
			Sharer.MergeFrom(_1.Sharer);
		}
		FilterPlanInfos_.Add(_1.FilterPlanInfos_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				if (Sharer_ == null)
				{
					Sharer_ = new ProPlayerSimplestInfo();
				}
				_1.ReadMessage(Sharer_);
				break;
			case 26u:
				FilterPlanInfos_.AddEntriesFrom(_1, _repeated_FilterPlanInfos_codec);
				break;
			}
		}
	}
}
