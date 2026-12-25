using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleSimulateAttackFormationFinishAck : IMessage<GuildBattleSimulateAttackFormationFinishAck>, IMessage, IEquatable<GuildBattleSimulateAttackFormationFinishAck>, IDeepCloneable<GuildBattleSimulateAttackFormationFinishAck>
{
	private static readonly MessageParser<GuildBattleSimulateAttackFormationFinishAck> _parser = new MessageParser<GuildBattleSimulateAttackFormationFinishAck>(() => new GuildBattleSimulateAttackFormationFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int AttackIdxFieldNumber = 2;

	private int AttackIdx_;

	public const int IsWinFieldNumber = 3;

	private bool IsWin_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleSimulateAttackFormationFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(19);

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
	public bool IsWin
	{
		get
		{
			return IsWin_;
		}
		set
		{
			IsWin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildBattleSimulateAttackFormationFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleSimulateAttackFormationFinishAck(GuildBattleSimulateAttackFormationFinishAck p1)
		: this()
	{
		Result_ = p1.Result_;
		AttackIdx_ = p1.AttackIdx_;
		IsWin_ = p1.IsWin_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleSimulateAttackFormationFinishAck Clone()
	{
		return new GuildBattleSimulateAttackFormationFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleSimulateAttackFormationFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleSimulateAttackFormationFinishAck p1)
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
		if (IsWin != p1.IsWin)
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
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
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
		if (IsWin)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsWin);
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
		if (IsWin)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattleSimulateAttackFormationFinishAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.AttackIdx != 0)
			{
				AttackIdx = p1.AttackIdx;
			}
			if (p1.IsWin)
			{
				IsWin = p1.IsWin;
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
				AttackIdx = p1.ReadInt32();
				break;
			case 24u:
				IsWin = p1.ReadBool();
				break;
			}
		}
	}
}
