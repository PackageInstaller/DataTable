using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SetItemPreDiscardReq : IMessage<SetItemPreDiscardReq>, IMessage, IEquatable<SetItemPreDiscardReq>, IDeepCloneable<SetItemPreDiscardReq>
{
	private static readonly MessageParser<SetItemPreDiscardReq> _parser = new MessageParser<SetItemPreDiscardReq>(() => new SetItemPreDiscardReq());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdsFieldNumber = 1;

	private static readonly FieldCodec<long> _repeated_InstanceIds_codec = FieldCodec.ForInt64(10u);

	private readonly RepeatedField<long> InstanceIds_ = new RepeatedField<long>();

	public const int PreDiscardFieldNumber = 2;

	private bool PreDiscard_;

	[DebuggerNonUserCode]
	public static MessageParser<SetItemPreDiscardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SetItemPreDiscardReq()
	{
	}

	[DebuggerNonUserCode]
	public SetItemPreDiscardReq(SetItemPreDiscardReq p1)
		: this()
	{
		InstanceIds_ = p1.InstanceIds_.Clone();
		PreDiscard_ = p1.PreDiscard_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SetItemPreDiscardReq Clone()
	{
		return new SetItemPreDiscardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SetItemPreDiscardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SetItemPreDiscardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		InstanceIds_.WriteTo(p1, _repeated_InstanceIds_codec);
		if (PreDiscard)
		{
			p1.WriteRawTag(16);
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
	public void MergeFrom(SetItemPreDiscardReq p1)
	{
		if (p1 != null)
		{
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
			case 10u:
				InstanceIds_.AddEntriesFrom(p1, _repeated_InstanceIds_codec);
				break;
			case 16u:
				PreDiscard = p1.ReadBool();
				break;
			}
		}
	}
}
