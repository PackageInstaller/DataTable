using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaPublicBoxCharacterInfosAck : IMessage<PeakArenaPublicBoxCharacterInfosAck>, IMessage, IEquatable<PeakArenaPublicBoxCharacterInfosAck>, IDeepCloneable<PeakArenaPublicBoxCharacterInfosAck>
{
	private static readonly MessageParser<PeakArenaPublicBoxCharacterInfosAck> _parser = new MessageParser<PeakArenaPublicBoxCharacterInfosAck>(() => new PeakArenaPublicBoxCharacterInfosAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PublicBoxCharacterInfosFieldNumber = 2;

	private static readonly FieldCodec<ProPeakArenaPublicBoxCharacterInfo> _repeated_PublicBoxCharacterInfos_codec = FieldCodec.ForMessage(18u, ProPeakArenaPublicBoxCharacterInfo.Parser);

	private readonly RepeatedField<ProPeakArenaPublicBoxCharacterInfo> PublicBoxCharacterInfos_ = new RepeatedField<ProPeakArenaPublicBoxCharacterInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaPublicBoxCharacterInfosAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(35);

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
	public RepeatedField<ProPeakArenaPublicBoxCharacterInfo> PublicBoxCharacterInfos => PublicBoxCharacterInfos_;

	[DebuggerNonUserCode]
	public PeakArenaPublicBoxCharacterInfosAck()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaPublicBoxCharacterInfosAck(PeakArenaPublicBoxCharacterInfosAck _1)
		: this()
	{
		Result_ = _1.Result_;
		PublicBoxCharacterInfos_ = _1.PublicBoxCharacterInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaPublicBoxCharacterInfosAck Clone()
	{
		return new PeakArenaPublicBoxCharacterInfosAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaPublicBoxCharacterInfosAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaPublicBoxCharacterInfosAck _1)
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
		if (!PublicBoxCharacterInfos_.Equals(_1.PublicBoxCharacterInfos_))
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
		num ^= PublicBoxCharacterInfos_.GetHashCode();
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
		PublicBoxCharacterInfos_.WriteTo(_1, _repeated_PublicBoxCharacterInfos_codec);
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
		num += PublicBoxCharacterInfos_.CalculateSize(_repeated_PublicBoxCharacterInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaPublicBoxCharacterInfosAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			PublicBoxCharacterInfos_.Add(_1.PublicBoxCharacterInfos_);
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
				PublicBoxCharacterInfos_.AddEntriesFrom(_1, _repeated_PublicBoxCharacterInfos_codec);
				break;
			}
		}
	}
}
