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
	public BuddhaBuyAffixAck(BuddhaBuyAffixAck p1)
		: this()
	{
		Result_ = p1.Result_;
		BuddhaId_ = p1.BuddhaId_;
		AffixId_ = p1.AffixId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BuddhaBuyAffixAck Clone()
	{
		return new BuddhaBuyAffixAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BuddhaBuyAffixAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BuddhaBuyAffixAck p1)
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
		if (BuddhaId != p1.BuddhaId)
		{
			return false;
		}
		if (AffixId != p1.AffixId)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (BuddhaId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BuddhaId);
		}
		if (AffixId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(AffixId);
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
	public void MergeFrom(BuddhaBuyAffixAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.BuddhaId != 0)
			{
				BuddhaId = p1.BuddhaId;
			}
			if (p1.AffixId != 0)
			{
				AffixId = p1.AffixId;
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
				BuddhaId = p1.ReadInt32();
				break;
			case 24u:
				AffixId = p1.ReadInt32();
				break;
			}
		}
	}
}
