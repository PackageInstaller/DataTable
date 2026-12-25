using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DecomposeAck : IMessage<DecomposeAck>, IMessage, IEquatable<DecomposeAck>, IDeepCloneable<DecomposeAck>
{
	private static readonly MessageParser<DecomposeAck> _parser = new MessageParser<DecomposeAck>(() => new DecomposeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ItemsFieldNumber = 2;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Items_codec = FieldCodec.ForMessage(18u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Items_ = new RepeatedField<ProBagItemInfo>();

	public const int OutputItemsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_OutputItems_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> OutputItems_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<DecomposeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ComposeReflection.Descriptor.MessageTypes.get_Item(1);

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
	public RepeatedField<ProBagItemInfo> Items => Items_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> OutputItems => OutputItems_;

	[DebuggerNonUserCode]
	public DecomposeAck()
	{
	}

	[DebuggerNonUserCode]
	public DecomposeAck(DecomposeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Items_ = p1.Items_.Clone();
		OutputItems_ = p1.OutputItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DecomposeAck Clone()
	{
		return new DecomposeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DecomposeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(DecomposeAck p1)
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
		if (!Items_.Equals(p1.Items_))
		{
			return false;
		}
		if (!OutputItems_.Equals(p1.OutputItems_))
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
		num ^= Items_.GetHashCode();
		num ^= OutputItems_.GetHashCode();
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
		Items_.WriteTo(p1, _repeated_Items_codec);
		OutputItems_.WriteTo(p1, _repeated_OutputItems_codec);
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
		num += Items_.CalculateSize(_repeated_Items_codec);
		num += OutputItems_.CalculateSize(_repeated_OutputItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DecomposeAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			Items_.Add(p1.Items_);
			OutputItems_.Add(p1.OutputItems_);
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
			case 18u:
				Items_.AddEntriesFrom(p1, _repeated_Items_codec);
				break;
			case 26u:
				OutputItems_.AddEntriesFrom(p1, _repeated_OutputItems_codec);
				break;
			}
		}
	}
}
