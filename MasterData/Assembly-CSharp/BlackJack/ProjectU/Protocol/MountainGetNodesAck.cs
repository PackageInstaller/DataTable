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
	public MountainGetNodesAck(MountainGetNodesAck p1)
		: this()
	{
		Result_ = p1.Result_;
		MountainId_ = p1.MountainId_;
		NextRefreshTime_ = p1.NextRefreshTime_;
		Battles_ = p1.Battles_.Clone();
		Events_ = p1.Events_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MountainGetNodesAck Clone()
	{
		return new MountainGetNodesAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MountainGetNodesAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(MountainGetNodesAck p1)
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
		if (MountainId != p1.MountainId)
		{
			return false;
		}
		if (NextRefreshTime != p1.NextRefreshTime)
		{
			return false;
		}
		if (!Battles_.Equals(p1.Battles_))
		{
			return false;
		}
		if (!Events_.Equals(p1.Events_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (MountainId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MountainId);
		}
		if (NextRefreshTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(NextRefreshTime);
		}
		Battles_.WriteTo(p1, _repeated_Battles_codec);
		Events_.WriteTo(p1, _repeated_Events_codec);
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
	public void MergeFrom(MountainGetNodesAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.MountainId != 0)
			{
				MountainId = p1.MountainId;
			}
			if (p1.NextRefreshTime != 0L)
			{
				NextRefreshTime = p1.NextRefreshTime;
			}
			Battles_.Add(p1.Battles_);
			Events_.Add(p1.Events_);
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
				MountainId = p1.ReadInt32();
				break;
			case 24u:
				NextRefreshTime = p1.ReadInt64();
				break;
			case 34u:
				Battles_.AddEntriesFrom(p1, _repeated_Battles_codec);
				break;
			case 42u:
				Events_.AddEntriesFrom(p1, _repeated_Events_codec);
				break;
			}
		}
	}
}
