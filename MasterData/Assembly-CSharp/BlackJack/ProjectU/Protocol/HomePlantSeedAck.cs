using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomePlantSeedAck : IMessage<HomePlantSeedAck>, IMessage, IEquatable<HomePlantSeedAck>, IDeepCloneable<HomePlantSeedAck>
{
	private static readonly MessageParser<HomePlantSeedAck> _parser = new MessageParser<HomePlantSeedAck>(() => new HomePlantSeedAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PlantInfoFieldNumber = 2;

	private ProHomePlantInfo PlantInfo_;

	public const int EventsFieldNumber = 3;

	private static readonly FieldCodec<ProHomePlantSeedEventInfo> _repeated_Events_codec = FieldCodec.ForMessage(26u, ProHomePlantSeedEventInfo.Parser);

	private readonly RepeatedField<ProHomePlantSeedEventInfo> Events_ = new RepeatedField<ProHomePlantSeedEventInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<HomePlantSeedAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(17);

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
	public ProHomePlantInfo PlantInfo
	{
		get
		{
			return PlantInfo_;
		}
		set
		{
			PlantInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProHomePlantSeedEventInfo> Events => Events_;

	[DebuggerNonUserCode]
	public HomePlantSeedAck()
	{
	}

	[DebuggerNonUserCode]
	public HomePlantSeedAck(HomePlantSeedAck _1)
		: this()
	{
		Result_ = _1.Result_;
		PlantInfo_ = ((_1.PlantInfo_ != null) ? _1.PlantInfo_.Clone() : null);
		Events_ = _1.Events_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomePlantSeedAck Clone()
	{
		return new HomePlantSeedAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HomePlantSeedAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomePlantSeedAck _1)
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
		if (!object.Equals(PlantInfo, _1.PlantInfo))
		{
			return false;
		}
		if (!Events_.Equals(_1.Events_))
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
		if (PlantInfo_ != null)
		{
			num ^= PlantInfo.GetHashCode();
		}
		num ^= Events_.GetHashCode();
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
		if (PlantInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(PlantInfo);
		}
		Events_.WriteTo(_1, _repeated_Events_codec);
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
		if (PlantInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PlantInfo);
		}
		num += Events_.CalculateSize(_repeated_Events_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomePlantSeedAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.PlantInfo_ != null)
		{
			if (PlantInfo_ == null)
			{
				PlantInfo_ = new ProHomePlantInfo();
			}
			PlantInfo.MergeFrom(_1.PlantInfo);
		}
		Events_.Add(_1.Events_);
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
				if (PlantInfo_ == null)
				{
					PlantInfo_ = new ProHomePlantInfo();
				}
				_1.ReadMessage(PlantInfo_);
				break;
			case 26u:
				Events_.AddEntriesFrom(_1, _repeated_Events_codec);
				break;
			}
		}
	}
}
