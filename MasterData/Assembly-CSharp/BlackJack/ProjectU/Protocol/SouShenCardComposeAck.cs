using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenCardComposeAck : IMessage<SouShenCardComposeAck>, IMessage, IEquatable<SouShenCardComposeAck>, IDeepCloneable<SouShenCardComposeAck>
{
	private static readonly MessageParser<SouShenCardComposeAck> _parser = new MessageParser<SouShenCardComposeAck>(() => new SouShenCardComposeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ComposeNumFieldNumber = 2;

	private int ComposeNum_;

	public const int GetCardsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_GetCards_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> GetCards_ = new RepeatedField<int>();

	public const int ConsumeYaoChenFieldNumber = 4;

	private int ConsumeYaoChen_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenCardComposeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(23);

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
	public int ComposeNum
	{
		get
		{
			return ComposeNum_;
		}
		set
		{
			ComposeNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GetCards => GetCards_;

	[DebuggerNonUserCode]
	public int ConsumeYaoChen
	{
		get
		{
			return ConsumeYaoChen_;
		}
		set
		{
			ConsumeYaoChen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenCardComposeAck()
	{
	}

	[DebuggerNonUserCode]
	public SouShenCardComposeAck(SouShenCardComposeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ComposeNum_ = _1.ComposeNum_;
		GetCards_ = _1.GetCards_.Clone();
		ConsumeYaoChen_ = _1.ConsumeYaoChen_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenCardComposeAck Clone()
	{
		return new SouShenCardComposeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenCardComposeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenCardComposeAck _1)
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
		if (ComposeNum != _1.ComposeNum)
		{
			return false;
		}
		if (!GetCards_.Equals(_1.GetCards_))
		{
			return false;
		}
		if (ConsumeYaoChen != _1.ConsumeYaoChen)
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
		if (ComposeNum != 0)
		{
			num ^= ComposeNum.GetHashCode();
		}
		num ^= GetCards_.GetHashCode();
		if (ConsumeYaoChen != 0)
		{
			num ^= ConsumeYaoChen.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (ComposeNum != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ComposeNum);
		}
		GetCards_.WriteTo(_1, _repeated_GetCards_codec);
		if (ConsumeYaoChen != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ConsumeYaoChen);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (ComposeNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ComposeNum);
		}
		num += GetCards_.CalculateSize(_repeated_GetCards_codec);
		if (ConsumeYaoChen != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConsumeYaoChen);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenCardComposeAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.ComposeNum != 0)
			{
				ComposeNum = _1.ComposeNum;
			}
			GetCards_.Add(_1.GetCards_);
			if (_1.ConsumeYaoChen != 0)
			{
				ConsumeYaoChen = _1.ConsumeYaoChen;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				ComposeNum = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				GetCards_.AddEntriesFrom(_1, _repeated_GetCards_codec);
				break;
			case 32u:
				ConsumeYaoChen = _1.ReadInt32();
				break;
			}
		}
	}
}
