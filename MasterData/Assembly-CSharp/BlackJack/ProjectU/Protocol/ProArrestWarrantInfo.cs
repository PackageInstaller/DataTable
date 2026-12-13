using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProArrestWarrantInfo : IMessage<ProArrestWarrantInfo>, IMessage, IEquatable<ProArrestWarrantInfo>, IDeepCloneable<ProArrestWarrantInfo>
{
	private static readonly MessageParser<ProArrestWarrantInfo> _parser = new MessageParser<ProArrestWarrantInfo>(() => new ProArrestWarrantInfo());

	private UnknownFieldSet _unknownFields;

	public const int HistoryGoldsFieldNumber = 1;

	private static readonly FieldCodec<ProDictionary> _repeated_HistoryGolds_codec = FieldCodec.ForMessage(10u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> HistoryGolds_ = new RepeatedField<ProDictionary>();

	[DebuggerNonUserCode]
	public static MessageParser<ProArrestWarrantInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(115);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> HistoryGolds => HistoryGolds_;

	[DebuggerNonUserCode]
	public ProArrestWarrantInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProArrestWarrantInfo(ProArrestWarrantInfo _1)
		: this()
	{
		HistoryGolds_ = _1.HistoryGolds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProArrestWarrantInfo Clone()
	{
		return new ProArrestWarrantInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProArrestWarrantInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProArrestWarrantInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!HistoryGolds_.Equals(_1.HistoryGolds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HistoryGolds_.GetHashCode();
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
		HistoryGolds_.WriteTo(_1, _repeated_HistoryGolds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += HistoryGolds_.CalculateSize(_repeated_HistoryGolds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProArrestWarrantInfo _1)
	{
		if (_1 != null)
		{
			HistoryGolds_.Add(_1.HistoryGolds_);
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
				HistoryGolds_.AddEntriesFrom(_1, _repeated_HistoryGolds_codec);
			}
		}
	}
}
