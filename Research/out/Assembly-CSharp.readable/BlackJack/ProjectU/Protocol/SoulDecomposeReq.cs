using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulDecomposeReq : IMessage<SoulDecomposeReq>, IMessage, IEquatable<SoulDecomposeReq>, IDeepCloneable<SoulDecomposeReq>
{
	private static readonly MessageParser<SoulDecomposeReq> _parser = new MessageParser<SoulDecomposeReq>(() => new SoulDecomposeReq());

	private UnknownFieldSet _unknownFields;

	public const int RaritiesFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_Rarities_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> Rarities_ = new RepeatedField<int>();

	public const int IsContainDiscardFieldNumber = 2;

	private bool IsContainDiscard_;

	[DebuggerNonUserCode]
	public static MessageParser<SoulDecomposeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ComposeReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SoulDecomposeReq()
	{
	}

	[DebuggerNonUserCode]
	public SoulDecomposeReq(SoulDecomposeReq p1)
		: this()
	{
		Rarities_ = p1.Rarities_.Clone();
		IsContainDiscard_ = p1.IsContainDiscard_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulDecomposeReq Clone()
	{
		return new SoulDecomposeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulDecomposeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulDecomposeReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!Rarities_.Equals(p1.Rarities_))
		{
			return false;
		}
		if (IsContainDiscard != p1.IsContainDiscard)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream p1)
	{
		Rarities_.WriteTo(p1, _repeated_Rarities_codec);
		if (IsContainDiscard)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsContainDiscard);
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
	public void MergeFrom(SoulDecomposeReq p1)
	{
		if (p1 != null)
		{
			Rarities_.Add(p1.Rarities_);
			if (p1.IsContainDiscard)
			{
				IsContainDiscard = p1.IsContainDiscard;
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
			case 10u:
				Rarities_.AddEntriesFrom(p1, _repeated_Rarities_codec);
				break;
			case 16u:
				IsContainDiscard = p1.ReadBool();
				break;
			}
		}
	}
}
