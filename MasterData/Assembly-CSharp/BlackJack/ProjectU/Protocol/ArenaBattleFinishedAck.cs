using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaBattleFinishedAck : IMessage<ArenaBattleFinishedAck>, IMessage, IEquatable<ArenaBattleFinishedAck>, IDeepCloneable<ArenaBattleFinishedAck>
{
	private static readonly MessageParser<ArenaBattleFinishedAck> _parser = new MessageParser<ArenaBattleFinishedAck>(() => new ArenaBattleFinishedAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int WinFieldNumber = 2;

	private bool Win_;

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int GotArenaPointFieldNumber = 4;

	private int GotArenaPoint_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaBattleFinishedAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(19);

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
	public bool Win
	{
		get
		{
			return Win_;
		}
		set
		{
			Win_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public int GotArenaPoint
	{
		get
		{
			return GotArenaPoint_;
		}
		set
		{
			GotArenaPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ArenaBattleFinishedAck()
	{
	}

	[DebuggerNonUserCode]
	public ArenaBattleFinishedAck(ArenaBattleFinishedAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Win_ = _1.Win_;
		Rewards_ = _1.Rewards_.Clone();
		GotArenaPoint_ = _1.GotArenaPoint_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaBattleFinishedAck Clone()
	{
		return new ArenaBattleFinishedAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaBattleFinishedAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaBattleFinishedAck _1)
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
		if (Win != _1.Win)
		{
			return false;
		}
		if (!Rewards_.Equals(_1.Rewards_))
		{
			return false;
		}
		if (GotArenaPoint != _1.GotArenaPoint)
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
		if (Win)
		{
			num ^= Win.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
		if (GotArenaPoint != 0)
		{
			num ^= GotArenaPoint.GetHashCode();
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
		if (Win)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(Win);
		}
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
		if (GotArenaPoint != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(GotArenaPoint);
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
		if (Win)
		{
			num += 2;
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (GotArenaPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GotArenaPoint);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaBattleFinishedAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.Win)
			{
				Win = _1.Win;
			}
			Rewards_.Add(_1.Rewards_);
			if (_1.GotArenaPoint != 0)
			{
				GotArenaPoint = _1.GotArenaPoint;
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
				Win = _1.ReadBool();
				break;
			case 26u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			case 32u:
				GotArenaPoint = _1.ReadInt32();
				break;
			}
		}
	}
}
