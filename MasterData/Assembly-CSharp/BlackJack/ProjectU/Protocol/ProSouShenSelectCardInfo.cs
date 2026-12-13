using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSouShenSelectCardInfo : IMessage<ProSouShenSelectCardInfo>, IMessage, IEquatable<ProSouShenSelectCardInfo>, IDeepCloneable<ProSouShenSelectCardInfo>
{
	private static readonly MessageParser<ProSouShenSelectCardInfo> _parser = new MessageParser<ProSouShenSelectCardInfo>(() => new ProSouShenSelectCardInfo());

	private UnknownFieldSet _unknownFields;

	public const int CardPoolsFieldNumber = 1;

	private static readonly FieldCodec<ProSouShenCardPoolInfo> _repeated_CardPools_codec = FieldCodec.ForMessage(10u, ProSouShenCardPoolInfo.Parser);

	private readonly RepeatedField<ProSouShenCardPoolInfo> CardPools_ = new RepeatedField<ProSouShenCardPoolInfo>();

	public const int ContinuousSelectTimesWithoutRareFieldNumber = 2;

	private static readonly FieldCodec<ProDictionary> _repeated_ContinuousSelectTimesWithoutRare_codec = FieldCodec.ForMessage(18u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> ContinuousSelectTimesWithoutRare_ = new RepeatedField<ProDictionary>();

	[DebuggerNonUserCode]
	public static MessageParser<ProSouShenSelectCardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(375);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProSouShenCardPoolInfo> CardPools => CardPools_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> ContinuousSelectTimesWithoutRare => ContinuousSelectTimesWithoutRare_;

	[DebuggerNonUserCode]
	public ProSouShenSelectCardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSouShenSelectCardInfo(ProSouShenSelectCardInfo _1)
		: this()
	{
		CardPools_ = _1.CardPools_.Clone();
		ContinuousSelectTimesWithoutRare_ = _1.ContinuousSelectTimesWithoutRare_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenSelectCardInfo Clone()
	{
		return new ProSouShenSelectCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSouShenSelectCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenSelectCardInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!CardPools_.Equals(_1.CardPools_))
		{
			return false;
		}
		if (!ContinuousSelectTimesWithoutRare_.Equals(_1.ContinuousSelectTimesWithoutRare_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CardPools_.GetHashCode();
		num ^= ContinuousSelectTimesWithoutRare_.GetHashCode();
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
		CardPools_.WriteTo(_1, _repeated_CardPools_codec);
		ContinuousSelectTimesWithoutRare_.WriteTo(_1, _repeated_ContinuousSelectTimesWithoutRare_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CardPools_.CalculateSize(_repeated_CardPools_codec);
		num += ContinuousSelectTimesWithoutRare_.CalculateSize(_repeated_ContinuousSelectTimesWithoutRare_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSouShenSelectCardInfo _1)
	{
		if (_1 != null)
		{
			CardPools_.Add(_1.CardPools_);
			ContinuousSelectTimesWithoutRare_.Add(_1.ContinuousSelectTimesWithoutRare_);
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
			case 10u:
				CardPools_.AddEntriesFrom(_1, _repeated_CardPools_codec);
				break;
			case 18u:
				ContinuousSelectTimesWithoutRare_.AddEntriesFrom(_1, _repeated_ContinuousSelectTimesWithoutRare_codec);
				break;
			}
		}
	}
}
