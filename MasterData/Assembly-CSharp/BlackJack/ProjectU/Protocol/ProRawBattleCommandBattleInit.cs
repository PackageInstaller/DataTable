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
	public ProRawBattleCommandBattleInit(ProRawBattleCommandBattleInit p1)
		: this()
	{
		ControllerId_ = p1.ControllerId_;
		BattleSceneId_ = p1.BattleSceneId_;
		formations_ = p1.formations_.Clone();
		RandomSeed_ = p1.RandomSeed_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandBattleInit Clone()
	{
		return new ProRawBattleCommandBattleInit(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRawBattleCommandBattleInit);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandBattleInit p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ControllerId != p1.ControllerId)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (!formations_.Equals(p1.formations_))
		{
			return false;
		}
		if (RandomSeed != p1.RandomSeed)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ControllerId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ControllerId);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BattleSceneId);
		}
		formations_.WriteTo(p1, _repeated_formations_codec);
		if (RandomSeed != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RandomSeed);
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
	public void MergeFrom(ProRawBattleCommandBattleInit p1)
	{
		if (p1 != null)
		{
			if (p1.ControllerId != 0)
			{
				ControllerId = p1.ControllerId;
			}
			if (p1.BattleSceneId != 0)
			{
				BattleSceneId = p1.BattleSceneId;
			}
			formations_.Add(p1.formations_);
			if (p1.RandomSeed != 0)
			{
				RandomSeed = p1.RandomSeed;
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
				ControllerId = p1.ReadInt32();
				break;
			case 16u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 26u:
				formations_.AddEntriesFrom(p1, _repeated_formations_codec);
				break;
			case 32u:
				RandomSeed = p1.ReadInt32();
				break;
			}
		}
	}
}
