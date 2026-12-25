using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleTypeMatchingStatus : IMessage<ProBattleTypeMatchingStatus>, IMessage, IEquatable<ProBattleTypeMatchingStatus>, IDeepCloneable<ProBattleTypeMatchingStatus>
{
	private static readonly MessageParser<ProBattleTypeMatchingStatus> _parser = new MessageParser<ProBattleTypeMatchingStatus>(() => new ProBattleTypeMatchingStatus());

	private UnknownFieldSet _unknownFields;

	public const int BattleTypeFieldNumber = 1;

	private int BattleType_;

	public const int StatusFieldNumber = 2;

	private int Status_;

	public const int ExpectedWaitingFieldNumber = 3;

	private int ExpectedWaiting_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleTypeMatchingStatus> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BattleType
	{
		get
		{
			return BattleType_;
		}
		set
		{
			BattleType_ = value;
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
	public ProBattleTypeMatchingStatus()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleTypeMatchingStatus(ProBattleTypeMatchingStatus p1)
		: this()
	{
		BattleType_ = p1.BattleType_;
		Status_ = p1.Status_;
		ExpectedWaiting_ = p1.ExpectedWaiting_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleTypeMatchingStatus Clone()
	{
		return new ProBattleTypeMatchingStatus(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBattleTypeMatchingStatus);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleTypeMatchingStatus p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BattleType != p1.BattleType)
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
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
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
		if (BattleType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(BattleType);
		}
		if (Status != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Status);
		}
		if (ExpectedWaiting != 0)
		{
			p1.WriteRawTag(24);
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
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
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
	public void MergeFrom(ProBattleTypeMatchingStatus p1)
	{
		if (p1 != null)
		{
			if (p1.BattleType != 0)
			{
				BattleType = p1.BattleType;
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
				BattleType = p1.ReadInt32();
				break;
			case 16u:
				Status = p1.ReadInt32();
				break;
			case 24u:
				ExpectedWaiting = p1.ReadInt32();
				break;
			}
		}
	}
}
