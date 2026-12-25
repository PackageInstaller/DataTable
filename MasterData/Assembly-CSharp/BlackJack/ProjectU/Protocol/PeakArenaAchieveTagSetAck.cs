using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaAchieveTagSetAck : IMessage<PeakArenaAchieveTagSetAck>, IMessage, IEquatable<PeakArenaAchieveTagSetAck>, IDeepCloneable<PeakArenaAchieveTagSetAck>
{
	private static readonly MessageParser<PeakArenaAchieveTagSetAck> _parser = new MessageParser<PeakArenaAchieveTagSetAck>(() => new PeakArenaAchieveTagSetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TagIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_TagIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> TagIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaAchieveTagSetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(70);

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
	public RepeatedField<int> TagIds => TagIds_;

	[DebuggerNonUserCode]
	public PeakArenaAchieveTagSetAck()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaAchieveTagSetAck(PeakArenaAchieveTagSetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		TagIds_ = p1.TagIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaAchieveTagSetAck Clone()
	{
		return new PeakArenaAchieveTagSetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaAchieveTagSetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaAchieveTagSetAck p1)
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
		if (!TagIds_.Equals(p1.TagIds_))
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
		num ^= TagIds_.GetHashCode();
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
		TagIds_.WriteTo(p1, _repeated_TagIds_codec);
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
		num += TagIds_.CalculateSize(_repeated_TagIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaAchieveTagSetAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			TagIds_.Add(p1.TagIds_);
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
			case 16u:
			case 18u:
				TagIds_.AddEntriesFrom(p1, _repeated_TagIds_codec);
				break;
			}
		}
	}
}
