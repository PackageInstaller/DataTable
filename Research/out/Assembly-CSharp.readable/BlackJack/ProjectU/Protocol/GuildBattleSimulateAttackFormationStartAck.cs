using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleSimulateAttackFormationStartAck : IMessage<GuildBattleSimulateAttackFormationStartAck>, IMessage, IEquatable<GuildBattleSimulateAttackFormationStartAck>, IDeepCloneable<GuildBattleSimulateAttackFormationStartAck>
{
	private static readonly MessageParser<GuildBattleSimulateAttackFormationStartAck> _parser = new MessageParser<GuildBattleSimulateAttackFormationStartAck>(() => new GuildBattleSimulateAttackFormationStartAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int AttackIdxFieldNumber = 2;

	private int AttackIdx_;

	public const int BattleInfoFieldNumber = 3;

	private ProGuildBattleAttackBattleInfo BattleInfo_;

	public const int BattleBeginInfoFieldNumber = 4;

	private ProBattleBeginInfo BattleBeginInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleSimulateAttackFormationStartAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(17);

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
	public int AttackIdx
	{
		get
		{
			return AttackIdx_;
		}
		set
		{
			AttackIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleAttackBattleInfo BattleInfo
	{
		get
		{
			return BattleInfo_;
		}
		set
		{
			BattleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleBeginInfo BattleBeginInfo
	{
		get
		{
			return BattleBeginInfo_;
		}
		set
		{
			BattleBeginInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildBattleSimulateAttackFormationStartAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleSimulateAttackFormationStartAck(GuildBattleSimulateAttackFormationStartAck p1)
		: this()
	{
		Result_ = p1.Result_;
		AttackIdx_ = p1.AttackIdx_;
		BattleInfo_ = ((p1.BattleInfo_ != null) ? p1.BattleInfo_.Clone() : null);
		BattleBeginInfo_ = ((p1.BattleBeginInfo_ != null) ? p1.BattleBeginInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleSimulateAttackFormationStartAck Clone()
	{
		return new GuildBattleSimulateAttackFormationStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleSimulateAttackFormationStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleSimulateAttackFormationStartAck p1)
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
		if (AttackIdx != p1.AttackIdx)
		{
			return false;
		}
		if (!object.Equals(BattleInfo, p1.BattleInfo))
		{
			return false;
		}
		if (!object.Equals(BattleBeginInfo, p1.BattleBeginInfo))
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
		if (AttackIdx != 0)
		{
			num ^= AttackIdx.GetHashCode();
		}
		if (BattleInfo_ != null)
		{
			num ^= BattleInfo.GetHashCode();
		}
		if (BattleBeginInfo_ != null)
		{
			num ^= BattleBeginInfo.GetHashCode();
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
		if (AttackIdx != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(AttackIdx);
		}
		if (BattleInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(BattleInfo);
		}
		if (BattleBeginInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(BattleBeginInfo);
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
		if (AttackIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttackIdx);
		}
		if (BattleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleInfo);
		}
		if (BattleBeginInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleBeginInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattleSimulateAttackFormationStartAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.AttackIdx != 0)
		{
			AttackIdx = p1.AttackIdx;
		}
		if (p1.BattleInfo_ != null)
		{
			if (BattleInfo_ == null)
			{
				BattleInfo_ = new ProGuildBattleAttackBattleInfo();
			}
			BattleInfo.MergeFrom(p1.BattleInfo);
		}
		if (p1.BattleBeginInfo_ != null)
		{
			if (BattleBeginInfo_ == null)
			{
				BattleBeginInfo_ = new ProBattleBeginInfo();
			}
			BattleBeginInfo.MergeFrom(p1.BattleBeginInfo);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				AttackIdx = p1.ReadInt32();
				break;
			case 26u:
				if (BattleInfo_ == null)
				{
					BattleInfo_ = new ProGuildBattleAttackBattleInfo();
				}
				p1.ReadMessage(BattleInfo_);
				break;
			case 34u:
				if (BattleBeginInfo_ == null)
				{
					BattleBeginInfo_ = new ProBattleBeginInfo();
				}
				p1.ReadMessage(BattleBeginInfo_);
				break;
			}
		}
	}
}
