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
	public ProArrestWarrantInfo(ProArrestWarrantInfo p1)
		: this()
	{
		HistoryGolds_ = p1.HistoryGolds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProArrestWarrantInfo Clone()
	{
		return new ProArrestWarrantInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProArrestWarrantInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProArrestWarrantInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!HistoryGolds_.Equals(p1.HistoryGolds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		HistoryGolds_.WriteTo(p1, _repeated_HistoryGolds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProArrestWarrantInfo p1)
	{
		if (p1 != null)
		{
			HistoryGolds_.Add(p1.HistoryGolds_);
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
				HistoryGolds_.AddEntriesFrom(p1, _repeated_HistoryGolds_codec);
			}
		}
	}
}
