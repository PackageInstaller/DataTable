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
	public SouShenCardDecomposeAck(SouShenCardDecomposeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CardIds_ = p1.CardIds_.Clone();
		GetYaoChen_ = p1.GetYaoChen_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenCardDecomposeAck Clone()
	{
		return new SouShenCardDecomposeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenCardDecomposeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenCardDecomposeAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (!CardIds_.Equals(p1.CardIds_))
		{
			return false;
		}
		if (!GetYaoChen_.Equals(p1.GetYaoChen_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		CardIds_.WriteTo(p1, _repeated_CardIds_codec);
		GetYaoChen_.WriteTo(p1, _repeated_GetYaoChen_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(SouShenCardDecomposeAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			CardIds_.Add(p1.CardIds_);
			GetYaoChen_.Add(p1.GetYaoChen_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				CardIds_.AddEntriesFrom(p1, _repeated_CardIds_codec);
				break;
			case 26u:
				GetYaoChen_.AddEntriesFrom(p1, _repeated_GetYaoChen_codec);
				break;
			}
		}
	}
}
