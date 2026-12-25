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
	public SouShenCardComposeAck(SouShenCardComposeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ComposeNum_ = p1.ComposeNum_;
		GetCards_ = p1.GetCards_.Clone();
		ConsumeYaoChen_ = p1.ConsumeYaoChen_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenCardComposeAck Clone()
	{
		return new SouShenCardComposeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenCardComposeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenCardComposeAck p1)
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
		if (ComposeNum != p1.ComposeNum)
		{
			return false;
		}
		if (!GetCards_.Equals(p1.GetCards_))
		{
			return false;
		}
		if (ConsumeYaoChen != p1.ConsumeYaoChen)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (ComposeNum != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ComposeNum);
		}
		GetCards_.WriteTo(p1, _repeated_GetCards_codec);
		if (ConsumeYaoChen != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ConsumeYaoChen);
		}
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
	public void MergeFrom(SouShenCardComposeAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.ComposeNum != 0)
			{
				ComposeNum = p1.ComposeNum;
			}
			GetCards_.Add(p1.GetCards_);
			if (p1.ConsumeYaoChen != 0)
			{
				ConsumeYaoChen = p1.ConsumeYaoChen;
			}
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
				ComposeNum = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				GetCards_.AddEntriesFrom(p1, _repeated_GetCards_codec);
				break;
			case 32u:
				ConsumeYaoChen = p1.ReadInt32();
				break;
			}
		}
	}
}
