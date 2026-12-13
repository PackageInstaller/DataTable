using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FengShenIntoNextDayAck : IMessage<FengShenIntoNextDayAck>, IMessage, IEquatable<FengShenIntoNextDayAck>, IDeepCloneable<FengShenIntoNextDayAck>
{
	private static readonly MessageParser<FengShenIntoNextDayAck> _parser = new MessageParser<FengShenIntoNextDayAck>(() => new FengShenIntoNextDayAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TrainingInfoFieldNumber = 2;

	private ProFengShenTrainingInfo TrainingInfo_;

	public const int MapEventInfosFieldNumber = 3;

	private static readonly FieldCodec<ProFengShenMapEventInfo> _repeated_MapEventInfos_codec = FieldCodec.ForMessage(26u, ProFengShenMapEventInfo.Parser);

	private readonly RepeatedField<ProFengShenMapEventInfo> MapEventInfos_ = new RepeatedField<ProFengShenMapEventInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<FengShenIntoNextDayAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FengShenReflection.Descriptor.MessageTypes.get_Item(24);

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
	public ProFengShenTrainingInfo TrainingInfo
	{
		get
		{
			return TrainingInfo_;
		}
		set
		{
			TrainingInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProFengShenMapEventInfo> MapEventInfos => MapEventInfos_;

	[DebuggerNonUserCode]
	public FengShenIntoNextDayAck()
	{
	}

	[DebuggerNonUserCode]
	public FengShenIntoNextDayAck(FengShenIntoNextDayAck _1)
		: this()
	{
		Result_ = _1.Result_;
		TrainingInfo_ = ((_1.TrainingInfo_ != null) ? _1.TrainingInfo_.Clone() : null);
		MapEventInfos_ = _1.MapEventInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenIntoNextDayAck Clone()
	{
		return new FengShenIntoNextDayAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FengShenIntoNextDayAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenIntoNextDayAck _1)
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
		if (!object.Equals(TrainingInfo, _1.TrainingInfo))
		{
			return false;
		}
		if (!MapEventInfos_.Equals(_1.MapEventInfos_))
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
		if (TrainingInfo_ != null)
		{
			num ^= TrainingInfo.GetHashCode();
		}
		num ^= MapEventInfos_.GetHashCode();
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
		if (TrainingInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(TrainingInfo);
		}
		MapEventInfos_.WriteTo(_1, _repeated_MapEventInfos_codec);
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
		if (TrainingInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TrainingInfo);
		}
		num += MapEventInfos_.CalculateSize(_repeated_MapEventInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FengShenIntoNextDayAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.TrainingInfo_ != null)
		{
			if (TrainingInfo_ == null)
			{
				TrainingInfo_ = new ProFengShenTrainingInfo();
			}
			TrainingInfo.MergeFrom(_1.TrainingInfo);
		}
		MapEventInfos_.Add(_1.MapEventInfos_);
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
				if (TrainingInfo_ == null)
				{
					TrainingInfo_ = new ProFengShenTrainingInfo();
				}
				_1.ReadMessage(TrainingInfo_);
				break;
			case 26u:
				MapEventInfos_.AddEntriesFrom(_1, _repeated_MapEventInfos_codec);
				break;
			}
		}
	}
}
