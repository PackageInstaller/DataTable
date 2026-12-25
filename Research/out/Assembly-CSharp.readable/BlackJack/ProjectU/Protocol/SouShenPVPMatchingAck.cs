using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenPVPMatchingAck : IMessage<SouShenPVPMatchingAck>, IMessage, IEquatable<SouShenPVPMatchingAck>, IDeepCloneable<SouShenPVPMatchingAck>
{
	private static readonly MessageParser<SouShenPVPMatchingAck> _parser = new MessageParser<SouShenPVPMatchingAck>(() => new SouShenPVPMatchingAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CardGroupIdFieldNumber = 2;

	private int CardGroupId_;

	public const int PreCardGroupIdFieldNumber = 3;

	private int PreCardGroupId_;

	public const int AlterEffectIdFieldNumber = 4;

	private int AlterEffectId_;

	public const int StatusFieldNumber = 5;

	private int Status_;

	public const int ExpectedWaitingFieldNumber = 6;

	private int ExpectedWaiting_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenPVPMatchingAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(59);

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
	public int CardGroupId
	{
		get
		{
			return CardGroupId_;
		}
		set
		{
			CardGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PreCardGroupId
	{
		get
		{
			return PreCardGroupId_;
		}
		set
		{
			PreCardGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AlterEffectId
	{
		get
		{
			return AlterEffectId_;
		}
		set
		{
			AlterEffectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Status
	{
		get
		{
			return Status_;
		}
		set
		{
			Status_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExpectedWaiting
	{
		get
		{
			return ExpectedWaiting_;
		}
		set
		{
			ExpectedWaiting_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenPVPMatchingAck()
	{
	}

	[DebuggerNonUserCode]
	public SouShenPVPMatchingAck(SouShenPVPMatchingAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CardGroupId_ = p1.CardGroupId_;
		PreCardGroupId_ = p1.PreCardGroupId_;
		AlterEffectId_ = p1.AlterEffectId_;
		Status_ = p1.Status_;
		ExpectedWaiting_ = p1.ExpectedWaiting_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenPVPMatchingAck Clone()
	{
		return new SouShenPVPMatchingAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenPVPMatchingAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenPVPMatchingAck p1)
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
		if (CardGroupId != p1.CardGroupId)
		{
			return false;
		}
		if (PreCardGroupId != p1.PreCardGroupId)
		{
			return false;
		}
		if (AlterEffectId != p1.AlterEffectId)
		{
			return false;
		}
		if (Status != p1.Status)
		{
			return false;
		}
		if (ExpectedWaiting != p1.ExpectedWaiting)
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
		if (CardGroupId != 0)
		{
			num ^= CardGroupId.GetHashCode();
		}
		if (PreCardGroupId != 0)
		{
			num ^= PreCardGroupId.GetHashCode();
		}
		if (AlterEffectId != 0)
		{
			num ^= AlterEffectId.GetHashCode();
		}
		if (Status != 0)
		{
			num ^= Status.GetHashCode();
		}
		if (ExpectedWaiting != 0)
		{
			num ^= ExpectedWaiting.GetHashCode();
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
		if (CardGroupId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CardGroupId);
		}
		if (PreCardGroupId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PreCardGroupId);
		}
		if (AlterEffectId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(AlterEffectId);
		}
		if (Status != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Status);
		}
		if (ExpectedWaiting != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ExpectedWaiting);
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
		if (CardGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardGroupId);
		}
		if (PreCardGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreCardGroupId);
		}
		if (AlterEffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AlterEffectId);
		}
		if (Status != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Status);
		}
		if (ExpectedWaiting != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExpectedWaiting);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenPVPMatchingAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.CardGroupId != 0)
			{
				CardGroupId = p1.CardGroupId;
			}
			if (p1.PreCardGroupId != 0)
			{
				PreCardGroupId = p1.PreCardGroupId;
			}
			if (p1.AlterEffectId != 0)
			{
				AlterEffectId = p1.AlterEffectId;
			}
			if (p1.Status != 0)
			{
				Status = p1.Status;
			}
			if (p1.ExpectedWaiting != 0)
			{
				ExpectedWaiting = p1.ExpectedWaiting;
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
				CardGroupId = p1.ReadInt32();
				break;
			case 24u:
				PreCardGroupId = p1.ReadInt32();
				break;
			case 32u:
				AlterEffectId = p1.ReadInt32();
				break;
			case 40u:
				Status = p1.ReadInt32();
				break;
			case 48u:
				ExpectedWaiting = p1.ReadInt32();
				break;
			}
		}
	}
}
