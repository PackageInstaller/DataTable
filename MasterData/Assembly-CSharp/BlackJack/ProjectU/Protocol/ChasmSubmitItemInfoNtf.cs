using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChasmSubmitItemInfoNtf : IMessage<ChasmSubmitItemInfoNtf>, IMessage, IEquatable<ChasmSubmitItemInfoNtf>, IDeepCloneable<ChasmSubmitItemInfoNtf>
{
	private static readonly MessageParser<ChasmSubmitItemInfoNtf> _parser = new MessageParser<ChasmSubmitItemInfoNtf>(() => new ChasmSubmitItemInfoNtf());

	private UnknownFieldSet _unknownFields;

	public const int SubmitInfosFieldNumber = 1;

	private static readonly FieldCodec<ProChasmSubmitInfo> _repeated_SubmitInfos_codec = FieldCodec.ForMessage(10u, ProChasmSubmitInfo.Parser);

	private readonly RepeatedField<ProChasmSubmitInfo> SubmitInfos_ = new RepeatedField<ProChasmSubmitInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ChasmSubmitItemInfoNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GlobalEventReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProChasmSubmitInfo> SubmitInfos => SubmitInfos_;

	[DebuggerNonUserCode]
	public ChasmSubmitItemInfoNtf()
	{
	}

	[DebuggerNonUserCode]
	public ChasmSubmitItemInfoNtf(ChasmSubmitItemInfoNtf _1)
		: this()
	{
		SubmitInfos_ = _1.SubmitInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChasmSubmitItemInfoNtf Clone()
	{
		return new ChasmSubmitItemInfoNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ChasmSubmitItemInfoNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChasmSubmitItemInfoNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!SubmitInfos_.Equals(_1.SubmitInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= SubmitInfos_.GetHashCode();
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
		SubmitInfos_.WriteTo(_1, _repeated_SubmitInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += SubmitInfos_.CalculateSize(_repeated_SubmitInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChasmSubmitItemInfoNtf _1)
	{
		if (_1 != null)
		{
			SubmitInfos_.Add(_1.SubmitInfos_);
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
				SubmitInfos_.AddEntriesFrom(_1, _repeated_SubmitInfos_codec);
			}
		}
	}
}
