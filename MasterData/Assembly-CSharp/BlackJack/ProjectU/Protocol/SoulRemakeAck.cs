using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulRemakeAck : IMessage<SoulRemakeAck>, IMessage, IEquatable<SoulRemakeAck>, IDeepCloneable<SoulRemakeAck>
{
	private static readonly MessageParser<SoulRemakeAck> _parser = new MessageParser<SoulRemakeAck>(() => new SoulRemakeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int NewSoulItemFieldNumber = 2;

	private ProBagItemInfo NewSoulItem_;

	public const int SoulMaterialInsIdsFieldNumber = 3;

	private static readonly FieldCodec<long> _repeated_SoulMaterialInsIds_codec = FieldCodec.ForInt64(26u);

	private readonly RepeatedField<long> SoulMaterialInsIds_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	public static MessageParser<SoulRemakeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(5);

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
	public ProBagItemInfo NewSoulItem
	{
		get
		{
			return NewSoulItem_;
		}
		set
		{
			NewSoulItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<long> SoulMaterialInsIds => SoulMaterialInsIds_;

	[DebuggerNonUserCode]
	public SoulRemakeAck()
	{
	}

	[DebuggerNonUserCode]
	public SoulRemakeAck(SoulRemakeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		NewSoulItem_ = ((_1.NewSoulItem_ != null) ? _1.NewSoulItem_.Clone() : null);
		SoulMaterialInsIds_ = _1.SoulMaterialInsIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulRemakeAck Clone()
	{
		return new SoulRemakeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulRemakeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulRemakeAck _1)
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
		if (!object.Equals(NewSoulItem, _1.NewSoulItem))
		{
			return false;
		}
		if (!SoulMaterialInsIds_.Equals(_1.SoulMaterialInsIds_))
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
		if (NewSoulItem_ != null)
		{
			num ^= NewSoulItem.GetHashCode();
		}
		num ^= SoulMaterialInsIds_.GetHashCode();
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
		if (NewSoulItem_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(NewSoulItem);
		}
		SoulMaterialInsIds_.WriteTo(_1, _repeated_SoulMaterialInsIds_codec);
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
		if (NewSoulItem_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NewSoulItem);
		}
		num += SoulMaterialInsIds_.CalculateSize(_repeated_SoulMaterialInsIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulRemakeAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.NewSoulItem_ != null)
		{
			if (NewSoulItem_ == null)
			{
				NewSoulItem_ = new ProBagItemInfo();
			}
			NewSoulItem.MergeFrom(_1.NewSoulItem);
		}
		SoulMaterialInsIds_.Add(_1.SoulMaterialInsIds_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 18u:
				if (NewSoulItem_ == null)
				{
					NewSoulItem_ = new ProBagItemInfo();
				}
				_1.ReadMessage(NewSoulItem_);
				break;
			case 24u:
			case 26u:
				SoulMaterialInsIds_.AddEntriesFrom(_1, _repeated_SoulMaterialInsIds_codec);
				break;
			}
		}
	}
}
