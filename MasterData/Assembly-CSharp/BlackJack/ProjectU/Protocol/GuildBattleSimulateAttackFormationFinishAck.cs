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
	public GuildBattleSimulateAttackFormationFinishAck(GuildBattleSimulateAttackFormationFinishAck _1)
		: this()
	{
		Result_ = _1.Result_;
		AttackIdx_ = _1.AttackIdx_;
		IsWin_ = _1.IsWin_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleSimulateAttackFormationFinishAck Clone()
	{
		return new GuildBattleSimulateAttackFormationFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattleSimulateAttackFormationFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleSimulateAttackFormationFinishAck _1)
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
		if (AttackIdx != _1.AttackIdx)
		{
			return false;
		}
		if (IsWin != _1.IsWin)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (AttackIdx != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(AttackIdx);
		}
		if (IsWin)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsWin);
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
	public void MergeFrom(GuildBattleSimulateAttackFormationFinishAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.AttackIdx != 0)
			{
				AttackIdx = _1.AttackIdx;
			}
			if (_1.IsWin)
			{
				IsWin = _1.IsWin;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				AttackIdx = _1.ReadInt32();
				break;
			case 24u:
				IsWin = _1.ReadBool();
				break;
			}
		}
	}
}
