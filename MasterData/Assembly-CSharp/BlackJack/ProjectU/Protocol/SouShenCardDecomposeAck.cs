using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenCardDecomposeAck : IMessage<SouShenCardDecomposeAck>, IMessage, IEquatable<SouShenCardDecomposeAck>, IDeepCloneable<SouShenCardDecomposeAck>
{
	private static readonly MessageParser<SouShenCardDecomposeAck> _parser = new MessageParser<SouShenCardDecomposeAck>(() => new SouShenCardDecomposeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CardIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_CardIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> CardIds_ = new RepeatedField<int>();

	public const int GetYaoChenFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_GetYaoChen_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> GetYaoChen_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SouShenCardDecomposeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(25);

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
	public RepeatedField<int> CardIds => CardIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> GetYaoChen => GetYaoChen_;

	[DebuggerNonUserCode]
	public SouShenCardDecomposeAck()
	{
	}

	[DebuggerNonUserCode]
	public SouShenCardDecomposeAck(SouShenCardDecomposeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CardIds_ = _1.CardIds_.Clone();
		GetYaoChen_ = _1.GetYaoChen_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenCardDecomposeAck Clone()
	{
		return new SouShenCardDecomposeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenCardDecomposeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenCardDecomposeAck _1)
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
		if (!CardIds_.Equals(_1.CardIds_))
		{
			return false;
		}
		if (!GetYaoChen_.Equals(_1.GetYaoChen_))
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
		num ^= CardIds_.GetHashCode();
		num ^= GetYaoChen_.GetHashCode();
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
		CardIds_.WriteTo(_1, _repeated_CardIds_codec);
		GetYaoChen_.WriteTo(_1, _repeated_GetYaoChen_codec);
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
		num += CardIds_.CalculateSize(_repeated_CardIds_codec);
		num += GetYaoChen_.CalculateSize(_repeated_GetYaoChen_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenCardDecomposeAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			CardIds_.Add(_1.CardIds_);
			GetYaoChen_.Add(_1.GetYaoChen_);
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
			case 16u:
			case 18u:
				CardIds_.AddEntriesFrom(_1, _repeated_CardIds_codec);
				break;
			case 26u:
				GetYaoChen_.AddEntriesFrom(_1, _repeated_GetYaoChen_codec);
				break;
			}
		}
	}
}
