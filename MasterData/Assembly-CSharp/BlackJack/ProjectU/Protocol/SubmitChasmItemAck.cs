using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SubmitChasmItemAck : IMessage<SubmitChasmItemAck>, IMessage, IEquatable<SubmitChasmItemAck>, IDeepCloneable<SubmitChasmItemAck>
{
	private static readonly MessageParser<SubmitChasmItemAck> _parser = new MessageParser<SubmitChasmItemAck>(() => new SubmitChasmItemAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SubmitItemCoutFieldNumber = 2;

	private int SubmitItemCout_;

	public const int ChasmIdFieldNumber = 4;

	private int ChasmId_;

	public const int OutputItemsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_OutputItems_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> OutputItems_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SubmitChasmItemAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GlobalEventReflection.Descriptor.MessageTypes.get_Item(9);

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
	public int SubmitItemCout
	{
		get
		{
			return SubmitItemCout_;
		}
		set
		{
			SubmitItemCout_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChasmId
	{
		get
		{
			return ChasmId_;
		}
		set
		{
			ChasmId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> OutputItems => OutputItems_;

	[DebuggerNonUserCode]
	public SubmitChasmItemAck()
	{
	}

	[DebuggerNonUserCode]
	public SubmitChasmItemAck(SubmitChasmItemAck _1)
		: this()
	{
		Result_ = _1.Result_;
		SubmitItemCout_ = _1.SubmitItemCout_;
		ChasmId_ = _1.ChasmId_;
		OutputItems_ = _1.OutputItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SubmitChasmItemAck Clone()
	{
		return new SubmitChasmItemAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SubmitChasmItemAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SubmitChasmItemAck _1)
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
		if (SubmitItemCout != _1.SubmitItemCout)
		{
			return false;
		}
		if (ChasmId != _1.ChasmId)
		{
			return false;
		}
		if (!OutputItems_.Equals(_1.OutputItems_))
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
		if (SubmitItemCout != 0)
		{
			num ^= SubmitItemCout.GetHashCode();
		}
		if (ChasmId != 0)
		{
			num ^= ChasmId.GetHashCode();
		}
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (SubmitItemCout != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SubmitItemCout);
		}
		OutputItems_.WriteTo(_1, _repeated_OutputItems_codec);
		if (ChasmId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ChasmId);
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
		if (SubmitItemCout != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubmitItemCout);
		}
		if (ChasmId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChasmId);
		}
		num += OutputItems_.CalculateSize(_repeated_OutputItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SubmitChasmItemAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.SubmitItemCout != 0)
			{
				SubmitItemCout = _1.SubmitItemCout;
			}
			if (_1.ChasmId != 0)
			{
				ChasmId = _1.ChasmId;
			}
			OutputItems_.Add(_1.OutputItems_);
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
				SubmitItemCout = _1.ReadInt32();
				break;
			case 26u:
				OutputItems_.AddEntriesFrom(_1, _repeated_OutputItems_codec);
				break;
			case 32u:
				ChasmId = _1.ReadInt32();
				break;
			}
		}
	}
}
