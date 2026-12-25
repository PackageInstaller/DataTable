using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaPublicBoxRefreshNtf : IMessage<PeakArenaPublicBoxRefreshNtf>, IMessage, IEquatable<PeakArenaPublicBoxRefreshNtf>, IDeepCloneable<PeakArenaPublicBoxRefreshNtf>
{
	private static readonly MessageParser<PeakArenaPublicBoxRefreshNtf> _parser = new MessageParser<PeakArenaPublicBoxRefreshNtf>(() => new PeakArenaPublicBoxRefreshNtf());

	private UnknownFieldSet _unknownFields;

	public const int PublicBoxCharacterInfosFieldNumber = 1;

	private static readonly FieldCodec<ProPeakArenaSelectedPublicBoxCharacterInfo> _repeated_PublicBoxCharacterInfos_codec = FieldCodec.ForMessage(10u, ProPeakArenaSelectedPublicBoxCharacterInfo.Parser);

	private readonly RepeatedField<ProPeakArenaSelectedPublicBoxCharacterInfo> PublicBoxCharacterInfos_ = new RepeatedField<ProPeakArenaSelectedPublicBoxCharacterInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaPublicBoxRefreshNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(42);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProPeakArenaSelectedPublicBoxCharacterInfo> PublicBoxCharacterInfos => PublicBoxCharacterInfos_;

	[DebuggerNonUserCode]
	public PeakArenaPublicBoxRefreshNtf()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaPublicBoxRefreshNtf(PeakArenaPublicBoxRefreshNtf p1)
		: this()
	{
		PublicBoxCharacterInfos_ = p1.PublicBoxCharacterInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaPublicBoxRefreshNtf Clone()
	{
		return new PeakArenaPublicBoxRefreshNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaPublicBoxRefreshNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaPublicBoxRefreshNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!PublicBoxCharacterInfos_.Equals(p1.PublicBoxCharacterInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream p1)
	{
		PublicBoxCharacterInfos_.WriteTo(p1, _repeated_PublicBoxCharacterInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += PublicBoxCharacterInfos_.CalculateSize(_repeated_PublicBoxCharacterInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaPublicBoxRefreshNtf p1)
	{
		if (p1 != null)
		{
			PublicBoxCharacterInfos_.Add(p1.PublicBoxCharacterInfos_);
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
				PublicBoxCharacterInfos_.AddEntriesFrom(p1, _repeated_PublicBoxCharacterInfos_codec);
			}
		}
	}
}
