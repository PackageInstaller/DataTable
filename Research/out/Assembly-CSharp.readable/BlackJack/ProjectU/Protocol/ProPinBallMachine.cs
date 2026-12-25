using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPinBallMachine : IMessage<ProPinBallMachine>, IMessage, IEquatable<ProPinBallMachine>, IDeepCloneable<ProPinBallMachine>
{
	private static readonly MessageParser<ProPinBallMachine> _parser = new MessageParser<ProPinBallMachine>(() => new ProPinBallMachine());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int CurrentPoolIdFieldNumber = 2;

	private int CurrentPoolId_;

	public const int AffiliatedActivityIdFieldNumber = 3;

	private int AffiliatedActivityId_;

	public const int PrizePoolsFieldNumber = 4;

	private static readonly FieldCodec<ProMachinePrizePool> _repeated_PrizePools_codec = FieldCodec.ForMessage(34u, ProMachinePrizePool.Parser);

	private readonly RepeatedField<ProMachinePrizePool> PrizePools_ = new RepeatedField<ProMachinePrizePool>();

	[DebuggerNonUserCode]
	public static MessageParser<ProPinBallMachine> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(319);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurrentPoolId
	{
		get
		{
			return CurrentPoolId_;
		}
		set
		{
			CurrentPoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AffiliatedActivityId
	{
		get
		{
			return AffiliatedActivityId_;
		}
		set
		{
			AffiliatedActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProMachinePrizePool> PrizePools => PrizePools_;

	[DebuggerNonUserCode]
	public ProPinBallMachine()
	{
	}

	[DebuggerNonUserCode]
	public ProPinBallMachine(ProPinBallMachine p1)
		: this()
	{
		Id_ = p1.Id_;
		CurrentPoolId_ = p1.CurrentPoolId_;
		AffiliatedActivityId_ = p1.AffiliatedActivityId_;
		PrizePools_ = p1.PrizePools_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPinBallMachine Clone()
	{
		return new ProPinBallMachine(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPinBallMachine);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPinBallMachine p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (CurrentPoolId != p1.CurrentPoolId)
		{
			return false;
		}
		if (AffiliatedActivityId != p1.AffiliatedActivityId)
		{
			return false;
		}
		if (!PrizePools_.Equals(p1.PrizePools_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (CurrentPoolId != 0)
		{
			num ^= CurrentPoolId.GetHashCode();
		}
		if (AffiliatedActivityId != 0)
		{
			num ^= AffiliatedActivityId.GetHashCode();
		}
		num ^= PrizePools_.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (CurrentPoolId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CurrentPoolId);
		}
		if (AffiliatedActivityId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(AffiliatedActivityId);
		}
		PrizePools_.WriteTo(p1, _repeated_PrizePools_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (CurrentPoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrentPoolId);
		}
		if (AffiliatedActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AffiliatedActivityId);
		}
		num += PrizePools_.CalculateSize(_repeated_PrizePools_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPinBallMachine p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.CurrentPoolId != 0)
			{
				CurrentPoolId = p1.CurrentPoolId;
			}
			if (p1.AffiliatedActivityId != 0)
			{
				AffiliatedActivityId = p1.AffiliatedActivityId;
			}
			PrizePools_.Add(p1.PrizePools_);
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
				Id = p1.ReadInt32();
				break;
			case 16u:
				CurrentPoolId = p1.ReadInt32();
				break;
			case 24u:
				AffiliatedActivityId = p1.ReadInt32();
				break;
			case 34u:
				PrizePools_.AddEntriesFrom(p1, _repeated_PrizePools_codec);
				break;
			}
		}
	}
}
