using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaPlayerForfeitNtf : IMessage<PeakArenaPlayerForfeitNtf>, IMessage, IEquatable<PeakArenaPlayerForfeitNtf>, IDeepCloneable<PeakArenaPlayerForfeitNtf>
{
	private static readonly MessageParser<PeakArenaPlayerForfeitNtf> _parser = new MessageParser<PeakArenaPlayerForfeitNtf>(() => new PeakArenaPlayerForfeitNtf());

	private UnknownFieldSet _unknownFields;

	public const int ForfeitUserIdFieldNumber = 1;

	private string ForfeitUserId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaPlayerForfeitNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(51);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string ForfeitUserId
	{
		get
		{
			return ForfeitUserId_;
		}
		set
		{
			ForfeitUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayerForfeitNtf()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayerForfeitNtf(PeakArenaPlayerForfeitNtf _1)
		: this()
	{
		ForfeitUserId_ = _1.ForfeitUserId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayerForfeitNtf Clone()
	{
		return new PeakArenaPlayerForfeitNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaPlayerForfeitNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaPlayerForfeitNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ForfeitUserId != _1.ForfeitUserId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ForfeitUserId.Length != 0)
		{
			num ^= ForfeitUserId.GetHashCode();
		}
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
		if (ForfeitUserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(ForfeitUserId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ForfeitUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ForfeitUserId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaPlayerForfeitNtf _1)
	{
		if (_1 != null)
		{
			if (_1.ForfeitUserId.Length != 0)
			{
				ForfeitUserId = _1.ForfeitUserId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				ForfeitUserId = _1.ReadString();
			}
		}
	}
}
