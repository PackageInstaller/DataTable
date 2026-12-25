using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaOpponentRevengeReq : IMessage<ArenaOpponentRevengeReq>, IMessage, IEquatable<ArenaOpponentRevengeReq>, IDeepCloneable<ArenaOpponentRevengeReq>
{
	private static readonly MessageParser<ArenaOpponentRevengeReq> _parser = new MessageParser<ArenaOpponentRevengeReq>(() => new ArenaOpponentRevengeReq());

	private UnknownFieldSet _unknownFields;

	public const int BattleReportInstanceIdFieldNumber = 1;

	private ulong BattleReportInstanceId_;

	public const int AutoBattleFieldNumber = 2;

	private bool AutoBattle_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaOpponentRevengeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong BattleReportInstanceId
	{
		get
		{
			return BattleReportInstanceId_;
		}
		set
		{
			BattleReportInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool AutoBattle
	{
		get
		{
			return AutoBattle_;
		}
		set
		{
			AutoBattle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ArenaOpponentRevengeReq()
	{
	}

	[DebuggerNonUserCode]
	public ArenaOpponentRevengeReq(ArenaOpponentRevengeReq p1)
		: this()
	{
		BattleReportInstanceId_ = p1.BattleReportInstanceId_;
		AutoBattle_ = p1.AutoBattle_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaOpponentRevengeReq Clone()
	{
		return new ArenaOpponentRevengeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaOpponentRevengeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaOpponentRevengeReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BattleReportInstanceId != p1.BattleReportInstanceId)
		{
			return false;
		}
		if (AutoBattle != p1.AutoBattle)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BattleReportInstanceId != 0L)
		{
			num ^= BattleReportInstanceId.GetHashCode();
		}
		if (AutoBattle)
		{
			num ^= AutoBattle.GetHashCode();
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
		if (BattleReportInstanceId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(BattleReportInstanceId);
		}
		if (AutoBattle)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(AutoBattle);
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
		if (BattleReportInstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BattleReportInstanceId);
		}
		if (AutoBattle)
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
	public void MergeFrom(ArenaOpponentRevengeReq p1)
	{
		if (p1 != null)
		{
			if (p1.BattleReportInstanceId != 0L)
			{
				BattleReportInstanceId = p1.BattleReportInstanceId;
			}
			if (p1.AutoBattle)
			{
				AutoBattle = p1.AutoBattle;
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
				BattleReportInstanceId = p1.ReadUInt64();
				break;
			case 16u:
				AutoBattle = p1.ReadBool();
				break;
			}
		}
	}
}
