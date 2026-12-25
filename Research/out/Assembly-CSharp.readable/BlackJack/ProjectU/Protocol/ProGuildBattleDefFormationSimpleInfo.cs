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
	public ProGuildBattleDefFormationSimpleInfo(ProGuildBattleDefFormationSimpleInfo p1)
		: this()
	{
		Index_ = p1.Index_;
		DeployerSummary_ = ((p1.DeployerSummary_ != null) ? p1.DeployerSummary_.Clone() : null);
		BattlePower_ = p1.BattlePower_;
		CharacterIds_ = p1.CharacterIds_.Clone();
		DefendTimes_ = p1.DefendTimes_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleDefFormationSimpleInfo Clone()
	{
		return new ProGuildBattleDefFormationSimpleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildBattleDefFormationSimpleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleDefFormationSimpleInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Index != p1.Index)
		{
			return false;
		}
		if (!object.Equals(DeployerSummary, p1.DeployerSummary))
		{
			return false;
		}
		if (BattlePower != p1.BattlePower)
		{
			return false;
		}
		if (!CharacterIds_.Equals(p1.CharacterIds_))
		{
			return false;
		}
		if (DefendTimes != p1.DefendTimes)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Index != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Index);
		}
		if (DeployerSummary_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(DeployerSummary);
		}
		if (BattlePower != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattlePower);
		}
		CharacterIds_.WriteTo(p1, _repeated_CharacterIds_codec);
		if (DefendTimes != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DefendTimes);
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
	public void MergeFrom(ProGuildBattleDefFormationSimpleInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Index != 0)
		{
			Index = p1.Index;
		}
		if (p1.DeployerSummary_ != null)
		{
			if (DeployerSummary_ == null)
			{
				DeployerSummary_ = new ProUserSummary();
			}
			DeployerSummary.MergeFrom(p1.DeployerSummary);
		}
		if (p1.BattlePower != 0)
		{
			BattlePower = p1.BattlePower;
		}
		CharacterIds_.Add(p1.CharacterIds_);
		if (p1.DefendTimes != 0)
		{
			DefendTimes = p1.DefendTimes;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				Index = p1.ReadInt32();
				break;
			case 18u:
				if (DeployerSummary_ == null)
				{
					DeployerSummary_ = new ProUserSummary();
				}
				p1.ReadMessage(DeployerSummary_);
				break;
			case 24u:
				BattlePower = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				CharacterIds_.AddEntriesFrom(p1, _repeated_CharacterIds_codec);
				break;
			case 40u:
				DefendTimes = p1.ReadInt32();
				break;
			}
		}
	}
}
