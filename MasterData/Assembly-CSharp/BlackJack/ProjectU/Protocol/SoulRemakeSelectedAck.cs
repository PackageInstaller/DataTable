using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulRemakeSelectedAck : IMessage<SoulRemakeSelectedAck>, IMessage, IEquatable<SoulRemakeSelectedAck>, IDeepCloneable<SoulRemakeSelectedAck>
{
	private static readonly MessageParser<SoulRemakeSelectedAck> _parser = new MessageParser<SoulRemakeSelectedAck>(() => new SoulRemakeSelectedAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SelectedSoulInsIdFieldNumber = 2;

	private long SelectedSoulInsId_;

	public const int AllProductFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_AllProduct_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> AllProduct_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SoulRemakeSelectedAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(7);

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
	public long SelectedSoulInsId
	{
		get
		{
			return SelectedSoulInsId_;
		}
		set
		{
			SelectedSoulInsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> AllProduct => AllProduct_;

	[DebuggerNonUserCode]
	public SoulRemakeSelectedAck()
	{
	}

	[DebuggerNonUserCode]
	public SoulRemakeSelectedAck(SoulRemakeSelectedAck p1)
		: this()
	{
		Result_ = p1.Result_;
		SelectedSoulInsId_ = p1.SelectedSoulInsId_;
		AllProduct_ = p1.AllProduct_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulRemakeSelectedAck Clone()
	{
		return new SoulRemakeSelectedAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulRemakeSelectedAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulRemakeSelectedAck p1)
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
		if (SelectedSoulInsId != p1.SelectedSoulInsId)
		{
			return false;
		}
		if (!AllProduct_.Equals(p1.AllProduct_))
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
		if (SelectedSoulInsId != 0L)
		{
			num ^= SelectedSoulInsId.GetHashCode();
		}
		num ^= AllProduct_.GetHashCode();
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
		if (SelectedSoulInsId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(SelectedSoulInsId);
		}
		AllProduct_.WriteTo(p1, _repeated_AllProduct_codec);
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
		if (SelectedSoulInsId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SelectedSoulInsId);
		}
		num += AllProduct_.CalculateSize(_repeated_AllProduct_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulRemakeSelectedAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.SelectedSoulInsId != 0L)
			{
				SelectedSoulInsId = p1.SelectedSoulInsId;
			}
			AllProduct_.Add(p1.AllProduct_);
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
				SelectedSoulInsId = p1.ReadInt64();
				break;
			case 26u:
				AllProduct_.AddEntriesFrom(p1, _repeated_AllProduct_codec);
				break;
			}
		}
	}
}
