using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFightCmdExtraInfo : IMessage<ProFightCmdExtraInfo>, IMessage, IEquatable<ProFightCmdExtraInfo>, IDeepCloneable<ProFightCmdExtraInfo>
{
	private static readonly MessageParser<ProFightCmdExtraInfo> _parser = new MessageParser<ProFightCmdExtraInfo>(() => new ProFightCmdExtraInfo());

	private UnknownFieldSet _unknownFields;

	public const int CurTurnFieldNumber = 1;

	private int CurTurn_;

	public const int BattleTeamTypeFieldNumber = 2;

	private int BattleTeamType_;

	public const int IsForceFieldNumber = 3;

	private bool IsForce_;

	[DebuggerNonUserCode]
	public static MessageParser<ProFightCmdExtraInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CurTurn
	{
		get
		{
			return CurTurn_;
		}
		set
		{
			CurTurn_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleTeamType
	{
		get
		{
			return BattleTeamType_;
		}
		set
		{
			BattleTeamType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsForce
	{
		get
		{
			return IsForce_;
		}
		set
		{
			IsForce_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFightCmdExtraInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFightCmdExtraInfo(ProFightCmdExtraInfo p1)
		: this()
	{
		CurTurn_ = p1.CurTurn_;
		BattleTeamType_ = p1.BattleTeamType_;
		IsForce_ = p1.IsForce_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFightCmdExtraInfo Clone()
	{
		return new ProFightCmdExtraInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFightCmdExtraInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFightCmdExtraInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CurTurn != p1.CurTurn)
		{
			return false;
		}
		if (BattleTeamType != p1.BattleTeamType)
		{
			return false;
		}
		if (IsForce != p1.IsForce)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CurTurn != 0)
		{
			num ^= CurTurn.GetHashCode();
		}
		if (BattleTeamType != 0)
		{
			num ^= BattleTeamType.GetHashCode();
		}
		if (IsForce)
		{
			num ^= IsForce.GetHashCode();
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
		if (CurTurn != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CurTurn);
		}
		if (BattleTeamType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BattleTeamType);
		}
		if (IsForce)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsForce);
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
		if (CurTurn != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurTurn);
		}
		if (BattleTeamType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleTeamType);
		}
		if (IsForce)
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
	public void MergeFrom(ProFightCmdExtraInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CurTurn != 0)
			{
				CurTurn = p1.CurTurn;
			}
			if (p1.BattleTeamType != 0)
			{
				BattleTeamType = p1.BattleTeamType;
			}
			if (p1.IsForce)
			{
				IsForce = p1.IsForce;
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
				CurTurn = p1.ReadInt32();
				break;
			case 16u:
				BattleTeamType = p1.ReadInt32();
				break;
			case 24u:
				IsForce = p1.ReadBool();
				break;
			}
		}
	}
}
