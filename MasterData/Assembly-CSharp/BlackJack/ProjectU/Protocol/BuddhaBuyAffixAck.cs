using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BuddhaBuyAffixAck : IMessage<BuddhaBuyAffixAck>, IMessage, IEquatable<BuddhaBuyAffixAck>, IDeepCloneable<BuddhaBuyAffixAck>
{
	private static readonly MessageParser<BuddhaBuyAffixAck> _parser = new MessageParser<BuddhaBuyAffixAck>(() => new BuddhaBuyAffixAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int BuddhaIdFieldNumber = 2;

	private int BuddhaId_;

	public const int AffixIdFieldNumber = 3;

	private int AffixId_;

	[DebuggerNonUserCode]
	public static MessageParser<BuddhaBuyAffixAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BuddhaReflection.Descriptor.MessageTypes.get_Item(5);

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
	public int BuddhaId
	{
		get
		{
			return BuddhaId_;
		}
		set
		{
			BuddhaId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AffixId
	{
		get
		{
			return AffixId_;
		}
		set
		{
			AffixId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BuddhaBuyAffixAck()
	{
	}

	[DebuggerNonUserCode]
	public BuddhaBuyAffixAck(BuddhaBuyAffixAck _1)
		: this()
	{
		Result_ = _1.Result_;
		BuddhaId_ = _1.BuddhaId_;
		AffixId_ = _1.AffixId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BuddhaBuyAffixAck Clone()
	{
		return new BuddhaBuyAffixAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BuddhaBuyAffixAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BuddhaBuyAffixAck _1)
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
		if (BuddhaId != _1.BuddhaId)
		{
			return false;
		}
		if (AffixId != _1.AffixId)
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
		if (BuddhaId != 0)
		{
			num ^= BuddhaId.GetHashCode();
		}
		if (AffixId != 0)
		{
			num ^= AffixId.GetHashCode();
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
		if (BuddhaId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BuddhaId);
		}
		if (AffixId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(AffixId);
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
		if (BuddhaId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuddhaId);
		}
		if (AffixId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AffixId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BuddhaBuyAffixAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.BuddhaId != 0)
			{
				BuddhaId = _1.BuddhaId;
			}
			if (_1.AffixId != 0)
			{
				AffixId = _1.AffixId;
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
				BuddhaId = _1.ReadInt32();
				break;
			case 24u:
				AffixId = _1.ReadInt32();
				break;
			}
		}
	}
}
