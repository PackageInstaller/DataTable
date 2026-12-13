using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleDefFormationSimpleInfo : IMessage<ProGuildBattleDefFormationSimpleInfo>, IMessage, IEquatable<ProGuildBattleDefFormationSimpleInfo>, IDeepCloneable<ProGuildBattleDefFormationSimpleInfo>
{
	private static readonly MessageParser<ProGuildBattleDefFormationSimpleInfo> _parser = new MessageParser<ProGuildBattleDefFormationSimpleInfo>(() => new ProGuildBattleDefFormationSimpleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int Index_;

	public const int DeployerSummaryFieldNumber = 2;

	private ProUserSummary DeployerSummary_;

	public const int BattlePowerFieldNumber = 3;

	private int BattlePower_;

	public const int CharacterIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_CharacterIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> CharacterIds_ = new RepeatedField<int>();

	public const int DefendTimesFieldNumber = 5;

	private int DefendTimes_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleDefFormationSimpleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(262);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProUserSummary DeployerSummary
	{
		get
		{
			return DeployerSummary_;
		}
		set
		{
			DeployerSummary_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattlePower
	{
		get
		{
			return BattlePower_;
		}
		set
		{
			BattlePower_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CharacterIds => CharacterIds_;

	[DebuggerNonUserCode]
	public int DefendTimes
	{
		get
		{
			return DefendTimes_;
		}
		set
		{
			DefendTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleDefFormationSimpleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleDefFormationSimpleInfo(ProGuildBattleDefFormationSimpleInfo _1)
		: this()
	{
		Index_ = _1.Index_;
		DeployerSummary_ = ((_1.DeployerSummary_ != null) ? _1.DeployerSummary_.Clone() : null);
		BattlePower_ = _1.BattlePower_;
		CharacterIds_ = _1.CharacterIds_.Clone();
		DefendTimes_ = _1.DefendTimes_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleDefFormationSimpleInfo Clone()
	{
		return new ProGuildBattleDefFormationSimpleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattleDefFormationSimpleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleDefFormationSimpleInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Index != _1.Index)
		{
			return false;
		}
		if (!object.Equals(DeployerSummary, _1.DeployerSummary))
		{
			return false;
		}
		if (BattlePower != _1.BattlePower)
		{
			return false;
		}
		if (!CharacterIds_.Equals(_1.CharacterIds_))
		{
			return false;
		}
		if (DefendTimes != _1.DefendTimes)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (DeployerSummary_ != null)
		{
			num ^= DeployerSummary.GetHashCode();
		}
		if (BattlePower != 0)
		{
			num ^= BattlePower.GetHashCode();
		}
		num ^= CharacterIds_.GetHashCode();
		if (DefendTimes != 0)
		{
			num ^= DefendTimes.GetHashCode();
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
		if (Index != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Index);
		}
		if (DeployerSummary_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(DeployerSummary);
		}
		if (BattlePower != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattlePower);
		}
		CharacterIds_.WriteTo(_1, _repeated_CharacterIds_codec);
		if (DefendTimes != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DefendTimes);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (DeployerSummary_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DeployerSummary);
		}
		if (BattlePower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattlePower);
		}
		num += CharacterIds_.CalculateSize(_repeated_CharacterIds_codec);
		if (DefendTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefendTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleDefFormationSimpleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Index != 0)
		{
			Index = _1.Index;
		}
		if (_1.DeployerSummary_ != null)
		{
			if (DeployerSummary_ == null)
			{
				DeployerSummary_ = new ProUserSummary();
			}
			DeployerSummary.MergeFrom(_1.DeployerSummary);
		}
		if (_1.BattlePower != 0)
		{
			BattlePower = _1.BattlePower;
		}
		CharacterIds_.Add(_1.CharacterIds_);
		if (_1.DefendTimes != 0)
		{
			DefendTimes = _1.DefendTimes;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				Index = _1.ReadInt32();
				break;
			case 18u:
				if (DeployerSummary_ == null)
				{
					DeployerSummary_ = new ProUserSummary();
				}
				_1.ReadMessage(DeployerSummary_);
				break;
			case 24u:
				BattlePower = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				CharacterIds_.AddEntriesFrom(_1, _repeated_CharacterIds_codec);
				break;
			case 40u:
				DefendTimes = _1.ReadInt32();
				break;
			}
		}
	}
}
