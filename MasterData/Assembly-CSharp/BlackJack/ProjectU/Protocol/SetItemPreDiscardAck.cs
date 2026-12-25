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
	public SetItemPreDiscardAck(SetItemPreDiscardAck p1)
		: this()
	{
		Result_ = p1.Result_;
		InstanceIds_ = p1.InstanceIds_.Clone();
		PreDiscard_ = p1.PreDiscard_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SetItemPreDiscardAck Clone()
	{
		return new SetItemPreDiscardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SetItemPreDiscardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SetItemPreDiscardAck p1)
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
		if (!InstanceIds_.Equals(p1.InstanceIds_))
		{
			return false;
		}
		if (PreDiscard != p1.PreDiscard)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		InstanceIds_.WriteTo(p1, _repeated_InstanceIds_codec);
		if (PreDiscard)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(PreDiscard);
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
	public void MergeFrom(SetItemPreDiscardAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			InstanceIds_.Add(p1.InstanceIds_);
			if (p1.PreDiscard)
			{
				PreDiscard = p1.PreDiscard;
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
			case 18u:
				InstanceIds_.AddEntriesFrom(p1, _repeated_InstanceIds_codec);
				break;
			case 24u:
				PreDiscard = p1.ReadBool();
				break;
			}
		}
	}
}
