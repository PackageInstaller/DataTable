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
	public ArenaBattleFinishedAck(ArenaBattleFinishedAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Win_ = p1.Win_;
		Rewards_ = p1.Rewards_.Clone();
		GotArenaPoint_ = p1.GotArenaPoint_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaBattleFinishedAck Clone()
	{
		return new ArenaBattleFinishedAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaBattleFinishedAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaBattleFinishedAck p1)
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
		if (Win != p1.Win)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
		{
			return false;
		}
		if (GotArenaPoint != p1.GotArenaPoint)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (Win)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(Win);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		if (GotArenaPoint != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(GotArenaPoint);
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
	public void MergeFrom(ArenaBattleFinishedAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.Win)
			{
				Win = p1.Win;
			}
			Rewards_.Add(p1.Rewards_);
			if (p1.GotArenaPoint != 0)
			{
				GotArenaPoint = p1.GotArenaPoint;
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
				Win = p1.ReadBool();
				break;
			case 26u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			case 32u:
				GotArenaPoint = p1.ReadInt32();
				break;
			}
		}
	}
}
