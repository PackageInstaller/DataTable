using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SetItemPreDiscardAck : IMessage<SetItemPreDiscardAck>, IMessage, IEquatable<SetItemPreDiscardAck>, IDeepCloneable<SetItemPreDiscardAck>
{
	private static readonly MessageParser<SetItemPreDiscardAck> _parser = new MessageParser<SetItemPreDiscardAck>(() => new SetItemPreDiscardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int InstanceIdsFieldNumber = 2;

	private static readonly FieldCodec<long> _repeated_InstanceIds_codec = FieldCodec.ForInt64(18u);

	private readonly RepeatedField<long> InstanceIds_ = new RepeatedField<long>();

	public const int PreDiscardFieldNumber = 3;

	private bool PreDiscard_;

	[DebuggerNonUserCode]
	public static MessageParser<SetItemPreDiscardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(19);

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
	public RepeatedField<long> InstanceIds => InstanceIds_;

	[DebuggerNonUserCode]
	public bool PreDiscard
	{
		get
		{
			return PreDiscard_;
		}
		set
		{
			PreDiscard_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SetItemPreDiscardAck()
	{
	}

	[DebuggerNonUserCode]
	public SetItemPreDiscardAck(SetItemPreDiscardAck _1)
		: this()
	{
		Result_ = _1.Result_;
		InstanceIds_ = _1.InstanceIds_.Clone();
		PreDiscard_ = _1.PreDiscard_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SetItemPreDiscardAck Clone()
	{
		return new SetItemPreDiscardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SetItemPreDiscardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SetItemPreDiscardAck _1)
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
		if (!InstanceIds_.Equals(_1.InstanceIds_))
		{
			return false;
		}
		if (PreDiscard != _1.PreDiscard)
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
		num ^= InstanceIds_.GetHashCode();
		if (PreDiscard)
		{
			num ^= PreDiscard.GetHashCode();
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
		InstanceIds_.WriteTo(_1, _repeated_InstanceIds_codec);
		if (PreDiscard)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(PreDiscard);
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
		num += InstanceIds_.CalculateSize(_repeated_InstanceIds_codec);
		if (PreDiscard)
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
	public void MergeFrom(SetItemPreDiscardAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			InstanceIds_.Add(_1.InstanceIds_);
			if (_1.PreDiscard)
			{
				PreDiscard = _1.PreDiscard;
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
				InstanceIds_.AddEntriesFrom(_1, _repeated_InstanceIds_codec);
				break;
			case 24u:
				PreDiscard = _1.ReadBool();
				break;
			}
		}
	}
}
