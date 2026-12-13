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
	public SouShenPVPMatchingAck(SouShenPVPMatchingAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CardGroupId_ = _1.CardGroupId_;
		PreCardGroupId_ = _1.PreCardGroupId_;
		AlterEffectId_ = _1.AlterEffectId_;
		Status_ = _1.Status_;
		ExpectedWaiting_ = _1.ExpectedWaiting_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenPVPMatchingAck Clone()
	{
		return new SouShenPVPMatchingAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenPVPMatchingAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenPVPMatchingAck _1)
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
		if (CardGroupId != _1.CardGroupId)
		{
			return false;
		}
		if (PreCardGroupId != _1.PreCardGroupId)
		{
			return false;
		}
		if (AlterEffectId != _1.AlterEffectId)
		{
			return false;
		}
		if (Status != _1.Status)
		{
			return false;
		}
		if (ExpectedWaiting != _1.ExpectedWaiting)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (CardGroupId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CardGroupId);
		}
		if (PreCardGroupId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PreCardGroupId);
		}
		if (AlterEffectId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(AlterEffectId);
		}
		if (Status != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Status);
		}
		if (ExpectedWaiting != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ExpectedWaiting);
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
	public void MergeFrom(SouShenPVPMatchingAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.CardGroupId != 0)
			{
				CardGroupId = _1.CardGroupId;
			}
			if (_1.PreCardGroupId != 0)
			{
				PreCardGroupId = _1.PreCardGroupId;
			}
			if (_1.AlterEffectId != 0)
			{
				AlterEffectId = _1.AlterEffectId;
			}
			if (_1.Status != 0)
			{
				Status = _1.Status;
			}
			if (_1.ExpectedWaiting != 0)
			{
				ExpectedWaiting = _1.ExpectedWaiting;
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
				CardGroupId = _1.ReadInt32();
				break;
			case 24u:
				PreCardGroupId = _1.ReadInt32();
				break;
			case 32u:
				AlterEffectId = _1.ReadInt32();
				break;
			case 40u:
				Status = _1.ReadInt32();
				break;
			case 48u:
				ExpectedWaiting = _1.ReadInt32();
				break;
			}
		}
	}
}
