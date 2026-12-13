using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSimulationGameTuneTitleInfo : IMessage<ProSimulationGameTuneTitleInfo>, IMessage, IEquatable<ProSimulationGameTuneTitleInfo>, IDeepCloneable<ProSimulationGameTuneTitleInfo>
{
	private static readonly MessageParser<ProSimulationGameTuneTitleInfo> _parser = new MessageParser<ProSimulationGameTuneTitleInfo>(() => new ProSimulationGameTuneTitleInfo());

	private UnknownFieldSet _unknownFields;

	public const int TuneTitleIdFieldNumber = 1;

	private int TuneTitleId_;

	public const int JoinActorIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_JoinActorIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> JoinActorIds_ = new RepeatedField<int>();

	public const int PlayCountFieldNumber = 3;

	private int PlayCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSimulationGameTuneTitleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SimulationGameReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TuneTitleId
	{
		get
		{
			return TuneTitleId_;
		}
		set
		{
			TuneTitleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> JoinActorIds => JoinActorIds_;

	[DebuggerNonUserCode]
	public int PlayCount
	{
		get
		{
			return PlayCount_;
		}
		set
		{
			PlayCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSimulationGameTuneTitleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSimulationGameTuneTitleInfo(ProSimulationGameTuneTitleInfo _1)
		: this()
	{
		TuneTitleId_ = _1.TuneTitleId_;
		JoinActorIds_ = _1.JoinActorIds_.Clone();
		PlayCount_ = _1.PlayCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSimulationGameTuneTitleInfo Clone()
	{
		return new ProSimulationGameTuneTitleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSimulationGameTuneTitleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSimulationGameTuneTitleInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TuneTitleId != _1.TuneTitleId)
		{
			return false;
		}
		if (!JoinActorIds_.Equals(_1.JoinActorIds_))
		{
			return false;
		}
		if (PlayCount != _1.PlayCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TuneTitleId != 0)
		{
			num ^= TuneTitleId.GetHashCode();
		}
		num ^= JoinActorIds_.GetHashCode();
		if (PlayCount != 0)
		{
			num ^= PlayCount.GetHashCode();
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
		if (TuneTitleId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TuneTitleId);
		}
		JoinActorIds_.WriteTo(_1, _repeated_JoinActorIds_codec);
		if (PlayCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PlayCount);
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
		if (TuneTitleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TuneTitleId);
		}
		num += JoinActorIds_.CalculateSize(_repeated_JoinActorIds_codec);
		if (PlayCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSimulationGameTuneTitleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.TuneTitleId != 0)
			{
				TuneTitleId = _1.TuneTitleId;
			}
			JoinActorIds_.Add(_1.JoinActorIds_);
			if (_1.PlayCount != 0)
			{
				PlayCount = _1.PlayCount;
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
				TuneTitleId = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				JoinActorIds_.AddEntriesFrom(_1, _repeated_JoinActorIds_codec);
				break;
			case 24u:
				PlayCount = _1.ReadInt32();
				break;
			}
		}
	}
}
