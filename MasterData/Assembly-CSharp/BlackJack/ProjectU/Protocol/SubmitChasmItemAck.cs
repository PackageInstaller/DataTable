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
	public SubmitChasmItemAck(SubmitChasmItemAck p1)
		: this()
	{
		Result_ = p1.Result_;
		SubmitItemCout_ = p1.SubmitItemCout_;
		ChasmId_ = p1.ChasmId_;
		OutputItems_ = p1.OutputItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SubmitChasmItemAck Clone()
	{
		return new SubmitChasmItemAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SubmitChasmItemAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SubmitChasmItemAck p1)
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
		if (SubmitItemCout != p1.SubmitItemCout)
		{
			return false;
		}
		if (ChasmId != p1.ChasmId)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (SubmitItemCout != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SubmitItemCout);
		}
		OutputItems_.WriteTo(p1, _repeated_OutputItems_codec);
		if (ChasmId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ChasmId);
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
	public void MergeFrom(SubmitChasmItemAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.SubmitItemCout != 0)
			{
				SubmitItemCout = p1.SubmitItemCout;
			}
			if (p1.ChasmId != 0)
			{
				ChasmId = p1.ChasmId;
			}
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
			case 16u:
				SubmitItemCout = p1.ReadInt32();
				break;
			case 26u:
				OutputItems_.AddEntriesFrom(p1, _repeated_OutputItems_codec);
				break;
			case 32u:
				ChasmId = p1.ReadInt32();
				break;
			}
		}
	}
}
