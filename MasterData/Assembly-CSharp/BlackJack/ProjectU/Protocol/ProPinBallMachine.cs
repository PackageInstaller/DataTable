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
	public ProPinBallMachine(ProPinBallMachine _1)
		: this()
	{
		Id_ = _1.Id_;
		CurrentPoolId_ = _1.CurrentPoolId_;
		AffiliatedActivityId_ = _1.AffiliatedActivityId_;
		PrizePools_ = _1.PrizePools_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPinBallMachine Clone()
	{
		return new ProPinBallMachine(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPinBallMachine);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPinBallMachine _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (CurrentPoolId != _1.CurrentPoolId)
		{
			return false;
		}
		if (AffiliatedActivityId != _1.AffiliatedActivityId)
		{
			return false;
		}
		if (!PrizePools_.Equals(_1.PrizePools_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (CurrentPoolId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CurrentPoolId);
		}
		if (AffiliatedActivityId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(AffiliatedActivityId);
		}
		PrizePools_.WriteTo(_1, _repeated_PrizePools_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProPinBallMachine _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.CurrentPoolId != 0)
			{
				CurrentPoolId = _1.CurrentPoolId;
			}
			if (_1.AffiliatedActivityId != 0)
			{
				AffiliatedActivityId = _1.AffiliatedActivityId;
			}
			PrizePools_.Add(_1.PrizePools_);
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
				Id = _1.ReadInt32();
				break;
			case 16u:
				CurrentPoolId = _1.ReadInt32();
				break;
			case 24u:
				AffiliatedActivityId = _1.ReadInt32();
				break;
			case 34u:
				PrizePools_.AddEntriesFrom(_1, _repeated_PrizePools_codec);
				break;
			}
		}
	}
}
