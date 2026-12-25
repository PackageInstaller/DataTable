using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaPublicBoxCharacterInfosReq : IMessage<PeakArenaPublicBoxCharacterInfosReq>, IMessage, IEquatable<PeakArenaPublicBoxCharacterInfosReq>, IDeepCloneable<PeakArenaPublicBoxCharacterInfosReq>
{
	private static readonly MessageParser<PeakArenaPublicBoxCharacterInfosReq> _parser = new MessageParser<PeakArenaPublicBoxCharacterInfosReq>(() => new PeakArenaPublicBoxCharacterInfosReq());

	private UnknownFieldSet _unknownFields;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaPublicBoxCharacterInfosReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(33);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public PeakArenaPublicBoxCharacterInfosReq()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaPublicBoxCharacterInfosReq(PeakArenaPublicBoxCharacterInfosReq p1)
		: this()
	{
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaPublicBoxCharacterInfosReq Clone()
	{
		return new PeakArenaPublicBoxCharacterInfosReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaPublicBoxCharacterInfosReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaPublicBoxCharacterInfosReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaPublicBoxCharacterInfosReq p1)
	{
		if (p1 != null)
		{
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		while (p1.ReadTag() != 0)
		{
			_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
		}
	}
}
