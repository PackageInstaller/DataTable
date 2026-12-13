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
	public SoulRemakeSelectedAck(SoulRemakeSelectedAck _1)
		: this()
	{
		Result_ = _1.Result_;
		SelectedSoulInsId_ = _1.SelectedSoulInsId_;
		AllProduct_ = _1.AllProduct_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulRemakeSelectedAck Clone()
	{
		return new SoulRemakeSelectedAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulRemakeSelectedAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulRemakeSelectedAck _1)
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
		if (SelectedSoulInsId != _1.SelectedSoulInsId)
		{
			return false;
		}
		if (!AllProduct_.Equals(_1.AllProduct_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (SelectedSoulInsId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(SelectedSoulInsId);
		}
		AllProduct_.WriteTo(_1, _repeated_AllProduct_codec);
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
	public void MergeFrom(SoulRemakeSelectedAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.SelectedSoulInsId != 0L)
			{
				SelectedSoulInsId = _1.SelectedSoulInsId;
			}
			AllProduct_.Add(_1.AllProduct_);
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
				SelectedSoulInsId = _1.ReadInt64();
				break;
			case 26u:
				AllProduct_.AddEntriesFrom(_1, _repeated_AllProduct_codec);
				break;
			}
		}
	}
}
