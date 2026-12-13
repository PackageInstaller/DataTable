using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MountainGetNodesAck : IMessage<MountainGetNodesAck>, IMessage, IEquatable<MountainGetNodesAck>, IDeepCloneable<MountainGetNodesAck>
{
	private static readonly MessageParser<MountainGetNodesAck> _parser = new MessageParser<MountainGetNodesAck>(() => new MountainGetNodesAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int MountainIdFieldNumber = 2;

	private int MountainId_;

	public const int NextRefreshTimeFieldNumber = 3;

	private long NextRefreshTime_;

	public const int BattlesFieldNumber = 4;

	private static readonly FieldCodec<ProMountainBattleNodeInfo> _repeated_Battles_codec = FieldCodec.ForMessage(34u, ProMountainBattleNodeInfo.Parser);

	private readonly RepeatedField<ProMountainBattleNodeInfo> Battles_ = new RepeatedField<ProMountainBattleNodeInfo>();

	public const int EventsFieldNumber = 5;

	private static readonly FieldCodec<ProMountainEventNodeInfo> _repeated_Events_codec = FieldCodec.ForMessage(42u, ProMountainEventNodeInfo.Parser);

	private readonly RepeatedField<ProMountainEventNodeInfo> Events_ = new RepeatedField<ProMountainEventNodeInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<MountainGetNodesAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MountainReflection.Descriptor.MessageTypes.get_Item(1);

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
	public int MountainId
	{
		get
		{
			return MountainId_;
		}
		set
		{
			MountainId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long NextRefreshTime
	{
		get
		{
			return NextRefreshTime_;
		}
		set
		{
			NextRefreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProMountainBattleNodeInfo> Battles => Battles_;

	[DebuggerNonUserCode]
	public RepeatedField<ProMountainEventNodeInfo> Events => Events_;

	[DebuggerNonUserCode]
	public MountainGetNodesAck()
	{
	}

	[DebuggerNonUserCode]
	public MountainGetNodesAck(MountainGetNodesAck _1)
		: this()
	{
		Result_ = _1.Result_;
		MountainId_ = _1.MountainId_;
		NextRefreshTime_ = _1.NextRefreshTime_;
		Battles_ = _1.Battles_.Clone();
		Events_ = _1.Events_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MountainGetNodesAck Clone()
	{
		return new MountainGetNodesAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MountainGetNodesAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(MountainGetNodesAck _1)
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
		if (MountainId != _1.MountainId)
		{
			return false;
		}
		if (NextRefreshTime != _1.NextRefreshTime)
		{
			return false;
		}
		if (!Battles_.Equals(_1.Battles_))
		{
			return false;
		}
		if (!Events_.Equals(_1.Events_))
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
		if (MountainId != 0)
		{
			num ^= MountainId.GetHashCode();
		}
		if (NextRefreshTime != 0L)
		{
			num ^= NextRefreshTime.GetHashCode();
		}
		num ^= Battles_.GetHashCode();
		num ^= Events_.GetHashCode();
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
		if (MountainId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MountainId);
		}
		if (NextRefreshTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(NextRefreshTime);
		}
		Battles_.WriteTo(_1, _repeated_Battles_codec);
		Events_.WriteTo(_1, _repeated_Events_codec);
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
		if (MountainId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MountainId);
		}
		if (NextRefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextRefreshTime);
		}
		num += Battles_.CalculateSize(_repeated_Battles_codec);
		num += Events_.CalculateSize(_repeated_Events_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MountainGetNodesAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.MountainId != 0)
			{
				MountainId = _1.MountainId;
			}
			if (_1.NextRefreshTime != 0L)
			{
				NextRefreshTime = _1.NextRefreshTime;
			}
			Battles_.Add(_1.Battles_);
			Events_.Add(_1.Events_);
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
				MountainId = _1.ReadInt32();
				break;
			case 24u:
				NextRefreshTime = _1.ReadInt64();
				break;
			case 34u:
				Battles_.AddEntriesFrom(_1, _repeated_Battles_codec);
				break;
			case 42u:
				Events_.AddEntriesFrom(_1, _repeated_Events_codec);
				break;
			}
		}
	}
}
