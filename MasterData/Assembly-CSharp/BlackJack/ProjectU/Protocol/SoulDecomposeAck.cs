using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulDecomposeAck : IMessage<SoulDecomposeAck>, IMessage, IEquatable<SoulDecomposeAck>, IDeepCloneable<SoulDecomposeAck>
{
	private static readonly MessageParser<SoulDecomposeAck> _parser = new MessageParser<SoulDecomposeAck>(() => new SoulDecomposeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RaritiesFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_Rarities_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> Rarities_ = new RepeatedField<int>();

	public const int IsContainDiscardFieldNumber = 3;

	private bool IsContainDiscard_;

	[DebuggerNonUserCode]
	public static MessageParser<SoulDecomposeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ComposeReflection.Descriptor.MessageTypes.get_Item(7);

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
	public RepeatedField<int> Rarities => Rarities_;

	[DebuggerNonUserCode]
	public bool IsContainDiscard
	{
		get
		{
			return IsContainDiscard_;
		}
		set
		{
			IsContainDiscard_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SoulDecomposeAck()
	{
	}

	[DebuggerNonUserCode]
	public SoulDecomposeAck(SoulDecomposeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Rarities_ = _1.Rarities_.Clone();
		IsContainDiscard_ = _1.IsContainDiscard_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulDecomposeAck Clone()
	{
		return new SoulDecomposeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulDecomposeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulDecomposeAck _1)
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
		if (!Rarities_.Equals(_1.Rarities_))
		{
			return false;
		}
		if (IsContainDiscard != _1.IsContainDiscard)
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
		num ^= Rarities_.GetHashCode();
		if (IsContainDiscard)
		{
			num ^= IsContainDiscard.GetHashCode();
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
		Rarities_.WriteTo(_1, _repeated_Rarities_codec);
		if (IsContainDiscard)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsContainDiscard);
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
		num += Rarities_.CalculateSize(_repeated_Rarities_codec);
		if (IsContainDiscard)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulDecomposeAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			Rarities_.Add(_1.Rarities_);
			if (_1.IsContainDiscard)
			{
				IsContainDiscard = _1.IsContainDiscard;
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
			case 18u:
				Rarities_.AddEntriesFrom(_1, _repeated_Rarities_codec);
				break;
			case 24u:
				IsContainDiscard = _1.ReadBool();
				break;
			}
		}
	}
}
