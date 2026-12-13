using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawBattleCommandBattleInit : IMessage<ProRawBattleCommandBattleInit>, IMessage, IEquatable<ProRawBattleCommandBattleInit>, IDeepCloneable<ProRawBattleCommandBattleInit>
{
	private static readonly MessageParser<ProRawBattleCommandBattleInit> _parser = new MessageParser<ProRawBattleCommandBattleInit>(() => new ProRawBattleCommandBattleInit());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int BattleSceneIdFieldNumber = 2;

	private int BattleSceneId_;

	public const int formationsFieldNumber = 3;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationInfo> _repeated_formations_codec = FieldCodec.ForMessage(26u, ProPlayerTeamBattleFormationInfo.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationInfo> formations_ = new RepeatedField<ProPlayerTeamBattleFormationInfo>();

	public const int RandomSeedFieldNumber = 4;

	private int RandomSeed_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawBattleCommandBattleInit> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ControllerId
	{
		get
		{
			return ControllerId_;
		}
		set
		{
			ControllerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPlayerTeamBattleFormationInfo> formations => formations_;

	[DebuggerNonUserCode]
	public int RandomSeed
	{
		get
		{
			return RandomSeed_;
		}
		set
		{
			RandomSeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandBattleInit()
	{
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandBattleInit(ProRawBattleCommandBattleInit _1)
		: this()
	{
		ControllerId_ = _1.ControllerId_;
		BattleSceneId_ = _1.BattleSceneId_;
		formations_ = _1.formations_.Clone();
		RandomSeed_ = _1.RandomSeed_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandBattleInit Clone()
	{
		return new ProRawBattleCommandBattleInit(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRawBattleCommandBattleInit);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandBattleInit _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ControllerId != _1.ControllerId)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (!formations_.Equals(_1.formations_))
		{
			return false;
		}
		if (RandomSeed != _1.RandomSeed)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ControllerId != 0)
		{
			num ^= ControllerId.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		num ^= formations_.GetHashCode();
		if (RandomSeed != 0)
		{
			num ^= RandomSeed.GetHashCode();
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
		if (ControllerId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ControllerId);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BattleSceneId);
		}
		formations_.WriteTo(_1, _repeated_formations_codec);
		if (RandomSeed != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RandomSeed);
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
		if (ControllerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ControllerId);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		num += formations_.CalculateSize(_repeated_formations_codec);
		if (RandomSeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomSeed);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRawBattleCommandBattleInit _1)
	{
		if (_1 != null)
		{
			if (_1.ControllerId != 0)
			{
				ControllerId = _1.ControllerId;
			}
			if (_1.BattleSceneId != 0)
			{
				BattleSceneId = _1.BattleSceneId;
			}
			formations_.Add(_1.formations_);
			if (_1.RandomSeed != 0)
			{
				RandomSeed = _1.RandomSeed;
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
				ControllerId = _1.ReadInt32();
				break;
			case 16u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 26u:
				formations_.AddEntriesFrom(_1, _repeated_formations_codec);
				break;
			case 32u:
				RandomSeed = _1.ReadInt32();
				break;
			}
		}
	}
}
