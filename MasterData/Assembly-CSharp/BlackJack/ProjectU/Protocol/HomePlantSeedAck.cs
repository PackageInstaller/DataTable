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
	public HomePlantSeedAck(HomePlantSeedAck p1)
		: this()
	{
		Result_ = p1.Result_;
		PlantInfo_ = ((p1.PlantInfo_ != null) ? p1.PlantInfo_.Clone() : null);
		Events_ = p1.Events_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomePlantSeedAck Clone()
	{
		return new HomePlantSeedAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HomePlantSeedAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomePlantSeedAck p1)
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
		if (!object.Equals(PlantInfo, p1.PlantInfo))
		{
			return false;
		}
		if (!Events_.Equals(p1.Events_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (PlantInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(PlantInfo);
		}
		Events_.WriteTo(p1, _repeated_Events_codec);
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
	public void MergeFrom(HomePlantSeedAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.PlantInfo_ != null)
		{
			if (PlantInfo_ == null)
			{
				PlantInfo_ = new ProHomePlantInfo();
			}
			PlantInfo.MergeFrom(p1.PlantInfo);
		}
		Events_.Add(p1.Events_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				if (PlantInfo_ == null)
				{
					PlantInfo_ = new ProHomePlantInfo();
				}
				p1.ReadMessage(PlantInfo_);
				break;
			case 26u:
				Events_.AddEntriesFrom(p1, _repeated_Events_codec);
				break;
			}
		}
	}
}
