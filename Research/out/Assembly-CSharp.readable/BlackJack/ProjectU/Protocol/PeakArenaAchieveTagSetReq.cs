using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaAchieveTagSetReq : IMessage<PeakArenaAchieveTagSetReq>, IMessage, IEquatable<PeakArenaAchieveTagSetReq>, IDeepCloneable<PeakArenaAchieveTagSetReq>
{
	private static readonly MessageParser<PeakArenaAchieveTagSetReq> _parser = new MessageParser<PeakArenaAchieveTagSetReq>(() => new PeakArenaAchieveTagSetReq());

	private UnknownFieldSet _unknownFields;

	public const int TagIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_TagIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> TagIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaAchieveTagSetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(69);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> TagIds => TagIds_;

	[DebuggerNonUserCode]
	public PeakArenaAchieveTagSetReq()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaAchieveTagSetReq(PeakArenaAchieveTagSetReq p1)
		: this()
	{
		TagIds_ = p1.TagIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaAchieveTagSetReq Clone()
	{
		return new PeakArenaAchieveTagSetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaAchieveTagSetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaAchieveTagSetReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		num += TagIds_.CalculateSize(_repeated_TagIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaAchieveTagSetReq p1)
	{
		if (p1 != null)
		{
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
			if (num != 16 && num != 18)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				TagIds_.AddEntriesFrom(p1, _repeated_TagIds_codec);
			}
		}
	}
}
